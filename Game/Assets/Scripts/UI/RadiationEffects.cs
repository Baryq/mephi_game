using UnityEngine;

namespace LastLecture
{
    public sealed class RadiationEffects : MonoBehaviour
    {
        static readonly float[] Darkness={0,.025f,.10f,.23f,.46f,.78f};
        CampusGame game;
        Texture2D vignette;
        AudioSource audioSource;
        AudioClip heartbeat;
        int lastStage;
        float nextBeat;

        public void Initialize(CampusGame owner)
        {
            game=owner;
            const int size=128;
            vignette=new Texture2D(size,size,TextureFormat.RGBA32,false);
            vignette.wrapMode=TextureWrapMode.Clamp;
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float dx=(x+.5f)/size*2-1, dy=(y+.5f)/size*2-1;
                float edge=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.30f,1.35f,Mathf.Sqrt(dx*dx+dy*dy)));
                pixels[y*size+x]=new Color(0,0,0,edge);
            }
            vignette.SetPixels(pixels); vignette.Apply();
            audioSource=gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake=false; audioSource.spatialBlend=0;
            const int rate=22050;
            var samples=new float[rate/2];
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate, pulse=0;
                foreach(float start in new[]{0f,.18f})
                {
                    float d=t-start;
                    if(d>=0) pulse+=Mathf.Sin(2*Mathf.PI*(58*d-32*d*d))*
                        Mathf.Exp(-d*23)*Mathf.Min(1,d*250);
                }
                samples[i]=pulse*.35f;
            }
            heartbeat=AudioClip.Create("Heartbeat",samples.Length,1,rate,false);
            heartbeat.SetData(samples,0);
        }

        void Update()
        {
            if(!game || !game.Playing) return;
            int stage=Mathf.Clamp(Mathf.FloorToInt(game.Radiation/20),0,5);
            if(stage>lastStage && stage>0)
            {
                string[] notices={"","Радиация ощущается","Зрение ухудшается",
                    "Сильное облучение","Критическая радиация","Радиация 100% — найди дезактивацию"};
                game.Message(notices[stage]);
            }
            lastStage=stage;
            if(stage>=3 && Time.time>=nextBeat)
            {
                audioSource.PlayOneShot(heartbeat,CampusGame.EffectLevel*Mathf.Lerp(.3f,.85f,(stage-3)/2f));
                nextBeat=Time.time+Mathf.Lerp(1.15f,.48f,(stage-3)/2f);
            }
            if(stage<3) nextBeat=0;
        }

        void OnGUI()
        {
            if(!game || !game.Playing || !vignette) return;
            float value=Mathf.Clamp(game.Radiation/20,0,5);
            int lower=Mathf.Min(4,Mathf.FloorToInt(value));
            float darkness=Mathf.Lerp(Darkness[lower],Darkness[lower+1],value-lower);
            if(darkness<=0) return;
            int oldDepth=GUI.depth;
            Color oldColor=GUI.color;
            GUI.depth=20;
            float pulse=game.Radiation>=60 ? (1+Mathf.Sin(Time.time*Mathf.Lerp(3,8,value/5)))*.025f*(value-2) : 0;
            GUI.color=new Color(0,0,0,Mathf.Clamp01(darkness+pulse));
            Rect screen=new Rect(0,0,Screen.width,Screen.height);
            GUI.DrawTexture(screen,Texture2D.whiteTexture);
            GUI.color=new Color(1,1,1,Mathf.Clamp01(value/5*.85f));
            GUI.DrawTexture(screen,vignette);
            GUI.color=oldColor; GUI.depth=oldDepth;
        }

        void OnDestroy()
        {
            if(vignette) Destroy(vignette);
            if(heartbeat) Destroy(heartbeat);
        }
    }
}
