using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material blue,navy,gold,ice,limestone,buffBrick,litGlass,mint,walnut,rosewood,
            silver,slate,letterLight,copper,steelBlue,leaf,reading,science;
        static Material[] paths;
        static Material corridorCeiling,galleryStone;
        static Mesh unitBox,unitOrb;
        // Thin trim, rails, glazing bars etc. need neither individual colliders nor GameObjects.
        internal const int SmallDetails=8, Furnishings=9, IndoorFixtures=10; // TagManager layers
        static int detailLayer;
        static readonly Dictionary<(Material material,int layer,int x,int z), List<CombineInstance>> details=new();

        // The vertices of some generated meshes (notably spruces) are already
        // in world space. Bucket by the transformed mesh centre, not the pivot.
        static void QueueGeometry(Mesh mesh,Matrix4x4 matrix,Material mat,int layer)
        {
            Vector3 center=matrix.MultiplyPoint3x4(mesh.bounds.center);
            // Smaller indoor batches keep the per-camera distance cutoffs useful.
            int span=layer==0 ? 36 : 20;
            var key=(mat,layer,Mathf.FloorToInt(center.x/span),Mathf.FloorToInt(center.z/span));
            if(!details.TryGetValue(key,out var pieces)) details.Add(key,pieces=new List<CombineInstance>());
            pieces.Add(new CombineInstance {mesh=mesh,transform=matrix});
        }
        static void Detail(Vector3 p,Vector3 size,Material mat,Quaternion? rotation=null)
        {
            QueueGeometry(unitBox,Matrix4x4.TRS(frame.MultiplyPoint3x4(p),
                frame.rotation*(rotation??Quaternion.identity),size),mat,detailLayer);
        }
        static void Rail(Vector3 a,Vector3 b,float w,Material mat)
            => Detail((a+b)*.5f,V(w,w,(b-a).magnitude),mat,Quaternion.LookRotation(b-a));
        static void FlushDetails(CampusVisibility visibility)
        {
            var standard=Shader.Find("Standard");
            foreach(var pair in details)
            {
                int vertices=0;
                bool opaque=(pair.Key.layer==0 || pair.Key.layer==IndoorFixtures) &&
                    pair.Key.material && pair.Key.material.shader==standard && pair.Key.material.renderQueue<=2000;
                foreach(var piece in pair.Value)
                {
                    vertices+=piece.mesh.vertexCount;
                    if(opaque && piece.mesh==unitBox) visibility.AddBox(piece.transform);
                }
                var m=new Mesh();
                if(vertices>=65535) m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                m.CombineMeshes(pair.Value.ToArray(),true,true);
                m.UploadMeshData(true);
                var g=new GameObject("Архитектурные детали"); g.transform.SetParent(root,false);
                g.layer=pair.Key.layer;
                g.AddComponent<MeshFilter>().sharedMesh=m;
                var renderer=g.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=pair.Key.material;
                if(g.layer==SmallDetails)
                    renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                visibility.Track(renderer,renderer.bounds);
            }
            details.Clear();
        }
        static void SurveyMaterials()
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            unitBox=g.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(g);
            Material Tint(Material source,float r,float green,float b)
                => new Material(source){color=new Color(r,green,b)};
            blue=Mat(new Color(.07f,.32f,.63f)); navy=Mat(new Color(.052f,.10f,.23f));
            gold=Mat(new Color(.97f,.58f,.12f)); ice=Mat(new Color(.84f,.87f,.88f));
            mint=Tint(hallPlaster,.61f,.84f,.74f);
            walnut=Tint(wood,.55f,.29f,.16f); rosewood=Tint(wood,.37f,.15f,.095f);
            silver=Mat(new Color(.46f,.49f,.52f)); silver.SetFloat("_Metallic",.47f);
            limestone=Tint(stone,.91f,.93f,.96f); buffBrick=Tint(brickFacade,1,.95f,.84f);
            buffBrick.mainTextureScale=V2(1.5f,1.35f);
            litGlass=Mat(new Color(.31f,.35f,.38f),true); slate=Mat(new Color(.17f,.22f,.28f));
            letterLight=Mat(new Color(1,.68f,.23f),true);
            copper=Mat(new Color(.63f,.33f,.18f)); steelBlue=Mat(new Color(.28f,.47f,.63f));
            leaf=Mat(new Color(.10f,.34f,.18f));
            reading=Surface("mefi_gallery",Vector2.one); science=Surface("mefi_mural",Vector2.one);
            corridorCeiling=new Material(ceilingMat){mainTextureScale=new Vector2(.88f,.625f)};
            galleryStone=new Material(mosaicFloor){mainTextureScale=new Vector2(3,1.5f)};
            var porcelainStone=Surface("night_stone",Vector2.one);
            porcelainStone.SetFloat("_Glossiness",.49f);
            if(porcelainStone.mainTexture) porcelainStone.mainTexture.anisoLevel=8;
            paths=new[]{StonePattern(0),StonePattern(1),porcelainStone,StonePattern(3),StonePattern(4),StonePattern(5)};
            MainSurveyMaterials();
        }
        static Vector2 V2(float x,float y) => new Vector2(x,y);

        // A 4 m repeat. Three kinds of stone inlay, plus the paired brown stripes
        // in the laboratory corridors. Grain, grouting and veins are in texture space.
        static Material StonePattern(int style)
        {
            int w=512,h=384;
            var map=new Texture2D(w,h,TextureFormat.RGB24,true);
            var pixels=new Color32[w*h];
            var rng=new System.Random(271+style);
            Color slateColor=slate.color;
            Color ivory=new Color(.83f,.80f,.73f), grey=new Color(.58f,.59f,.61f),
                redStone=new Color(.54f,.34f,.29f),honey=new Color(.73f,.60f,.43f);
            for(int j=0;j<h;j++) for(int i=0;i<w;i++)
            {
                int col=i/64,row=j/64;
                bool grout=i%64==0 || j%64==0;
                Color c=ivory;
                if(style==0)
                {
                    c=row==0 || row==5 ? grey : Color.Lerp(grey,ivory,.62f);
                    if(col==0) c=honey;
                    if((col==4||col==5) && (row==2||row==3)) c=redStone;
                }
                if(style==1)
                {
                    int a=i/128,b=j/128;
                    bool v=(a+b)%2==0;
                    int l=(v?i:j)%128;
                    c=l>44 && l<83? ((a*5+b)%3==0?redStone:grey):ivory;
                    grout=i%128==0||j%128==0||l==44||l==83;
                }
                if(style==4)
                {
                    int tile=(i+(row%2)*64)/128;
                    float shade=Mathf.PerlinNoise(tile*4.7f,row*3.17f);
                    c=shade<.33f?slateColor:shade>.68f?honey:Color.Lerp(grey,ivory,shade);
                    grout=(i+(row%2)*64)%128==0 || j%64==0;
                }
                if(style==5) c=ivory;
                if(style==3) c=j>62&&j<104||j>280&&j<322 ? redStone : ivory;
                float n=Mathf.PerlinNoise(i*.028f,j*.021f);
                float vein=Mathf.Abs(Mathf.Sin(i*.054f+j*.07f+n*8));
                float intensity=grout?.59f:.89f+n*.19f+(float)rng.NextDouble()*.07f-(vein<.07f?.08f:0);
                pixels[j*w+i]=c*intensity;
            }
            map.SetPixels32(pixels); map.Apply(true,true); map.anisoLevel=6;
            var m=Mat(Color.white); m.mainTexture=map; m.SetFloat("_Glossiness",.35f); return m;
        }
        static void GlassWall(Vector3 center,float yaw,float length,bool masonry=false)
        {
            var old=frame;
            frame=Matrix4x4.TRS(center,Yaw(yaw),Vector3.one);
            float sill=masonry?.84f:.32f;
            Box("Подоконная стенка",V(0,sill/2,0),V(length,sill,.18f),masonry?buffBrick:limestone);
            Box("Витраж",V(0,(sill+2.86f)/2,0),V(length,2.86f-sill,.035f),EntranceGlass);
            Box("Перемычка",V(0,3.13f,0),V(length,.54f,.18f),masonry?buffBrick:limestone);
            int bays=Mathf.CeilToInt(length/1.65f);
            for(int i=0;i<=bays;i++)
            {
                float x=length*((float)i/bays-.5f);
                Detail(V(x,1.62f,0),V(i%4==0?.12f:.055f,2.8f,.14f),ice);
                if(i%2==0) Detail(V(x,.73f,-.2f),V(.045f,.8f,.045f),silver);
            }
            Detail(V(0,1.12f,0),V(length,.06f,.09f),ice);
            if(!masonry)
            {
                Detail(V(0,1.1f,-.2f),V(length,.09f,.12f),walnut);
                for(int i=0;i<2;i++) Detail(V(0,.29f+i*.21f,-.16f),V(length,.075f,.075f),silver);
            }
            frame=old;
        }
        static void Corridor(Vector3 p,float yaw,float length,int block,int level)
        {
            int previous=detailLayer;
            detailLayer=IndoorFixtures;
            var save=frame; frame=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            int theme=block==0?(level==1?0:2):block==1?(level==1?1:3):block==2?2:0;
            if(block==0) theme=level==1?(p.x<0?0:5):level==2?5:4;
            if(block==2) theme=level==1?1:4;
            if(block==3 && level==3 && p.x>0) theme=3;
            int n=Mathf.CeilToInt(length/4);
            bool ducts=block==1;
            for(int i=0;i<n;i++)
            {
                float step=length/n, x=-length*.5f+step*(i+.5f);
                Detail(V(x,.008f,0),V(step,.014f,3),paths[theme],
                    theme==4 && i%3==0?Yaw(180):Quaternion.identity);
                Detail(V(x,3.115f,0),V(step,.09f,3),level==3 && (block==0 || block==3)?ivoryPaint:corridorCeiling);
                Lamp(V(x,3.025f,0),block==2);
                if(ducts)
                    foreach(int s in Both)
                    {
                        Detail(V(x,2.92f,s*1.23f),V(step,.13f,.29f),silver);
                        Detail(V(x,2.89f,s*1.22f),V(.04f,.19f,.4f),metal);
                    }
                if(block==0 && level==1 && p.x<0)
                {
                    foreach(int s in Both)
                        for(int j=0;j<12;j++)
                        {
                            float v=(j+.5f)/12;
                            float u=x+step*(v-.5f),h=2.93f-.14f*Mathf.Sin(v*Mathf.PI);
                            Detail(V(u,h,s*1.32f),V(.047f,.078f,.044f),j%4==0?glow:letterLight);
                            Rail(V(u-step/24,2.93f-.14f*Mathf.Sin(j*Mathf.PI/12),s*1.32f),
                                V(u+step/24,2.93f-.14f*Mathf.Sin((j+1)*Mathf.PI/12),s*1.32f),.012f,bronze);
                        }
                    Detail(V(x,2.85f,.48f),V(.012f,.45f,.012f),silver);
                    Orb(V(x,2.65f,.48f),V(.27f,.27f,.27f),i%3==0?blue:i%3==1?gold:red);
                }
            }
            if((block==0 && level==1 && p.x<0) || block==4)
                for(int j=0;j<3;j++)
                    Detail(V(0,.018f,-.68f+j*.055f),V(length,.007f,.021f),silver);
            detailLayer=previous;
            frame=save;
        }

        // Smooth normals keep highlights round on small ornaments and leaf clusters.
        static Mesh MakeOrb()
        {
            const int sides=12, rings=8, stride=sides+1;
            var vertices=new Vector3[(rings+1)*stride];
            var normals=new Vector3[vertices.Length];
            var uv=new Vector2[vertices.Length];
            var faces=new List<int>(6*sides*(rings-1));
            for(int y=0;y<=rings;y++)
            for(int x=0;x<=sides;x++)
            {
                int i=y*stride+x;
                float u=(float)x/sides,v=(float)y/rings;
                float a=u*2*Mathf.PI,b=(v-.5f)*Mathf.PI;
                normals[i]=V(Mathf.Cos(b)*Mathf.Cos(a),Mathf.Sin(b),Mathf.Cos(b)*Mathf.Sin(a));
                vertices[i]=normals[i]*.5f;
                uv[i]=V2(u,v);
                if(x==sides || y==rings) continue;
                if(y>0) { faces.Add(i); faces.Add(i+stride); faces.Add(i+1); }
                if(y<rings-1) { faces.Add(i+1); faces.Add(i+stride); faces.Add(i+stride+1); }
            }
            var mesh=new Mesh {name="Rounded detail",vertices=vertices,normals=normals,uv=uv};
            mesh.SetTriangles(faces,0);
            return mesh;
        }
        static void Orb(Vector3 p,Vector3 size,Material mat,float tilt=0)
        {
            QueueGeometry(unitOrb,Matrix4x4.TRS(frame.MultiplyPoint3x4(p),
                frame.rotation*Quaternion.Euler(0,0,tilt),size),mat,detailLayer);
        }
        // A folded blade with a drooping tip, visible from both sides of the gallery.
        static Mesh galleryLeaf;
        static Mesh MakeGalleryLeaf()
        {
            var vertices=new Vector3[54];
            var indices=new List<int>();
            for(int face=0;face<2;face++)
            for(int i=0;i<=8;i++)
            {
                float t=i/8f, w=.19f*Mathf.Sin(Mathf.PI*t);
                int n=face*27+i*3;
                for(int j=-1;j<=1;j++)
                    vertices[n+1+j]=V((1-face*2)*j*w,1.95f*t-1.6f*t*t-Mathf.Abs(j)*w*.36f,t);
                if(i==0) continue;
                for(int k=n;k<n+2;k++) indices.AddRange(new[]{k-3,k,k+1,k-3,k+1,k-2});
            }
            var mesh=new Mesh {vertices=vertices,triangles=indices.ToArray()};
            mesh.RecalculateNormals();
            return mesh;
        }

        static void GalleryPlant(Vector3 p,int seed)
        {
            if(!galleryLeaf) galleryLeaf=MakeGalleryLeaf();
            Box("Кашпо галереи",p+V(0,.35f,0),V(.74f,.7f,.74f),slate);
            Detail(p+V(0,.68f,0),V(.8f,.1f,.8f),metal);
            Detail(p+V(0,.74f,0),V(.7f,.025f,.7f),bark);
            for(int i=0;i<32;i++)
            {
                float level=i%4, a=i*137.5f+seed*17;
                var dir=Yaw(a)*Vector3.forward;
                var stem=p+dir*.17f+Vector3.up*.71f;
                var crown=stem+dir*(.32f-.075f*level)+Vector3.up*(.27f+level*.37f);
                Rail(stem,crown,.034f,needles);
                // Keep the low tips at the edge of the tactile strip, below the sight line.
                float span=(.92f-.105f*level)*(dir.z>0?.36f:1);
                var pose=Matrix4x4.TRS(crown,Yaw(a)*Quaternion.Euler(-level*9,0,0),V(1,.79f+.09f*level,span));
                QueueGeometry(galleryLeaf,frame*pose,i%3==0?needles:leaf,detailLayer);
            }
        }

        static void Plant(Vector3 p)
        {
            Box("Кашпо",p+V(0,.26f,0),V(.51f,.52f,.51f),slate);
            Detail(p+V(0,.51f,0),V(.57f,.07f,.57f),metal);
            for(int i=-2;i<=2;i++)
            {
                Vector3 v=V(i*.17f,1.25f-Mathf.Abs(i)*.12f,Mathf.Cos(i*2)*.14f);
                Rail(p+V(0,.5f,0),p+v,.026f,leaf);
                Orb(p+v,V(.24f,.7f,.17f),i%2==0?leaf:needles,-i*24);
            }
        }
        static void Bench(Vector3 p,float yaw)
        {
            var save=frame; frame=frame*Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            Box("Скамья",V(0,.45f,0),V(2.1f,.1f,.55f),walnut);
            foreach(int s in Both) Detail(V(s*.77f,.21f,0),V(.08f,.42f,.48f),silver);
            for(int j=-1;j<=1;j++) Detail(V(j*.69f,.75f,-.24f),V(.65f,.42f,.08f),slate);
            frame=save;
        }
    }
}
