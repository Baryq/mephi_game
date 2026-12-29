using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        bool tabletOpen,submitted;
        float connected,padMotion;
        void LateUpdate()
        {
            // Reuse the last CCTV image between updates. The player camera
            // still renders every frame, including while raising the tablet.
            if(monitor)
            {
                double now=Time.unscaledTimeAsDouble;
                bool refresh=now>=nextFeedFrame || !signal.IsCreated();
                monitor.enabled=refresh;
                if(refresh) nextFeedFrame=now+1.0/24;
            }
            if(!held || Equipped!=Pad) { padMotion=0; return; }
            padMotion=Mathf.MoveTowards(padMotion,tabletOpen?1:0,Time.deltaTime/(tabletOpen?.66f:.38f));
            held.MovePad(padMotion);
        }
        int column,row,relay,channel;
        Camera monitor;
        double nextFeedFrame;
        RenderTexture signal;
        Vector3 terminal;
        static readonly string[] circuit={"..1#.3.",".#.#.#.","S...b.#","##a##.E","..2.###"};
        static readonly string[] channels={"ГЛАВНЫЙ КОРПУС","КОРПУС А","ПЛОЩАДЬ"};
        static readonly Vector3[] mounts={new Vector3(18,2.7f,69),new Vector3(99,CampusLayout.StoreyHeight+2.65f,30),new Vector3(0,3.8f,85)};
        void CloseTablet()
        {
            tabletOpen=false;
            if(monitor) { monitor.enabled=false; monitor.targetTexture=null; Destroy(monitor.gameObject); }
            if(signal) { signal.Release(); Destroy(signal); }
            monitor=null; signal=null;
            Visibility.enabled=true;
        }
        void ShowFeed(int i)
        {
            if(!monitor)
            {
                // The second viewpoint can see behind walls covering the main camera.
                Visibility.enabled=false;
                monitor=new GameObject("Камера наблюдения").AddComponent<Camera>();
                monitor.CopyFrom(View);
                monitor.enabled=false;
                monitor.cullingMask &= ~(1<<2);
                monitor.fieldOfView=78;
                signal=new RenderTexture(960,540,24);
                monitor.targetTexture=signal;
                monitor.aspect=16f/9;
            }
            channel=i;
            monitor.transform.SetPositionAndRotation(mounts[i],Quaternion.Euler(12,i==0?90:0,0));
            nextFeedFrame=0;
        }
        void BeginTablet()
        {
            terminal=Player.position;
            tabletOpen=true; submitted=false; connected=0; row=2; column=relay=0;
            focus=null; KeyProgress=0;
            if(session.Linked) ShowFeed(channel);
        }
        void StepSignal(int dx,int dy)
        {
            int x=column+dx,y=row+dy;
            if(y<0 || y>=circuit.Length || x<0 || x>=7 || relay==4) return;
            char tile=circuit[y][x];
            if(tile=='#' || tile=='a' && relay<1 || tile=='b' && relay<2 || tile=='E' && relay<3) return;
            if(tile=='1'+relay || tile=='E') relay++;
            column=x; row=y;
        }
        void Connect(float dt)
        {
            connected=Mathf.Min(30,connected+dt);
            if(relay==4 && connected>=30 && !submitted) { submitted=true; session.ConnectPad(); }
            if(session.Linked) ShowFeed(channel);
        }
        bool TabletInput()
        {
            if(!tabletOpen)
            {
                if(Equipped!=Pad || Busy || session.Ladder.Carrying || session.Ladder.Waiting ||
                    !controller.isGrounded || !Input.GetKeyDown(KeyCode.T)) return false;
                BeginTablet(); return true;
            }
            if(Input.GetKeyDown(KeyCode.T) || (Player.position-terminal).sqrMagnitude>.04f)
            { CloseTablet(); return true; }
            if(Input.GetKeyDown(KeyCode.Q)) { CloseTablet(); Discard(Selected); return true; }
            if(padMotion<1) return true;
            if(monitor)
            {
                for(int i=0;i<3;i++) if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) ShowFeed(i);
                return true;
            }
            bool Hit(KeyCode key,KeyCode arrow)=>Input.GetKeyDown(key)||Input.GetKeyDown(arrow);
            if(Hit(KeyCode.W,KeyCode.UpArrow)) StepSignal(0,-1);
            if(Hit(KeyCode.S,KeyCode.DownArrow)) StepSignal(0,1);
            if(Hit(KeyCode.A,KeyCode.LeftArrow)) StepSignal(-1,0);
            if(Hit(KeyCode.D,KeyCode.RightArrow)) StepSignal(1,0);
            Connect(Time.deltaTime);
            return true;
        }
        void GearArt(string item,float x,float y,float w,float h,Color color)
        {
            if(item==Cutters)
            {
                var previous=GUI.matrix;
                foreach(int s in new[]{-1,1})
                {
                    GUI.matrix=previous;
                    GUIUtility.RotateAroundPivot(15*s,ui.Area(x+w*.5f,y+h*.35f,0,0).center);
                    ui.Fill(x+w*.46f,y+h*.09f,w*.08f,h*.77f,Ivory);
                    ui.Fill(x+w*.448f,y+h*.57f,w*.104f,h*.33f,new Color(1,.32f,.06f));
                }
                GUI.matrix=previous;
                ui.Fill(x+w*.38f,y+h*.29f,w*.24f,h*.12f,Muted);
                ui.Fill(x+w*.47f,y+h*.32f,w*.06f,h*.06f,Ink);
                return;
            }
            if(!Mobile(item) && item!=Pad) { ui.Art(Illustration(item),x,y,w,h,color); return; }
            var tint=item==First?Gold:Safe;
            bool pad=item==Pad;
            float a=w*(pad?.92f:.47f),b=h*(pad?.65f:.84f);
            x+=(w-a)/2; y+=(h-b)/2;
            ui.Fill(x,y,a,b,Ink); ui.Frame(x,y,a,b,Muted);
            ui.Fill(x+3,y+4,a-6,b-8,Fade(tint,.16f));
            ui.Fill(x+a*.35f,y+b*.13f,a*.3f,2,tint);
            if(pad) for(int i=0;i<4;i++) ui.Fill(x+a*(.09f+i%2*.43f),y+b*(.24f+i/2*.32f),a*.39f,b*.27f,Fade(tint,.62f));
            else ui.Center(item==First?"01":"02",x,y,a,b,h*.26f,tint,ui.Mono);
        }
        void DrawTablet()
        {
            float x=ui.Width/2-480,y=ui.Height/2-270;
            ui.Fill(0,0,ui.Width,ui.Height,Fade(Ink,.92f*Mathf.InverseLerp(.75f,1,padMotion)));
            ui.Fill(x-18,y-68,996,672,Ink);
            ui.Frame(x-18,y-68,996,672,Fade(Safe,.42f));
            ui.Text(monitor?"КАМЕРА  0"+(channel+1)+"    /    "+channels[channel]:"КОНТУР  03    /    ВИДЕОНАБЛЮДЕНИЕ",x,y-56,710,38,22,Safe,ui.Bold);
            ui.Center("T  /  ESC    ВЫХОД",x+750,y-56,210,38,17,Muted,ui.Mono);
            if(monitor)
            {
                GUI.DrawTexture(ui.Area(x,y,960,540),signal);
                for(int j=0;j<540;j+=5) ui.Fill(x,y+j,960,1,Fade(Ink,.16f));
                ui.Fill(x+20,y+20,91,32,Fade(Ink,.82f));
                ui.Center("LIVE",x+20,y+20,91,32,18,Safe,ui.Mono);
                for(int i=0;i<3;i++) ui.Center((i+1)+"    "+channels[i],x+i*320,y+549,320,40,17,i==channel?Safe:Muted,ui.Bold);
                return;
            }
            ui.Frame(x,y,960,540,Fade(Safe,.22f));
            for(int j=0;j<5;j++) for(int i=0;i<7;i++)
            {
                float u=x+50+i*86,v=y+67+j*87;
                char t=circuit[j][i];
                if(t=='#') { ui.Fill(u+28,v+28,4,4,Muted); continue; }
                bool locked=t=='a' && relay<1 || t=='b' && relay<2 || t=='E' && relay<3;
                bool here=column==i && row==j;
                Color tone=locked?Alarm:here?Gold:t>='1' && t<='3' && relay<t-'0'?Ivory:Safe;
                if(i<6 && circuit[j][i+1]!='#') ui.Fill(u+60,v+29,26,2,Fade(Safe,.5f));
                if(j<4 && circuit[j+1][i]!='#') ui.Fill(u+29,v+60,2,27,Fade(Safe,.5f));
                ui.Fill(u,v,60,60,Fade(tone,here?.9f:.09f));
                ui.Frame(u,v,60,60,Fade(tone,t=='.'&&!here?.4f:1));
                ui.Center(t=='.'?"+":t=='E'?"OUT":t=='S'?"IN":locked?"×":t=='a'||t=='b'?"=":t.ToString(),u,v,60,60,23,here?Ink:tone,ui.Mono);
            }
            ui.Fill(x+660,y+50,1,440,Fade(Muted,.3f));
            ui.Text("СВЯЗЬ",x+706,y+64,204,30,17,Muted,ui.Mono);
            ui.Text(Mathf.CeilToInt(30-connected).ToString("00")+" с",x+704,y+102,220,70,53,Gold,ui.Bold);
            ui.Fill(x+706,y+190,210,4,Fade(Safe,.2f));
            ui.Fill(x+706,y+190,210*connected/30,4,Safe);
            ui.Text("РЕЛЕ   "+Mathf.Min(relay,3)+" / 3",x+706,y+244,228,34,22,Safe,ui.Bold);
            ui.Text(relay==4?"Сигнал принят.\nДождись связи.":relay==3?"Веди сигнал\nк выходу OUT.":"Соедини по порядку\n1   /   2   /   3\nи выйди на OUT.",x+706,y+290,240,106,19,Ivory);
            ui.Text("WASD    /    СТРЕЛКИ",x+706,y+438,239,36,16,Gold,ui.Mono);
            ui.Center("Красные узлы откроются после включения реле. Выход прервёт подключение.",x,y+548,960,40,18,Muted);
        }
    }
}
