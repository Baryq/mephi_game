using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    // Shared meshes keep the repeated desks inexpensive to render.
    public static class ClassroomFurniture
    {
        static Mesh[] meshes;
        static readonly Vector3[] Desks=MakePositions();
        static Vector3[] MakePositions()
        {
            var positions=new Vector3[15];
            int i=0;
            for(int row=0;row<5;row++)
                for(int col=0;col<3;col++)
                    positions[i++]=new Vector3((col-1)*1.95f,0,(2-row)*1.9f);
            return positions;
        }

        // The tubular frames are 28 mm across. Keep round normals but use
        // eight sides instead of a full Unity cylinder for each short segment.
        static Mesh ChairTube()
        {
            const int sides=8;
            var vertices=new Vector3[sides*4];
            var normals=new Vector3[vertices.Length];
            var indices=new List<int>();
            for(int i=0;i<sides;i++)
            {
                float a=i*2*Mathf.PI/sides;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                int lo=i*4, next=(i+1)%sides*4;
                vertices[lo]=vertices[lo+2]=radial*.5f-Vector3.up;
                vertices[lo+1]=vertices[lo+3]=radial*.5f+Vector3.up;
                normals[lo]=normals[lo+1]=radial;
                normals[lo+2]=Vector3.down;
                normals[lo+3]=Vector3.up;
                indices.AddRange(new[]{lo,lo+1,next,next,lo+1,next+1});
                if(i>0 && i<sides-1) indices.AddRange(new[]{2,lo+2,next+2,3,next+3,lo+3});
            }
            var mesh=new Mesh {vertices=vertices,normals=normals};
            mesh.SetTriangles(indices,0);
            return mesh;
        }

        static void Initialize()
        {
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);
            var cylinder=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Mesh box=cube.GetComponent<MeshFilter>().sharedMesh;
            Mesh round=cylinder.GetComponent<MeshFilter>().sharedMesh;
            Mesh tube=ChairTube();
            var parts=new [] {new List<CombineInstance>(),new List<CombineInstance>(),new List<CombineInstance>()};
            void Part(int material,Mesh mesh,Vector3 p,Vector3 s,Quaternion q)
            {
                parts[material].Add(new CombineInstance { mesh=mesh, transform=Matrix4x4.TRS(p,q,s) });
            }
            void Bar(Vector3 a,Vector3 b,float diameter)
            {
                Vector3 v=b-a;
                Part(1,tube,(a+b)*.5f,new Vector3(diameter,v.magnitude*.5f,diameter),
                    Quaternion.FromToRotation(Vector3.up,v.normalized));
            }
            foreach(var p in Desks)
            {
                Part(0,box,p+Vector3.up*.77f,new Vector3(1.48f,.065f,.72f),Quaternion.identity);
                Part(0,box,p+new Vector3(0,.52f,.27f),new Vector3(1.36f,.38f,.055f),Quaternion.identity);
                foreach(int s in new [] {-1,1})
                {
                    float x=s*.61f;
                    Part(1,box,p+new Vector3(x,.38f,0),new Vector3(.055f,.73f,.055f),Quaternion.identity);
                    Part(1,box,p+new Vector3(x,.045f,0),new Vector3(.07f,.07f,.7f),Quaternion.identity);
                    float cx=s*.36f;
                    Vector3 chair=p+new Vector3(cx,0,-.8f);
                    Part(2,round,chair+Vector3.up*.44f,new Vector3(.43f,.045f,.43f),Quaternion.identity);
                    for(int leg=0;leg<4;leg++)
                    {
                        float lx=leg%2==0?-.16f:.16f, lz=leg<2?-.15f:.15f;
                        Bar(chair+new Vector3(lx*1.25f,.03f,lz*1.25f),chair+new Vector3(lx,.43f,lz),.028f);
                    }
                    // Tubular, rounded chair backs.
                    Vector3 previous=chair+new Vector3(-.2f,.47f,-.18f);
                    for(int arc=0;arc<=6;arc++)
                    {
                        float angle=Mathf.PI-arc*Mathf.PI/6;
                        Vector3 next=chair+new Vector3(Mathf.Cos(angle)*.2f,.68f+Mathf.Sin(angle)*.22f,-.2f);
                        Bar(previous,next,.027f); previous=next;
                    }
                    Bar(previous,chair+new Vector3(.2f,.47f,-.18f),.027f);
                    Part(2,box,chair+new Vector3(0,.71f,-.195f),new Vector3(.34f,.18f,.035f),Quaternion.identity);
                }
            }
            meshes=new Mesh[3];
            for(int i=0;i<3;i++)
            {
                meshes[i]=new Mesh { name="Classroom furniture" };
                meshes[i].CombineMeshes(parts[i].ToArray(),true,true);
                meshes[i].UploadMeshData(true);
            }
            Object.Destroy(cube); Object.Destroy(cylinder); Object.Destroy(tube);
        }

        public static void Place(Vector3 position,Quaternion rotation,Transform parent,Material wood,Material metal,Material seat)
        {
            if(meshes==null || !meshes[0]) Initialize();
            var group=new GameObject("15 two-seat desks");
            group.transform.SetParent(parent);
            group.transform.position=position; group.transform.rotation=rotation;
            Material[] materials={wood,metal,seat};
            for(int i=0;i<3;i++)
            {
                var part=new GameObject("Furniture");
                part.layer=CampusWorld.Furnishings;
                part.transform.SetParent(group.transform,false);
                part.AddComponent<MeshFilter>().sharedMesh=meshes[i];
                part.AddComponent<MeshRenderer>().sharedMaterial=materials[i];
            }
            foreach(var p in Desks)
            {
                var collider=group.AddComponent<BoxCollider>();
                collider.center=p+new Vector3(0,.76f,0); collider.size=new Vector3(1.48f,.09f,.72f);
                var chairs=group.AddComponent<BoxCollider>();
                chairs.center=p+new Vector3(0,.43f,-.8f); chairs.size=new Vector3(1.25f,.45f,.43f);
            }
        }
    }
}
