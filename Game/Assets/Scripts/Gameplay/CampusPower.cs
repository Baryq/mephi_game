using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        public static bool InBuildingB(Vector3 p) =>
            p.x>=CampusLayout.WingEdge && p.x<=110 && p.z>=0 && p.z<=94 && p.y<14;
    }

    public sealed partial class CampusGame
    {
        bool repairing;
        WorldAction generator;
        internal int PowerCycle { get; private set; }
        internal string PowerSnapshot => "W|"+PowerCycle+"|"+(Power?1:0);
        float remaining, feedback, sector;
        int contacts;
        bool miss;
        Texture2D dial;
        internal float Needle => PoseTime*360;
        internal float Sector => sector;
        float HalfWidth => 28-contacts*4;

        internal void StartRepair(WorldAction target)
        {
            if(Power) { Message("Генератор уже работает"); return; }
            if(Busy || session.Ladder.Carrying || session.Ladder.Waiting) return;
            generator=target;
            repairing=true;
            contacts=0; feedback=0; miss=false;
            NextContact();
            Stow();
        }
        void NextContact()
        {
            PoseTime=0;
            float next=Random.Range(85f,305f);
            if(Mathf.Abs(sector-next)<65) next=next>185?next-100:next+100;
            sector=next;
            if(dial) { Destroy(dial); dial=null; }
        }

        void UpdateRepair()
        {
            if(!generator || Power || Vector3.Distance(Player.position,generator.transform.position)>5 ||
                Input.GetKeyDown(KeyCode.E)) { StopRepair(); return; }
            hands.Animate(StudentPose.Repair,.48f+.1f*Mathf.Sin(PoseTime*6));
            StepRepair(Time.deltaTime,Input.GetKeyDown(KeyCode.Space));
        }
        internal void StepRepair(float dt,bool press)
        {
            if(!repairing) return;
            if(feedback>0) { feedback-=dt; return; }
            // Score the pointer the player saw on the last rendered frame.
            if(!press && PoseTime<1) { PoseTime=Mathf.Min(1,PoseTime+dt/(2.4f-.18f*contacts)); return; }
            miss=!press || Mathf.Abs(Mathf.DeltaAngle(Needle,sector))>HalfWidth;
            if(miss)
            {
                contacts=0;
                session.Noise(generator.transform.position);
            }
            else if(++contacts==3)
            {
                StopRepair();
                session.RequestPower();
                return;
            }
            feedback=miss?.72f:.34f;
            NextContact();
        }
        void StopRepair()
        {
            if(dial) Destroy(dial);
            generator=null; repairing=false; PoseTime=0;
            hands.Hide(); SyncHeld();
        }
        internal void SetPowerState(bool value,int cycle)
        {
            bool changed=value!=Power;
            PowerCycle=cycle;
            Power=value;
            remaining=value?Random.Range(120f,181f):0;
            CampusWorld.SetPower(value);
            if(value) CampusWorld.SetBlackout(false);
            if(changed) Message(value?"Электричество в корпусе Б восстановлено":"Корпус Б обесточен. Проверь генератор во дворе");
        }
        internal void AdvancePower(float dt)
        {
            if(!Power || Visiting || Won || session.IsClient) return;
            remaining-=dt;
            if(remaining>0) return;
            SetPowerState(false,PowerCycle+1);
            session.SyncPower();
        }
        public void RestorePower()
        {
            if(Power || session.IsClient) return;
            SetPowerState(true,PowerCycle+1);
            session.SyncPower();
        }

        Texture2D MakeDial()
        {
            const int size=512;
            var map=new Texture2D(size,size,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float dx=x-255.5f,dy=y-255.5f,r=Mathf.Sqrt(dx*dx+dy*dy);
                if(r>255) continue;
                float angle=Mathf.Repeat(Mathf.Atan2(dx,dy)*Mathf.Rad2Deg,360);
                bool hit=Mathf.Abs(Mathf.DeltaAngle(angle,sector))<=HalfWidth;
                Color ink=Fade(Ink,.96f);
                if(r>251 || r>171 && r<173) ink=Fade(Muted,.65f);
                if(r>=184 && r<=214) ink=hit?Safe:Fade(Muted,.34f);
                float tick=Mathf.Repeat(angle+.4f,6);
                if(tick<.8f && r>220 && r<(Mathf.Repeat(angle+.4f,30)<1?243:230)) ink=Ivory;
                if(hit && r>213 && r<219) ink=Safe;
                pixels[y*size+x]=ink;
            }
            map.SetPixels32(pixels); map.Apply(true,true); return map;
        }

        void DrawRepair(float c,float y)
        {
            if(!dial) dial=MakeDial();
            ui.Fill(0,0,ui.Width,ui.Height,Fade(Ink,.37f));
            var area=ui.Area(c-147,y-147,294,294);
            GUI.DrawTexture(area,dial);
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(Needle,area.center);
            ui.Fill(c-2,y-140,4,50,Gold);
            ui.Fill(c-6,y-141,12,6,Gold);
            GUI.matrix=matrix;
            ui.Center("ДГУ   /   Б",c-82,y-69,164,26,17,Muted,ui.Mono);
            ui.Center(feedback>0?(miss?"СБОЙ":"КОНТАКТ"):"ЗАПУСК",c-88,y-40,176,48,30,feedback>0?(miss?Alarm:Safe):Ivory,ui.Bold);
            for(int i=0;i<3;i++) ui.Fill(c-49+i*35,y+18,28,6,i<contacts?Safe:Fade(Muted,.44f));
            ui.Center(contacts+" / 3",c-70,y+31,140,26,17,Ivory,ui.Mono);
            ui.Fill(c-206,y+160,412,62,Fade(Ink,.93f));
            ui.Center("ПРОБЕЛ    /    Попади в зелёный сектор",c-202,y+162,404,32,20,Ivory,ui.Bold);
            ui.Center(feedback>0 && miss?"Шум привлёк патруль":"E   /   Прервать запуск",c-200,y+192,400,24,16,feedback>0 && miss?Alarm:Muted);
        }
    }
}
