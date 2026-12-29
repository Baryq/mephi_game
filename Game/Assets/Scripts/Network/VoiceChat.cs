using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    [RequireComponent(typeof(LocalSession))]
    public sealed class VoiceChat : MonoBehaviour
    {
        const int Rate=16000, Frame=1600;
        readonly float[] samples=new float[Frame];
        readonly byte[] pcm=new byte[Frame*2];
        readonly Dictionary<int,Stream> streams=new Dictionary<int,Stream>();
        LocalSession session;
        AudioClip recording;
        string device;
        int readPosition;
        float nextHearing;
        bool recordingActive, captureStarted;
        bool muted;
        float retryAt;
        [Min(0)] public float HearingRange=12;
        float VoiceRadius(float rms) => HearingRange*Mathf.Lerp(.48f,1,Mathf.InverseLerp(.008f,.075f,rms));
        float level, startedAt;
        string status="Микрофон выключен";
        public string Status => status;
        public float Level => level;
        public bool Active => recordingActive;
        public bool Sending { get; private set; }
        float receivingUntil;
        public bool Receiving => Time.unscaledTime<receivingUntil;

        sealed class Stream
        {
            public readonly ConcurrentQueue<float> Samples=new ConcurrentQueue<float>();
            public GameObject Object;
            public AudioSource Source;
            public AudioClip Clip;
            public bool Ready;
            public float NextHearing;
            public void Read(float[] data)
            {
                if(!Ready && Samples.Count>=Frame) Ready=true;
                for(int i=0;i<data.Length;i++)
                {
                    if(Ready && Samples.TryDequeue(out float sample)) data[i]=sample;
                    else { data[i]=0; Ready=false; }
                }
            }
        }

        public void Initialize(LocalSession local) { session=local; }
        void Update()
        {
            if(!session) return;
            var game=CampusGame.Instance;
            bool live=game && game.isActiveAndEnabled && game.Playing && Application.isFocused && !Application.isBatchMode;
            if(live && Input.GetKeyDown(KeyCode.V)) { muted=!muted; retryAt=0; }
            if(live && Input.GetKeyDown(KeyCode.N)) session.SwitchRadio();
            bool transmit=live && !muted;
            if(live && Input.GetKeyDown(KeyCode.B) && CampusGame.Mobile(game.Equipped))
            {
                if(!session.RadioOn) game.Message("N   Включить рацию");
                else if(muted) game.Message("Рация · включи микрофон клавишей V");
                else if(session.RadioPartner(session.Self)<0) game.Message("Второй телефон должен быть у напарника");
            }
            Sending=transmit && recordingActive && CampusGame.Mobile(game.Equipped) &&
                Input.GetKey(KeyCode.B) && session.RadioPartner(session.Self)>=0;
            if(transmit && !recordingActive && Time.unscaledTime>=retryAt)
            {
                retryAt=Time.unscaledTime+5;
                StartRecording();
            }
            if(!transmit && recordingActive) StopRecording();
            if(!transmit) { retryAt=0; status="Микрофон выключен"; }
            if(recordingActive && recording)
            {
                int position=Microphone.GetPosition(device);
                if(position>0) captureStarted=true;
                if(!captureStarted && Time.unscaledTime-startedAt>3)
                {
                    StopRecording(); status="Микрофон не отвечает"; return;
                }
                if(position<0) return;
                int available=(position-readPosition+recording.samples)%recording.samples;
                while(available>=Frame)
                {
                    if(!recording.GetData(samples,readPosition)) break;
                    readPosition=(readPosition+Frame)%recording.samples;
                    available-=Frame;
                    float energy=0;
                    for(int i=0;i<Frame;i++)
                        energy+=samples[i]*samples[i];
                    float rms=Mathf.Sqrt(energy/Frame);
                    level=Mathf.Clamp01(rms*8);
                    status=session.Active ? "Микрофон включён" : "Микрофон включён · без сети";
                    if(rms>.008f)
                    {
                        if(session.Active)
                        {
                            for(int i=0;i<Frame;i++)
                            {
                                short value=(short)(Mathf.Clamp(samples[i],-1,1)*32767);
                                pcm[i*2]=(byte)value; pcm[i*2+1]=(byte)(value>>8);
                            }
                            session.PublishVoice(Convert.ToBase64String(pcm),Sending);
                        }
                        if(!session.IsClient && Time.time>=nextHearing && game && game.Player)
                        {
                            CampusPatrol.HearVoice(game.Player.position,VoiceRadius(rms));
                            session.Disturb(game.Player.position);
                            nextHearing=Time.time+.35f;
                        }
                    }
                }
            }
            foreach(var pair in streams)
            {
                if(pair.Key<0)
                {
                    if(pair.Value.Source) pair.Value.Source.volume=session.RadioPartner(session.Self)==~pair.Key?CampusGame.VoiceLevel:0;
                    continue;
                }
                if(pair.Value.Source) pair.Value.Source.volume=CampusGame.VoiceLevel;
                Transform avatar=session.Avatar(pair.Key);
                if(avatar && pair.Value.Object) pair.Value.Object.transform.position=avatar.position+Vector3.up*1.25f;
            }
        }

        void StartRecording()
        {
            var devices=Microphone.devices;
            if(devices.Length==0)
            {
                status="Микрофон не найден"; return;
            }
            device=PlayerPrefs.GetString("VoiceInput","");
            if(device.Length>0 && Array.IndexOf(devices,device)<0)
            {
                status="Выбранный микрофон не подключён"; return;
            }
            try { recording=Microphone.Start(device,true,2,Rate); }
            catch(Exception) { recording=null; }
            if(!recording) { status="Не удалось включить микрофон"; return; }
            recordingActive=true; captureStarted=false; readPosition=0; startedAt=Time.unscaledTime;
            status="Запуск микрофона…";
        }
        void StopRecording()
        {
            if(recordingActive) Microphone.End(device);
            if(recording) Destroy(recording);
            recording=null; recordingActive=false; level=0;
            status="Микрофон выключен";
        }

        public bool Receive(int id,string encoded,bool radio=false)
        {
            if(id<0 || (radio && session.RadioPartner(session.Self)!=id)) return false;
            byte[] bytes;
            try { bytes=Convert.FromBase64String(encoded); }
            catch(FormatException) { return false; }
            if(bytes.Length!=Frame*2) return false;
            Transform avatar=session.Avatar(id);
            if(!avatar) return false;
            int key=radio?~id:id;
            if(radio) receivingUntil=Time.unscaledTime+.36f;
            if(!streams.TryGetValue(key,out Stream stream))
            {
                stream=new Stream();
                stream.Object=new GameObject("Voice "+id);
                stream.Object.transform.position=avatar.position;
                var source=stream.Source=stream.Object.AddComponent<AudioSource>();
                source.volume=CampusGame.VoiceLevel;
                source.spatialBlend=radio?0:1; source.minDistance=2; source.maxDistance=24;
                if(radio)
                {
                    stream.Object.AddComponent<AudioHighPassFilter>().cutoffFrequency=310;
                    stream.Object.AddComponent<AudioLowPassFilter>().cutoffFrequency=3550;
                }
                source.rolloffMode=AudioRolloffMode.Linear;
                stream.Clip=AudioClip.Create("Voice stream",Rate,1,Rate,true,stream.Read);
                source.clip=stream.Clip; source.loop=true; source.Play();
                streams[key]=stream;
            }
            if(stream.Samples.Count>Rate)
                while(stream.Samples.TryDequeue(out _)) { }
            float energy=0;
            for(int i=0;i<Frame;i++)
            {
                short value=(short)(bytes[i*2] | bytes[i*2+1]<<8);
                float sample=value/32768f;
                stream.Samples.Enqueue(sample); energy+=sample*sample;
            }
            float rms=Mathf.Sqrt(energy/Frame);
            if(!session.IsClient && rms>.008f && Time.time>=stream.NextHearing)
            {
                CampusPatrol.HearVoice(avatar.position,VoiceRadius(rms));
                session.Disturb(avatar.position);
                stream.NextHearing=Time.time+.35f;
            }
            return rms>.008f;
        }
        internal void SilenceRadio()
        {
            Sending=false; receivingUntil=0;
            foreach(int key in new List<int>(streams.Keys)) if(key<0) Remove(key);
        }
        void OnDisable()
        {
            StopRecording();
            foreach(int id in new List<int>(streams.Keys)) Remove(id);
        }
        public void Remove(int id)
        {
            if(id>=0) Remove(~id);
            if(!streams.TryGetValue(id,out Stream stream)) return;
            if(stream.Object) Destroy(stream.Object);
            if(stream.Clip) Destroy(stream.Clip);
            streams.Remove(id);
        }
    }
}
