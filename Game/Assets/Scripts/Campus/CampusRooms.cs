using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void PlaceRooms(int building,int level)
        {
            var plans=CampusLayout.Rooms(building,level);
            if(plans.Count==0) return;
            if(building==1 && level>=2)
            {
                foreach(var room in plans)
                {
                    frame=Matrix4x4.TRS(room.Center,Yaw(room.Rotation),Vector3.one);
                    foreach(int side in Both)
                    {
                        if(level==3 && room.Center.x==76 && side==1) continue;
                        Box("Граница лаборатории",V(side*(room.Width/2-.055f),H/2,0),V(.11f,H,room.Depth),interiorWall);
                    }
                    if(room.Kind=="closedRear")
                        Box("Торец закрытого зала",V(0,H/2,-room.Depth/2),V(room.Width,H,.16f),interiorWall);
                    else LabFront(room,level);
                }
                frame=Matrix4x4.identity;
                return;
            }
            // Give the objects different wings of the floor. Every target is a table
            // in a regular classroom, never a service room or a stair enclosure.
            var eligible=plans.FindAll(r=>(r.Kind=="classroom" || r.Kind=="tiered") && r.Width>=(building==2 && level==3?3f:3.3f) && r.Depth>7);
            var book=building==1?plans.Find(r=>r.Number=="А-211"):eligible[eligible.Count/4];
            if(building==2 && level==1) book=plans.Find(r=>r.Number=="Б-212");
            var page=building==1?plans.Find(r=>r.Number=="А-218"):eligible[eligible.Count*3/4];
            bool hasBook=building!=0 || level!=1;
            // Keep the original network IDs, including the roll-call notebook 2-0.
            int bookSlot=building==2 ? (level==1?0:level==3?1:2) : level;
            var rooms=root;
            foreach(var r in plans)
            {
                root=Group(rooms,r.Number);
                frame=Matrix4x4.TRS(r.Center,Yaw(r.Rotation),Vector3.one);
                if(r.Kind=="closed")
                {
                    FixedDoor("room-"+r.Number,r.Number,V(0,0,-r.Depth/2),0,r.Width,r.Number=="Б-220"?blue:oakPanel);
                    Box("Торец закрытого кабинета",V(r.Width/2,H/2,0),V(.14f,H,r.Depth),ivoryPaint);
                    continue;
                }
                var marker=new GameObject("Границы "+r.Number);
                marker.transform.SetParent(root,false);
                marker.transform.SetPositionAndRotation(r.Center,frame.rotation);
                var info=marker.AddComponent<CampusRoom>();
                info.Number=r.Number; info.Kind=r.Kind;
                info.Width=r.ClearWidth; info.Length=r.ClearDepth; info.Height=r.Height;
                info.DoorOffset=r.DoorOffset;
                if(r.Kind=="service")
                {
                    Box("Стена у марша",V(0,H/2,.94f),V(2,H,.12f),ivoryPaint);
                    Box("Стена у площадки",V(-.94f,H/2,0),V(.12f,H,2),ivoryPaint);
                    DoorSurround(r,building,level,ivoryPaint,level==1?oakPanel:walnut);
                    Box("Тумба",V(.41f,.42f,.65f),V(.89f,.84f,.44f),oakPanel);
                    for(int i=0;i<3;i++) Detail(V(.41f,.91f+i*.084f,.65f),V(.54f,.08f,.37f),i==1?navy:paper);
                    Lamp(V(0,3.1f,0),true);
                    continue;
                }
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
                        Action("Notebook",desk,V(.35f,.08f,.48f),red,"book",building+"-"+bookSlot);
                    if(r.Number==page.Number)
                        Action("Loose page",desk,V(.28f,.035f,.38f),paper,"page",building+"-page-"+level);
                    continue;
                }
                detailLayer=IndoorFixtures;
                bool b=building==2;
                float w=r.Width,d=r.Depth;
                bool wc=r.Kind=="restroom";
                bool teaching=building==1 && !wc;
                Material inside=teaching?peachPaint:building==2?ivoryPaint:hallPlaster;
                Material door=b && level==1?oakPanel:building==1?(r.Rotation>0?blue:oakPanel):walnut;
                Detail(V(0,3.19f,0),V(w-.24f,.025f,d-.16f),ceilingMat);
                Detail(V(0,.012f,0),V(w-.28f,.024f,d-.2f),wc?floorFinish:b?labFloor:teaching?labFloor:hallFloor);
                foreach(int s in Both)
                {
                    if(level==3 && r.Center.x==-76 && s==-1) continue;
                    Box("Перегородка",V(s*(w/2-.07f),1.7f,0),V(.14f,H,d),inside);
                }
                if(wc) Box("Стена санузла",V(0,1.7f,d/2-.1f),V(w-.27f,H,.14f),inside);
                DoorSurround(r,building,level,inside,door);

                // Keep the corridor and room shell visible farther than the desks.
                detailLayer=Furnishings;
                if(wc) { Washroom(w,d); detailLayer=0; continue; }
                bool large=r.Kind=="lecture";
                TeachingWindows(w,d);
                {
                    var previous=frame;
                    frame*=Matrix4x4.Rotate(Yaw(90));
                    float breadth=d, length=w;
                    if(teaching) ClassroomBoard(breadth,length); else TeachingWall(breadth,length,r.Number);
                    Vector3 target;
                    if(large) { Auditorium(breadth,length); target=Vector3.zero; }
                    else target=teaching || length<6.7f?TeachingDesks(breadth,length):Seats(breadth,length);
                    if(hasBook && r.Number==book.Number)
                    {
                        var notebook=Action("Notebook",target,V(.35f,.08f,.48f),red,"book",building+"-"+bookSlot);
                        if(b && level==1)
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
                    if(teaching)
                    {
                        if(r.Number=="А-205" || r.Number=="А-220")
                            Action("Notebook",target,V(.35f,.08f,.48f),red,"book",r.Number=="А-205"?"1-0":"1-3");
                        if(r.Number=="А-209" || r.Number=="А-207" || r.Number=="А-226")
                            Action("Loose page",target,V(.28f,.035f,.38f),paper,"page",
                                r.Number=="А-209"?"1-page-0":r.Number=="А-207"?"1-page-2":"1-page-3");
                    }
                    if(b && level==2 && r.Number=="Б-319")
                        Action("Loose page",target,V(.28f,.035f,.38f),paper,"page","2-page-0");
                    frame=previous;
                }
                if(!teaching && w>=4.8f && d>7 && !large)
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
            float w=r.Width,z=-r.Depth/2,offset=r.Kind=="tiered"?0:r.DoorOffset;
            var saved=frame;
            frame*=Matrix4x4.Translate(V(offset,0,0));
            bool mainWing=building==0 && r.Depth<10;
            bool oak=mainWing && level==2 && Mathf.Abs(r.Center.x)<36;
            bool paneled=building==0 && level==2 && r.Number=="Г-316";
            bool wc=r.Kind=="restroom", mural=building==1 && level==1;
            if(paneled) leafMat=bronze;
            if(mainWing) leafMat=oak?rosewood:Mathf.Abs(r.Center.x)>58?bronze:oakPanel;
            var trimMat=mural?(r.Rotation>0?gold:navy):building==0?walnut:metal;
            foreach(int s in Both)
            {
                float jamb=(w-1.2f)/2-s*offset;
                float x=s*(.6f+jamb/2);
                Box("Простенок",V(x,1.7f,z),V(jamb,H,.18f),roomWall);
                Detail(V(x,.095f,z-.11f),V(jamb,.16f,.046f),slate);
                Detail(V(s*.652f,1.15f,z-.1f),V(.105f,2.3f,.14f),trimMat);
                if(jamb<.78f) continue;
                if(mainWing && !oak)
                    Detail(V(x,1.59f,z-.093f),V(jamb,3.18f,.008f),ivoryPaint);
                if(paneled) { PanelDisplay(x,z,jamb,true); continue; }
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
                else if(building==2)
                {
                    BetaPanel(x,z,jamb,r,level);
                }
                else if(mural)
                {
                    Detail(V(x,1.58f,z-.11f),V(jamb-.03f,2.98f,.03f),ice);
                    SciencePanel(x,z,jamb,r);
                    Detail(V(s*.77f,1.13f,z-.165f),V(.23f,2.26f,.07f),trimMat);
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
            if(mainWing || paneled)
            {
                if(!oak && !paneled) Detail(V(0,2.73f,z-.093f),V(1.2f,.99f,.008f),ivoryPaint);
                Detail(V(0,2.48f,z-.112f),V(.72f,.24f,.045f),wc?blue:paper);
                    Sign(wc?"WC":r.Number,V(0,2.48f,z-.14f),.125f,Yaw(0),wc?Color.white:chairMat.color);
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
            frame=saved;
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

        static Vector3 Seats(float width,float depth)
        {
            // Reserve a continuous aisle in front of the side entrance.
            // Reuse the full desk mesh in large classrooms.
            if(width>=7.7f && depth>=11.4f)
            {
                Vector3 p=V(-.42f,0,.4f);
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
                x-=.42f;
                if(cols==1 && width<4.2f) x-=.33f;
                Vector3 p=V(x,0,(i-(rows-1)*.5f)*1.43f+.41f);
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
                    if(s>0 && z>-.96f && z<1.56f) continue; // entry aisle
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
