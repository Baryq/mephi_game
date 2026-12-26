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
            owner=game;
            Ladder=new LadderCarry(game,this);
            Application.runInBackground=true;
        }
        void SendInteractions(Peer peer)
        {
            Ladder.OnJoin();
            peer.Send(Ladder.Snapshot);
            peer.Send(owner.PowerSnapshot);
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
        internal void RequestPower()
        {
            if(IsClient) upstream.Send("w|"+owner.PowerCycle);
            else owner.RestorePower();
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
            if(line.Length<2) return false;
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
                    if(line.Substring(2)==owner.PowerCycle.ToString() && !owner.Power) owner.RestorePower();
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
                    if(fields.Length==3 && int.TryParse(fields[1],out int cycle)) owner.SetPowerState(fields[2]=="1",cycle);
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
            Ladder.OnLeave(id);
            foreach(string key in new List<string>(lockers.Keys))
                if(lockers[key]==id) Reserve(key,id,false);
        }
        void TickInteractions(CampusGame game)
        {
            Ladder?.Tick();
            if(!IsClient && (game.Playing || Multiplayer)) game.AdvancePower(Time.deltaTime);
        }
        void ResetInteractions()
        {
            if(!owner || !CampusWorld.LadderPickup) return;
            owner.CancelMovement();
            Ladder.Stop();
            lockers.Clear();
        }
    }
}
