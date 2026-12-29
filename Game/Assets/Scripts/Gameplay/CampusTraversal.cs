using UnityEngine;

namespace LastLecture
{
    internal enum StudentPose { Stand, Duck, Jump, Brace, Vault, Boost, Climb, Enter, Hidden, Leave, Carry, Repair, Hold, UnderDesk, Push }

    public sealed partial class CampusGame
    {
        HingedDoor cabinet,locker;
        StudentHands hands;
        WindowRoute route;
        StudentPose motion;
        float elapsed, duration, fromYaw, fromPitch, fromHeight, look;
        Vector3 start, end, returnPoint;
        bool outside, waitingForLocker, braced, doorClosed;
        string actionHint;
        internal bool Hidden => motion==StudentPose.Hidden;
        bool Busy => motion!=StudentPose.Stand || waitingForLocker || repairing || holding || pressing;
        internal StudentPose Pose => Leaning ? StudentPose.Push : holding || pressing ? StudentPose.Hold : motion!=StudentPose.Stand ? motion : repairing ? StudentPose.Repair :
            session.Ladder.Carrying ? StudentPose.Carry : braced ? StudentPose.Brace :
            crouch ? StudentPose.Duck : velocity>0 ? StudentPose.Jump : StudentPose.Stand;
        internal float PoseTime { get; private set; }

        void Stow()
        {
            EndCut();
            focus=null; cabinet=null; canKey=false; KeyProgress=0;
            held.Show(null); Torch.enabled=false;
        }

        internal void Caught()
        {
            if(session.Ladder.Carrying || session.Ladder.Waiting) session.LadderAction("drop");
            if(quickCall && !Answered && !session.Multiplayer) { ReturnToCall(); return; }
            Teleport(CampusWorld.MapPoint(new Vector3(0,.2f,39)));
            Message("Патруль заметил тебя. Возврат на площадь");
        }

        bool UpdateSpecial()
        {
            actionHint=null;
            braced=false;
            if(pressing) { WorkDoor(); return true; }
            if(motion==StudentPose.UnderDesk) { UpdateDesk(Time.deltaTime); return true; }
            if(holding) { UpdateHold(); return true; }
            if(repairing) { UpdateRepair(); return true; }
            if(waitingForLocker) return true;
            if(Hidden)
            {
                actionHint="E   Выйти из шкафа";
                look=Mathf.Clamp(look+Input.GetAxis("Mouse X")*1.6f*sensitivity/2.4f,-48,48);
                pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*1.6f*sensitivity/2.4f,-16,16);
                View.transform.localRotation=Quaternion.Euler(pitch,look,0);
                if(Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.H)) LeaveLocker();
                return true;
            }
            if(motion==StudentPose.Stand) return false;
            AnimateMovement(Time.deltaTime);
            return true;
        }

        bool TraversalInput()
        {
            var ladder=session.Ladder;
            if(ladder.Carrying || Equipped=="Стремянка")
            {
                if(ladder.Carrying) actionHint="Несите к окну за Б     /     E   Поставить     Q   Опустить";
                if(ladder.Carrying && Input.GetKeyDown(KeyCode.Q)) { session.LadderAction("drop"); return true; }
                if(Input.GetKeyDown(KeyCode.E) && (ladder.Carrying || ladder.InPlace(Player.position)))
                {
                    if(!ladder.InPlace(Player.position)) Message("Нужна жёлтая отметка под окном архива за корпусом Б");
                    else if(ladder.Carrying && !ladder.BothInPlace()) Message("Оба игрока должны быть у отметки");
                    else session.LadderAction("place");
                    return true;
                }
                if(ladder.Carrying) return false;
            }
            if(ladder.Waiting)
            {
                actionHint="Нужен второй игрок     /     Q   Отпустить";
                if(Input.GetKeyDown(KeyCode.Q)) { session.LadderAction("drop"); return true; }
                return false;
            }
            if(!controller.isGrounded) return false;
            foreach(var window in CampusWorld.Routes)
            {
                bool enter=Player.position.z<window.Sill.z;
                if(!window.AtWindow(Player.position,enter) || Player.forward.z*(enter?1:-1)<.45f) continue;
                bool boost=enter && window.Access==Access.Boost;
                braced=boost && crouch;
                if(window.Access==Access.Ladder && !LadderPlaced)
                    actionHint="E   Установить стремянку с площади";
                else if(braced) actionHint="Подсадка готова     /     Напарник нажимает ПРОБЕЛ";
                else if(boost && !session.CanBoost(window)) actionHint="Нужен напарник у окна     /     CTRL   Подсадить";
                else actionHint=window.Access==Access.Ladder ?
                    (enter?"ПРОБЕЛ   Подняться и влезть в окно":"ПРОБЕЛ   Спуститься по лестнице") :
                    boost?"ПРОБЕЛ   Взобраться с помощью напарника":"ПРОБЕЛ   Перелезть через окно";
                if(!Input.GetKeyDown(KeyCode.Space)) return false;
                StartWindow(window,enter);
                return true;
            }
            return false;
        }

        internal bool StartWindow(WindowRoute window,bool enter)
        {
            if(Busy || session.Ladder.Carrying || !window.AtWindow(Player.position,enter)) return false;
            bool high=window.Access==Access.Boost, ladder=window.Access==Access.Ladder;
            if(ladder && !LadderPlaced || high && enter && (crouch || !session.CanBoost(window))) return false;
            var target=window.Sill+Vector3.forward*(enter?1.12f:ladder?-1.85f:-1.12f);
            target.y=window.Floor(!enter);
            if(!Physics.Raycast(target+Vector3.up*.45f,Vector3.down,out var floor,.95f) ||
                Physics.CheckCapsule(floor.point+Vector3.up*.36f,floor.point+Vector3.up*1.5f,.29f))
            { Message("За окном нет места"); return false; }
            route=window; outside=enter;
            end=floor.point+Vector3.up*.045f;
            Begin(ladder?StudentPose.Climb:high?StudentPose.Boost:StudentPose.Vault,ladder?3.7f:high?1.48f:1.04f);
            return true;
        }

        internal void HideIn(HingedDoor door)
        {
            if(Busy || session.Ladder.Carrying || session.Ladder.Waiting || !door.CanEnter(Player.position)) return;
            if(session.Occupied(door.Id)) { Message("Шкаф занят"); return; }
            waitingForLocker=true; locker=door;
            session.Claim(door.Id,true);
        }
        internal void Reservation(string id,bool granted)
        {
            if(!waitingForLocker || !locker || locker.Id!=id) return;
            waitingForLocker=false;
            if(!granted) { locker=null; Message("Шкаф уже занят"); return; }
            returnPoint=Player.position;
            end=locker.transform.TransformPoint(0,.08f,-.34f);
            Begin(StudentPose.Enter,1.08f);
            Commit("doorOpen",id);
        }
        internal void LeaveLocker()
        {
            if(!Hidden) return;
            end=returnPoint;
            Begin(StudentPose.Leave,.96f);
            Commit("doorOpen",locker.Id);
        }

        void Begin(StudentPose pose,float length)
        {
            Stow();
            start=Player.position;
            fromYaw=yaw; fromPitch=pitch; fromHeight=View.transform.localPosition.y;
            controller.enabled=false;
            duration=length; elapsed=0; doorClosed=false;
            velocity=0; motion=pose; PoseTime=0;
        }
        static float Ease(float a,float b,float t) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));

        internal void AnimateMovement(float seconds)
        {
            float t=Mathf.Clamp01((elapsed+=seconds)/duration);
            float eye,roll=0;
            if(locker)
            {
                bool enter=motion==StudentPose.Enter;
                float u=Ease(.22f,.77f,t);
                float duck=enter?u:1-u;
                Player.position=Vector3.Lerp(start,end,u);
                yaw=Mathf.LerpAngle(fromYaw,locker.transform.eulerAngles.y,Ease(.08f,.75f,t));
                pitch=Mathf.Lerp(fromPitch,0,u)+Mathf.Sin(u*Mathf.PI)*13;
                eye=Mathf.Lerp(enter?fromHeight:1.58f,.825f,duck);
                roll=Mathf.Sin(Mathf.PI*u)*-5;
                PoseTime=t;
                if(t>.75f && !doorClosed) { doorClosed=true; Commit("doorClosed",locker.Id); }
            }
            else
            {
                // Both directions use the same path. Lift clear of the sill before moving across it.
                float u=outside?t:1-t;
                Vector3 low=outside?start:end, inside=outside?end:start;
                Vector3 ledge=route.Sill+Vector3.up*.045f;
                bool ladder=motion==StudentPose.Climb;
                float climbEnd=ladder?.72f:.40f;
                float acrossEnd=ladder?.87f:.71f;
                var lip=ledge-Vector3.forward*.61f;
                var far=ledge+Vector3.forward*.64f;
                if(u<climbEnd)
                {
                    float lift=u/climbEnd;
                    if(ladder)
                    {
                        Vector3 foot=CampusWorld.LadderPosition-Vector3.forward*.38f;
                        float step=Mathf.InverseLerp(.12f,1,lift);
                        Player.position=Vector3.Lerp(Vector3.Lerp(low,foot,Ease(0,.12f,lift)),lip,step)
                            +new Vector3(.045f*Mathf.Sin(step*10*Mathf.PI),-.025f*Mathf.Sin(step*20*Mathf.PI),0);
                    }
                    else
                    {
                        Player.position=Vector3.Lerp(low,lip,Ease(0,1,lift));
                        Player.position-=Vector3.up*(.1f*Mathf.Sin(lift*2*Mathf.PI));
                    }
                }
                else if(u<acrossEnd) Player.position=Vector3.Lerp(lip,far,Ease(climbEnd,acrossEnd,u));
                else Player.position=Vector3.Lerp(far,inside,Ease(acrossEnd,1,u));
                float tuck=Ease(climbEnd*.47f,climbEnd,u)*(1-Ease(acrossEnd,1,u));
                float lean=Mathf.Sin(Mathf.InverseLerp(climbEnd,acrossEnd,u)*Mathf.PI);
                eye=Mathf.Lerp(Mathf.Lerp(fromHeight,1.58f,Ease(0,.14f,t)),.88f,tuck)-.09f*lean;
                yaw=Mathf.LerpAngle(fromYaw,outside || (ladder && u<climbEnd)?0:180,Ease(0,.18f,t));
                if(ladder && !outside && u<acrossEnd) yaw=180*(1-Ease(acrossEnd,climbEnd-.12f,u));
                float onLadder=ladder?1-Ease(.54f,.75f,u):0;
                pitch=Mathf.Lerp(fromPitch,18*tuck-23*onLadder,Ease(0,.14f,t));
                roll=lean*7+onLadder*2*Mathf.Sin(u*42);
                PoseTime=u;
            }
            Player.rotation=Quaternion.Euler(0,yaw,0);
            View.transform.localRotation=Quaternion.Euler(pitch,0,roll);
            View.transform.localPosition=Vector3.up*eye;
            hands.Animate(motion,PoseTime);
            if(t<1) return;
            if(motion==StudentPose.Climb && outside) Commit("archive");
            if(motion==StudentPose.Enter)
            {
                motion=StudentPose.Hidden; look=0;
                hands.Hide();
            }
            else FinishMovement();
        }

        void FinishMovement()
        {
            if(locker) session.Claim(locker.Id,false);
            locker=null; waitingForLocker=false; motion=StudentPose.Stand; route=null; PoseTime=0;
            crouch=false; velocity=0;
            controller.height=1.8f; controller.center=Vector3.up*.9f; controller.enabled=true;
            CampusPatrol.AllowPassage(controller);
            View.transform.localPosition=Vector3.up*1.58f;
            View.transform.localRotation=Quaternion.Euler(pitch,0,0);
            hands.Hide();
            SyncHeld();
        }
        internal void CancelMovement()
        {
            EndCut();
            CloseTablet();
            StopPush();
            ReleaseDoor();
            if(motion==StudentPose.UnderDesk) Player.position=returnPoint;
            if(repairing) StopRepair();
            if(locker && !waitingForLocker) Player.position=returnPoint;
            else if(route!=null) Player.position=start;
            if(Busy) FinishMovement();
        }
    }
}
