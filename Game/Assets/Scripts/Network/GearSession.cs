using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using static LastLecture.CampusGame;

namespace LastLecture
{
    public sealed partial class LocalSession
    {
        const int Ground=-1, Gone=-2;
        class Gear
        {
            public WorldAction action;
            public string name;
            public int holder=Ground,revision;
            public Vector3 point;
            public bool moved;
            public Transform parent;
            public Vector3 scale;
            public float charge;
            public string Id=>action.Id;
        }
        readonly Dictionary<string,Gear> gear=new Dictionary<string,Gear>();
        internal bool Linked {get; private set;}
        internal bool Ringing=>ring!=null;
        internal bool Placed(string id)=>gear.TryGetValue(id,out var g) && g.moved && g.holder==Ground;
        Gear ring;
        bool manual;
        internal float CallDelay { get; private set; }
        internal string CallTime => System.TimeSpan.FromSeconds(Mathf.CeilToInt(CallDelay)).ToString(@"mm\:ss");
        float spamDelay;
        string pending;
        void InitGear()
        {
            spamDelay=Random.Range(180f,300f);
            var key=new GameObject("Ключ КПП");
            key.AddComponent<BoxCollider>().size=new Vector3(.35f,.2f,.32f);
            PropModels.Create(key.name,key.transform);
            var a=key.AddComponent<WorldAction>(); a.Kind="key"; a.Id="guard-key";
            key.SetActive(false);
            foreach(var unit in Object.FindObjectsByType<WorldAction>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                string name=unit.Kind switch {
                    "cloak"=>"Защитный плащ","battery"=>"Батарейка","flashlight"=>"Фонарик",
                    "device"=>unit.Id,"key"=>"Ключ КПП",_=>null };
                if(name==null) continue;
                gear.Add(unit.Id,new Gear{action=unit,parent=unit.transform.parent,scale=unit.transform.localScale,name=name,holder=unit==a?Gone:Ground,point=unit.transform.position});
            }
        }
        string State(Gear g)=>System.FormattableString.Invariant($"K|{g.Id}|{g.holder}|{g.revision}|{g.charge:R}|{(g.moved?1:0)}|{g.point.x:R}|{g.point.y:R}|{g.point.z:R}|{(Linked?1:0)}");
        void ApplyGear(Gear g,int holder)
        {
            if(g.holder!=holder)
            {
                if(g.holder==Self)
                {
                    owner.RemoveGear(g.name);
                    if(holder==Gone && g.action.Kind=="battery") owner.BatteryInstalled();
                }
                if(holder==Self) owner.Acquire(g.name,g.charge);
                g.holder=holder;
            }
            if(g.Id=="guard-key" && g.revision>0)
            {
                CampusPatrol.RemoveGuardKey();
                owner.KeyHeld(holder>=0);
            }
            if(g.moved)
            {
                var t=g.action.transform;
                t.SetParent(null,true);
                t.position=g.point;
                if(g.action.Kind=="cloak") FoldCloak(t,true);
            }
            else if(holder==Ground)
            {
                var t=g.action.transform;
                if(g.action.Kind=="cloak") FoldCloak(t,false);
                t.SetParent(g.parent,true); t.localScale=g.scale; t.position=g.point;
            }
            g.action.gameObject.SetActive(holder==Ground);
        }
        static void FoldCloak(Transform t,bool dropped)
        {
            var cloth=t.GetChild(0);
            var box=t.GetComponent<BoxCollider>();
            cloth.localRotation=dropped?Quaternion.Euler(90,17,0):Quaternion.identity;
            cloth.localScale=dropped?new Vector3(.66f,.49f,.19f):Vector3.one;
            cloth.localPosition=Vector3.zero;
            if(!dropped)
            {
                box.center=new Vector3(0,.86f,0); box.size=new Vector3(1.04f,1.68f,.53f);
                return;
            }
            var parts=cloth.GetComponentsInChildren<Renderer>(true);
            if(parts.Length==0) return;
            var bounds=parts[0].bounds;
            foreach(var part in parts) bounds.Encapsulate(part.bounds);
            cloth.position+=t.position-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            box.center=Vector3.up*.065f;
            box.size=new Vector3(bounds.size.x,.13f,bounds.size.z);
        }
        void Change(Gear g,int holder)
        {
            g.revision++;
            ApplyGear(g,holder);
            if(host) Broadcast(State(g),null);
        }
        void RequestGear(string verb,Gear g)
        {
            if(IsClient)
            {
                if(verb=="take") pending=g.Id;
                upstream.Send(System.FormattableString.Invariant($"g|{verb}|{g.Id}|{g.revision}|{owner.Charge:R}"));
            }
            else GearAction(Self,verb,g,owner.Charge);
        }
        internal void ClaimGear(string id)
        {
            if(pending!=null || !gear.TryGetValue(id,out var g)) return;
            if(!owner.CanStore(g.name)) { owner.Message("Инвентарь заполнен"); return; }
            RequestGear("take",g);
        }
        internal void DropGear(string name,bool consume=false)
        {
            foreach(var g in gear.Values)
                if(g.holder==Self && g.name==name) { RequestGear(consume?"use":"drop",g); return; }
        }
        internal void ConnectPad()=>RequestGear("link",gear[Pad]);
        internal void Dial(string from)
        {
            if(!Mobile(from)) return;
            var target=gear[Other(from)];
            if(CallDelay>0) owner.Message("Следующий звонок через "+CallTime);
            else if(!Placed(target.Id)) owner.Message("Оставь второй телефон на земле  ·  P");
            else if(ring!=null) owner.Message("Линия занята");
            else RequestGear("call",gear[from]);
        }
        void Release(Gear g,Transform actor)
        {
            var start=actor.position+Vector3.up*1.15f;
            var dir=Vector3.ProjectOnPlane(actor.forward,Vector3.up).normalized;
            float dist=Physics.SphereCast(start,.18f,dir,out var wall,1.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)?
                Mathf.Max(0,wall.distance-.12f):1.3f;
            Vector3 p=start+dir*dist;
            if(!Physics.Raycast(p,Vector3.down,out var hit,2f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                p=actor.position;
            else p=hit.point;
            g.point=p+Vector3.up*(g.action.Kind=="device"?.04f:g.Id=="guard-key"?.08f:.025f);
            g.moved=true;
            Change(g,Ground);
        }
        void GearAction(int id,string verb,Gear g,float charge)
        {
            var actor=Participant(id);
            if(!actor) return;
            if(verb=="take")
            {
                if(manual && g==ring) return;
                if(g.Id=="guard-key" && g.revision==0)
                {
                    if(!CampusPatrol.Guard || !CampusPatrol.Guard.CanTakeKey(actor.position)) return;
                }
                else if(g.holder!=Ground || Vector3.Distance(actor.position,g.point)>5) return;
                int count=0;
                foreach(var other in gear.Values) if(other.holder==id && other.action.Kind!="cloak") count++;
                if(count>=4 && g.action.Kind!="cloak") return;
                Change(g,id);
                return;
            }
            if(g.holder!=id) return;
            if(verb=="drop")
            {
                if(g.name=="Фонарик") g.charge=Mathf.Clamp(charge,0,MaxCharge);
                Release(g,actor);
            }
            if(verb=="use" && g.action.Kind=="battery") Change(g,Gone);
            if(verb=="link" && g.Id==Pad) { Linked=true; Change(g,id); }
            if(verb=="call" && Mobile(g.Id) && CallDelay<=0 && ring==null && Placed(Other(g.Id))) BeginRing(gear[Other(g.Id)],true);
        }
        void ReadGear(Peer peer,string line)
        {
            var f=line.Split('|');
            if(f.Length<3 || !gear.TryGetValue(f[0]=="g"?f[2]:f[1],out var g)) return;
            if(host && f[0]=="g" && f.Length==5)
            {
                int rev=g.revision;
                if(f[3]==rev.ToString() && float.TryParse(f[4],NumberStyles.Float,CultureInfo.InvariantCulture,out float charge) && charge>=0 && charge<=MaxCharge)
                    GearAction(peer.Id,f[1],g,charge);
                if(rev==g.revision) peer.Send(State(g));
            }
            if(IsClient && f[0]=="K" && f.Length==10)
            {
                if(pending==g.Id) pending=null;
                bool Value(int index,out float v)=>float.TryParse(f[index],NumberStyles.Float,CultureInfo.InvariantCulture,out v) && Mathf.Abs(v)<10000;
                if(!int.TryParse(f[2],out int holder) || !int.TryParse(f[3],out int revision) ||
                   !Value(4,out float chargeLeft) || !Value(6,out float x) || !Value(7,out float y) || !Value(8,out float z)) return;
                g.revision=revision; g.charge=chargeLeft; g.moved=f[5]=="1";
                g.point=new Vector3(x,y,z); Linked=f[9]=="1";
                ApplyGear(g,holder);
            }
        }
        void LeaveGear(int id)
        {
            var actor=Participant(id);
            foreach(var g in gear.Values) if(g.holder==id) Release(g,actor?actor:owner.Player);
        }
        void ResetGear()
        {
            pending=null; ring=null;
            foreach(var g in gear.Values)
                if(g.holder==Self) g.holder=0;
                else if(g.holder>=0) Release(g,owner.Player);
        }
        void BeginRing(Gear phone,bool bait)
        {
            ring=phone; manual=bait; echo=5; nextPulse=0;
            if(bait)
            {
                CallDelay=180;
                if(host) Broadcast(Report,null);
            }
            if(!bait) Emit("spam",Participant(phone.holder).position);
        }
        void Phones(float dt)
        {
            spamDelay-=dt;
            if(spamDelay<=0 && !Ringing)
            {
                var a=gear[First]; var b=gear[Second];
                var phone=a.holder<0?b:b.holder<0?a:Random.value<.5f?a:b;
                if(phone.holder>=0 && Participant(phone.holder))
                {
                    BeginRing(phone,false);
                    spamDelay=Random.Range(180f,300f);
                }
                else spamDelay=Random.Range(12f,30f);
            }
            if(!Ringing) return;
            echo-=dt;
            if((nextPulse-=dt)<=0)
            {
                nextPulse=1.8f;
                var actor=ring.holder>=0?Participant(ring.holder):null;
                Vector3 p=actor?actor.position+Vector3.up:ring.point;
                Emit("ring",p); Disturb(p); CampusPatrol.HearVoice(p,25);
            }
            if(echo<=0)
            {
                // Both handsets remain available after the call.
                ring=null;
            }
        }
    }
}
