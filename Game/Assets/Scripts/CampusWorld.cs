using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Transform root;
        static Matrix4x4 frame=Matrix4x4.identity;
        static Material wall, trim, floor, paving, glass, wood, metal, grass, paper, red, glow;
        static Material windowMat, blindMat, boardMat, chairMat, interiorWall, carpet, ceilingMat, floorFinish, greenWall, wornWall, screenMat, porcelain;
        static Mesh bowlMesh;
        static readonly List<Light> bLights = new List<Light>();
        static readonly List<Renderer> bPanels = new List<Renderer>();
        static readonly List<Light> otherLights = new List<Light>();
        static Light skyLight;
        static bool blackout;
        static bool powered;
        static float nextLightUpdate;
        static int doorIndex;
        static readonly List<(Light light,bool needsPower)> localLights = new List<(Light,bool)>();
        static Matrix4x4 CampusFrame => Matrix4x4.Scale(new Vector3(CampusLayout.HorizontalScale,1,CampusLayout.HorizontalScale));
        public static Vector3 MapPoint(Vector3 p) => CampusFrame.MultiplyPoint3x4(p);
        public static Vector3 LadderPosition => MapPoint(new Vector3(39,0,3))+Vector3.right*2;
        public static Vector3 LadderLanding => MapPoint(new Vector3(39,3.65f,3))+Vector3.right*.8f;
        static Matrix4x4 PhysicalFrame(Vector3 pos, Quaternion rotation) =>
            Matrix4x4.TRS(frame.MultiplyPoint3x4(pos),frame.rotation*rotation,Vector3.one);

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
        static Material CeilingTile()
        {
            var m=Mat(Color.white);
            var t=new Texture2D(256,256,TextureFormat.RGBA32,true);
            for(int y=0;y<256;y++) for(int x=0;x<256;x++)
            {
                float v=x%32<1 || y%32<1 ? .48f : .76f;
                t.SetPixel(x,y,new Color(v,v*.99f,v*.96f));
            }
            t.Apply(); t.wrapMode=TextureWrapMode.Repeat;
            m.mainTexture=t; m.mainTextureScale=new Vector2(3,3);
            return m;
        }

        static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool solid=true)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name=name; g.transform.SetParent(root); g.transform.position=frame.MultiplyPoint3x4(pos);
            g.transform.rotation=frame.rotation;
            g.transform.localScale=Vector3.Scale(size,new Vector3(frame.MultiplyVector(Vector3.right).magnitude,
                frame.MultiplyVector(Vector3.up).magnitude,frame.MultiplyVector(Vector3.forward).magnitude));
            g.GetComponent<Renderer>().sharedMaterial=mat;
            if(!solid) Object.Destroy(g.GetComponent<Collider>());
            return g;
        }
        static GameObject Action(string name, Vector3 pos, Vector3 size, Material mat, string kind, string id="")
        {
            var old=frame;
            frame=PhysicalFrame(pos,Quaternion.identity);
            var g=Box(name,Vector3.zero,size,mat);
            frame=old;
            var a=g.AddComponent<WorldAction>(); a.Kind=kind; a.Id=id;
            return g;
        }
        static void Sign(string text, Vector3 pos, float size, Quaternion rotation, Color? color=null)
        {
            WorldSign.Create(text,frame.MultiplyPoint3x4(pos),frame.rotation*rotation,size,
                color??new Color(.9f,.85f,.68f),root);
        }
        static void Lamp(Vector3 p, bool buildingB)
        {
            var old=frame;
            frame=PhysicalFrame(p,Quaternion.identity);
            p=Vector3.zero;
            Box("Fluorescent housing",p,new Vector3(1.7f,.09f,.34f),metal,false);
            var panel=Box("Fluorescent panel",p-Vector3.up*.055f,new Vector3(1.5f,.025f,.27f),buildingB?metal:glow,false);
            if(buildingB) bPanels.Add(panel.GetComponent<Renderer>());
            var go=new GameObject("Ceiling light"); go.transform.SetParent(root); go.transform.position=frame.MultiplyPoint3x4(p-Vector3.up*.14f);
            var l=go.AddComponent<Light>(); l.type=LightType.Point; l.range=6.5f; l.intensity=2.2f;
            l.color=new Color(.73f,.82f,.72f); l.shadows=LightShadows.None;
            if(buildingB) { bLights.Add(l); l.enabled=false; } else otherLights.Add(l);
            localLights.Add((l,buildingB)); l.enabled=false;
            frame=old;
        }
        static void AddWindowLight(Vector3 p)
        {
            var go=new GameObject("Light from window");
            go.transform.SetParent(root); go.transform.position=frame.MultiplyPoint3x4(p);
            var l=go.AddComponent<Light>(); l.type=LightType.Point; l.range=7;
            l.intensity=.7f; l.color=new Color(.40f,.54f,.75f); l.shadows=LightShadows.None;
            localLights.Add((l,false)); l.enabled=false;
        }
        public static void UpdateLights(Vector3 player)
        {
            if(Time.time<nextLightUpdate) return;
            nextLightUpdate=Time.time+.4f;
            foreach(var entry in localLights)
                if(entry.light) entry.light.enabled=(!entry.needsPower || powered) &&
                    (entry.light.transform.position-player).sqrMagnitude<35*35;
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
            doorIndex=0;
            HingedDoor.ResetRegistry();
            frame=CampusFrame;
            root=new GameObject("Campus • approximate layout").transform;
            bLights.Clear(); bPanels.Clear(); otherLights.Clear(); localLights.Clear();
            powered=false; nextLightUpdate=0;
            wall=Surface("concrete",new Vector2(3,2)); trim=Mat(new Color(.17f,.20f,.19f));
            paving=Surface("concrete_floor_01",new Vector2(6,3)); floor=Tile(); glass=Mat(new Color(.12f,.23f,.27f));
            floor.mainTextureScale=new Vector2(60,12);
            floorFinish=new Material(floor); floorFinish.mainTextureScale=new Vector2(3,3);
            floorFinish.color=new Color(.79f,.80f,.76f);
            wall=Surface("painted_plaster_wall",new Vector2(3,2));
            interiorWall=Surface("beige_wall_001",new Vector2(3,2));
            greenWall=new Material(interiorWall); greenWall.color=new Color(.74f,.85f,.77f);
            wornWall=Surface("painted_plaster_wall",new Vector2(3,2));
            wornWall.color=new Color(.83f,.80f,.72f);
            carpet=Surface("dirty_carpet",new Vector2(20,20));
            carpet.mainTexture=Resources.Load<Texture2D>("Surfaces/soft_carpet_color");
            carpet.SetFloat("_BumpScale",.12f);
            carpet.color=new Color(.85f,.83f,.77f);
            ceilingMat=CeilingTile();
            wood=Surface("white_oak_veneer",Vector2.one); metal=Mat(new Color(.21f,.24f,.24f));
            wood.color=new Color(.95f,.81f,.65f);
            windowMat=Mat(new Color(.13f,.19f,.26f),true);
            windowMat.SetFloat("_Glossiness",.05f);
            windowMat.SetFloat("_SpecularHighlights",0);
            windowMat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            blindMat=Mat(new Color(.48f,.44f,.35f));
            boardMat=Mat(new Color(.10f,.19f,.16f));
            screenMat=Mat(new Color(.72f,.72f,.67f));
            porcelain=Mat(new Color(.82f,.83f,.80f));
            porcelain.SetFloat("_Glossiness",.55f);
            MakeBowlMesh();
            chairMat=Mat(new Color(.095f,.10f,.10f));
            ClassroomFurniture.Initialize();
            grass=Mat(new Color(.16f,.21f,.15f)); paper=Mat(new Color(.89f,.82f,.59f));
            red=Mat(new Color(.47f,.13f,.10f)); glow=Mat(new Color(.7f,.8f,.64f),true);
            // Outdoor paving stays below the interior floor slabs.
            Box("Ground",new Vector3(0,-.5f,0),new Vector3(120,.5f,100),grass);
            Box("Plaza",new Vector3(0,-.12f,0),new Vector3(78,.12f,36),paving);
            Box("Main approach",new Vector3(0,-.115f,37),new Vector3(48,.12f,22),paving);
            Box("Rear yard",new Vector3(0,-.115f,-20),new Vector3(35,.12f,12),paving);
            for(int i=0;i<9;i++)
            {
                float x=-47+i*11, z=-43;
                Tree(new Vector3(x,0,z),i);
            }
            MainSquare();
            Building("Главный корпус",new Vector3(0,0,23),4,false,0);
            frame=CampusFrame*Matrix4x4.TRS(new Vector3(-33,0,3),Quaternion.Euler(0,90,0),Vector3.one);
            Building("Корпус А",Vector3.zero,4,false,1);
            frame=CampusFrame*Matrix4x4.TRS(new Vector3(33,0,3),Quaternion.Euler(0,90,0),Vector3.one);
            Building("Корпус Б",Vector3.zero,4,true,2);
            frame=CampusFrame;
            foreach(int x in new [] {-24,24})
            {
                int s=x<0?-1:1;
                Bridge(new Vector3(s*25.5f,3.4f,23),3.4f,true);
                Bridge(new Vector3(s*23.5f,3.4f,-17),7.4f,true);
            }
            DiningBuilding();
            MainEntrance();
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
            Pickup("flashlight",new Vector3(-3,.1f,39), "flashlight-spawn");
            // A marker on the B stair tower leads to the upper landing.
            var beforeMarker=frame;
            frame=Matrix4x4.TRS(LadderPosition,Quaternion.identity,Vector3.one);
            Box("Ladder position",Vector3.up*.07f,new Vector3(2,.08f,2),red,false);
            frame=beforeMarker;
            var sun=new GameObject("Night sky light"); sun.transform.SetParent(root);
            var light=sun.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=.22f;
            skyLight=light; blackout=false;
            light.color=new Color(.55f,.65f,.79f); light.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(35,-25,0);
            RenderSettings.ambientLight=new Color(.17f,.19f,.22f);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.095f,.12f,.14f);
            RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.007f;
            RenderSettings.skybox=null;
            var patrols=new [] {new Vector3(0,0,23),new Vector3(-33,0,3),new Vector3(33,0,3)};
            for(int i=0;i<patrols.Length;i++) CampusPatrol.Create(MapPoint(patrols[i]),false,i);
            CampusPatrol.Create(MapPoint(new Vector3(0,0,35)),true,4);
            CombineStaticGeometry();
            frame=Matrix4x4.identity;
            Debug.Log("Campus geometry ready.");
        }

        static void CombineStaticGeometry()
        {
            var groups=new Dictionary<(Material,int,int),List<MeshFilter>>();
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                var renderer=filter.GetComponent<MeshRenderer>();
                if(!renderer || filter.GetComponentInParent<DoorLeaf>() ||
                    filter.GetComponentInParent<WorldAction>() || filter.name=="Fluorescent panel" ||
                    (filter.transform.parent && filter.transform.parent.name=="15 two-seat desks")) continue;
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
            const float h=CampusLayout.StoreyHeight;
            float width=CampusLayout.Width(index), half=width/2;
            int[][] bookFloors={new [] {0,2,3},new [] {0,1,3},new [] {0,1,2}};
            for(int f=0;f<floors;f++)
            {
                float y=f*h;
                var plans=CampusLayout.Rooms(index,f);
                int toilet=CampusLayout.ToiletIndex(plans,index);
                int bookRoom=(index+f+1)%plans.Count;
                if(bookRoom==toilet) bookRoom=(bookRoom+1)%plans.Count;
                int pageRoom=(f+index+2)%plans.Count;
                while(pageRoom==toilet || pageRoom==bookRoom) pageRoom=(pageRoom+1)%plans.Count;
                if(index==0 && f>0)
                {
                    // Leave an opening above the lobby for the two stair flights.
                    Box("Upper floor west",c+new Vector3((-half-3.5f)/2,y-.09f,0),new Vector3(half-3.5f,.18f,12),floor);
                    Box("Upper floor east",c+new Vector3((half+3.5f)/2,y-.09f,0),new Vector3(half-3.5f,.18f,12),floor);
                    Box("Upper floor rear",c+new Vector3(0,y-.09f,-3.5f),new Vector3(7,.18f,5),floor);
                    Box("Upper floor front",c+new Vector3(0,y-.09f,4),new Vector3(7,.18f,4),floor);
                }
                else Box(name+" floor",c+new Vector3(0,y-.09f,0),new Vector3(width,.18f,12),floor);
                if(index==0)
                    foreach(int s in new[]{-1,1})
                        Box("Corridor ceiling finish",c+new Vector3(s*(half+3.5f)/2,y+h-.21f,0),
                            new Vector3(half-3.5f,.02f,1),interiorWall,false);
                else Box("Corridor ceiling finish",c+new Vector3(0,y+h-.21f,0),new Vector3(width,.02f,1f),interiorWall,false);
                // The next floor is also the ceiling. Only the roof needs a separate slab.
                if(f==floors-1) Box(name+" roof",c+new Vector3(0,y+h-.08f,0),new Vector3(width,.16f,12),wall);
                foreach(int side in new [] {-1,1})
                {
                    Box("Facade band",c+new Vector3(0,y+3.18f,side*6.16f),new Vector3(width,.18f,.18f),trim,false);
                    var openings=index==0 && side==1
                        ? (f==0 ? new List<float>{0} : new List<float>())
                        : CampusLayout.Openings(index,f,side);
                    float edge=-half;
                    foreach(float opening in openings)
                    {
                        bool bridge=f==1 && ((index==1 && side==1) || (index==2 && side==-1)) && Mathf.Abs(opening)==20;
                        float radius=index==0 && side==1 && f==0 ? 4.6f : bridge ? .5f : 1.6f;
                        float end=Mathf.Min(half,opening-radius);
                        if(end>edge) Box("Facade",c+new Vector3((edge+end)/2,y+h/2,side*6),new Vector3(end-edge,h,.24f),wall);
                        float left=Mathf.Max(-half,opening-radius), right=Mathf.Min(half,opening+radius);
                        if(right>left)
                        {
                            if(index==0 && side==1 && f==0)
                                Box("Entrance lintel",c+new Vector3((left+right)/2,y+3.31f,side*6),new Vector3(right-left,.18f,.24f),wall);
                            else Box("Entrance lintel",c+new Vector3((left+right)/2,y+3.03f,side*6),new Vector3(right-left,.75f,.24f),wall);
                        }
                        edge=Mathf.Max(edge,right);
                    }
                    if(edge<half) Box("Facade",c+new Vector3((edge+half)/2,y+h/2,side*6),new Vector3(half-edge,h,.24f),wall);
                    for(float x=-half+2;x<half;x+=5) Lamp(c+new Vector3(x,y+h-.2f,side*.25f),b);
                }
                for(int n=0;n<plans.Count;n++)
                {
                    var r=plans[n];
                    var old=frame;
                    frame=PhysicalFrame(c+new Vector3(r.Center,y,r.Side*3.25f),Quaternion.Euler(0,r.Side==1?0:180,0));
                    float w=r.Width*CampusLayout.HorizontalScale, d=r.Depth*CampusLayout.HorizontalScale;
                    bool wash=n==toilet;
                    bool book=System.Array.IndexOf(bookFloors[index],f)>=0 && n==bookRoom;
                    bool page=n==pageRoom;
                    RoomInterior(r.Number,w,d,b,wash,book,page,index+"-"+f,index==3?"50-"+f:index+"-page-"+f,
                        index==0 && f==0 && r.Side==1 && !wash);
                    frame=old;
                }
                foreach(int end in new [] {-1,1})
                {
                    if((index==0 || index==3) && f==1)
                    {
                        foreach(int side in new [] {-1,1})
                            Box("End wall",c+new Vector3(end*half,y+h/2,side*3.25f),new Vector3(.24f,h,5.5f),wall);
                        Box("End lintel",c+new Vector3(end*half,y+3,0),new Vector3(.24f,.8f,1f),wall);
                    }
                    else Box("End wall",c+new Vector3(end*half,y+h/2,0),new Vector3(.24f,h,12),wall);
                }
            }
            int stairSide=index==0 || index==1?-1:1;
            var saved=frame;
            frame=PhysicalFrame(c+new Vector3(index==0?12:0,0,stairSide*6),Quaternion.Euler(0,stairSide==1?0:180,0));
            if(index!=0) StairTower(floors,b);
            frame=saved;
            Sign(name,c+new Vector3(0,3,-6.2f),.7f,Quaternion.identity);
            if(index==3)
                for(int n=0;n<2;n++)
                {
                    var p=c+new Vector3(n==0?-12:12,.16f,0);
                    Action("Loose page",p,new Vector3(.28f,.035f,.38f),paper,"page","50-"+(n+4));
                }
        }

        static void Plaque(string number,float z)
        {
            Box("Number frame",new Vector3(0,2.55f,z),new Vector3(1.65f,.56f,.09f),metal,false);
            Box("Number plate",new Vector3(0,2.55f,z-.055f),new Vector3(1.55f,.48f,.035f),trim,false);
            Box("Number accent",new Vector3(-.72f,2.55f,z-.08f),new Vector3(.055f,.44f,.025f),red,false);
            Sign(number,new Vector3(.04f,2.55f,z-.09f),.31f,Quaternion.identity);
        }

        static void RoomInterior(string number,float w,float d,bool buildingB,bool wash,bool book,bool page,string bookId,string pageId,bool exhibition)
        {
            const float h=CampusLayout.StoreyHeight;
            var marker=new GameObject(number);
            marker.transform.SetParent(root);
            marker.transform.position=frame.MultiplyPoint3x4(Vector3.zero);
            marker.transform.rotation=frame.rotation;
            var info=marker.AddComponent<CampusRoom>();
            info.Number=number; info.Kind=wash?"restroom":"classroom";
            info.Width=w-.14f; info.Length=d-.21f; info.Height=3.2f;
            Material roomWall=number.StartsWith("А")?greenWall:number.StartsWith("50")?wornWall:interiorWall;
            Box("Acoustic ceiling",new Vector3(0,h-.19f,0),new Vector3(w-.14f,.02f,d-.18f),ceilingMat,false);
            foreach(int s in new [] {-1,1})
                Box("Classroom partition",new Vector3(s*(w/2-.07f),h/2,0),new Vector3(.14f,h,d),roomWall);
            float jamb=(w-1.5f)/2;
            foreach(int s in new [] {-1,1})
                Box("Classroom doorway wall",new Vector3(s*(.75f+jamb/2),h/2,-d/2),new Vector3(jamb,h,.18f),roomWall);
            Box("Door lintel",new Vector3(0,2.83f,-d/2),new Vector3(1.5f,1.14f,.18f),roomWall);
            Plaque(wash?"WC "+number:number,-d/2-.12f);
            if(exhibition) WallExhibition(w,d);
            float horizontal=frame.MultiplyVector(Vector3.right).magnitude;
            HingedDoor.Create(root,frame.MultiplyPoint3x4(new Vector3(0,0,-d/2)),
                frame.rotation,1.5f*horizontal,2.2f,.1f,wood,metal,"room-"+doorIndex++,false,false);
            Box("Classroom floor finish",new Vector3(0,.012f,0),
                new Vector3(w-.28f,.024f,d-.2f),buildingB?carpet:floorFinish,false);
            // Keep the teaching wall clear. Windows flank the board.
            float windowWidth=Mathf.Min(1.65f,(w-5.0f)/2);
            foreach(int side in new [] {-1,1})
            {
                float x=side*(w/2-windowWidth/2-.23f);
                Box("Window surround",new Vector3(x,1.95f,d/2-.41f),new Vector3(windowWidth+.12f,1.78f,.11f),metal,false);
                Box("Night window",new Vector3(x,1.95f,d/2-.49f),new Vector3(windowWidth,1.6f,.06f),windowMat,false);
                Box("Outer window frame",new Vector3(x,1.95f,d/2+.40f),new Vector3(windowWidth+.12f,1.78f,.11f),metal,false);
                Box("Outer window glass",new Vector3(x,1.95f,d/2+.49f),new Vector3(windowWidth,1.6f,.06f),windowMat,false);
                for(int slat=0;slat<5;slat++)
                    Box("Vertical blind",new Vector3(x-windowWidth/2+(slat+.5f)*windowWidth/5,1.95f,d/2-.55f),
                        new Vector3(.035f,1.55f,.035f),blindMat,false);
                Box("Radiator",new Vector3(x,.46f,d/2-.48f),new Vector3(windowWidth*.8f,.55f,.18f),paper);
            }
            if(wash) { Washroom(w,d); return; }
            float boardWidth=Mathf.Min(3.9f,w-2*windowWidth-1f);
            Box("Board frame",new Vector3(0,1.9f,d/2-.42f),new Vector3(boardWidth+.2f,1.65f,.12f),metal,false);
            Box("Chalkboard",new Vector3(0,1.9f,d/2-.50f),new Vector3(boardWidth,1.48f,.055f),boardMat,false);
            Box("Chalk tray",new Vector3(0,1.12f,d/2-.60f),new Vector3(boardWidth,.06f,.3f),metal,false);
            if(int.TryParse(number.Substring(number.LastIndexOf('-')+1),out int id) && id%3==0)
            {
                Box("Screen roller",new Vector3(0,2.88f,d/2-.73f),new Vector3(2.7f,.17f,.18f),metal,false);
                Box("Projection screen",new Vector3(0,2.03f,d/2-.84f),new Vector3(2.5f,1.6f,.035f),screenMat,false);
                Box("Screen rail",new Vector3(0,1.22f,d/2-.85f),new Vector3(2.55f,.045f,.06f),metal,false);
                Box("Projector mount",new Vector3(0,3.12f,d/2-3.1f),new Vector3(.11f,.17f,.11f),metal,false);
                Box("Ceiling projector",new Vector3(0,2.96f,d/2-3.1f),new Vector3(.55f,.19f,.43f),screenMat,false);
                Box("Projector lens",new Vector3(0,2.96f,d/2-2.87f),new Vector3(.14f,.12f,.06f),glass,false);
            }
            var cabinetRotation=frame.rotation*Quaternion.Euler(0,-90,0);
            Vector3 cabinetCenter=frame.MultiplyPoint3x4(new Vector3(w/2-.4f,0,-d/2+1.6f));
            int cabinetId=doorIndex++;
            HingedDoor.Create(root,cabinetCenter+cabinetRotation*Vector3.forward*.325f,
                cabinetRotation,1.8f,2.4f,.65f,wood,metal,"cabinet-"+cabinetId,true,cabinetId%3==0);
            var position=frame.MultiplyPoint3x4(new Vector3(0,0,.4f));
            ClassroomFurniture.Place(position,frame.rotation,root,wood,metal,chairMat);
            if(book) Action("Notebook",new Vector3(0,.84f,.4f),new Vector3(.35f,.08f,.48f),red,"book",bookId);
            else if(page) Action("Loose page",new Vector3(0,.84f,.4f),new Vector3(.28f,.035f,.38f),paper,"page",pageId);
            Lamp(new Vector3(0,3.17f,0),buildingB);
            Lamp(new Vector3(0,3.17f,-d*.28f),buildingB);
            Lamp(new Vector3(0,3.17f,d*.28f),buildingB);
            AddWindowLight(new Vector3(0,2.1f,d/2-1.1f));
        }

        static void StairTower(int floors,bool blocked)
        {
            for(int f=0;f<floors;f++)
            {
                float y=f*CampusLayout.StoreyHeight;
                float jamb=(9.6f-1.8f)/2;
                foreach(int s in new [] {-1,1})
                    Box("Stair entrance wall",new Vector3(s*(.9f+jamb/2),y+1.7f,.48f),new Vector3(jamb,3.4f,.2f),wall);
                Box("Stair door lintel",new Vector3(0,y+2.9f,.48f),new Vector3(1.8f,1,.2f),wall);
                foreach(int s in new [] {-1,1})
                    Box("Stair side wall",new Vector3(s*3.2f,y+1.7f,3.5f),new Vector3(.2f,3.4f,6),wall);
                Box("Stair back wall",new Vector3(0,y+1.7f,6.5f),new Vector3(6.6f,3.4f,.2f),wall);
                Box("Stair landing",new Vector3(0,y-.09f,1.15f),new Vector3(6.3f,.18f,1.6f),floor);
                if(f==floors-1) { Box("Stair roof",new Vector3(0,y+3.32f,3.5f),new Vector3(6.6f,.16f,6.4f),wall); continue; }
                Box("Half landing",new Vector3(0,y+1.61f,5.55f),new Vector3(6.3f,.18f,1.9f),floor);
                if(blocked && f==0)
                {
                    for(int i=0;i<8;i++)
                    {
                        var rubble=Box("Blocked stairs",new Vector3(-1.6f+(i%2)*.4f,y+.3f+(i%3)*.25f,2+i*.38f),new Vector3(1.5f,.6f,.8f),wall);
                        rubble.transform.Rotate(0,i*23,0,Space.Self);
                    }
                }
                for(int step=0;step<10;step++)
                {
                    float top=(step+1)*.17f;
                    if(!blocked || f!=0)
                        Box("Stair tread",new Vector3(-1.6f,y+top-.12f,1.8f+(step+.5f)*.27f),new Vector3(2.5f,.24f,.28f),floor);
                    Box("Stair tread",new Vector3(1.6f,y+1.7f+top-.12f,4.5f-(step+.5f)*.27f),new Vector3(2.5f,.24f,.28f),floor);
                }
            }
        }

        static void Bridge(Vector3 center,float length,bool alongX)
        {
            Matrix4x4 old=frame;
            frame=old*Matrix4x4.TRS(center,Quaternion.Euler(0,alongX?90:0,0),Vector3.one);
            Box("Second-floor passage",Vector3.down*.1f,new Vector3(1.05f,.2f,length-.4f),floor);
            Box("Passage roof",Vector3.up*3.1f,new Vector3(1.15f,.2f,length+.4f),wall);
            foreach(int s in new [] {-1,1})
            {
                Box("Passage lower wall",new Vector3(s*.5f,.5f,0),new Vector3(.05f,1,length),wall);
                for(float z=-length/2;z<=length/2;z+=1.8f)
                    Box("Passage frame",new Vector3(s*.5f,2,z),new Vector3(.04f,2.1f,.04f),metal);
                Box("Passage rail",new Vector3(s*.5f,2.9f,0),new Vector3(.05f,.14f,length),metal);
            }
            frame=old;
        }

        static void MakeBowlMesh()
        {
            // Elliptical cross-sections form a hollow ceramic bowl.
            Vector3[] rings={
                new Vector3(.14f,.02f,.22f), new Vector3(.14f,.10f,.22f),
                new Vector3(.23f,.32f,.34f), new Vector3(.29f,.47f,.45f),
                new Vector3(.30f,.51f,.46f), new Vector3(.27f,.54f,.43f),
                new Vector3(.20f,.54f,.33f), new Vector3(.19f,.48f,.31f),
                new Vector3(.10f,.32f,.17f), new Vector3(.02f,.29f,.04f)
            };
            const int segments=24;
            var vertices=new Vector3[rings.Length*segments];
            var triangles=new List<int>();
            for(int r=0;r<rings.Length;r++)
                for(int i=0;i<segments;i++)
                {
                    float a=2*Mathf.PI*i/segments;
                    vertices[r*segments+i]=new Vector3(Mathf.Cos(a)*rings[r].x,rings[r].y-.36f,Mathf.Sin(a)*rings[r].z);
                    if(r==rings.Length-1) continue;
                    int lo=r*segments+i, next=r*segments+(i+1)%segments;
                    triangles.AddRange(new [] {lo,lo+segments,next+segments,lo,next+segments,next});
                }
            bowlMesh=new Mesh { name="Ceramic toilet bowl", vertices=vertices };
            bowlMesh.SetTriangles(triangles,0); bowlMesh.RecalculateNormals(); bowlMesh.RecalculateBounds();
        }

        static void Washroom(float w,float d)
        {
            // Each toilet has its own enclosed, walk-in interaction volume.
            int count=Mathf.Clamp(Mathf.FloorToInt((w-1.2f)/1.65f),2,4);
            float pitch=Mathf.Min(1.7f,(w-.8f)/count);
            float z=d/2-1.65f;
            for(int i=0;i<count;i++)
            {
                float x=(i-(count-1)*.5f)*pitch;
                foreach(int side in new [] {-1,1})
                    Box("Cubicle partition",new Vector3(x+side*(pitch/2-.045f),1.25f,z),
                        new Vector3(.09f,2.5f,2.8f),trim);
                Box("Cubicle open door",new Vector3(x+pitch/2-.13f,1.15f,z-.95f),
                    new Vector3(.055f,2.3f,.9f),wood);
                Box("Toilet tank",new Vector3(x,.66f,z+1.04f),new Vector3(.62f,.62f,.34f),porcelain);
                Box("Flush button",new Vector3(x,.98f,z+1.04f),new Vector3(.14f,.035f,.12f),metal,false);
                var go=Action("Toilet bowl",new Vector3(x,.36f,z+.38f),new Vector3(.59f,.65f,.92f),paper,"toilet");
                go.GetComponent<MeshRenderer>().enabled=false;
                var shell=new GameObject("Ceramic bowl"); shell.transform.SetParent(go.transform,false);
                shell.transform.localScale=new Vector3(1/.59f,1/.65f,1/.92f);
                shell.AddComponent<MeshFilter>().sharedMesh=bowlMesh;
                shell.AddComponent<MeshRenderer>().sharedMaterial=porcelain;
                var marker=new GameObject("Cubicle");
                marker.transform.SetParent(root);
                marker.transform.position=frame.MultiplyPoint3x4(new Vector3(x,0,z));
                marker.transform.rotation=frame.rotation;
                var stall=marker.AddComponent<RestroomStall>();
                stall.Width=pitch-.16f;
                go.GetComponent<WorldAction>().Stall=stall;
            }
            for(int i=0;i<2;i++)
            {
                float x=-w/2+.5f;
                float z0=-d/2+2+i*1.3f;
                Box("Sink counter",new Vector3(x,.86f,z0),new Vector3(.75f,.15f,1.1f),paper);
                Box("Tap",new Vector3(x-.22f,1.04f,z0),new Vector3(.12f,.25f,.12f),metal);
            }
            Lamp(new Vector3(0,3.17f,0),false);
        }

        static void Pickup(string kind,Vector3 position,string label)
        {
            var g=new GameObject(label); g.transform.SetParent(root); g.transform.position=frame.MultiplyPoint3x4(position);
            var a=g.AddComponent<WorldAction>(); a.Kind=kind; a.Id=label;
            var col=g.AddComponent<BoxCollider>();
            col.center=Vector3.up*(kind=="ladder" ? .8f : .12f);
            col.size=kind=="ladder"?new Vector3(.85f,1.6f,.5f):kind=="flashlight"?new Vector3(.35f,.24f,.2f):new Vector3(.28f,.24f,.28f);
            PropModels.Create(kind,g.transform);
        }

        // Walls with three-metre door openings, in physical world coordinates.
        static void WallX(float x0,float x1,float z,float y,params float[] doors)
        {
            System.Array.Sort(doors);
            float edge=x0;
            foreach(float door in doors)
            {
                float a=Mathf.Max(x0,door-1.5f), b=Mathf.Min(x1,door+1.5f);
                if(a>edge) Box("Dining wall",new Vector3((edge+a)/2,y+1.7f,z),new Vector3(a-edge,3.4f,.2f),interiorWall);
                if(b>a) Box("Door lintel",new Vector3((a+b)/2,y+2.85f,z),new Vector3(b-a,1.1f,.2f),interiorWall);
                edge=Mathf.Max(edge,b);
            }
            if(edge<x1) Box("Dining wall",new Vector3((edge+x1)/2,y+1.7f,z),new Vector3(x1-edge,3.4f,.2f),interiorWall);
        }
        static void WallZ(float x,float z0,float z1,float y,params float[] doors)
        {
            System.Array.Sort(doors);
            float edge=z0;
            foreach(float door in doors)
            {
                float a=Mathf.Max(z0,door-1.5f), b=Mathf.Min(z1,door+1.5f);
                if(a>edge) Box("Dining wall",new Vector3(x,y+1.7f,(edge+a)/2),new Vector3(.2f,3.4f,a-edge),interiorWall);
                if(b>a) Box("Door lintel",new Vector3(x,y+2.85f,(a+b)/2),new Vector3(.2f,1.1f,b-a),interiorWall);
                edge=Mathf.Max(edge,b);
            }
            if(edge<z1) Box("Dining wall",new Vector3(x,y+1.7f,(edge+z1)/2),new Vector3(.2f,3.4f,z1-edge),interiorWall);
        }
        static void DiningSlab(float x0,float x1,float z0,float z1,float y,float thickness,Material mat)
        {
            Box("50 floor slab",new Vector3((x0+x1)/2,y-thickness/2,(z0+z1)/2),
                new Vector3(x1-x0,thickness,z1-z0),mat);
        }
        static void DiningBuilding()
        {
            var old=frame;
            frame=Matrix4x4.identity;
            for(int f=0;f<2;f++)
            {
                float y=f*CampusLayout.StoreyHeight;
                if(f==0) DiningSlab(-60,60,-69,-33,y,.18f,floor);
                else
                {
                    // The opening leaves room for the stairs beside the B entrance.
                    DiningSlab(-60,48,-69,-33,y,.18f,floor);
                    DiningSlab(48,60,-69,-47.8f,y,.18f,floor);
                    DiningSlab(48,60,-41.5f,-33,y,.18f,floor);
                }
                DiningSlab(-60,-36,-105,-69,y,.18f,floor);
                DiningSlab(36,60,-105,-69,y,.18f,floor);
                DiningSlab(-60,60,-123,-105,y,.18f,floor);
                WallX(-60,60,-33,y);
                WallX(-60,60,-123,y);
                WallX(-36,36,-69,y);
                WallX(-36,36,-105,y);
                foreach(int side in new [] {-1,1})
                {
                    WallZ(side*60,-123,-33,y,-51);
                    WallZ(side*36,-105,-69,y);
                    // Side corridors are three metres wide and connect to the rear corridor.
                    WallZ(side*54.5f,-105,-69,y,-80,-96);
                    WallZ(side*57.5f,-112.5f,-52.5f,y);
                    WallZ(side*54.5f,-112.5f,-105,y);
                    Lamp(new Vector3(side*56,y+3.17f,-78),false);
                    Lamp(new Vector3(side*56,y+3.17f,-99),false);
                }
                WallX(-54.5f,54.5f,-112.5f,y,-30,30);
                WallX(-60,60,-115.5f,y,-35,0,35);
                for(float x=-56;x<=56;x+=8)
                    Lamp(new Vector3(x,y+3.17f,-51),false);
                for(float x=-54;x<=54;x+=9)
                    Lamp(new Vector3(x,y+3.17f,-114),false);
                // Open seating areas in the courtyard wings.
                foreach(int side in new [] {-1,1})
                {
                    var save=frame;
                    frame=Matrix4x4.TRS(new Vector3(side*45.25f,y,-87),Quaternion.identity,Vector3.one);
                    FurnishDining(18.5f,36);
                    frame=save;
                }
                {
                    var save=frame;
                    frame=Matrix4x4.TRS(new Vector3(0,y,-119.25f),Quaternion.identity,Vector3.one);
                    FurnishDining(120,7.5f);
                    frame=save;
                }
                {
                    var save=frame;
                    frame=Matrix4x4.TRS(new Vector3(0,y,-108.75f),Quaternion.identity,Vector3.one);
                    FurnishDining(108,7.5f);
                    frame=save;
                }
                // Stair enclosure and entrance from the central corridor.
                WallX(48,60,-49.5f,y,54);
                WallZ(48,-49.5f,-41.5f,y);
                WallX(48,60,-41.5f,y);
                Sign("ЛЕСТНИЦА",new Vector3(54,y+2.65f,-49.64f),.28f,Quaternion.identity);
                if(f==1)
                {
                    Box("Stair half landing",new Vector3(54,1.61f,-42.85f),new Vector3(11.8f,.18f,2.7f),floor);
                    for(int step=0;step<10;step++)
                    {
                        float top=(step+1)*.17f;
                        Box("Stair tread",new Vector3(51,top-.12f,-47.8f+(step+.5f)*.36f),new Vector3(2.5f,.24f,.37f),floor);
                        Box("Stair tread",new Vector3(57,1.7f+top-.12f,-44.2f-(step+.5f)*.36f),new Vector3(2.5f,.24f,.37f),floor);
                    }
                }
            }
            float roof=CampusLayout.StoreyHeight*2;
            DiningSlab(-60,60,-69,-33,roof,.16f,wall);
            DiningSlab(-60,-36,-105,-69,roof,.16f,wall);
            DiningSlab(36,60,-105,-69,roof,.16f,wall);
            DiningSlab(-60,60,-123,-105,roof,.16f,wall);
            foreach(var plan in CampusLayout.Facilities())
            {
                var save=frame;
                frame=Matrix4x4.TRS(plan.Center,Quaternion.Euler(0,plan.Rotation,0),Vector3.one);
                FacilityRoom(plan);
                frame=save;
            }
            frame=old;
        }

        static Vector3 FurnishDining(float w,float d)
        {
            Vector3 first=Vector3.zero;
            bool found=false;
            for(float x=-w/2+2;x<w/2-1.5f;x+=3.8f)
                for(float z=-d/2+3.8f;z<d/2-1.4f;z+=3.2f)
                {
                    if(Mathf.Abs(x)<2) continue;
                    CanteenTable(new Vector3(x,0,z));
                    if(!found) { first=new Vector3(x,.84f,z); found=true; }
                }
            return first;
        }
        static void CanteenTable(Vector3 p)
        {
            Box("Dining table",p+Vector3.up*.77f,new Vector3(1.8f,.07f,.82f),wood);
            foreach(int s in new [] {-1,1})
            {
                Box("Table leg",p+new Vector3(s*.64f,.38f,0),new Vector3(.08f,.75f,.6f),metal);
                for(int t=-1;t<=1;t+=2)
                {
                    Vector3 c=p+new Vector3(s*.44f,0,t*.82f);
                    Box("Chair seat",c+Vector3.up*.44f,new Vector3(.44f,.08f,.44f),chairMat);
                    Box("Chair back",c+new Vector3(0,.69f,t*.19f),new Vector3(.44f,.43f,.07f),chairMat);
                    Box("Chair base",c+Vector3.up*.22f,new Vector3(.08f,.42f,.08f),metal);
                }
            }
        }
        static void FacilityRoom(FacilityPlan plan)
        {
            float w=plan.Width,d=plan.Length,h=CampusLayout.StoreyHeight;
            var marker=new GameObject(plan.Number);
            marker.transform.SetParent(root); marker.transform.position=frame.MultiplyPoint3x4(Vector3.zero);
            marker.transform.rotation=frame.rotation;
            var info=marker.AddComponent<CampusRoom>();
            info.Number=plan.Number; info.Kind=plan.Kind;
            info.Width=w-.14f; info.Length=d-.2f; info.Height=3.2f;
            foreach(int side in new [] {-1,1})
                Box("Facility partition",new Vector3(side*(w/2-.07f),h/2,0),new Vector3(.14f,h,d),interiorWall);
            Box("Facility back wall",new Vector3(0,h/2,d/2-.15f),new Vector3(w,h,.16f),interiorWall);
            // Multiple doors give the larger dining halls access from the corridor.
            int doors=Mathf.Max(1,Mathf.FloorToInt(w/18));
            if(doors%2==0) doors--;
            var openings=new float[doors];
            for(int i=0;i<doors;i++) openings[i]=(i-(doors-1)*.5f)*w/doors;
            WallX(-w/2,w/2,-d/2,0,openings);
            Box("Facility sign frame",new Vector3(0,2.58f,-d/2-.15f),new Vector3(5,.58f,.10f),metal,false);
            Box("Facility sign plate",new Vector3(0,2.58f,-d/2-.22f),new Vector3(4.85f,.49f,.04f),trim,false);
            Sign(plan.Label,new Vector3(0,2.58f,-d/2-.25f),.28f,Quaternion.identity);
            Box("Facility ceiling",new Vector3(0,3.21f,0),new Vector3(w-.14f,.02f,d-.18f),ceilingMat,false);
            for(float x=-w/2+3;x<w/2-1;x+=8) Lamp(new Vector3(x,3.17f,0),false);
            if(plan.Kind=="restroom") { Washroom(w,d); return; }
            if(plan.Kind=="dining")
            {
                Vector3 p=FurnishDining(w,d);
                if(plan.Page>=0) Action("Loose page",p,new Vector3(.28f,.035f,.38f),paper,"page","50-"+plan.Page);
            }
            else if(plan.Kind=="kitchen")
            {
                for(float x=-w/2+2;x<w/2-2;x+=4)
                {
                    Box("Kitchen counter",new Vector3(x,.47f,d/2-.7f),new Vector3(2.8f,.94f,.9f),metal);
                    Box("Preparation island",new Vector3(x,.5f,0),new Vector3(2.4f,1,1.1f),metal);
                }
            }
            else if(plan.Kind=="office")
            {
                for(int row=0;row<2;row++)
                for(float x=-w/2+2;x<w/2-1;x+=3.3f)
                {
                    Vector3 p=new Vector3(x,0,d/2-2-row*3.5f);
                    Desk(p);
                    Box("Monitor stand",p+new Vector3(0,.94f,-.15f),new Vector3(.09f,.25f,.09f),metal);
                    Box("Computer monitor",p+new Vector3(0,1.25f,-.15f),new Vector3(.65f,.4f,.07f),metal);
                    Box("Computer screen",p+new Vector3(0,1.25f,-.10f),new Vector3(.58f,.33f,.03f),windowMat,false);
                    Box("Keyboard",p+new Vector3(0,.86f,.18f),new Vector3(.52f,.04f,.18f),trim);
                }
                Box("Reception counter",new Vector3(-w/4,.53f,-d/2+2),new Vector3(3.2f,1.06f,.85f),wood);
                for(int i=0;i<3;i++)
                {
                    Vector3 seat=new Vector3(w/4+i*.75f,0,-d/2+2);
                    Box("Waiting seat",seat+Vector3.up*.45f,new Vector3(.65f,.12f,.65f),chairMat);
                    Box("Waiting seat back",seat+new Vector3(0,.72f,.28f),new Vector3(.65f,.5f,.1f),chairMat);
                    Box("Waiting seat base",seat+Vector3.up*.21f,new Vector3(.12f,.42f,.12f),metal);
                }
                if(plan.Page>=0) Action("Loose page",new Vector3(-w/2+2,.88f,d/2-1.8f),new Vector3(.28f,.035f,.38f),paper,"page","50-"+plan.Page);
            }
            else
            {
                Box("Service counter",new Vector3(0,.48f,d/2-1.2f),new Vector3(Mathf.Min(w-2,9),.96f,1.2f),wood);
                Box("Counter top",new Vector3(0,.98f,d/2-1.2f),new Vector3(Mathf.Min(w-1.7f,9.3f),.08f,1.3f),metal);
                for(int i=-1;i<=1;i++)
                {
                    Vector3 p=new Vector3(i*1.6f,1.32f,d/2-1.2f);
                    Box(plan.Kind=="coffee"?"Coffee machine":"Food display",p,new Vector3(.8f,.6f,.6f),metal);
                    if(plan.Kind=="coffee")
                    {
                        Box("Espresso control panel",p+new Vector3(0,.12f,-.32f),new Vector3(.66f,.18f,.04f),trim,false);
                        Box("Coffee spout",p+new Vector3(0,-.08f,-.36f),new Vector3(.12f,.18f,.15f),metal,false);
                        Box("Takeaway cups",p+new Vector3(.48f,-.13f,0),new Vector3(.19f,.32f,.19f),paper);
                    }
                }
                if(plan.Kind=="coffee")
                {
                    Box("Coffee menu board",new Vector3(0,2.25f,d/2-.28f),new Vector3(3.8f,1.15f,.12f),boardMat,false);
                    Sign("КОФЕ",new Vector3(0,2.3f,d/2-.36f),.42f,Quaternion.identity);
                }
                FurnishDining(w,d-4);
                if(plan.Page>=0) Action("Loose page",new Vector3(2.8f,1.06f,d/2-1.2f),new Vector3(.28f,.035f,.38f),paper,"page","50-"+plan.Page);
            }
        }

        static void Tree(Vector3 p,int seed)
        {
            var old=frame;
            frame=PhysicalFrame(p,Quaternion.identity);
            p=Vector3.zero;
            Box("Tree trunk",p+Vector3.up*1.4f,new Vector3(.38f,2.8f,.38f),wood);
            for(int k=0;k<3;k++)
            {
                var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                g.name="Tree canopy"; g.transform.SetParent(root);
                g.transform.position=frame.MultiplyPoint3x4(p+new Vector3(Mathf.Sin(seed+k*2)*.7f,3.5f+k*.85f,Mathf.Cos(seed+k*2)*.7f));
                g.transform.localScale=new Vector3(3.4f-k*.5f,2.5f,3.4f-k*.5f);
                g.GetComponent<Renderer>().sharedMaterial=grass;
                Object.Destroy(g.GetComponent<Collider>());
            }
            frame=old;
        }

        public static void PlaceLadder(Vector3 p)
        {
            var ladder=new GameObject("Installed ladder"); ladder.transform.SetParent(root);
            ladder.transform.position=frame.MultiplyPoint3x4(p); ladder.transform.rotation=frame.rotation;
            PropModels.Create("installedLadder",ladder.transform);
            var climb=Action("Climb",p+new Vector3(0,1.4f,.16f),new Vector3(.65f,2.8f,.12f),metal,"climb");
            climb.GetComponent<Renderer>().enabled=false;
        }
        public static void SetPower()
        {
            powered=true; nextLightUpdate=0;
            foreach(var r in bPanels) if(r) r.sharedMaterial=glow;
        }
        public static void SetBlackout(bool value)
        {
            if(blackout==value) return;
            blackout=value;
            if(skyLight) skyLight.intensity=value ? .12f : .22f;
            RenderSettings.ambientLight=value ? new Color(.075f,.09f,.12f) : new Color(.17f,.19f,.22f);
        }
    }
}
