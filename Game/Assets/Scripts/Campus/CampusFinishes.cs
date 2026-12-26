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
        static Mesh unitBox;
        // Thin trim, rails, glazing bars etc. need neither individual colliders nor GameObjects.
        internal const int SmallDetails=8, Furnishings=9; // TagManager layers
        static int detailLayer;
        static readonly Dictionary<(Material material,int layer,int x,int z), List<CombineInstance>> details=new();

        static void Detail(Vector3 p,Vector3 size,Material mat,Quaternion? rotation=null)
        {
            Vector3 center=frame.MultiplyPoint3x4(p);
            var key=(mat,detailLayer,Mathf.FloorToInt(center.x/24),Mathf.FloorToInt(center.z/24));
            if(!details.TryGetValue(key,out var pieces)) details.Add(key,pieces=new List<CombineInstance>());
            pieces.Add(new CombineInstance {mesh=unitBox,transform=Matrix4x4.TRS(center,
                frame.rotation*(rotation??Quaternion.identity),size)});
        }
        static void Rail(Vector3 a,Vector3 b,float w,Material mat)
            => Detail((a+b)*.5f,V(w,w,(b-a).magnitude),mat,Quaternion.LookRotation(b-a));
        static void FlushDetails()
        {
            foreach(var pair in details)
            {
                var m=new Mesh {indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
                m.CombineMeshes(pair.Value.ToArray(),true,true);
                m.UploadMeshData(true);
                var g=new GameObject("Архитектурные детали"); g.transform.SetParent(root,false);
                g.layer=pair.Key.layer;
                g.AddComponent<MeshFilter>().sharedMesh=m;
                g.AddComponent<MeshRenderer>().sharedMaterial=pair.Key.material;
            }
            details.Clear();
        }
        static void SurveyMaterials()
        {
            details.Clear();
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
            paths=new[]{StonePattern(0),StonePattern(1),porcelainStone,StonePattern(3)};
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
            Detail(V(0,1.1f,-.2f),V(length,.09f,.12f),walnut);
            for(int i=0;i<2;i++) Detail(V(0,.29f+i*.21f,-.16f),V(length,.075f,.075f),silver);
            frame=old;
        }
        static void Corridor(Vector3 p,float yaw,float length,int block,int level)
        {
            var save=frame; frame=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            int theme=block==0?(level==1?0:2):block==1?(level==1?1:3):block==2?2:0;
            int n=Mathf.CeilToInt(length/4);
            bool ducts=block==1;
            for(int i=0;i<n;i++)
            {
                float step=length/n, x=-length*.5f+step*(i+.5f);
                Detail(V(x,.008f,0),V(step,.014f,3),paths[theme]);
                Detail(V(x,3.115f,0),V(step,.09f,3),corridorCeiling);
                Lamp(V(x,2.994f,0),block==2);
                if(ducts)
                    foreach(int s in Both)
                    {
                        Detail(V(x,2.92f,s*1.23f),V(step,.13f,.29f),silver);
                        Detail(V(x,2.89f,s*1.22f),V(.04f,.19f,.4f),metal);
                    }
                if(block==0 && level==1)
                {
                    foreach(int s in Both)
                        for(int j=0;j<12;j++)
                        {
                            float v=(j+.5f)/12;
                            Detail(V(x+step*(v-.5f),2.93f-.14f*Mathf.Sin(v*Mathf.PI),s*1.32f),
                                V(.035f,.055f,.036f),j%4==0?glow:letterLight);
                        }
                    Detail(V(x,2.85f,.48f),V(.012f,.45f,.012f),silver);
                    Orb(V(x,2.65f,.48f),V(.27f,.27f,.27f),i%3==0?blue:i%3==1?gold:red);
                }
            }
            if(block==0 || block==4)
                for(int j=0;j<3;j++)
                    Detail(V(0,.018f,-.68f+j*.055f),V(length,.007f,.021f),silver);
            frame=save;
        }

        static void Orb(Vector3 p,Vector3 size,Material mat,float tilt=0)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.transform.SetParent(root); g.transform.localScale=size;
            g.transform.SetPositionAndRotation(frame.MultiplyPoint3x4(p),frame.rotation*Quaternion.Euler(0,0,tilt));
            g.GetComponent<Renderer>().sharedMaterial=mat;
            Object.Destroy(g.GetComponent<Collider>());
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
