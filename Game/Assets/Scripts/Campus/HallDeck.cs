using UnityEngine;
using static LastLecture.CampusLayout;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // Z 67.5..70.5 is the continuous cross-corridor on all four floors.
        static void HallDeck(int f)
        {
            float y=f*H;
            if(f==0) LowerHall();
            else
            {
                Slab(-HallEdge,HallEdge,67.5f,80,y,hallFloor);
                Slab(-CoreEdge,CoreEdge,StairStart,67.5f,y,hallFloor);
                Facade(0,y,80,0,2*HallEdge);
                Corridor(V(0,y,MainAxis),0,2*HallEdge,0,f);
            }
            Facade(0,y,23,180,19);
            foreach(int s in Both)
            {
                Facade(s*9.5f,y,38,s*90,30);
                // Inner walls beside the cloakrooms and the upper return aisles.
                if(f==0)
                {
                    ServiceFacade(s*10.8f,0,58,6,s*11.65f,Access.Vault);
                    RearExit(s);
                }
                else
                {
                    Slab(s*12.1f-1.7f,s*12.1f+1.7f,58,67.5f,y);
                    Slab(s*StairExit-1.3f,s*StairExit+1.3f,StairBack,StairStart,y,hallFloor);
                    Facade(s*StairExit,y,StairBack,180,2.6f);
                    Box("Торец лестницы",V(s*CoreEdge,y+1.7f,57),V(.2f,H,2),buffBrick);
                    if(f<3) Facade(s*12.1f,y,58,180,3.4f);
                    else
                    {
                        GlassWall(V(s*12.1f,y,67.5f),180,3.4f,true);
                        Facade(s*CoreEdge,y,62.75f,s*90,9.5f);
                    }
                    foreach(float z in new[]{57.55f,61.65f,65.35f})
                        Lamp(V(s*StairExit,y+3.17f,z),false);
                }
                Box("Боковая стена фойе",V(s*FlightEdge,y+1.7f,54.5f),V(.18f,H,3),hallPlaster);
                Box("Плечо библиотеки",V(s*8.65f,y+1.7f,53),V(1.7f,H,.2f),buffBrick);
            }

            if(f==3)
            {
                Slab(-HallEdge,HallEdge,67.5f,70.5f,4*H,ceilingMat);
                Slab(-CoreEdge,CoreEdge,StairBack,67.5f,4*H,ceilingMat);
                Slab(-FlightEdge,FlightEdge,53,StairBack,4*H,ceilingMat);
                Slab(-9.5f,9.5f,23,53,4*H,ceilingMat);
                Slab(-9.5f,9.5f,23,53,Landing(2),parquet);
                Box("Над конференц-залом",V(0,12.66f,53),V(15.6f,1.52f,.18f),hallPlaster);
                return;
            }

            float mid=Landing(f), above=f==2?4*H:Landing(f+1);
            // The library entrance is exactly three metres beyond the split.
            Slab(-FlightEdge,FlightEdge,53,StairBack,mid,hallFloor);
            foreach(int s in Both)
            {
                StairRail(V(s*2.15f,mid,55.91f),V(s*7.7f,mid,55.91f),true);
                Box("Пилон фойе",V(s*5.45f,(mid+above)/2,55.54f),V(.6f,above-mid,.62f),ivoryPaint);
                Detail(V(s*5.45f,mid+.1f,55.54f),V(.68f,.2f,.69f),slate);
                Detail(V(s*5.05f,mid+1.54f,53.1f),V(3.88f,1.57f,.14f),oakPanel);
                Picture("Выставка в фойе",V(s*5.05f,mid+1.54f,53.18f),Yaw(0),3.7f,1.39f,campusPhotos[f+(s>0?5:1)]);
                Plant(V(s*3.48f,mid,55.47f));
                Bench(V(s*5.05f,mid,53.64f),0);
                Detail(V(s*7.68f,mid+1.51f,54.51f),V(.13f,1.97f,2.52f),litGlass);
                for(int i=-1;i<=1;i++) Detail(V(s*7.6f,mid+1.51f,54.51f+i*1.17f),V(.12f,2.02f,.064f),ice);
                Sill(V(s*7.47f,mid+.52f,54.51f),V(.5f,.087f,2.6f),ice);
            }
            for(int i=-1;i<=1;i++) Lamp(V(i*5,above-.23f,54.52f),false);
        }

        static void LowerHall()
        {
            Slab(-FlightEdge,FlightEdge,StairStart,67.5f,0,mosaicFloor);
            Slab(-HallEdge,HallEdge,67.5f,75.45f,0,mosaicFloor);
            Slab(-10.25f,10.25f,75.45f,78.25f,0,mosaicFloor);
            Slab(-HallEdge,HallEdge,78.25f,80.3f,0,mosaicFloor);
            Slab(-HallEdge,HallEdge,80.3f,87,0,paving);
            // No occupiable undercroft behind the turn.
            Box("Цоколь библиотеки",V(0,.15f,53),V(19,3.6f,.2f),buffBrick);
            Box("Стеклоблоки под площадкой",V(0,.02f,55.97f),V(15.6f,3.92f,.12f),windowMat);
            for(int i=-35;i<=35;i++) Detail(V(i*.22f,.33f,56.04f),V(.018f,3.22f,.028f),ice);
            for(int i=0;i<15;i++) Detail(V(0,1.91f-i*.22f,56.04f),V(15.5f,.02f,.028f),ice);
            Box("Основание стены",V(0,-1.62f,56.06f),V(15.6f,.7f,.06f),stone);
            Slab(-2.1f,2.1f,56,StairFront,LowerTurn,mosaicFloor);

            foreach(int s in Both)
            {
                // Both blocked descents are inside the entrance, just beyond the inner doors.
                Box("Торец нижнего спуска",V(s*13.7f,.71f,76.85f),V(.2f,5,2.8f),stone);
                foreach(float z in new[]{75.43f,78.26f})
                    Box("Подпорная стенка",V(s*12,-.83f,z),V(3.55f,1.8f,.1f),stone);
                for(int i=0;i<10;i++)
                {
                    float x=s*(10.42f+i*.34f);
                    Slab(x-.17f,x+.17f,75.45f,78.25f,-.17f*(i+1),stone);
                }
                BlockFlight(s*11.83f,-.85f,76.85f,2.7f);
                StairRail(V(s*10.23f,0,75.61f),V(s*13.55f,-1.7f,75.61f));
                Detail(V(s*12,2.91f,76.85f),V(.04f,.6f,.06f),metal);
                Detail(V(s*12,2.61f,76.85f),V(.21f,.4f,1.48f),navy);
                Sign(s>0?"ХРАМ":"СПУСК",V(s*11.88f,2.61f,76.85f),.16f,Yaw(s*90),Color.white);

                // The two service windows remain accessible from the cloakrooms.
                Slab(s*10.8f-3,s*10.8f+3,58,67.5f,0,hallFloor);
                Box("Стена гардероба",V(s*FlightEdge,1.1f,62.7f),V(.15f,4.6f,9.6f),hallPlaster);
                Slab(s*6.6f-1.2f,s*6.6f+1.2f,60.6f,StairStart,0,hallFloor);
                Slab(s*6.6f-1.2f,s*6.6f+1.2f,58.6f,StairStart,H,ceilingMat);
                Lamp(V(s*6.6f,3.17f,63.31f),false);
                Lamp(V(s*10.94f,3.17f,63.29f),false);
                Lamp(V(s*11.65f,3.17f,59.68f),false);
                Box("Откос у шахты",V(s*5.39f,-.49f,62.1f),V(.1f,1.1f,7),hallStone);
                for(int j=0;j<4;j++)
                {
                    float u=s*6.6f,z=60.35f-j*.5f;
                    float top=-.16f*(j+1);
                    Slab(u-1.2f,u+1.2f,z-.25f,z+.25f,top,hallStone);
                    Detail(V(u,top+.004f,z-.218f),V(2.28f,.008f,.047f),slate);
                }
                Slab(s*6.6f-1.2f,s*6.6f+1.2f,56,StairFront,LowerLevel,mosaicFloor);
                StairRail(V(s*7.64f,0,60.6f),V(s*7.64f,LowerLevel,58.62f));
                for(int j=0;j<8;j++)
                {
                    float x=s*(5.4f-(j+.5f)*.4125f);
                    float top=LowerLevel-.16f*(j+1);
                    Slab(x-.20625f,x+.20625f,56,StairFront,top,hallStone);
                    Detail(V(x-s*.176f,top+.004f,StairTurn),V(.047f,.008f,2.4f),slate);
                }
                StairRail(V(s*5.4f,LowerLevel,56.15f),V(s*2.1f,LowerTurn,56.15f));
                // No barricade on the cross flights. They meet at the bottom of the T.
                Box("Стенка шахты",V(s*3.75f,-1.7f,62.1f),V(3.3f,3.4f,7),hallStone);
                Box("Нижний откос",V(s*2.12f,-1.83f,62.04f),V(.1f,3.46f,6.92f),hallStone);
                Detail(V(s*3.7f,1.76f,58.53f),V(.56f,.16f,.12f),glow);
                // The window and handrail flank the first short descent on its outside.
                Detail(V(s*7.69f,1.39f,61.92f),V(.08f,1.71f,4.79f),ivoryPaint);
                Detail(V(s*7.63f,1.39f,61.92f),V(.054f,1.54f,4.66f),windowMat);
                for(int k=-1;k<=1;k++) Detail(V(s*7.58f,1.39f,61.92f+k*1.16f),V(.067f,1.58f,.064f),ice);
                Sill(V(s*7.53f,.56f,61.92f),V(.39f,.08f,4.82f),ivoryPaint);
                Rail(V(s*7.44f,.98f,64.22f),V(s*7.44f,.98f,60.6f),.078f,walnut);
                for(int i=0;i<5;i++) Detail(V(s*7.44f,.77f,60.6f+i*.9f),V(.038f,.42f,.038f),silver);
            }

            // The last run descends back towards the entrance directly below the main flight.
            for(int i=0;i<10;i++)
            {
                float z=StairFront+i*.46f, top=LowerTurn-(i+1)*.155f;
                Slab(-2.1f,2.1f,z,z+.46f,top,stone);
                Detail(V(0,top+.004f,z+.42f),V(3.84f,.008f,.065f),silver);
                foreach(int s in Both) Detail(V(s*1.65f,top+.009f,z+.42f),V(.34f,.005f,.065f),gold);
            }
            Box("Торец подвала",V(0,-2.06f,63.19f),V(4.2f,3.4f,.18f),slate);
            foreach(int s in Both)
            {
                StairRail(V(s*1.99f,LowerTurn,58.64f),V(s*1.99f,-3.47f,63.2f));
                Beam("Заколоченный спуск",V(s*1.98f,-2.75f,61.88f),V(-s*1.98f,-1.04f,61.88f),.18f,oakPanel,true);
            }
            Box("Заграждение подвала",V(0,-1.89f,62.12f),V(4.2f,2.64f,.21f),metal);
            Detail(V(0,-1.66f,61.73f),V(1.43f,.34f,.06f),emergency);
            Sign("ПРОХОД ЗАКРЫТ",V(0,-1.66f,61.69f),.14f,Yaw(0),Color.white);
            Lamp(V(0,1.875f,57.44f),false);
            foreach(int s in Both)
            {
                Detail(V(s*2.03f,-.41f,60.87f),V(.14f,.22f,.46f),metal);
                Detail(V(s*1.95f,-.41f,60.87f),V(.03f,.14f,.34f),letterLight);
            }
            foreach(float z in new[]{67.2f,69.97f,73.45f,76.7f,79.18f})
                for(int i=-2;i<=2;i++) Lamp(V(i*5.22f,3.17f,z),false);
        }

        static void BlockFlight(float x,float y,float z,float w)
        {
            foreach(int s in Both)
            {
                Box("Стойка завала",V(x,y+.74f,z+s*w*.41f),V(.16f,1.92f,.16f),walnut);
                Beam("Заколоченный спуск",V(x+s*.06f,y+.1f,z-s*w*.47f),
                    V(x+s*.06f,y+1.51f,z+s*w*.47f),.16f,oakPanel,true);
            }
            Box("Перекрытый спуск",V(x,y+.89f,z),V(.175f,.24f,w),emergency);
        }
    }
}
