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
            EntranceFlight(0,landing,width,p.z==15?.29f:.36f);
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
            Base(0,36,19,30,CampusLayout.Landing(0)-.18f);
            // Preserve the two recessed flights beside the vestibule.
            Base(0,71.475f,27.6f,7.95f);
            Base(0,76.85f,20.5f,2.8f);
            Base(0,82.625f,27.6f,8.75f);
            foreach(int s in Both)
            {
                Base(s*44,CampusLayout.Fifty(0,0,3).z,24,10);
                Base(s*40,CampusLayout.SpurCenter,18,18,-1.3f);
                Base(s*40,CampusLayout.SpurBack+1.5f,3,3,CampusLayout.SpurLevel-.18f);
                Base(s*40,(CampusLayout.SpurTop+58)/2,3,58-CampusLayout.SpurTop);
                Base(s*39.9f,69,52.2f,22);
                Base(s*69,65.4f,6,14.8f);
                Base(s*10.8f,62.75f,6,9.5f);
                Base(s*10.8f,56.95f,6,2.1f,CampusLayout.LowerLevel-.18f);
                Base(s*7.8f,53.5f,.2f,5,0);
                Base(s*103.75f,47,12.5f,94);
                Base(s*92.75f,s>0?31.25f:32,9.5f,s>0?54.5f:56);
                Base(s*92.75f,80,9.5f,28);
                if(s>0) Base(94,65.25f,4,1.5f);
                else Base(-91,65.25f,6,1.5f);
                Base((97.5f+CampusLayout.EndStart(s))*s/2,2,97.5f-CampusLayout.EndStart(s),4);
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
            float start=CampusLayout.EndStart(side), turn=CampusLayout.EndFlightTurn;
            const int steps=10;
            float tread=(start-turn)/steps, rise=H/(2*steps);
            float y=f*H;
            if(f==0)
            {
                var save=frame;
                frame=Matrix4x4.TRS(V(side*start,0,2),Yaw(-side*90),Vector3.one);
                LowerFlight(side,0,start-turn,1.9f,railGreen);
                Box("Основание марша",V(-side,Street/2,(start-turn)/2),V(2,-Street,start-turn),stone);
                Slab(-2,2,start-turn,start-CampusLayout.WingEdge,Street,stone);
                Box("Цоколь фасада",V(-side*1.52f,Street/2,start-CampusLayout.WingEdge),V(.96f,-Street,.2f),limestone);
                Box("Цоколь торца",V(-side*1.95f,Street/2,(start-88)/2),V(.1f,-Street,start-88),limestone);
                Lamp(V(0,1.43f,3.98f),side<0);
                frame=save;
                WingStreetDoor(side,CampusLayout.EndDoorZ);
            }
            float edge=start;
            Box("Площадка торцевой лестницы",V(side*(97.5f+edge)/2,y-.09f,2),V(97.5f-edge,.18f,4),stone);
            Lamp(V(side*95,y+3.15f,3),side<0);
            float signX=side*95;
            Detail(V(signX,y+1.85f,3.89f),V(.92f,.84f,.06f),navy);
            Sign((f+1).ToString(),V(signX,y+1.85f,3.85f),.46f,Quaternion.identity,Color.white);
            if(!CampusLayout.EndFlight(side,f))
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
            var paint=g?(green?stairGreen:ivoryPaint):b?labCream:wornWall;
            var handrail=green?railGreen:walnut;
            foreach(int s in Both)
            {
                Box("Лестничная клетка",V(s*2.94f,1.7f,depth/2),V(.12f,H,depth),paint);
                Detail(V(s*2.85f,.63f,depth/2),V(.07f,1.26f,depth),green?mint:b?ivoryPaint:limestone);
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
                Box("Остекление площадки",V(-.84f,1.7f,7.86f),V(4.28f,H,.04f),EntranceGlass);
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
                        Detail(V(-.84f+s*.057f,.57f+(s==1?3.4f-top:top),2.3f+(i+.5f)*.36f),V(.034f,.95f,.034f),green?railGreen:silver);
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
                if(b && f>0)
                {
                    Detail(V(-2.81f,2.1f,1.22f),V(.06f,.76f,.86f),navy);
                    Sign((f+1).ToString(),V(-2.77f,2.1f,1.22f),.44f,Yaw(-90),Color.white);
                }
                else
                {
                    if(f>0) Box("Стена с номером этажа",V(2.17f,1.7f,.2f),V(1.48f,H,.14f),paint);
                    Detail(V(2.11f,2.39f,.08f),V(1.05f,.83f,.11f),navy);
                    Sign((f+1).ToString(),V(2.11f,2.4f,.013f),.48f,Quaternion.identity,Color.white);
                }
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

        // Floor 1 is two independent foyers. The rest is an empty shell:
        // no floor, props, pickups or stair in the middle under the gallery.
        static void DiningEntrances()
        {
            const float height=H-.18f-Street, mid=Street+height/2;
            foreach(int s in Both)
            {
                float rear=s>0?CampusLayout.CanteenRear:CampusLayout.OfficeRear;
                float buffet=s>0?-6:-12;
                Box("Фасад у ворот",V(s*18,mid,8),V(28,height,.2f),BrickBand(28,height));
                Box("Боковой фасад",V(s*56,mid,(rear-2)/2),V(.2f,height,-2-rear),BrickBand(-2-rear,height));
                Box("Тыльный фасад",V(s*41,mid,rear),V(30,height,.2f),BrickBand(30,height));
                Box("Стена под залом",V(s*26,mid,(rear+buffet)/2),V(.2f,height,buffet-rear),BrickBand(buffet-rear,height));
                Box("Стена под буфетом",V(s*15,mid,buffet),V(22,height,.2f),BrickBand(22,height));
                Box("Стена у проезда",V(s*4,mid,(buffet+4)/2),V(.2f,height,4-buffet),BrickBand(4-buffet,height));
                Box("Стена у входа",V(s*29,mid,1),V(6,height,6),BrickBand(6,height));
                Slab(s*44-12,s*44+12,-2,8,0,hallFloor);
                Porch(V(s*56,0,0),s*90,5.2f,2.2f,true);
                OutdoorDoor(V(s*56,0,CampusLayout.DiningDoorZ),s*90,"КОРПУС 50");
                Box("Торец у входа",V(s*56,H/2,-1.75f),V(.18f,H,.5f),hallStone);
                Box("Торец за тамбуром",V(s*56,H/2,4.75f),V(.18f,H,6.5f),hallStone);
                Box("Перемычка 50",V(s*56,2.985f,0),V(.18f,.83f,3),hallStone);
                const float end=56-CampusLayout.VestibuleDepth;
                float windows=end-(s<0?CloakWidth:0);
                float inner=s<0?36:32;
                WindowBand(CampusLayout.Fifty(s*(inner+windows)/2,0,8),0,windows-inner,H,.73f,2.84f);
                if(s<0) Box("Фасад за торцом",V(-34,H/2,8),V(4,H,.2f),BrickBand(4,H));
                Box("Глухой фасад входа",V(s*(windows+56)/2,H/2,8),V(56-windows,H,.2f),BrickBand(56-windows,H));
                Box("Простенок у гардероба",V(s*(end+56)/2,H/2,4.955f),V(56-end,H,6.09f),hallStone);
                // The long south wall doubles as the vestibule wall. The door replaces
                // a section of that wall, with no return projecting into the lobby.
                EntranceVestibule(s);
                void SouthWall(float from,float to) =>
                    Box("Стена вестибюля",V(s*(from+to)/2,H/2,-2),V(to-from,H,.18f),hallStone);
                SouthWall(49.95f,56);
                SouthWall(s<0?32:46,47.75f);
                FixedDoor(s>0?"50-left":"50-right","ЗАКРЫТО",V(s*48.85f,0,-2),180,2.2f,oakPanel,hallStone);
                if(s>0)
                {
                    SouthWall(32,38);
                    Slab(38,46,-9.5f,-2,0,floorFinish);
                }
                Box("Торец вестибюля",V(s*32,1.7f,3),V(.16f,H,10),hallStone);
                if(s<0)
                {
                    Box("Торец за лестницей",V(-36,H/2,.7f),V(.18f,H,5.4f),hallStone);
                    Box("Торец у окна",V(-36,H/2,6.8f),V(.18f,H,2.4f),hallStone);
                    FixedDoor("50-side","ЗАКРЫТО",V(-36,0,4.5f),90,2.2f,oakPanel,hallStone);
                    ClosedCloakroom();
                }
                else CoffeeSeating();
                for(int i=0;i<6;i++)
                {
                    float x=s*(34+i*4);
                    Detail(V(x,.008f,3),V(4,.016f,10),galleryStone);
                    if(x*s<inner) continue;
                    if(x*s<windows) Lamp(V(x,3.11f,5.72f),false);
                    if(i==0 || i==3 || i==4 || i==1 && s<0)
                    {
                        float u=i==1?s*37.1f:x, z=i==0?1.77f:3;
                        Detail(V(u,3.19f,z),V(1.13f,.13f,.49f),metal);
                        Lamp(V(u,3.11f,z),false);
                    }
                    if(x*s<windows-1) Radiator(V(x,0,7.75f),180,1.84f);
                }
                foreach(int i in new[]{0,1})
                    Picture("Объявления",CampusLayout.Fifty(s*(52+i*1.72f),1.56f,-1.89f),Yaw(0),.88f,1.21f,campusPhotos[6+i]);
                DiningStair(s);
            }
            VehicleGate();
        }

        const float CloakWidth=3.5f;
        static void ClosedCloakroom()
        {
            const float x=-56+CampusLayout.VestibuleDepth+CloakWidth/2;
            Box("Закрытый гардероб",V(x,H/2,6.62f),V(CloakWidth,H,2.58f),hallStone);
            Detail(V(x,1.56f,5.31f),V(3.4f,1.75f,.08f),slate);
            for(int j=0;j<20;j++)
                Detail(V(x,.77f+j*.084f,5.26f),V(3.4f,.067f,.065f),silver);
            for(int i=-1;i<=1;i++)
                Detail(V(x+1.68f*i,1.61f,5.19f),V(.09f,1.76f,.14f),metal);
            Box("Стойка гардероба",V(x,.49f,5.15f),V(CloakWidth,.98f,.54f),oakPanel);
            Detail(V(x,1,5.09f),V(CloakWidth,.08f,.73f),walnut);
            Detail(V(x,2.72f,5.21f),V(2.92f,.47f,.12f),navy);
            Sign("ГАРДЕРОБ",V(x,2.72f,5.13f),.23f,Yaw(0),Color.white);
            Detail(V(x+.69f,1.62f,5.17f),V(1,.32f,.06f),paper);
            Sign("ЗАКРЫТО",V(x+.69f,1.62f,5.13f),.14f,Yaw(0),red.color);
        }

        static void VehicleGate()
        {
            const float z=CampusLayout.VehicleGateZ-CampusLayout.FiftyOffset;
            Box("Перемычка ворот",V(0,2.83f,z),V(8,.79f,.34f),buffBrick);
            foreach(int s in Both)
            {
                float x=s*2;
                Box("Железные ворота 50",V(x,.34f,z),V(4,4.2f,.19f),slate);
                for(int i=-7;i<=7;i++)
                    Detail(V(x+i*.247f,.34f,z+.104f),V(.062f,4.03f,.056f),metal);
                foreach(int edge in Both)
                {
                    Detail(V(x+edge*1.93f,.34f,z+.145f),V(.12f,4.18f,.11f),metal);
                    Detail(V(x,.34f+edge*2,z+.145f),V(3.96f,.14f,.11f),metal);
                    Detail(V(s*3.86f,.34f+edge*1.48f,z+.22f),V(.58f,.11f,.083f),silver);
                }
                Rail(V(s*3.88f,-1.62f,z+.15f),V(s*.12f,2.3f,z+.15f),.11f,metal);
                Detail(V(x,-.34f,z+.162f),V(3.95f,.115f,.11f),silver);
                Detail(V(s*4.18f,.54f,z+.08f),V(.39f,5.35f,.48f),limestone);
                Detail(V(s*3.37f,-.41f,z+.23f),V(.48f,.12f,.03f),letterLight);
            }
            Detail(V(0,-.34f,z+.252f),V(.88f,.11f,.09f),metal);
            Detail(V(.15f,-.49f,z+.31f),V(.14f,.19f,.095f),gold);
            Lamp(V(0,2.68f,z+.46f),false);
        }

        static void DiningBuilding()
        {
            frame=Matrix4x4.Translate(CampusLayout.Fifty(0,0,0));
            blackTable=Mat(new Color(.125f,.12f,.135f));
            DiningEntrances();
            // One window line at z=8. Only the two stair wells cut the upper slab.
            Slab(-26,26,4,8,H,hallFloor);
            Slab(-26,26,4,8,2*H,wall);
            foreach(int s in Both)
            {
                float rear=s>0?CampusLayout.CanteenRear:CampusLayout.OfficeRear;
                float buffet=s>0?-6:-12;
                foreach(float y in new[]{H,2*H})
                {
                    var mat=y==H?hallFloor:wall;
                    Slab(s*15-11,s*15+11,buffet,4,y,mat);
                    Slab(s*41-15,s*41+15,rear,0,y,mat);
                    Slab(s*41-15,s*41+15,4,8,y,mat);
                    Slab(s*32-6,s*32+6,0,4,y,mat);
                    Slab(s*50.5f-5.5f,s*50.5f+5.5f,0,4,y,mat);
                    if(y>H) Slab(s*41.5f-3.5f,s*41.5f+3.5f,0,4,y,mat);
                }
                // Both bridges are aligned with the upper flight. The corners
                // beyond the portals contain the bank and the open coffee counter.
                WindowBand(CampusLayout.Fifty(s*56,H,(rear-2)/2),s*90,-2-rear,H,.82f,2.7f);
                Box("Простенок у перехода",V(s*56,1.5f*H,-1.25f),V(.2f,H,1.5f),hallStone);
                Box("Торец у перехода",V(s*56,1.5f*H,5.25f),V(.2f,H,5.5f),hallStone);
                Box("Перемычка перехода",V(s*56,H+3,1),V(.2f,.8f,3),hallStone);
                if(s>0) WindowBand(CampusLayout.Fifty(s*41,H,rear),180,30,H,.61f,2.81f);
                WindowBand(CampusLayout.Fifty(s*26,H,(rear+buffet)/2),-s*90, buffet-rear,H,.74f,2.81f);
            }
            Box("Стена галереи",V(0,1.5f*H,4),V(8,H,.18f),hallStone);
            Box("Стена за кофейней",V(-53.4f,H*1.5f,8),V(5.2f,H,.2f),hallStone);
            WindowBand(CampusLayout.Fifty(2.6f,H,8),0,106.8f,H,.79f,2.83f);
            for(int i=-6;i<=6;i++)
            {
                float x=i*4;
                Detail(V(x,H+.008f,6),V(4,.016f,4),galleryStone);
                Detail(V(x,H+3.16f,6),V(4,.1f,4),corridorCeiling);
                Lamp(V(x,H+3.05f,6),false);
                Detail(V(x,H+1.6f,4.14f),V(1.46f,1,.05f),paper);
                Picture("Галерея фотографий",CampusLayout.Fifty(x,H+1.6f,4.17f),Yaw(0),1.39f,.93f,campusPhotos[(i+6)%10]);
                Radiator(V(x,H,7.73f),180,1.84f);
                if(i%2==0) GalleryPlant(V(x+(i>0?-1.57f:1.57f),H,7.30f),i);
                if(i%2==0) Detail(V(x+1.94f,H+1.58f,4.18f),V(.38f,3.16f,.34f),hallStone);
            }
            for(int k=-1;k<=1;k++)
            {
                Detail(V(0,H+.024f,6+k*.082f),V(96,.01f,.037f),silver);
                foreach(int s in Both)
                {
                    Detail(V(s*(48+k*.082f),H+.024f,3.5f),V(.037f,.01f,5),silver);
                    Detail(V(s*52,H+.024f,1+k*.082f),V(8,.01f,.037f),silver);
                }
            }
            BankCorner();
            UpperCoffeeSeating();
            foreach(int s in Both)
            {
                for(int i=0;i<6;i++)
                {
                    float x=s*(28.5f+5*i);
                    if(i!=5) Lamp(V(x,H+3.09f,5.95f),false);
                    if(i!=2 && i!=3) Lamp(V(x,H+3.09f,1.24f),false);
                    if(i!=5) Radiator(V(x,H,7.74f),180,2.45f);
                    Detail(V(x,H+.008f,6),V(5,.016f,4),galleryStone);
                }
                Detail(V(s*41,H+.008f,-1),V(30,.016f,2),mosaicFloor);
                foreach(int edge in Both)
                    Detail(V(s*41.5f+edge*9.25f,H+.008f,2),V(11.48f,.016f,4),mosaicFloor);
                ExhibitCubes(s);
                // Close the reveal between the 3 m frame and the 4 m gallery.
                foreach(int edge in Both)
                    Box("Откос галереи",V(s*26,H*1.5f,6+edge*1.75f),V(.18f,H,.50f),hallStone);
                Box("Над фрамугой",V(s*26,H+3.23f,6),V(.18f,.34f,3),hallStone);
                FrameOpening(V(s*26,H,6),s*90,2.87f,walnut);
                FrameOpening(V(s*55.84f,H,1),s*90,2.85f,ice);
                if(s>0) Header(CampusLayout.Fifty(55.69f,H,1),90,"А");
                else
                {
                    for(int i=0;i<14;i++) Detail(V(-55.83f,H+1.6f,-1.92f+i*.101f),V(.11f,3.2f,.089f),chairMat);
                    Detail(V(-55.56f,H+2.85f,1),V(.11f,.61f,2.56f),ice);
                    Sign("ПРИЁМНАЯ КОМИССИЯ   /   Б",V(-55.48f,H+2.85f,1),.141f,Yaw(-90),navy.color);
                }
            }
            foreach(var r in CampusLayout.Facilities())
            {
                frame=Matrix4x4.TRS(r.Center,Yaw(r.Rotation),Vector3.one);
                FacilityRoom(r);
            }
            frame=Matrix4x4.identity;
        }

        static void ScreenCollider(Vector3 center,Vector3 size)
        {
            var barrier=Group(root,"Ограждение");
            barrier.SetPositionAndRotation(frame.MultiplyPoint3x4(center),frame.rotation);
            barrier.gameObject.AddComponent<BoxCollider>().size=size;
        }

        static void StairGrille(Vector3 p,float angle,int width,bool panels)
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(p,Yaw(angle),Vector3.one);
            ScreenCollider(V(0,H/2,0),V(width,H,.1f));
            foreach(float y in new[]{.065f,1.02f,2.22f,3.18f})
                Detail(V(0,y,0),V(width,.075f,.096f),y==1.02f?walnut:metal);
            for(int i=0;i<=width*6;i++)
            {
                float x=i/6f-width*.5f;
                float bar=i%6==0?.062f:.025f;
                Detail(V(x,1.61f,0),V(bar,3.22f,bar),metal);
                if(!panels || i%6!=3) continue;
                foreach(float y in new[]{.56f,2.70f})
                {
                    Detail(V(x,y,0),V(.73f,.84f,.105f),walnut);
                    for(int j=-2;j<=2;j++)
                    {
                        Detail(V(x,y+.153f*j,0),V(.73f,.022f,.12f),oakPanel);
                        Orb(V(x+.23f,y+.153f*j,0),V(.111f,.111f,.159f),copper);
                    }
                }
            }
            frame=saved;
        }

        // The lower run faces the street door. Both flights are parallel to X.
        static void DiningStair(int side)
        {
            const float start=CampusLayout.DiningStairX;
            float X(float distance) => side*(start-distance);
            Box("Площадка 50",V(X(6),1.6f,2),V(2,.2f,4),limestone);
            foreach(int lane in Both)
            {
                float z=2+lane, bottom=lane>0?0:H;
                for(int i=0;i<10;i++)
                {
                    float top=bottom+(lane>0?i+1:-i)*.17f;
                    float x=X(.25f+.5f*i);
                    Box("Ступень 50",V(x,top-.12f,z),V(.505f,.24f,1.97f),limestone);
                    Detail(V(x+side*.21f,top+.002f,z),V(.065f,.005f,1.96f),silver);
                    foreach(int edge in Both)
                        Detail(V(x,top+.46f,z+.94f*edge),V(.035f,1.05f,.035f),metal);
                }
                foreach(int edge in Both)
                {
                    float u=z+edge*.94f;
                    Beam("Дубовый поручень",V(X(0),bottom+1,u),V(X(5),2.7f,u),.086f,walnut,true);
                    Rail(V(X(0),bottom-.13f,u),V(X(5),1.57f,u),.22f,ivoryPaint);
                }
                float outside=2+lane*1.97f;
                Rail(V(X(5),2.7f,outside),V(X(7),2.7f,outside),.09f,walnut);
            }
            Box("Стена у марша 50",V(X(3.5f),H*1.5f,-1),V(7,H,2),hallStone);
            Box("Перила площадки",V(X(7),2.68f,2),V(.09f,.12f,4),walnut);
            for(int j=0;j<16;j++) Detail(V(X(7),2.18f,.125f+.25f*j),V(.034f,1,.034f),metal);
            // The first two metres at the bridge end are the sole access to the upper flight.
            StairGrille(V(X(3.5f),H,3.98f),0,7,false);
            StairGrille(V(X(7),H,2),side*90,4,true);
            StairGrille(V(X(0),H,3),-side*90,2,true);
            Detail(V(X(0),H+2.42f,1),V(.11f,.085f,2),metal);
            Detail(V(X(0),H+3.17f,1),V(.11f,.10f,2),metal);
            Detail(V(X(0),H+1.6f,.04f),V(.11f,3.2f,.08f),metal);
            for(int i=0;i<10;i++)
            {
                float z=.1f+.2f*i;
                Detail(V(X(0),H+2.93f,z),V(.027f,.48f,.027f),metal);
                for(int j=0;j<8;j++)
                {
                    Vector3 Loop(int k) => V(X(0),H+2.6f+.091f*Mathf.Cos(k*Mathf.PI/4),z+.091f*Mathf.Sin(k*Mathf.PI/4));
                    Rail(Loop(j),Loop(j+1),.019f,metal);
                }
            }
            Lamp(V(X(5.7f),H+3.09f,2),false);
        }
    }
}
