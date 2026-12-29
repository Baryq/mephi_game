using UnityEngine;

namespace LastLecture
{
    // Trays share a single mesh. No colliders or per-frame allocations.
    public sealed class TrayConveyor : MonoBehaviour
    {
        readonly Transform[] trays=new Transform[7];
        Mesh mesh;
        public void Setup(Material tray,Material plate,Material steel)
        {
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);
            var dish=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            CombineInstance Part(GameObject g,Vector3 p,Vector3 size) => new CombineInstance {
                mesh=g.GetComponent<MeshFilter>().sharedMesh,transform=Matrix4x4.TRS(p,Quaternion.identity,size)};
            mesh=new Mesh {name="Поднос с посудой"};
            mesh.CombineMeshes(new[]{
                Part(cube,new Vector3(0,.019f,0),new Vector3(.66f,.038f,.48f)),
                Part(dish,new Vector3(-.052f,.06f,0),new Vector3(.345f,.019f,.345f)),
                Part(cube,new Vector3(.215f,.052f,0),new Vector3(.039f,.022f,.29f))},false);
            cube.SetActive(false); dish.SetActive(false);
            Destroy(cube); Destroy(dish);
            var mats=new[]{tray,plate,steel};
            for(int i=0;i<trays.Length;i++)
            {
                var obj=new GameObject("Поднос");
                trays[i]=obj.transform;
                trays[i].SetParent(transform,false);
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                obj.AddComponent<MeshRenderer>().sharedMaterials=mats;
            }
            Update();
        }
        void Update()
        {
            for(int i=0;i<trays.Length;i++)
            {
                float z=Mathf.Repeat(i*30f/trays.Length+Time.time*.65f,30)-15;
                // Rise from the feed slot and disappear inside the dishwasher.
                float height=Mathf.Clamp01((z+15)*2);
                trays[i].localPosition=new Vector3(0,(height-1)*.18f,z);
                trays[i].localScale=new Vector3(1,1,height);
            }
        }
        void OnDestroy() { if(mesh) Destroy(mesh); }
    }
}
