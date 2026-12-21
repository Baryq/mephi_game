using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static class CampusWorld
    {
        static Transform root;
        static Matrix4x4 frame=Matrix4x4.identity;
        static Material wall, trim, floor, paving, glass, wood, metal, grass, paper, red, glow;
        static readonly List<Light> bLights = new List<Light>();
        static readonly List<Renderer> bPanels = new List<Renderer>();
        static readonly List<Light> otherLights = new List<Light>();
        static Light skyLight;
        static bool blackout;

        static Material Mat(Color color, bool emission=false)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = color;
            if (emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*1.5f); }
            return m;
        }
        static Material Surface(string name, Vector2 scale)
        {
            var m=Mat(Color.white);
            m.mainTexture=Resources.Load<Texture2D>("Surfaces/"+name+"_color");
            m.mainTextureScale=scale;
            var normal=Resources.Load<Texture2D>("Surfaces/"+name+"_normal");
            if(normal) { m.SetTexture("_BumpMap",normal); m.EnableKeyword("_NORMALMAP"); m.SetFloat("_BumpScale",.65f); }
            return m;
        }
        static Material Tile()
        {
            var m=Mat(Color.white);
            var t=new Texture2D(256,256,TextureFormat.RGBA32,true);
            var rng=new System.Random(42);
            float[,] shades=new float[8,8];
            for(int y=0;y<8;y++) for(int x=0;x<8;x++) shades[x,y]=.53f+(float)rng.NextDouble()*.17f;
            for(int y=0;y<256;y++) for(int x=0;x<256;x++)
            {
                bool seam=x%32<2 || y%32<2;
                float v=seam ? .28f : shades[x/32,y/32]+((float)rng.NextDouble()-.5f)*.075f;
                t.SetPixel(x,y,new Color(v*1.04f,v,v*.91f));
            }
            t.Apply(); t.wrapMode=TextureWrapMode.Repeat; t.filterMode=FilterMode.Bilinear;
            m.mainTexture=t; m.mainTextureScale=new Vector2(8,2); return m;
        }

        static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool solid=true)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name=name; g.transform.SetParent(root); g.transform.position=frame.MultiplyPoint3x4(pos);
            g.transform.rotation=frame.rotation; g.transform.localScale=size;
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
            var go=new GameObject(text); go.transform.SetParent(root); go.transform.position=frame.MultiplyPoint3x4(pos); go.transform.rotation=frame.rotation*rotation;
            var t=go.AddComponent<TextMesh>(); t.text=text; t.fontSize=64; t.characterSize=size/64;
            t.anchor=TextAnchor.MiddleCenter; t.alignment=TextAlignment.Center; t.color=new Color(.9f,.85f,.68f);
        }
        static void Lamp(Vector3 p, bool buildingB)
        {
            Box("Fluorescent housing",p,new Vector3(1.7f,.09f,.34f),metal,false);
            var panel=Box("Fluorescent panel",p-Vector3.up*.055f,new Vector3(1.5f,.025f,.27f),buildingB?metal:glow,false);
            if(buildingB) bPanels.Add(panel.GetComponent<Renderer>());
            var go=new GameObject("Ceiling light"); go.transform.SetParent(root); go.transform.position=frame.MultiplyPoint3x4(p-Vector3.up*.14f);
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
            frame=Matrix4x4.identity;
            root=new GameObject("Campus • approximate layout").transform;
            bLights.Clear(); bPanels.Clear(); otherLights.Clear();
            wall=Surface("concrete",new Vector2(3,2)); trim=Mat(new Color(.17f,.20f,.19f));
            paving=Surface("concrete_floor_01",new Vector2(6,3)); floor=Tile(); glass=Mat(new Color(.12f,.23f,.27f));
            wood=Surface("wooden_floor_01",Vector2.one); metal=Mat(new Color(.21f,.24f,.24f));
            grass=Mat(new Color(.16f,.21f,.15f)); paper=Mat(new Color(.89f,.82f,.59f));
            red=Mat(new Color(.47f,.13f,.10f)); glow=Mat(new Color(.7f,.8f,.64f),true);
            Box("Ground",new Vector3(0,-.28f,0),new Vector3(120,.5f,100),grass);
            Box("Plaza",new Vector3(0,-.02f,0),new Vector3(78,.12f,36),paving);
            Box("Main approach",new Vector3(0,-.01f,37),new Vector3(48,.12f,22),paving);
            Box("Rear yard",new Vector3(0,-.01f,-20),new Vector3(35,.12f,12),paving);
            for(int i=0;i<18;i++)
            {
                float x=-47+(i%9)*11, z=i<9?43:-43;
                Tree(new Vector3(x,0,z),i);
            }
            Building("Главный корпус",new Vector3(0,0,23),4,false,0);
            frame=Matrix4x4.TRS(new Vector3(-33,0,3),Quaternion.Euler(0,90,0),Vector3.one);
            Building("Корпус А",Vector3.zero,4,false,1);
            frame=Matrix4x4.TRS(new Vector3(33,0,3),Quaternion.Euler(0,90,0),Vector3.one);
            Building("Корпус Б",Vector3.zero,4,true,2);
            frame=Matrix4x4.identity;
            Building("Корпус 50",new Vector3(0,0,-17),2,false,3);
            foreach(int x in new [] {-24,24})
            {
                int s=x<0?-1:1;
                Bridge(new Vector3(s*25.5f,3.4f,23),3.4f,true);
                Bridge(new Vector3(s*23.5f,3.4f,-17),7.4f,true);
            }
            Courtyard50();
            for(int s=0;s<3;s++)
                Box("Main entrance step",new Vector3(0,.045f*(3-s),29.3f+s*.65f),new Vector3(5.5f,.09f*(3-s),.7f),floor);
            Box("Entrance canopy",new Vector3(0,3.05f,29.8f),new Vector3(6,.22f,2),trim);
            Sign("ГЛАВНЫЙ КОРПУС",new Vector3(0,3.35f,30.85f),.62f,Quaternion.Euler(0,180,0));
            for(int x=-18;x<=18;x+=9)
            {
                if(x==0) continue;
                Box("Planter",new Vector3(x,.23f,-11),new Vector3(3,.45f,1.5f),trim);
                Box("Bench",new Vector3(x,.48f,13),new Vector3(2,.16f,.6f),wood);
            }
            Box("Checkpoint booth",new Vector3(-5,1.45f,49),new Vector3(3,2.9f,3),wall);
            Box("Booth window",new Vector3(-5,1.9f,47.47f),new Vector3(2,1.1f,.06f),glass,false);
            Action("Exit gate",new Vector3(0,1.25f,49),new Vector3(4,.25f,.25f),red,"exit");
            Sign("ВЫХОД",new Vector3(0,2.7f,48.8f),.65f,Quaternion.identity);
            Action("Generator",new Vector3(49,.85f,-9),new Vector3(1.5f,1.7f,1),metal,"power");
            Sign("ГЕНЕРАТОР",new Vector3(49,2.1f,-8.4f),.45f,Quaternion.identity);
            Pickup("ladder",new Vector3(7,.1f,41), "Стремянка");
            Pickup("battery",new Vector3(-5,.1f,40), "battery-1");
            Pickup("battery",new Vector3(8,.1f,-19), "battery-2");
            // A marker on the B stair tower leads to the upper landing.
            Box("Ladder position",new Vector3(40.2f,.07f,3),new Vector3(2,.08f,2),red,false);
            var sun=new GameObject("Night sky light"); sun.transform.SetParent(root);
            var light=sun.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=.22f;
            skyLight=light; blackout=false;
            light.color=new Color(.55f,.65f,.79f); light.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(35,-25,0);
            RenderSettings.ambientLight=new Color(.17f,.19f,.22f);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.095f,.12f,.14f);
            RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.018f;
            RenderSettings.skybox=null;
            var patrols=new [] {new Vector3(0,0,23),new Vector3(-33,0,3),new Vector3(33,0,3),new Vector3(0,0,-17)};
            for(int i=0;i<patrols.Length;i++) CampusPatrol.Create(patrols[i],false,i);
            CampusPatrol.Create(new Vector3(0,0,35),true,4);
            CombineStaticGeometry();
        }

        static void CombineStaticGeometry()
        {
            var groups=new Dictionary<(Material,int,int),List<MeshFilter>>();
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                var renderer=filter.GetComponent<MeshRenderer>();
                if(!renderer || filter.GetComponentInParent<WorldAction>() || filter.name=="Fluorescent panel") continue;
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
            float width=index==3?40:48;
            float half=width/2;
            float[] rooms=new float[] {-20,-16,-11,-6,6,11,16,20};
            int[][] bookFloors={new [] {0,2,3},new [] {0,1,3},new [] {0,1,2}};
            for(int f=0;f<floors;f++)
            {
                float y=f*h;
                Box(name+" floor",c+new Vector3(0,y-.09f,0),new Vector3(width,.18f,12),floor);
                Box(name+" ceiling",c+new Vector3(0,y+h-.08f,0),new Vector3(width,.16f,12),wall);
                foreach(int side in new [] {-1,1})
                    Box("Facade band",c+new Vector3(0,y+3.18f,side*6.16f),new Vector3(width,.18f,.18f),trim,false);
                if(index==0 && f==0)
                {
                    foreach(int x in new [] {-2,2})
                    {
                        Box("Lobby column",c+new Vector3(x,1.65f,-4),new Vector3(.5f,3.3f,.5f),wall);
                        Box("Exhibition panel",c+new Vector3(x,1.7f,-4.28f),new Vector3(.46f,1.7f,.06f),glass,false);
                        Box("Lobby column",c+new Vector3(x,1.65f,4),new Vector3(.6f,3.3f,.6f),wall);
                        Box("Display frame",c+new Vector3(x,1.7f,4.32f),new Vector3(.56f,1.8f,.08f),metal,false);
                        Box("Display header",c+new Vector3(x,2.38f,4.37f),new Vector3(.49f,.31f,.04f),glass,false);
                        for(int row=0;row<4;row++)
                            Box("Display sheet",c+new Vector3(x,2.05f-row*.28f,4.37f),new Vector3(.43f,.19f,.04f),paper,false);
                    }
                }
                foreach(int side in new [] {-1,1})
                {
                    var openings=new List<float>();
                    if(f==0) openings.Add(0);
                    if(index==3 && side==-1) { openings.Add(-16); openings.Add(16); }
                    bool innerWing=(index==1 && side==1) || (index==2 && side==-1);
                    if(f==1 && innerWing) { openings.Add(-20); openings.Add(20); }
                    int towerSide=index==1?-1:1;
                    if(side==towerSide && (f>0 || index==0)) openings.Add(index==0?12:0);
                    openings.Sort();
                    float edge=-half;
                    foreach(float opening in openings)
                    {
                        float end=opening-1.6f;
                        if(end>edge) Box("Facade",c+new Vector3((edge+end)/2,y+h/2,side*6),new Vector3(end-edge,h,.24f),wall);
                        Box("Entrance lintel",c+new Vector3(opening,y+3.03f,side*6),new Vector3(3.2f,.75f,.24f),wall);
                        edge=opening+1.6f;
                    }
                    if(edge<half) Box("Facade",c+new Vector3((edge+half)/2,y+h/2,side*6),new Vector3(half-edge,h,.24f),wall);
                    foreach(float x in rooms)
                    {
                        bool portal=f==1 && innerWing && Mathf.Abs(x)==20;
                        if(!portal)
                        {
                            Box("Window frame",c+new Vector3(x,y+1.9f,side*6.15f),new Vector3(2.7f,1.6f,.09f),metal,false);
                            Box("Window",c+new Vector3(x,y+1.9f,side*6.21f),new Vector3(2.5f,1.4f,.06f),glass,false);
                            Box("Mullion",c+new Vector3(x,y+1.9f,side*6.26f),new Vector3(.06f,1.4f,.04f),metal,false);
                        }
                        // Door opening in corridor partition.
                        foreach(int s in new [] {-1,1})
                            Box("Door jamb wall",c+new Vector3(x+s*1.45f,y+h/2,side*1.55f),new Vector3(1.6f,h,.18f),wall);
                        Box("Door lintel",c+new Vector3(x,y+2.9f,side*1.55f),new Vector3(1.3f,1,.18f),wall);
                        if(!portal) Box("Room partition",c+new Vector3(x-2.2f,y+h/2,side*3.8f),new Vector3(.16f,h,4.4f),wall);
                        if(!portal && !(index==3 && Mathf.Abs(x)==16 && side==-1) && !(index==1 && x==-20 && side==-1))
                            Desk(c+new Vector3(x,y,side*4.25f));
                        if((int)x%2==0 && !portal)
                        {
                            Box("Radiator",c+new Vector3(x,y+.42f,side*5.72f),new Vector3(1.3f,.55f,.18f),paper);
                            for(int fin=0;fin<4;fin++)
                                Box("Radiator fin",c+new Vector3(x-.48f+fin*.32f,y+.42f,side*5.60f),new Vector3(.07f,.47f,.08f),metal,false);
                        }
                        if(x==6 && !portal)
                        {
                            Box("Cabinet",c+new Vector3(x+.8f,y+.9f,side*3),new Vector3(.8f,1.8f,.42f),wood);
                            Box("Cabinet handle",c+new Vector3(x+.8f,y+1,side*2.76f),new Vector3(.06f,.3f,.06f),metal,false);
                        }
                        if(index==0 && x==9 && side==1)
                        {
                            Box("Blackboard",c+new Vector3(x,y+1.9f,5.84f),new Vector3(3.2f,1.2f,.07f),trim,false);
                        }
                        if(x==-4.5f)
                            Box("Exhibition display",c+new Vector3(x,y+1.8f,side*5.82f),new Vector3(1.7f,1.1f,.06f),glass,false);
                    }
                    for(float x=-half+2;x<half;x+=5) Lamp(c+new Vector3(x,y+h-.2f,side*.6f),b);
                }
                foreach(int end in new [] {-1,1})
                {
                    if((index==0 || index==3) && f==1)
                    {
                        foreach(int s in new [] {-1,1})
                            Box("End wall",c+new Vector3(end*half,y+h/2,s*3.6f),new Vector3(.24f,h,4.8f),wall);
                        Box("End lintel",c+new Vector3(end*half,y+3,0),new Vector3(.24f,.8f,2.4f),wall);
                    }
                    else Box("End wall",c+new Vector3(end*half,y+h/2,0),new Vector3(.24f,h,12),wall);
                }
                if(index<3 && System.Array.IndexOf(bookFloors[index],f)>=0)
                {
                    Action("Notebook",c+new Vector3(rooms[(index+f)%4],y+.91f,4.15f),new Vector3(.35f,.08f,.48f),red,"book",index+"-"+f);
                }
                if(index==1)
                {
                    Washroom(c+new Vector3(-20,y,0));
                }
                Matrix4x4 previous=frame;
                int ts=index==1?-1:1;
                frame=previous*Matrix4x4.TRS(c+new Vector3(index==0?12:0,0,-6*ts),Quaternion.Euler(0,-90*ts,0),Vector3.one);
                Box("Stair access",new Vector3(13.2f,y-.09f,0),new Vector3(2.4f,.18f,12),floor);
                if(f>=floors-1) { frame=previous; continue; }
                int dir=f%2==0?1:-1;
                float lane=f%2==0?15.7f:18.2f;
                Box("Stair landing",new Vector3(16.4f,y+h-.09f,dir*5.45f),new Vector3(7,.18f,1.1f),floor);
                if(b && f==0)
                {
                    for(int r=0;r<7;r++)
                    {
                        var rubble=Box("Blocked stairs",new Vector3(15.7f+(r%2)*.5f,.3f+(r%3)*.25f,-3+r*.65f),new Vector3(1.5f,.6f,1),wall);
                        rubble.transform.Rotate(0,r*23,0,Space.Self);
                    }
                    frame=previous;
                    continue;
                }
                for(int s=0;s<18;s++)
                {
                    float z=dir*(-4.9f+(s+.5f)*9.8f/18);
                    float top=y+(s+1)*h/18;
                    Box("Stair tread",new Vector3(lane,top-.12f,z),new Vector3(1.8f,.24f,9.8f/18+.02f),floor);
                }
                frame=previous;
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
                    Action("Loose page",c+new Vector3(index==1 && n==0?11:rooms[n],n*h+.92f,-4.2f),
                        new Vector3(.28f,.035f,.38f),paper,"page",index+"-page-"+n);
            }
        }

        static void Bridge(Vector3 center,float length,bool alongX)
        {
            Matrix4x4 old=frame;
            frame=old*Matrix4x4.TRS(center,Quaternion.Euler(0,alongX?90:0,0),Vector3.one);
            Box("Second-floor passage",Vector3.down*.1f,new Vector3(3.2f,.2f,length+.4f),floor);
            Box("Passage roof",Vector3.up*3.1f,new Vector3(3.5f,.2f,length+.4f),wall);
            foreach(int s in new [] {-1,1})
            {
                Box("Passage lower wall",new Vector3(s*1.55f,.5f,0),new Vector3(.16f,1,length),wall);
                for(float z=-length/2;z<=length/2;z+=1.8f)
                    Box("Passage frame",new Vector3(s*1.55f,2,z),new Vector3(.12f,2.1f,.12f),metal);
                Box("Passage rail",new Vector3(s*1.55f,2.9f,0),new Vector3(.15f,.14f,length),metal);
            }
            frame=old;
        }

        static void Washroom(Vector3 p)
        {
            foreach(int s in new [] {-1,1})
            {
                Box("Cubicle divider",p+new Vector3(s*.9f,1.3f,-4),new Vector3(.12f,2.6f,3.3f),trim);
                Box("Cubicle door frame",p+new Vector3(s*.72f,1.3f,-2.35f),new Vector3(.36f,2.6f,.12f),wall);
            }
            Box("Toilet tank",p+new Vector3(0,.65f,-5.35f),new Vector3(.68f,.65f,.35f),paper);
            Action("Toilet bowl",p+new Vector3(0,.34f,-4.65f),new Vector3(.6f,.65f,.95f),paper,"toilet");
            Sign("WC",p+new Vector3(0,2.65f,-2.25f),.5f,Quaternion.identity);
        }

        static void Pickup(string kind,Vector3 position,string label)
        {
            var g=new GameObject(label); g.transform.SetParent(root); g.transform.position=position;
            var a=g.AddComponent<WorldAction>(); a.Kind=kind; a.Id=label;
            var col=g.AddComponent<BoxCollider>();
            col.center=Vector3.up*(kind=="ladder" ? .8f : .12f);
            col.size=kind=="ladder"?new Vector3(.85f,1.6f,.5f):new Vector3(.28f,.24f,.28f);
            PropModels.Create(kind,g.transform);
        }

        static void Courtyard50()
        {
            // Side and rear wings surround an open courtyard.
            foreach(int f in new [] {0,1})
            {
                float y=f*3.4f;
                foreach(int s in new [] {-1,1})
                {
                    Box("50 courtyard side floor",new Vector3(s*16,y-.09f,-29),new Vector3(8,.18f,12),floor);
                    Box("50 courtyard side roof",new Vector3(s*16,y+3.3f,-29),new Vector3(8,.16f,12),wall);
                    foreach(int edge in new [] {12,20})
                        Box("50 courtyard wall",new Vector3(s*edge,y+1.7f,-29),new Vector3(.24f,3.4f,12),wall);
                }
                Box("50 rear floor",new Vector3(0,y-.09f,-38),new Vector3(40,.18f,6),floor);
                Box("50 rear roof",new Vector3(0,y+3.3f,-38),new Vector3(40,.16f,6),wall);
                Box("50 rear wall",new Vector3(0,y+1.7f,-41),new Vector3(40,3.4f,.24f),wall);
                foreach(int x in new [] {-16,16})
                    Lamp(new Vector3(x,y+3.15f,-29),false);
            }
            Box("50 courtyard paving",new Vector3(0,-.02f,-29),new Vector3(24,.12f,12),floor);
            Tree(new Vector3(-6,0,-29),4); Tree(new Vector3(6,0,-29),9);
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
            foreach(var r in bPanels) if(r) r.sharedMaterial=glow;
        }
        public static void SetBlackout(bool value)
        {
            if(blackout==value) return;
            blackout=value;
            if(skyLight) skyLight.intensity=value ? .015f : .22f;
            RenderSettings.ambientLight=value ? new Color(.015f,.018f,.022f) : new Color(.17f,.19f,.22f);
        }
    }
}
