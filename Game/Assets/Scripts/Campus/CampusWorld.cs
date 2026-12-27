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
        static readonly List<(Light light,Renderer panel,float shift)> faulty=new List<(Light,Renderer,float)>();
        static Material poweredPanel;
        static Light skyLight;
        static bool blackout;
        static bool powered;
        static float nextLightUpdate;
        static int doorIndex;
        static readonly List<(Light light,Vector3 position,bool needsPower,float roomIntensity,float weight)> localLights=new();
        static void RegisterLight(Light light,bool needsPower=false,bool classroom=false)
        {
            light.enabled=false;
            localLights.Add((light,light.transform.position,needsPower,classroom?light.intensity:0,0));
        }
        static Matrix4x4 StreetFrame => Matrix4x4.Translate(Vector3.up*CampusLayout.Street);
        static Matrix4x4 CampusFrame => StreetFrame*Matrix4x4.Scale(new Vector3(CampusLayout.HorizontalScale,1,CampusLayout.HorizontalScale));
        public static Vector3 MapPoint(Vector3 p) => CampusFrame.MultiplyPoint3x4(p);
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
            var pixels=new Color32[256*256];
            for(int y=0;y<256;y++) for(int x=0;x<256;x++)
            {
                bool seam=x%32<2 || y%32<2;
                float v=seam ? .28f : shades[x/32,y/32]+((float)rng.NextDouble()-.5f)*.075f;
                pixels[y*256+x]=new Color(v*1.04f,v,v*.91f);
            }
            t.SetPixels32(pixels); t.Apply(true,true); t.wrapMode=TextureWrapMode.Repeat; t.filterMode=FilterMode.Bilinear;
            m.mainTexture=t; m.mainTextureScale=new Vector2(8,2); return m;
        }
        static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool solid=true)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.layer=detailLayer;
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
        static void Lamp(Vector3 p, bool buildingB,bool classroom=false)
        {
            var old=frame;
            frame=PhysicalFrame(p,Quaternion.identity);
            Vector3 position=frame.MultiplyPoint3x4(Vector3.zero);
            buildingB |= InBuildingB(position);
            p=Vector3.zero;
            Detail(p,new Vector3(1.28f,.09f,.61f),metal);
            var go=new GameObject("Ceiling light"); go.transform.SetParent(root); go.transform.position=frame.MultiplyPoint3x4(p-Vector3.up*.37f);
            var l=go.AddComponent<Light>(); l.type=LightType.Point; l.range=5.35f; l.intensity=1.48f;
            l.color=new Color(.96f,.93f,.86f); l.shadows=LightShadows.None;
            bool flickers=!buildingB && localLights.Count%5==1 && (position.x>88 || (position.z>57 && position.z<87));
            var face=p-Vector3.up*.055f;
            var size=new Vector3(1.19f,.025f,.53f);
            if(flickers)
            {
                var panel=Box("Fluorescent panel",face,size,glow,false);
                faulty.Add((l,panel.GetComponent<Renderer>(),localLights.Count*.71f));
            }
            else Detail(face,size,buildingB?poweredPanel:glow);
            RegisterLight(l,buildingB,classroom && !flickers);
            frame=old;
        }
        static void AddWindowLight(Vector3 p,bool classroom=false)
        {
            var go=new GameObject("Light from window");
            go.transform.SetParent(root); go.transform.position=frame.MultiplyPoint3x4(p);
            var l=go.AddComponent<Light>(); l.type=LightType.Point; l.range=7;
            l.intensity=InBuildingB(go.transform.position)?.09f:.7f; l.color=new Color(.40f,.54f,.75f); l.shadows=LightShadows.None;
            RegisterLight(l,classroom:classroom);
        }
        public static void UpdateLights(Vector3 player)
        {
            if(Time.time<nextLightUpdate) return;
            nextLightUpdate=Time.time+.15f;
            for(int i=0;i<localLights.Count;i++)
            {
                var entry=localLights[i];
                Vector3 delta=entry.position-player;
                float distance2=delta.sqrMagnitude;
                float weight=0;
                if((!entry.needsPower || powered) && Mathf.Abs(delta.y)<5.4f && distance2<28*28)
                {
                    // Closed classrooms have solid walls. Fade only their fixed
                    // lights, keeping hall, corridor and flicker lighting intact.
                    weight=entry.roomIntensity>0?Mathf.InverseLerp(21*21,15*15,distance2):1;
                }
                if(weight==entry.weight) continue;
                if(entry.roomIntensity>0 && weight>0) entry.light.intensity=weight*entry.roomIntensity;
                if((weight>0)!=(entry.weight>0)) entry.light.enabled=weight>0;
                entry.weight=weight;
                localLights[i]=entry;
            }
            foreach(var bulb in faulty)
            {
                if(!bulb.light || !bulb.light.enabled) continue;
                bool dim=Mathf.Repeat(Time.time+bulb.shift,7.8f)<.32f;
                if(dim==(bulb.light.intensity<1)) continue;
                bulb.light.intensity=dim?.12f:1.48f;
                bulb.panel.sharedMaterial=dim?metal:glow;
            }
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

        // All generated groups use world coordinates. Keep their transforms at identity.
        static Transform Group(Transform parent,string name)
        {
            var group=new GameObject(name).transform;
            group.SetParent(parent,false);
            return group;
        }

        public static void Build(CampusGame game)
        {
            doorIndex=0;
            detailLayer=0;
            Routes.Clear();
            HingedDoor.ResetRegistry();
            frame=CampusFrame;
            var campus=new GameObject("МИФИ • Г / А / Б / 50").transform;
            var grounds=Group(campus,"Площадь и двор");
            root=grounds;
            faulty.Clear(); localLights.Clear(); Shards.Clear();
            details.Clear();
            if(!unitOrb) unitOrb=MakeOrb();
            powered=false; nextLightUpdate=0;
            trim=Mat(new Color(.17f,.20f,.19f));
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
            ceilingMat=Surface("night_ceiling",new Vector2(2,2));
            ceilingMat.SetFloat("_Glossiness",.13f);
            ceilingMat.SetFloat("_BumpScale",.43f);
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
            grass=Mat(new Color(.16f,.21f,.15f)); paper=Mat(new Color(.89f,.82f,.59f));
            red=Mat(new Color(.47f,.13f,.10f)); glow=Mat(new Color(.79f,.84f,.87f),true);
            poweredPanel=new Material(metal);
            // Outdoor paving stays below the interior floor slabs.
            Box("Ground",new Vector3(0,-4f,0),new Vector3(120,.5f,100),grass);
            MainSquare();
            frame=Matrix4x4.identity;
            SurveyMaterials();
            frame=StreetFrame;
            CampusGrounds();
            frame=Matrix4x4.identity;
            Foundations();
            var buildings=new Transform[3];
            for(int b=0;b<3;b++) buildings[b]=Group(campus,"Корпус "+CampusLayout.Prefix(b));
            var floors=new Transform[3];
            for(int f=0;f<CampusLayout.FloorCount;f++)
            {
                for(int b=0;b<3;b++) floors[b]=Group(buildings[b],"Этаж "+(f+1));
                root=floors[0];
                BuildMainFloor(f);
                foreach(int side in new [] {-1,1})
                {
                    root=floors[CampusLayout.Wing(side)];
                    BuildWingFloor(side,f);
                    if(CampusLayout.MainLink(f)) TeachingLink(side,f);
                    if(CampusLayout.DiningLink(f)) GlassLink(side);
                }
                for(int b=0;b<3;b++)
                {
                    root=Group(floors[b],"Помещения");
                    PlaceRooms(b,f);
                }
            }
            root=Group(campus,"Корпус 50");
            DiningBuilding();
            root=Group(buildings[0],"Вход и вестибюль");
            MainEntrance();
            ProtectiveEquipment(); Devices();
            SurveyLobby();
            SurveyGrounds();
            frame=CampusFrame;
            root=grounds;

            Action("Exit gate",new Vector3(0,1.25f,49),new Vector3(4,.25f,.25f),red,"exit");
            Sign("ВЫХОД",new Vector3(0,2.7f,48.8f),.65f,Quaternion.identity);
            ServiceYard();
            Pickup("ladder",new Vector3(7,.1f,41), "Стремянка");
            Pickup("flashlight",new Vector3(-3,.1f,39), "flashlight-spawn");
            var sun=new GameObject("Night sky light"); sun.transform.SetParent(root);
            var light=sun.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=.30f;
            skyLight=light; blackout=false;
            light.color=new Color(.55f,.65f,.79f); light.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(35,-25,0);
            RenderSettings.ambientLight=new Color(.17f,.19f,.22f);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.095f,.12f,.14f);
            RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.007f;
            RenderSettings.skybox=new Material(Resources.Load<Shader>("Shaders/CampusSky"));
            var patrols=new [] {new Vector3(-32,0,69),new Vector3(99,0,42),new Vector3(-99,0,RollDoor.z-4)};
            for(int i=0;i<patrols.Length;i++) CampusPatrol.Create(patrols[i],false,i);
            CampusPatrol.Create(MapPoint(new Vector3(0,0,35)),true,4);
            root=Group(campus,"Объединённая геометрия");
            CombineStaticGeometry(campus);
            FlushDetails();
            root=grounds;
            frame=Matrix4x4.identity;
            Debug.Log("Campus geometry ready.");
        }

        static void CombineStaticGeometry(Transform campus)
        {
            foreach(var filter in campus.GetComponentsInChildren<MeshFilter>())
            {
                var renderer=filter.GetComponent<MeshRenderer>();
                if(!renderer || !renderer.enabled || filter.gameObject==archiveGate || filter.GetComponentInParent<DoorLeaf>() ||
                    filter.GetComponentInParent<WorldAction>() || filter.name=="Fluorescent panel" ||
                    (filter.transform.parent && filter.transform.parent.name=="15 two-seat desks")) continue;
                if(!filter.sharedMesh || !filter.sharedMesh.isReadable || filter.sharedMesh.subMeshCount!=1) continue;
                QueueGeometry(filter.sharedMesh,filter.transform.localToWorldMatrix,renderer.sharedMaterial,filter.gameObject.layer);
                renderer.enabled=false;
            }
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
            if(kind=="ladder") LadderPickup=g;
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
                float a=Mathf.Max(x0,door-.65f), b=Mathf.Min(x1,door+.65f);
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
        static Vector3 FurnishDining(float w,float d)
        {
            Vector3 first=Vector3.zero;
            bool found=false;
            for(float x=-w/2+2;x<w/2-1.5f;x+=3.8f)
                for(float z=-d/2+2.25f;z<d/2-1.4f;z+=3.2f)
                {
                    if(Mathf.Abs(x)<1.9f) continue;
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
            FacilityDetails(plan);
            var marker=new GameObject(plan.Number);
            marker.transform.SetParent(root); marker.transform.position=frame.MultiplyPoint3x4(Vector3.zero);
            marker.transform.rotation=frame.rotation;
            var info=marker.AddComponent<CampusRoom>();
            info.Number=plan.Number; info.Kind=plan.Kind;
            info.Width=w-.28f; info.Length=d-.2f; info.Height=3.2f;
            foreach(int side in new [] {-1,1})
                Box("Facility partition",new Vector3(side*(w/2-.07f),h/2,0),new Vector3(.14f,h,d),interiorWall);
            Box("Facility back wall",new Vector3(0,h/2,d/2-.15f),new Vector3(w,h,.16f),interiorWall);
            // Multiple doors give the larger dining halls access from the corridor.
            int doors=Mathf.Max(1,Mathf.FloorToInt(w/18));
            if(doors%2==0) doors--;
            var openings=new float[doors];
            for(int i=0;i<doors;i++) openings[i]=(i-(doors-1)*.5f)*w/doors;
            if(plan.Kind=="office" || plan.Kind=="coffee" || plan.Kind=="dining")
                ShopFront(plan,openings);
            else WallX(-w/2,w/2,-d/2,0,openings);
            for(int i=0;i<doors;i++)
            {
                float x=openings[i];
                Box("Притолока",V(x,2.51f,-d/2),V(1.3f,.56f,.12f),metal);
                HingedDoor.Create(root,frame.MultiplyPoint3x4(V(x,0,-d/2)),frame.rotation,1.3f,2.22f,.1f,
                    walnut,metal,"room-"+plan.Number+(i==doors/2?"":"-"+i),false,false,
                    plan.Kind=="office" || plan.Kind=="coffee" || plan.Kind=="dining");
            }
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
                    foreach(int s in Both) CanteenTable(V(s*(w/2-2),0,-.7f));
                    for(int i=0;i<17;i++) Detail(V((i-8)*.48f,.48f,d/2-1.82f),V(.08f,.9f,.06f),walnut);
                    foreach(int s in Both) Plant(V(s*(w/2-.65f),0,d/2-1));
                }
                FurnishDining(w,d-4);
                if(plan.Page>=0) Action("Loose page",new Vector3(2.8f,1.06f,d/2-1.2f),new Vector3(.28f,.035f,.38f),paper,"page","50-"+plan.Page);
            }
        }

        public static void SetPower(bool on=true)
        {
            powered=on; nextLightUpdate=0;
            if(poweredPanel) poweredPanel.CopyPropertiesFromMaterial(on?glow:metal);
            foreach(var indicator in signals) if(indicator) indicator.sharedMaterial=on?signalGreen:signalRed;
        }
        public static void SetBlackout(bool value)
        {
            if(blackout==value) return;
            blackout=value;
            if(skyLight) skyLight.intensity=value ? .12f : .30f;
            RenderSettings.ambientLight=value ? new Color(.075f,.09f,.12f) : new Color(.17f,.19f,.22f);
        }
    }
}
