using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        HingedDoor holding;
        bool awaitingHold;

        void DoorInput(HingedDoor door)
        {
            if(!door || door.Locked || door.IsCabinet || door.IsOpen || !door.WithinReach(Player.position)
                || !controller.isGrounded || session.Ladder.Waiting) return;
            if(door.Pusher>=0) { actionHint="Дверь толкают"; return; }
            if(door.Holder>=0) { actionHint="Дверь удерживают"; return; }
            if(door.Rest>0) { actionHint="Повторный упор через "+Mathf.CeilToInt(door.Rest)+" с"; return; }
            actionHint="Зажмите ПКМ, чтобы удержать дверь";
            if(!Input.GetMouseButtonDown(1)) return;
            holding=door;
            awaitingHold=true;
            Stow();
            session.Hold(door,true);
        }

        internal void HoldChanged(HingedDoor door)
        {
            if(holding!=door) return;
            awaitingHold=false;
            if(door.Holder==session.Self) return;
            ReleaseDoor(false);
            if(door.Rest>0) Message("Силы кончились. Отойди от двери");
        }

        void UpdateHold()
        {
            if(!Input.GetMouseButton(1) || !holding.WithinReach(Player.position) || holding.IsOpen)
            { ReleaseDoor(); return; }
            if(awaitingHold) { actionHint="Упор в дверь…"; return; }
            PoseTime=1-holding.Strength/HingedDoor.Duration;
            actionHint="Удерживаешь дверь   /   "+holding.Strength.ToString("0.0")+" с";
            hands.Animate(StudentPose.Hold,PoseTime);
            View.transform.localRotation=Quaternion.Euler(pitch,0,Mathf.Sin(Time.time*26)*PoseTime*.85f);
        }

        void ReleaseDoor(bool notify=true)
        {
            if(!holding) return;
            var door=holding;
            holding=null; awaitingHold=false; PoseTime=0; actionHint=null;
            if(notify) session.Hold(door,false);
            View.transform.localRotation=Quaternion.Euler(pitch,0,0);
            hands.Hide(); SyncHeld();
        }
    }

    public sealed partial class LocalSession
    {
        // Only doors under pressure or recovering need to be ticked and sent on join.
        readonly List<HingedDoor> activeDoors=new List<HingedDoor>();

        internal void Hold(HingedDoor door,bool begin)
        {
            if(IsClient) upstream.Send("h|"+door.Id+"|"+(begin?1:0));
            else ChangeHold(door,Self,begin);
        }

        void ChangeHold(HingedDoor door,int id,bool begin)
        {
            if(!door) return;
            var actor=Participant(id);
            if(begin && actor && !door.IsOpen && !door.Locked && !door.IsCabinet && door.Rest<=0 &&
                door.Pusher<0 && door.Holder<0 && door.WithinReach(actor.position) && !activeDoors.Exists(d=>d.Holder==id || d.Pusher==id))
            {
                door.Holder=id;
                door.Strength=HingedDoor.Duration;
                if(!activeDoors.Contains(door)) activeDoors.Add(door);
            }
            else if(!begin && door.Holder==id)
            {
                door.Holder=-1;
                door.Strength=0;
                door.Rest=8;
            }
            SyncDoor(door);
        }

        void SyncDoor(HingedDoor door)
        {
            if(host) Broadcast(door.Snapshot,null);
            owner.HoldChanged(door);
            owner.PushChanged(door);
        }

        internal void PushOpen(HingedDoor door)
        {
            if(IsClient || door.Pusher>=0 || door.Holder>=0 || door.IsOpen || door.Locked || door.IsCabinet) return;
            door.Forced=2;
            if(!activeDoors.Contains(door)) activeDoors.Add(door);
            SyncDoor(door);
            owner.Commit("doorOpen",door.Id);
        }

        internal void PressDoor(HingedDoor door)
        {
            if(IsClient || Time.time<door.NextImpact) return;
            door.NextImpact=Time.time+.92f;
            door.Impact();
            if(host) Broadcast("B|"+door.Id,null);
        }

        internal void AdvanceDoors(float dt)
        {
            for(int i=activeDoors.Count-1;i>=0;i--)
            {
                var door=activeDoors[i];
                door.Forced=Mathf.Max(0,door.Forced-dt);
                door.Rest=Mathf.Max(0,door.Rest-dt);
                if(door.Pusher>=0) { AdvancePush(door,dt); continue; }
                if(door.Holder>=0)
                {
                    door.Strength=Mathf.Max(0,door.Strength-dt);
                    if(!IsClient)
                    {
                        var actor=Participant(door.Holder);
                        if(door.Strength<=0 || !actor || !door.WithinReach(actor.position))
                            ChangeHold(door,door.Holder,false);
                    }
                }
                else if(door.Rest<=0 && door.Forced<=0 && !(door.Heavy && door.IsOpen)) activeDoors.RemoveAt(i);
            }
        }

        void ReadDoor(string line,Peer sender)
        {
            var a=line.Split('|');
            if(a.Length<2) return;
            var door=HingedDoor.Find(a[1]);
            if(!door) return;
            if(host)
            {
                if(a[0]=="h" && a.Length==3) ChangeHold(door,sender.Id,a[2]=="1");
                else if(a[0]=="t" && !door.Locked && (!door.Heavy || door.IsOpen) && !door.IsCabinet && Participant(sender.Id) &&
                    Vector3.Distance(Participant(sender.Id).position,door.transform.position)<4.6f)
                    door.Toggle(owner);
                return;
            }
            if(a[0]!="H" || a.Length!=9 || !int.TryParse(a[2],out int id) ||
                !int.TryParse(a[3],out int strength) || !int.TryParse(a[4],out int rest) ||
                !int.TryParse(a[5],out int forced) || !int.TryParse(a[6],out int pusher) ||
                !int.TryParse(a[7],out int progress)) return;
            door.Inward=a[8]=="1";
            door.SetPush(pusher,progress*.001f);
            door.Holder=id; door.Strength=strength*.001f; door.Rest=rest*.001f; door.Forced=forced*.001f;
            if(!activeDoors.Contains(door)) activeDoors.Add(door);
            owner.HoldChanged(door);
            owner.PushChanged(door);
        }
        internal void RequestToggle(string id) => upstream.Send("t|"+id);
    }
}
