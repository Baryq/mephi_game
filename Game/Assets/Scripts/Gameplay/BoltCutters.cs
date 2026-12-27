using UnityEngine;

namespace LastLecture
{
    internal sealed class BoltCutters : MonoBehaviour
    {
        readonly Transform[] arms=new Transform[2],blades=new Transform[2];
        static Material grip,steel,black,chrome;
        static Material Finish(Color color,float shine)
        {
            var m=new Material(Shader.Find("Standard"));
            m.color=color; m.SetFloat("_Metallic",shine); m.SetFloat("_Glossiness",.48f);
            return m;
        }
        static void Part(Transform parent,Material m,float x,float y,float z,float w,float h,float depth,bool pin=false)
        {
            var g=GameObject.CreatePrimitive(pin?PrimitiveType.Cylinder:PrimitiveType.Cube);
            g.GetComponent<Collider>().enabled=false;
            g.transform.SetParent(parent,false);
            g.transform.localPosition=new Vector3(x,y,z);
            if(pin) g.transform.localRotation=Quaternion.Euler(90,0,0);
            g.transform.localScale=pin?new Vector3(w,depth/2,w):new Vector3(w,h,depth);
            g.GetComponent<Renderer>().sharedMaterial=m;
        }
        void Awake()
        {
            if(!grip)
            {
                grip=Finish(new Color(.96f,.205f,.038f),.08f);
                steel=Finish(new Color(.32f,.38f,.43f),.54f);
                chrome=Finish(new Color(.84f,.87f,.9f),.56f);
                black=Finish(new Color(.065f,.072f,.095f),.17f);
            }
            Part(transform,steel,0,.088f,0,.109f,.052f,.043f);
            for(int i=0;i<2;i++)
            {
                int s=i==0?-1:1;
                var a=arms[i]=new GameObject("Рукоять").transform;
                a.SetParent(transform,false); a.localPosition=new Vector3(s*.032f,.082f,0);
                Part(a,steel,0,-.093f,0,.023f,.192f,.025f);
                Part(a,grip,0,-.223f,0,.035f,.163f,.034f);
                for(int k=0;k<5;k++) Part(a,black,0,-.272f+k*.018f,0,.036f,.004f,.035f);
                Part(a,black,0,-.303f,0,.04f,.016f,.038f);
                Part(a,black,0,-.147f,0,.043f,.014f,.04f);
                var b=blades[i]=new GameObject("Губка").transform;
                b.SetParent(transform,false); b.localPosition=new Vector3(s*.028f,.105f,0);
                Part(b,steel,0,.045f,0,.036f,.118f,.032f);
                Part(b,chrome,-s*.021f,.076f,0,.011f,.057f,.022f);
                Part(transform,chrome,s*.029f,.093f,0,.027f,0,.055f,true);
                Part(transform,black,s*.029f,.093f,0,.013f,0,.058f,true);
            }
            Squeeze(0);
        }
        internal void Squeeze(float t)
        {
            for(int i=0;i<2;i++)
            {
                int s=i==0?-1:1;
                arms[i].localRotation=Quaternion.Euler(0,0,s*(14-11*t));
                blades[i].localRotation=Quaternion.Euler(0,0,-s*8*(1-t));
            }
        }
        internal static void Spawn(Matrix4x4 frame)
        {
            var g=new GameObject(CampusGame.Cutters);
            g.transform.position=frame.MultiplyPoint3x4(new Vector3(1.25f,.916f,.025f));
            var a=g.AddComponent<WorldAction>(); a.Kind="device"; a.Id=g.name;
            g.AddComponent<BoxCollider>().size=new Vector3(.42f,.075f,.57f);
            var tool=new GameObject("Болторез").transform;
            tool.SetParent(g.transform,false);
            tool.localRotation=Quaternion.Euler(90,0,-25);
            tool.gameObject.AddComponent<BoltCutters>();
        }
    }
}
