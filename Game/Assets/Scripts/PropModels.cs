using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static class PropModels
    {
        static readonly Dictionary<Color,Material> materials=new Dictionary<Color,Material>();
        static readonly Color steel=new Color(.32f,.37f,.39f), dark=new Color(.075f,.09f,.10f);
        static readonly Color yellow=new Color(.68f,.42f,.09f), copper=new Color(.48f,.25f,.12f);
        static Material Material(Color c)
        {
            if(!materials.TryGetValue(c,out var m))
            {
                m=new Material(Shader.Find("Standard")); m.color=c;
                m.SetFloat("_Glossiness",.38f); materials[c]=m;
            }
            return m;
        }
        static void Part(Transform parent,PrimitiveType type,Vector3 p,Vector3 size,Color color,Quaternion rotation)
        {
            var g=GameObject.CreatePrimitive(type); g.transform.SetParent(parent,false);
            g.transform.localPosition=p; g.transform.localScale=size; g.transform.localRotation=rotation;
            Object.Destroy(g.GetComponent<Collider>());
            g.GetComponent<Renderer>().sharedMaterial=Material(color);
        }
        static void Cube(Transform t,Vector3 p,Vector3 size,Color c)
        { Part(t,PrimitiveType.Cube,p,size,c,Quaternion.identity); }
        static void Cylinder(Transform t,Vector3 p,Vector3 size,Color c,Quaternion q)
        { Part(t,PrimitiveType.Cylinder,p,size,c,q); }

        public static GameObject Create(string kind,Transform parent)
        {
            var root=new GameObject("Model "+kind); root.transform.SetParent(parent,false);
            Transform t=root.transform;
            if(kind=="ladder" || kind=="Стремянка")
            {
                foreach(int s in new [] {-1,1})
                {
                    Cube(t,new Vector3(s*.36f,.81f,0),new Vector3(.075f,1.58f,.11f),yellow);
                    Cube(t,new Vector3(s*.36f,.08f,0),new Vector3(.12f,.15f,.17f),dark);
                }
                for(int i=1;i<=5;i++)
                    Cube(t,new Vector3(0,i*.27f,0),new Vector3(.69f,.065f,.12f),steel);
                Cube(t,new Vector3(0,1.58f,0),new Vector3(.8f,.12f,.22f),dark);
            }
            else if(kind=="battery" || kind=="Батарейка")
            {
                Cylinder(t,new Vector3(0,.115f,0),new Vector3(.19f,.105f,.19f),copper,Quaternion.identity);
                Cylinder(t,new Vector3(0,.13f,0),new Vector3(.194f,.055f,.194f),dark,Quaternion.identity);
                Cylinder(t,new Vector3(0,.23f,0),new Vector3(.075f,.022f,.075f),steel,Quaternion.identity);
            }
            else if(kind=="torch" || kind=="Фонарик")
            {
                var axis=Quaternion.Euler(90,0,0);
                Cylinder(t,new Vector3(0,0,0),new Vector3(.07f,.13f,.07f),dark,axis);
                for(int i=0;i<5;i++)
                    Cylinder(t,new Vector3(0,0,-.1f+i*.042f),new Vector3(.077f,.009f,.077f),steel,axis);
                Cylinder(t,new Vector3(0,0,.15f),new Vector3(.12f,.048f,.12f),dark,axis);
                Cylinder(t,new Vector3(0,0,.199f),new Vector3(.093f,.004f,.093f),new Color(.75f,.83f,.77f),axis);
                Color glove=new Color(.18f,.21f,.17f);
                Part(t,PrimitiveType.Capsule,new Vector3(.035f,-.062f,-.045f),
                    new Vector3(.08f,.095f,.075f),glove,Quaternion.Euler(65,0,-20));
                Part(t,PrimitiveType.Capsule,new Vector3(.09f,-.115f,-.12f),
                    new Vector3(.095f,.15f,.095f),glove,Quaternion.Euler(45,0,-30));
                for(int i=0;i<4;i++)
                    Part(t,PrimitiveType.Capsule,new Vector3(-.035f,-.02f,-.085f+i*.042f),
                        new Vector3(.029f,.054f,.03f),glove,Quaternion.Euler(0,0,45));
            }
            else if(kind=="Ключ КПП")
            {
                Cube(t,new Vector3(0,.04f,0),new Vector3(.035f,.09f,.025f),copper);
                Cube(t,new Vector3(.025f,.012f,0),new Vector3(.05f,.025f,.025f),copper);
                Cube(t,new Vector3(0,.1f,0),new Vector3(.065f,.055f,.025f),copper);
            }
            return root;
        }
    }

    public sealed class HeldItems : MonoBehaviour
    {
        string current;
        GameObject model;
        public void Show(string item)
        {
            if(item==current) return;
            current=item;
            if(model) Destroy(model);
            if(string.IsNullOrEmpty(item)) return;
            var anchor=new GameObject("Held "+item);
            anchor.transform.SetParent(transform,false);
            model=anchor;
            if(item=="Фонарик")
            {
                anchor.transform.localPosition=new Vector3(.27f,-.21f,.54f);
                anchor.transform.localRotation=Quaternion.Euler(8,-7,0);
                PropModels.Create("torch",anchor.transform);
            }
            else if(item=="Стремянка")
            {
                anchor.transform.localPosition=new Vector3(.42f,-.85f,.85f);
                anchor.transform.localRotation=Quaternion.Euler(12,0,-26);
                anchor.transform.localScale=Vector3.one*.85f;
                PropModels.Create("ladder",anchor.transform);
            }
            else if(item=="Батарейка" || item=="Ключ КПП")
            {
                anchor.transform.localPosition=new Vector3(.28f,-.24f,.55f);
                anchor.transform.localRotation=Quaternion.Euler(20,0,-15);
                PropModels.Create(item,anchor.transform);
            }
            foreach(var part in anchor.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer=2;
        }
    }
}
