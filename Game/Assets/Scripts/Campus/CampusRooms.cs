using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void PlaceRooms(int building,int level)
        {
            var plans=CampusLayout.Rooms(building,level);
            // Give the objects different wings of the floor. Every target is a table
            // in a regular classroom, never a service room or a stair enclosure.
            var eligible=plans.FindAll(r=>(r.Kind=="classroom" || r.Kind=="tiered") && r.Width>=3.3f && r.Depth>7);
            var book=eligible[eligible.Count/4];
            var page=eligible[eligible.Count*3/4];
            bool hasBook=level!=new[]{1,2,3}[building];
            var rooms=root;
            foreach(var r in plans)
            {
                root=Group(rooms,r.Number);
                frame=Matrix4x4.TRS(r.Center,Yaw(r.Rotation),Vector3.one);
                var marker=new GameObject("Границы "+r.Number);
                marker.transform.SetParent(root,false);
                marker.transform.SetPositionAndRotation(r.Center,frame.rotation);
                var info=marker.AddComponent<CampusRoom>();
                info.Number=r.Number; info.Kind=r.Kind;
                info.Width=r.ClearWidth; info.Length=r.ClearDepth; info.Height=r.Height;
                info.DoorOffset=r.DoorOffset;
                if(r.IsSpurHall)
                {
                    SpurHall(r);
                    continue;
                }
                if(r.Kind=="library")
                {
                    LibraryLevel(r,level==2);
                    continue;
                }
                if(r.Kind=="tiered")
                {
                    Vector3 desk=TieredHall(r);
                    if(hasBook && r.Number==book.Number)
                        Action("Notebook",desk,V(.35f,.08f,.48f),red,"book",building+"-"+level);
                    if(r.Number==page.Number)
                        Action("Loose page",desk,V(.28f,.035f,.38f),paper,"page",building+"-page-"+level);
                    continue;
                }
                detailLayer=IndoorFixtures;
                bool b=building==2;
                float w=r.Width,d=r.Depth;
                bool wc=r.Kind=="restroom";
                bool lab=building==1 && level!=1;
                Material inside=lab?mint:building==2?wornWall:hallPlaster;
                Material door=building==1?rosewood:walnut;
                Detail(V(0,3.19f,0),V(w-.24f,.025f,d-.16f),ceilingMat);
                Detail(V(0,.012f,0),V(w-.28f,.024f,d-.2f),wc?floorFinish:b?carpet:hallFloor);
                foreach(int s in Both)
                    Box("Перегородка",V(s*(w/2-.07f),1.7f,0),V(.14f,H,d),inside);
                Box("Стена у окна",V(0,1.7f,d/2-.1f),V(w-.27f,H,.14f),inside);
                DoorSurround(r,building,level,inside,door);
                // Opaque window backing hides the furniture from the street.
                // Keep the corridor and room shell visible farther than the desks.
                detailLayer=Furnishings;
                if(wc) { Washroom(w,d); detailLayer=0; continue; }
                bool large=r.Kind=="lecture";
                bool lateral=w>8.3f && d>6.5f && d<11;
                Windows(w,d,lateral,b);
                {
                    var previous=frame;
                    if(lateral) frame*=Matrix4x4.Rotate(Yaw(90));
                    float breadth=lateral?d:w, length=lateral?w:d;
                    TeachingWall(breadth,length,r.Number);
                    Vector3 target;
                    if(large) { Auditorium(w,d); target=Vector3.zero; }
                    else target=Seats(breadth,length,lateral);
                    if(hasBook && r.Number==book.Number)
                    {
                        var notebook=Action("Notebook",target,V(.35f,.08f,.48f),red,"book",building+"-"+level);
                        if(b && level==0)
                        {
                            RollRoom=r.Number;
                            RollBook=notebook.transform.position;
                            RollDoor=previous.MultiplyPoint3x4(V(0,0,-d/2));
                            GlassField(previous,V(-.36f,.04f,-d/2+1.33f));
                            GlassField(previous,V(.53f,.04f,-d/2+3.95f));
                            GlassField(previous,V(.46f,.04f,-d/2-1.6f));
                            GlassField(previous,V(-3.1f,.04f,-d/2-1.8f));
                            GlassField(previous,V(3.2f,.04f,-d/2-1));
                        }
                    }
                    if(r.Number==page.Number && !(building==2 && level==1))
                        Action("Loose page",target,V(.28f,.035f,.38f),paper,"page",building+"-page-"+level);
                    frame=previous;
                }
                if(w>=4.8f && d>7 && !large)
                {
                    var rot=frame.rotation*Yaw(-90);
                    Vector3 pos=frame.MultiplyPoint3x4(V(w/2-.4f,0,-d/2+1.55f));
                    int id=doorIndex++;
                    HingedDoor.Create(root,pos+rot*Vector3.forward*.325f,rot,1.8f,2.4f,.65f,
                        wood,metal,"cabinet-"+id,true,id%3==0);
                }
                int nx=Mathf.Max(1,Mathf.RoundToInt(w/6)), nz=Mathf.Max(1,Mathf.RoundToInt(d/5));
                for(int i=0;i<nx;i++) for(int j=0;j<nz;j++)
                    Lamp(V(((i+.5f)/nx-.5f)*w,3.134f,((j+.5f)/nz-.5f)*d),b,!large);
                AddWindowLight(V(0,2.1f,d/2-1.1f),!large);
                detailLayer=0;
            }
            root=rooms;
            frame=Matrix4x4.identity;
        }

        internal static Vector3 RollBook,RollDoor;
        internal static string RollRoom;
        internal static readonly List<Vector3> Shards=new List<Vector3>();
        static void GlassField(Matrix4x4 room,Vector3 p)
        {
            var old=frame; frame=room;
            Shards.Add(frame.MultiplyPoint3x4(p));
            for(int i=0;i<36;i++)
            {
                float a=i*2.4f, rad=.54f*Mathf.Sqrt(i/36f);
                Detail(p+V(Mathf.Sin(a)*rad,i%4*.002f,Mathf.Cos(a)*rad),
                    V(.045f+i%3*.02f,.012f,.09f+i%5*.022f),i%4==0?glow:i%2==0?ice:silver,Yaw(i*137));
            }
            frame=old;
        }

        static void DoorSurround(RoomPlan r,int building,int level,Material roomWall,Material leafMat)
        {
            float w=r.Width,z=-r.Depth/2,jamb=(w-1.2f)/2;
            bool mainWing=building==0 && r.Depth<10;
            bool oak=mainWing && level==2 && Mathf.Abs(r.Center.x)<36;
            bool media=building==1 && level==3 && r.Kind=="seminar";
            bool paneled=building==0 && level==2 && r.Number=="Г-316";
            bool wc=r.Kind=="restroom", mural=building==1 && level==1;
            if(media || paneled) leafMat=bronze;
            if(mainWing) leafMat=oak?rosewood:Mathf.Abs(r.Center.x)>58?bronze:oakPanel;
            var trimMat=mural?(r.Rotation>0?gold:navy):building==0?walnut:metal;
            foreach(int s in Both)
            {
                float x=s*(.6f+jamb/2);
                Box("Простенок",V(x,1.7f,z),V(jamb,H,.18f),roomWall);
                Detail(V(x,.095f,z-.11f),V(jamb,.16f,.046f),slate);
                Detail(V(s*.652f,1.15f,z-.1f),V(.105f,2.3f,.14f),trimMat);
                if(jamb<.78f) continue;
                if((mainWing && !oak) || media)
                    Detail(V(x,1.59f,z-.093f),V(jamb,3.18f,.008f),ivoryPaint);
                if(paneled) { PanelDisplay(x,z,jamb,true); continue; }
                if(media) continue;
                if(r.Number=="Г-220")
                {
                    Detail(V(x,1.63f,z-.14f),V(4.62f,1.48f,.07f),oakPanel);
                    Picture("Фотогалерея второго этажа",frame.MultiplyPoint3x4(V(x,1.63f,z-.18f)),
                        frame.rotation*Yaw(180),4.45f,1.32f,campusPhotos[s<0?4:6]);
                    continue;
                }
                if(oak)
                {
                    PanelDisplay(x,z,jamb,s>0);
                }
                else if(mural)
                {
                    Detail(V(x,1.46f,z-.11f),V(jamb-.03f,2.57f,.03f),s==1?steelBlue:ice);
                    Picture("Научная экспозиция",frame.MultiplyPoint3x4(V(x,1.45f,z-.14f)),
                        frame.rotation*Yaw(180),jamb-.22f,2.54f,science);
                }
                else if(s<0)
                {
                    float panel=Mathf.Min(jamb-.32f,.92f);
                    Detail(V(x,1.32f,z-.106f),V(panel,2.13f,.03f),building==1?mint:leafMat);
                    Detail(V(x+panel*.35f,1.28f,z-.143f),V(.035f,.16f,.044f),silver);
                }
                else if(jamb>=1.15f && (!mainWing || level>0 && r.Center.z<69)) WallExhibition(w,r.Depth);
            }
            Box("Притолока",V(0,2.825f,z),V(1.2f,1.15f,.18f),roomWall);
            Detail(V(0,2.255f,z-.1f),V(1.4f,.11f,.14f),trimMat);
            if(mainWing || media || paneled)
            {
                if(!oak && !paneled) Detail(V(0,2.73f,z-.093f),V(1.2f,.99f,.008f),ivoryPaint);
                if(!media || r.Number!="А-404-I")
                {
                    Detail(V(0,2.48f,z-.112f),V(.72f,.24f,.045f),wc?blue:paper);
                    Sign(wc?"WC":r.Number,V(0,2.48f,z-.14f),.125f,Yaw(0),wc?Color.white:chairMat.color);
                }
                if(oak || paneled) Detail(V(0,2.83f,z-.11f),V(1.36f,1.07f,.04f),walnut);
            }
            else
            {
                Detail(V(0,2.545f,z-.145f),V(1.52f,.39f,.075f),wc?blue:navy);
                Detail(V(-.69f,2.545f,z-.19f),V(.06f,.38f,.016f),gold);
                string label=wc?"WC":r.Number;
                Sign(label,V(.035f,2.55f,z-.19f),Mathf.Min(.218f,1.38f/label.Length),Quaternion.identity,Color.white);
            }
            HingedDoor.Create(root,frame.MultiplyPoint3x4(V(0,0,z)),frame.rotation,1.2f,2.22f,.1f,
                leafMat,metal,"room-"+r.Number,false,false,r.Kind=="library");
        }

        static void Windows(float w,float d,bool full,bool b)
        {
            float available=full?w-.5f:w-4;
            if(available<1.6f)
            {
                Detail(V(0,2.84f,d/2-.2f),V(w-.56f,.38f,.045f),windowMat);
                return;
            }
            int count=full?Mathf.Max(2,Mathf.RoundToInt(available/2.1f)):2;
            float span=available/count;
            for(int i=0;i<count;i++)
            {
                float x=full?(i-(count-1)*.5f)*span:(i==0?-1:1)*(w/2-.18f-span/2);
                float z=d/2-.23f;
                Detail(V(x,1.86f,z),V(span-.04f,1.99f,.09f),ice);
                Detail(V(x,1.86f,z-.055f),V(span-.16f,1.82f,.035f),b?windowMat:litGlass);
                Detail(V(x,1.86f,z-.1f),V(.055f,1.9f,.06f),ice);
                Sill(V(x,.85f,z-.24f),V(span,.07f,.53f),ice);
                int slats=Mathf.Clamp(Mathf.RoundToInt(span*5),2,18);
                for(int j=0;j<slats;j++) Detail(V(x+span*((j+.5f)/slats-.5f),1.88f,z-.18f),
                    V(.075f,1.78f,.024f),blindMat,Yaw(28));
                Detail(V(x,.43f,z-.09f),V(span*.8f,.55f,.15f),porcelain);
            }
        }

        static void TeachingWall(float w,float d,string number)
        {
            float end=d/2-.29f,bw=Mathf.Min(3.55f,w-.6f);
            Detail(V(0,1.77f,end),V(bw+.12f,1.45f,.12f),ice);
            Detail(V(0,1.77f,end-.08f),V(bw,1.32f,.065f),boardMat);
            Detail(V(0,1.1f,end-.16f),V(bw,.045f,.28f),silver);
            foreach(int s in Both) Detail(V(s*bw*.26f,1.77f,end-.12f),V(.028f,1.32f,.03f),silver);
            Detail(V(.3f,1.15f,end-.19f),V(.22f,.07f,.12f),wood);
            if(bw<2.6f || !int.TryParse(number.Substring(number.LastIndexOf('-')+1),out int id) || id%3!=0) return;
            Detail(V(0,2.88f,end-.3f),V(2.7f,.17f,.18f),metal);
            Detail(V(0,2.03f,end-.4f),V(2.5f,1.6f,.035f),screenMat);
            Detail(V(0,1.22f,end-.4f),V(2.55f,.045f,.06f),metal);
            Detail(V(0,3.01f,end-3),V(.11f,.31f,.11f),metal);
            Detail(V(0,2.85f,end-3),V(.55f,.19f,.43f),screenMat);
            Detail(V(0,2.85f,end-2.78f),V(.14f,.12f,.06f),glass);
        }

        static Vector3 Seats(float width,float depth,bool lateral)
        {
            // Reserve a continuous aisle in front of the side entrance, or at the back
            // for a narrow end entrance. Reuse the full desk mesh in large classrooms.
            if(width>=7.7f && depth>=11.4f)
            {
                Vector3 p=V(lateral?-.42f:0,0,.4f);
                ClassroomFurniture.Place(frame.MultiplyPoint3x4(p),frame.rotation,root,wood,metal,chairMat);
                return p+Vector3.up*.85f;
            }
            int cols=width>=7.35f?3:width>=5.2f?2:1;
            int rows=Mathf.Clamp(Mathf.FloorToInt((depth-2.5f)/1.44f),2,5);
            Vector3 target=Vector3.zero;
            for(int j=0;j<cols;j++)
            for(int i=0;i<rows;i++)
            {
                float x=(j-(cols-1)*.5f)*1.92f;
                if(lateral) x-=.42f;
                if(cols==1 && width<4.2f) x-=.33f;
                Vector3 p=V(x,0,(i-(rows-1)*.5f)*1.43f+.41f);
                // The cupboard occupies the back right corner of an end-entry room.
                if(!lateral && width>=4.8f && x+.76f>width/2-.93f && p.z< -depth/2+3.45f) continue;
                TwinDesk(p);
                if(j==0 && i==rows-1) target=p+Vector3.up*.85f;
            }
            return target;
        }

        static void TwinDesk(Vector3 p)
        {
            Box("Парта",p+V(0,.77f,0),V(1.42f,.075f,.63f),wood);
            Detail(p+V(0,.5f,.26f),V(1.32f,.4f,.04f),walnut);
            foreach(int s in Both)
            {
                Detail(p+V(s*.61f,.38f,0),V(.055f,.73f,.055f),metal);
                Detail(p+V(s*.61f,.05f,0),V(.06f,.055f,.55f),metal);
                Vector3 c=p+V(s*.35f,0,-.66f);
                Detail(c+V(0,.44f,0),V(.42f,.06f,.41f),chairMat);
                Detail(c+V(0,.75f,-.21f),V(.42f,.2f,.055f),chairMat);
                foreach(int k in Both)
                {
                    Detail(c+V(k*.175f,.4f,-.17f),V(.029f,.79f,.03f),metal);
                    Detail(c+V(k*.175f,.22f,.15f),V(.029f,.44f,.03f),metal);
                }
            }
            Box("Ряд стульев",p+V(0,.44f,-.66f),V(1.1f,.32f,.39f),chairMat).GetComponent<Renderer>().enabled=false;
        }

        static void Auditorium(float w,float d)
        {
            int rows=Mathf.FloorToInt((d-6)/1.55f);
            for(int i=0;i<rows;i++)
                foreach(int s in Both)
                {
                    float width=w/2-2.55f,z=-d/2+3.1f+i*1.55f,x=s*(width/2+1.15f);
                    Box("Лекционная парта",V(x,.77f,z),V(width,.1f,.48f),wood);
                    Box("Скамья",V(x,.46f,z-.67f),V(width,.1f,.44f),walnut);
                    for(int j=0;j<4;j++)
                    {
                        float u=x+width*(j-1.5f)/3.45f;
                        Detail(V(u,.37f,z),V(.1f,.73f,.42f),metal);
                        Detail(V(u,.22f,z-.67f),V(.1f,.43f,.39f),metal);
                    }
                }
            Box("Кафедра",V(-1.85f,.55f,d/2-2.1f),V(1.1f,1.1f,.6f),walnut);
            Detail(V(0,1.82f,d/2-.58f),V(5.5f,2.25f,.055f),screenMat);
        }


    }
}
