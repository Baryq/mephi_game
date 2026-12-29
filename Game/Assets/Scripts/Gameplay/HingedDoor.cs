using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    public sealed class HingedDoor : MonoBehaviour
    {
        static readonly Dictionary<string,HingedDoor> doors=new Dictionary<string,HingedDoor>();
        static Material hardware;
        public static void ResetRegistry()
        {
            doors.Clear();
            if(hardware) Destroy(hardware);
            hardware=null;
        }
        public string Id;
        public static HingedDoor Find(string id) => doors.TryGetValue(id,out var door)?door:null;
        public bool CanEnter(Vector3 feet)
        {
            var p=transform.InverseTransformPoint(feet);
            return IsCabinet && Mathf.Abs(p.y)<.38f && Mathf.Abs(p.x)<1.15f && p.z>.04f && p.z<2.15f;
        }
        public bool IsCabinet;
        public bool Inward, Locked;
        internal bool Heavy;
        internal int Pusher=-1;
        internal const float PushDuration=3f, CheckDuration=.83f;
        internal float PushProgress;
        internal float SwingFraction => angle/105f;
        internal bool Checking => checkTime>0;
        float checkTime;
        int checkedLeaf;
        Quaternion leverRest;
        readonly List<Transform> levers=new();
        internal string Prompt => IsCabinet?(IsOpen?"Закрыть шкаф":"Открыть шкаф"):
            Locked && !Heavy?"Проверить ручку":
            IsOpen?"Закрыть дверь":Heavy?"Толкать · W + E":"Открыть дверь";
        public bool IsOpen { get; private set; }
        internal const float Duration=4;
        internal int Holder=-1;
        internal float Strength,Rest,Forced;
        internal float NextImpact;
        static AudioClip impact;
        internal void Impact()
        {
            if(!impact) impact=Resources.Load<AudioClip>("DoorImpact");
            if(impact) AudioSource.PlayClipAtPoint(impact,transform.position+Vector3.up*1.25f,.9f*CampusGame.EffectLevel);
        }
        internal string Snapshot => $"H|{Id}|{Holder}|{Mathf.CeilToInt(Strength*1000)}|{Mathf.CeilToInt(Rest*1000)}|{Mathf.CeilToInt(Forced*1000)}|{Pusher}|{Mathf.RoundToInt(PushProgress*1000)}|{(Inward?1:0)}";
        internal bool WithinReach(Vector3 feet)
        {
            Vector3 local=transform.InverseTransformPoint(feet);
            return Mathf.Abs(local.y)<(Heavy?.76f:.45f) && Mathf.Abs(local.x-sideOffset)<LeafWidth*.5f+.18f && Mathf.Abs(local.z)<1.36f;
        }
        float width;
        internal HingedDoor OtherLeaf { get; private set; }
        internal bool RightLeaf { get; private set; }
        float LeafWidth => OtherLeaf ? width*.5f : width;
        float sideOffset => OtherLeaf ? (RightLeaf?1:-1)*width*.25f : 0;
        internal Vector3 PassageCenter => transform.TransformPoint(sideOffset,0,0);
        readonly List<Transform> hinges=new List<Transform>();
        GameObject contents;
        float angle;

        static GameObject Part(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            if(parent.TryGetComponent<HingedDoor>(out var door) && door.IsCabinet)
                g.layer=CampusWorld.Furnishings;
            g.name=name; g.transform.SetParent(parent,false);
            g.transform.localPosition=position; g.transform.localScale=size;
            g.GetComponent<Renderer>().sharedMaterial=material;
            return g;
        }

        public static HingedDoor Create(Transform parent,Vector3 position,Quaternion rotation,
            float width,float height,float depth,Material wood,Material metal,string id,bool cabinet,bool battery,
            bool glazed=false,bool inward=false,bool locked=false,bool doubleLeaf=false,bool heavy=false)
        {
            var root=new GameObject(cabinet?"Шкаф":"Дверь аудитории");
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(position,rotation);
            var door=root.AddComponent<HingedDoor>();
            door.enabled=false; // Only animate while the leaves are moving.
            door.width=width;
            door.Heavy=heavy;
            door.Id=id; door.IsCabinet=cabinet; door.Inward=inward; door.Locked=locked; doors[id]=door;
            if(!hardware)
            {
                hardware=new Material(metal);
                hardware.color=new Color(.64f,.66f,.65f);
                hardware.SetFloat("_Glossiness",.65f);
                hardware.SetFloat("_Metallic",.65f);
            }
            if(cabinet)
            {
                Transform t=root.transform;
                Part(t,"Back",new Vector3(0,height/2,-depth),new Vector3(width,height,.06f),wood);
                foreach(int side in new[]{-1,1})
                    Part(t,"Side",new Vector3(side*(width/2-.035f),height/2,-depth/2),
                        new Vector3(.07f,height,depth),wood);
                foreach(float y in new[]{.04f,height*.6f,height-.04f})
                    Part(t,"Shelf",new Vector3(0,y,-depth/2),new Vector3(width,.07f,depth),wood);
                door.contents=new GameObject("Contents");
                door.contents.transform.SetParent(t,false);
                if(battery)
                {
                    var item=new GameObject("Батарейка");
                    item.transform.SetParent(door.contents.transform,false);
                    item.transform.localPosition=new Vector3(0,height*.6f+.04f,-depth*.45f);
                    var a=item.AddComponent<WorldAction>(); a.Kind="battery"; a.Id=id+"-battery";
                    var col=item.AddComponent<BoxCollider>(); col.center=Vector3.up*.12f;
                    col.size=new Vector3(.28f,.24f,.28f);
                    PropModels.Create("battery",item.transform);
                }
                door.contents.SetActive(false);
            }
            bool paired=cabinet || doubleLeaf;
            // Separate network identities keep each leaf's push, latch and recovery independent.
            if(doubleLeaf && !cabinet && !locked)
            {
                var right=new GameObject("Правая створка").AddComponent<HingedDoor>();
                right.transform.SetParent(parent);
                right.transform.SetPositionAndRotation(position,rotation);
                right.enabled=false;
                right.Id=id+"-right-leaf";
                right.Heavy=heavy; right.Inward=inward; right.width=width;
                right.RightLeaf=true;
                right.OtherLeaf=door; door.OtherLeaf=right;
                doors.Add(right.Id,right);
            }
            for(int side=-1;side<=(paired?1:-1);side+=2)
            {
                var owner=side==1 && door.OtherLeaf ? door.OtherLeaf : door;
                var hinge=new GameObject("Hinge").transform;
                hinge.SetParent(owner.transform,false);
                hinge.localPosition=new Vector3(side*width/2,0,0);
                hinge.gameObject.AddComponent<DoorLeaf>();
                owner.hinges.Add(hinge);
                float leaf=paired?width/2:width;
                var panel=Part(hinge,"Door panel",new Vector3(-side*leaf/2,height/2,0),
                    new Vector3(leaf-.018f,height-.025f,.055f),wood);
                // Close the narrow gap between the two action colliders at the centre seam.
                if(paired && heavy) panel.GetComponent<BoxCollider>().size=new Vector3(leaf/(leaf-.018f),1,1);
                if(id.StartsWith("room-",System.StringComparison.Ordinal)) panel.layer=CampusWorld.IndoorFixtures;
                var action=panel.AddComponent<WorldAction>(); action.Door=owner;
                // One draw per material and hinge. Keep the original solid action panel.
                var cube=panel.GetComponent<MeshFilter>().sharedMesh;
                var pieces=new Dictionary<Material,List<CombineInstance>>();
                void Detail(Vector3 p,Vector3 size,Material material)
                {
                    if(!pieces.TryGetValue(material,out var list))
                        pieces.Add(material,list=new List<CombineInstance>());
                    list.Add(new CombineInstance { mesh=cube,transform=Matrix4x4.TRS(p,Quaternion.identity,size) });
                }
                if(cabinet)
                {
                    // Continuous collision, with real viewing slits at seated eye height.
                    panel.GetComponent<Renderer>().enabled=false;
                    float center=-side*leaf/2;
                    Detail(new Vector3(center,.385f,0),new Vector3(leaf-.012f,.75f,.05f),wood);
                    Detail(new Vector3(center,(height+1.04f)/2,0),new Vector3(leaf-.012f,height-1.06f,.05f),wood);
                    for(int i=0;i<4;i++) Detail(new Vector3(center,.77f+i*.09f,0),
                        new Vector3(leaf-.012f,.042f,.055f),metal);
                }
                bool portal=glazed && (id.StartsWith("room-50-201") || id.StartsWith("room-50-204"));
                if(portal)
                {
                    panel.GetComponent<Renderer>().enabled=false;
                    float center=-side*leaf/2;
                    foreach(int edge in new[]{-1,1})
                        Detail(new Vector3(center+edge*(leaf/2-.037f),height/2,0),new Vector3(.074f,height,.08f),wood);
                    foreach(float y in new[]{.06f,.43f,height-.05f})
                        Detail(new Vector3(center,y,0),new Vector3(leaf,.11f,.086f),wood);
                    Detail(new Vector3(center,height/2,0),new Vector3(leaf-.13f,height-.15f,.019f),CampusWorld.EntranceGlass);
                }
                else if(glazed)
                {
                    panel.GetComponent<Renderer>().enabled=false;
                    float center=-side*leaf/2;
                    Detail(new Vector3(center,height*.18f,0),
                        new Vector3(leaf-.02f,height*.36f,.055f),wood);
                    foreach(int edge in new[]{-1,1})
                        Detail(new Vector3(center+edge*(leaf/2-.055f),height/2,0),
                            new Vector3(.11f,height,.065f),wood);
                    foreach(float y in new[]{height*.37f,height-.06f})
                        Detail(new Vector3(center,y,0),new Vector3(leaf,.12f,.07f),wood);
                    Detail(new Vector3(center,height*.68f,0),
                        new Vector3(leaf-.22f,height*.58f,.018f),CampusWorld.EntranceGlass);
                }
                float latch=-side*(leaf-.14f), handleY=height*.48f;
                Transform lever=null;
                if(locked)
                {
                    lever=new GameObject("Ось ручки").transform;
                    lever.SetParent(hinge,false);
                    lever.localPosition=new Vector3(latch,handleY,0);
                    door.levers.Add(lever);
                }
                foreach(int face in new[]{-1,1})
                {
                    if(portal)
                    {
                        foreach(int end in new[]{-1,1})
                            Detail(new Vector3(latch,handleY+end*.15f,face*.078f),new Vector3(.045f,.045f,.11f),hardware);
                        Detail(new Vector3(latch,handleY,face*.13f),new Vector3(.046f,.345f,.046f),hardware);
                        continue;
                    }
                    Detail(new Vector3(latch,handleY,face*.034f),
                        new Vector3(.075f,.30f,.018f),hardware);
                    Detail(new Vector3(latch,handleY,face*.079f),
                        new Vector3(.045f,.045f,.09f),hardware);
                    var offset=new Vector3(cabinet?0:side*.09f,cabinet?.06f:0,face*.12f);
                    var size=cabinet?new Vector3(.045f,.25f,.045f):new Vector3(.23f,.045f,.045f);
                    if(!lever) { Detail(new Vector3(latch,handleY,0)+offset,size,hardware); continue; }
                    var grip=Part(lever,"Рычаг",offset,size,hardware);
                    grip.GetComponent<Collider>().enabled=false;
                    grip.layer=CampusWorld.SmallDetails;
                    grip.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                foreach(var pair in pieces)
                {
                    bool handle=pair.Key==hardware;
                    var part=new GameObject(handle?"Ручка":"Створка");
                    part.transform.SetParent(hinge,false);
                    var mesh=new Mesh();
                    mesh.CombineMeshes(pair.Value.ToArray());
                    mesh.UploadMeshData(true);
                    part.AddComponent<MeshFilter>().sharedMesh=mesh;
                    var renderer=part.AddComponent<MeshRenderer>();
                    renderer.sharedMaterial=pair.Key;
                    if(handle)
                    {
                        part.layer=CampusWorld.SmallDetails;
                        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                    else if(cabinet) part.layer=CampusWorld.Furnishings;
                }
            }
            return door;
        }

        // Keep the solid laboratory facade and its original corridor collision.
        internal static void SealedPanel(GameObject panel,string id,Material trim)
        {
            var slab=panel.transform;
            var root=new GameObject("Замок "+id).transform;
            root.SetParent(slab.parent,false);
            root.SetPositionAndRotation(slab.position-Vector3.up*1.14f,slab.rotation);
            var door=root.gameObject.AddComponent<HingedDoor>();
            door.enabled=false;
            door.Id=id; door.Locked=true; door.width=slab.localScale.x;
            doors[id]=door;
            var leaf=new GameObject("Hinge").transform;
            leaf.SetParent(root,false);
            leaf.gameObject.AddComponent<DoorLeaf>();
            door.hinges.Add(leaf);
            slab.SetParent(leaf,true);
            panel.AddComponent<WorldAction>().Door=door;
            var pivot=new GameObject("Ось ручки").transform;
            pivot.SetParent(leaf,false);
            pivot.localPosition=new Vector3(.074f,1.055f,-.09f);
            pivot.localRotation=Quaternion.Euler(0,180,0);
            door.levers.Add(pivot);
            var grip=Part(pivot,"Рычаг",new Vector3(-.066f,0,.12f),new Vector3(.181f,.031f,.076f),trim);
            grip.layer=CampusWorld.SmallDetails;
            grip.GetComponent<Collider>().enabled=false;
        }

        public void Toggle(CampusGame game)
        {
            if(Holder>=0) { game.Message("Дверь удерживают"); return; }
            if(Forced>0) { game.Message("Патруль прорывается!"); return; }
            if(IsCabinet && game.Session.Occupied(Id)) { game.Message("Шкаф занят"); return; }
            if(Locked || (Heavy && !IsOpen)) { game.TryDoor(this); return; }
            if(game.Session.IsClient && !IsCabinet) { game.Session.RequestToggle(Id); return; }
            game.Commit(IsOpen?"doorClosed":"doorOpen",Id);
        }
        public static void SetState(string id,bool open)
        {
            if(doors.TryGetValue(id,out var door) && door && !door.Locked)
            {
                door.IsOpen=open;
                door.enabled=true;
                if(door.contents) door.contents.SetActive(open);
            }
        }
        internal int NearLever(Vector3 point) => levers.Count==2 &&
            (levers[1].position-point).sqrMagnitude<(levers[0].position-point).sqrMagnitude?1:0;
        internal Vector3 HandlePoint(Vector3 eye)
        {
            var lever=levers[checkedLeaf];
            float face=Vector3.Dot(lever.forward,eye-lever.position)>0?1:-1;
            return lever.TransformPoint(checkedLeaf==0?-.09f:.09f,0,face*.12f);
        }
        internal void Rattle(int leaf)
        {
            if(!Locked || Checking) return;
            checkedLeaf=Mathf.Clamp(leaf,0,levers.Count-1);
            leverRest=levers[checkedLeaf].localRotation;
            checkTime=CheckDuration; enabled=true;
        }
        internal void SetPush(int actor,float progress)
        {
            Pusher=actor; PushProgress=Mathf.Clamp01(progress);
            enabled=true;
            if(actor>=0)
            {
                // Take the load before the latch yields. Keep the halfway angle and duration.
                Rotate(105*Mathf.SmoothStep(0,1,PushProgress));
            }
        }
        internal float ResumeProgress => .5f-Mathf.Sin(Mathf.Asin(1-2*Mathf.Clamp01(SwingFraction))/3);
        // Keep the same leaf and the same contact patch throughout the swing.
        internal void PushFrame(out Vector3 contact,out Vector3 normal,out Vector3 passage)
        {
            var leaf=hinges[0];
            float sign=Inward?-1:1;
            normal=leaf.forward*sign;
            contact=leaf.position+leaf.right*((RightLeaf?-1:1)*LeafWidth*.69f)-normal*.035f;
            passage=transform.forward*sign;
        }

        void Rotate(float degrees)
        {
            angle=degrees;
            float swing=Inward?-angle:angle;
            hinges[0].localRotation=Quaternion.Euler(0,RightLeaf?swing:-swing,0);
            if(hinges.Count==2) hinges[1].localRotation=Quaternion.Euler(0,swing,0);
        }
        bool BlocksReturn(Vector3 feet,float next)
        {
            var p=transform.InverseTransformPoint(feet);
            if(Mathf.Abs(p.y)>1 || Mathf.Abs(p.z)>width+.4f) return false;
            float theta=next*Mathf.Deg2Rad;
            var axis=new Vector2(Mathf.Cos(theta),Mathf.Sin(theta));
            for(int i=0;i<hinges.Count;i++)
            {
                var offset=new Vector2(width*.5f+(RightLeaf || i==1?-p.x:p.x),Inward?-p.z:p.z);
                var near=axis*Mathf.Clamp(Vector2.Dot(offset,axis),0,LeafWidth/hinges.Count);
                if((near-offset).sqrMagnitude<.36f*.36f) return true;
            }
            return false;
        }

        void Update()
        {
            if(Checking)
            {
                float t=CheckDuration-checkTime;
                checkTime=Mathf.Max(0,checkTime-Time.deltaTime);
                if(t<.16f && checkTime<=CheckDuration-.16f)
                    CampusGame.Sound("HandleClick",levers[checkedLeaf].position,.84f);
                float u=Mathf.Clamp01((CheckDuration-checkTime-.17f)/.48f);
                float press=Mathf.Sin(2*Mathf.PI*u);
                levers[checkedLeaf].localRotation=leverRest*Quaternion.Euler(0,0,(checkedLeaf==0?1:-1)*32*press*press);
                if(!Checking) levers[checkedLeaf].localRotation=leverRest;
                return;
            }
            if(Pusher>=0) return;
            float target=IsOpen?105:0;
            float next=Mathf.MoveTowards(angle,target,(IsCabinet?385:220)*Time.deltaTime);
            if(Heavy && next<angle && CampusGame.Instance)
            {
                var game=CampusGame.Instance;
                next=Mathf.Max(next,angle-9);
                if(BlocksReturn(game.Player.position,next)) return;
                foreach(var other in game.Session.Students)
                    if(other && BlocksReturn(other.Feet,next)) return;
            }
            Rotate(next);
            if(angle==target) enabled=false;
        }
    }

    // Marks all geometry that moves with a door hinge.
    public sealed class DoorLeaf : MonoBehaviour { }
}
