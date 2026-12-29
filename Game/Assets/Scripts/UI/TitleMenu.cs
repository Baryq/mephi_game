using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        enum Page { Home, Solo, Network, Lobby, Settings, Loading }
        Page page;
        Camera titleCamera;
        List<string> networks;
        int network;
        string invite="";
        float copiedUntil;
        Texture2D shade;
        static readonly Color SignalRed=new Color32(244,81,69,255);
        static bool DirectStart()
        {
            foreach(var arg in Environment.GetCommandLineArgs())
                if(arg=="--visit" || arg=="--roll-call" || arg=="--fps-test" || arg=="--actions-check" ||
                   arg=="--devices-check" || arg.EndsWith("-preview",StringComparison.Ordinal)) return true;
            return false;
        }
        void OpenTitle()
        {
            Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
            titleCamera=new GameObject("Title").AddComponent<Camera>();
            titleCamera.clearFlags=CameraClearFlags.SolidColor;
            titleCamera.backgroundColor=Ink; titleCamera.cullingMask=0;
            titleCamera.gameObject.AddComponent<AudioListener>();
            menuMusic=titleCamera.gameObject.AddComponent<AudioSource>();
            menuMusic.playOnAwake=false;
            menuMusic.spatialBlend=0;
            menuMusic.loop=true;
            menuMusic.volume=musicVolume;
            menuMusic.clip=Resources.Load<AudioClip>("MenuMusic");
            if(menuMusic.clip) menuMusic.Play();
            shade=new Texture2D(256,128,TextureFormat.RGBA32,false);
            shade.wrapMode=TextureWrapMode.Clamp;
            for(int y=0;y<128;y++) for(int x=0;x<256;x++)
            {
                float u=x/255f,v=y/127f;
                float light=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.68f,u));
                float a=1-.98f*light*(1-.79f*Mathf.Pow(Mathf.Abs(v-.56f)*1.78f,2));
                shade.SetPixel(x,y,new Color(.022f,.028f,.039f,Mathf.Clamp01(a+.11f*u*u)));
            }
            shade.Apply(false,true);
            StartTitleCheck();
        }
        void ReturnToTitle()
        {
            if(returning) return;
            returning=true;
            PlayerPrefs.Save();
            if(voice) voice.enabled=false;
            session.Stop();
            SceneManager.sceneLoaded+=RestoreMenu;
            SceneManager.LoadSceneAsync(0);
        }
        bool returning;
        static void RestoreMenu(Scene scene,LoadSceneMode mode)
        {
            SceneManager.sceneLoaded-=RestoreMenu;
            StartGame();
        }
        void Back()
        {
            GUI.FocusControl(null);
            if(page==Page.Lobby || session.Active) { session.Stop(); page=Page.Network; }
            else { PlayerPrefs.Save(); page=Page.Home; }
        }
        void TitleInput()
        {
            if(page==Page.Loading)
            {
                if(session.Hosting) session.LaunchRoom(); else BeginMatch();
                return;
            }
            if(session.InRoom) page=Page.Lobby;
            else if(page==Page.Lobby) page=Page.Network;
            if(Input.GetKeyDown(KeyCode.Escape)) Back();
            UpdateStudio();
            if(page==Page.Network && !session.Active && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
                session.JoinRoom(invite);
        }
        bool MenuItem(string index,string label,float x,float y,bool highlight=false)
        {
            var r=ui.Area(x,y,443,55);
            bool hover=r.Contains(Event.current.mousePosition);
            bool lit=highlight || hover;
            var text=lit?Ink:Ivory;
            ui.Fill(x,y,443,55,lit?(hover?Color.white:Ivory):Fade(Gold,.085f));
            ui.Fill(x,y,4,55,lit?SignalRed:Fade(Gold,.25f));
            ui.Center(index,x+9,y,56,55,16,lit?Ink:Muted,ui.Mono);
            ui.Text(label,x+75,y,324,55,21,text,ui.Bold);
            ui.Center(">",x+393,y,40,55,21,text,ui.Mono);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void DrawTitle()
        {
            if(!titleCamera) return;
            if(ui==null) ui=new Instruments();
            ui.Layout();
            float w=ui.Width,h=ui.Height,y=(h-810)*.5f,x=w*.083f;
            float time=Time.unscaledTime;
            float width=Mathf.Max(w*1.14f,h*1.96f);
            ui.Art("Title",w*.686f-width*.5f+Mathf.Sin(time*.1f)*7,h*.52f-width*.28125f,width,width*.5625f,Color.white);
            GUI.DrawTexture(ui.Area(0,0,w,h),shade);
            ui.Art("Grain",0,0,w,h,Fade(Ivory,.09f));
            for(int i=1;i<=116;i++)
            {
                float px=Mathf.Repeat(i*371.31f+time*(4+i%11),w);
                float py=Mathf.Repeat(i*131.24f+time*(12+i%27),h);
                ui.Fill(px,py,1+i%3,1+i%3,Fade(Ivory,.31f*Mathf.InverseLerp(.29f,.72f,px/w)));
            }
            ui.Fill(x,y+72,35,3,SignalRed);
            ui.Text("МИФИ    /    МОСКВА",x+50,y+57,360,32,16,Gold,ui.Mono);
            ui.Fill(w-x-165,y+68,9,9,Fade(SignalRed,.7f+.3f*Mathf.Sin(3*time)));
            ui.Text("КАМЕРА   01",w-x-145,y+57,145,32,16,Gold,ui.Mono,TextAnchor.MiddleRight);
            ui.Fill(x,y+731,w-2*x,1,Fade(Gold,.29f));
            ui.Text(page==Page.Home?"ПОСЛЕДНЯЯ ЛЕКЦИЯ":"ESC    /    НАЗАД",x,y+741,400,34,15,Muted,ui.Mono);
            ui.Text("ГЛАВНЫЙ КОРПУС    /    ПЛОЩАДЬ",w-x-410,y+741,410,34,15,Gold,ui.Mono,TextAnchor.MiddleRight);
            if(page==Page.Home)
            {
                ui.Text("ПОСЛЕДНЯЯ",x-5,y+155,671,106,82,Ivory,ui.Bold);
                ui.Text("ЛЕКЦИЯ",x-6,y+232,570,118,98,Ivory,ui.Bold);
                ui.Fill(x+413,y+319,13,13,SignalRed);
                if(MenuItem("01","ОДИНОЧНАЯ ИГРА",x,y+397,true)) page=Page.Solo;
                if(MenuItem("02","СЕТЕВАЯ ИГРА",x,y+464)) { page=Page.Network; networks=null; }
                if(MenuItem("03","НАСТРОЙКИ",x,y+531)) page=Page.Settings;
                if(MenuItem("04","ВЫХОД",x,y+598)) Application.Quit();
                return;
            }
            if(page==Page.Lobby || page==Page.Solo) DrawPicker(w-x-454,y+116);
            string title=page==Page.Solo?"ОДИНОЧНАЯ ИГРА":page==Page.Settings?"НАСТРОЙКИ":page==Page.Lobby?"ЛОББИ":page==Page.Network?"СЕТЕВАЯ ИГРА":"ЗАГРУЗКА";
            ui.Text(title,x-3,y+125,620,85,54,Ivory,ui.Bold);
            if(page==Page.Loading) { ui.Text("Вход в кампус…",x,y+253,437,40,22,Gold); return; }
            if(page==Page.Solo)
            {
                ui.Text("Выберите персонажа и войдите в кампус.",x,y+223,462,44,21,Gold);
                if(MenuItem("01","НАЧАТЬ ИГРУ",x,y+524,true)) page=Page.Loading;
            }
            else if(page==Page.Settings) DrawOptions(x,y+238);
            else if(page==Page.Network)
            {
                if(networks==null) { networks=LocalSession.Interfaces(); network=0; }
                ui.Text("Локальная сеть или общий VPN   /   до 6 игроков",x,y+213,538,34,19,Gold);
                if(!session.Active)
                {
                    if(MenuItem("01","СОЗДАТЬ ИГРУ",x,y+275,true)) session.CreateRoom();
                    ui.Text("КОД ЛОББИ",x,y+365,390,32,16,Muted,ui.Mono);
                    ui.Fill(x,y+409,443,54,Fade(Ink,.89f));
                    ui.Frame(x,y+409,443,54,Fade(Gold,.51f));
                    GUI.SetNextControlName("invite");
                    invite=GUI.TextField(ui.Area(x+16,y+411,406,50),invite,24,ui.Input);
                    if(invite.Length==0 && GUI.GetNameOfFocusedControl()!="invite")
                        ui.Text("XXXXX-XXXXX",x+16,y+411,390,50,21,Muted,ui.Mono);
                    if(MenuItem("02","ПРИСОЕДИНИТЬСЯ",x,y+481)) session.JoinRoom(invite);
                }
                ui.Text(session.Status=="одиночная игра"?"":session.Status,x,y+551,555,42,18,Gold);
            }
            else if(session.InRoom)
            {
                bool host=session.Hosting;
                string code=host?session.Code(networks[network]):session.JoinedCode;
                ui.Text((host?"ВЫ ХОСТ":"ВЫ В ЛОББИ")+"     /     ИГРОКИ   "+session.Occupants+" ИЗ 6",x,y+218,500,40,17,Safe,ui.Mono);
                ui.Text("КОД ПРИГЛАШЕНИЯ",x,y+285,380,30,16,Muted,ui.Mono);
                ui.Text(code,x,y+317,320,63,38,Ivory,ui.Mono);
                if(ui.Button(time<copiedUntil?"ГОТОВО":"КОПИРОВАТЬ",x+297,y+325,146,46))
                { GUIUtility.systemCopyBuffer=code; copiedUntil=time+1.6f; }
                for(int i=0;i<6;i++) ui.Fill(x+i*75,y+266,68,3,i<session.Occupants?Safe:Fade(Gold,.25f));
                if(host)
                {
                    if(ui.Button(LocalSession.Adapter(networks[network])+"    "+networks[network]+(networks.Count>1?"      >":""),x,y+401,443,46))
                    { network=(network+1)%networks.Count; copiedUntil=0; }
                    ui.Text(networks[network]=="127.0.0.1"?"Доступен только этот компьютер":networks.Count>1?"Выберите адрес LAN или VPN и передайте код.":"Передайте код друзьям в той же сети.",x,y+452,535,42,18,Gold);
                    if(MenuItem("01","НАЧАТЬ ИГРУ",x,y+524,true)) page=Page.Loading;
                }
                else ui.Text("Ожидание запуска игры хостом…",x,y+409,520,50,21,Gold);
            }
            if(ui.Button(page==Page.Lobby?"ПОКИНУТЬ ЛОББИ":session.Active?"ОТМЕНИТЬ":"НАЗАД",x,y+628,443,50)) Back();
        }
    }
}
