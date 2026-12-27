using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // Six-metre stair bay. Leave a side aisle to the courtyard door in G.
        static void StairBay(Vector3 start,float yaw,int f,int floors,bool b,bool outside,bool g,float depth)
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
                if(outside) StreetFlight(depth,paint);
                else Box("Пол лестничной клетки",V(0,-.09f,(depth+2.3f)/2),V(6,.18f,depth-2.3f),stone);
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
            if(f==0 && g)
            {
                Rail(V(1.24f,.94f,2.4f),V(1.24f,.94f,7.66f),.074f,handrail);
                for(int j=0;j<=16;j++) Detail(V(1.24f,.46f,2.4f+j*.328f),V(.034f,.92f,.034f),silver);
                Box("Ограждение прохода",V(1.24f,.23f,4.98f),V(.12f,.46f,5.36f),paint);
                Box("Кромка площадки",V(1.24f,1.02f,6.85f),V(.13f,1.56f,1.9f),paint);
            }
            if(!g)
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
                    if(!b || f!=0) Box("Марш вверх",V(-1.88f,top-.12f,2.3f+(i+.5f)*.36f),V(1.94f,.24f,.365f),stone);
                    Box("Обратный марш",V(.19f,1.7f+top-.12f,5.9f-(i+.5f)*.36f),V(1.94f,.24f,.365f),stone);
                    foreach(int s in Both)
                        Detail(V(-.84f+s*.057f,.57f+(s==1?3.4f-top:top),2.3f+(i+.5f)*.36f),V(.034f,.95f,.034f),green?railGreen:b?mint:silver);
                }
                Rail(V(-.90f,1.04f,2.3f),V(-.90f,2.74f,5.9f),.078f,handrail);
                Rail(V(-.78f,4.44f,2.3f),V(-.78f,2.74f,5.9f),.078f,handrail);
                if(b && f==0) for(int j=0;j<7;j++)
                {
                    var rubble=Box("Завал",V(-1.9f,.36f+j*.14f,2.84f+j*.34f),V(1.64f,.76f,.75f),wall);
                    rubble.transform.Rotate(j*5,12*j,6*j,Space.Self);
                }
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

        static void StreetFlight(float depth,Material paint)
        {
            // Photos 7 and 32. The exit is below the first-floor landing.
            const float street=-.48f;
            Slab(-3,1.24f,2.3f,7.8f,0,stone);
            Slab(1.24f,3,2.3f,3.2f,0,stone);
            for(int j=0;j<3;j++)
                Slab(1.24f,3,3.2f+j*.43f,3.63f+j*.43f,-(j+1)*.16f,stone);
            Slab(1.24f,3,4.49f,7.8f,street,stone);
            Slab(-3,3,7.8f,depth,street,stone);
            Box("Цоколь прохода",V(1.24f,-.23f,5.04f),V(.13f,.54f,5.52f),paint);
            Box("Под площадкой",V(-.88f,.62f,7.75f),V(4.24f,2.22f,.13f),paint);
            Box("Стена за площадкой",V(-.84f,2.55f,7.86f),V(4.28f,1.7f,.16f),paint);
            Box("Торец лестницы",V(1.25f,2.55f,6.85f),V(.18f,1.7f,1.94f),paint);
            Box("Потолок выхода",V(2.12f,H-.09f,5.05f),V(1.76f,.18f,5.5f),paint);
            Box("Потолок выхода",V(0,H-.09f,8.65f),V(6,.18f,1.7f),paint);
            foreach(int s in Both)
            {
                Box("Низ лестничной клетки",V(s*2.94f,-.24f,5.9f),V(.12f,.48f,7.2f),paint);
                Box("Цоколь входа",V(s*2.25f,-.24f,depth),V(1.5f,.48f,.2f),stone);
                Box("Борт входа",V(s*1.48f,-.2f,depth+1.5f),V(.13f,.61f,3),stone);
                Slab(s*2.25f-.75f,s*2.25f+.75f,depth,depth+3,0,paving);
            }
            Slab(-1.5f,1.5f,depth,depth+1.8f,street,stone);
            for(int j=0;j<3;j++)
                Slab(-1.5f,1.5f,depth+1.8f+j*.4f,depth+2.2f+j*.4f,street+.16f*(j+1),stone);
            Lamp(V(2.09f,3.17f,5.55f),false);
            Lamp(V(0,3.17f,8.67f),false);
            var saved=frame;
            frame*=Matrix4x4.Translate(V(0,street,0));
            EscapeDoor(depth);
            Box("Над дверью",V(0,2.84f,depth),V(3,.48f,.2f),buffBrick);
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
                    if(f==0) OutdoorDoor(V(s*56,0,6),s*90,"КОРПУС 50");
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
            frame=Matrix4x4.identity;
            for(int i=-2;i<=2;i++)
            {
                LandscapeTree(V(i*8,-.2f,-27),i+52,true);
                Bench(V(i*8,0,-13),180);
            }
            Box("Дорожка внутреннего двора",V(0,-.13f,-21),V(50,.18f,3),asphalt);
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
