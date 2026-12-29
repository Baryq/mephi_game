using UnityEngine;
using UnityEngine.Rendering;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        bool options,video;
        int displayWidth;
        string mic;
        string[] inputs=System.Array.Empty<string>();
        float refreshAt;
        void SetDisplay(int width)
        {
            displayWidth=width;
            PlayerPrefs.SetInt("DisplayWidth",width);
            Screen.SetResolution(width,width*9/16,Screen.fullScreenMode);
            PlayerPrefs.Save();
        }
        void InputSelector(float x,float y)
        {
            if(Time.unscaledTime>=refreshAt)
            {
                inputs=Microphone.devices;
                refreshAt=Time.unscaledTime+2;
            }
            int current=System.Array.IndexOf(inputs,mic);
            string label=mic==""?"По умолчанию":mic;
            ui.Text("Микрофон",x,y,160,26,18,Ivory,ui.Bold);
            string state=inputs.Length==0?"Нет устройств":current<0 && mic!=""?"Не подключён":(current+2)+" / "+(inputs.Length+1);
            ui.Text(state,x+163,y,241,26,15,Muted,ui.Mono,TextAnchor.MiddleRight);
            int step=0;
            if(ui.Button("<",x,y+28,37,35)) step=-1;
            if(ui.Button(">",x+367,y+28,37,35)) step=1;
            if(step!=0)
            {
                int next=(current+1+step+inputs.Length+1)%(inputs.Length+1);
                mic=next==0?"":inputs[next-1];
                PlayerPrefs.SetString("VoiceInput",mic);
                PlayerPrefs.Save();
            }
            ui.Fill(x+42,y+28,320,35,Fade(Ivory,.06f));
            ui.Center(label,x+46,y+27,312,37,label.Length>35?13:16,Ivory);
        }
        const float DefaultMusicVolume=.18f;
        const int DefaultFrameLimit=60;
        static readonly int[] frameLimits={30,45,60,90,120,0};
        static readonly string[] frameLabels={"30","45","60","90","120","VSync"};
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
            RefreshFrameLimit();
        }
        void OnApplicationFocus(bool focused)
        {
            if(!Application.isBatchMode) ApplyFrameLimit(focused,Player && Playing);
        }
        void RefreshFrameLimit()
        {
            ApplyFrameLimit(Application.isBatchMode || Application.isFocused,Player && Playing);
        }
        void ApplyFrameLimit(bool focused,bool playing)
        {
            // Keep the host, voice playback and timers ticking when tabbed out.
            // Only the expensive render pass is skipped on two of three updates.
            int limit=focused && playing?frameLimit:30;
            OnDemandRendering.renderFrameInterval=focused?1:3;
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
            mic=PlayerPrefs.GetString("VoiceInput","");
            displayWidth=PlayerPrefs.GetInt("DisplayWidth",Screen.width==2560?2560:1920);
            if(PlayerPrefs.HasKey("DisplayWidth") && !Application.isBatchMode &&
                System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-screen-width")<0 && Screen.width!=displayWidth)
                Screen.SetResolution(displayWidth,displayWidth*9/16,Screen.fullScreenMode);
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
            int selected=frameLimit,shadows=(int)QualitySettings.shadows;
            if(ui.Button("ЗВУК",x,y,196,33,!video)) video=false;
            if(ui.Button("ЭКРАН И МЫШЬ",x+204,y,200,33,video)) video=true;
            y+=46;
            if(!video)
            {
                OptionSlider("Общая громкость",Mathf.RoundToInt(volume*100)+" %",x,y,ref volume,0,1);
                OptionSlider("Музыка",Mathf.RoundToInt(musicVolume*100)+" %",x,y+50,ref musicVolume,0,1);
                musicVolume=Mathf.Round(musicVolume*100)/100f;
                OptionSlider("Звуковые эффекты",Mathf.RoundToInt(EffectLevel*100)+" %",x,y+100,ref EffectLevel,0,1);
                OptionSlider("Голоса игроков",Mathf.RoundToInt(VoiceLevel*100)+" %",x,y+150,ref VoiceLevel,0,1);
                InputSelector(x,y+206);
            }
            else
            {
                ui.Text("Разрешение",x,y,404,30,20,Ivory,ui.Bold);
                if(ui.Button("1920 × 1080",x,y+37,196,39,displayWidth==1920)) SetDisplay(1920);
                if(ui.Button("2560 × 1440",x+204,y+37,200,39,displayWidth==2560)) SetDisplay(2560);
                ui.Text("Лимит FPS",x,y+99,97,32,17,Ivory,ui.Bold);
                for(int i=0;i<frameLimits.Length;i++)
                    if(ui.Button(frameLabels[i],x+100+i*48,y+99,frameLimits[i]==0?64:44,32,frameLimit==frameLimits[i]))
                        selected=frameLimits[i];
                ui.Text("Тени",x,y+148,110,32,20,Ivory,ui.Bold);
                for(int i=0;i<shadowLabels.Length;i++)
                    if(ui.Button(shadowLabels[i],x+113+i*100,y+148,95,32,shadows==i))
                        shadows=i;
                OptionSlider("Чувствительность мыши",(sensitivity/2.4f).ToString("0.00")+" ×",x,y+200,ref sensitivity,.3f,6);
            }
            y-=46;
            if(ui.Button("ВЕРНУТЬ ПО УМОЛЧАНИЮ",x,y+330,408,38))
            {
                mic="";
                PlayerPrefs.SetString("VoiceInput","");
                SetDisplay(1920);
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
