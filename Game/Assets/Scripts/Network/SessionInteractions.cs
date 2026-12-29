using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace LastLecture
{
    // Reversible state is sent as a snapshot to late joiners, never replayed from their solo history.
    public sealed partial class LocalSession
    {
        internal LadderCarry Ladder { get; private set; }
        readonly Dictionary<string,int> lockers=new Dictionary<string,int>();
        CampusGame owner;
        internal void Initialize(CampusGame game)
        {
            owner=game; InitGear();
            Ladder=new LadderCarry(game,this);
            Application.runInBackground=true;
        }
        void SendInteractions(Peer peer)
        {
            Ladder.OnJoin();
            peer.Send(Ladder.Snapshot);
            peer.Send(owner.PowerSnapshot);
            peer.Send(GateState);
            foreach(int id in radioOff) peer.Send("Z|"+id+"|0");
            foreach(var g in gear.Values) peer.Send(State(g));
            peer.Send(Report);
            foreach(var door in activeDoors) peer.Send(door.Snapshot);
            foreach(var pair in lockers) peer.Send("C|"+pair.Key+"|"+pair.Value);
        }
        internal void SyncLadder() { if(host) Broadcast(Ladder.Snapshot,null); }
        internal void LadderAction(string action)
        {
            if(IsClient) upstream.Send("l|"+action);
            else Ladder.Request(Self,action);
        }
        internal bool CanBoost(WindowRoute window)
        {
            foreach(var other in avatars.Values)
                if(other.Pose==StudentPose.Brace && window.AtWindow(other.Feet,true) &&
                    Vector3.Distance(other.Feet,owner.Player.position)<1.9f) return true;
            return false;
        }
        internal bool Occupied(string id) => lockers.ContainsKey(id);
        internal void Claim(string id,bool enter)
        {
            if(IsClient) upstream.Send("c|"+id+"|"+(enter?1:0));
            else Reserve(id,Self,enter);
        }
        void Reserve(string id,int player,bool enter)
        {
            var door=HingedDoor.Find(id);
            if(!door || !door.IsCabinet) return;
            if(enter)
            {
                if(!lockers.ContainsKey(id) && !lockers.ContainsValue(player)) lockers.Add(id,player);
            }
            else if(lockers.TryGetValue(id,out int occupant) && player==occupant)
            {
                lockers.Remove(id);
                if(door.IsOpen) owner.Commit("doorClosed",id);
            }
            int current=lockers.TryGetValue(id,out int value)?value:-1;
            if(host) Broadcast("C|"+id+"|"+current,null);
            owner.Reservation(id,current==Self);
        }
        internal void Attempt(WorldAction unit,bool success)
        {
            if(IsClient) upstream.Send("w|"+owner.PowerCycle+"|"+unit.Id+"|"+(success?1:0));
            else owner.ResolveAttempt(unit,success);
        }
        internal void SyncPower() { if(host) Broadcast(owner.PowerSnapshot,null); }
        internal void Noise(Vector3 p)
        {
            if(IsClient) upstream.Send(System.FormattableString.Invariant($"n|{p.x:F2}|{p.y:F2}|{p.z:F2}"));
            else CampusPatrol.Distraction(p);
        }
        internal void Catch(int id)
        {
            if(id==Self) owner.Caught();
            else peers.Find(p=>p.Id==id)?.Send("caught");
        }
        bool ReceiveInteraction(Peer peer,string line)
        {
            if(line.StartsWith("u|") || line.StartsWith("q|") || line.StartsWith("Q|"))
            { ReadEffort(peer,line); return true; }
            if(line.StartsWith("z|") || line.StartsWith("Z|")) { ReadSwitch(peer,line); return true; }
            if(line.StartsWith("y|") || line.StartsWith("Y|")) { ReadGate(peer,line); return true; }
            if(line.StartsWith("g|") || line.StartsWith("K|")) { ReadGear(peer,line); return true; }
            if(line.StartsWith("j|") || line.StartsWith("J|")) { ReadCall(line,peer); return true; }
            if(host && line=="s") { RemoteStep(peer.Id,peer); return true; }
            if(!host && line.StartsWith("S|") && int.TryParse(line.Substring(2),out int walker))
            { RemoteStep(walker,null); return true; }
            if(line.Length<2) return false;
            if(!host && line.StartsWith("B|"))
            {
                var door=HingedDoor.Find(line.Substring(2));
                if(door) door.Impact();
                return true;
            }
            if(line.StartsWith("h|") || line.StartsWith("H|") || line.StartsWith("t|"))
            { ReadDoor(line,peer); return true; }
            if(host)
            {
                if(line.StartsWith("l|")) Ladder.Request(peer.Id,line.Substring(2));
                else if(line.StartsWith("c|"))
                {
                    var fields=line.Split('|');
                    if(fields.Length==3) Reserve(fields[1],peer.Id,fields[2]=="1");
                }
                else if(line.StartsWith("w|"))
                {
                    var fields=line.Split('|');
                    var unit=fields.Length==4?CampusWorld.Generators.Find(g=>g.Id==fields[2]):null;
                    var actor=Participant(peer.Id);
                    if(unit && actor && Unlocked && CampusWorld.InsideFence(actor.position) && fields[1]==owner.PowerCycle.ToString() &&
                        Vector3.Distance(unit.transform.position,actor.position)<5.5f && owner.BlockedFor(unit)<=0)
                        owner.ResolveAttempt(unit,fields[3]=="1");
                    else peer.Send(owner.PowerSnapshot);
                }
                else if(line.StartsWith("n|"))
                {
                    string[] a=line.Split('|');
                    Vector3 point=default;
                    if(a.Length==4)
                    {
                        for(int i=0;i<3;i++)
                        {
                            if(!float.TryParse(a[i+1],NumberStyles.Float,CultureInfo.InvariantCulture,out float v) || !(Mathf.Abs(v)<1000)) return true;
                            point[i]=v;
                        }
                        CampusPatrol.Distraction(point);
                    }
                }
                else return false;
            }
            else
            {
                if(line.StartsWith("L|")) Ladder.Receive(line.Split('|'));
                else if(line.StartsWith("W|"))
                {
                    var fields=line.Split('|');
                    if(fields.Length==4 && int.TryParse(fields[1],out int cycle) &&
                        int.TryParse(fields[3],out int first))
                        owner.ApplyPowerSnapshot(cycle,fields[2]=="1",first);
                }
                else if(line.StartsWith("C|"))
                {
                    var fields=line.Split('|');
                    if(fields.Length==3 && int.TryParse(fields[2],out int id))
                    {
                        if(id<0) lockers.Remove(fields[1]); else lockers[fields[1]]=id;
                        owner.Reservation(fields[1],id==Self);
                    }
                }
                else if(line.StartsWith("N|")) CampusPatrol.ApplySnapshot(line);
                else if(line=="caught") owner.Caught();
                else return false;
            }
            return true;
        }
        void Departed(int id)
        {
            radioOff.Remove(id); nextSpeakerNoise.Remove(id);
            if(Cutting==id) CutRequest(id,"stop");
            LeaveGear(id); Ladder.OnLeave(id);
            foreach(var door in activeDoors) if(door.Pusher==id) ChangePush(door,id,false);
            foreach(var door in activeDoors) if(door.Holder==id) ChangeHold(door,id,false);
            foreach(string key in new List<string>(lockers.Keys))
                if(lockers[key]==id) Reserve(key,id,false);
        }
        void TickInteractions(CampusGame game)
        {
            Ladder?.Tick();
            if(game.Playing || Multiplayer)
            {
                game.AdvancePower(Time.deltaTime);
                AdvanceDoors(Time.deltaTime);
                TickGate(Time.deltaTime);
                AdvanceCall(Time.deltaTime);
            }
        }
        void ResetInteractions()
        {
            if(!owner || !CampusWorld.LadderPickup) return;
            owner.CancelMovement();
            radioOff.Clear(); nextSpeakerNoise.Clear();
            Cutting=-1; CutSeconds=0;
            ResetGear();
            echo=Silence=noise=0; Interrupted=false;
            foreach(var door in activeDoors)
                if(door) { door.SetPush(-1,0); door.Holder=-1; door.Strength=door.Forced=door.Rest=0; }
            activeDoors.Clear();
            Ladder.Stop();
            lockers.Clear();
        }
    }
}
