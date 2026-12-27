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
        internal string Snapshot => $"H|{Id}|{Holder}|{Mathf.CeilToInt(Strength*1000)}|{Mathf.CeilToInt(Rest*1000)}|{Mathf.CeilToInt(Forced*1000)}";
        internal bool WithinReach(Vector3 feet)
        {
            Vector3 local=transform.InverseTransformPoint(feet);
            return Mathf.Abs(local.y)<.45f && Mathf.Abs(local.x)<width*.5f+.18f && Mathf.Abs(local.z)<1.36f;
        }
        float width;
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
            bool glazed=false,bool inward=false,bool locked=false,bool doubleLeaf=false)
        {
            var root=new GameObject(cabinet?"Шкаф":"Дверь аудитории");
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(position,rotation);
            var door=root.AddComponent<HingedDoor>();
            door.enabled=false; // Only animate while the leaves are moving.
            door.width=width;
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
            for(int side=-1;side<=(paired?1:-1);side+=2)
            {
                var hinge=new GameObject("Hinge").transform;
                hinge.SetParent(root.transform,false);
                hinge.localPosition=new Vector3(side*width/2,0,0);
                hinge.gameObject.AddComponent<DoorLeaf>();
                door.hinges.Add(hinge);
                float leaf=paired?width/2:width;
                var panel=Part(hinge,"Door panel",new Vector3(-side*leaf/2,height/2,0),
                    new Vector3(leaf-.018f,height-.025f,.055f),wood);
                if(id.StartsWith("room-",System.StringComparison.Ordinal)) panel.layer=CampusWorld.IndoorFixtures;
                var action=panel.AddComponent<WorldAction>(); action.Door=door;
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
                if(glazed)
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
                foreach(int face in new[]{-1,1})
                {
                    Detail(new Vector3(latch,handleY,face*.034f),
                        new Vector3(.075f,.30f,.018f),hardware);
                    Detail(new Vector3(latch,handleY,face*.079f),
                        new Vector3(.045f,.045f,.09f),hardware);
                    Detail(new Vector3(latch+(cabinet?0:side*.09f),
                        handleY+(cabinet ? .06f : 0),face*.12f),
                        cabinet?new Vector3(.045f,.25f,.045f):new Vector3(.23f,.045f,.045f),hardware);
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

        public void Toggle(CampusGame game)
        {
            if(Holder>=0) { game.Message("Дверь удерживают"); return; }
            if(Forced>0) { game.Message("Патруль прорывается!"); return; }
            if(IsCabinet && game.Session.Occupied(Id)) { game.Message("Шкаф занят"); return; }
            if(Locked) { game.Message("Центральные двери закрыты"); return; }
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
        void Update()
        {
            float target=IsOpen?105:0;
            angle=Mathf.MoveTowards(angle,target,(IsCabinet?385:220)*Time.deltaTime);
            float swing=Inward?-angle:angle;
            hinges[0].localRotation=Quaternion.Euler(0,-swing,0);
            if(hinges.Count==2) hinges[1].localRotation=Quaternion.Euler(0,swing,0);
            if(angle==target) enabled=false;
        }
    }

    // Marks all geometry that moves with a door hinge.
    public sealed class DoorLeaf : MonoBehaviour { }
}
