using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material brickFacade, mosaicFloor, asphalt, wet, stone, foliage, needles, bark, facadeGlass, bronze;
        static Material hallStone, hallFloor, hallPlaster, stairGranite;
        public static Material EntranceGlass { get; private set; }

        static void MainMaterials()
        {
            brickFacade=Surface("night_brick",new Vector2(6,.32f));
            brickFacade.SetFloat("_BumpScale",.35f);
            mosaicFloor=Surface("mefi_mosaic",new Vector2(12,6));
            mosaicFloor.SetFloat("_Glossiness",.38f);
            asphalt=Surface("mefi_asphalt",new Vector2(24,16));
            asphalt.SetFloat("_Glossiness",.42f);
            asphalt.SetFloat("_BumpScale",.16f);
            wet=new Material(Resources.Load<Shader>("Shaders/Puddle"));
            wet.mainTexture=Resources.Load<Texture2D>("Surfaces/mefi_puddle_color");
            stone=Surface("concrete_floor_01",new Vector2(2,1));
            stone.color=new Color(.91f,.86f,.76f);
            hallStone=Surface("mefi_hall_stone",Vector2.one);
            stairGranite=new Material(hallStone){color=new Color(.83f,.55f,.42f)};
            hallStone.SetFloat("_Glossiness",.42f);
            hallFloor=Surface("mefi_hall_floor",new Vector2(6,3));
            hallFloor.SetFloat("_Glossiness",.48f);
            hallPlaster=Surface("beige_wall_001",new Vector2(3,2));
            hallPlaster.color=new Color(1,.95f,.84f);
            foliage=Surface("mefi_leaves",new Vector2(3,3));
            foliage.SetFloat("_Glossiness",.06f);
            needles=new Material(foliage); needles.color=new Color(.65f,.85f,.85f);
            bark=Surface("white_oak_veneer",new Vector2(2,3)); bark.color=new Color(.42f,.33f,.24f);
            facadeGlass=Surface("night_glass",Vector2.one);
            facadeGlass.EnableKeyword("_EMISSION");
            facadeGlass.SetTexture("_EmissionMap",facadeGlass.mainTexture);
            facadeGlass.SetColor("_EmissionColor",new Color(.12f,.16f,.2f));
            facadeGlass.SetFloat("_Glossiness",.88f); facadeGlass.SetFloat("_Metallic",.38f);
            EntranceGlass=new Material(Resources.Load<Shader>("Shaders/EntranceGlass"));
            bronze=Mat(new Color(.23f,.105f,.07f)); bronze.SetFloat("_Glossiness",.48f);
        }

        static void Beam(string name,Vector3 a,Vector3 b,float width,Material mat,bool solid=false)
        {
            Vector3 delta=b-a;
            var g=Box(name,(a+b)/2,new Vector3(width,width,delta.magnitude),mat,solid);
            g.transform.rotation=Quaternion.LookRotation(delta.normalized);
        }
        static void FrontText(string text,Vector3 p,float size,Color? color=null)
            => Sign(text,p,size,Quaternion.Euler(0,180,0),color);

        static void MainSquare()
        {
            var old=frame; frame=StreetFrame;
            MainMaterials();
            Box("Wet asphalt square",new Vector3(0,-.045f,107.5f),new Vector3(138,.12f,41),asphalt);
            var random=new System.Random(481);
            for(int i=0;i<38;i++)
            {
                float x=(float)(random.NextDouble()*120-60), z=94+(float)random.NextDouble()*28;
                var rotation=Quaternion.Euler(0,(float)random.NextDouble()*180,0)*Quaternion.Euler(-90,0,0);
                Picture("Rain puddle",new Vector3(x,CampusLayout.Street+.019f+i*.0001f,z),rotation,
                    2+(float)random.NextDouble()*6,.8f+(float)random.NextDouble()*2.8f,wet);
            }
            int seed=0;
            var colors=new[]{red,Mat(new Color(.08f,.32f,.53f)),Mat(new Color(.15f,.41f,.25f)),
                Mat(new Color(.55f,.36f,.10f)),Mat(new Color(.32f,.16f,.43f))};
            foreach(int side in new[]{-1,1})
            {
                for(int i=0;i<4;i++)
                {
                    float x=side*(21+i*12), z=92.5f+(i%2)*2;
                    Box("Lawn curb",new Vector3(x,.10f,z),new Vector3(10,.2f,5.5f),stone);
                    Box("Lawn",new Vector3(x,.22f,z),new Vector3(9.6f,.06f,5.1f),grass);
                    LandscapeTree(new Vector3(x,.25f,z),seed++,i%3!=1);
                    for(int j=0;j<5;j++)
                    {
                        float xx=x-4+j*2;
                        Box("Flower bed",new Vector3(xx,.26f,z+2),new Vector3(1.7f,.13f,.65f),foliage,false);
                        Box("Flower color",new Vector3(xx,.34f,z+2),new Vector3(1.4f,.05f,.38f),j%2==0?red:paper,false);
                    }
                    for(int j=0;j<=5;j++)
                        Box("Garden fence post",new Vector3(x-5+j*2,.4f,z+2.85f),new Vector3(.065f,.75f,.065f),metal,false);
                    Box("Garden rail",new Vector3(x,.66f,z+2.85f),new Vector3(10,.055f,.055f),metal,false);
                }
                for(int i=0;i<3;i++)
                    LandscapeTree(new Vector3(side*(34+i*13),0,106+(i%2)*6),seed++,i!=1);
                for(int i=0;i<3;i++)
                {
                    float x=side*(14+i*2.15f), z=90.2f;
                    Box("Flag base",new Vector3(x,.10f,z),new Vector3(.55f,.2f,.55f),stone);
                    Box("Flag pole",new Vector3(x,2.1f,z),new Vector3(.065f,4.2f,.065f),metal);
                    var flag=Box("University flag",new Vector3(x+.35f,3.04f,z),new Vector3(.65f,1.9f,.035f),colors[(seed+i+(side+1))%5],false);
                    flag.transform.rotation=Quaternion.Euler(0,12,side*3);
                }
                for(int i=0;i<2;i++)
                {
                    float x=side*(24+i*24), z=101;
                    Box("Street lamp post",new Vector3(x,3,z),new Vector3(.12f,6,.12f),metal);
                    Beam("Lamp arm",new Vector3(x,5.85f,z),new Vector3(x-side*.9f,6.1f,z),.12f,metal);
                    Box("Lamp head",new Vector3(x-side*.9f,6.05f,z),new Vector3(.8f,.17f,.36f),glow,false);
                }
            }
            frame=old;
        }

        static void LandscapeTree(Vector3 p,int seed,bool conifer)
        {
            var rng=new System.Random(seed*173+42);
            float h=conifer?9+(float)rng.NextDouble()*5:7+(float)rng.NextDouble()*4;
            Box("Tree trunk",p+Vector3.up*h*.26f,new Vector3(.45f,h*.52f,.45f),bark);
            if(conifer)
            {
                for(int layer=0;layer<7;layer++)
                {
                    float y=h*(.25f+layer*.098f), radius=h*(.28f-layer*.033f);
                    var verts=new System.Collections.Generic.List<Vector3>();
                    var uv=new System.Collections.Generic.List<Vector2>();
                    var tris=new System.Collections.Generic.List<int>();
                    int sides=18;
                    for(int j=0;j<=sides;j++)
                    {
                        float a=2*Mathf.PI*j/sides, rr=radius*(.86f+(float)rng.NextDouble()*.24f);
                        verts.Add(p+new Vector3(Mathf.Cos(a)*rr,y-(float)rng.NextDouble()*.3f,Mathf.Sin(a)*rr));
                        verts.Add(p+new Vector3(Mathf.Cos(a)*radius*.12f,y+h*.24f,Mathf.Sin(a)*radius*.12f));
                        uv.Add(new Vector2((float)j/sides*3,0)); uv.Add(new Vector2((float)j/sides*3,1));
                        if(j<sides) { int n=j*2; tris.AddRange(new[]{n,n+1,n+2,n+1,n+3,n+2}); }
                    }
                    var mesh=new Mesh(); mesh.SetVertices(verts); mesh.SetUVs(0,uv); mesh.SetTriangles(tris,0);
                    mesh.RecalculateNormals(); mesh.RecalculateBounds();
                    QueueGeometry(mesh,frame,needles,0);
                    Object.Destroy(mesh); // Deferred until after the static batches are built.
                }
            }
            else
            {
                for(int j=0;j<11;j++)
                {
                    float a=j*2.4f, r=h*(.10f+(float)rng.NextDouble()*.19f);
                    Vector3 q=p+new Vector3(Mathf.Cos(a)*r,h*(.58f+(float)rng.NextDouble()*.31f),Mathf.Sin(a)*r);
                    Beam("Branch",p+Vector3.up*h*.4f,q,.14f,bark);
                    QueueGeometry(unitOrb,frame*Matrix4x4.TRS(q,Quaternion.identity,V(h*.36f,h*.30f,h*.36f)),foliage,0);
                }
            }
        }

        static void MainEntrance()
        {
            var old=frame; frame=Matrix4x4.identity;
            // Roofline and masonry facing on the front of G.
            for(int f=0;f<4;f++)
            {
                float y=f*CampusLayout.StoreyHeight;
                for(int x=-6;x<=6;x+=12)
                {
                    Box("Brick spandrel",new Vector3(x,y+3.00f,80.46f),new Vector3(12,.76f,.13f),brickFacade,false);
                    if(f>0)
                    {
                        Box("Brick sill",new Vector3(x,y+.34f,80.46f),new Vector3(12,.65f,.13f),brickFacade,false);

                        if(Mathf.Abs(x)%24==6)
                        {
                            Box("Facade air conditioner",new Vector3(x,y+.63f,80.80f),new Vector3(.85f,.43f,.43f),stone,false);
                            for(int l=0;l<4;l++)
                                Box("AC grille",new Vector3(x,y+.48f+l*.085f,81.02f),new Vector3(.68f,.024f,.025f),metal,false);
                        }
                    }
                }
            }
            Box("Roof parapet",new Vector3(0,13.8f,79.96f),new Vector3(27.6f,.5f,.5f),brickFacade);
            for(int i=-2;i<=2;i++)
                Detail(V(i*2.35f,15.38f,80.08f),V(.09f,2.7f,.25f),metal);
            Detail(V(0,15.26f,80.14f),V(10.3f,.09f,.16f),metal);
            Detail(V(0,14.31f,80.14f),V(22,.065f,.16f),metal);
            var redFace=Mat(new Color(1,.08f,.045f),true);
            var redEdge=Mat(new Color(.49f,.035f,.023f));
            // Two lines, each stored as front and return triangle lists in facade coordinates.
            using(var reader=new System.IO.BinaryReader(new System.IO.MemoryStream(
                Resources.Load<TextAsset>("FacadeLetters").bytes)))
            for(int part=0;part<4;part++)
            {
                int count=reader.ReadInt32();
                var points=new Vector3[count];
                var indices=new int[count];
                for(int i=0;i<count;i++)
                {
                    points[i]=V(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                    indices[i]=i;
                }
                var letters=new Mesh{name="МИФИ",vertices=points,triangles=indices};
                letters.RecalculateNormals();
                QueueGeometry(letters,frame,part%2==0?redFace:redEdge,0);
                UnityEngine.Object.Destroy(letters);
            }
            Box("Canopy roof",new Vector3(0,4.04f,83.8f),new Vector3(27,.32f,7.2f),bronze);
            Box("Canopy soffit",new Vector3(0,3.86f,83.8f),new Vector3(26.7f,.06f,7),metal,false);
            var pierBrick=new Material(brickFacade){mainTextureScale=new Vector2(.66f,1.42f)};
            foreach(int s in new[]{-1,1})
            {
                Box("Entrance stone pier",new Vector3(s*10.2f,1.92f,82.1f),new Vector3(1.35f,3.84f,1.5f),pierBrick);
                Beam("Canopy brace",new Vector3(s*13,0,84.7f),new Vector3(s*12,3.82f,85.4f),.16f,metal,true);
            }
            for(int x=-10;x<=10;x+=4) Lamp(new Vector3(x,3.78f,83.5f),false);
            Porch(V(0,0,87),0,24,0,false);
            MainVestibuleDoors();
            GrandStaircase();
            frame=old;
        }

        static void MainVestibuleDoors()
        {
            foreach(float z in new[]{80.24f,78.25f})
            {
                foreach(float x in new[]{-5.4f,0f,5.4f})
                {
                    HingedDoor.Create(root,V(x,0,z),Yaw(0),2.72f,2.29f,.1f,
                        bronze,metal,"main-bay-"+z+"-"+x,false,false,true,x<0,x==0,doubleLeaf:true,heavy:true);
                    Box("Фрамуга",V(x,2.34f,z),V(4.44f,.1f,.16f),bronze);
                    Box("Стекло фрамуги",V(x,2.74f,z),V(4.4f,.7f,.035f),EntranceGlass);
                    foreach(int s in Both)
                    {
                        float u=x+s*1.79f;
                        Box("Цоколь витража",V(u,.36f,z),V(.86f,.72f,.16f),bronze);
                        Box("Стекло тамбура",V(u,1.51f,z),V(.86f,1.58f,.035f),EntranceGlass);
                        foreach(float dx in new[]{1.4f,2.18f})
                            Detail(V(x+s*dx,1.55f,z),V(.08f,3.1f,.16f),bronze);
                    }
                    if(z<79)
                    {
                        Detail(V(x,3.08f,z-.21f),V(.74f,.22f,.07f),railGreen);
                        Sign("ВЫХОД",V(x,3.08f,z-.25f),.14f,Yaw(0),Color.white);
                    }
                }
                Box("Перемычка",V(0,3.23f,z),V(27.6f,.34f,.4f),hallPlaster);
                foreach(int s in Both)
                {
                    Box("Простенок",V(s*2.7f,1.54f,z),V(.96f,3.08f,.48f),hallPlaster);
                    Box("Торец тамбура",V(s*10.71f,1.54f,z),V(6.18f,3.08f,.4f),hallPlaster);
                }
            }
            foreach(int s in Both)
            {
                Detail(V(s*5.4f,.012f,77.86f),V(3.2f,.024f,4.78f),chairMat);
                Detail(V(s*5.4f,.029f,77.86f),V(.073f,.009f,4.78f),ivoryPaint);
                for(int i=0;i<38;i++)
                    Detail(V(s*5.4f,.025f,75.5f+i*.125f),V(3.18f,.003f,.018f),trim);
            }
        }

        static void StairRail(Vector3 a,Vector3 b,bool guard=false)
        {
            Vector3 delta=b-a;
            float height=guard?.85f:.47f;
            var wallPart=Box("Stone balustrade",(a+b)/2+Vector3.up*height/2,
                new Vector3(.16f,height,delta.magnitude),hallStone,true);
            wallPart.transform.rotation=Quaternion.LookRotation(delta.normalized);
            Beam("Balustrade cap",a+Vector3.up*height,b+Vector3.up*height,.19f,hallStone);
            if(guard) return;
            Beam("Handrail",a+Vector3.up*.92f,b+Vector3.up*.92f,.065f,bronze,true);
            int n=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/2.5f));
            for(int i=0;i<=n;i++)
            {
                Vector3 p=Vector3.Lerp(a,b,(float)i/n);
                Box("Handrail support",p+Vector3.up*.70f,new Vector3(.045f,.45f,.045f),metal,false);
            }
        }

        static void StairSoffit(Vector3 a,Vector3 b,float width)
        {
            Vector3 delta=b-a;
            var slab=Box("Stair underside",(a+b)/2-Vector3.up*.21f,
                new Vector3(width,.20f,delta.magnitude),hallStone,false);
            slab.transform.rotation=Quaternion.LookRotation(delta.normalized);
        }

        // Open metal balusters, with a continuous collision rail at the edge.
        static void LandingGuard(Vector3 a,Vector3 b)
        {
            Rail(a+Vector3.up*.085f,b+Vector3.up*.085f,.06f,slate);
            int n=Mathf.CeilToInt((b-a).magnitude/.23f);
            for(int j=0;j<=n;j++)
                Detail(Vector3.Lerp(a,b,(float)j/n)+Vector3.up*.49f,V(.036f,.93f,.036f),silver);
            Beam("Деревянный поручень",a+Vector3.up*.97f,b+Vector3.up*.97f,.085f,walnut,true);
        }

        static void GrandStaircase()
        {
            const float edge=CampusLayout.FlightEdge, turn=CampusLayout.StairTurn;
            const float front=CampusLayout.StairFront, start=CampusLayout.StairStart;
            const int count=CampusLayout.MainSteps;
            const float sideRun=CampusLayout.SideTread, backRun=CampusLayout.ReturnTread;
            for(int f=0;f<3;f++)
            {
                float foot=CampusLayout.MainStart(f), run=CampusLayout.MainTread(f);
                float y=f*H, first=CampusLayout.FirstTurn(f), mid=CampusLayout.Landing(f), end=y+H;
                for(int i=0;i<count;i++)
                {
                    float top=y+(first-y)*(i+1)/count;
                    Box("Central stair tread",V(0,top-.15f,foot-(i+.5f)*run),V(4.2f,.30f,run+.003f),hallStone);
                }
                StairSoffit(V(0,y,foot),V(0,first,front),4.2f);
                Box("Central half landing",V(0,first-.1f,turn),V(4.2f,.2f,2.6f),hallFloor);
                foreach(int s in Both)
                {
                    float x=s*CampusLayout.StairExit;
                    StairRail(V(s*2.08f,y,foot),V(s*2.08f,first,front));
                    for(int i=0;i<CampusLayout.SideSteps;i++)
                    {
                        float top=first+(mid-first)*(i+1)/CampusLayout.SideSteps;
                        Box("Side stair tread",V(s*(2.1f+(i+.5f)*sideRun),top-.15f,turn),
                            V(sideRun+.003f,.30f,2.6f),stairGranite);
                    }
                    StairSoffit(V(s*2.1f,first,turn),V(s*5.4f,mid,turn),2.6f);
                    StairRail(V(s*2.1f,first,front),V(s*5.4f,mid,front));
                    const float back=CampusLayout.ReturnStart;
                    Slab(x-1.2f,x+1.2f,CampusLayout.StairBack,back,mid,hallFloor);
                    // The handrail continues across the window, as in the two landing photos.
                    LandingGuard(V(s*7.44f,mid,56.12f),V(s*7.44f,mid,back));
                    float h=mid+2.12f;
                    Detail(V(s*5.455f,h,61.07f),V(.13f,.29f,1.1f),silver);
                    Detail(V(s*5.53f,h,61.07f),V(.047f,.21f,1.01f),glow);
                    AddWindowLight(V(x,h-.16f,61.16f));
                    for(int i=0;i<CampusLayout.ReturnSteps;i++)
                    {
                        float top=mid+(end-mid)*(i+1)/CampusLayout.ReturnSteps;
                        float z=back+(i+.5f)*backRun;
                        Box("Обратный марш у лифта",V(x,top-.15f,z),V(2.4f,.30f,backRun+.002f),stairGranite);
                        Detail(V(x,top+.003f,z-backRun/2+.037f),V(2.32f,.006f,.034f),bronze);
                    }
                    StairSoffit(V(x,mid,back),V(x,end,start),2.4f);
                    foreach(float u in new[]{5.51f,edge-.16f})
                    {
                        Rail(V(s*u,mid+1,back),V(s*u,end+1,start),.075f,walnut);
                        for(int j=0;j<=5;j++)
                            Detail(V(s*(u<6?5.45f:7.69f),Mathf.Lerp(mid,end,j/5f)+.96f,back+.06f+j*.97f),V(.16f,.064f,.052f),silver);
                    }
                }
            }

            // Only the start of the roof flight is accessible. The obstruction
            // closes the whole width before the headroom under the roof runs out.
            for(int i=0;i<10;i++)
                Box("Марш на крышу",V(0,3*H+.17f*(i+1)-.11f,start-(i+.5f)*.42f),V(4.2f,.22f,.422f),stone);
            foreach(int s in Both)
            {
                StairRail(V(s*2.08f,3*H,start),V(s*2.08f,3*H+1.7f,start-4.2f));
                Beam("Заколоченный марш",V(-2.04f,3*H+1.84f+s*.66f,63.68f),
                    V(2.04f,3*H+1.84f-s*.66f,63.68f),.16f,walnut,true);
            }
            Box("Заблокировано",V(0,3*H+1.96f,61.32f),V(4.2f,2.95f,.18f),slate);
            for(int i=-2;i<=2;i++)
            {
                var rubble=Box("Завал на крышу",V(i*.8f,3*H+1.35f,63.1f),V(1.05f,1.34f,1.08f),stone);
                rubble.transform.Rotate(i*9,13*i,6*i);
            }
            Box("Ограждение крыши",V(0,3*H+1.9f,63.61f),V(4.18f,2.6f,.06f),metal)
                .GetComponent<Renderer>().enabled=false;
            Detail(V(0,3*H+1.94f,63.85f),V(1.84f,.34f,.06f),emergency);
            FrontText("НА КРЫШУ  /  ЗАКРЫТО",V(0,3*H+1.94f,63.89f),.12f,Color.white);
        }

        static void Picture(string name,Vector3 position,Quaternion rotation,float width,float height,Material material,Rect? crop=null)
        {
            var g=new GameObject(name); g.transform.SetParent(root);
            if(width<1 && height<1) g.layer=Furnishings;
            g.transform.SetPositionAndRotation(position,rotation);
            var mesh=new Mesh();
            mesh.vertices=new[]{new Vector3(-width/2,-height/2,0),new Vector3(width/2,-height/2,0),
                new Vector3(width/2,height/2,0),new Vector3(-width/2,height/2,0)};
            Rect uv=crop??new Rect(0,0,1,1);
            mesh.uv=new[]{V2(uv.xMax,uv.yMin),uv.min,V2(uv.xMin,uv.yMax),uv.max};
            mesh.triangles=new[]{0,1,2,0,2,3}; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial=material;
        }

        static void WallExhibition(float width,float depth)
        {
            float x=(width/2+.75f)/2;
            Box("Фоторамка",V(x,1.88f,-depth/2-.115f),V(.91f,.62f,.05f),bronze,false);
            Picture("Кампус",frame.MultiplyPoint3x4(V(x,1.88f,-depth/2-.145f)),
                frame.rotation*Yaw(180),.84f,.55f,campusPhotos[0]);
        }
    }
}
