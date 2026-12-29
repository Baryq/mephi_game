using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    // Geometry is authored in the 1254-square wardrobe sheets' pixel coordinates.
    // Positive X points to the student's right, positive Z out of the chest.
    internal sealed partial class StudentLook
    {
        static readonly StudentLook[] looks=new StudentLook[5];
        static Texture2D atlas;
        internal static Texture2D Atlas => atlas ? atlas : atlas=Resources.Load<Texture2D>("Characters/Students");
        internal static Rect Tile(int i) => new Rect((i%3*512+2)/1536f,(i<3?514:2)/1024f,508/1536f,508/1024f);
        internal static int Valid(int i) => i>=0 && i<looks.Length?i:0;
        internal static int Selected { get; private set; }=Valid(PlayerPrefs.GetInt("StudentLook",0));
        internal static void Select(int i,bool save=true)
        {
            Selected=Valid(i);
            if(!save) return;
            PlayerPrefs.SetInt("StudentLook",Selected);
            PlayerPrefs.Save();
        }
        internal static StudentLook Get(int i) => looks[i]??(looks[i]=new StudentLook(i));

        readonly int id;
        readonly float front,back,floor,scale,eye,chin;
        internal readonly float Height;
        readonly Mesh mesh;
        readonly Material[] materials;
        // Order matches the animation joints in RemoteStudent.
        readonly Vector3[] pivots=new Vector3[10];
        StudentLook(int i)
        {
            id=i;
            front=Pick(213,248,237,243,241);
            back=Pick(664,676,640,671,681);
            eye=Pick(110,113,119,96,98);
            chin=Pick(187,190,192,171,173);
            floor=Pick(1224,1240,1237,1215,1215);
            Height=Pick(1.83f,1.76f,1.83f,1.83f,1.76f);
            scale=Height/(floor-Pick(24,14,16,19,19));
            materials=new[]{Cloth(Resources.Load<Texture2D>("Characters/Look"+i)),Cloth(Atlas)};
            materials[1].shader=Resources.Load<Shader>("Shaders/StudentFace");
            materials[1].SetTexture("_Profile",materials[0].mainTexture);
            pivots[1]=Point(0,652,0);
            materials[0].shader=materials[1].shader;
            materials[0].SetTexture("_Profile",materials[0].mainTexture);
            Trunk();
            Head();
            for(int side=0;side<2;side++)
            {
                Arm(side);
                Leg(side);
            }
            mesh=Finish();
        }
        static Material Cloth(Texture2D tex)
        {
            var mat=new Material(Shader.Find("Standard")) {mainTexture=tex};
            mat.SetFloat("_Glossiness",.09f);
            return mat;
        }
        float Pick(float a,float b,float c,float d,float e) => id==0?a:id==1?b:id==2?c:id==3?d:e;
        Vector3 Point(float x,float y,float z)
        {
            // Shape the suit and limbs together, leaving head dimensions and texture coordinates intact.
            float body=Ease(178,282,y);
            float width=Pick(1.055f,1,.958f,1.055f,.893f);
            float depth=Pick(1,1,.97f,1,.856f);
            x*=Mathf.Lerp(1,width,body);
            z*=Mathf.Lerp(1,depth,body);
            return new Vector3(x,floor-y,z)*scale;
        }
        static Vector2 Sheet(float x,float y) => new Vector2(x/1254,1-y/1254);
        internal void Dress(Transform[] joints)
        {
            for(int i=1;i<joints.Length;i++)
                joints[i].localPosition=pivots[i]-pivots[System.Array.IndexOf(joints,joints[i].parent)];
            var skin=joints[0].gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;
            skin.sharedMaterials=materials;
            skin.rootBone=joints[0];
            skin.bones=joints;
            skin.localBounds=new Bounds(Vector3.up*.83f,new Vector3(2.2f,2.7f,2.6f));
            skin.quality=SkinQuality.Bone2;
        }

        readonly Mesh[] forearms=new Mesh[2];
        internal void FirstPerson(Transform root,int side)
        {
            if(!forearms[side])
            {
                var v=new List<Vector3>(); var uv0=new List<Vector2>(); var tri=new List<int>();
                var pos=mesh.vertices;var bw=mesh.boneWeights;var coords=mesh.uv;
                var remap=new int[pos.Length];
                var wrist=Point((side==0?-1:1)*Pick(203,194,162,177,181),610,17);
                for(int i=0;i<pos.Length;i++)
                {
                    if(bw[i].boneIndex0!=4+side && bw[i].boneIndex1!=4+side) continue;
                    remap[i]=v.Count+1;
                    v.Add(Quaternion.Euler(-90,0,0)*(pos[i]-wrist));
                    uv0.Add(coords[i]);
                }
                var src=mesh.GetTriangles(0);
                for(int i=0;i<src.Length;i+=3)
                    if(remap[src[i]]*remap[src[i+1]]!=0 && remap[src[i+2]]!=0)
                        for(int j=0;j<3;j++) tri.Add(remap[src[i+j]]-1);
                var m=new Mesh();
                m.SetVertices(v);m.SetUVs(0,uv0);m.SetTriangles(tri,0);
                m.colors32=new Color32[v.Count];
                m.RecalculateNormals();
                forearms[side]=m;
            }
            root.gameObject.AddComponent<MeshFilter>().sharedMesh=forearms[side];
            root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=materials[0];
        }
        int faceStart,faceEnd,hairStart,hairEnd,collarEnd;
        List<Vector3> vertices=new List<Vector3>();
        List<Vector2> uv=new List<Vector2>();
        List<BoneWeight> weights=new List<BoneWeight>();
        List<int>[] indices={new List<int>(),new List<int>()};
        List<int> seams=new List<int>();
        Mesh Finish()
        {
            var m=new Mesh {name="Student "+id};
            m.SetVertices(vertices);
            m.SetUVs(0,uv);
            m.subMeshCount=2;
            for(int i=0;i<2;i++) m.SetTriangles(indices[i],i);
            m.boneWeights=weights.ToArray();
            var bind=new Matrix4x4[pivots.Length];
            for(int i=0;i<bind.Length;i++) bind[i]=Matrix4x4.Translate(-pivots[i]);
            m.bindposes=bind;
            m.RecalculateNormals();
            var n=m.normals;
            for(int i=0;i<seams.Count;i+=2)
            {
                int a=seams[i],b=seams[i+1];
                n[a]=n[b]=(n[a]+n[b]).normalized;
            }
            var profile=new Vector2[n.Length];
            var blend=new Color32[n.Length];
            // Project the collar in profile between the two side seams.
            for(int i=0;i<collarEnd;i++)
            {
                var point=vertices[i]/scale;
                float y=floor-point.y;
                float width=Mathf.Lerp(28,66,Ease(185,241,y));
                float sx=Pick(1100,1084,1059,1070,1081)-point.z*.66f;
                float sy=y+Pick(0,0,9,7,9)+Pick(8,28,0,0,10)*Ease(178,215,y);
                profile[i]=Sheet(Mathf.Clamp(sx,Pick(1070,1064,1035,1042,1054)-Ease(207,250,y)*25,Pick(1131,1111,1080,1100,1110)),sy);
                blend[i]=new Color(Ease(width,width*.37f,Mathf.Abs(point.z))*Ease(303,239,y)*(id==1?.62f:1),0,0,1);
            }
            for(int i=faceStart;i<faceEnd;i++)
            {
                var point=vertices[i]/scale;
                var side=Sheet(Pick(1100,1094,1057,1076,1084)-(point.z-11)*.98f,
                    Pick(105,111,113,97,102)+(floor-point.y-eye));
                profile[i]=side;
                float mix=Ease(68,39,point.z);
                blend[i]=new Color(mix,0,0,1);
                var radial=new Vector3(point.x,(point.y-floor+eye)*.54f,point.z-9).normalized;
                n[i]=Vector3.Lerp(n[i],radial,.58f).normalized;
            }
            // Wrap the rear hair texture around the temples, blending into the portrait hairline.
            for(int i=hairStart;i<hairEnd;i++)
            {
                var point=vertices[i]/scale;
                float y=floor-point.y;
                float angle=Mathf.Atan2(point.x,11-point.z);
                float top=Pick(35,25,26,29,30);
                float v=Mathf.Clamp(y+7,top,Pick(149,149,150,94,136));
                float u=Mathf.Clamp(angle/1.94f,-1,1)*Pick(44,49,47,45,42)*Mathf.Sqrt(Ease(top-14,top+44,v));
                profile[i]=Sheet(back+u,v);
                blend[i]=new Color(Ease(67,14,point.z),0,0,1);
                var radial=new Vector3(point.x,(point.y-floor+eye)*.92f,point.z-11).normalized;
                n[i]=Vector3.Lerp(n[i],radial,.43f).normalized;
            }
            // Keep the seat and upper thighs continuous under directional lighting.
            for(int i=0;i<vertices.Count;i++)
            {
                var p=vertices[i]/scale;
                float k=Bell(floor-p.y-663,43)*Ease(135,67,Mathf.Abs(p.x));
                if(k>.001f)
                    n[i]=Vector3.Lerp(n[i],new Vector3(p.x*.44f,0,p.z).normalized,k*.91f).normalized;
            }
            m.uv2=profile;
            m.colors32=blend;
            m.normals=n;
            vertices=null; uv=null; weights=null; indices=null; seams=null;
            return m;
        }
        static BoneWeight Joint(int a,int b=0,float blend=0) => new BoneWeight {
            boneIndex0=a,boneIndex1=b,weight0=1-blend,weight1=blend };
        static float Ease(float a,float b,float t) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        static float Bell(float t,float radius) => Mathf.Exp(-t*t/(radius*radius));

        // Split each ring at the side seams so front/back projections never bleed across the UV islands.
        delegate void Sample(float t,float sin,float cos,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight weight);
        void Rings(int rows,int steps,Sample sample,int material=0)
        {
            int stride=steps+1, half=(rows+1)*stride;
            for(int side=0;side<2;side++) for(int row=0;row<=rows;row++)
            {
                int first=vertices.Count;
                if(side==0)
                {
                    seams.Add(first); seams.Add(first+half+steps);
                    seams.Add(first+steps); seams.Add(first+half);
                }
                for(int col=0;col<=steps;col++)
                {
                    float angle=Mathf.PI*(side-.5f+(float)col/steps);
                    sample((float)row/rows,Mathf.Sin(angle),Mathf.Cos(angle),side!=0,out var p,out var tex,out var weight);
                    int k=vertices.Count;
                    vertices.Add(Point(p.x,p.y,p.z));
                    uv.Add(tex);
                    weights.Add(weight);
                    if(col==0 || row==0) continue;
                    var tri=indices[material];
                    tri.Add(k-stride-1);tri.Add(k);tri.Add(k-stride);
                    tri.Add(k-stride-1);tri.Add(k-1);tri.Add(k);
                }
            }
        }

        // Section through a garment, from collar to hem or from hip to ankle.
        readonly struct Section
        {
            internal readonly float y,x,r,d,z;
            internal Section(float y,float r,float d,float x=0,float z=0)
            { this.y=y;this.x=x;this.r=r;this.d=d;this.z=z; }
        }
        static Section At(Section[] path,float t)
        {
            int i=Mathf.Min((int)(t*(path.Length-1)),path.Length-2);
            float k=t*(path.Length-1)-i;
            var a=path[i];var b=path[i+1];
            return new Section(Mathf.Lerp(a.y,b.y,k),Mathf.Lerp(a.r,b.r,k),Mathf.Lerp(a.d,b.d,k),
                Mathf.Lerp(a.x,b.x,k),Mathf.Lerp(a.z,b.z,k));
        }
    }
}
