using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // Г-402, views 1–5. +X faces the board, +Z is the window wall.
        // The rear leaf opens onto four short steps leading to the cross-aisle.
        static Vector3 TieredHall(RoomPlan room)
        {
            float w=room.Width,d=room.Depth,h=room.Height,x=w/2,z=d/2;
            Box("Крыша аудитории",V(0,h+.1f,0),V(w,.2f,d),buffBrick);
            Box("Стена у окон",V(0,h/2,z-.09f),V(w,h,.18f),buffBrick);
            foreach(int s in Both)
            {
                Box("Торец аудитории",V(s*(x-.07f),h/2,0),V(.14f,h,d),buffBrick);
                Detail(V(s*(x-.15f),h/2,0),V(.024f,h,d-.2f),skyPaint);
                Detail(V(s*(x-.17f),.65f,0),V(.025f,1.3f,d-.2f),poolPaint);
            }
            float offset=room.DoorOffset;
            void Pier(float u,float width)
            {
                Box("Стена галереи",V(u,h/2,-z),V(width,h,.2f),ivoryPaint);
                Detail(V(u,h/2,-z+.11f),V(width,h,.025f),skyPaint);
                Detail(V(u,.65f,-z+.13f),V(width,1.3f,.024f),poolPaint);
                Detail(V(u,.08f,-z-.12f),V(width,.15f,.05f),limestone);
            }
            Pier(0,2*offset-1.42f);
            foreach(int s in Both)
            {
                float u=s*offset;
                Pier(s*(x-.405f),.81f);
                Box("Перемычка",V(u,(h+2.3f)/2,-z),V(1.42f,h-2.3f,.2f),ivoryPaint);
                Detail(V(u,(h+2.3f)/2,-z+.11f),V(1.42f,h-2.3f,.025f),skyPaint);
                foreach(int edge in Both)
                    Detail(V(u+edge*.69f,1.16f,-z),V(.066f,2.32f,.25f),slate);
                Detail(V(u,2.3f,-z),V(1.44f,.07f,.25f),slate);
                Sign(room.Number.Substring(2),V(u,2.5f,-z-.108f),.16f,Yaw(0),chairMat.color);
                HingedDoor.Create(root,frame.MultiplyPoint3x4(V(u,0,-z)),frame.rotation,1.32f,2.26f,.08f,
                    slate,metal,"room-"+room.Number+(s<0?"-rear":""),false,false,doubleLeaf:true);
            }
            HallExhibition(room);
            detailLayer=Furnishings;
            Detail(V(0,.01f,0),V(w-.27f,.02f,d-.25f),parquet);
            Detail(V(0,h-.02f,0),V(w-.27f,.04f,d-.25f),acoustic);
            Detail(V(0,1.49f,z-.2f),V(w-.3f,2.95f,.06f),walnut);
            Detail(V(0,4.35f,z-.2f),V(w-.3f,.6f,.06f),skyPaint);
            int bays=Mathf.Max(3,Mathf.RoundToInt(w/3.6f));
            float bay=(w-.4f)/bays;
            for(int i=0;i<bays;i++)
            {
                float u=(i-(bays-1)*.5f)*bay;
                Detail(V(u,2.87f,z-.25f),V(bay,2.68f,.09f),ice);
                Detail(V(u,2.87f,z-.31f),V(bay-.2f,2.49f,.04f),lectureGlass);
                Detail(V(u,2.87f,z-.35f),V(.06f,2.52f,.06f),ice);
                Detail(V(u,3.15f,z-.36f),V(bay-.16f,.06f,.06f),ice);
                float blind=i%3==1?2.36f:.64f;
                Detail(V(u,4.19f-blind/2,z-.42f),V(bay-.12f,blind,.035f),shade);
                Detail(V(u,4.19f-blind,z-.42f),V(bay-.1f,.033f,.06f),silver);
                Sill(V(u,1.52f,z-.46f),V(bay,.07f,.53f),metal);
                foreach(int side in Both)
                {
                    float v=u+bay*.47f;
                    Detail(V(v,3.15f,side*(z-.28f)),V(.12f,.09f,.31f),metal);
                    Detail(V(v,3.15f,side*(z-.42f)),V(.16f,.54f,.18f),chairMat);
                    Detail(V(v,3.15f,side*(z-.515f)),V(.128f,.48f,.02f),metal);
                    Detail(V(v,3.93f,side*(z-.33f)),V(.02f,1.28f,.024f),silver);
                }
                for(int j=0;j<12;j++) Detail(V(u+j*.035f,4.21f,-z+.138f),V(.021f,.19f,.03f),slate);
                AddWindowLight(V(u,2.7f,z-1.2f));
                Detail(V(u,4.29f,0),V(.06f,.15f,.06f),metal);
                Lamp(V(u,4.21f,0),false);
            }
            for(int j=-2;j<=2;j++)
            {
                float v=j*d*.178f;
                Detail(V(0,4.35f,v),V(w-.44f,.065f,.135f),ice);
                for(float u=-x+.66f;u<x-.2f;u+=1.55f)
                    Detail(V(u,4.5f,v),V(.017f,.29f,.02f),metal);
            }
            // Three chalk panels, tray, projection screen and teaching station.
            float bw=Mathf.Min(6.6f,d-2.3f);
            Detail(V(x-.22f,1.49f,0),V(.09f,1.16f,bw+.09f),silver);
            for(int j=-1;j<=1;j++)
                Detail(V(x-.28f,1.49f,j*bw/3),V(.05f,1.08f,bw/3-.035f),chalk);
            Detail(V(x-.36f,.91f,0),V(.29f,.045f,bw+.5f),ice);
            Detail(V(x-.39f,.96f,.29f),V(.11f,.07f,.23f),walnut);
            foreach(int s in Both) Detail(V(x-.313f,1.49f,s*bw/6),V(.02f,1.1f,.036f),ice);
            Detail(V(x-.3f,3.23f,0),V(.08f,1.98f,3.37f),chairMat);
            Detail(V(x-.35f,3.23f,0),V(.03f,1.89f,3.27f),screenMat);
            Detail(V(x-.32f,4.26f,0),V(.16f,.12f,3.57f),ice);
            Detail(V(x-.37f,2.22f,0),V(.06f,.05f,3.45f),metal);
            Detail(V(x-.24f,1.44f,-z+.63f),V(.13f,.46f,.28f),ice);
            Detail(V(x-.46f,.3f,-z+.55f),V(.4f,.55f,.39f),chairMat);
            Box("Стол преподавателя",V(x-1.68f,.81f,1.15f),V(.76f,.07f,1.55f),wood);
            foreach(int s in Both) Detail(V(x-1.68f,.41f,1.15f+s*.72f),V(.73f,.79f,.065f),walnut);
            Box("Трибуна",V(x-1.68f,.55f,2.33f),V(.61f,1.1f,.74f),walnut);
            Detail(V(x-1.68f,1.12f,2.33f),V(.69f,.07f,.81f),wood);
            Detail(V(x-1.89f,1.32f,2.33f),V(.04f,.37f,.55f),slate,Quaternion.Euler(0,0,14));

            const float rear=2.54f, front=3.35f, step=.2f, deck=4*step;
            float last=-x+rear;
            int rows=Mathf.Clamp(Mathf.FloorToInt((w-front-rear)/1.04f),5,14);
            float pitch=(w-front-rear)/rows, span=d-3.54f;
            int count=Mathf.FloorToInt(span/.57f);
            float left=-x+.18f,back=(left+last)/2;
            for(int j=0;j<4;j++)
            {
                float y=(j+1)*step, v=-z+1.52f+j*.34f;
                Box("Подъём за последним рядом",V(back,.018f+y/2,v),V(last-left,y,.34f),parquet);
                Detail(V(back,.022f+y,v-.14f),V(last-left,.008f,.047f),walnut);
            }
            Box("Задний проход",V(back,.018f+deck/2,1.265f),V(last-left,deck,d-2.89f),parquet);
            Rail(V(left+.04f,.93f,-z+1.35f),V(left+.04f,1.73f,-z+2.71f),.065f,walnut);
            Rail(V(left+.04f,1.73f,-z+2.71f),V(left+.04f,1.73f,z-.51f),.065f,walnut);
            Box("Борт входных ступеней",V(last,.43f,-z+1.39f),V(.072f,.86f,2.4f),walnut);
            // Group the desks on five flat terraces. Both longitudinal aisles
            // follow these same four changes in level, including the inside aisle.
            int previous=0;
            for(int row=0;row<rows;row++)
            {
                int level=Mathf.RoundToInt(4f*row/(rows-1));
                float u=x-front-(row+.5f)*pitch,y=step*level;
                if(level>0) Box("Ярус амфитеатра",V(u,y/2+.018f,0),V(pitch,y,d-.36f),parquet);
                if(level>previous)
                    foreach(int edge in Both)
                        Detail(V(u+pitch/2-.031f,y+.022f,edge*(z-.91f)),V(.062f,.008f,1.4f),walnut);
                previous=level;
                float top=u+.29f,seat=u-.26f;
                Box("Лекционная парта",V(top,y+.79f,.14f),V(.41f,.065f,span),wood);
                Detail(V(top+.18f,y+.51f,.14f),V(.045f,.51f,span),walnut);
                Box("Сиденья",V(seat,y+.46f,.14f),V(.38f,.072f,span),walnut);
                for(int j=0;j<=count;j++)
                {
                    float v=.14f+span*((float)j/count-.5f);
                    Detail(V(top,y+.39f,v),V(.046f,.76f,.04f),metal);
                    Detail(V(seat-.17f,y+.45f,v),V(.044f,.85f,.04f),metal);
                    Detail(V(u-.05f,y+.06f,v),V(.88f,.055f,.04f),metal);
                    if(j<count) Detail(V(seat-.17f,y+.72f,v+span/count/2),V(.055f,.26f,span/count-.035f),walnut);
                }
            }
            Rail(V(x-2.34f,1,-z+.17f),V(x-3.6f,1,-z+.17f),.095f,walnut);
            Rail(V(x-3.6f,1,-z+.17f),V(last,1.8f,-z+.17f),.095f,walnut);
            detailLayer=0;
            return V(x-front-pitch/2+.29f,.866f,-span/2+.52f);
        }
    }
}
