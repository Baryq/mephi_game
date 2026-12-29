using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material peachPaint,labFloor,leather,oxblood,labCream,glassBlock;
        static void LabMaterials()
        {
            peachPaint=new Material(hallPlaster){color=new Color(1,.84f,.72f)};
            labFloor=new Material(stone){color=new Color(.69f,.72f,.73f)};
            labCream=new Material(wornWall){color=new Color(.93f,.87f,.68f)};
            leather=new Material(wornWall){color=new Color(.23f,.128f,.10f)};
            leather.SetFloat("_Glossiness",.46f);
            oxblood=new Material(leather){color=new Color(.40f,.215f,.155f)};
            glassBlock=Mat(new Color(.37f,.49f,.47f));
            glassBlock.SetFloat("_Glossiness",.8f);
        }

        // Photos 13–25. Only the corridor face and working handle. No playable interior.
        static void LabFront(RoomPlan room,int f)
        {
            float w=room.Width,z=-room.Depth/2;
            string id=room.Number;
            bool timber=id=="А-320" || id=="А-314" || id=="А-305" || id=="А-414" ||
                        id=="А-401а" || id=="А-308" || id.Contains("WC");
            bool recess=timber || id=="А-409" || id=="А-412";
            var paint=f==2?mint:labCream;
            var trimMat=recess?(timber?paint:oxblood):slate;
            var skin=timber?wood:id=="А-316" || id=="А-307"?oxblood:leather;
            float depth=recess?.48f:.05f, face=z+depth;
            float jamb=(w-1.6f)/2;
            foreach(int s in Both)
            {
                float x=s*(.8f+jamb/2);
                Box("Панель лаборатории",V(x,1.7f,z),V(jamb,H,.18f),paint);
                Detail(V(x,.07f,z-.104f),V(jamb,.14f,.035f),slate);
                for(float a=1.84f;a<w/2;a+=1.04f)
                    Detail(V(s*a,1.57f,z-.099f),V(.018f,2.88f,.022f),silver);
                if(id=="А-403" || id=="А-411")
                {
                    float span=jamb-.26f;
                    Detail(V(x,1.65f,z-.115f),V(span,2.56f,.049f),glassBlock);
                    for(int i=0;i<13;i++) Detail(V(x,.4f+i*.21f,z-.15f),V(span,.013f,.02f),ice);
                    int n=Mathf.RoundToInt(span/.21f);
                    for(int i=0;i<=n;i++) Detail(V(x+span*(i/(float)n-.5f),1.66f,z-.15f),V(.013f,2.54f,.02f),ice);
                }
                Detail(V(s*.766f,1.16f,z+depth/2-.039f),V(.09f,2.32f,depth+.19f),trimMat);
            }
            Box("Притолока",V(0,2.85f,z+depth/2),V(1.6f,1.1f,depth+.18f),paint);
            Detail(V(0,2.3f,z+depth/2-.05f),V(1.61f,.085f,depth+.18f),trimMat);
            var panel=Box("Закрытая лаборатория "+id,V(0,1.14f,face-.092f),V(1.53f,2.28f,.18f),chairMat);
            foreach(int s in Both)
            {
                float x=s*.367f;
                Detail(V(x,1.14f,face-.186f),V(.704f,2.24f,.05f),skin);
                if(timber) continue;
                Detail(V(x,1.14f,face-.218f),V(.623f,2.13f,.043f),skin);
                for(int i=0;i<=10;i++)
                    Detail(V(x+s*.335f,.11f+i*.206f,face-.215f),V(.027f,.027f,.025f),copper);
                foreach(int k in Both)
                    Detail(V(x+k*.34f,1.15f,face-.218f),V(.019f,2.17f,.017f),bronze);
            }
            Detail(V(.074f,1,face-.25f),V(.062f,.23f,.044f),silver);
            HingedDoor.SealedPanel(panel,"lab-"+id,silver);
            Detail(V(.074f,.94f,face-.28f),V(.018f,.038f,.02f),chairMat);
            Detail(V(.37f,1.69f,face-.25f),V(.54f,.205f,.04f),paper);
            Sign(id.Contains("WC")?"WC":id,V(.37f,1.69f,face-.276f),Mathf.Min(.103f,.78f/id.Length),Yaw(0),chairMat.color);
        }

        static void ALinkLobby(float y)
        {
            // The passage stays centred on the bridge. Only the bridge end has leaves.
            const float z=CampusLayout.DiningAxis;
            Detail(V(92.7f,y+.009f,z),V(9.24f,.018f,3.83f),galleryStone);
            foreach(int s in Both)
            {
                Box("Стена выхода в А",V(97.37f,y+H/2,z+s*1.47f),V(.29f,H,1.06f),ivoryPaint);
                Detail(V(97.37f,y+1.17f,z+s*.935f),V(.3f,2.34f,.04f),mint);
                Detail(V(97.21f,y+.071f,z+s*1.45f),V(.035f,.142f,1.02f),slate);
                Detail(V(92.7f,y+.071f,z+s*1.88f),V(9.16f,.14f,.061f),slate);
                Detail(V(92.7f,y+2.60f,z+s*1.884f),V(9.16f,.032f,.037f),silver);
                Detail(V(89.58f,y+2.86f,z+s*1.873f),V(1.37f,.414f,.062f),ice);
                for(int j=0;j<7;j++)
                    Detail(V(89.58f,y+2.705f+.05f*j,z+s*1.83f),V(1.25f,.032f,.037f),silver);
                // The solid returns cover the thin strip of facade beside the glass link.
                Box("Откос у перехода А",V(88.16f,y+H/2,z+s*1.53f),V(.22f,H,.94f),ivoryPaint);
                Detail(V(88.27f,y+1.21f,z+s*1.062f),V(.12f,2.42f,.085f),silver);
                var saved=frame;
                frame*=Matrix4x4.TRS(V(88.35f,y,z+s*1.04f),Yaw(-s*18),Vector3.one);
                Box("Распахнутая створка А",V(.51f,1.20f,0),V(1.02f,2.40f,.043f),EntranceGlass);
                Detail(V(.51f,.35f,0),V(1.02f,.69f,.08f),ice);
                foreach(float h in new[]{.07f,.71f,2.36f}) Detail(V(.51f,h,0),V(1.03f,.084f,.09f),silver);
                foreach(float x in new[]{.052f,.97f}) Detail(V(x,1.2f,0),V(.081f,2.4f,.09f),ice);
                foreach(int face in Both)
                {
                    Detail(V(.88f,1.05f,face*.107f),V(.035f,.44f,.039f),metal);
                    foreach(float h in new[]{.84f,1.26f}) Detail(V(.88f,h,face*.072f),V(.035f,.039f,.083f),metal);
                }
                Orb(V(.52f,1.54f,0),V(.195f,.195f,.053f),gold);
                frame=saved;
            }
            Box("Перемычка выхода в А",V(97.37f,y+(H+2.34f)/2,z),V(.29f,H-2.34f,1.88f),ivoryPaint);
            Detail(V(97.19f,y+2.6f,z),V(.073f,.265f,.91f),emergency);
            Sign("ВЫХОД",V(97.143f,y+2.6f,z),.136f,Yaw(90),Color.white);
            Detail(V(97.55f,y+2.6f,z),V(.07f,.32f,1.55f),navy);
            Sign("КОРПУС 50",V(97.59f,y+2.6f,z),.154f,Yaw(-90),Color.white);
            Box("Перемычка у перехода А",V(88.16f,y+(H+2.4f)/2,z),V(.22f,H-2.4f,2.12f),ivoryPaint);
            Detail(V(88.27f,y+2.42f,z),V(.12f,.09f,2.18f),silver);
        }

        // The street door is south of the bridge. The upper flight opens onto
        // the south side of the junction, perpendicular to the passage to Г.
        static void AJunctionStair(int level)
        {
            float y=level*H;
            Slab(96,97.5f,60,66,y,stone);
            Slab(92,96,64.5f,66,y,stone);
            Box("Стена лестницы А",V(96,y+1.7f,63),V(.16f,H,6),ivoryPaint);
            Box("Стена вдоль коридора А",V(97.5f,y+1.7f,63),V(.16f,H,6),ivoryPaint);
            Box("Торец лестницы А",V(96.75f,y+1.7f,66),V(1.5f,H,.16f),steelBlue);
            if(level==0)
            {
                WingStreetDoor(1,CampusLayout.JunctionDoorZ(1));
                Slab(88,96,58.5f,61.5f,Street,stone);
                Slab(88,92,61.5f,66,Street,stone);
                Slab(96,97.5f,58.5f,60,0,stone);
                Box("Стена тамбура А",V(92,.8f,58.5f),V(8,5.1f,.16f),hallStone);
                Box("Стена входа А",V(96,Street/2,60),V(.16f,-Street,3),hallStone);
                Box("Стена под лестницей А",V(92,.8f,63.75f),V(.14f,5.1f,4.5f),hallStone);
                Box("Основание марша А",V(95,Street/2,63),V(2,-Street,3),stone);
                Box("Стена у поворота А",V(92,.8f,66),V(8,5.1f,.16f),hallStone);
                Box("Откос у входа А",V(90,.8f,61.5f),V(4,5.1f,.16f),hallStone);
                Box("Цоколь А",V(88,Street/2,63.75f),V(.2f,-Street,4.5f),limestone);
                var saved=frame;
                frame=Matrix4x4.TRS(V(93,0,64.5f),Yaw(180),Vector3.one);
                LowerFlight(0,0,3,1.89f,silver);
                frame=saved;
                Lamp(V(90.8f,2.96f,59.86f),false);
            }
            else
            {
                Slab(88,92,60,66,y,stone);
                Box("Ограждение лестницы А",V(92,y+.53f,62.25f),V(.08f,1.06f,4.5f),EntranceGlass);
                Detail(V(92,y+1.08f,62.25f),V(.09f,.07f,4.5f),silver);
                Radiator(V(88.27f,y,62.5f),90,1.78f);
            }
            Lamp(V(94,y+3.1f,65.19f),false);
            Detail(V(95.88f,y+1.78f,65.18f),V(.08f,.77f,.73f),navy);
            Sign((level+1).ToString(),V(95.83f,y+1.78f,65.18f),.42f,Yaw(90),Color.white);
            JunctionFlights(1,level);
        }

        static void RosatomLobby(float y)
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(V(90,y,69),Yaw(-90),Vector3.one);
            var paint=new Material(hallPlaster){color=new Color(.39f,.64f,.89f)};
            // In this frame +X points to the right as seen from corridor А.
            Box("Синяя стена у пульта",V(-2.81f,1.7f,0),V(3.42f,H,.2f),paint);
            Box("Стена у перехода Г",V(2.05f,1.7f,0),V(1.9f,H,.2f),paint);
            foreach(int side in Both)
                Box("Откос к галерее Г",V(side*1.41f,1.7f,1),V(.18f,H,2),paint);
            Box("Перемычка перехода Г",V(0,2.94f,0),V(2.2f,.92f,.2f),paint);
            // The landing opens directly into the lobby, flush with the console side.
            Box("Стенка у пульта",V(-3,1.7f,-1.05f),V(.18f,H,2.1f),paint);
            Box("Простенок у лестницы",V(-3,1.7f,-4.95f),V(.18f,H,2.1f),paint);
            Box("Над дверью",V(-3,2.87f,-3),V(.18f,1.06f,1.8f),paint);
            HingedDoor.Create(root,V(93,y,66),Yaw(180),1.8f,2.34f,.08f,silver,metal,"stairs-A-lobby",false,false,heavy:true);
            Detail(V(2.88f,1.6f,-3.77f),V(.08f,3.2f,7.56f),paint);
            foreach(float x in new[]{-2.81f,2.05f})
                Detail(V(x,.074f,-.116f),V(x<0?3.42f:1.9f,.148f,.048f),walnut);
            Detail(V(2.81f,2.38f,-4.78f),V(.09f,1.01f,1.78f),chairMat);
            Detail(V(2.75f,2.38f,-4.78f),V(.04f,.93f,1.69f),navy);
            Sign("РОСАТОМ",V(2.72f,2.38f,-4.78f),.18f,Yaw(90),Color.white);
            Detail(V(-2.89f,2.65f,-3),V(.055f,.29f,1.12f),emergency);
            Sign("ВЫХОД",V(-2.85f,2.65f,-3),.15f,Yaw(-90),Color.white);
            Detail(V(.42f,.031f,-5.58f),V(3.24f,.013f,3.32f),oxblood);
            // White control desk, angled wings, two displays and instrument banks.
            frame*=Matrix4x4.Translate(V(-1.99f,0,-.17f));
            Box("Пульт Росатома",V(0,.465f,-.48f),V(1.52f,.93f,.96f),porcelain);
            Detail(V(0,.062f,-.5f),V(1.54f,.124f,.96f),slate);
            Detail(V(0,1.57f,-.18f),V(1.53f,1.52f,.38f),porcelain);
            Detail(V(0,2.06f,-.39f),V(1.34f,.425f,.05f),navy);
            Sign("РОСАТОМ",V(0,2.06f,-.423f),.165f,Yaw(0),Color.white);
            Detail(V(0,1.51f,-.39f),V(1.07f,.606f,.065f),chairMat);
            Detail(V(0,.96f,-.69f),V(1.55f,.08f,.82f),ice,Quaternion.Euler(-12,0,0));
            Detail(V(0,1.068f,-.62f),V(.56f,.051f,.313f),navy,Quaternion.Euler(-12,0,0));
            foreach(int s in Both)
            {
                var old=frame;
                frame*=Matrix4x4.TRS(V(s*.75f,0,-.37f),Yaw(s*27),Vector3.one);
                Box("Крыло пульта",V(s*.28f,.47f,-.365f),V(.56f,.94f,.73f),porcelain);
                Detail(V(s*.28f,.051f,-.38f),V(.56f,.102f,.74f),slate);
                for(int i=0;i<6;i++)
                {
                    float height=1.38f-.125f*i;
                    Detail(V(s*(.05f+.095f*i),.94f+height/2,.087f),V(.1f,height,.19f),ice);
                    if(i==0)
                        Detail(V(s*.287f,1.99f,.087f),V(.15f,.87f,.194f),ice,Quaternion.Euler(0,0,s*37));
                    for(int j=0;j<4;j++)
                        Detail(V(s*(.05f+.095f*i),1.08f+.12f*j,-.024f),V(.043f,.061f,.037f),j==1?red:metal);
                }
                for(int i=0;i<3;i++)
                {
                    float x=s*(.11f+i*.166f);
                    Orb(V(x,1.63f,-.018f),V(.148f,.15f,.04f),metal);
                    Orb(V(x,1.63f,-.04f),V(.119f,.119f,.02f),porcelain);
                    Detail(V(x,1.63f,-.056f),V(.012f,.094f,.012f),slate,Quaternion.Euler(0,0,33*i));
                    for(int j=0;j<4;j++)
                        Detail(V(x,.962f,-.18f-.13f*j),V(.066f,.047f,.066f),j==0?railGreen:j==3?red:slate);
                }
                frame=old;
            }
            frame=saved;
        }

        static void CareerCentre(float y)
        {
            var cyan=new Material(hallPlaster){color=new Color(.4f,.73f,.9f)};
            Box("Торец центра карьеры",V(99,y+1.7f,77),V(3.2f,H,.2f),cyan);
            Box("Боковая стена центра",V(97.5f,y+1.7f,74.5f),V(.18f,H,5),cyan);
            Box("Фасад центра карьеры",V(100.6f,y+1.7f,73.5f),V(.2f,H,7),ivoryPaint);
            foreach(int k in Both)
            {
                Detail(V(99+k*.48f,y+1.16f,76.85f),V(.95f,2.32f,.11f),blue);
                Detail(V(99+k*.09f,y+1.09f,76.76f),V(.04f,.32f,.08f),silver);
            }
            for(int i=0;i<6;i++)
            {
                float z=70.75f+i;
                Detail(V(100.47f,y+1.18f,z),V(.07f,2.27f,.937f),i%3==0?steelBlue:glassBlock);
                Detail(V(100.415f,y+1.18f,z),V(.025f,2.27f,.932f),EntranceGlass);
                Detail(V(100.4f,y+1.18f,z-.5f),V(.14f,2.36f,.063f),porcelain);
                if(i==1 || i==4) Detail(V(100.29f,y+1.09f,z-.34f),V(.1f,.43f,.04f),silver);
            }
            Detail(V(100.4f,y+2.61f,73.23f),V(.15f,.59f,6.12f),porcelain);
            Sign("Центр карьеры Госкорпорации Росатом",V(100.31f,y+2.6f,73.23f),.2f,Yaw(90),navy.color);
            Box("Кулер",V(100.08f,y+.62f,70.54f),V(.46f,1.24f,.52f),porcelain);
            Detail(V(99.84f,y+.92f,70.54f),V(.04f,.46f,.43f),chairMat);
            foreach(int k in Both) Detail(V(99.79f,y+1.06f,70.54f+k*.1f),V(.08f,.066f,.071f),k>0?red:blue);
        }

        static void LabJunction(int f)
        {
            float y=f*H;
            if(f==1)
            {
                FrameOpening(V(99,y,65.95f),0,2.7f,oakPanel);
                Detail(V(92.7f,y+.014f,69),V(8.7f,.022f,5.75f),galleryStone);
                CareerCentre(y);
                RosatomLobby(y);
                ALinkLobby(y);
                const float z=CampusLayout.ALandingDoorZ, half=.98f;
                foreach(int side in Both)
                {
                    float width=(side<0?z:4-z)-half;
                    Box("Стена лестничной клетки А",V(97.5f,y+H/2,z+side*(half+width/2)),V(.18f,H,width),ivoryPaint);
                    Detail(V(97.5f,y+1.17f,z+side*half),V(.24f,2.34f,.074f),metal);
                }
                Box("Над дверью лестницы А",V(97.5f,y+(H+2.34f)/2,z),V(.18f,H-2.34f,2*half),ivoryPaint);
                Detail(V(97.62f,y+2.62f,z),V(.075f,.33f,1.66f),navy);
                Sign("ЛЕСТНИЦА",V(97.67f,y+2.62f,z),.16f,Yaw(-90),Color.white);
                HingedDoor.Create(root,V(97.5f,y,z),Yaw(-90),2*half,2.34f,.08f,silver,metal,"stairs-A-2",false,false,heavy:true);
                return;
            }
            FrameOpening(V(99,y,65.93f),0,2.6f,f==2?oakPanel:ivoryPaint);
            Detail(V(93,y+.008f,69.5f),V(9.3f,.016f,6.9f),floorFinish);
            if(f==2)
            {
                Detail(V(93.15f,y+1.6f,72.88f),V(8.9f,1.16f,.08f),oakPanel);
                for(int i=0;i<8;i++)
                {
                    float x=89.38f+i*1.08f;
                    Detail(V(x,y+1.61f,72.827f),V(.83f,.84f,.044f),walnut);
                    Picture("Стенд кафедры",V(x,y+1.61f,72.8f),Yaw(180),.75f,.74f,campusPhotos[i]);
                }
            }
            // The common stair enclosure meets the wall at z=66.
            Detail(V(94.46f,y+2.86f,66.16f),V(6,.12f,.29f),silver);
        }

        // The second floor alternates light display panels and coloured
        // diamonds. Use the existing campus photographs in the wider bays.
        static void SciencePanel(float x,float z,float width,RoomPlan room)
        {
            int seed=Mathf.RoundToInt(room.Center.z*2+room.Center.x)+(x<0?3:0);
            float face=z-.137f;
            if(room.Number=="А-223" && x<0)
            {
                // Wall directly visible through the opening from the 50 bridge.
                const float mid=-3.64f;
                Detail(V(mid,1.56f,face),V(5.15f,2.85f,.016f),ice);
                Sign("Ассоциация",V(mid,2.70f,face-.024f),.174f,Yaw(0),navy.color);
                Sign("опорных вузов",V(mid,2.46f,face-.024f),.236f,Yaw(0),navy.color);
                Sign("Росатома",V(mid,2.22f,face-.024f),.178f,Yaw(0),navy.color);
                var center=V(mid,1.34f,face-.039f);
                Orb(center,V(.51f,.51f,.025f),blue);
                for(int i=0;i<14;i++)
                {
                    float a=2*Mathf.PI*i/14;
                    var point=center+V(.98f*Mathf.Cos(a),.59f*Mathf.Sin(a),.011f);
                    Rail(center+V(0,0,.011f),point,.012f,steelBlue);
                    Orb(point,V(.083f,.083f,.024f),i%3==0?blue:navy);
                }
                for(int i=-3;i<=3;i++)
                    Detail(V(mid+i*.37f,.41f,face-.021f-.002f*i),V(.42f,.42f,.009f),
                        i%2==0?blue:navy,Quaternion.Euler(0,0,45));
                return;
            }
            if(width>2.55f && seed%4==0)
            {
                Picture("Научная экспозиция",frame.MultiplyPoint3x4(V(x,1.56f,face)),
                    frame.rotation*Yaw(180),width-.4f,1.94f,science);
                return;
            }
            int n=Mathf.Clamp(Mathf.FloorToInt((width-.16f)/.77f),1,6);
            float step=(width-.29f)/n, size=Mathf.Min(.62f,.62f*step);
            for(int i=0;i<n;i++)
            {
                float u=x+(i-(n-1)*.5f)*step;
                int q=(seed+i)%6;
                float y=1.48f+Mathf.Sin((i+seed)*1.57f)*.39f;
                Material accent=q==0?gold:q==1?red:q==2?steelBlue:q==3?navy:q==4?blue:slate;
                Detail(V(u,y,face),V(size,size,.017f),accent,Quaternion.Euler(0,0,45));
                if(q%2==1)
                {
                    Detail(V(u,y,face-.011f),V(size*.77f,size*.77f,.01f),ice,Quaternion.Euler(0,0,45));
                    Detail(V(u,y,face-.02f),V(size*.47f,size*.47f,.009f),accent,Quaternion.Euler(0,0,45));
                }
                else if(size>.36f)
                    Sign(new[]{"α","","β","","γ",""}[q],V(u,y,face-.02f),.2f,Yaw(0),Color.white);
                if(n>=2 && i%2==0)
                    Detail(V(u,y+(y>=1.48f?-.82f:.82f),face),V(size*.39f,size*.39f,.014f),
                        q%2==0?navy:gold,Quaternion.Euler(0,0,45));
            }
        }

        static void TeachingWindows(float w,float d)
        {
            int n=Mathf.Max(1,Mathf.RoundToInt(w/2.42f));
            float bay=(w-.65f)/n,z=d/2-.224f;
            for(int i=0;i<n;i++)
            {
                float x=bay*(i+.5f-n*.5f);
                Radiator(V(x,0,z-.12f),180,Mathf.Min(1.7f,bay-.32f));
            }
            Sill(V(0,.82f,z-.23f),V(w-.48f,.087f,.54f),porcelain);
        }

        static void ClassroomBoard(float w,float d)
        {
            float z=d/2-.23f;
            Detail(V(0,1.71f,z),V(3.96f,1.47f,.12f),silver);
            for(int i=-1;i<=1;i++)
                Detail(V(i*1.29f,1.71f,z-.071f),V(1.264f,1.38f,.06f),chalk);
            Detail(V(0,1,z-.15f),V(3.88f,.052f,.22f),ice);
            Detail(V(-.61f,1.05f,z-.18f),V(.15f,.035f,.04f),paper);
            if(w<7) return;
            Detail(V(-2.87f,2.98f,z-.47f),V(.078f,.49f,.078f),metal);
            Detail(V(-2.87f,2.44f,z-.47f),V(1.29f,.76f,.107f),chairMat,Yaw(-16));
            if(d<5) return;
            Desk(V(-2.85f,0,z-1.22f));
            Detail(V(-2.85f,1.06f,z-1.25f),V(.067f,.44f,.055f),metal);
            Detail(V(-2.85f,1.26f,z-1.25f),V(.61f,.38f,.063f),chairMat);
            Detail(V(-2.85f,.86f,z-1.05f),V(.47f,.039f,.155f),slate);
        }

        static Vector3 TeachingDesks(float w,float d)
        {
            int cols=w>8?3:2,rows=Mathf.Max(1,Mathf.FloorToInt((d-1.84f)/1.44f));
            Vector3 target=Vector3.zero;
            for(int j=0;j<cols;j++)
            for(int i=0;i<rows;i++)
            {
                float x=(j-(cols-1)*.5f)*2.12f-.56f;
                var p=V(x,0,1.34f-d/2+i*1.44f);
                TwinDesk(p);
                if(j==1 && i==rows-1) target=p+Vector3.up*.85f;
            }
            return target;
        }
    }
}
