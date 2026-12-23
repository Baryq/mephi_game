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
        public bool IsCabinet;
        public bool Inward, Locked;
        public bool IsOpen { get; private set; }
        readonly List<Transform> hinges=new List<Transform>();
        GameObject contents;
        float angle;

        static GameObject Part(Transform parent,string name,Vector3 position,Vector3 size,Material material,bool solid=true)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name=name; g.transform.SetParent(parent,false);
            g.transform.localPosition=position; g.transform.localScale=size;
            g.GetComponent<Renderer>().sharedMaterial=material;
            if(!solid) Destroy(g.GetComponent<Collider>());
            return g;
        }

        public static HingedDoor Create(Transform parent,Vector3 position,Quaternion rotation,
            float width,float height,float depth,Material wood,Material metal,string id,bool cabinet,bool battery,
            bool glazed=false,bool inward=false,bool locked=false)
        {
            var root=new GameObject(cabinet?"Шкаф":"Дверь аудитории");
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(position,rotation);
            var door=root.AddComponent<HingedDoor>();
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
                foreach(float y in new[]{.04f,height*.34f,height*.68f,height-.04f})
                    Part(t,"Shelf",new Vector3(0,y,-depth/2),new Vector3(width,.07f,depth),wood);
                door.contents=new GameObject("Contents");
                door.contents.transform.SetParent(t,false);
                if(battery)
                {
                    var item=new GameObject("Батарейка");
                    item.transform.SetParent(door.contents.transform,false);
                    item.transform.localPosition=new Vector3(0,height*.34f+.04f,-depth*.45f);
                    var a=item.AddComponent<WorldAction>(); a.Kind="battery"; a.Id=id+"-battery";
                    var col=item.AddComponent<BoxCollider>(); col.center=Vector3.up*.12f;
                    col.size=new Vector3(.28f,.24f,.28f);
                    PropModels.Create("battery",item.transform);
                }
                door.contents.SetActive(false);
            }
            for(int side=-1;side<=1;side+=2)
            {
                var hinge=new GameObject("Hinge").transform;
                hinge.SetParent(root.transform,false);
                hinge.localPosition=new Vector3(side*width/2,0,0);
                hinge.gameObject.AddComponent<DoorLeaf>();
                door.hinges.Add(hinge);
                float leaf=width/2;
                var panel=Part(hinge,"Door panel",new Vector3(-side*leaf/2,height/2,0),
                    new Vector3(leaf-.018f,height-.025f,.055f),wood);
                var action=panel.AddComponent<WorldAction>(); action.Door=door;
                if(glazed)
                {
                    panel.GetComponent<Renderer>().enabled=false;
                    float center=-side*leaf/2;
                    Part(hinge,"Lower door panel",new Vector3(center,height*.18f,0),
                        new Vector3(leaf-.02f,height*.36f,.055f),wood,false);
                    foreach(int edge in new[]{-1,1})
                        Part(hinge,"Door stile",new Vector3(center+edge*(leaf/2-.055f),height/2,0),
                            new Vector3(.11f,height,.065f),wood,false);
                    foreach(float y in new[]{height*.37f,height-.06f})
                        Part(hinge,"Door rail",new Vector3(center,y,0),new Vector3(leaf,.12f,.07f),wood,false);
                    Part(hinge,"Door glass",new Vector3(center,height*.68f,0),
                        new Vector3(leaf-.22f,height*.58f,.018f),CampusWorld.EntranceGlass,false);
                }
                float latch=-side*(leaf-.14f), handleY=height*.48f;
                foreach(int face in new[]{-1,1})
                {
                    Part(hinge,"Handle plate",new Vector3(latch,handleY,face*.034f),
                        new Vector3(.075f,.30f,.018f),hardware,false);
                    Part(hinge,"Handle stem",new Vector3(latch,handleY,face*.079f),
                        new Vector3(.045f,.045f,.09f),hardware,false);
                    Part(hinge,"Handle grip",new Vector3(latch+(cabinet?0:side*.09f),
                        handleY+(cabinet ? .06f : 0),face*.12f),
                        cabinet?new Vector3(.045f,.25f,.045f):new Vector3(.23f,.045f,.045f),hardware,false);
                }
            }
            return door;
        }

        public void Toggle(CampusGame game)
        {
            if(Locked) { game.Message("Центральные двери закрыты"); return; }
            game.Commit(IsOpen?"doorClosed":"doorOpen",Id);
        }
        public static void SetState(string id,bool open)
        {
            if(doors.TryGetValue(id,out var door) && door && !door.Locked)
            {
                door.IsOpen=open;
                if(door.contents) door.contents.SetActive(open);
            }
        }
        void Update()
        {
            angle=Mathf.MoveTowards(angle,IsOpen?105:0,220*Time.deltaTime);
            if(hinges.Count==2)
            {
                float swing=Inward?-angle:angle;
                hinges[0].localRotation=Quaternion.Euler(0,-swing,0);
                hinges[1].localRotation=Quaternion.Euler(0,swing,0);
            }
        }
    }

    // Marks all geometry that moves with a door hinge.
    public sealed class DoorLeaf : MonoBehaviour { }
}
