using UnityEngine;

namespace LastLecture
{
    internal sealed class Footsteps : MonoBehaviour
    {
        internal const float Range=9f;
        AudioSource source;
        AudioClip clip;
        float untilStep=.25f;
        bool left;

        void Awake()
        {
            clip=Resources.Load<AudioClip>("Footfall");
            source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=1;
            source.rolloffMode=AudioRolloffMode.Linear;
            source.minDistance=1.6f;
            source.maxDistance=Range;
            source.dopplerLevel=0;
        }

        // Count actual ground covered. No free reset by tapping a movement key.
        internal bool Travel(Vector3 delta,bool grounded,bool silent)
        {
            if(!grounded || silent) return false;
            delta.y=0;
            untilStep-=delta.magnitude;
            if(untilStep>0) return false;
            untilStep+=1.38f;
            return true;
        }

        internal void Play()
        {
            left=!left;
            source.pitch=(left?.95f:1.04f)+Random.Range(-.025f,.025f);
            source.PlayOneShot(clip,.60f*CampusGame.EffectLevel);
        }
    }

    public sealed partial class LocalSession
    {
        internal void Step()
        {
            owner.Steps.Play();
            if(IsClient) upstream.Send("s");
            else
            {
                CampusPatrol.HearStep(owner.Player.position);
                Disturb(owner.Player.position);
                if(host) Broadcast("S|0",null);
            }
        }

        void RemoteStep(int id,Peer sender)
        {
            if(!avatars.TryGetValue(id,out var avatar) || !avatar) return;
            avatar.Steps.Play();
            if(host)
            {
                CampusPatrol.HearStep(avatar.Feet);
                Disturb(avatar.Feet);
                Broadcast("S|"+id,sender);
            }
        }
    }
}
