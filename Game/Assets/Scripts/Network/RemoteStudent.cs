using UnityEngine;

namespace LastLecture
{
    internal sealed class RemoteStudent : MonoBehaviour
    {
        public StudentPose Pose { get; private set; }
        public Vector3 Feet => transform.position;
        internal int Look { get; private set; }
        public int Id { get; private set; }
        internal Footsteps Steps { get; private set; }
        public float Progress => progress;
        Transform model,torso;
        readonly Transform[] arms=new Transform[2], legs=new Transform[2], elbows=new Transform[2], knees=new Transform[2];
        Vector3 target;
        float heading,walk,progress,bend,effort;
        bool first=true;

        internal void Initialize(int id,int look,bool preview=false)
        {
            Id=id;
            if(!preview) Steps=gameObject.AddComponent<Footsteps>();
            model=new GameObject("Студент").transform;
            model.SetParent(transform,false);
            Look=StudentLook.Valid(look);
            var style=StudentLook.Get(Look);
            torso=Joint(model);
            for(int i=0;i<2;i++)
            {
                arms[i]=Joint(torso); legs[i]=Joint(model);
                knees[i]=Joint(legs[i]); elbows[i]=Joint(arms[i]);
            }
            style.Dress(new[]{model,torso,arms[0],arms[1],elbows[0],elbows[1],legs[0],legs[1],knees[0],knees[1]});
        }
        internal void Rest(float time)
        {
            float breath=Mathf.Sin(time*1.8f);
            float sway=Mathf.Sin(time*.94f);
            torso.localRotation=Quaternion.Euler(1.5f+.75f*breath,2.4f*sway,.85f*sway);
            for(int i=0;i<2;i++)
            {
                arms[i].localRotation=Quaternion.Euler(4+(i==0?2:-2)*(1+sway),0,(i==0?1:-1)*(.5f+.5f*breath));
                elbows[i].localRotation=Quaternion.Euler((i==0?-12:-8)-2*breath,0,0);
            }
        }
        static Transform Joint(Transform parent)
        {
            var p=new GameObject("Сустав").transform;
            p.SetParent(parent,false);
            return p;
        }
        internal void SetPose(Vector3 feet,float yaw,StudentPose pose,float phase)
        {
            target=feet; heading=yaw; Pose=pose;
            if(first || (Feet-target).sqrMagnitude>25) transform.position=target;
            first=false;
            model.gameObject.SetActive(pose!=StudentPose.Hidden);
            progress=phase;
        }
        void Update()
        {
            if(first) return;
            float k=1-Mathf.Exp(-16*Time.deltaTime);
            float speed=Mathf.Clamp01((Feet-target).magnitude*5);
            bool pushing=Pose==StudentPose.Push;
            float pressure=pushing?Mathf.SmoothStep(0,1,progress/.17f)*Mathf.SmoothStep(0,1,(.87f-progress)/.31f):0;
            // Sink into the first shove and transfer weight with each short side step.
            float drive=Mathf.Exp(-Mathf.Pow((progress-.2f)/.085f,2));
            effort=Mathf.Lerp(effort,pressure*(.85f+.15f*drive+.05f*Mathf.Cos(2*walk)),k);
            if(pushing) speed=Mathf.Clamp01(speed*5);
            walk+=Time.deltaTime*(pushing?5:9)*speed;
            transform.position=Vector3.Lerp(Feet,target,k);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.Euler(0,heading,0),k);
            bool brace=Pose==StudentPose.Brace;
            bool ladder=Pose==StudentPose.Climb;
            bool climb=ladder && progress<.68f;
            bool vault=Pose==StudentPose.Vault || Pose==StudentPose.Boost || ladder;
            float tuck=vault?Mathf.Clamp01(1.7f-Mathf.Abs(progress-(ladder?.79f:.55f))*(ladder?8:4.4f)):0;
            bool locker=Pose==StudentPose.Enter || Pose==StudentPose.Leave;
            float squat=locker?(Pose==StudentPose.Enter?progress:1-progress):brace || Pose==StudentPose.Duck?1:tuck;
            bend=Mathf.Lerp(bend,squat*(brace?1-progress*.55f:1),k);
            bool prone=Pose==StudentPose.UnderDesk;
            model.localRotation=prone?Quaternion.Euler(90,0,0):Quaternion.identity;
            model.localPosition=prone?new Vector3(0,.32f,-.89f):Vector3.down*(.46f*bend)-Vector3.forward*(.15f*bend);
            model.localPosition+=new Vector3(-.065f,-.092f,-.038f)*effort;
            torso.localRotation=Quaternion.Euler(Pose==StudentPose.Hold?14:46*bend+9*speed+10*effort,4*effort,-32*effort);
            for(int i=0;i<2;i++)
            {
                float s=i==0?1:-1;
                float a=s*Mathf.Sin(walk)*speed*26;
                float step=climb?s*Mathf.Sin(progress*44):0;
                float thigh=Pose==StudentPose.Jump?-46+s*19:climb?-38+step*28:a-66*bend;
                float knee=Pose==StudentPose.Jump?70:climb?51-step*32:112*bend+Mathf.Max(0,a);
                float arm=Pose==StudentPose.Hold?-87:climb?-125-step*30:brace?-91-39*progress:locker?-98: vault?-92+27*tuck:
                    Pose==StudentPose.Carry?-38:Pose==StudentPose.Repair?-68+s*12*Mathf.Sin(Time.time*6):-a;
                float elbow=brace?-63:climb?-25:Pose==StudentPose.Carry?-47:-16;
                arm=Mathf.Lerp(arm,i==1?20:-32,pressure);
                elbow-=pressure*(i==1?52:24);
                thigh-=(i==1?28:12)*effort;
                knee+=(i==1?47:35)*effort;
                legs[i].localRotation=Quaternion.Euler(thigh-a*.65f*pressure,0,(-s*10-a*.42f)*effort);
                knees[i].localRotation=Quaternion.Euler(knee,0,0);
                arms[i].localRotation=Quaternion.Slerp(arms[i].localRotation,Quaternion.Euler(arm,0,s*1.5f),k);
                elbows[i].localRotation=Quaternion.Euler(elbow,0,0);
            }
        }
    }

    internal sealed class StudentHands
    {
        readonly Transform[] arms=new Transform[2];
        internal StudentHands(Transform view)
        {
            var style=StudentLook.Get(StudentLook.Selected);
            for(int i=0;i<2;i++)
            {
                arms[i]=new GameObject("Рука").transform;
                arms[i].SetParent(view,false);
                style.FirstPerson(arms[i],i);
                arms[i].gameObject.layer=2;
            }
            Hide();
        }
        internal void Animate(StudentPose pose,float phase)
        {
            for(int i=0;i<2;i++)
            {
                float s=i==0?-1:1,u=Mathf.Sin(Mathf.PI*phase);
                if(pose==StudentPose.Hold)
                {
                    arms[i].gameObject.SetActive(true);
                    arms[i].localPosition=new Vector3(s*.19f,-.09f+.012f*s*phase*Mathf.Sin(Time.time*26),.34f);
                    arms[i].localRotation=Quaternion.Euler(-28,-s*12,0);
                    continue;
                }
                bool climbing=pose==StudentPose.Climb && phase<.73f;
                bool door=pose==StudentPose.Enter || pose==StudentPose.Leave;
                float stroke=climbing?s*Mathf.Sin(phase*44):0;
                if(climbing) u=Mathf.Clamp01(phase*10);
                float y=climbing?.2f*stroke:door?-.15f:pose==StudentPose.Repair?-.12f:-.22f+.035f*s;
                float reach=door?Mathf.Abs(Mathf.Sin(phase*2*Mathf.PI)):u;
                if(pose==StudentPose.Brace || pose==StudentPose.Carry)
                {
                    reach=1; y=pose==StudentPose.Brace?-.18f+phase*.28f:-.25f;
                }
                arms[i].gameObject.SetActive(true);
                arms[i].localPosition=new Vector3(s*(.19f+.075f*reach),-.54f+reach*(.48f+y),.34f+.18f*reach);
                arms[i].localRotation=Quaternion.Euler(-25-15*stroke,-s*13,pose==StudentPose.Brace?s*150:s*8);
            }
        }
        internal void Pull(Vector3 target,float t)
        {
            var arm=arms[1];
            arm.gameObject.SetActive(true);
            var p=arm.parent.InverseTransformPoint(target);
            float reach=Mathf.SmoothStep(0,1,t/.23f)*Mathf.SmoothStep(0,1,(1-t)/.22f);
            var aim=p*(.52f/Mathf.Max(.18f,p.z));
            arm.localRotation=Quaternion.Euler(-20,-14,12*reach);
            arm.localPosition=Vector3.Lerp(new Vector3(.24f,-.5f,.28f),aim-arm.localRotation*Vector3.forward*.07f,reach);
        }
        internal void Hide() { foreach(var arm in arms) arm.gameObject.SetActive(false); }
    }
}
