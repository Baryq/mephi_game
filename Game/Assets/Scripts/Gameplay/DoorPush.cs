using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        HingedDoor pressing;
        bool awaitingPush;
        float checkingElapsed;
        float pushStride;
        Vector3 pushEye;
        bool Leaning => pressing && !pressing.Locked;
        static bool ForwardUse => Input.GetAxisRaw("Vertical")>.5f && Input.GetKey(KeyCode.E);

        internal void TryDoor(HingedDoor door)
        {
            if(Busy || session.Ladder.Waiting || session.Ladder.Carrying || door.IsOpen || door.Holder>=0) return;
            if(!controller.isGrounded || !door.WithinReach(Player.position))
            { Message("Подойди ближе к двери"); return; }
            if(!door.Locked && (!ForwardUse || door.Pusher>=0)) return;
            if(door.Checking) return;
            pressing=door;
            Stow();
            PoseTime=checkingElapsed=0;
            if(door.Locked)
            {
                int leaf=door.NearLever(View.transform.position+View.transform.forward);
                session.TryHandle(door,leaf);
                return;
            }
            pushStride=0;
            pushEye=View.transform.localPosition;
            hands.Hide();
            awaitingPush=true;
            session.Push(door,true);
        }

        internal void PushChanged(HingedDoor door)
        {
            if(pressing!=door || door.Locked) return;
            awaitingPush=false;
            if(door.Pusher!=session.Self) StopPush(false);
        }

        void StopPush(bool send=true)
        {
            if(!pressing) return;
            var door=pressing; pressing=null;
            if(!door.Locked)
            {
                Player.rotation=Quaternion.Euler(0,yaw,0);
                View.transform.localPosition=pushEye;
            }
            if(send && !door.Locked) session.Push(door,false);
            awaitingPush=false; actionHint=null; PoseTime=0;
            View.transform.localRotation=Quaternion.Euler(pitch,0,0);
            hands.Hide(); SyncHeld();
        }

        void WorkDoor()
        {
            if(pressing.Locked)
            {
                checkingElapsed+=Time.deltaTime;
                PoseTime=Mathf.Clamp01(checkingElapsed/HingedDoor.CheckDuration);
                var handle=pressing.HandlePoint(View.transform.position);
                float reach=Mathf.SmoothStep(0,1,PoseTime/.25f)*Mathf.SmoothStep(0,1,(1-PoseTime)/.23f);
                View.transform.rotation=Quaternion.Slerp(Player.rotation*Quaternion.Euler(pitch,0,0),
                    Quaternion.LookRotation(handle-View.transform.position),.8f*reach);
                hands.Pull(handle,PoseTime);
                if(PoseTime>=1)
                {
                    StopPush(false);
                    Message("Дверь заперта");
                }
                return;
            }
            if(!ForwardUse || !pressing.WithinReach(Player.position) || pressing.IsOpen)
            { StopPush(); return; }
            if(awaitingPush) { actionHint="Упор в дверь…"; return; }
            PoseTime=pressing.PushProgress;
            actionHint="Толкаешь плечом    /    W + E    ·    "+((1-PoseTime)*HingedDoor.PushDuration).ToString("0.0")+" с";
            FollowLeaf(Time.deltaTime);
        }

        void FollowLeaf(float dt)
        {
            pressing.PushFrame(out var contact,out var normal,out var passage);
            float reach=Mathf.SmoothStep(0,1,PoseTime/.17f);
            float release=Mathf.SmoothStep(0,1,(PoseTime-.56f)/.34f);
            float weight=reach*(1-release);
            // Step around the hinge, then let go and continue through the opening.
            Vector3 goal=Vector3.Lerp(contact-normal*.415f,
                pressing.PassageCenter+passage*(.52f+.48f*PoseTime),release);
            var before=Player.position;
            var delta=Vector3.ProjectOnPlane(goal-before,Vector3.up);
            float pace=1.42f+.14f*Mathf.Cos(pushStride*2);
            controller.Move(Vector3.ClampMagnitude(delta,pace*dt)-Vector3.up*(2*dt));
            float distance=Vector3.ProjectOnPlane(Player.position-before,Vector3.up).magnitude;
            pushStride+=distance*Mathf.PI/.42f;
            float step=Mathf.Min(1,distance/Mathf.Max(.001f,dt*.55f))*Mathf.Sin(PoseTime*Mathf.PI);
            // Present the right shoulder to the panel. Keep the gaze closer to the passage.
            float turn=Vector3.SignedAngle(passage,normal,Vector3.up);
            float align=reach*Mathf.SmoothStep(0,1,(1-PoseTime)/.17f);
            float forward=yaw+Mathf.DeltaAngle(yaw,Quaternion.LookRotation(passage).eulerAngles.y)*align;
            float body=(turn*.8f-72)*weight;
            Player.rotation=Quaternion.Euler(0,forward+body,0);
            float neck=Mathf.Clamp((turn*.32f-15)*weight-body,-75,75);
            float load=Mathf.Exp(-Mathf.Pow((PoseTime-.17f)/.065f,2))*weight;
            float sway=step*Mathf.Sin(pushStride);
            View.transform.localPosition=pushEye+new Vector3(.048f*weight,
                -.095f*weight-.045f*load-.014f*Mathf.Abs(sway),.018f*weight);
            View.transform.localRotation=Quaternion.Euler(Mathf.Lerp(pitch,6,weight)+load*4+step*Mathf.Sin(pushStride*2)*.65f,
                neck,-4*weight-1.6f*load+sway*.8f);
        }
    }

    public sealed partial class LocalSession
    {
        internal void Push(HingedDoor door,bool begin)
        {
            if(IsClient) upstream.Send("u|"+door.Id+"|"+(begin?1:0));
            else ChangePush(door,Self,begin);
        }
        void ChangePush(HingedDoor door,int who,bool begin)
        {
            var actor=Participant(who);
            if(begin && actor && door.Heavy && !door.Locked && !door.IsOpen && door.Pusher<0 &&
                door.Holder<0 && door.WithinReach(actor.position) && !activeDoors.Exists(d=>d.Pusher==who || d.Holder==who))
            {
                if(door.SwingFraction==0) door.Inward=door.transform.InverseTransformPoint(actor.position).z>0;
                door.SetPush(who,door.ResumeProgress);
                if(!activeDoors.Contains(door)) activeDoors.Add(door);
            }
            else if(!begin && door.Pusher==who) door.SetPush(-1,0);
            SyncDoor(door);
        }
        void AdvancePush(HingedDoor door,float dt)
        {
            if(!IsClient)
            {
                var actor=Participant(door.Pusher);
                if(!actor || !door.WithinReach(actor.position))
                { ChangePush(door,door.Pusher,false); return; }
            }
            door.SetPush(door.Pusher,door.PushProgress+dt/HingedDoor.PushDuration);
            if(!IsClient && door.PushProgress>=.99999f)
            {
                door.SetPush(-1,0);
                owner.Commit("doorOpen",door.Id);
                SyncDoor(door);
            }
        }

        internal void TryHandle(HingedDoor door,int leaf)
        {
            if(!door.Locked || door.Checking) return;
            door.Rattle(leaf);
            if(IsClient) upstream.Send("q|"+door.Id+"|"+leaf);
            else if(host) Broadcast("Q|"+door.Id+"|"+leaf,null);
        }
        void ReadEffort(Peer peer,string line)
        {
            var parts=line.Split('|');
            if(parts.Length!=3) return;
            var door=HingedDoor.Find(parts[1]);
            if(!door) return;
            if(host && parts[0]=="u") ChangePush(door,peer.Id,parts[2]=="1");
            if(!door.Locked || door.Checking) return;
            int leaf=parts[2]=="1"?1:0;
            if(host && parts[0]=="q")
            {
                var actor=Participant(peer.Id);
                if(!actor || !door.WithinReach(actor.position)) return;
                door.Rattle(leaf);
                Broadcast("Q|"+door.Id+"|"+leaf,peer);
            }
            else if(IsClient && parts[0]=="Q") door.Rattle(leaf);
        }
    }
}
