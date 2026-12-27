using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        bool options;
        const float DefaultMusicVolume=.18f;
        const int DefaultFrameLimit=60;
        static readonly int[] frameLimits={60,90,120,0};
        static readonly string[] frameLabels={"60","90","120","VSync"};
        static readonly string[] shadowLabels={"Выкл.","Простые","Мягкие"};
        const int DefaultShadows=1;
        internal static void SetShadows(int mode)
        {
            QualitySettings.shadows=mode==0?ShadowQuality.Disable:
                mode==1?ShadowQuality.HardOnly:ShadowQuality.All;
            QualitySettings.shadowDistance=mode==2?40:24;
            QualitySettings.shadowCascades=mode==2?2:0;
        }
        int frameLimit;
        void SetFrameLimit(int limit)
        {
            frameLimit=limit;
            // On desktop VSync overrides targetFrameRate. Use only one limiter.
            QualitySettings.vSyncCount=limit==0?1:0;
            Application.targetFrameRate=limit==0?-1:limit;
        }
        float volume,sensitivity,musicVolume;
        AudioSource menuMusic;
        void SetMusicVolume(float level)
        {
            musicVolume=Mathf.Clamp01(level);
            if(menuMusic) menuMusic.volume=musicVolume;
        }
        internal static float EffectLevel=1,VoiceLevel=1;
        void LoadOptions()
        {
            int limit=PlayerPrefs.GetInt("FrameLimit",DefaultFrameLimit);
            SetFrameLimit(System.Array.IndexOf(frameLimits,limit)>=0?limit:DefaultFrameLimit);
            SetShadows(Mathf.Clamp(PlayerPrefs.GetInt("ShadowMode",DefaultShadows),0,2));
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume",1));
            SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume",DefaultMusicVolume));
            EffectLevel=Mathf.Clamp01(PlayerPrefs.GetFloat("EffectLevel",1));
            VoiceLevel=Mathf.Clamp01(PlayerPrefs.GetFloat("VoiceLevel",1));
            sensitivity=Mathf.Clamp(PlayerPrefs.GetFloat("LookSpeed",2.4f),.3f,6);
            AudioListener.volume=volume;
        }

        void OptionSlider(string label,string value,float x,float y,ref float setting,float min,float max)
        {
            const float width=404;
            var e=Event.current;
            int id=GUIUtility.GetControlID(FocusType.Passive);
            Rect area=ui.Area(x,y+24,width,25);
            bool hover=area.Contains(e.mousePosition);
            if(e.type==EventType.MouseDown && e.button==0 && hover) GUIUtility.hotControl=id;
            if(GUIUtility.hotControl==id)
            {
                if(e.type==EventType.MouseDown || e.type==EventType.MouseDrag)
                {
                    setting=Mathf.Lerp(min,max,Mathf.InverseLerp(area.xMin,area.xMax,e.mousePosition.x));
                    e.Use();
                }
                else if(e.type==EventType.MouseUp) { GUIUtility.hotControl=0; e.Use(); }
            }
            float fill=width*Mathf.InverseLerp(min,max,setting);
            Color tint=hover || GUIUtility.hotControl==id?Safe:Gold;
            ui.Text(label,x,y,310,30,20,Ivory,ui.Bold);
            ui.Text(value,x+305,y,99,30,19,tint,ui.Mono,TextAnchor.MiddleRight);
            ui.Fill(x,y+35,width,4,Fade(Muted,.3f));
            ui.Fill(x,y+35,fill,4,tint);
            for(int i=0;i<=10;i++) ui.Fill(x+i*width/10,y+44,1,4,Fade(Muted,.5f));
            ui.Fill(x+fill-5,y+27,10,20,Ivory);
        }
        void DrawOptions(float x,float y)
        {
            float previousMusic=musicVolume;
            float before=volume,look=sensitivity,sound=EffectLevel,chat=VoiceLevel;
            OptionSlider("Общая громкость",Mathf.RoundToInt(volume*100)+" %",x,y,ref volume,0,1);
            OptionSlider("Музыка",Mathf.RoundToInt(musicVolume*100)+" %",x,y+50,ref musicVolume,0,1);
            musicVolume=Mathf.Round(musicVolume*100)/100f;
            OptionSlider("Звуковые эффекты",Mathf.RoundToInt(EffectLevel*100)+" %",x,y+100,ref EffectLevel,0,1);
            OptionSlider("Голоса игроков",Mathf.RoundToInt(VoiceLevel*100)+" %",x,y+150,ref VoiceLevel,0,1);
            OptionSlider("Чувствительность мыши",(sensitivity/2.4f).ToString("0.00")+" ×",x,y+200,ref sensitivity,.3f,6);
            int selected=frameLimit;
            ui.Text("Лимит FPS",x,y+254,130,32,20,Ivory,ui.Bold);
            for(int i=0;i<frameLimits.Length;i++)
                if(ui.Button(frameLabels[i],x+132+i*70,y+254,65,32,frameLimit==frameLimits[i]))
                    selected=frameLimits[i];
            int shadows=(int)QualitySettings.shadows;
            ui.Text("Тени",x,y+292,110,32,20,Ivory,ui.Bold);
            for(int i=0;i<shadowLabels.Length;i++)
                if(ui.Button(shadowLabels[i],x+113+i*100,y+292,95,32,shadows==i))
                    shadows=i;
            if(ui.Button("ВЕРНУТЬ ПО УМОЛЧАНИЮ",x,y+330,408,38))
            {
                volume=EffectLevel=VoiceLevel=1;
                sensitivity=2.4f;
                musicVolume=DefaultMusicVolume;
                selected=DefaultFrameLimit;
                shadows=DefaultShadows;
            }
            if(shadows!=(int)QualitySettings.shadows)
            {
                SetShadows(shadows);
                PlayerPrefs.SetInt("ShadowMode",shadows);
            }
            if(selected!=frameLimit)
            {
                SetFrameLimit(selected);
                PlayerPrefs.SetInt("FrameLimit",selected);
            }
            if(previousMusic!=musicVolume)
            {
                SetMusicVolume(musicVolume);
                PlayerPrefs.SetFloat("MusicVolume",musicVolume);
            }
            if(before!=volume || look!=sensitivity || sound!=EffectLevel || chat!=VoiceLevel)
            {
                AudioListener.volume=volume;
                PlayerPrefs.SetFloat("MasterVolume",volume);
                PlayerPrefs.SetFloat("EffectLevel",EffectLevel);
                PlayerPrefs.SetFloat("VoiceLevel",VoiceLevel);
                PlayerPrefs.SetFloat("LookSpeed",sensitivity);
            }
        }
    }
}
