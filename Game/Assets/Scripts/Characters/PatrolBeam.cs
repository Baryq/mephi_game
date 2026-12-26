using UnityEngine;

namespace LastLecture
{
    // A soft edge in the mist. The spotlight itself lights surfaces and casts shadows.
    [RequireComponent(typeof(Light))]
    internal sealed class PatrolBeam : MonoBehaviour
    {
        const int Samples=48;
        readonly Vector3[] vertices=new Vector3[Samples+1];
        readonly Color[] colors=new Color[Samples+1];
        Mesh mesh;
        Material material;
        Light lamp;
        MeshRenderer shell;
        void Awake()
        {
            lamp=GetComponent<Light>();
            shell=gameObject.AddComponent<MeshRenderer>();
            shell.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            material=new Material(Resources.Load<Shader>("Shaders/PatrolBeam"));
            shell.sharedMaterial=material;
            mesh=new Mesh {name="Конус фонаря"};
            mesh.MarkDynamic();
            var triangles=new int[Samples*3];
            for(int i=0;i<Samples;i++)
            {
                triangles[i*3]=Samples;
                triangles[i*3+1]=i;
                triangles[i*3+2]=(i+1)%Samples;
            }
            mesh.vertices=vertices; mesh.triangles=triangles;
            gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        }
        void LateUpdate()
        {
            var game=CampusGame.Instance;
            shell.enabled=game && game.Player && lamp.enabled && lamp.intensity>0 && (game.Player.position-transform.position).sqrMagnitude<3600;
            if(!shell.enabled) return;
            float radius=Mathf.Tan(lamp.spotAngle*.5f*Mathf.Deg2Rad);
            colors[Samples]=Color.white;
            for(int i=0;i<Samples;i++)
            {
                float a=i*2*Mathf.PI/Samples;
                var dir=new Vector3(radius*Mathf.Cos(a),radius*Mathf.Sin(a),1).normalized;
                float length=lamp.range;
                if(Physics.Raycast(transform.position,transform.TransformDirection(dir),out var hit,length) && hit.transform!=game.Player)
                    length=hit.distance;
                vertices[i]=dir*length;
                colors[i]=new Color(1,1,1,1-length/lamp.range);
            }
            mesh.vertices=vertices; mesh.colors=colors;
            mesh.RecalculateBounds();
        }
        void OnDestroy() { Destroy(mesh); Destroy(material); }
    }
}
