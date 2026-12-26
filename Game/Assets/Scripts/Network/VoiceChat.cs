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

        sealed class Stream
        {
            public readonly ConcurrentQueue<float> Samples=new ConcurrentQueue<float>();
            public GameObject Object;
            public AudioClip Clip;
            public bool Ready;
            public float NextHearing;
            public void Read(float[] data)
            {
                if(!Ready && Samples.Count>=Frame*2) Ready=true;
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
            bool transmit=live && !muted;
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
                    var samples=new float[Frame];
                    if(!recording.GetData(samples,readPosition)) break;
                    readPosition=(readPosition+Frame)%recording.samples;
                    available-=Frame;
                    float energy=0;
                    var bytes=new byte[Frame*2];
                    for(int i=0;i<Frame;i++)
                    {
                        energy+=samples[i]*samples[i];
                        short value=(short)(Mathf.Clamp(samples[i],-1,1)*32767);
                        bytes[i*2]=(byte)value; bytes[i*2+1]=(byte)(value>>8);
                    }
                    float rms=Mathf.Sqrt(energy/Frame);
                    level=Mathf.Clamp01(rms*8);
                    status=session.Active ? "Микрофон включён" : "Микрофон включён · без сети";
                    if(rms>.008f)
                    {
                        if(session.Active) session.PublishVoice(Convert.ToBase64String(bytes));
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
                Transform avatar=session.Avatar(pair.Key);
                if(avatar && pair.Value.Object) pair.Value.Object.transform.position=avatar.position+Vector3.up*1.25f;
            }
        }

        void StartRecording()
        {
            if(Microphone.devices.Length==0)
            {
                status="Микрофон не найден"; return;
            }
            device=Microphone.devices[0];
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

        public void Receive(int id,string encoded)
        {
            byte[] bytes;
            try { bytes=Convert.FromBase64String(encoded); }
            catch(FormatException) { return; }
            if(bytes.Length!=Frame*2) return;
            Transform avatar=session.Avatar(id);
            if(!avatar) return;
            if(!streams.TryGetValue(id,out Stream stream))
            {
                stream=new Stream();
                stream.Object=new GameObject("Voice "+id);
                stream.Object.transform.position=avatar.position;
                var source=stream.Object.AddComponent<AudioSource>();
                source.spatialBlend=1; source.minDistance=2; source.maxDistance=24;
                source.rolloffMode=AudioRolloffMode.Linear;
                stream.Clip=AudioClip.Create("Voice stream",Rate,1,Rate,true,stream.Read);
                source.clip=stream.Clip; source.loop=true; source.Play();
                streams[id]=stream;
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
        }
        void OnDisable()
        {
            StopRecording();
            foreach(int id in new List<int>(streams.Keys)) Remove(id);
        }
        public void Remove(int id)
        {
            if(!streams.TryGetValue(id,out Stream stream)) return;
            if(stream.Object) Destroy(stream.Object);
            if(stream.Clip) Destroy(stream.Clip);
            streams.Remove(id);
        }
    }
}
