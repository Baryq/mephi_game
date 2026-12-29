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
                    bool tiered=y>10 && z==80;
                    bool abutsLink=y>=H && Mathf.Abs(x)==72 && z==69 && cx*yaw>0;
                    if(abutsLink)
                        Box("Стык перехода",V(cx,H/2,0),V(w,H,.2f),interiorWall);
                    else if(tiered) WindowBandLocal(cx,w,4.65f,1.54f,4.12f);
                    else WindowBandLocal(cx,w,H,.82f,2.7f);
                }
                if(i==doors.Length) break;
                Box("Над проёмом",V(doors[i],3,0),V(3,.8f,.2f),buffBrick);
                start=doors[i]+1.5f;
            }
            frame=save;
        }

        // One solid glazed opening replaces the former opaque facade and dummy inner pane.
        static void WindowBand(Vector3 center,float angle,float width,float height,float sill,float head)
        {
            var old=frame;
            frame=Matrix4x4.TRS(center,Yaw(angle),Vector3.one);
            WindowBandLocal(0,width,height,sill,head);
            frame=old;
        }

        static Material BrickBand(float width,float height) =>
            new Material(buffBrick){mainTextureScale=V2(width*.5f,height*.42f)};

        static void WindowBandLocal(float x,float width,float height,float sill,float head)
        {
            if(width<1.2f)
            {
                Box("Простенок фасада",V(x,height/2,0),V(width,height,.2f),buffBrick);
                return;
            }
            Box("Под окном",V(x,sill/2,0),V(width,sill,.2f),interiorWall);
            Box("Над окном",V(x,(head+height)/2,0),V(width,height-head,.2f),interiorWall);
            Detail(V(x,sill/2,.12f),V(width,sill,.05f),BrickBand(width,sill));
            Detail(V(x,(head+height)/2,.12f),V(width,height-head,.05f),BrickBand(width,height-head));
            Box("Оконное стекло",V(x,(sill+head)/2,0),V(width,head-sill,.032f),EntranceGlass);
            int bays=Mathf.Max(1,Mathf.RoundToInt(width/3.2f));
            float step=width/bays;
            for(int i=0;i<bays;i++)
            {
                float u=x-width/2+(i+.5f)*step;
                foreach(int edge in Both)
                    Detail(V(u+edge*(step/2-.06f),(head+sill)/2,0),V(.12f,head-sill,.21f),limestone);
                Detail(V(u,(head+sill)/2,0),V(.055f,head-sill,.1f),ice);
                Detail(V(u,head-.44f,0),V(step,.055f,.1f),ice);
                Sill(V(u,sill,.19f),V(step,.07f,.29f),limestone);
            }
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
                StairBay(V(s*69,y,70.5f),0,f,4,false,true,9.5f);
                Corridor(V(s*42.9f,y,69),0,58.2f,0,f);
                MainPassage(s,f);
                if(f==0) Spur(s);
            }
        }

        static void Spur(int side)
        {
            float x=side*40;
            Slab(x-1.5f,x+1.5f,CampusLayout.SpurTop,67.5f,0);
            Slab(x-1.5f,x+1.5f,CampusLayout.SpurBack,58,H,wall);
            SpurGallery(x);
            for(int i=0;i<4;i++) Lamp(V(x,i<3?3.062f:3.17f,47+i*5),false);
            SpurDetails(side);
            Header(V(x,0,67.4f),0,side>0?"А-100":"Б-100");
        }

        static void BuildWingFloor(int side,int f)
        {
            float y=f*H,x=side*99;
            bool b=side<0;
            // At street level only the two stair enclosures have a floor or openings.
            if(f==0)
            {
                Slab(x-1.5f,x+1.5f,0,94,0);
                Slab(x+side*6.25f-4.75f,x+side*6.25f+4.75f,0,94,0);
                Slab(side*92.75f-4.75f,side*92.75f+4.75f,4,b?60:58.5f,0);
                Slab(side*92.75f-4.75f,side*92.75f+4.75f,66,94,0);
                Facade(x+side*11,0,47,side*90,94);
                Facade(x,0,0,180,22);
                Facade(x,0,94,0,22);
                Facade(side*88,0,47,-side*90,94,(CampusLayout.EndDoorZ-47)*side,(CampusLayout.JunctionDoorZ(side)-47)*side);
                WingEndStairs(side,0);
                if(b) BetaStair(0); else AJunctionStair(0);
                foreach(float z in new[]{2f,63f})
                    Box("Глухая стена лестницы",V(side*97.5f,H/2,z),V(.2f,H,z==2?4:6),interiorWall);
                Box("Торец лестницы",V(side*92.75f,.85f,4),V(9.5f,H-Street,.16f),interiorWall);
                return;
            }
            bool cutoff=b && f==3;
            float start=cutoff?CampusLayout.BetaDoorZ:0;
            Slab(x-1.5f,x+1.5f,start,94,y);
            Slab(x+side*6.25f-4.75f,x+side*6.25f+4.75f,start,94,y);
            float u=x-side*6.25f;
            if(!cutoff)
            {
                Slab(u-4.75f,u+4.75f,4,60,y);
                WingEndStairs(side,f);
            }
            else Slab(x-11,x+11,0,start,y,ceilingMat); // roof over Б-3
            Slab(u-4.75f,u+4.75f,66,94,y);
            if(f==3) Slab(x-11,x+11,0,94,y+H,wall);
            Facade(x+side*11,y,47,side*90,94);
            if(b && f==1) ServiceFacade(x,y,0,22,LadderPosition.x,Access.Ladder);
            else Facade(x,y,0,180,22);
            Facade(x,y,94,0,22);
            float[] openings=f==1?new[]{-41f*side,22f*side}:new[]{22f*side};
            Facade(side*88,y,47,-side*90,94,openings);
            if(b) BetaStair(f); else AJunctionStair(f);
            float from=CampusLayout.CorridorStart(side,f),to=CampusLayout.EndOfCorridor(side,f);
            Corridor(V(x,y,(to+from)/2),90,to-from,b?2:1,f);
            foreach(int z in new[]{6,69})
            {
                if(z==6 && (cutoff || b && f==2)) continue;
                if(z!=6 || f==1 || b) Lamp(V(u,y+3.175f,z),b);
                if(z==69 && f>0) Bench(V(u,y,71.44f),180);
            }
            if(!cutoff) Box("Торец",V(u,y+1.7f,4),V(9.5f,H,.16f),interiorWall);
            if(b) BetaJunction(f); else LabJunction(f);
            if(CampusLayout.MainLink(f)) Header(V(x-side*1.6f,y,69),-side*90,"Г   /   "+(f+1));
        }

        static void TeachingLink(int side,int f)
        {
            float x=side*80,y=f*H;
            Slab(x-8,x+8,61.5f,70.5f,y,stone);
            if(f==3)
            {
                Slab(x-8,x+8,61.5f,70.5f,y+H,wall);
                WindowBand(V(side*72,y,64.5f),-side*90,6,H,.82f,2.7f);
            }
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
                    Box("Опора перехода",V(xx,(3.22f+Street-.25f)/2,z),V(.55f,3.47f-Street,.55f),limestone);
                    Detail(V(xx,Street+.43f,z),V(.59f,.86f,.59f),slate);
                    Detail(V(xx,Street+.01f,z),V(.84f,.38f,.84f),stone);
                }
                Detail(V(xx,3.08f,66),V(.6f,.24f,9),limestone);
            }
            if(side<0)
            {
                Detail(V(x,3.64f,70.72f),V(7.6f,.58f,.33f),blue);
                FrontText("ДОРОГУ ОСИЛИТ ИДУЩИЙ",V(x,3.64f,70.9f),.27f);
                foreach(int s in Both) Detail(V(x+s*3,(3.36f+Street)/2,70.29f),V(.56f,3.36f-Street,.09f),blue);
            }
        }

        static void GlassLink(int side)
        {
            const float z=CampusLayout.DiningAxis;
            float x=side*72;
            Slab(x-16,x+16,z-1.5f,z+1.5f,H,stone);
            Slab(x-16,x+16,z-1.5f,z+1.5f,H*2,wall);
            foreach(int s in Both) GlassWall(V(x,H,z+s*1.5f),s<0?180:0,32);
            Corridor(V(x,H,z),0,32,4,1);
            foreach(float distance in new[]{65f,76f})
            {
                float u=side*distance;
                Box("Опора галереи 50",V(u,1,z),V(.56f,4.44f,.77f),limestone);
                Box("Цоколь галереи 50",V(u,Street+.27f,z),V(.63f,.83f,.84f),slate);
                Detail(V(u,3.06f,z),V(.62f,.32f,2.96f),limestone);
            }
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
                "entry-"+p.x+"-"+p.z,false,false,true,heavy:true);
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
            foreach(int side in Both) Detail(V(side,3.13f,0),V(.032f,.25f,.032f),silver);
            Detail(V(0,2.79f,0),V(2.83f,.49f,.13f),navy);
            Detail(V(-1.32f,2.79f,-.08f),V(.09f,.48f,.04f),gold);
            Sign(text,V(0,2.79f,-.08f),.235f,Quaternion.identity,Color.white);
            frame=old;
        }
    }
}
