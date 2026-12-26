using UnityEngine;

namespace LastLecture
{
    internal sealed class RemoteStudent : MonoBehaviour
    {
        public StudentPose Pose { get; private set; }
        public Vector3 Feet => transform.position;
        public int Id { get; private set; }
        internal Footsteps Steps { get; private set; }
        public float Progress => progress;
        Transform model,torso;
        readonly Transform[] arms=new Transform[2], legs=new Transform[2], elbows=new Transform[2], knees=new Transform[2];
        Vector3 target;
        float heading,walk,progress,bend;
        bool first=true;

        internal void Initialize(int id)
        {
            Id=id;
            Steps=gameObject.AddComponent<Footsteps>();
            model=new GameObject("Студент").transform;
            model.SetParent(transform,false);
            var coat=Make(Color.HSVToRGB(.48f+id*.058f,.57f,.44f));
            var trousers=Make(new Color(.1f,.12f,.18f));
            var skin=Make(new Color(.68f,.47f,.33f));
            torso=Joint(model,0,.84f);
            Part(torso,new Vector3(0,.32f,0),new Vector3(.49f,.39f,.34f),coat);
            Part(torso,new Vector3(0,.82f,0),new Vector3(.29f,.165f,.28f),skin);
            Part(torso,new Vector3(0,.91f,-.025f),new Vector3(.31f,.1f,.29f),trousers);
            Part(torso,new Vector3(0,.37f,-.18f),new Vector3(.4f,.31f,.25f),trousers);
            for(int i=0;i<2;i++)
            {
                float s=i==0?-1:1;
                arms[i]=Joint(torso,.258f*s,.52f); legs[i]=Joint(model,.119f*s,.84f);
                knees[i]=Joint(legs[i],0,-.39f); elbows[i]=Joint(arms[i],0,-.315f);
                Part(arms[i],Vector3.down*.15f,new Vector3(.155f,.215f,.16f),coat);
                Part(elbows[i],Vector3.down*.135f,new Vector3(.132f,.193f,.14f),coat);
                Part(elbows[i],Vector3.down*.318f,new Vector3(.112f,.09f,.115f),skin);
                Part(legs[i],Vector3.down*.18f,new Vector3(.208f,.277f,.21f),trousers);
                Part(knees[i],Vector3.down*.18f,new Vector3(.17f,.26f,.18f),trousers);
                var shoe=Part(knees[i],new Vector3(0,-.38f,.06f),new Vector3(.155f,.152f,.136f),trousers);
                shoe.localRotation=Quaternion.Euler(90,0,0);
                Part(torso,new Vector3(s*.056f,.832f,.132f),Vector3.one*.02f,trousers);
            }
        }
        static Transform Joint(Transform parent,float x,float y)
        {
            var p=new GameObject("Сустав").transform; p.SetParent(parent,false);
            p.localPosition=new Vector3(x,y,0);
            return p;
        }
        internal static Material Make(Color c) => new Material(Shader.Find("Standard")){color=c};
        internal static Transform Part(Transform parent,Vector3 position,Vector3 size,Material mat)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(parent,false); g.transform.localPosition=position; g.transform.localScale=size;
            g.GetComponent<Renderer>().sharedMaterial=mat;
            return g.transform;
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
            walk+=Time.deltaTime*9*speed;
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
            torso.localRotation=Quaternion.Euler(Pose==StudentPose.Hold?14:46*bend+9*speed,0,0);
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
                legs[i].localRotation=Quaternion.Euler(thigh,0,0);
                knees[i].localRotation=Quaternion.Euler(knee,0,0);
                arms[i].localRotation=Quaternion.Slerp(arms[i].localRotation,Quaternion.Euler(arm,0,s*5),k);
                elbows[i].localRotation=Quaternion.Euler(elbow,0,0);
            }
        }
    }

    internal sealed class StudentHands
    {
        readonly Transform[] arms=new Transform[2];
        internal StudentHands(Transform view)
        {
            var sleeve=RemoteStudent.Make(new Color(.09f,.14f,.22f));
            var glove=RemoteStudent.Make(new Color(.22f,.19f,.15f));
            for(int i=0;i<2;i++)
            {
                arms[i]=new GameObject("Рука").transform; arms[i].SetParent(view,false);
                var forearm=RemoteStudent.Part(arms[i],Vector3.back*.21f,new Vector3(.116f,.235f,.12f),sleeve);
                forearm.localRotation=Quaternion.Euler(90,0,0);
                RemoteStudent.Part(arms[i],Vector3.back*.053f,new Vector3(.125f,.066f,.122f),sleeve);
                var palm=RemoteStudent.Part(arms[i],Vector3.forward*.025f,new Vector3(.112f,.072f,.067f),glove);
                palm.localRotation=Quaternion.Euler(90,0,0);
                for(int j=0;j<4;j++)
                {
                    var finger=RemoteStudent.Part(arms[i],new Vector3((j-1.5f)*.023f,-.012f,.094f),
                        new Vector3(.023f,.047f,.027f),glove);
                    finger.localRotation=Quaternion.Euler(61,0,0);
                }
                var thumb=RemoteStudent.Part(arms[i],new Vector3((i==0?1:-1)*.056f,-.026f,.044f),new Vector3(.034f,.046f,.035f),glove);
                thumb.localRotation=Quaternion.Euler(53,0,0);
                foreach(var t in arms[i].GetComponentsInChildren<Transform>()) t.gameObject.layer=2;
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
        internal void Hide() { foreach(var arm in arms) arm.gameObject.SetActive(false); }
    }
}
