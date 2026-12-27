using UnityEngine;
using System.Globalization;
using static LastLecture.CampusWorld;

namespace LastLecture
{
    public sealed partial class LocalSession
    {
        internal float Silence;
        internal bool Interrupted;
        float echo,nextPulse,noise,report;
        internal void Disturb(Vector3 p)
        {
            if(owner.Calling && Vector3.Distance(p,RollBook)<4.5f) noise=.7f;
        }
        static string At(string kind,Vector3 p) => System.FormattableString.Invariant($"J|{kind}|{p.x:F3}|{p.y:F3}|{p.z:F3}");
        string Report => $"J|clock|{Mathf.RoundToInt(Silence*100)}|{(Interrupted?1:0)}|{Mathf.CeilToInt(CallDelay*100)}";
        void Emit(string kind,Vector3 p)
        {
            if(host) Broadcast(At(kind,p),null);
            Effect(kind,p);
        }
        void Effect(string kind,Vector3 p)
        {
            if(kind=="spam" && Vector3.Distance(owner.Player.position,p)<2)
                owner.Message("Входящий  /  Реклама    ·    Тебя слышно!");
            if(kind=="glass") CampusGame.Sound("Splinters",p+Vector3.up*.25f);
            if(kind=="ring" || kind=="bell") CampusGame.Sound("Handset",p,.83f);
        }
        internal void Signal(string kind)
        {
            if(IsClient) upstream.Send("j|"+kind);
            else Respond(kind,owner.Player.position);
        }
        void Respond(string kind,Vector3 p)
        {
            if(kind=="start" && !owner.Calling && !owner.Answered && Vector3.Distance(p,RollBook)<4)
            {
                owner.Commit("roll");
                Emit("bell",RollBook);
                CampusPatrol.Distraction(RollBook);
                noise=1;
            }
            if(kind=="glass" && Shards.Exists(s=>(p-s).sqrMagnitude<1.6f))
            {
                Emit("glass",p); Disturb(p); CampusPatrol.Distraction(p);
            }
        }
        void ReadCall(string line,Peer sender)
        {
            if(host)
            {
                var actor=Participant(sender.Id);
                if(actor && line.StartsWith("j|")) Respond(line.Substring(2),actor.position);
                return;
            }
            var fields=line.Split('|');
            if(fields.Length!=5 || fields[0]!="J") return;
            Vector3 p=default;
            for(int i=0;i<3;i++)
            {
                if(!float.TryParse(fields[i+2],NumberStyles.Float,CultureInfo.InvariantCulture,out float value)) return;
                p[i]=value;
            }
            if(fields[1]=="clock") { Silence=p.x*.01f; Interrupted=p.y>0; CallDelay=Mathf.Clamp(p.z*.01f,0,180); }
            else Effect(fields[1],p);
        }
        internal void AdvanceCall(float dt)
        {
            if(owner.Visiting) return;
            bool cooling=CallDelay>0;
            CallDelay=Mathf.Max(0,CallDelay-dt);
            if(IsClient) return;
            Phones(dt);
            bool changed=owner.Calling || cooling;
            if(owner.Calling)
            {
                noise=Mathf.Max(0,noise-dt);
                bool Low(StudentPose pose) => pose==StudentPose.Duck || pose==StudentPose.UnderDesk || pose==StudentPose.Hidden;
                bool present=owner.NearBook && Low(owner.Pose);
                foreach(var a in avatars.Values) if(a && Low(a.Pose) && Vector3.Distance(a.Feet,RollBook)<3.8f) present=true;
                Interrupted=noise>0 || CampusPatrol.Nearby(RollBook,3.2f);
                Silence=present && !Interrupted?Silence+dt:0;
                if(Silence>=8) owner.Commit("answered");
            }
            if(host && changed && ((report-=dt)<=0 || !owner.Calling && CallDelay<=0))
            { Broadcast(Report,null); report=owner.Calling?.15f:1f; }
        }
    }
}
