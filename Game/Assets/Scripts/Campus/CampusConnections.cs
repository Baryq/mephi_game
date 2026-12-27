using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        const float Street=CampusLayout.Street;

        // Local +Z points downhill. The solid risers close the exposed sides.
        static void EntranceFlight(float x,float z,float width,float tread,float top=0,int steps=10)
        {
            float rise=(top-Street)/steps;
            for(int i=0;i<steps;i++)
            {
                float y=top-rise*i, d=z+(i+.5f)*tread;
                Box("Каменная ступень",V(x,(y+Street-.24f)/2,d),V(width,y-Street+.24f,tread),stone);
                Detail(V(x,y+.002f,d+tread/2-.035f),V(width-.04f,.005f,.054f),limestone);
            }
        }

        static void Porch(Vector3 p,float yaw,float width,float landing,bool flowers)
        {
            var save=frame;
            frame*=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            if(landing>0)
                Box("Крыльцо",V(0,(Street-.24f)/2,landing/2),V(width,.24f-Street,landing),paving);
            EntranceFlight(0,landing,width,.36f);
            if(flowers) foreach(int s in Both)
            {
                float x=s*(width/2+.47f);
                Box("Гранитная клумба",V(x,-.78f,1.9f),V(.94f,2.25f,3.8f),slate);
                Detail(V(x,.36f,1.9f),V(.99f,.09f,3.86f),limestone);
                Detail(V(x,.41f,1.9f),V(.82f,.04f,3.68f),bark);
                for(int j=0;j<20;j++)
                {
                    var q=V(x+.2f*(j%2==0?1:-1),.47f,.25f+j*.17f);
                    Orb(q,V(.34f,.18f,.31f),leaf);
                    Orb(q+Vector3.up*.11f,V(.13f,.09f,.13f),j%3==0?paper:red);
                }
            }
            frame=save;
        }

        static void Foundations()
        {
            void Base(float x,float z,float width,float depth,float top=-.18f)
            {
                Box("Цоколь",V(x,(Street-.35f+top)/2,z),V(width,top-Street+.35f,depth),limestone);
            }
            Base(0,3,112,24);
            Base(0,-40,112,14);
            Base(0,38,19,30);
            // Preserve the two recessed flights beside the vestibule.
            Base(0,71.475f,27.6f,7.95f);
            Base(0,76.85f,20.5f,2.8f);
            Base(0,82.625f,27.6f,8.75f);
            foreach(int s in Both)
            {
                Base(s*40.5f,-21,31,24);
                Base(s*40,33,18,18,-1.3f);
                Base(s*40,43.5f,3,3,-1.3f);
                Base(s*40,51.5f,3,13);
                Base(s*39.9f,69,52.2f,22);
                Base(s*69,65.4f,6,14.8f);
                Base(s*10.8f,62.75f,6,9.5f);
                Base(s*10.8f,54.45f,6,2.9f);
                Base(s*12.35f,56.95f,2.9f,2.1f);
                Porch(V(s*11,0,53),180,4.8f,0,false);
                Base(s*103.75f,47,12.5f,94);
                Base(s*92.75f,32,9.5f,56);
                Base(s*92.75f,80,9.5f,28);
                Base(s*96.35f,63,2.3f,6);
                Base((97.5f+CampusLayout.EndFlightStart)*s/2,2,97.5f-CampusLayout.EndFlightStart,4);
            }
        }

        // The street flight sits directly below the return flight. Both end
        // on the same edge of the storey landing, beside the ascending steps.
        static void LowerFlight(float lane,float start,float turn,float width,Material rail)
        {
            float tread=(turn-start)/10;
            EntranceFlight(lane,start,width,tread);
            foreach(int s in Both)
            {
                float x=lane+s*(width/2-.05f);
                Rail(V(x,1,start),V(x,Street+1,turn),.075f,rail);
                for(int i=0;i<10;i++)
                    Detail(V(x,.5f+Street*i/10,start+(i+.5f)*tread),V(.04f,1,.04f),rail);
            }
        }

        static void WingStreetDoor(int side,float z)
        {
            var save=frame;
            frame=Matrix4x4.TRS(V(side*CampusLayout.WingEdge,0,z),Yaw(-side*90),Vector3.one);
            Box("Фрамуга входа",V(0,1.71f,0),V(3,1.78f,.2f),buffBrick);
            Detail(V(0,Street+.012f,-.87f),V(1.46f,.024f,1.5f),chairMat);
            frame=save;
            OutdoorDoor(V(side*CampusLayout.WingEdge,Street,z),-side*90,side<0?"КОРПУС Б":"КОРПУС А");
        }

        // The end bay fits between the south facade and the gallery to building 50.
        static void WingEndStairs(int side,int f)
        {
            const float start=CampusLayout.EndFlightStart, turn=CampusLayout.EndFlightTurn;
            const int steps=10;
            const float tread=(start-turn)/steps, rise=H/(2*steps);
            float y=f*H;
            if(f==0)
            {
                var save=frame;
                frame=Matrix4x4.TRS(V(side*start,0,2),Yaw(-side*90),Vector3.one);
                LowerFlight(side,0,start-turn,1.9f,railGreen);
                Box("Основание марша",V(-side,Street/2,(start-turn)/2),V(2,-Street,start-turn),stone);
                Slab(-2,2,start-turn,start-CampusLayout.WingEdge,Street,stone);
                Box("Цоколь фасада",V(-side*1.52f,Street/2,start-CampusLayout.WingEdge),V(.96f,-Street,.2f),limestone);
                Box("Цоколь торца",V(-side*1.95f,Street/2,2.4f),V(.1f,-Street,4.8f),limestone);
                Lamp(V(0,1.43f,3.98f),side<0);
                frame=save;
                WingStreetDoor(side,CampusLayout.EndDoorZ);
            }
            const float edge=start;
            Box("Площадка торцевой лестницы",V(side*(97.5f+edge)/2,y-.09f,2),V(97.5f-edge,.18f,4),stone);
            Lamp(V(side*95,y+3.15f,3),side<0);
            float signX=side*95;
            Detail(V(signX,y+1.85f,3.89f),V(.92f,.84f,.06f),navy);
            Sign((f+1).ToString(),V(signX,y+1.85f,3.85f),.46f,Quaternion.identity,Color.white);
            if(f==CampusLayout.FloorCount-1)
            {
                Box("Ограждение проёма",V(side*start,y+.53f,1),V(.1f,1.06f,2),silver);
                Detail(V(side*start,y+1.08f,1),V(.14f,.07f,2),walnut);
                return;
            }
            Box("Промежуточная площадка",V(side*(turn+CampusLayout.WingEdge)/2,y+H/2-.1f,2),
                V(turn-CampusLayout.WingEdge,.2f,4),stone);
            foreach(int lane in Both)
            {
                float z=2+lane, railZ=2+lane*.05f;
                float baseY=y+(lane<0?0:H);
                for(int i=0;i<steps;i++)
                {
                    float x=side*(start-(i+.5f)*tread);
                    float top=baseY+(lane<0?i+1:-i)*rise;
                    Box("Ступень",V(x,top-.12f,z),V(tread+.004f,.24f,1.9f),stone);
                    Box("Стойка перил",V(x,top+.43f,railZ),V(.045f,1.02f,.045f),silver);
                }
                Beam("Поручень",V(side*start,baseY+1,railZ),V(side*turn,y+H/2+1,railZ),.075f,walnut,true);
            }
        }

        // Six-metre stair bay. Leave a side aisle to the courtyard door in G.
        static void StairBay(Vector3 start,float yaw,int f,int floors,bool b,bool g,float depth)
        {
            var save=frame;
            frame=Matrix4x4.TRS(start,Yaw(yaw),Vector3.one);
            bool green=g && start.x>0;
            var paint=g?(green?stairGreen:ivoryPaint):b?mint:wornWall;
            var handrail=green?railGreen:walnut;
            foreach(int s in Both)
            {
                Box("Лестничная клетка",V(s*2.94f,1.7f,depth/2),V(.12f,H,depth),paint);
                Detail(V(s*2.85f,.63f,depth/2),V(.07f,1.26f,depth),green?mint:b?greenWall:limestone);
            }
            Box("Поэтажная площадка",V(0,-.09f,1.15f),V(6,.18f,2.3f),stone);
            if(f==0)
            {
                StreetFlight(depth,paint,g);
                if(!g) WingStreetDoor(b?-1:1,start.z);
            }
            if(f>0 && g)
            {
                // Close the dead space over the street passage. The walls meet
                // the half-landing, with no freestanding guard or open slot.
                Box("Стена у марша",V(1.25f,1.7f,5.08f),V(.18f,H,5.56f),paint);
                Box("Стена за площадкой",V(-.84f,1.7f,7.86f),V(4.28f,H,.16f),paint);
                Box("Стена боковой площадки",V(2.12f,1.7f,2.32f),V(1.76f,H,.15f),paint);
            }
            else if(f>0)
            {
                Box("Боковая площадка",V(2.12f,-.09f,(depth+2.3f)/2),V(1.76f,.18f,depth-2.3f),stone);
                Box("Задняя площадка",V(-.88f,-.09f,(depth+7.8f)/2),V(4.24f,.18f,depth-7.8f),stone);
                Box("Ограждение",V(1.24f,.52f,5.05f),V(.1f,1.04f,5.5f),silver);
                Box("Ограждение",V(-.88f,.52f,7.8f),V(4.24f,1.04f,.09f),silver);
            }
            if(f>0 && !g)
            {
                Detail(V(0,1.85f,depth-.14f),V(4.8f,1.97f,.08f),ice);
                Detail(V(0,1.85f,depth-.2f),V(4.61f,1.78f,.05f),windowMat);
                for(int i=-1;i<=1;i++) Detail(V(i*1.14f,1.85f,depth-.24f),V(.07f,1.79f,.06f),ice);
                Sill(V(0,.84f,depth-.35f),V(4.84f,.08f,.51f),ice);
            }
            if(f<floors-1)
            {
                Box("Промежуточная площадка",V(-.84f,1.6f,6.85f),V(4.12f,.2f,1.9f),stone);
                for(int i=0;i<10;i++)
                {
                    float top=(i+1)*.17f;
                    Box("Марш вверх",V(-1.88f,top-.12f,2.3f+(i+.5f)*.36f),V(1.94f,.24f,.365f),stone);
                    Box("Обратный марш",V(.19f,1.7f+top-.12f,5.9f-(i+.5f)*.36f),V(1.94f,.24f,.365f),stone);
                    foreach(int s in Both)
                        Detail(V(-.84f+s*.057f,.57f+(s==1?3.4f-top:top),2.3f+(i+.5f)*.36f),V(.034f,.95f,.034f),green?railGreen:b?mint:silver);
                }
                Rail(V(-.90f,1.04f,2.3f),V(-.90f,2.74f,5.9f),.078f,handrail);
                Rail(V(-.78f,4.44f,2.3f),V(-.78f,2.74f,5.9f),.078f,handrail);
            }
            else if(g)
            {
                // In photo 57 a further flight rises beyond the fourth floor.
                // Keep the returning third-floor flight clear under it.
                for(int i=0;i<9;i++)
                {
                    float top=(i+1)*.17f,z=2.3f+(i+.5f)*.36f;
                    Box("Ступень на крышу",V(-1.88f,top-.12f,z),V(1.94f,.24f,.365f),stone);
                    Detail(V(-.91f,top+.5f,z),V(.04f,1,.04f),handrail);
                }
                Rail(V(-.91f,1,2.3f),V(-.91f,2.53f,5.54f),.078f,handrail);
                Box("Стена у двери на крышу",V(-1.88f,2.19f,4.87f),V(2.07f,2.12f,.18f),paint);
                foreach(int s in Both) Detail(V(-1.88f+s*.96f,2.2f,4.63f),V(.07f,2.1f,.12f),metal);
                Box("Закрытая дверь на крышу",V(-1.88f,2,4.73f),V(1.98f,2.45f,.13f),slate);
                foreach(int k in Both)
                    Box("Заграждение",V(-1.88f,2,4.56f+k*.055f),V(2.42f,.17f,.105f),walnut)
                        .transform.localRotation=Quaternion.Euler(0,0,k*36);
                Detail(V(-1.88f,2,4.39f),V(.98f,.3f,.06f),emergency);
                Sign("КРЫША",V(-1.88f,2,4.35f),.134f,Yaw(0),Color.white);
            }
            else Box("Ограждение верхней площадки",V(-1.88f,.51f,2.31f),V(2.03f,1.02f,.11f),slate);
            if(g) StairDetails(f,green);
            else
            {
                Detail(V(2.11f,2.39f,.08f),V(1.05f,.83f,.11f),navy);
                Sign((f+1).ToString(),V(2.11f,2.4f,.013f),.48f,Quaternion.identity,Color.white);
            }
            Lamp(V(0,3.18f,1.34f),b);
            frame=save;
        }

        static void StreetFlight(float depth,Material paint,bool g)
        {
            LowerFlight(.19f,2.3f,5.9f,1.94f,railGreen);
            Box("Основание марша",V(-1.92f,Street/2,4.1f),V(2.16f,-Street,3.6f),stone);
            Slab(-3,3,5.9f,depth,Street,stone);
            // Close the unused strip alongside the flights, leaving the space
            // under the half-landing clear all the way to the exterior door.
            Box("Боковая стенка",V(1.25f,.85f,4.1f),V(.18f,H-Street,3.6f),paint);
            Box("Торец у площадки",V(2.12f,1.7f,2.32f),V(1.76f,H,.15f),paint);
            Box("Торец у входа",V(2.12f,.85f,5.9f),V(1.76f,H-Street,.16f),paint);
            foreach(int s in Both)
            {
                Box("Низ лестничной клетки",V(s*2.94f,Street/2,5.9f),V(.12f,-Street,7.2f),paint);
                Box("Цоколь входа",V(s*2.25f,Street/2,depth),V(1.5f,-Street,.2f),stone);
            }
            Lamp(V(0,1.43f,6.85f),paint==mint);
            if(!g) return;
            Box("Потолок входа",V(0,H-.09f,8.65f),V(6,.18f,1.7f),paint);
            Slab(-3,3,depth,depth+3,Street,paving);
            var saved=frame;
            frame*=Matrix4x4.Translate(V(0,Street,0));
            EscapeDoor(depth);
            Box("Над дверью",V(0,3.45f,depth),V(3,1.7f,.2f),buffBrick);
            foreach(int s in Both)
                Detail(V(s*1.49f,1.54f,depth+.13f),V(.15f,3.08f,.18f),limestone);
            Detail(V(0,3.08f,depth+.14f),V(3.15f,.14f,.19f),limestone);
            frame=saved;
        }

        static void DiningBuilding()
        {
            frame=Matrix4x4.identity;
            for(int f=0;f<2;f++)
            {
                float y=f*H;
                // Two lobbies at opposite ends of the windowed front gallery.
                Slab(-56,56,-9,8,y,hallFloor);
                for(int tile=-7;tile<=7;tile++)
                    Detail(V(tile*7.4f,y+.005f,6),V(7.4f,.01f,4),galleryStone);
                Slab(-41,41,8,15,y,hallFloor);
                foreach(int s in Both)
                {
                    float x=s*48;
                    Slab(x-7,x+7,-37,-9,y,hallFloor);
                    Slab(s*55.5f-.5f,s*55.5f+.5f,-37,-9,y,hallFloor);
                    Slab(s*33-8,s*33+8,-37,-9,y,hallFloor);
                    Slab(s*45-4,s*45+4,8,15,y,hallFloor);
                    Slab(s*55.5f-.5f,s*55.5f+.5f,8,15,y,hallFloor);
                    Facade(s*56,y,-16,s*90,62,-s*22f);
                    if(f==0)
                    {
                        Porch(V(s*56,0,6),s*90,5.2f,2.2f,true);
                        OutdoorDoor(V(s*56,0,6),s*90,"КОРПУС 50");
                    }
                    GlassWall(V(s*25,y,-21),-s*90,24);
                    GlassWall(V(s*48.5f,y,15),0,15);
                    for(int i=0;i<2;i++)
                    {
                        float a=s*(46.5f+6*i);
                        if(f>0 || i==0) Lamp(V(a,y+3.175f,10.7f),false);
                        Lamp(V(a,y+3.175f,1.2f),false);
                    }
                    // The upper lobby overlooks the stair through a real floor cut.
                    DiningStair(s,f);
                    for(int i=0;i<5;i++)
                    {
                        Lamp(V(s*48,y+3.175f,4-i*5),false);
                        Lamp(V(s*28,y+3.175f,-12-i*5),false);
                        Plant(V(s*25.67f,y,-11.2f-i*4.85f));
                        Detail(V(s*29.8f,1.7f+y,-11.2f-i*4.85f),V(.54f,3.4f,.54f),hallStone);
                    }
                    for(int i=0;i<3;i++)
                    {
                        Bench(V(s*45,y,-1.7f-i*3.1f),90*s);
                        Plant(V(s*54.8f,y,-2.1f-i*4.25f));
                    }
                    for(int j=0;j<4;j++) Lamp(V(s*36,y+3.175f,-13-6*j),false);
                    var saved=frame;
                    frame=Matrix4x4.TRS(V(s*41.7f,y,-23),Quaternion.identity,Vector3.one);
                    FurnishDining(21,24);
                    frame=saved;
                    if(f==1) Header(V(s*55.6f,y,6),s*90,s>0?"А":"Б");
                }
                Slab(-25,25,-37,-33,y,hallFloor);
                Slab(-56,56,-47,-37,y,hallFloor);
                Facade(0,y,-47,180,112);
                GlassWall(V(0,y,-33),0,50);
                GlassWall(V(0,y,-9),180,50);
                for(int j=-7;j<=7;j++)
                {
                    Lamp(V(j*7,y+3.175f,-39),false);
                    if(j%2==0) Plant(V(j*6,y,-34));
                }
                for(int j=-13;j<=13;j++)
                    CanteenTable(V(j*3.8f,y,-43));
                for(int j=-8;j<=8;j++) Lamp(V(j*6.4f,y+3.175f,6),false);
                for(int j=-7;j<=7;j++)
                    for(int k=0;k<3;k++) Detail(V(j*6,y+.02f,5.14f+k*.065f),V(6,.02f,.026f),silver);
                if(f==0)
                {
                    Facade(0,y,15,0,82,0);
                    Porch(V(0,0,15),0,5,1.8f,false);
                    OutdoorDoor(V(0,0,15),0,"КОРПУС 50");
                }
                else Facade(0,y,15,0,82);
                foreach(int s in Both)
                {
                    // Displays stand in the wide lobby, away from the straight-through route.
                    Display(V(s*46,y,10.5f),s*90);
                    Plant(V(s*55,y,8.35f));
                    Detail(V(s*55.83f,y+1.47f,10.98f),V(.11f,2.1f,3.54f),walnut);
                    Picture("Стенд приёмной комиссии",V(s*55.74f,y+1.47f,10.98f),Yaw(-s*90),3.42f,2,science);
                    if(f==1) Display(V(s*51,y,.2f),180);
                    else Bench(V(s*50,y,.3f),0);
                }
            }
            Slab(-56,56,-9,15,2*H,wall);
            Slab(-56,-25,-33,-9,2*H,wall);
            Slab(25,56,-33,-9,2*H,wall);
            Slab(-56,56,-47,-33,2*H,wall);
            foreach(var r in CampusLayout.Facilities())
            {
                frame=Matrix4x4.TRS(r.Center,Yaw(r.Rotation),Vector3.one);
                FacilityRoom(r);
            }
            frame=StreetFrame;
            for(int i=-2;i<=2;i++)
            {
                LandscapeTree(V(i*8,-.2f,-27),i+52,true);
                Bench(V(i*8,0,-13),180);
            }
            Box("Дорожка внутреннего двора",V(0,-.13f,-21),V(50,.18f,3),asphalt);
            frame=Matrix4x4.identity;
        }

        static void DiningStair(int side,int f)
        {
            float x=side*52,y=f*H;
            if(f==0)
            {
                Slab(x-3,x+3,8,15,0,hallFloor);
                Box("Площадка 50",V(x,1.6f,13.97f),V(6,.2f,2.06f),stone);
                for(int i=0;i<10;i++)
                {
                    float top=.17f*(i+1);
                    Box("Ступень 50",V(x-1.42f,top-.12f,8+(i+.5f)*.5f),V(2.74f,.24f,.504f),limestone);
                    Box("Ступень 50",V(x+1.42f,1.7f+top-.12f,13-(i+.5f)*.5f),V(2.74f,.24f,.504f),limestone);
                    foreach(int s in Both)
                        Detail(V(x+s*.07f,.54f+(s==1?3.4f-top:top),8+(i+.5f)*.5f),V(.05f,.9f,.05f),metal);
                }
                Rail(V(x-.07f,1,8),V(x-.07f,2.7f,13),.11f,walnut);
                Rail(V(x+.07f,4.4f,8),V(x+.07f,2.7f,13),.11f,walnut);
            }
            foreach(int s in Both)
            {
                Box("Ограждение 50",V(x+2.92f*s,y+.5f,11.5f),V(.09f,1,7),EntranceGlass);
                Detail(V(x+s*2.92f,y+1.04f,11.5f),V(.13f,.12f,7),walnut);
                for(int i=0;i<14;i++) Detail(V(x+2.92f*s,y+.51f,8.15f+i*.51f),V(.038f,1,.038f),metal);
            }
            if(f==1)
            {
                Box("Ограждение 50",V(x-1.5f,y+.49f,8),V(3,.98f,.09f),EntranceGlass);
                Detail(V(x-1.5f,y+1,8),V(3,.13f,.15f),walnut);
                for(int i=0;i<9;i++) Detail(V(x-2.88f+.35f*i,y+.5f,8),V(.04f,1,.04f),metal);
            }
        }

        static void ShopFront(FacilityPlan plan,float[] doors)
        {
            float z=-plan.Length/2,edge=-plan.Width/2;
            for(int i=0;i<=doors.Length;i++)
            {
                float next=i==doors.Length?plan.Width/2:doors[i]-.65f;
                float span=next-edge,x=(next+edge)/2;
                Box("Витрина",V(x,1.4f,z),V(span,2.8f,.055f),EntranceGlass);
                int n=Mathf.CeilToInt(span/1.6f);
                for(int k=0;k<=n;k++)
                    Detail(V(edge+k*span/n,1.4f,z),V(.089f,2.8f,.12f),plan.Kind=="coffee"?walnut:ice);
                Detail(V(x,.38f,z),V(span,.76f,.12f),plan.Kind=="coffee"?walnut:hallStone);
                if(i<doors.Length) edge=doors[i]+.65f;
            }
            Detail(V(0,3,z),V(plan.Width,.8f,.2f),hallStone);
        }

        static void FacilityDetails(FacilityPlan r)
        {
            if(r.Kind=="dining")
                for(float x=-r.Width/2+6;x<r.Width/2-2;x+=8)
                {
                    Detail(V(x,1.6f,-r.Length/2+1),V(.46f,3.2f,.46f),hallStone);
                    Detail(V(x,1.6f,r.Length/2-.25f),V(4,1.8f,.07f),copper);
                }
            if(r.Kind=="coffee" || r.Kind=="office")
            {
                Detail(V(0,2.13f,r.Length/2-.28f),V(6.7f,1.3f,.045f),navy);
                Sign(r.Kind=="coffee"?"Atomic Coffee":"СТУДЕНЧЕСКИЙ ОФИС",V(0,2.34f,r.Length/2-.325f),
                    .32f,Quaternion.identity,new Color(.43f,.85f,1));
            }
        }
        static void Display(Vector3 p,float yaw)
        {
            var save=frame;
            frame=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            Box("Информационный стенд",V(0,1.14f,0),V(2.7f,2.28f,.13f),blue);
            Detail(V(0,2.03f,-.083f),V(2.68f,.36f,.04f),navy);
            Sign("НИЯУ МИФИ",V(0,2.04f,-.115f),.18f,Quaternion.identity,Color.white);
            Picture("Выставка",frame.MultiplyPoint3x4(V(0,1.09f,-.098f)),frame.rotation*Yaw(180),2.58f,1.45f,reading);
            Box("Стойка",V(0,.52f,-.59f),V(1.2f,1.04f,.56f),steelBlue);
            Detail(V(0,1.05f,-.59f),V(1.31f,.08f,.62f),walnut);
            frame=save;
        }
    }
}
