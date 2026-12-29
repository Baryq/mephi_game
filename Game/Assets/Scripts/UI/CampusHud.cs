using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    // Same controller as CampusGame. The inventory and pause screen share cursor ownership.
    public sealed partial class CampusGame
    {
        const string Cloak="Защитный плащ";
        string InspectedItem => inspected==Slots.Length ? Cloak : Slots[inspected];

        void UseInspected()
        {
            if(inspected==Slots.Length)
            {
                if(HasCloak) ToggleCloak();
                return;
            }
            if(InspectedItem==null) return;
            SelectSlot(inspected);
            SyncHeld();
            Lock(true);
        }

        static readonly Color Ink=new Color32(12,13,16,255), Ivory=new Color32(235,238,242,255),
            Muted=new Color32(160,167,177,255), Gold=new Color32(190,199,211,255),
            Safe=new Color32(129,203,190,255), Alarm=new Color32(255,93,65,255);
        static Color Fade(Color c,float a) { c.a=a; return c; }

        sealed class Instruments
        {
            public readonly GUIStyle Body, Bold, Mono, Input;
            readonly Dictionary<string, Texture2D> art=new Dictionary<string,Texture2D>();
            public float Width, Height;
            float scale;

            public Instruments()
            {
                Body=Face("IBMPlexSans-Medium");
                Bold=Face("IBMPlexSans-Bold");
                Mono=Face("IBMPlexMono-Medium");
                Input=new GUIStyle(Body) { alignment=TextAnchor.MiddleLeft, clipping=TextClipping.Clip };
                Input.normal.textColor=Input.focused.textColor=Ivory;
            }

            static GUIStyle Face(string name) => new GUIStyle {
                font=Resources.Load<Font>("Hud/"+name), clipping=TextClipping.Clip, richText=false };

            public void Layout()
            {
                scale=Mathf.Min(Screen.width/1160f,Screen.height/810f);
                Width=Screen.width/scale;
                Height=Screen.height/scale;
                Input.fontSize=Mathf.RoundToInt(19*scale);
            }

            // Round edges in physical pixels, so hairlines and dynamic font atlases stay sharp.
            public Rect Area(float x,float y,float w,float h)
            {
                float l=Mathf.Round(x*scale), t=Mathf.Round(y*scale);
                return new Rect(l,t,Mathf.Max(1,Mathf.Round((x+w)*scale)-l),Mathf.Max(1,Mathf.Round((y+h)*scale)-t));
            }
            public void Fill(float x,float y,float w,float h,Color c)
            {
                if(w<=0 || h<=0) return;
                GUI.color=c;
                GUI.DrawTexture(Area(x,y,w,h),Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            public void ReleaseTitle()
            {
                if(!art.TryGetValue("Title",out var image)) return;
                art.Remove("Title");
                if(image) Resources.UnloadAsset(image);
            }
            public void Art(string name,float x,float y,float w,float h,Color c)
            {
                if(!art.TryGetValue(name,out var image)) art[name]=image=Resources.Load<Texture2D>("Hud/"+name);
                if(!image) return;
                GUI.color=c;
                GUI.DrawTexture(Area(x,y,w,h),image);
                GUI.color=Color.white;
            }
            public void Text(string text,float x,float y,float w,float h,float size,Color c,GUIStyle style=null,
                TextAnchor align=TextAnchor.MiddleLeft)
            {
                style=style??Body;
                style.fontSize=Mathf.RoundToInt(size*scale);
                style.alignment=align;
                style.normal.textColor=c;
                GUI.Label(Area(x,y,w,h),text,style);
            }
            public void Center(string s,float x,float y,float w,float h,float size,Color c,GUIStyle style=null)
                => Text(s,x,y,w,h,size,c,style,TextAnchor.MiddleCenter);
            public void Frame(float x,float y,float w,float h,Color c)
            {
                Fill(x,y,w,1,c); Fill(x,y+h-1,w,1,c);
                Fill(x,y,1,h,c); Fill(x+w-1,y,1,h,c);
            }
            public void Key(string s,float x,float y,float w=25)
            {
                Fill(x,y,w,22,Fade(Ink,.65f)); Frame(x,y,w,22,Fade(Ivory,.48f));
                Center(s,x,y-1,w,23,14,Ivory,Mono);
            }
            public bool Button(string s,float x,float y,float w,float h,bool primary=false)
            {
                var rect=Area(x,y,w,h);
                bool hot=rect.Contains(Event.current.mousePosition);
                Fill(x,y,w,h,primary ? (hot?Ivory:Gold) : Fade(Ivory,hot?.19f:.055f));
                if(!primary) Frame(x,y,w,h,Fade(Ivory,hot?.72f:.23f));
                Center(s,x,y-1,w,h,17,primary?Ink:Ivory,Bold);
                return GUI.Button(rect,GUIContent.none,GUIStyle.none);
            }
        }

        Instruments ui;
        float displayedDose;
        bool showFps;
        int frames;
        float sampleTime;
        string fpsLabel;

        void UpdateFrameCounter()
        {
            if(Input.GetKeyDown(KeyCode.F8))
            {
                showFps=!showFps;
                frames=0;
                sampleTime=0;
                fpsLabel=null;
            }
            if(!showFps) return;
            frames++;
            sampleTime+=Time.unscaledDeltaTime;
            if(sampleTime<.5f) return;
            fpsLabel=Mathf.RoundToInt(frames/sampleTime)+" FPS";
            frames=0;
            sampleTime=0;
        }

        void OnGUI()
        {
            if(!Player) { DrawTitle(); return; }
            if(!View || (Playing && Event.current.type!=EventType.Repaint)) return;
            if(ui==null) ui=new Instruments();
            ui.Layout();
            var oldColor=GUI.color;
            var oldDepth=GUI.depth;
            GUI.depth=-5;
            GUI.color=Color.white;
            if(Playing && (tabletOpen || padMotion>0))
            {
                if(padMotion>.69f && tabletOpen)
                {
                    var matrix=GUI.matrix;
                    float zoom=Mathf.SmoothStep(.53f,1,Mathf.InverseLerp(.69f,1,padMotion));
                    GUIUtility.ScaleAroundPivot(Vector2.one*zoom,new Vector2(Screen.width*.5f,Screen.height*.5f));
                    DrawTablet();
                    GUI.matrix=matrix;
                }
            }
            else if(Playing) DrawHud();
            else
            {
                ui.Fill(0,0,ui.Width,ui.Height,Fade(Ink,.78f));
                float x=(ui.Width-962)*.5f,y=(ui.Height-584)*.5f;
                if(inventory) DrawPack(x,y); else DrawPause(x,y);
            }
            GUI.color=oldColor;
            GUI.depth=oldDepth;
        }

        void Gauge(float center,float y,float half)
        {
            var accent=WearingCloak ? Safe : Radiation>=80 ? Alarm :
                Color.Lerp(new Color32(255,191,85,255),Alarm,Mathf.InverseLerp(30,90,Radiation));
            if(Event.current.type==EventType.Repaint)
                displayedDose=Radiation<displayedDose || Radiation-displayedDose>2 || WearingCloak ?
                    Radiation : Mathf.MoveTowards(displayedDose,Radiation,Time.unscaledDeltaTime*2.7f);
            float run=(half-20)*displayedDose/100f;
            float pulse=(!WearingCloak && Radiation>=60) ? .18f*Mathf.Sin(Time.unscaledTime*4) : 0;
            for(int side=-1;side<=1;side+=2)
            {
                float start=center+(side<0?-half:20);
                ui.Fill(start,y-1,half-20,6,Fade(Ink,.72f));
                ui.Fill(start,y+1,half-20,2,Fade(Ivory,.32f));
                for(int i=1;i<=25;i++)
                {
                    float tick=center+side*(20+(half-20)*i/25f);
                    bool major=i%5==0;
                    ui.Fill(tick,y-(major?7:4),1,major?5:2,Fade(Ivory,major?.79f:.42f));
                }
                if(run<=0) continue;
                float from=center+(side<0?-20-run:20);
                ui.Fill(from,y-3,run,10,Fade(accent,.11f));
                ui.Fill(from,y,run,4,Fade(accent,.91f+pulse*.5f));
                float tip=center+side*(run+20);
                ui.Art("Halo",tip-18,y-16,36,36,Fade(accent,.46f+pulse));
                ui.Fill(tip-1,y-2,2,8,Ivory);
            }
            ui.Art("Hazard",center-15,y-13,30,30,accent);
            string dose=Mathf.RoundToInt(Radiation)+"%";
            ui.Center(dose,center-44,y+19,88,23,17,Ink,ui.Mono);
            ui.Center(dose,center-44,y+18,88,23,17,Ivory,ui.Mono);

        }

        static string Illustration(string item)
        {
            switch(item)
            {
                case "Фонарик": return "Flashlight";
                case "Стремянка": return "Stepladder";
                case "Батарейка": return "Battery";
                case "Ключ КПП": return "Key";
                case Cloak: return "Cloak";
                default: return null;
            }
        }
        void ChargeBar(float x,float y,float w,float h)
        {
            float segment=(w-6)/ChargeSegments;
            for(int i=0;i<ChargeSegments;i++)
            {
                float left=x+i*(segment+3);
                float fill=Mathf.Clamp01(Charge/BatteryCharge-i);
                ui.Fill(left,y,segment,h,Fade(Charge<=0?Alarm:Ivory,.32f));
                ui.Fill(left,y,segment*fill,h,Charge<BatteryCharge*.4f?Alarm:Gold);
            }
        }

        void Slot(float x,float y,float size,int i,bool large)
        {
            string item=Slots[i];
            var area=ui.Area(x,y,size,size);
            bool selected=large ? i==inspected : i==Selected;
            bool hover=large && area.Contains(Event.current.mousePosition);
            ui.Fill(x,y,size,size,Fade(Ink,large?.86f:.67f));
            ui.Fill(x,y,size,size,Fade(selected?Gold:Ivory,selected?.14f:hover?.11f:.025f));
            ui.Frame(x,y,size,size,selected?Gold:Fade(Ivory,hover?.65f:.25f));
            if(item!=null)
            {
                GearArt(item,x+size*.08f,y+size*.04f,size*.87f,size*.87f,Color.white);
                if(item=="Фонарик") ChargeBar(x+9,y+size-10,size-18,3);
            }
            else
            {
                ui.Fill(x+size/2-5,y+size/2,11,1,Fade(Muted,.5f));
                ui.Fill(x+size/2,y+size/2-5,1,11,Fade(Muted,.5f));
            }
            if(selected) ui.Fill(x,y+size-3,size,3,Gold);
            ui.Text((i+1).ToString(),x+6,y+2,20,19,14,selected?Gold:Ivory,ui.Mono);
            if(large && i==Selected && item!=null) ui.Fill(x+size-12,y+7,5,5,Gold);
            if(large && GUI.Button(area,GUIContent.none,GUIStyle.none)) inspected=i;
        }
        void Records(float x,float y)
        {
            ui.Art("Notebook",x,y,25,25,Ivory);
            ui.Text(Books+"/9",x+33,y-1,64,26,18,Ivory,ui.Mono);
            ui.Fill(x+85,y+4,1,17,Fade(Ivory,.35f));
            ui.Art("Paper",x+101,y,25,25,Ivory);
            ui.Text(Pages+"/18",x+134,y-1,70,26,18,Ivory,ui.Mono);
            if(HasKey) ui.Art("Key",x+199,y-6,37,37,Ivory);
        }
        void DrawHud()
        {
            float w=ui.Width,h=ui.Height,c=w/2;
            ui.Art("FadeTop",0,0,w,172,Fade(Ink,.94f));
            ui.Art("FadeBottom",0,h-156,w,156,Fade(Ink,.84f));
            Records(32,27);
            if(fpsLabel!=null) ui.Text(fpsLabel,32,58,140,24,16,Ivory,ui.Mono);
            Gauge(c,35,Mathf.Min(440,w*.266f));
            if(HasCloak)
            {
                ui.Art("Shield",w-209,24,28,30,WearingCloak?Safe:Muted);
                ui.Text(WearingCloak?"ПЛАЩ НАДЕТ":"ПЛАЩ СНЯТ",w-171,24,114,30,16,WearingCloak?Safe:Ivory,ui.Bold);
                ui.Key("C",w-51,28);
            }
            if(!repairing) DrawCall(c,h);
            if(repairing) DrawRepair(c,h*.47f);
            else if(!Busy)
            {
                ui.Art("Reticle",c-16,h/2-16,32,32,Fade(Ink,.75f));
                ui.Art("Reticle",c-11,h/2-11,22,22,focus || canKey?Gold:Ivory);
            }
            if(!string.IsNullOrEmpty(actionHint) || cabinet)
            {
                ui.Art("Ribbon",c-294,h*.56f,588,36,Fade(Ink,.87f));
                ui.Center(actionHint??(session.Occupied(cabinet.Id)?"Шкаф занят":"H   Спрятаться в шкафу"),c-270,h*.56f,540,36,18,Gold,ui.Bold);
                if(holding && !awaitingHold || Leaning && !awaitingPush)
                {
                    ui.Fill(c-126,h*.56f+36,252,4,Ink);
                    ui.Fill(c-126,h*.56f+36,252*(Leaning?PoseTime:1-PoseTime),4,!Leaning && PoseTime>.72f?Alarm:Gold);
                }
            }
            if(cutting && session.Cutting==session.Self)
            {
                ui.Fill(c-140,h*.56f+38,280,5,Ink);
                ui.Fill(c-140,h*.56f+38,280*Mathf.Clamp01(session.CutSeconds/LocalSession.CutTime),5,Gold);
            }
            else if(focus || canKey)
            {
                float y=h*.62f;
                ui.Fill(c-157,y,314,46,Fade(Ink,.87f));
                ui.Key("E",c-142,y+12);
                ui.Text(canKey?"Удерживай, чтобы взять ключ":focus.Prompt,c-105,y,255,46,16,Ivory);
                ui.Fill(c-157,y+45,314*(canKey?KeyProgress/5:1),canKey?3:1,Gold);
            }
            if(Time.time<NoticeUntil)
            {
                float y=h-190;
                ui.Art("Ribbon",c-288,y,576,38,Fade(Ink,.9f*Mathf.Clamp01((NoticeUntil-Time.time)*3)));
                ui.Center(Notice,c-270,y,540,37,18,Fade(Ivory,Mathf.Clamp01((NoticeUntil-Time.time)*3)));
            }
            if(voice && session.HasPhone && (voice.Receiving || Mobile(Equipped) || Hidden || motion==StudentPose.UnderDesk))
            {
                string radio=!session.RadioOn?"Рация выключена   /   N   Включить":voice.Sending?"РАЦИЯ   •   ПЕРЕДАЧА":voice.Receiving?"РАЦИЯ   •   ПРИЁМ   /   N   Выкл.":
                    Hidden || motion==StudentPose.UnderDesk?"Рация включена   /   N   Выключить":
                    session.RadioPartner(session.Self)<0?"Нет связи   /   N   Выключить рацию":
                    !voice.Active?"Микрофон выкл.   /   N   Выключить рацию":"B   Передача    /    N   Выключить рацию";
                ui.Center(radio,c-232,h-161,464,28,17,voice.Receiving || voice.Sending?Safe:Ivory,ui.Bold);
            }
            if(Equipped!=null && !Busy && !session.Ladder.Carrying)
            {
                string hint=Equipped=="Фонарик" ? (Charge<=0?"  /  R   БАТАРЕЙКА":Torch.enabled?"  /  F   ВЫКЛ.":"  /  F   ВКЛ.") :
                    Equipped=="Стремянка"?"  /  E   УСТАНОВИТЬ":Mobile(Equipped)?(session.CallDelay>0?"   /   "+session.CallTime:"   Q  СБРОСИТЬ    T  ЗВОНОК"):Equipped==Pad?"   T  КАМЕРЫ":"   Q  СБРОСИТЬ";
                ui.Center(Equipped.ToUpperInvariant()+hint,c-210,h-128,420,26,16,Ivory,ui.Bold);
            }
            for(int i=0;i<Slots.Length;i++) Slot(c-151+i*78,h-96,68,i,false);
            if(!Busy && !session.Ladder.Carrying)
            {
                ui.Key("TAB",31,h-58,44);
                ui.Text("ИНВЕНТАРЬ",86,h-62,124,29,17,Ivory,ui.Bold);
            }
            ui.Art("Mic",w-103,h-60,25,26,voice.Active?Safe:Ivory);
            ui.Key("V",w-65,h-58);
            if(voice.enabled && !string.IsNullOrEmpty(voice.Status))
            {
                ui.Text(voice.Status,w-406,h-62,294,29,17,Ivory,ui.Body,TextAnchor.MiddleRight);
                if(voice.Active) ui.Fill(w-216,h-29,170*voice.Level,3,Safe);
            }
        }

        void Header(float x,float y,string title,string key)
        {
            ui.Fill(x,y,962,584,Fade(Ink,.97f));
            ui.Art("Grain",x,y,962,584,Fade(Ivory,.068f));
            ui.Frame(x,y,962,584,Fade(Muted,.3f));
            ui.Fill(x,y,962,5,Fade(Ivory,.12f));
            ui.Fill(x,y,93,5,Gold);
            ui.Fill(x+24,y+131,435,428,Fade(Ivory,.024f));
            ui.Text(title,x+34,y+19,400,60,44,Ivory,ui.Bold);
            ui.Text("ПОСЛЕДНЯЯ ЛЕКЦИЯ",x+36,y+77,380,21,15,Gold,ui.Mono);
            if(!inventory && ui.Button("В ГЛАВНОЕ МЕНЮ",x+556,y+36,212,40)) ReturnToTitle();
            if(!Won)
            {
                if(ui.Button(key+"    ЗАКРЫТЬ",x+784,y+36,144,40)) Lock(true);
            }
            ui.Fill(x+35,y+116,892,1,Fade(Ivory,.22f));
        }

        void DrawPack(float x,float y)
        {
            Header(x,y,"ИНВЕНТАРЬ","TAB");
            float left=x+36, right=x+504;
            ui.Text("БЫСТРЫЙ ДОСТУП",left,y+139,300,25,17,Muted,ui.Bold);
            for(int i=0;i<Slots.Length;i++) Slot(left+i*108,y+179,98,i,true);
            ui.Text("ЭКИПИРОВКА",left,y+303,300,25,17,Muted,ui.Bold);
            float row=y+343;
            var rect=ui.Area(left,row,422,83);
            bool hover=rect.Contains(Event.current.mousePosition);
            bool current=inspected==Slots.Length;
            var status=WearingCloak?Safe:Gold;
            ui.Fill(left,row,422,83,Fade(status,current?.09f:hover?.06f:.02f));
            ui.Frame(left,row,422,83,current?status:Fade(Ivory,hover?.7f:.24f));
            ui.Art("Cloak",left+3,row+3,77,77,HasCloak?Color.white:Fade(Muted,.38f));
            ui.Text(Cloak,left+93,row+10,256,32,23,Ivory,ui.Bold);
            ui.Text(WearingCloak?"НАДЕТ":HasCloak?"СНЯТ":"НЕ НАЙДЕН",left+94,row+43,258,23,14,HasCloak?status:Muted,ui.Mono);
            ui.Key("C",left+375,row+30);
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none)) inspected=Slots.Length;
            ui.Fill(left,y+457,422,1,Fade(Ivory,.22f));
            ui.Text("СОБРАНО",left,y+479,300,25,17,Muted,ui.Bold);
            Records(left,y+515);
            ui.Fill(x+480,y+143,1,405,Fade(Ivory,.17f));

            var item=InspectedItem;
            ui.Fill(right,y+142,421,218,Fade(Ink,.74f));
            ui.Art("Grid",right,y+142,421,218,Fade(Muted,.21f));
            ui.Art("Halo",right,y+142,421,218,Fade(item==Cloak?Safe:Gold,.17f));
            ui.Text(inspected==Slots.Length?"СИЗ":"0"+(inspected+1),right+16,y+153,80,22,15,Muted,ui.Mono);
            if(item!=null) GearArt(item,right+96,y+135,229,229,Color.white);
            else ui.Art("Empty",right+160,y+200,100,100,Fade(Muted,.42f));
            ui.Text(item??"Свободный слот",right,y+370,420,39,29,Ivory,ui.Bold);
            string info;
            switch(item)
            {
                case First: case Second: info="B   Удерживай для связи со вторым телефоном.\nQ   Оставить как приманку. T   Позвонить.\n"+(session.CallDelay>0?"До звонка   "+session.CallTime:"Повторный звонок через 3 минуты."); break;
                case Cutters: info="Зажми E на калитке у генераторов.\nСрезание замка занимает 4 секунды."; break;
                case Pad: info=session.Linked?"T   Смотреть камеры. 1–3   Сменить канал.":"T   Соедини узлы. Не двигайся 30 секунд.\nВыход прервёт подключение."; break;
                case Cloak:
                    info=HasCloak ? "Доза не растёт, пока плащ надет.\nНе изнашивается. Накопленную дозу не снимает." :
                        "Ищи под навесом справа от главного входа.\nПлащ останавливает накопление радиации.";
                    break;
                case "Фонарик":
                    info="F   Включить или выключить свет в руке.\nR   Заменить батарейку (+1 деление).";
                    ChargeBar(right+257,y+388,163,6);
                    break;
                case "Батарейка": info="R   Установить в фонарь.\nПри полном заряде остаётся в инвентаре."; break;
                case "Стремянка": info="E   Поставить у жёлтой метки за корпусом Б.\nПробел у окна — подняться или спуститься."; break;
                case "Ключ КПП": info="Открывает выход с территории.\nСначала собери 9 тетрадей и 18 страниц."; break;
                default: info="Наведи прицел на предмет и нажми E.\nНаходка займёт первое свободное место."; break;
            }
            ui.Text(info,right,y+410,424,70,16,Muted);
            if(item!=null && (item!=Cloak || HasCloak))
            {
                var action=item==Cloak ? (WearingCloak?"СНЯТЬ ПЛАЩ":"НАДЕТЬ ПЛАЩ") :
                    inspected==Selected?"УБРАТЬ ИЗ РУК":"ВЗЯТЬ В РУКИ";
                if(ui.Button("E     "+action,right,y+497,238,50,true)) UseInspected();
                if(ui.Button("Q    СБРОСИТЬ",right+247,y+497,174,50)) Discard(inspected);
            }
            else ui.Text("1–4   Выбор слота",right,y+500,410,40,17,Ivory,ui.Mono);
        }

        static readonly string[] Controls={"WASD","SHIFT","CTRL","SPACE","E","1–4","TAB","C","F  /  R","Q","T  G  V"};
        static readonly string[] Functions={"Движение","Тихий шаг","Присесть  /  подсадить у окна","Прыжок  /  перелезть  /  контакт","Действие  /  поставить лестницу",
            "Взять или убрать предмет","Инвентарь","Надеть или снять плащ","Фонарь  /  батарейка","Сбросить предмет","Связь  /  шум  /  микрофон"};

        void DrawPause(float x,float y)
        {
            Header(x,y,Won?"ВЫ ВЫБРАЛИСЬ":"ПАУЗА","ESC");
            if(Won)
            {
                ui.Center("Все записи вынесены с территории.",x,y+200,962,72,29,Ivory);
                Records(x+360,y+300);
                if(ui.Button("ВЫЙТИ ИЗ ИГРЫ",x+330,y+430,302,50,true)) Application.Quit();
                return;
            }
            float left=x+36,right=x+506;
            if(ui.Button("УПРАВЛЕНИЕ",left,y+135,193,35,!options)) options=false;
            if(ui.Button("НАСТРОЙКИ",left+202,y+135,207,35,options)) options=true;
            if(options) DrawOptions(left,y+196);
            else for(int i=0;i<Controls.Length;i++)
            {
                float line=y+182+i*32;
                ui.Text(Controls[i],left,line,104,28,16,Ivory,ui.Mono);
                ui.Text(Functions[i],left+108,line,334,28,18,Muted);
            }
            ui.Fill(x+480,y+143,1,405,Fade(Ivory,.17f));
            ui.Text("ЛОКАЛЬНАЯ ИГРА",right,y+140,390,26,17,Gold,ui.Bold);
            ui.Text("H   Спрятаться в шкафу     /     E   Выйти",right,y+397,422,24,17,Ivory);
            ui.Text("Микрофон включён по умолчанию. NPC слышат речь.",right,y+429,430,25,16,Muted);
            ui.Text("ПКМ   Удерживать закрытую дверь до 4 секунд",right,y+460,430,25,16,Ivory);
            ui.Text(session.Status,right,y+178,420,28,17,Muted);
            if(!session.Active)
            {
                ui.Text("Адрес хоста",right,y+224,410,27,17,Muted);
                ui.Fill(right,y+256,420,47,Ink);
                ui.Frame(right,y+256,420,47,Fade(Muted,.48f));
                address=GUI.TextField(ui.Area(right+14,y+256,391,47),address,128,ui.Input);
                if(ui.Button("СОЗДАТЬ ИГРУ",right,y+320,204,44)) session.Host();
                if(ui.Button("ПОДКЛЮЧИТЬСЯ",right+216,y+320,204,44)) session.Join(address);
            }
            else
            {
                if(session.InRoom && networks!=null)
                {
                    string code=session.Hosting?session.Code(networks[network]):session.JoinedCode;
                    ui.Text(code,right,y+222,218,49,26,Ivory,ui.Mono);
                    if(ui.Button(Time.unscaledTime<copiedUntil?"ГОТОВО":"КОПИРОВАТЬ КОД",right+220,y+224,200,43))
                    { GUIUtility.systemCopyBuffer=code; copiedUntil=Time.unscaledTime+1.6f; }
                }
                if(ui.Button("ОТКЛЮЧИТЬСЯ",right,y+306,420,44)) session.Stop();
            }
            if(ui.Button("ПРОДОЛЖИТЬ",right,y+496,420,50,true)) Lock(true);
        }
    }
}
