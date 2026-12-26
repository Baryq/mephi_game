using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material brickFacade, mosaicFloor, asphalt, wet, stone, foliage, needles, bark, facadeGlass, bronze;
        static Material hallStone, hallFloor, hallPlaster;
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
            var old=frame; frame=Matrix4x4.identity;
            MainMaterials();
            Box("Wet asphalt square",new Vector3(0,-.045f,115),new Vector3(138,.12f,62),asphalt);
            var random=new System.Random(481);
            for(int i=0;i<38;i++)
            {
                float x=(float)(random.NextDouble()*120-60), z=94+(float)random.NextDouble()*49;
                var rotation=Quaternion.Euler(0,(float)random.NextDouble()*180,0)*Quaternion.Euler(-90,0,0);
                Picture("Rain puddle",new Vector3(x,.019f+i*.0001f,z),rotation,
                    2+(float)random.NextDouble()*6,.8f+(float)random.NextDouble()*2.8f,wet);
            }
            int seed=0;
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
                    var colors=new[]{red,Mat(new Color(.08f,.32f,.53f)),Mat(new Color(.15f,.41f,.25f)),
                        Mat(new Color(.55f,.36f,.10f)),Mat(new Color(.32f,.16f,.43f))};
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
                    var g=new GameObject("Spruce branches"); g.transform.SetParent(root);
                    g.AddComponent<MeshFilter>().sharedMesh=mesh; g.AddComponent<MeshRenderer>().sharedMaterial=needles;
                }
            }
            else
            {
                for(int j=0;j<11;j++)
                {
                    float a=j*2.4f, r=h*(.10f+(float)rng.NextDouble()*.19f);
                    Vector3 q=p+new Vector3(Mathf.Cos(a)*r,h*(.58f+(float)rng.NextDouble()*.31f),Mathf.Sin(a)*r);
                    Beam("Branch",p+Vector3.up*h*.4f,q,.14f,bark);
                    var g=GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name="Leaf crown"; g.transform.SetParent(root);
                    g.transform.position=q; g.transform.localScale=new Vector3(h*.36f,h*.30f,h*.36f);
                    g.GetComponent<Renderer>().sharedMaterial=foliage; Object.Destroy(g.GetComponent<Collider>());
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
                    Box("Brick spandrel",new Vector3(x,y+3.00f,87.46f),new Vector3(12,.76f,.13f),brickFacade,false);
                    if(f>0 || Mathf.Abs(x)>18)
                    {
                        Box("Brick sill",new Vector3(x,y+.34f,87.46f),new Vector3(12,.65f,.13f),brickFacade,false);
                        for(int k=0;k<4;k++)
                        {
                            float xx=x-4.5f+k*3;
                            Box("Window surround",new Vector3(xx,y+1.66f,87.48f),new Vector3(2.94f,1.98f,.15f),stone,false);
                            Box("Window glazing",new Vector3(xx,y+1.66f,87.59f),new Vector3(2.72f,1.76f,.08f),facadeGlass,false);
                            Box("Window mullion",new Vector3(xx,y+1.66f,87.65f),new Vector3(.065f,1.8f,.06f),paper,false);
                            Box("Window transom",new Vector3(xx,y+1.12f,87.65f),new Vector3(2.76f,.06f,.06f),paper,false);
                        }
                        if(f>0 && Mathf.Abs(x)%24==6)
                        {
                            Box("Facade air conditioner",new Vector3(x,y+.63f,87.80f),new Vector3(.85f,.43f,.43f),stone,false);
                            for(int l=0;l<4;l++)
                                Box("AC grille",new Vector3(x,y+.48f+l*.085f,88.02f),new Vector3(.68f,.024f,.025f),metal,false);
                        }
                    }
                }
            }
            Box("Roof parapet",new Vector3(0,13.8f,86.96f),new Vector3(27.6f,.5f,.5f),brickFacade);
            FrontText("МИФИ",new Vector3(0,16.0f,87.45f),2.5f,new Color(1,.20f,.14f));
            FrontText("НАЦИОНАЛЬНЫЙ ИССЛЕДОВАТЕЛЬСКИЙ ЯДЕРНЫЙ УНИВЕРСИТЕТ",
                new Vector3(0,14.25f,87.45f),.70f,new Color(1,.30f,.20f));
            Box("Entrance landing",new Vector3(0,.22f,89.38f),new Vector3(25,.44f,4.62f),stone);
            for(int s=0;s<4;s++)
            {
                float height=(4-s)*.11f;
                Box("Broad entrance step",new Vector3(0,height/2,91.95f+s*.56f),new Vector3(25+s*.22f,height,.58f),stone);
            }
            Box("Canopy roof",new Vector3(0,4.04f,90.8f),new Vector3(27,.32f,7.2f),bronze);
            Box("Canopy soffit",new Vector3(0,3.86f,90.8f),new Vector3(26.7f,.06f,7),metal,false);
            var pierBrick=new Material(brickFacade){mainTextureScale=new Vector2(.66f,1.42f)};
            foreach(int s in new[]{-1,1})
            {
                Box("Entrance stone pier",new Vector3(s*10.2f,2.12f,89.1f),new Vector3(1.35f,3.36f,1.5f),pierBrick);
                Beam("Canopy brace",new Vector3(s*13,.35f,91.7f),new Vector3(s*12,3.82f,92.4f),.16f,metal,true);
            }
            for(int x=-10;x<=10;x+=4) Lamp(new Vector3(x,3.78f,90.5f),false);
            MainVestibuleDoors();
            Box("Lobby floor",new Vector3(0,.22f,80.8f),new Vector3(27.5f,.44f,12.6f),mosaicFloor);
            Box("Rear hall floor",new Vector3(0,.22f,69.5f),new Vector3(27.5f,.44f,10),mosaicFloor);
            foreach(int s in new[]{-1,1})
                for(int i=0;i<3;i++)
                {
                    float h=(3-i)*.11f;
                    Box("Hall side step",new Vector3(s*(13.94f+i*.38f),h/2,69.75f),
                        new Vector3(.4f,h,4.5f),stone);
                    Box("Hall rear step",new Vector3(s*12.1f,h/2,64.3f-i*.38f),
                        new Vector3(3.2f,h,.4f),stone);
                }
            LobbyColumns();
            GrandStaircase();
            for(int x=-9;x<=9;x+=3)
            {
                Box("Lobby ceiling panel",new Vector3(x,3.27f,85.2f),new Vector3(1.7f,.06f,.8f),glow,false);
                Lamp(new Vector3(x,3.20f,85.2f),false);
            }
            LobbyDetails();
            frame=old;
        }

        static void MainVestibuleDoors()
        {
            foreach(float z in new[]{87.24f,85.25f})
            {
                foreach(float x in new[]{-7.5f,0f,7.5f})
                {
                    // Entering from the square faces -Z, so the right-hand bay is at -X.
                    HingedDoor.Create(root,new Vector3(x,.44f,z),Quaternion.identity,3.3f,2.52f,.1f,
                        bronze,metal,"main-bay-"+z+"-"+x,false,false,true,x<0,x==0);
                }
                float[] edges={-13.75f,-9.15f,-5.85f,-1.65f,1.65f,5.85f,9.15f,13.75f};
                for(int i=0;i<edges.Length;i+=2)
                {
                    float x=(edges[i]+edges[i+1])/2, w=edges[i+1]-edges[i];
                    FixedVestibule(x,z,w);
                }
                Box("Door transom frame",new Vector3(0,3.16f,z),new Vector3(27.5f,.39f,.17f),bronze);
                foreach(float x in new[]{-7.5f,0f,7.5f})
                    Box("Door transom glass",new Vector3(x,3.17f,z+.095f),new Vector3(3.13f,.23f,.025f),EntranceGlass,false);
                foreach(float x in new[]{-3.75f,3.75f})
                    Box("Vestibule pier",new Vector3(x,1.94f,z),new Vector3(.92f,3.0f,.65f),interiorWall);
            }
            foreach(float x in new[]{-7.5f,0f,7.5f})
            {
                Sign("ВЫХОД",new Vector3(x,3.29f,85.12f),.15f,Quaternion.identity);
                Box("Vestibule mat",new Vector3(x,.457f,86.25f),new Vector3(3.35f,.03f,1.55f),trim,false);
            }
        }

        static void FixedVestibule(float x,float z,float width)
        {
            Box("Fixed lower panel",new Vector3(x,.88f,z),new Vector3(width,.88f,.16f),bronze);
            foreach(int s in new[]{-1,1})
                Box("Fixed frame",new Vector3(x+s*(width/2-.06f),1.87f,z),new Vector3(.12f,2.86f,.16f),bronze);
            Box("Fixed glass",new Vector3(x,2.26f,z),new Vector3(width-.20f,1.82f,.022f),EntranceGlass);
            Box("Fixed sill",new Vector3(x,1.35f,z),new Vector3(width,.10f,.16f),bronze);
        }

        static void LobbyColumns()
        {
            for(int f=0;f<4;f++)
            {
                float y=f==0?.44f:f*CampusLayout.StoreyHeight;
                float top=(f+1)*CampusLayout.StoreyHeight;
                foreach(float x in new[]{-4.8f,4.8f})
                    foreach(float z in new[]{77.2f,82.1f})
                    {
                        if(f>0 && z>80 && (f==3 || Mathf.Abs(x)<4.2f)) continue;
                        Box("Column plinth",new Vector3(x,y+.10f,z),new Vector3(1,.20f,1),hallStone);
                        for(int panel=0;panel<4;panel++)
                            Box("Marble column panel",new Vector3(x,y+(top-y)*(panel+.5f)/4,z),
                                new Vector3(.84f,(top-y)/4-.008f,.84f),hallStone);
                        Box("Column capital",new Vector3(x,top-.10f,z),new Vector3(1,.20f,1),hallStone);
                    }
                foreach(int side in new[]{-1,1})
                    Box("Hall plaster wall",new Vector3(side*13.76f,(y+top)/2,80.95f),
                        new Vector3(.06f,top-y,11.9f),hallPlaster,false);
                foreach(float z in new[]{77.2f,82.1f})
                {
                    if(f>0 && z>80) continue;
                    Box("Ceiling beam",new Vector3(0,top-.16f,z),new Vector3(27.5f,.28f,.42f),interiorWall,false);
                    for(int x=-10;x<=10;x+=4)
                    {
                        Box("Hall light panel",new Vector3(x,top-.23f,z+1.1f),new Vector3(1.55f,.055f,.72f),glow,false);
                        var lightObject=new GameObject("Hall lighting"); lightObject.transform.SetParent(root);
                        lightObject.transform.position=new Vector3(x,top-.38f,z+1.1f);
                        var l=lightObject.AddComponent<Light>(); l.type=LightType.Point; l.range=6.5f;
                        l.intensity=1.08f; l.color=new Color(1,.87f,.73f); l.shadows=LightShadows.None;
                        RegisterLight(l);
                    }
                }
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

        static void GrandStaircase()
        {
            for(int f=0;f<3;f++)
            {
                float start=f==0?.44f:f*CampusLayout.StoreyHeight;
                float end=(f+1)*CampusLayout.StoreyHeight, mid=(start+end)/2;
                for(int i=0;i<10;i++)
                {
                    float y=start+(mid-start)*(i+1)/10;
                    Box("Central stair tread",new Vector3(0,y-.12f,75-(i+.5f)*.52f),
                        new Vector3(4.2f,.24f,.525f),hallStone);
                }
                StairSoffit(new Vector3(0,start,75),new Vector3(0,mid,69.8f),4.2f);
                Box("Central half landing",new Vector3(0,mid-.10f,68.5f),new Vector3(4.2f,.20f,2.6f),hallStone);
                foreach(int s in new[]{-1,1})
                {
                    // The side flights sit behind the wall at the back of the hall.
                    Box("Stair wing front wall",new Vector3(s*6.3f,(start+end)/2,70.00f),
                        new Vector3(8.4f,end-start,.20f),hallPlaster);
                    Box("Stair wing wall skirting",new Vector3(s*6.3f,start+.14f,70.12f),
                        new Vector3(8.4f,.28f,.06f),hallStone,false);
                    Box("Stair portal pier",new Vector3(s*2.65f,(start+end)/2,70.14f),
                        new Vector3(.56f,end-start,.46f),hallStone);
                    Box("Stair wing wood panel",new Vector3(s*7.0f,start+1.6f,70.13f),
                        new Vector3(3.0f,1.9f,.06f),wood,false);
                    var poster=Surface("mefi_notice",Vector2.one);
                    Picture("Stair wing notice",new Vector3(s*7.0f,start+1.6f,70.18f),
                        Quaternion.identity,.85f,1.28f,poster);
                    var lightObject=new GameObject("Stair wall light"); lightObject.transform.SetParent(root);
                    lightObject.transform.position=new Vector3(s*6.3f,end-.35f,71.3f);
                    var light=lightObject.AddComponent<Light>(); light.type=LightType.Point;
                    light.range=4; light.intensity=1.6f; light.color=new Color(1,.86f,.68f);
                    RegisterLight(light);
                    StairRail(new Vector3(s*2.08f,start,75),new Vector3(s*2.08f,mid,69.8f));
                    for(int i=0;i<10;i++)
                    {
                        float y=mid+(end-mid)*(i+1)/10;
                        Box("Side stair tread",new Vector3(s*(2.1f+(i+.5f)*.84f),y-.12f,68.5f),
                            new Vector3(.845f,.24f,2.6f),hallStone);
                    }
                    StairSoffit(new Vector3(s*2.1f,mid,68.5f),new Vector3(s*10.5f,end,68.5f),2.6f);
                    foreach(float z in new[]{67.2f,69.8f})
                        StairRail(new Vector3(s*2.1f,mid,z),new Vector3(s*10.5f,end,z));
                }
                StairRail(new Vector3(-2.1f,mid,67.2f),new Vector3(2.1f,mid,67.2f));
            }
            for(int f=0;f<4;f++)
            {
                float y=f==0?.44f:f*CampusLayout.StoreyHeight;
                float top=(f+1)*CampusLayout.StoreyHeight;
                Box("Wall behind central stairs",new Vector3(0,(y+top)/2,65.8f),
                    new Vector3(21,top-y,.22f),hallPlaster);
                Box("Stair hall notice frame",new Vector3(0,y+1.85f,65.95f),
                    new Vector3(3.2f,1.05f,.10f),bronze,false);
                FrontText("МИФИ",new Vector3(0,y+1.85f,66.02f),.42f,new Color(.83f,.73f,.47f));
                if(f==0) continue;
                foreach(int s in new[]{-1,1})
                {
                    StairRail(new Vector3(s*10.5f,y,66),new Vector3(s*10.5f,y,67.15f),true);
                    StairRail(new Vector3(s*10.5f,y,69.85f),new Vector3(s*10.5f,y,75),true);
                    StairRail(new Vector3(s*2.1f,y,75),new Vector3(s*10.5f,y,75),true);
                }
                if(f==3) StairRail(new Vector3(-2.1f,y,75),new Vector3(2.1f,y,75),true);
            }
        }

        static void Picture(string name,Vector3 position,Quaternion rotation,float width,float height,Material material)
        {
            var g=new GameObject(name); g.transform.SetParent(root);
            g.transform.SetPositionAndRotation(position,rotation);
            var mesh=new Mesh();
            mesh.vertices=new[]{new Vector3(-width/2,-height/2,0),new Vector3(width/2,-height/2,0),
                new Vector3(width/2,height/2,0),new Vector3(-width/2,height/2,0)};
            mesh.uv=new[]{Vector2.right,Vector2.zero,Vector2.up,Vector2.one};
            mesh.triangles=new[]{0,1,2,0,2,3}; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial=material;
        }

        static Material exhibitionNotice;

        static void WallExhibition(float width,float depth)
        {
            if(!exhibitionNotice) exhibitionNotice=Surface("mefi_notice",Vector2.one);
            // Center the frame on the solid wall beside the classroom entrance.
            float x=(width/2+.75f)/2;
            float wallZ=-depth/2;
            Box("Exhibition frame",new Vector3(x,1.95f,wallZ-.115f),
                new Vector3(.88f,1.32f,.05f),bronze,false);
            Picture("Exhibition poster",frame.MultiplyPoint3x4(new Vector3(x,1.95f,wallZ-.145f)),
                frame.rotation*Quaternion.Euler(0,180,0),.80f,1.23f,exhibitionNotice);
        }

        static void LobbyDetails()
        {
            var notice=Surface("mefi_notice",Vector2.one);
            var gallery=Surface("mefi_gallery",Vector2.one);
            for(int f=0;f<4;f++)
            {
                float y=f==0?.44f:f*CampusLayout.StoreyHeight;
                foreach(float x in new[]{-4.8f,4.8f})
                    foreach(float z in new[]{77.2f,82.1f})
                        foreach(int face in new[]{-1,1})
                            if(f!=3 || z<80) Picture("Column exhibition",new Vector3(x,y+1.45f,z+face*.435f),
                                Quaternion.Euler(0,face==1?0:180,0),.62f,.98f,notice);
                foreach(int side in new[]{-1,1})
                {
                    Box("Gallery wood frame",new Vector3(side*13.70f,y+1.65f,79.7f),
                        new Vector3(.10f,2.3f,5.1f),wood,false);
                    Picture("University gallery",new Vector3(side*13.63f,y+1.65f,79.7f),
                        Quaternion.Euler(0,side==-1?90:-90,0),4.9f,2.15f,gallery);
                }
            }
            // Benches and planters occupy the sides of the vestibule.
            foreach(int s in new[]{-1,1})
            {
                for(int i=0;i<3;i++)
                {
                    float z=78+i*.65f;
                    Box("Waiting seat",new Vector3(s*12.9f,.89f,z),new Vector3(.65f,.14f,.58f),wood);
                    Box("Seat support",new Vector3(s*12.9f,.65f,z),new Vector3(.14f,.42f,.43f),metal);
                }
                Box("Planter",new Vector3(s*9.1f,.72f,83.5f),new Vector3(.75f,.56f,.75f),stone);
                for(int j=0;j<5;j++)
                {
                    var g=GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name="Indoor foliage";
                    g.transform.SetParent(root); g.transform.position=new Vector3(s*9.1f+Mathf.Sin(j*2.4f)*.24f,1.2f+j*.07f,83.5f+Mathf.Cos(j*2.4f)*.23f);
                    g.transform.localScale=new Vector3(.45f,.65f,.45f);
                    g.GetComponent<Renderer>().sharedMaterial=foliage; Object.Destroy(g.GetComponent<Collider>());
                }
            }
            FrontText("ВХОД",new Vector3(0,3.54f,87.39f),.20f);
        }
    }
}
