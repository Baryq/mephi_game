using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static class CampusWorld
    {
        static Transform root;
        static Material wall, trim, floor, glass, wood, metal, grass, paper, red, glow;
        static readonly List<Light> bLights = new List<Light>();
        static readonly List<Light> otherLights = new List<Light>();

        static Material Mat(Color color, bool emission=false)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = color;
            if (emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*1.5f); }
            return m;
        }
        static Material Tile()
        {
            var m=Mat(Color.white);
            var t=new Texture2D(128,128,TextureFormat.RGBA32,true);
            var rng=new System.Random(42);
            for(int y=0;y<128;y++) for(int x=0;x<128;x++)
            {
                bool seam=x%32<2 || y%32<2;
                float v=seam ? .25f : .43f+(float)rng.NextDouble()*.035f;
                t.SetPixel(x,y,new Color(v*1.03f,v,v*.91f));
            }
            t.Apply(); t.wrapMode=TextureWrapMode.Repeat; t.filterMode=FilterMode.Bilinear;
            m.mainTexture=t; m.mainTextureScale=new Vector2(6,3); return m;
        }

        static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool solid=true)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name=name; g.transform.SetParent(root); g.transform.position=pos; g.transform.localScale=size;
            g.GetComponent<Renderer>().sharedMaterial=mat;
            if(!solid) Object.Destroy(g.GetComponent<Collider>());
            return g;
        }
        static GameObject Action(string name, Vector3 pos, Vector3 size, Material mat, string kind, string id="")
        {
            var g=Box(name,pos,size,mat);
            var a=g.AddComponent<WorldAction>(); a.Kind=kind; a.Id=id;
            return g;
        }
        static void Sign(string text, Vector3 pos, float size, Quaternion rotation)
        {
            var go=new GameObject(text); go.transform.SetParent(root); go.transform.position=pos; go.transform.rotation=rotation;
            var t=go.AddComponent<TextMesh>(); t.text=text; t.fontSize=64; t.characterSize=size/64;
            t.anchor=TextAnchor.MiddleCenter; t.alignment=TextAlignment.Center; t.color=new Color(.9f,.85f,.68f);
        }
        static void Lamp(Vector3 p, bool buildingB)
        {
            Box("Fluorescent housing",p,new Vector3(1.7f,.09f,.34f),metal,false);
            var go=new GameObject("Ceiling light"); go.transform.SetParent(root); go.transform.position=p-Vector3.up*.14f;
            var l=go.AddComponent<Light>(); l.type=LightType.Point; l.range=6.5f; l.intensity=2.2f;
            l.color=new Color(.73f,.82f,.72f); l.shadows=LightShadows.None;
            if(buildingB) { bLights.Add(l); l.enabled=false; } else otherLights.Add(l);
        }
        static void Desk(Vector3 p)
        {
            Box("Desk top",p+Vector3.up*.78f,new Vector3(1.45f,.12f,.72f),wood);
            Box("Desk support",p+new Vector3(-.5f,.38f,0),new Vector3(.12f,.75f,.63f),metal);
            Box("Desk support",p+new Vector3(.5f,.38f,0),new Vector3(.12f,.75f,.63f),metal);
            Box("Chair seat",p+new Vector3(0,.43f,.85f),new Vector3(.48f,.1f,.48f),trim);
            Box("Chair back",p+new Vector3(0,.72f,1.05f),new Vector3(.48f,.5f,.1f),trim);
            Box("Chair leg",p+new Vector3(0,.21f,.85f),new Vector3(.12f,.42f,.12f),metal);
        }

        public static void Build(CampusGame game)
        {
            root=new GameObject("Campus • approximate layout").transform;
            bLights.Clear(); otherLights.Clear();
            wall=Mat(new Color(.49f,.47f,.40f)); trim=Mat(new Color(.17f,.20f,.19f));
            floor=Tile(); glass=Mat(new Color(.12f,.23f,.27f));
            wood=Mat(new Color(.34f,.23f,.13f)); metal=Mat(new Color(.21f,.24f,.24f));
            grass=Mat(new Color(.16f,.21f,.15f)); paper=Mat(new Color(.89f,.82f,.59f));
            red=Mat(new Color(.47f,.13f,.10f)); glow=Mat(new Color(.7f,.8f,.64f),true);
            Box("Ground",new Vector3(0,-.28f,0),new Vector3(120,.5f,100),grass);
            Box("Plaza",new Vector3(0,-.02f,0),new Vector3(78,.12f,36),floor);
            Box("Main approach",new Vector3(0,-.01f,17),new Vector3(8,.12f,16),floor);
            Box("Rear yard",new Vector3(0,-.01f,-20),new Vector3(35,.12f,12),floor);
            for(int i=0;i<18;i++)
            {
                float x=-47+(i%9)*11, z=i<9?43:-43;
                Tree(new Vector3(x,0,z),i);
            }
            Building("Главный корпус",new Vector3(0,0,29),4,false,0);
            Building("Корпус А",new Vector3(-29,0,0),4,false,1);
            Building("Корпус Б",new Vector3(29,0,0),4,true,2);
            Building("Корпус 50",new Vector3(0,0,-32),2,false,3);
            for(int x=-18;x<=18;x+=9)
            {
                Box("Planter",new Vector3(x,.23f,-11),new Vector3(3,.45f,1.5f),trim);
                Box("Bench",new Vector3(x,.48f,13),new Vector3(2,.16f,.6f),wood);
            }
            Box("Checkpoint booth",new Vector3(-5,1.45f,-17),new Vector3(3,2.9f,3),wall);
            Box("Booth window",new Vector3(-5,1.9f,-15.47f),new Vector3(2,1.1f,.06f),glass,false);
            Action("Exit gate",new Vector3(0,1.1f,-18),new Vector3(4,2.2f,.25f),red,"exit");
            Sign("ВЫХОД",new Vector3(0,2.7f,-17.8f),.65f,Quaternion.Euler(0,180,0));
            Action("Generator",new Vector3(49,.85f,-9),new Vector3(1.5f,1.7f,1),metal,"power");
            Sign("ГЕНЕРАТОР",new Vector3(49,2.1f,-8.4f),.45f,Quaternion.identity);
            Action("Ladder pickup",new Vector3(0,.48f,-12),new Vector3(.65f,.85f,.4f),metal,"ladder");
            Sign("СТРЕМЯНКА",new Vector3(0,1.3f,-11.8f),.4f,Quaternion.identity);
            // A marker on the B stair tower leads to the upper landing.
            Box("Ladder position",new Vector3(43,.07f,7),new Vector3(2,.08f,2),red,false);
            var sun=new GameObject("Night sky light"); sun.transform.SetParent(root);
            var light=sun.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=.22f;
            light.color=new Color(.55f,.65f,.79f); light.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(35,-25,0);
            RenderSettings.ambientLight=new Color(.17f,.19f,.22f);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.095f,.12f,.14f);
            RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.018f;
            RenderSettings.skybox=null;
            var patrols=new [] {new Vector3(0,0,29),new Vector3(-29,0,0),new Vector3(29,0,0),new Vector3(0,0,-32)};
            for(int i=0;i<patrols.Length;i++) CampusPatrol.Create(patrols[i],false,i);
            CampusPatrol.Create(new Vector3(0,0,-8),true,4);
            CombineStaticGeometry();
        }

        static void CombineStaticGeometry()
        {
            var groups=new Dictionary<(Material,int,int),List<MeshFilter>>();
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                var renderer=filter.GetComponent<MeshRenderer>();
                if(!renderer || filter.GetComponent<WorldAction>()) continue;
                Vector3 p=filter.transform.position;
                var key=(renderer.sharedMaterial,Mathf.FloorToInt(p.x/20),Mathf.FloorToInt(p.z/20));
                if(!groups.TryGetValue(key,out var list)) groups[key]=list=new List<MeshFilter>();
                list.Add(filter);
            }
            foreach(var pair in groups)
            {
                if(pair.Value.Count<2) continue;
                var instances=new CombineInstance[pair.Value.Count];
                for(int i=0;i<instances.Length;i++)
                {
                    var filter=pair.Value[i];
                    instances[i].mesh=filter.sharedMesh;
                    instances[i].transform=filter.transform.localToWorldMatrix;
                    filter.GetComponent<MeshRenderer>().enabled=false;
                }
                var mesh=new Mesh { indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
                mesh.CombineMeshes(instances,true,true);
                var go=new GameObject("Static geometry"); go.transform.SetParent(root,false);
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=pair.Key.Item1;
            }
        }

        static void Building(string name, Vector3 c, int floors, bool b, int index)
        {
            const float h=3.4f;
            float[] rooms={-9,-4.5f,4.5f,9};
            int[][] bookFloors={new [] {0,2,3},new [] {0,1,3},new [] {0,1,2}};
            for(int f=0;f<floors;f++)
            {
                float y=f*h;
                Box(name+" floor",c+new Vector3(0,y-.09f,0),new Vector3(24,.18f,12),floor);
                Box(name+" ceiling",c+new Vector3(0,y+h-.08f,0),new Vector3(24,.16f,12),wall);
                foreach(int side in new [] {-1,1})
                    Box("Facade band",c+new Vector3(0,y+3.18f,side*6.16f),new Vector3(24,.18f,.18f),trim,false);
                if(index==0 && f==0)
                {
                    foreach(int x in new [] {-2,2})
                    {
                        Box("Lobby column",c+new Vector3(x,1.65f,-4),new Vector3(.5f,3.3f,.5f),wall);
                        Box("Exhibition panel",c+new Vector3(x,1.7f,-4.28f),new Vector3(.46f,1.7f,.06f),glass,false);
                    }
                }
                foreach(int side in new [] {-1,1})
                {
                    // Exterior walls leave a ground-floor central entrance.
                    if(f==0)
                    {
                        foreach(int s in new [] {-1,1})
                            Box("Facade",c+new Vector3(s*6.8f,y+h/2,side*6),new Vector3(10.4f,h,.24f),wall);
                        Box("Entrance lintel",c+new Vector3(0,y+3.03f,side*6),new Vector3(3.2f,.75f,.24f),wall);
                    }
                    else Box("Facade",c+new Vector3(0,y+h/2,side*6),new Vector3(24,h,.24f),wall);
                    foreach(float x in rooms)
                    {
                        Box("Window",c+new Vector3(x,y+1.9f,side*6.14f),new Vector3(2.5f,1.4f,.06f),glass,false);
                        // Door opening in corridor partition.
                        foreach(int s in new [] {-1,1})
                            Box("Door jamb wall",c+new Vector3(x+s*1.45f,y+h/2,side*1.55f),new Vector3(1.6f,h,.18f),wall);
                        Box("Door lintel",c+new Vector3(x,y+2.9f,side*1.55f),new Vector3(1.3f,1,.18f),wall);
                        Box("Room partition",c+new Vector3(x-2.2f,y+h/2,side*3.8f),new Vector3(.16f,h,4.4f),wall);
                        Desk(c+new Vector3(x,y,side*4.25f));
                        if(index==0 && x==9 && side==1)
                        {
                            Box("Blackboard",c+new Vector3(x,y+1.9f,5.84f),new Vector3(3.2f,1.2f,.07f),trim,false);
                        }
                        if(x==-4.5f)
                            Box("Exhibition display",c+new Vector3(x,y+1.8f,side*5.82f),new Vector3(1.7f,1.1f,.06f),glass,false);
                    }
                    for(int x=-10;x<=10;x+=5) Lamp(c+new Vector3(x,y+h-.2f,side*.6f),b);
                }
                // End walls. The east opening connects to the stair tower.
                Box("West wall",c+new Vector3(-12,y+h/2,0),new Vector3(.24f,h,12),wall);
                foreach(int s in new [] {-1,1})
                    Box("East wall",c+new Vector3(12,y+h/2,s*3.6f),new Vector3(.24f,h,4.8f),wall);
                Box("East lintel",c+new Vector3(12,y+3,0),new Vector3(.24f,.8f,2.4f),wall);
                Box("Stair access",c+new Vector3(13.2f,y-.09f,0),new Vector3(2.4f,.18f,12),floor);
                if(index<3 && System.Array.IndexOf(bookFloors[index],f)>=0)
                {
                    Action("Notebook",c+new Vector3(rooms[(index+f)%4],y+.91f,4.15f),new Vector3(.35f,.08f,.48f),red,"book",index+"-"+f);
                }
                if(index==1)
                {
                    Action("Washroom",c+new Vector3(-9,y+.55f,-4),new Vector3(.65f,1.1f,.7f),paper,"toilet");
                    Sign("WC",c+new Vector3(-9,y+2.4f,-1.7f),.42f,Quaternion.identity);
                }
                if(f>=floors-1) continue;
                int dir=f%2==0?1:-1;
                float lane=f%2==0?15.7f:18.2f;
                Box("Stair landing",c+new Vector3(16.4f,y+h-.09f,dir*5.45f),new Vector3(7,.18f,1.1f),floor);
                if(b && f==0)
                {
                    for(int r=0;r<7;r++)
                    {
                        var rubble=Box("Blocked stairs",c+new Vector3(15.7f+(r%2)*.5f,.3f+(r%3)*.25f,-3+r*.65f),new Vector3(1.5f,.6f,1),wall);
                        rubble.transform.Rotate(0,r*23,0);
                    }
                    continue;
                }
                for(int s=0;s<18;s++)
                {
                    float z=dir*(-4.9f+(s+.5f)*9.8f/18);
                    float top=y+(s+1)*h/18;
                    Box("Stair tread",c+new Vector3(lane,top-.12f,z),new Vector3(1.8f,.24f,9.8f/18+.02f),floor);
                }
            }
            Sign(name,c+new Vector3(0,3,-6.2f),.52f,Quaternion.identity);
            // Loose pages can be found in classrooms and in building 50.
            if(index==3)
            {
                for(int n=0;n<6;n++)
                {
                    Vector3 pos=n<4?c+new Vector3(rooms[n],.92f,-4.2f):
                        new Vector3(n==4?-12:12,.16f,-15);
                    Action("Loose page",pos,new Vector3(.28f,.035f,.38f),paper,"page","50-"+n);
                }
            }
            if(index<3)
            {
                for(int n=0;n<4;n++)
                    Action("Loose page",c+new Vector3(rooms[n],n*h+.92f,-4.2f),
                        new Vector3(.28f,.035f,.38f),paper,"page",index+"-page-"+n);
            }
        }

        static void Tree(Vector3 p,int seed)
        {
            Box("Tree trunk",p+Vector3.up*1.4f,new Vector3(.38f,2.8f,.38f),wood);
            for(int k=0;k<3;k++)
            {
                var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                g.name="Tree canopy"; g.transform.SetParent(root);
                g.transform.position=p+new Vector3(Mathf.Sin(seed+k*2)*.7f,3.5f+k*.85f,Mathf.Cos(seed+k*2)*.7f);
                g.transform.localScale=new Vector3(3.4f-k*.5f,2.5f,3.4f-k*.5f);
                g.GetComponent<Renderer>().sharedMaterial=grass;
                Object.Destroy(g.GetComponent<Collider>());
            }
        }

        public static void PlaceLadder(Vector3 p)
        {
            Box("Ladder rail",p+new Vector3(-.38f,1.8f,0),new Vector3(.1f,3.6f,.12f),metal);
            Box("Ladder rail",p+new Vector3(.38f,1.8f,0),new Vector3(.1f,3.6f,.12f),metal);
            for(int i=1;i<=9;i++) Box("Rung",p+Vector3.up*(i*.36f),new Vector3(.8f,.09f,.1f),metal);
            Action("Climb",p+new Vector3(0,1.4f,.16f),new Vector3(.65f,2.8f,.12f),metal,"climb");
        }
        public static void SetPower()
        {
            foreach(var l in bLights) if(l) l.enabled=true;
        }
    }
}
