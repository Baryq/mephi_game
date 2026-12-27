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
                case "PropGlove": texture=normal="Rubber"; color=new Color(1.7f,1.27f,1.1f); smooth=.29f; break;
                case "PropSleeve": color=new Color(.13f,.19f,.24f); smooth=.22f; break;
                case "PropOilskin": texture=normal="Oilskin"; smooth=.31f; break;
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

        public static GameObject Create(string kind,Transform parent,bool oilskin=false)
        {
            var root=new GameObject("Model "+kind); root.transform.SetParent(parent,false);
            string asset=null;
            switch(kind)
            {
                case "torch": case "Фонарик": case "flashlight": asset="Flashlight"; break;
                case "battery": case "Батарейка": asset="Battery"; break;
                case "ladder": case "Стремянка": asset="Stepladder"; break;
                case "glove": asset="Glove"; break;
                case "cloak": asset="Cloak"; break;
                case "Ключ КПП": asset="Key"; break;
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
                        var material=Surface(oilskin && source[i].name.StartsWith("PropSleeve") ? "PropOilskin" : source[i].name);
                        if(material) source[i]=material;
                    }
                    renderer.sharedMaterials=source;
                }
            }
            return root;
        }
    }

    public sealed class HeldItems : MonoBehaviour
    {
        string current="__unset";
        GameObject model;
        bool protectedSleeve;
        float drawTime;
        BoltCutters pliers;
        public void MoveCutters(float t)
        {
            if(!pliers || current!=CampusGame.Cutters) return;
            float reach=Mathf.Clamp01(t*9);
            float squeeze=.5f-.5f*Mathf.Cos(t*Mathf.PI*7);
            model.transform.localRotation=Quaternion.Euler(33+reach*12,-8,-14+reach*11+squeeze*4);
            // Project the shackle onto the first-person model so the jaws close on it.
            Vector3 shackle=transform.InverseTransformPoint(CampusWorld.Gate.TransformPoint(.81f,.08f,-.14f));
            Vector3 tip=shackle*(.62f/Mathf.Max(.22f,shackle.z));
            Vector3 grip=tip-model.transform.localRotation*(Vector3.up*.184f);
            model.transform.localPosition=Vector3.Lerp(new Vector3(.235f,-.21f,.54f),grip,reach);
            pliers.Squeeze(squeeze);
        }
        public void MovePad(float progress)
        {
            if(!model || current!=CampusGame.Pad) return;
            var t=model.transform;
            float lift=Mathf.SmoothStep(0,1,progress/.7f);
            float push=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,1,progress));
            float draw=Mathf.SmoothStep(0,1,(Time.time-drawTime)/.28f);
            t.localPosition=new Vector3(.29f*(1-lift),Mathf.Lerp(-.21f,0,lift)-.34f*(1-draw)*(1-lift)
                -.055f*Mathf.Sin(lift*Mathf.PI),Mathf.Lerp(.54f,.169f,push));
            t.localRotation=Quaternion.Slerp(Quaternion.Euler(22,-17,-9),Quaternion.identity,lift);
        }
        public void Show(string item)
        {
            bool sleeve=item=="Фонарик" && CampusGame.Instance && CampusGame.Instance.WearingCloak;
            if(item==current && protectedSleeve==sleeve) return;
            protectedSleeve=sleeve;
            current=item;
            if(model) { model.SetActive(false); Destroy(model); model=null; }
            if(string.IsNullOrEmpty(item)) return;
            if(item!="Фонарик" && item!="Стремянка" && item!="Батарейка" && item!="Ключ КПП" && !CampusGame.Mobile(item) && item!=CampusGame.Pad && item!=CampusGame.Cutters) return;
            var anchor=new GameObject("Held "+item); anchor.transform.SetParent(transform,false); model=anchor;
            if(item==CampusGame.Cutters) { pliers=anchor.AddComponent<BoltCutters>(); MoveCutters(0); }
            else if(CampusGame.Mobile(item) || item==CampusGame.Pad)
            {
                anchor.transform.localPosition=new Vector3(.29f,-.21f,.54f);
                anchor.transform.localRotation=Quaternion.Euler(22,-17,-9);
                CampusGame.Device(anchor.transform,item);
                if(item==CampusGame.Pad) { drawTime=Time.time; MovePad(0); }
            }
            else if(item=="Фонарик")
            {
                anchor.transform.localPosition=new Vector3(.285f,-.215f,.58f);
                anchor.transform.localRotation=Quaternion.Euler(-9,-16,-12);
                PropModels.Create("torch",anchor.transform);
                PropModels.Create("glove",anchor.transform,sleeve);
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
