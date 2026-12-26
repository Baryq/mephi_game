using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        const float H=CampusLayout.StoreyHeight;
        static readonly int[] Both = {-1,1};
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        static Quaternion Yaw(float angle) => Quaternion.Euler(0,angle,0);

        static void Slab(float left,float right,float back,float front,float y,Material finish=null)
        {
            Box("Перекрытие",V((left+right)/2,y-.09f,(back+front)/2),V(right-left,.18f,front-back),finish?finish:floor);
        }
        // Straight facade with regular bays and optional doorways. Local +Z points outside.
        static void Facade(float x,float y,float z,float yaw,float width,params float[] doors)
        {
            var save=frame;
            frame=Matrix4x4.TRS(V(x,y,z),Yaw(yaw),Vector3.one);
            float start=-width/2;
            System.Array.Sort(doors);
            for(int i=0;i<=doors.Length;i++)
            {
                float stop=i==doors.Length?width/2:doors[i]-1.5f;
                if(stop>start)
                {
                    float w=stop-start, cx=(start+stop)*.5f;
                    Box("Наружная стена",V(cx,1.7f,0),V(w,H,.2f),interiorWall);
                    int n=Mathf.Max(1,Mathf.RoundToInt(w/3.2f));
                    float bay=w/n;
                    for(int j=0;j<n;j++)
                    {
                        float u=start+bay*(j+.5f);
                        Detail(V(u,1.7f,.12f),V(bay,H,.045f),buffBrick);
                        if(bay<1.6f) continue;
                        Detail(V(u,1.74f,.17f),V(bay-.16f,1.89f,.12f),limestone);
                        Detail(V(u,1.74f,.24f),V(bay-.31f,1.75f,.05f),j%7==2?litGlass:facadeGlass);
                        Detail(V(u,1.74f,.28f),V(.055f,1.76f,.04f),ice);
                        Detail(V(u,1.22f,.28f),V(bay-.31f,.055f,.04f),ice);
                        Detail(V(u,.81f,.23f),V(bay-.08f,.055f,.3f),limestone);
                    }
                }
                if(i==doors.Length) break;
                Box("Над проёмом",V(doors[i],3,0),V(3,.8f,.2f),buffBrick);
                start=doors[i]+1.5f;
            }
            frame=save;
        }

        static void BuildMainFloor(int f)
        {
            float y=f*H;
            // Keep the central void clear for the split flights and the headroom above them.
            if(f==0) Slab(-13.8f,13.8f,58,87,y);
            else
            {
                Slab(-13.8f,13.8f,58,66,y);
                Slab(-13.8f,13.8f,75,87,y,hallFloor);
                foreach(int s in Both) Slab(s*12.15f-1.65f,s*12.15f+1.65f,66,75,y,hallFloor);
                Facade(0,y,87,0,27.6f);
            }
            if(f==3) Slab(-13.8f,13.8f,58,87,y+H,wall);
            foreach(int s in Both)
            {
                Slab(s*42.9f-29.1f,s*42.9f+29.1f,58,70.5f,y);
                Slab(s*39.9f-26.1f,s*39.9f+26.1f,70.5f,80,y);
                if(f==3) Slab(s*42.9f-29.1f,s*42.9f+29.1f,58,80,y+H,wall);
                Facade(s*42.9f,y,80,0,58.2f,f==0 ? new[]{s*26.1f}:new float[0]);
                Facade(s*13.8f,y,83.5f,s*90,7);
                Facade(s*72,y,69,s*90,22,CampusLayout.MainLink(f)?new[]{0f}:new float[0]);
                // Where the links meet a room partition only the corridor is left open.
                if(f==0) Facade(s*42.9f,y,58,180,58.2f,s*2.9f);
                else if(f!=3) Facade(s*42.9f,y,58,180,58.2f);
                else
                {
                    Facade(s*69,y,58,180,6);
                    GlassWall(V(s*39.9f,y,58),180,52.2f);
                    for(int i=0;i<6;i++)
                    {
                        float u=s*(19+i*8.6f);
                        Bench(V(u,y,59),0);
                        Plant(V(u+1.85f,y,59));
                        Lamp(V(u,y+3.1f,62),false);
                    }
                }
                StairBay(V(s*69,y,70.5f),0,f,4,false,f==0,true,9.5f);
                Corridor(V(s*42.9f,y,69),0,58.2f,0,f);
                if(f==0) Spur(s);
            }
            // The central rear block is reached around either side of the grand staircase.
            foreach(int s in Both)
            {
                if(f==0) ServiceFacade(s*11.65f,y,58,4.3f,s*11.65f,Access.Vault);
                else Facade(s*11.65f,y,58,180,4.3f);
                Facade(s*9.5f,y,40.5f,s*90,35);
                Lamp(V(s*11.6f,y+3.1f,62.2f),false);
                Box("Ограждение зала",V(s*13.76f,y+1.7f,62.75f),V(.12f,H,9.5f),hallPlaster);
            }
            Facade(0,y,23,180,19);
            Slab(-9.5f,9.5f,23,58,y);
            if(f==3) Slab(-9.5f,9.5f,23,58,y+H,wall);
            Lamp(V(0,y+3.1f,55.4f),false);
            Lamp(V(0,y+3.1f,62.5f),false);
            for(int i=-2;i<=2;i++) Lamp(V(i*5,y+3.11f,73),false);
            if(f>0) foreach(int side in Both) Lamp(V(side*10,y+3.1f,82),false);
        }

        static void Spur(int side)
        {
            float x=side*40;
            Slab(x-1.5f,x+1.5f,42,67.5f,0);
            Slab(x-1.5f,x+1.5f,42,58,H,wall);
            foreach(int s in Both)
            {
                GlassWall(V(x+s*1.5f,0,50),s*90,16);
                Facade(x+s*9,0,33,s*90,18);
                Facade(x+s*5.25f,0,42,0,7.5f);
            }
            Facade(x,0,24,180,18);
            Slab(x-9,x+9,24,42,0);
            Slab(x-9,x+9,24,42,H,wall);
            for(int i=0;i<4;i++) Lamp(V(x,3.04f,45+i*6),false);
            Header(V(x,0,67.4f),180,side<0?"А-100":"Б-100");
        }

        static void BuildWingFloor(int side,int f)
        {
            float y=f*H,x=side*99;
            bool b=side==1;
            // Inner service core, courtyard entrance and an unobstructed main aisle.
            Slab(x-1.5f,x+1.5f,0,94,y);
            Slab(x+side*6.25f-4.75f,x+side*6.25f+4.75f,0,94,y);
            float u=x-side*6.25f;
            Slab(u-4.75f,u+4.75f,0,60,y);
            Slab(u-4.75f,u+4.75f,66,94,y);
            if(f==3) Slab(x-11,x+11,0,94,y+H,wall);
            Facade(x+side*11,y,47,side*90,94);
            if(f==0) ServiceFacade(x,y,0,22,x,b?Access.Boost:Access.Vault);
            else if(b && f==1) ServiceFacade(x,y,0,22,LadderPosition.x,Access.Ladder);
            else Facade(x,y,0,180,22);
            Facade(x,y,94,0,22);
            float[] openings=f==0 || f==1?new[]{-41f*side,22f*side}:new[]{22f*side};
            Facade(side*88,y,47,-side*90,94,openings);
            StairBay(V(x-side*1.5f,y,63),-side*90,f,4,b,false,false,9.5f);
            if(f==0)
            {
                OutdoorDoor(V(side*88,0,69),-side*90,b?"КОРПУС Б":"КОРПУС А");
                OutdoorDoor(V(side*88,0,6),-side*90,b?"Б":"А");
            }
            Corridor(V(x,y,(CampusLayout.EndOfCorridor(f)+1)/2),90,CampusLayout.EndOfCorridor(f)-1,b?2:1,f);
            foreach(int z in new[]{6,69})
            {
                Lamp(V(u,y+3.08f,z),b);
                if(z==69) Bench(V(u,y,71.44f),180);
                if(z==6 && f>1) Plant(V(side*89,y,5.8f));
            }
            Box("Торец",V(u,y+1.7f,4),V(9.5f,H,.16f),interiorWall);
            Bench(V(u,y,3.45f),180);
            if(CampusLayout.MainLink(f)) Header(V(x-side*1.6f,y,69),-side*90,"Г   /   "+(f+1));
            if(f==1) Header(V(x-side*1.6f,y,6),-side*90,"50");
        }

        static void TeachingLink(int side,int f)
        {
            float x=side*80,y=f*H;
            Slab(x-8,x+8,61.5f,70.5f,y,stone);
            if(f==3) Slab(x-8,x+8,61.5f,70.5f,y+H,wall);
            Facade(x,y,61.5f,180,16);
            GlassWall(V(x,y,70.5f),0,16,true);
            Corridor(V(x,y,69),0,16,3,f);
            Header(V(side*71.8f,y,69),side*90,side<0?"КОРПУС А":"КОРПУС Б");
            if(f!=1) return;
            foreach(int dx in new[]{-1,1})
            {
                float xx=x+dx*3;
                foreach(float z in new[]{62,66,70})
                {
                    Box("Опора перехода",V(xx,1.6f,z),V(.55f,3.2f,.55f),limestone);
                    Detail(V(xx,.43f,z),V(.57f,.86f,.57f),metal);
                }
                Detail(V(xx,3.08f,66),V(.6f,.24f,9),limestone);
            }
            if(side>0)
            {
                Detail(V(x,3.02f,70.4f),V(6.6f,.38f,.32f),blue);
                FrontText("ДОРОГУ ОСИЛИТ ИДУЩИЙ",V(x,3.02f,70.58f),.18f);
                foreach(int s in Both) Detail(V(x+s*3,1.42f,70.3f),V(.55f,2.85f,.06f),blue);
            }
        }

        static void GlassLink(int side)
        {
            float x=side*72;
            Slab(x-16,x+16,4.5f,7.5f,H,stone);
            Slab(x-16,x+16,4.5f,7.5f,H*2,wall);
            foreach(int s in Both) GlassWall(V(x,H,6+s*1.5f),s<0?180:0,32);
            Corridor(V(x,H,6),0,32,4,1);
            Header(V(side*56.3f,H,6),side*90,side<0?"А":"Б");
        }

        static void OutdoorDoor(Vector3 p,float yaw,string name)
        {
            var old=frame;
            frame=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            HingedDoor.Create(root,p,Yaw(yaw),2.95f,2.57f,.1f,bronze,metal,
                "entry-"+p.x+"-"+p.z,false,false,true);
            Detail(V(0,2.84f,.22f),V(3.2f,.43f,.12f),blue);
            FrontText(name,V(0,2.84f,.29f),.23f);
            Detail(V(0,3.12f,.85f),V(3.7f,.13f,1.9f),limestone);
            Detail(V(0,.026f,-1),V(3,.03f,1.75f),trim);
            frame=old;
        }

        static void Header(Vector3 p,float yaw,string text)
        {
            var old=frame;
            frame=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            Detail(V(0,2.79f,0),V(2.83f,.49f,.13f),navy);
            Detail(V(-1.32f,2.79f,-.08f),V(.09f,.48f,.04f),gold);
            Sign(text,V(0,2.79f,-.08f),.235f,Quaternion.identity,Color.white);
            frame=old;
        }
    }
}
