using System;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        internal const string First="Телефон 01", Second="Телефон 02", Pad="Планшет";
        internal static bool Mobile(string name) => name==First || name==Second;
        internal static string Other(string name) => name==First?Second:First;
        internal bool CanStore(string item) => item==Cloak ? !HasCloak : Array.IndexOf(Slots,null)>=0;
        internal void Acquire(string item,float charge)
        {
            if(item==Cloak) TakeCloak();
            else
            {
                TakeTool(item);
                if(item=="Фонарик") { Charge=charge; torchOn=false; }
            }
        }
        internal void RemoveGear(string item)
        {
            if(item==Cloak) { HasCloak=WearingCloak=false; Message("Плащ сброшен. Защита снята"); }
            else
            {
                int slot=Array.IndexOf(Slots,item);
                if(slot<0) return;
                Slots[slot]=null;
                if(Selected==slot) Selected=-1;
                if(item=="Фонарик") Charge=0;
                if(item==Pad) CloseTablet();
            }
            SyncHeld();
        }
        internal void KeyHeld(bool heldByTeam) => HasKey=heldByTeam;
        internal void Discard(int slot)
        {
            string item=slot==Slots.Length && HasCloak?Cloak:slot>=0 && slot<Slots.Length?Slots[slot]:null;
            if(item==null) { Message("Выбери предмет для сброса"); return; }
            if(inventory) Lock(true);
            if(item=="Стремянка") { session.LadderAction("drop"); SyncHeld(); }
            else session.DropGear(item);
        }

        static readonly System.Collections.Generic.Dictionary<Color,Material> surfaces=new();
        internal static void Device(Transform parent,string item)
        {
            bool tablet=item==Pad;
            float w=tablet?.32f:.128f,h=tablet?.215f:.235f;
            void Part(string name,float x,float y,float z,float width,float height,float depth,Color color,bool lit=false)
            {
                var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
                obj.GetComponent<Collider>().enabled=false;
                obj.name=name;
                obj.transform.SetParent(parent,false);
                obj.transform.localPosition=new Vector3(x,y,z);
                obj.transform.localScale=new Vector3(width,height,depth);
                if(!surfaces.TryGetValue(color,out var m) || !m)
                {
                    surfaces[color]=m=new Material(obj.GetComponent<Renderer>().sharedMaterial);
                    m.color=color;
                    if(lit) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*.84f); }
                }
                obj.GetComponent<Renderer>().sharedMaterial=m;
            }
            var tint=item==First?Gold:Safe;
            Part("Корпус",0,0,0,w,h,.019f,new Color(.13f,.15f,.15f));
            Part("Экран",0,0,-.011f,w-.018f,h-.028f,.005f,new Color(.025f,.105f,.13f),true);
            Part("Индикатор",0,h*.32f,-.015f,w*.72f,.009f,.003f,tint,true);
            if(tablet)
                for(int i=0;i<4;i++) Part("Канал",(i%2-.5f)*.13f,(i/2-.5f)*.061f-.012f,-.015f,.12f,.053f,.003f,new Color(.14f,.34f,.35f),true);
            else
                for(int i=0;i<(item==First?1:2);i++)
                    Part("Линия",(i-(item==First?0:.5f))*.026f,0,-.015f,.015f,.068f,.003f,tint,true);
        }
    }

    public static partial class CampusWorld
    {
        static void Devices()
        {
            var saved=frame;
            frame=Matrix4x4.Translate(MapPoint(new Vector3(0,0,39))+new Vector3(-1.32f,0,-1.92f));
            Box("Стол связи",new Vector3(.34f,.84f,0),new Vector3(2.63f,.08f,.75f),wood);
            BoltCutters.Spawn(frame);
            foreach(int s in Both) Box("Опора",new Vector3(s*.82f,.4f,0),new Vector3(.06f,.8f,.64f),metal);
            Box("Связь",new Vector3(0,1.04f,-.33f),new Vector3(1.94f,.32f,.048f),trim);
            FrontText("01       /       02       /       КАМЕРЫ",new Vector3(0,1.05f,-.3f),.087f);
            var lamp=new GameObject("Подсветка стола").AddComponent<Light>();
            lamp.transform.position=frame.MultiplyPoint3x4(new Vector3(0,1.68f,.32f));
            lamp.range=2.6f; lamp.intensity=1.35f; lamp.color=new Color(.65f,.91f,1);
            RegisterLight(lamp);
            int i=0;
            foreach(string item in new[]{CampusGame.First,CampusGame.Second,CampusGame.Pad})
            {
                var g=new GameObject(item);
                g.transform.position=frame.MultiplyPoint3x4(new Vector3(.6f-i++*.6f,.907f,.06f));
                var a=g.AddComponent<WorldAction>(); a.Kind="device"; a.Id=item;
                g.AddComponent<BoxCollider>().size=new Vector3(.38f,.085f,.32f);
                var face=new GameObject("Дисплей").transform;
                face.SetParent(g.transform,false);
                face.localRotation=Quaternion.Euler(90,180,0);
                CampusGame.Device(face,item);
            }
            frame=saved;
        }
    }
}
