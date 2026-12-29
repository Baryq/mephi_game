using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material exhibitBlue,exhibitPhotos,orangeSeat,blackTable,conveyor;

        // Rectangles on the supplied 1280 × 721 photo 8. Give the staggered
        // boxes real depth so the exhibit also reads from the side of the lobby.
        static void ExhibitCubes(int side)
        {
            if(!exhibitPhotos)
            {
                exhibitPhotos=Surface("Exhibit50",Vector2.one);
                exhibitBlue=Mat(new Color(.044f,.15f,.49f));
                orangeSeat=Mat(new Color(.93f,.34f,.09f));
                conveyor=Mat(new Color(.077f,.101f,.117f));
            }
            float center=side*28.5f;
            void Cube(float x,float y,float width,float height,float depth,float u,float v,float w,float h)
            {
                float z=-1.87f+depth;
                Box("Фотокуб",V(center+x,H+y,-1.87f+depth/2),V(width,height,depth),exhibitBlue);
                var crop=new Rect(u/1280,1-(v+h)/721,w/1280,h/721);
                Picture("Фото МИФИ",CampusLayout.Fifty(center+x,H+y,z+.012f),Yaw(0),width-.051f,height-.064f,exhibitPhotos,crop);
                foreach(int s in Both)
                {
                    Detail(V(center+x+s*width/2,H+y,z+.024f),V(.034f,height,.04f),chairMat);
                    Detail(V(center+x,H+y+s*height/2,z+.024f),V(width,.035f,.04f),chairMat);
                }
            }
            if(side<0)
            {
                Box("Карьерный портал",V(-36.91f,H+.94f,-1.62f),V(.92f,1.88f,.28f),exhibitBlue);
                Picture("Старт карьеры",CampusLayout.Fifty(-36.91f,H+.94f,-1.47f),Yaw(0),.9f,1.86f,
                    exhibitPhotos,new Rect(1069f/1280,206f/721,81f/1280,165f/721));
                Orb(V(-36.91f,H+1.9f,-1.62f),V(.22f,.22f,.19f),exhibitBlue);
            }
            Box("Синий постамент",V(center,H+.14f,-1.48f),V(4.14f,.28f,.8f),exhibitBlue);
            Cube(1.43f,.74f,1.18f,.92f,.61f,3,342,99,69);
            Cube(1.43f,1.72f,1.18f,1.04f,.47f,48,215,164,119);
            Cube(.41f,.68f,.84f,.8f,.84f,118,423,110,125);
            Cube(.41f,1.49f,.84f,.82f,.66f,225,314,110,93);
            Cube(.41f,2.25f,.84f,.7f,.76f,225,208,109,91);
            Cube(-.66f,.73f,1.29f,.9f,.71f,343,424,154,91);
            Cube(-.66f,1.52f,1.29f,.68f,.79f,342,330,160,79);
            Cube(-.66f,2.3f,1.29f,.88f,.58f,344,211,167,108);
            Cube(-1.68f,.7f,.75f,.84f,.56f,515,420,84,86);
            Cube(-1.68f,1.46f,.75f,.68f,.49f,522,319,76,88);
            Cube(-1.68f,2.11f,.75f,.62f,.57f,525,246,73,71);
        }

        static void FacilityRoom(FacilityPlan plan)
        {
            float w=plan.Width,d=plan.Length;
            var marker=Group(root,plan.Number);
            marker.SetPositionAndRotation(plan.Center,frame.rotation);
            var info=marker.gameObject.AddComponent<CampusRoom>();
            info.Number=plan.Number; info.Kind=plan.Kind;
            info.Width=w-.28f; info.Length=d-.2f; info.Height=3.2f;
            info.DoorOffset=plan.Entrances[0];
            if(plan.Kind=="coffee")
            {
                AtomicCounter(plan);
                return;
            }
            if(plan.Kind=="restroom")
            {
                var room=new RoomPlan {Number=plan.Number,Kind=plan.Kind,Width=w,Depth=d,Center=plan.Center,Rotation=plan.Rotation};
                foreach(int side in Both) Box("Стена санузла",V(side*(w/2-.07f),H/2,0),V(.14f,H,d),hallStone);
                Box("Торец санузла",V(0,H/2,d/2-.1f),V(w,H,.16f),hallStone);
                DoorSurround(room,3,0,hallStone,oakPanel);
                Sign(plan.Label.EndsWith("Ж")?"Ж":"М",V(.49f,2.55f,-d/2-.19f),.185f,Yaw(0),Color.white);
                Washroom(w,d);
                return;
            }
            bool large=plan.Kind=="office" || plan.Kind=="dining";
            if(large)
            {
                GlazedPortals(plan);
            }
            else
            {
                int windows=plan.Number=="50-203"?1:-1;
                Box("Стена буфета",V(-windows*(w/2-.07f),H/2,0),V(.14f,H,d),hallStone);
                WindowBand(frame.MultiplyPoint3x4(V(windows*w/2,0,0)),180,d,H,.64f,2.77f);
                Box("Торец",V(0,H/2,d/2-.1f),V(w,H,.16f),hallStone);
                // Both closed service doors line up across the unbuilt central bay.
                FixedDoor("staff-"+plan.Number,"ЗАКРЫТО",V(windows>0?-4.65f:1.65f,0,d/2-.29f),0,1.49f,walnut);
                BuffetFront(plan);
            }
            Detail(V(0,3.21f,0),V(w-.14f,.02f,d-.18f),ceilingMat);
            int nx=Mathf.CeilToInt(w/5.5f), nz=Mathf.CeilToInt(d/5.5f);
            for(int i=0;i<nx;i++) for(int j=0;j<nz;j++)
                Lamp(V(w*((i+.5f)/nx-.5f),3.12f,d*((j+.5f)/nz-.5f)),false);
            if(plan.Kind=="dining") OrangeHall(plan);
            else if(plan.Kind=="office") StudentOffice(plan);
            else Buffet(plan);
        }

        static void GlazedPortals(FacilityPlan plan)
        {
            float z=-plan.Length/2;
            Box("Над входами",V(0,2.94f,z),V(30,.92f,.25f),hallStone);
            Box("Стена между входами",V(0,1.24f,z),V(9.8f,2.48f,.25f),hallStone);
            foreach(int s in Both)
            {
                Box("Простенок",V(s*12.55f,1.24f,z),V(4.9f,2.48f,.25f),hallStone);
                float mid=7.5f*s;
                Box("Неподвижная секция",V(mid,1.24f,z),V(1.04f,2.48f,.059f),EntranceGlass);
                foreach(int edge in Both)
                {
                    Detail(V(mid+.49f*edge,1.24f,z),V(.068f,2.48f,.102f),ice);
                    Detail(V(mid+2.6f*edge,1.24f,z),V(.067f,2.48f,.14f),ice);
                }
                foreach(float h in new[]{.06f,.43f,2.42f}) Detail(V(mid,h,z),V(1.04f,.11f,.086f),ice);
                Detail(V(mid,2.49f,z),V(5.26f,.1f,.15f),ice);
                Sign(plan.Label,V(mid,2.81f,z-.14f),.19f,Yaw(0),navy.color);
            }
            var doors=plan.Entrances;
            for(int i=0;i<doors.Length;i++)
            {
                // Two opening pairs flank one fixed light. Each leaf has its own handle.
                bool reverse=i%2==1;
                HingedDoor.Create(root,frame.MultiplyPoint3x4(V(doors[i],0,z)),frame.rotation*Yaw(reverse?180:0),
                    1.04f,2.45f,.08f,ice,silver,"room-"+plan.Number+(i==0?"":"-"+i),false,false,true,reverse);
            }
        }

        static void BuffetFront(FacilityPlan plan)
        {
            float z=-plan.Length/2, edge=-plan.Width/2;
            var doors=plan.Entrances;
            for(int i=0;i<doors.Length;i++)
            {
                bool pair=plan.Number=="50-205" && i==1;
                float half=pair?1.12f:.72f;
                // The marker is the centre of the clear opening of the right leaf.
                float x=doors[i]-(pair?.56f:0), end=x-half;
                Box("Стена буфета",V((edge+end)/2,H/2,z),V(end-edge,H,.19f),hallStone);
                Box("Притолока",V(x,2.85f,z),V(half*2,1.1f,.19f),hallStone);
                if(pair) LobbyBuffetDoors(x,z);
                else if(plan.Number=="50-205") OpenBuffetLeaf(x,z);
                else
                {
                    var saved=frame;
                    frame*=Matrix4x4.TRS(V(x-.72f,0,z-.12f),Yaw(93),Vector3.one);
                    TimberLeaf(1.38f,1,rosewood,"Вход в буфет у офиса");
                    frame=saved;
                }
                Detail(V(x,2.58f,z-.13f),V(1.87f,.34f,.08f),navy);
                Sign("БУФЕТ",V(x,2.58f,z-.18f),.17f,Yaw(0),Color.white);
                edge=x+half;
            }
            Box("Стена буфета",V((edge+plan.Width/2)/2,H/2,z),V(plan.Width/2-edge,H,.19f),hallStone);
        }

        static void LobbyBuffetDoors(float x,float z)
        {
            var saved=frame;
            foreach(int side in Both)
            {
                Detail(V(x+side*1.14f,1.15f,z),V(.102f,2.3f,.23f),oakPanel);
                frame=saved*Matrix4x4.TRS(V(x+side*1.12f,0,z-(side>0?.12f:0)),Yaw(side>0?-103:0),Vector3.one);
                TimberLeaf(1.11f,-side,oakPanel,side>0?"Правая створка наружу":"Левая створка закрыта");
                frame=saved;
            }
            Detail(V(x,2.29f,z),V(2.4f,.12f,.25f),oakPanel);
        }

        static void TimberLeaf(float width,int direction,Material woodFinish,string name)
        {
            float x=direction*width/2;
            Box(name,V(x,1.14f,0),V(width,2.28f,.082f),woodFinish);
            foreach(int face in Both)
            {
                foreach(float h in new[]{.51f,1.53f})
                {
                    float height=h<1?.65f:1.04f;
                    Detail(V(x,h,face*.05f),V(width-.245f,height,.025f),walnut);
                    Detail(V(x,h,face*.072f),V(width-.34f,height-.1f,.036f),woodFinish);
                }
                float handle=direction*(width-.105f);
                Detail(V(handle,1.06f,face*.079f),V(.058f,.23f,.078f),silver);
                Detail(V(handle-direction*.077f,1.11f,face*.117f),V(.19f,.04f,.04f),silver);
            }
        }

        // Seen from the canteen, the hinge is at the left jamb. The leaf is
        // fixed on the canteen side and has no interaction or network state.
        static void OpenBuffetLeaf(float x,float z)
        {
            foreach(int s in Both)
                Detail(V(x+s*.73f,1.14f,z),V(.09f,2.28f,.24f),walnut);
            Detail(V(x,2.27f,z),V(1.55f,.09f,.24f),walnut);
            var saved=frame;
            frame*=Matrix4x4.TRS(V(x-.72f,0,z-.12f),Yaw(105),Vector3.one);
            Box("Открытая дверь в буфет",V(.71f,.425f,0),V(1.42f,.83f,.065f),walnut);
            Box("Стекло двери буфета",V(.71f,1.48f,0),V(1.21f,1.28f,.018f),EntranceGlass);
            foreach(float edge in new[]{.055f,1.365f})
                Box("Обвязка двери буфета",V(edge,1.48f,0),V(.11f,1.28f,.065f),walnut);
            Box("Верх двери буфета",V(.71f,2.18f,0),V(1.42f,.12f,.065f),walnut);
            foreach(int face in Both)
            {
                Detail(V(1.36f,1.07f,face*.04f),V(.08f,.23f,.025f),silver);
                Detail(V(1.36f,1.1f,face*.08f),V(.04f,.04f,.1f),silver);
                Detail(V(1.27f,1.1f,face*.13f),V(.22f,.04f,.04f),silver);
            }
            frame=saved;
        }

        static void StudentOffice(FacilityPlan plan)
        {
            float rear=plan.Length/2;
            Box("Задняя стена студофиса",V(0,H/2,rear),V(plan.Width,H,.2f),ivoryPaint);
            foreach(int side in Both)
            {
                float door=side*7.5f;
                FixedDoor(side<0?"conference-1":"conference-2","ЗАКРЫТО",V(door,0,rear-.21f),0,2.1f,slate);
                foreach(int edge in Both)
                {
                    Detail(V(door+edge*.49f,1.37f,rear-.331f),V(.83f,1.63f,.023f),chairMat);
                    Detail(V(door+edge*.127f,1.04f,rear-.37f),V(.044f,.37f,.066f),silver);
                }
                Detail(V(door,2.58f,rear-.324f),V(2.51f,.34f,.06f),navy);
                Sign("КОНФЕРЕНЦ-ЗАЛ   "+(side<0?"1":"2"),V(door,2.58f,rear-.361f),.145f,Yaw(0),Color.white);
                ScreeningRoom(side<0?-2.35f:3.42f);
                LoungeSeat(V(side*3.48f,0,-13.22f),0,navy,1);
                LoungeSeat(V(side*2.47f,0,-13.22f),0,navy,1);
                LowTable(V(side*2.96f,0,-12.15f));
                Pouffe(V(side*1.44f,0,-13.22f),chairMat);
                // Slatted work ledges by the columns at the entrance.
                Box("Стойка у колонны",V(side*5.19f,.54f,-9.37f),V(.83f,1.08f,.52f),oakPanel);
                Detail(V(side*5.19f,1.095f,-9.37f),V(1.02f,.072f,.66f),wood);
                for(int l=-6;l<=6;l++)
                    Detail(V(side*5.19f+l*.063f,.55f,-9.644f),V(.039f,1.02f,.042f),wood);
                for(int i=0;i<4;i++)
                {
                    float z=-10+i*6.6f;
                    foreach(float x in new[]{5.98f,10.06f})
                    {
                        Box("Колонна офиса",V(side*x,1.6f,z),V(.52f,3.2f,.52f),hallStone);
                        Detail(V(side*x,.08f,z),V(.56f,.16f,.56f),slate);
                    }
                    Detail(V(10.06f*side,2.32f,z-.33f),V(1.05f,.62f,.1f),blackTable);
                    Detail(V(10.06f*side,2.32f,z-.39f),V(.99f,.55f,.015f),navy);
                    Pouffe(V(side*9.28f,0,z),i%2==0?navy:chairMat);
                }
                // Bare ducts, cross beams and strings of frosted globes in photos 9–12.
                float ductX=side*11.37f;
                QueueGeometry(unitCylinder,frame*Matrix4x4.TRS(V(ductX,2.92f,0),
                    Quaternion.Euler(90,0,0),V(.37f,13.89f,.37f)),silver,detailLayer);
                for(int i=0;i<8;i++)
                {
                    float z=-12.25f+3.5f*i;
                    Detail(V(side*7.42f,3.14f,z),V(14.86f,.14f,.29f),ivoryPaint);
                    foreach(float x in new[]{7.56f,12.42f})
                    {
                        Detail(V(side*x,2.95f,z),V(.018f,.46f,.018f),metal);
                        Orb(V(side*x,2.65f,z),V(.256f,.256f,.256f),glow);
                    }
                }
                foreach(float z in new[]{4.8f,8.35f})
                {
                    LoungeSeat(V(side*4.85f,0,z),-90*side,navy,3);
                    if(z>6) Pouffe(V(side*3.79f,0,z-.9f),steelBlue);
                    LowTable(V(side*3.89f,0,z+.31f));
                }
                for(int i=0;i<8;i++)
                {
                    float z=-12.0f+3.45f*i;
                    if(side<0 && z< -3.1f) continue;
                    for(int j=0;j<5;j++)
                        Detail(V(side*14.77f,1.75f,z+.14f*j),V(.051f,2.07f,.146f),blue,Yaw(side*21));
                }
            }
            foreach(float x in new[]{-10.06f,-5.98f,5.98f,10.06f})
                Detail(V(x,.007f,0),V(.072f,.014f,27.74f),limestone);
            foreach(float z in new[]{-10f,-3.4f,3.2f,9.8f})
                Detail(V(0,.01f,z),V(29.72f,.015f,.074f),slate);
            Detail(V(0,2.24f,rear-.137f),V(6.9f,1.17f,.051f),navy);
            Sign("СТУДЕНЧЕСКИЙ ОФИС",V(0,2.25f,rear-.17f),.36f,Yaw(0),ice.color);
            HolidayTree(V(4.44f,0,11.56f));
            foreach(int s in Both) Plant(V(2.74f*s,0,12.89f));
            foreach(int s in Both)
                LoungeSeat(V(s*4.86f,0,1.44f),-90*s,navy,1);
            foreach(float z in new[]{-7.15f,-3.36f,.43f,4.22f,8.01f})
            {
                LoungeSeat(V(-13.65f,0,z),90,navy,3);
                LowTable(V(-12.22f,0,z));
            }
            // Parallel to the window workstations, with a cross aisle at each column.
            var saved=frame;
            frame*=Matrix4x4.Rotate(Yaw(90));
            foreach(float bay in new[]{-6.7f,-.1f,6.5f})
                StudyTable(V(-bay,0,-10.04f),5.24f,6,steelBlue);
            frame=saved;
            foreach(float bay in new[]{-6.7f,-.1f,6.5f})
            {
                Box("Общий компьютерный стол",V(9.85f,.66f,bay),V(4.02f,.08f,1.86f),wood);
                foreach(float x in new[]{8.01f,9.85f,11.69f})
                    Detail(V(x,.31f,bay),V(.095f,.62f,1.66f),metal);
                foreach(int side in Both)
                    OfficeComputers(9.85f,bay+side*.46f,side>0?0:180,3,-1);
            }
            foreach(float z in new[]{-10.81f,-7.21f,-3.61f,-.01f,3.59f,7.19f,10.79f})
                OfficeComputers(13.71f,z,-90,2,plan.Page);
            foreach(float z in new[]{8.29f,11.42f}) StudyTable(V(0,0,z),3.64f,4,steelBlue);
        }

        static void OfficeComputers(float x,float z,float yaw,int count,int page)
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(V(x,0,z),Yaw(yaw),Vector3.one);
            for(int i=0;i<count;i++)
            {
                bool island=page<0;
                var p=V((i-(count-1)*.5f)*(island?1.31f:1.54f),island?-.14f:0,0);
                if(island)
                {
                    Box("Стул у компьютера",p+V(0,.52f,.83f),V(.5f,.09f,.47f),trim);
                    Detail(p+V(0,.74f,1.04f),V(.5f,.43f,.075f),trim);
                    Detail(p+V(0,.31f,.83f),V(.1f,.34f,.1f),metal);
                    Detail(p+V(0,.162f,.83f),V(.45f,.044f,.45f),metal);
                }
                else Desk(p);
                Detail(p+V(0,.965f,-.15f),V(.08f,.25f,.08f),metal);
                Detail(p+V(0,1.25f,-.15f),V(.72f,.43f,.07f),blackTable);
                Detail(p+V(0,1.25f,-.109f),V(.665f,.38f,.017f),navy);
                Detail(p+V(0,.86f,.14f),V(.5f,.035f,.17f),trim);
                Detail(p+V(.34f,.86f,.14f),V(.08f,.037f,.13f),chairMat);
            }
            if(page>=0 && (z==3.59f || z== -7.21f))
                Action("Loose page",V(-1.22f,.874f,.13f),V(.28f,.035f,.38f),paper,"page",z>0?"50-"+page:"50-0");
            frame=saved;
        }

        static void ScreeningRoom(float screenZ)
        {
            // Both banks face deeper into the office. Leave both side aisles open.
            var saved=frame;
            frame*=Matrix4x4.Translate(V(0,0,screenZ));
            Box("Стена экранов",V(0,1.55f,0),V(6,3.1f,.2f),navy);
            Detail(V(0,1.64f,-.129f),V(4.59f,2.23f,.08f),metal);
            Detail(V(0,1.64f,-.178f),V(4.43f,2.08f,.024f),screenMat);
            Detail(V(0,2.98f,-1.47f),V(6,.26f,2.9f),navy);
            foreach(int s in Both)
            {
                Box("Портал кинозала",V(s*2.9f,1.48f,-.57f),V(.17f,2.96f,.99f),navy);
                Detail(V(s*1.63f,2.827f,-1.55f),V(1.25f,.026f,.075f),glow);
                Detail(V(s*2.53f,1.68f,-.176f),V(.26f,.58f,.24f),blackTable);
                // Open aisles on both sides. Six ordinary steps serve three terraces.
                for(int i=0;i<6;i++)
                {
                    float top=(i+1)*.16f;
                    Box("Ступень кинозала",V(s*2.43f,top/2,-3.215f-i*.43f),V(1.1f,top,.43f),limestone);
                    Detail(V(s*2.43f,top+.002f,-3.04f-i*.43f),V(1.09f,.004f,.056f),silver);
                    Detail(V(s*2.98f,top+.43f,-3.215f-i*.43f),V(.037f,.87f,.037f),metal);
                }
                Rail(V(s*2.98f,.95f,-3),V(s*2.98f,1.91f,-5.58f),.057f,metal);
            }
            for(int i=0;i<3;i++)
            {
                float top=(i+1)*.32f, z=-3.43f-i*.86f;
                Box("Ярус кинозала",V(0,top/2,z),V(3.76f,top,.86f),limestone);
                for(int j=-2;j<=2;j++)
                    Detail(V(j*.71f,top+.052f,z-.106f),V(.675f,.104f,.51f),navy);
            }
            Box("Спинка трибуны",V(0,1.55f,-5.62f),V(6,3.1f,.1f),navy);
            Detail(V(0,3.1f,-5.62f),V(6,.065f,.14f),metal);
            frame=saved;
        }

        static void Pouffe(Vector3 p,Material finish)
        {
            ScreenCollider(p+V(0,.22f,0),V(.54f,.44f,.54f));
            RoundDetail(p+V(0,.216f,0),.66f,.398f,finish);
            RoundDetail(p+V(0,.425f,0),.666f,.055f,finish);
            RoundDetail(p+V(0,.036f,0),.61f,.07f,metal);
        }

        static void LowTable(Vector3 p)
        {
            RoundDetail(p+V(0,.45f,0),.85f,.064f,porcelain);
            for(int j=0;j<3;j++)
            {
                Vector3 v=Yaw(j*120)*Vector3.forward;
                Rail(p+v*.31f,p+v*.22f+V(0,.43f,0),.052f,metal);
            }
            ScreenCollider(p+V(0,.24f,0),V(.6f,.46f,.6f));
        }

        static void LoungeSeat(Vector3 origin,float angle,Material textile,int count)
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(origin,Yaw(angle),Vector3.one);
            float width=.74f*count;
            Box("Мягкое кресло",V(0,.305f,0),V(width,.27f,.85f),textile);
            foreach(int s in Both)
            {
                Detail(V(s*(width/2-.055f),.52f,0),V(.11f,.41f,.84f),textile);
                foreach(int k in Both)
                    Detail(V(s*(width/2-.1f),.093f,k*.32f),V(.052f,.186f,.052f),silver);
            }
            for(int i=0;i<count;i++)
            {
                float x=(i-(count-1)*.5f)*.74f;
                Detail(V(x,.465f,.064f),V(.69f,.128f,.65f),textile);
                Detail(V(x,.69f,-.353f),V(.72f,.6f,.18f),textile,Quaternion.Euler(-7,0,0));
            }
            frame=saved;
        }

        static void StudyTable(Vector3 p,float width,int seats,Material upholstery)
        {
            Box("Общий стол",p+V(0,.76f,0),V(width,.077f,.88f),wood);
            foreach(int s in Both)
            {
                foreach(int k in Both) Detail(p+V(k*(width/2-.124f),.36f,s*.34f),V(.05f,.72f,.05f),metal);
                for(int i=0;i<seats;i++)
                {
                    var q=p+V((i-(seats-1)*.5f)*width/seats,0,s*.735f);
                    Box("Стул у стола",q+V(0,.45f,0),V(.454f,.06f,.45f),upholstery);
                    Detail(q+V(0,.652f,s*.206f),V(.45f,.34f,.045f),upholstery);
                    Orb(q+V(0,.816f,s*.206f),V(.45f,.23f,.046f),upholstery);
                    foreach(int l in Both) foreach(int k in Both)
                        Detail(q+V(l*.18f,.217f,k*.18f),V(.032f,.434f,.032f),metal);
                }
            }
        }

        static void CafeTable(Vector3 p,Material seat)
        {
            Box("Стол",p+V(0,.775f,0),V(2.12f,.075f,.86f),walnut);
            foreach(int i in Both)
            {
                Detail(p+V(i*.76f,.37f,0),V(.1f,.74f,.57f),blackTable);
                foreach(int j in Both)
                {
                    var q=p+V(i*.53f,0,j*.72f);
                    Box("Стул",q+V(0,.45f,0),V(.45f,.072f,.46f),seat);
                    Detail(q+V(0,.665f,j*.204f),V(.45f,.43f,.054f),seat);
                    foreach(int leg in Both)
                    {
                        Detail(q+V(leg*.18f,.22f,0),V(.035f,.44f,.035f),silver);
                        Detail(q+V(leg*.18f,.024f,0),V(.042f,.048f,.41f),blackTable);
                    }
                }
            }
        }

        static void Till(Vector3 p)
        {
            Detail(p+V(0,.05f,0),V(.55f,.1f,.42f),blackTable);
            Detail(p+V(0,.23f,0),V(.08f,.32f,.08f),metal);
            Detail(p+V(0,.42f,0),V(.58f,.39f,.07f),blackTable);
            Detail(p+V(0,.42f,-.04f),V(.51f,.31f,.012f),steelBlue);
            Detail(p+V(.46f,.09f,-.29f),V(.18f,.14f,.25f),blackTable);
            Detail(p+V(.46f,.165f,-.29f),V(.13f,.012f,.16f),mint);
        }

        static void PastryCase(float x,float z,int count,float baseY)
        {
            float width=count*.295f+.22f;
            for(int row=0;row<2;row++)
            {
                float y=baseY+.365f*row;
                Detail(V(x,y,z),V(width,.034f,.78f),slate);
                for(int i=0;i<count;i++)
                {
                    var pastry=V(x+(i-(count-1)*.5f)*.295f,y+.09f,z);
                    Orb(pastry,V(.265f,.157f,.274f),row==0?gold:walnut);
                    if(row==1)
                    {
                        Orb(pastry+V(0,.067f,0),V(.21f,.09f,.21f),porcelain);
                        Orb(pastry+V(0,.134f,0),V(.08f,.078f,.08f),red);
                    }
                    else for(int k=-1;k<=1;k++) Orb(pastry+V(k*.062f,.059f,0),V(.028f,.037f,.144f),paper);
                }
            }
            Detail(V(x,baseY+.385f,z-.4f),V(width,.81f,.025f),EntranceGlass);
            foreach(int edge in Both) Detail(V(x+edge*(width/2-.02f),baseY+.385f,z-.4f),V(.033f,.81f,.045f),silver);
            Detail(V(x,baseY+.795f,z),V(width,.045f,.84f),silver);
            Detail(V(x,baseY+.754f,z-.34f),V(width-.11f,.024f,.043f),glow);
        }

        static void Buffet(FacilityPlan plan)
        {
            if(plan.Number=="50-205")
            {
                CanteenBuffet();
                return;
            }
            float z=plan.Length/2-2;
            Box("Прилавок",V(2,.51f,z),V(10.64f,1.02f,.86f),walnut);
            Detail(V(2,1.045f,z),V(10.76f,.065f,1),porcelain);
            Till(V(2,1.08f,z));
            float back=plan.Length/2-.25f;
            Detail(V(2.16f,1.68f,back),V(11.25f,2.95f,.12f),greenWall);
            Sign("ВЫПЕЧКА     /     ДЕСЕРТЫ",V(1,2.35f,back-.08f),.26f,Yaw(0),Color.white);
            PastryCase(-1.35f,z,12,1.095f);
            for(int i=0;i<3;i++)
            {
                float x=4.18f+i*.91f;
                Detail(V(x,1.1f,z),V(.85f,.042f,.63f),slate);
                for(int j=0;j<4;j++) foreach(int side in Both)
                {
                    var bottle=V(x+.18f*(j-1.5f),1.12f,z+.14f*side);
                    RoundDetail(bottle+V(0,.14f,0),.15f,.28f,i==0?greenWall:i==1?gold:copper);
                    RoundDetail(bottle+V(0,.15f,0),.154f,.1f,paper);
                    RoundDetail(bottle+V(0,.31f,0),.076f,.068f,ice);
                }
            }
            OfficeBuffet();
            Action("Loose page",V(1.12f,1.102f,z-.31f),V(.28f,.035f,.38f),paper,"page","50-"+plan.Page);
        }

        static void CanteenBuffet()
        {
            // Seen from the till at 15–18 s. Tables are grouped around two aisles.
            foreach(float z in new[]{-6.46f,-2.93f,.60f})
            {
                StudyTable(V(-3.31f,0,z),2.15f,3,blackTable);
                StudyTable(V(2.45f,0,z),2.3f,3,blackTable);
                LoungeSeat(V(4.36f,0,z),-90,rosewood,3);
                Detail(V(-4.74f,.43f,z),V(.19f,.6f,2.6f),ice);
            }
            StudyTable(V(2.53f,0,4.14f),3.29f,4,blackTable);
            StudyTable(V(-2.29f,0,4.14f),1.38f,2,blackTable);
            foreach(float z in new[]{-8.26f,-4.68f,-1.16f,2.44f})
            {
                Detail(V(0,.012f,z),V(9.68f,.022f,.071f),slate);
                Box("Пилястра",V(4.73f,1.6f,z),V(.27f,3.2f,.58f),limestone);
                Plant(V(z== -8.26f || z== -1.16f?4.1f:3.26f,0,z));
            }
            foreach(float z in new[]{-4.67f,2.42f,6.12f})
            {
                float x=z>5?4.47f:3.88f;
                Box("Колонна буфета",V(x,1.61f,z),V(.5f,3.22f,.52f),limestone);
                Detail(V(x,1.59f,z-.271f),V(.495f,3.18f,.016f),silver);
            }
            foreach(float z in new[]{-8.6f,-1.21f,5.03f})
                Plant(V(-4.32f,0,z));
            // Reading shelf, planters and a metal drum by the left window.
            var shelf=V(-4.52f,0,3.65f);
            Box("Стеллаж",shelf+V(0,.54f,0),V(.45f,1.08f,1.72f),oakPanel);
            Detail(shelf+V(.23f,.54f,0),V(.018f,1.04f,1.66f),rosewood);
            for(int i=-2;i<=2;i++)
            {
                Detail(shelf+V(.27f,.54f,.42f*i),V(.17f,1.08f,.034f),wood);
                Detail(shelf+V(.27f,.54f+.26f*i,0),V(.17f,.034f,1.72f),wood);
            }
            for(int i=0;i<10;i++)
                Detail(shelf+V(.29f,.42f+(i%3)*.26f,-.79f+.114f*i),V(.14f,.197f,.062f),i%2==0?paper:navy);
            foreach(int s in Both)
            {
                var pot=shelf+V(.05f,1.16f,s*.43f);
                RoundDetail(pot,.295f,.198f,copper);
                for(int i=-3;i<=3;i++)
                {
                    var tip=pot+V(.13f*Mathf.Sin(i*2),.24f,.071f*i);
                    Orb(tip,V(.125f,.36f,.118f),leaf,i*18);
                    if(i%2==0) Orb(tip+V(0,.17f,0),V(.073f,.09f,.084f),red);
                }
            }
            Pouffe(V(-3.55f,0,3.81f),chairMat);
            var drum=V(-4.03f,0,2.32f);
            RoundDetail(drum+V(0,.416f,0),.614f,.83f,silver);
            foreach(float h in new[]{.04f,.28f,.56f,.816f}) RoundDetail(drum+V(0,h,0),.65f,.04f,metal);
            ScreenCollider(drum+V(0,.42f,0),V(.5f,.84f,.5f));
            BuffetService();
        }

        static void BuffetService()
        {
            // 8–14 s and the reverse pan at 20–22 s. Red wood, curved glass and the coffee station.
            Box("Стойка буфета",V(.22f,.487f,8.15f),V(7.43f,.974f,1),rosewood);
            Detail(V(.22f,1,8.15f),V(7.52f,.065f,1.08f),walnut);
            Detail(V(.22f,.78f,7.635f),V(7.42f,.104f,.032f),oakPanel);
            Till(V(-.93f,1.034f,8.14f));
            for(int i=0;i<5;i++) for(int j=0;j<3;j++)
            {
                var bottle=V(-3.06f+.188f*i,1.032f,7.93f+.195f*j);
                RoundDetail(bottle+V(0,.161f,0),.14f,.32f,steelBlue);
                RoundDetail(bottle+V(0,.167f,0),.145f,.115f,ice);
                RoundDetail(bottle+V(0,.34f,0),.066f,.07f,blue);
            }
            PastryCase(2.12f,8.14f,11,1.055f);
            foreach(int edge in Both)
            {
                float x=2.12f+edge*1.724f;
                Detail(V(x,1.287f,7.52f),V(.046f,.56f,.039f),metal);
                for(int i=0;i<6;i++)
                {
                    float a=i*Mathf.PI/12, b=a+Mathf.PI/12;
                    Rail(V(x,1.564f+.29f*Mathf.Sin(a),7.81f-.29f*Mathf.Cos(a)),
                         V(x,1.564f+.29f*Mathf.Sin(b),7.81f-.29f*Mathf.Cos(b)),.039f,metal);
                }
            }
            Detail(V(2.12f,1.296f,7.52f),V(3.49f,.541f,.018f),EntranceGlass);
            for(int i=0;i<5;i++)
            {
                float a=(i+.5f)*Mathf.PI/10;
                Detail(V(2.12f,1.564f+.29f*Mathf.Sin(a),7.81f-.29f*Mathf.Cos(a)),
                    V(3.49f,.096f,.019f),EntranceGlass,Quaternion.Euler(a*Mathf.Rad2Deg,0,0));
            }
            for(int i=0;i<3;i++)
            {
                RoundDetail(V(-.09f+.155f*i,1.129f,7.91f),.141f,.192f,metal);
                for(int j=-2;j<=2;j++)
                    Detail(V(-.09f+.155f*i+j*.018f,1.26f,7.91f),V(.012f,.211f,.016f),
                        i==0?blackTable:i==1?ice:gold,Quaternion.Euler(0,0,-j*7));
            }
            // The service door separates the sink from a stainless drinks cabinet.
            Box("Холодильный шкаф",V(3.63f,.47f,10.27f),V(1.48f,.94f,.7f),silver);
            Detail(V(3.63f,.94f,10.27f),V(1.54f,.044f,.77f),metal);
            for(int i=0;i<7;i++)
            {
                var syrup=V(3.04f+.191f*i,.97f,10.28f);
                RoundDetail(syrup+V(0,.15f,0),.141f,.30f,i%2==0?gold:walnut);
                RoundDetail(syrup+V(0,.167f,0),.148f,.13f,paper);
                RoundDetail(syrup+V(0,.34f,0),.062f,.08f,blackTable);
            }
            Detail(V(3.61f,2.1f,10.76f),V(1.72f,1.08f,.055f),blackTable);
            Detail(V(3.61f,2.1f,10.722f),V(1.62f,.98f,.025f),walnut);
            Orb(V(3.59f,2.11f,10.699f),V(.85f,.85f,.026f),ice);
            Orb(V(3.59f,2.11f,10.68f),V(.73f,.73f,.027f),copper);
            for(int k=0;k<4;k++) foreach(int side in Both)
                Orb(V(3.59f+side*(.097f-.013f*k),2.29f-.103f*k,10.66f),V(.228f-.03f*k,.079f,.016f),paper,side*27);
            var back=V(-1.87f,0,10.17f);
            Box("Кофейный стол",back+V(0,.44f,0),V(4.9f,.88f,.76f),rosewood);
            Detail(back+V(0,.913f,0),V(4.98f,.078f,.83f),walnut);
            Detail(back+V(0,1.275f,0),V(1.22f,.65f,.56f),ice);
            Detail(back+V(0,1.248f,-.29f),V(1.08f,.409f,.03f),blackTable);
            Detail(back+V(0,1.531f,-.284f),V(1.13f,.106f,.05f),slate);
            Detail(back+V(0,1.026f,-.32f),V(1.19f,.052f,.29f),silver);
            for(int i=-1;i<=1;i++)
            {
                Detail(back+V(.308f*i,1.363f,-.38f),V(.153f,.16f,.165f),metal);
                RoundDetail(back+V(.308f*i,1.116f,-.38f),.15f,.13f,porcelain);
            }
            for(int i=-2;i<=2;i++) for(int j=0;j<4+i%2;j++)
                RoundDetail(back+V(.19f*i,1.668f+j*.059f,0),.153f,.127f,i%2==0?paper:steelBlue);
            Detail(back+V(-1.09f,1.21f,0),V(.361f,.506f,.402f),ice);
            RoundDetail(back+V(-1.09f,1.589f,0),.36f,.265f,walnut);
            Detail(back+V(1.51f,.968f,0),V(.72f,.035f,.52f),silver);
            Detail(back+V(1.51f,.991f,0),V(.59f,.024f,.411f),slate);
            Detail(back+V(1.51f,1.156f,.26f),V(.043f,.35f,.04f),metal);
            Detail(back+V(1.51f,1.33f,.146f),V(.043f,.038f,.26f),metal);
            Detail(back+V(0,2.47f,.46f),V(3.21f,1.065f,.096f),metal);
            Detail(back+V(0,2.47f,.398f),V(3.13f,.993f,.037f),paper);
            Sign("СЕГОДНЯ В БУФЕТЕ",back+V(0,2.81f,.37f),.125f,Yaw(0),navy.color);
            Sign("Сэндвичи     /     Салаты     /     Супы",back+V(0,2.52f,.37f),.111f,Yaw(0),chairMat.color);
            Sign("Выпечка     /     Чай     /     Кофе",back+V(0,2.258f,.37f),.108f,Yaw(0),chairMat.color);
        }

        // Photo 7. A staggered walnut screen separates the window tables from the aisle.
        static void OfficeBuffet()
        {
            var saved=frame;
            frame*=Matrix4x4.Translate(V(-4,0,0)); // origin at the entrance
            for(int i=0;i<4;i++)
            {
                float z=-7.65f+i*3.32f;
                for(int row=0;row<3;row++) CafeTable(V(2.65f+3.69f*row,0,z),chairMat);
                Detail(V(11.8f,.4f,z),V(.18f,.61f,2.5f),ice);
            }
            foreach(float z in new[]{-10.74f,-3.3f,3.3f})
            {
                Box("Колонна буфета",V(1.01f,1.6f,z),V(.49f,3.2f,.5f),porcelain);
                Detail(V(1.01f,.84f,z),V(.52f,1.68f,.53f),limestone);
                foreach(int k in Both) Detail(V(.757f,1.6f,z+.242f*k),V(.05f,3.2f,.046f),walnut);
            }
            ScreenCollider(V(1.01f,1.6f,-7.02f),V(.15f,3.2f,7.02f));
            for(int i=0;i<6;i++)
            {
                float z=-10.49f+(i+.5f)*1.16f;
                Box("Деревянная перегородка",V(1.01f,.51f,z),V(.105f,.94f,1.16f),walnut);
                foreach(int k in Both)
                    Detail(V(1.01f,1.6f,z+.49f*k),V(.055f,3.2f,.044f),blackTable);
                Detail(V(1.01f,1.6f,z+.345f),V(.18f,2.93f,.18f),oakPanel);
                Detail(V(1.01f,2.51f,z-.125f),V(.13f,1.15f,.52f),walnut);
                Orb(V(1.01f,1.95f,z-.125f),V(.125f,.29f,.52f),walnut);
                for(int j=0;j<4;j++)
                {
                    Detail(V(.94f,.24f+j*.19f,z),V(.044f,.03f,.95f),copper);
                    Orb(V(.898f,.24f+j*.19f,z-.17f),V(.06f,.108f,.11f),oakPanel);
                }
            }
            foreach(float z in new[]{-8.8f,-5.02f,-1.15f,3.48f,6.54f})
                Plant(V(-3.43f,0,z));
            Plant(V(-.06f,0,-3.44f));
            Plant(V(.55f,0,2.61f));
            foreach(float z in new[]{-8.8f,-5.02f,-1.15f,3.48f,6.54f})
            for(int k=-2;k<=2;k++)
            {
                var p=V(-3.43f,.48f,z);
                var tip=p+V(.16f*k,1.42f-.14f*Mathf.Abs(k),.2f*Mathf.Cos(k*2));
                Rail(p,tip,.027f,bark);
                for(int j=-1;j<=1;j++)
                    Orb(tip+V(.13f*j,0,.1f*j),V(.15f,.64f,.095f),j==1?leaf:needles,j*52);
            }
            foreach(float z in new[]{-9.51f,-3.3f,3.3f})
                Detail(V(4,.009f,z),V(15.7f,.016f,.057f),slate);
            Detail(V(1.01f,.009f,-.2f),V(.063f,.016f,18.55f),slate);
            frame=saved;
        }

        static void OrangeHall(FacilityPlan plan)
        {
            float rear=plan.Length/2;
            for(int i=0;i<9;i++)
            foreach(float x in new[]{-10f,-6f,-2f,2f,6f,9f})
            {
                var p=V(x,0,-15+i*3);
                CafeTable(p,orangeSeat);
                if((x==-10 && i==0) || (x==6 && i==7))
                    Action("Loose page",p+V(0,.84f,0),V(.28f,.035f,.38f),paper,"page",x<0?"50-"+plan.Page:"50-1");
            }
            for(int i=0;i<5;i++)
            {
                float z=-14+6*i;
                foreach(float x in new[]{-12f,-4f,4f,11f})
                {
                    Box("Колонна",V(x,1.6f,z),V(.47f,3.2f,.47f),porcelain);
                    Detail(V(x,.12f,z),V(.54f,.24f,.54f),slate);
                }
                foreach(int side in Both)
                {
                    Detail(V(side*14.77f,1.73f,z),V(.16f,2.16f,.66f),orangeSeat);
                    Detail(V(side*14.68f,1.73f,z+.21f),V(.08f,2.16f,.17f),copper);
                }
            }
            foreach(int side in Both)
                Detail(V(side*.61f,.009f,-2),V(.064f,.015f,31),slate);

            // The right-hand return starts beyond the entrance to the buffet.
            const float belt=13.84f;
            Box("Лента возврата",V(belt,.81f,0),V(1.05f,.19f,30),silver);
            Detail(V(belt,.92f,0),V(.91f,.044f,30),conveyor);
            for(int i=-7;i<=7;i++) Detail(V(belt,.38f,i*2),V(.74f,.76f,.11f),slate);
            foreach(int s in Both) Detail(V(belt+s*.49f,.972f,0),V(.049f,.096f,30),silver);
            var line=Group(root,"Подносы");
            line.SetPositionAndRotation(frame.MultiplyPoint3x4(V(belt,.946f,0)),frame.rotation);
            line.gameObject.AddComponent<TrayConveyor>().Setup(orangeSeat,porcelain,metal);
            Box("Загрузка ленты",V(belt,.47f,-15.08f),V(1.09f,.94f,.99f),silver);
            Detail(V(belt,1.09f,-15.34f),V(1.09f,.3f,.059f),slate);
            Sign("ПОДНОСЫ",V(belt,1.09f,-15.38f),.12f,Yaw(0),Color.white);
            Box("Моечная",V(belt,.44f,15.43f),V(1.6f,.88f,1.3f),silver);
            foreach(int s in Both) Detail(V(belt+s*.64f,1.19f,15.4f),V(.15f,.72f,1.46f),silver);
            Box("Кожух мойки",V(belt,1.69f,15.4f),V(1.44f,.59f,1.46f),silver);
            Detail(V(belt,1.27f,15.04f),V(1.13f,.74f,.03f),blackTable);
            Sign("ВОЗВРАТ ПОСУДЫ",V(belt,1.7f,14.64f),.113f,Yaw(0),navy.color);

            string[] menu={"САЛАТЫ","ГОРЯЧЕЕ","ВЫПЕЧКА","НАПИТКИ"};
            for(int i=0;i<4;i++)
            {
                var p=V(-9+i*5,0,rear-7);
                Box("Линия раздачи",p+V(0,.49f,0),V(4.98f,.98f,1.2f),silver);
                Detail(p+V(0,.54f,-.61f),V(4.92f,.59f,.04f),orangeSeat);
                Detail(p+V(0,.91f,-.78f),V(5,.07f,.42f),metal);
                foreach(int side in Both)
                    Detail(p+V(side*1.72f,1.35f,.2f),V(.045f,.8f,.045f),silver);
                Detail(p+V(0,1.53f,-.5f),V(3.55f,.33f,.027f),EntranceGlass);
                Detail(p+V(0,1.74f,-.15f),V(3.63f,.12f,.83f),slate);
                Detail(p+V(0,1.671f,-.27f),V(3.36f,.023f,.12f),glow);
                Detail(p+V(0,2.68f,0),V(4.97f,.84f,.26f),blackTable);
                Sign(menu[i],p+V(0,2.65f,-.145f),.245f,Yaw(0),Color.white);
                for(int j=-3;j<=3;j++)
                {
                    var dish=p+V(j*.455f,1.03f,0);
                    Orb(dish,V(.43f,.12f,.43f),porcelain);
                    if(i==3) Detail(dish+V(0,.17f,0),V(.17f,.26f,.17f),j%2==0?red:gold);
                    else for(int k=-1;k<=1;k++)
                        Orb(dish+V(k*.089f,.096f,k%2*.067f),V(.16f,.13f,.17f),
                            i==0?(k==0?red:leaf):i==1?(k==0?copper:gold):walnut);
                }
                if(i==0 || i==3)
                {
                    float x=i==0?-12.51f:9.51f;
                    Box("Касса",V(x,.51f,rear-7.3f),V(2,1.02f,1.8f),walnut);
                    Till(V(x,1.02f,rear-7.8f));
                    Sign("КАССА",V(x,.58f,rear-8.22f),.17f,Yaw(0),Color.white);
                }
            }
            for(int i=0;i<6;i++)
            {
                var p=V(-11.5f+i*4.5f,0,rear-2.1f);
                Box("Кухонный модуль",p+V(0,.49f,0),V(3.36f,.98f,1.22f),silver);
                foreach(int s in Both)
                {
                    Detail(p+V(s*.83f,.48f,-.61f),V(1.54f,.68f,.038f),slate);
                    Detail(p+V(s*.83f,.76f,-.66f),V(1.06f,.043f,.07f),metal);
                    Orb(p+V(s*.83f,1.04f,0),V(.85f,.1f,.85f),blackTable);
                }
                Detail(p+V(0,2.21f,0),V(3.44f,.32f,1.52f),metal);
                Detail(p+V(0,2.72f,0),V(1.14f,1,.75f),silver);
            }
        }
    }
}
