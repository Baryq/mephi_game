using UnityEngine;
using static LastLecture.CampusWorld;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        bool leavingDesk,quickCall;
        Light callLight;
        void ReturnToCall()
        {
            var door=HingedDoor.Find("room-"+RollRoom);
            Teleport(door.transform.TransformPoint(.65f,.06f,.64f));
            yaw=door.transform.eulerAngles.y; pitch=15;
            View.transform.localRotation=Quaternion.Euler(pitch,0,0);
            Player.rotation=Quaternion.Euler(0,yaw,0);
            Message("Перекличка  ·  "+RollRoom+"   /   H под парту, Shift тихий шаг");
        }
        float glassDelay, whisperDelay=5;
        int whisper;
        internal bool Calling,Answered;
        internal bool NearBook => Vector3.Distance(Player.position,RollBook)<3.8f;
        internal void TouchBook()
        {
            if(Answered || Visiting) { Take("2-0","book"); return; }
            if(!Calling) session.Signal("start");
            Message("Присядь или спрячься у тетради на 8 секунд");
        }
        internal static void Sound(string clip,Vector3 position,float volume=1)
        {
            var audio=Resources.Load<AudioClip>(clip);
            if(audio) AudioSource.PlayClipAtPoint(audio,position,volume);
        }
        void Haunting(Vector3 p)
        {
            if(Visiting) return;
            if(!callLight && !Answered && Vector3.Distance(p,RollBook)<16)
            {
                callLight=new GameObject("Перекличка").AddComponent<Light>();
                callLight.transform.position=RollBook+Vector3.up*.29f;
                callLight.range=3.1f; callLight.color=new Color(1,.09f,.035f);
            }
            if(callLight)
            {
                if(Answered) Destroy(callLight.gameObject);
                else callLight.intensity=Calling?1.6f+Mathf.Sin(Time.time*6)*1.25f:.94f;
            }
            if(!Power && InBuildingB(p) && (whisperDelay-=Time.deltaTime)<=0)
            {
                bool under=motion==StudentPose.UnderDesk;
                Vector3 side=under?-Player.forward:(whisper%2==0?Player.right:-Player.right);
                Sound(under?"EchoDesk":whisper%2==0?"EchoDoor":"EchoSafe",View.transform.position+side*1.35f,.86f);
                whisper++; whisperDelay=Random.Range(19f,34f);
            }
            if(!holding && !repairing && (motion==StudentPose.Stand || Hidden || motion==StudentPose.UnderDesk)
                && !session.Ladder.Carrying && !session.Ladder.Waiting)
            {
                if(Input.GetKeyDown(KeyCode.T) && Mobile(Equipped)) session.Dial(Equipped);
            }
        }
        internal void CheckGlass(Vector3 before)
        {
            glassDelay-=Time.deltaTime;
            if(Visiting || glassDelay>0 || !controller.isGrounded || (Player.position-before).sqrMagnitude<.000001f) return;
            foreach(var p in Shards)
            {
                if((Player.position-p).sqrMagnitude>.45f) continue;
                glassDelay=.48f; session.Signal("glass");
                Message("Хруст стекла. Даже тихий шаг слышен");
                break;
            }
        }
        internal bool DeskTarget(RaycastHit hit)
        {
            if(hit.distance>2.05f || !(hit.collider is BoxCollider box) || !controller.isGrounded || Busy ||
                session.Ladder.Waiting || session.Ladder.Carrying) return false;
            if(box.name!="Парта" && box.name!="Desk top" && !(box.name=="15 two-seat desks" && box.size.y<.12f)) return false;
            var center=box.transform.TransformPoint(box.center);
            if(Mathf.Abs(center.y-Player.position.y-.76f)>.25f) return false;
            center.y=Player.position.y;
            if(Physics.CheckSphere(center+Vector3.up*.34f,.23f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return false;
            actionHint="H   Под парту";
            if(!Input.GetKeyDown(KeyCode.H)) return false;
            EnterDesk(center);
            return true;
        }
        internal void EnterDesk(Vector3 center)
        {
            returnPoint=Player.position; end=center; leavingDesk=false;
            Begin(StudentPose.UnderDesk,.64f);
            if(!Power && InBuildingB(center)) whisperDelay=Mathf.Min(whisperDelay,2.4f);
        }
        internal void UpdateDesk(float dt)
        {
            float t=PoseTime=Mathf.Clamp01((elapsed+=dt)/duration);
            float slide=Ease(.38f,1,t), lower=Ease(0,.45f,t);
            if(leavingDesk) { slide=Ease(0,.62f,t); lower=1-Ease(.58f,1,t); }
            Player.position=Vector3.Lerp(start,end,slide);
            if(t>=1 && !leavingDesk)
            {
                actionHint=Mobile(Equipped)?"H   Вылезти     /     T   Позвонить":"H   Вылезти";
                yaw+=Input.GetAxis("Mouse X")*1.6f;
                pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*1.3f,-28,28);
                if(Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.E))
                {
                    leavingDesk=true; end=returnPoint; Begin(StudentPose.UnderDesk,.6f);
                    return;
                }
            }
            else pitch=Mathf.LerpAngle(fromPitch,0,Ease(0,.5f,t));
            View.transform.localPosition=Vector3.up*Mathf.Lerp(leavingDesk?1.58f:fromHeight,.33f,lower);
            View.transform.localRotation=Quaternion.Euler(pitch,0,lower*6);
            Player.rotation=Quaternion.Euler(0,yaw,0);
            if(leavingDesk && t>=1) FinishMovement();
        }

        void DrawCall(float c,float h)
        {
            if(Visiting) return;
            bool nearby=Mathf.Abs(Player.position.y)<2.4f && Vector3.Distance(Player.position,RollDoor)<14;
            if(!nearby || Answered) return;
            string line=nearby && !Answered ? (Calling ?
                (!NearBook ? "Вернись к тетради" : session.Interrupted?"Шум или патруль рядом":Pose==StudentPose.Stand?"Ctrl   Присесть   /   H   Под парту":"Сохраняй тишину  ·  "+Mathf.CeilToInt(8-session.Silence)+" с") :
                "ПЕРЕКЛИЧКА   /   "+RollRoom+"    ·    Найди красную тетрадь") : "";
            string hint="ПЕРЕКЛИЧКА   /   "+RollRoom;
            float y=h*.19f;
            ui.Fill(c-253,y,506,line==""?32:62,Fade(Ink,.89f));
            ui.Center(hint,c-250,y,500,30,16,Muted);
            if(line!="") ui.Center(line,c-250,y+27,500,30,18,session.Interrupted?Alarm:Gold,ui.Bold);
            if(Calling && !Answered && nearby) ui.Fill(c-253,y+60,506*session.Silence/8,3,Safe);
        }
    }
}
