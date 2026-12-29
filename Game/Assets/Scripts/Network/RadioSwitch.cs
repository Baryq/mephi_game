using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class LocalSession
    {
        readonly HashSet<int> radioOff=new();
        readonly Dictionary<int,float> nextSpeakerNoise=new();
        internal bool RadioOn => !radioOff.Contains(Self);
        internal bool HasPhone => HasPhoneAt(Self);
        bool HasPhoneAt(int id) => gear.TryGetValue(CampusGame.First,out var a) && a.holder==id ||
            gear.TryGetValue(CampusGame.Second,out var b) && b.holder==id;

        internal void SwitchRadio()
        {
            if(!HasPhone) return;
            bool on=!RadioOn;
            ApplySwitch(Self,on);
            if(IsClient) upstream.Send("z|"+(on?1:0));
            owner.Message(on?"Рация включена":"Рация выключена");
        }
        void ApplySwitch(int id,bool on)
        {
            if(on) radioOff.Remove(id); else radioOff.Add(id);
            if(host) Broadcast("Z|"+id+"|"+(on?1:0),null);
            if(!on && (id==Self || HasPhoneAt(id))) owner.GetComponent<VoiceChat>()?.SilenceRadio();
        }
        void ReadSwitch(Peer peer,string line)
        {
            if(host)
            {
                if(line=="z|0" || line=="z|1") ApplySwitch(peer.Id,line=="z|1");
                return;
            }
            var fields=line.Split('|');
            if(fields.Length==3 && fields[0]=="Z" && int.TryParse(fields[1],out int id))
                ApplySwitch(id,fields[2]=="1");
        }

        // All transmitted frames have passed the microphone's speech threshold.
        // Generate the speaker noise once on the host, including client-to-client calls.
        void SpeakerNoise(int listener)
        {
            if(listener<0 || (nextSpeakerNoise.TryGetValue(listener,out float next) && Time.time<next)) return;
            var actor=Participant(listener);
            if(!actor) return;
            nextSpeakerNoise[listener]=Time.time+.35f;
            Disturb(actor.position);
            HingedDoor cabinet=null;
            foreach(var pair in lockers)
                if(pair.Value==listener) { cabinet=HingedDoor.Find(pair.Key); break; }
            CampusPatrol.HearRadio(actor.position,listener,cabinet);
        }
    }
}
