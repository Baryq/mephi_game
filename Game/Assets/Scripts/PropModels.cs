using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static class PropModels
    {
        static readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
        static readonly Dictionary<string,GameObject> models=new Dictionary<string,GameObject>();

        static Material Surface(string name)
        {
            name=name.Split('.')[0];
            if(materials.TryGetValue(name,out var cached) && cached) return cached;
            string texture=null, normal=null;
            Color color=Color.white; float metallic=0, smooth=.4f;
            switch(name)
            {
                case "PropRubber": texture=normal="Rubber"; smooth=.24f; break;
                case "PropPaint": texture=normal="Paint"; metallic=.45f; smooth=.43f; break;
                case "PropSteel": texture=normal="Steel"; metallic=.8f; smooth=.66f; break;
                case "PropBody": texture=normal="Body"; metallic=.65f; smooth=.62f; break;
                case "PropCellLabel": texture="CellLabel"; smooth=.42f; break;
                case "PropTorchLabel": texture="TorchLabel"; smooth=.45f; break;
                case "PropBrass": color=new Color(.65f,.40f,.12f); metallic=.8f; smooth=.6f; break;
                case "PropLens": color=new Color(.48f,.67f,.67f); metallic=.4f; smooth=.88f; break;
                case "PropDark": color=new Color(.018f,.024f,.026f); break;
                default: return null;
            }
            var m=new Material(Shader.Find("Standard")); m.name=name; m.color=color;
            m.SetFloat("_Metallic",metallic); m.SetFloat("_Glossiness",smooth);
            if(texture!=null) m.mainTexture=Resources.Load<Texture2D>("Props/Textures/"+texture);
            if(normal!=null)
            {
                var map=Resources.Load<Texture2D>("Props/Textures/"+normal+"_Normal");
                if(map) { m.SetTexture("_BumpMap",map); m.EnableKeyword("_NORMALMAP"); m.SetFloat("_BumpScale",.65f); }
            }
            materials[name]=m; return m;
        }

        public static GameObject Create(string kind,Transform parent)
        {
            var root=new GameObject("Model "+kind); root.transform.SetParent(parent,false);
            string asset=null;
            switch(kind)
            {
                case "torch": case "Фонарик": case "flashlight": asset="Flashlight"; break;
                case "battery": case "Батарейка": asset="Battery"; break;
                case "ladder": case "Стремянка": asset="Stepladder"; break;
                case "installedLadder": asset="InstalledLadder"; break;
            }
            if(asset!=null)
            {
                if(!models.TryGetValue(asset,out var prefab) || !prefab)
                    models[asset]=prefab=Resources.Load<GameObject>("Props/Models/"+asset);
                if(!prefab) { Debug.LogWarning("Missing prop model: "+asset); return root; }
                var model=Object.Instantiate(prefab,root.transform,false);
                if(kind=="flashlight") model.transform.localPosition=Vector3.up*.12f;
                foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))
                {
                    var source=renderer.sharedMaterials;
                    for(int i=0;i<source.Length;i++) if(source[i])
                    {
                        var material=Surface(source[i].name);
                        if(material) source[i]=material;
                    }
                    renderer.sharedMaterials=source;
                }
            }
            else if(kind=="Ключ КПП")
            {
                var brass=Surface("PropBrass");
                KeyPart(root.transform,new Vector3(0,.04f,0),new Vector3(.035f,.09f,.025f),brass);
                KeyPart(root.transform,new Vector3(.025f,.012f,0),new Vector3(.05f,.025f,.025f),brass);
                KeyPart(root.transform,new Vector3(0,.1f,0),new Vector3(.065f,.055f,.025f),brass);
            }
            return root;
        }
        static void KeyPart(Transform parent,Vector3 position,Vector3 size,Material material)
        {
            var part=GameObject.CreatePrimitive(PrimitiveType.Cube); part.transform.SetParent(parent,false);
            part.transform.localPosition=position; part.transform.localScale=size;
            Object.Destroy(part.GetComponent<Collider>()); part.GetComponent<Renderer>().sharedMaterial=material;
        }
    }

    public sealed class HeldItems : MonoBehaviour
    {
        string current="__unset";
        GameObject model;
        public void Show(string item)
        {
            if(item==current) return;
            current=item;
            if(model) { model.SetActive(false); Destroy(model); model=null; }
            if(string.IsNullOrEmpty(item)) return;
            if(item!="Фонарик" && item!="Стремянка" && item!="Батарейка" && item!="Ключ КПП") return;
            var anchor=new GameObject("Held "+item); anchor.transform.SetParent(transform,false); model=anchor;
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
            else
            {
                anchor.transform.localPosition=new Vector3(.28f,-.24f,.55f);
                anchor.transform.localRotation=item=="Батарейка" ? Quaternion.Euler(12,155,-18) : Quaternion.Euler(20,0,-15);
                PropModels.Create(item,anchor.transform);
            }
            foreach(var part in anchor.GetComponentsInChildren<Transform>(true)) part.gameObject.layer=2;
        }
    }
}
