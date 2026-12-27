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
        // Keep the walkable surface and its visible dimensions together.
        static void Sill(Vector3 center,Vector3 size,Material finish)
            => Box("Подоконник",center,size,finish);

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
                        Sill(V(u,.81f,.23f),V(bay-.08f,.055f,.3f),limestone);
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
            HallDeck(f);
            foreach(int s in Both)
            {
                Slab(s*42.9f-29.1f,s*42.9f+29.1f,58,70.5f,y);
                Slab(s*39.9f-26.1f,s*39.9f+26.1f,70.5f,80,y);
                if(f==3)
                {
                    Slab(s*42.9f-29.1f,s*42.9f+29.1f,67.5f,70.5f,y+H,wall);
                    Slab(s*69-3,s*69+3,70.5f,80,y+H,wall);
                }
                Facade(s*42.9f,y,80,0,58.2f,f==0 ? new[]{s*26.1f}:new float[0]);
                if(f==3) Facade(s*72,y,73.75f,s*90,12.5f,s*4.75f);
                else Facade(s*72,y,69,s*90,22,CampusLayout.MainLink(f)?new[]{0f}:new float[0]);
                // Where the links meet a room partition only the corridor is left open.
                if(f==0) Facade(s*42.9f,y,58,180,58.2f,s*2.9f);
                else if(f!=3) Facade(s*42.9f,y,58,180,58.2f);
                else
                {
                    GlassWall(V(s*69,y,67.5f),180,6,true);
                    Sill(V(s*69,y+.89f,67.84f),V(6,.07f,.65f),porcelain);
                    Radiator(V(s*69,y,67.77f),0,1.22f);
                    // The third floor roof continues towards the courtyard below the windows.
                    GlassWall(V(s*39.9f,y,67.5f),180,52.2f,true);
                    GalleryWindows(s,y);
                }
                StairBay(V(s*69,y,70.5f),0,f,4,false,f==0,true,9.5f);
                Corridor(V(s*42.9f,y,69),0,58.2f,0,f);
                MainPassage(s,f);
                if(f==0) Spur(s);
            }
        }

        static void Spur(int side)
        {
            float x=side*40;
            Slab(x-1.5f,x+1.5f,45,67.5f,0);
            Slab(x-1.5f,x+1.5f,42,58,H,wall);
            SpurGallery(x);
            for(int i=0;i<4;i++) Lamp(V(x,i<3?3.062f:3.17f,44+i*6),false);
            SpurDetails(side);
            Header(V(x,0,67.4f),0,side>0?"А-100":"Б-100");
        }

        static void BuildWingFloor(int side,int f)
        {
            float y=f*H,x=side*99;
            bool b=side<0;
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
                Lamp(V(u,y+3.175f,z),b);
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
            LinkDetails(side,f);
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
            if(side<0)
            {
                Detail(V(x,3.64f,70.72f),V(7.6f,.58f,.33f),blue);
                FrontText("ДОРОГУ ОСИЛИТ ИДУЩИЙ",V(x,3.64f,70.9f),.27f);
                foreach(int s in Both) Detail(V(x+s*3,1.68f,70.63f),V(.55f,3.36f,.06f),blue);
            }
        }

        static void GlassLink(int side)
        {
            float x=side*72;
            Slab(x-16,x+16,4.5f,7.5f,H,stone);
            Slab(x-16,x+16,4.5f,7.5f,H*2,wall);
            foreach(int s in Both) GlassWall(V(x,H,6+s*1.5f),s<0?180:0,32);
            Corridor(V(x,H,6),0,32,4,1);
            Header(V(side*56.3f,H,6),side*90,side>0?"А":"Б");
        }

        static void OutdoorDoor(Vector3 p,float yaw,string name)
        {
            var old=frame;
            frame=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            foreach(int s in Both)
            {
                Box("Боковое остекление",V(s*1.1f,1.285f,0),V(.8f,2.57f,.085f),EntranceGlass);
                Detail(V(s*.74f,1.285f,0),V(.08f,2.57f,.14f),bronze);
                Detail(V(s*1.1f,.15f,0),V(.8f,.3f,.14f),bronze);
            }
            HingedDoor.Create(root,p,Yaw(yaw),1.4f,2.57f,.1f,bronze,metal,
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
