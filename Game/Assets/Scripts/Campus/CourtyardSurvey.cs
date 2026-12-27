using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // 5–9 and 31–34. The steel exit opens outwards, leaving the inside
        // landing clear to turn around the end of the flight.
        static void EscapeDoor(float depth)
        {
            foreach(int s in Both)
            {
                Box("Простенок выхода",V(s*1.12f,1.3f,depth),V(.76f,2.6f,.2f),buffBrick);
                Detail(V(s*.77f,1.13f,depth+.07f),V(.07f,2.26f,.16f),gold);
                Detail(V(s*1.12f,.38f,depth+.105f),V(.74f,.76f,.038f),limestone);
            }
            Box("Притолока выхода",V(0,2.41f,depth),V(1.48f,.38f,.2f),buffBrick);
            var p=frame.MultiplyPoint3x4(V(0,0,depth));
            var door=HingedDoor.Create(root,p,frame.rotation,1.47f,2.21f,.1f,slate,metal,
                "entry-"+p.x+"-"+p.z,false,false);
            var hinge=door.GetComponentInChildren<DoorLeaf>().transform;
            // Keep the enamel plate and the seam on the moving metal leaf.
            Box("Табличка",V(.19f,1.63f,depth+.045f),V(.42f,.23f,.018f),red,false).transform.SetParent(hinge,true);
            Box("Шов",V(-.27f,1.1f,depth+.034f),V(.018f,2.2f,.012f),chairMat,false).transform.SetParent(hinge,true);
            WorldSign.Create("НЕ КУРИТЬ!",frame.MultiplyPoint3x4(V(.19f,1.665f,depth+.063f)),
                frame.rotation*Yaw(180),.046f,Color.white,hinge);
            WorldSign.Create("NO SMOKING",frame.MultiplyPoint3x4(V(.19f,1.58f,depth+.063f)),
                frame.rotation*Yaw(180),.036f,Color.white,hinge);
            Detail(V(0,.018f,depth-.83f),V(1.46f,.032f,1.48f),chairMat);
            Detail(V(0,2.45f,depth-.12f),V(.72f,.22f,.04f),emergency);
            Sign("ВЫХОД",V(0,2.45f,depth-.15f),.12f,Yaw(0),Color.white);
            Detail(V(0,2.62f,depth+.21f),V(.18f,.18f,.31f),metal);
            Orb(V(0,2.53f,depth+.33f),V(.21f,.24f,.21f),letterLight);
            Detail(V(-1.06f,1.43f,depth+.14f),V(.23f,.27f,.045f),gold);
            Detail(V(-1.06f,1.45f,depth+.17f),V(.17f,.04f,.035f),metal);
            Detail(V(0,.006f,depth+.86f),V(2.15f,.03f,1.72f),stone);
        }

        static void RearExit(int s)
        {
            var old=frame;
            // The door is at the foot of the short forward descent. Its outer
            // landing and steps sit below the corner of the upper return aisle.
            frame=Matrix4x4.TRS(V(s*CampusLayout.FlightEdge,CampusLayout.LowerLevel,CampusLayout.YardDoorZ),Yaw(s*90),Vector3.one);
            foreach(int k in Both)
                Box("Откос выхода",V(k*.79f,1.93f,0),V(.32f,3.86f,.18f),buffBrick);
            Box("Фрамуга выхода",V(0,3.02f,0),V(1.26f,1.68f,.18f),bronze);
            Detail(V(0,2.48f,.1f),V(1.12f,.47f,.04f),facadeGlass);
            HingedDoor.Create(root,frame.MultiplyPoint3x4(Vector3.zero),frame.rotation,
                1.24f,2.17f,.1f,bronze,metal,"rear-G-"+s,false,false,true);
            Detail(V(0,.015f,-1.08f),V(1.4f,.02f,2),chairMat);
            Detail(V(0,2.44f,-.115f),V(.78f,.22f,.04f),emergency);
            Sign("ВЫХОД",V(0,2.44f,-.14f),.12f,Yaw(0),Color.white);
            Slab(-.95f,.95f,0,1.65f,0,stone);
            for(int i=0;i<4;i++) Slab(-.95f,.95f,1.65f+i*.36f,2.01f+i*.36f,.16f*(i+1),stone);
            foreach(int k in Both)
                Box("Борт крыльца",V(k, .32f,1.55f),V(.1f,.68f,3.1f),stone);
            Box("Кромка проёма",V(-s,.32f,0),V(.16f,.65f,.2f),stone);
            frame=Matrix4x4.identity;
            Box("Стена выхода",V(s*9.1f,1.61f,56),V(2.6f,3.22f,.15f),buffBrick);
            Box("Кромка двора",V(s*9.1f,1.61f,57.95f),V(2.6f,3.22f,.1f),buffBrick);
            Slab(s*12.345f-1.455f,s*12.345f+1.455f,56,58,0,paving);
            Slab(s*10.8f-3,s*10.8f+3,53,55.9f,0,paving);
            Slab(s*12.1f-1.7f,s*12.1f+1.7f,55.9f,56,0,paving);
            Box("Цоколь",V(s*7.8f,-.4f,54.5f),V(.2f,1,3),stone);
            frame=old;
        }

        static void StairDetails(int f,bool green)
        {
            var paint=green?stairGreen:ivoryPaint;
            var rail=green?railGreen:bronze;
            // Keep both flights and the lateral passage behind the open leaf clear.
            Box("Портал лестницы",V(-2.51f,1.7f,0),V(.98f,H,.18f),paint);
            Box("Портал лестницы",V(1.98f,1.7f,0),V(2.04f,H,.18f),paint);
            Box("Перемычка лестницы",V(-.53f,2.88f,0),V(2.98f,1.04f,.18f),paint);
            foreach(int k in Both)
                Detail(V(-.53f+k*1.45f,1.19f,0),V(.083f,2.38f,.22f),bronze);
            Detail(V(-.53f,2.37f,0),V(2.98f,.07f,.22f),bronze);
            Detail(V(-.53f,2.69f,-.117f),V(.78f,.24f,.05f),emergency);
            Sign("ВЫХОД",V(-.53f,2.69f,-.148f),.128f,Yaw(0),Color.white);
            Detail(V(1.34f,1.32f,-.135f),V(.17f,.16f,.06f),gold);
            Detail(V(-2.35f,1.32f,-.135f),V(.145f,.15f,.068f),red);
            if(f==0 || f==1)
            {
                Detail(V(1.97f,1.61f,-.15f),V(.24f,.31f,.04f),red);
                Orb(V(1.97f,.4f,-.32f),V(.255f,.75f,.25f),red);
                Detail(V(1.97f,.8f,-.32f),V(.24f,.088f,.1f),metal);
                Rail(V(1.98f,.79f,-.38f),V(2.13f,.29f,-.48f),.038f,metal);
            }
            if(f<3)
            {
                Radiator(V(-1.8f,1.71f,7.53f),180,1.43f);
                Detail(V(-.84f,3.54f,7.756f),V(3.43f,1.87f,.05f),windowMat);
                for(int j=-1;j<=1;j++) Detail(V(-.84f+j*1.12f,3.54f,7.71f),V(.068f,1.91f,.08f),ice);
                Sill(V(-.84f,2.56f,7.6f),V(3.58f,.08f,.42f),ice);
                Rail(V(-2.73f,1,2.3f),V(-2.73f,2.7f,5.9f),.075f,rail);
                foreach(int s in Both)
                    Rail(V(-.84f,.52f+(s>0?3.4f:0),2.3f),V(-.84f,2.22f,5.9f),.042f,rail);
                float extra=f==2?1.87f:0;
                Detail(V(-2.795f,2.9f+extra/2,5.26f),V(.04f,2.99f+extra,4.87f),windowMat);
                for(int i=0;i<5;i++) Detail(V(-2.75f,2.9f+extra/2,2.86f+i*1.2f),V(.09f,3.04f+extra,.075f),ice);
                Detail(V(-2.742f,2.88f,5.27f),V(.12f,.08f,4.9f),ice);
                Sill(V(-2.68f,1.4f,5.26f),V(.34f,.08f,4.87f),ice);
                float ceiling=f==2?2*H-.18f:1.5f*H-.2f;
                Detail(V(-1.44f,(ceiling+4.43f)/2,6.86f),V(.06f,ceiling-4.43f,.06f),metal);
                Lamp(V(-1.44f,4.43f,6.86f),false);
            }
            if(f==3 && green)
            {
                Detail(V(1.91f,2.77f,-.21f),V(1.9f,.34f,.23f),silver);
                for(int i=0;i<5;i++) Detail(V(1.91f,2.64f+i*.064f,-.34f),V(1.85f,.022f,.038f),slate);
                HingedDoor.Create(root,frame.MultiplyPoint3x4(V(2.04f,0,-.78f)),frame.rotation*Yaw(180),
                    1.43f,2.17f,.63f,wood,metal,"cabinet-G4",true,false);
            }
        }

        // 35 and 37 show opposite faces of the same fenced installation.
        // Both cabinets share the circuit and a single sliding gate.
        static void SurveyGrounds()
        {
            var old=frame;
            signals.Clear();
            Generators.Clear();
            signalRed=Mat(new Color(1,.15f,.04f),true);
            signalGreen=Mat(new Color(.1f,1,.54f),true);
            frame=Matrix4x4.Translate(CampusLayout.PowerYard);
            Box("Площадка генераторов",V(0,-.074f,-1.87f),V(7.05f,.148f,4.23f),stone);
            Box("Электрощитовая",V(0,1.54f,1.89f),V(7,3.25f,3.46f),buffBrick);
            Detail(V(0,3.24f,1.89f),V(7.36f,.18f,3.81f),metal);
            Detail(V(-3.53f,1.15f,1.52f),V(.08f,2.3f,1.16f),bronze);
            foreach(int s in Both)
            {
                float x=s*1.8f;
                Detail(V(x,2.57f,.107f),V(1.28f,.42f,.11f),chairMat);
                for(int i=0;i<4;i++) Detail(V(x,2.42f+i*.088f,.036f),V(1.28f,.028f,.055f),silver);
                string id="Б-"+(Generators.Count+1);
                var machine=Action("Генератор "+id,V(x,1,-1.55f),V(1.52f,2,1.42f),silver,"power",id);
                Generators.Add(machine.GetComponent<WorldAction>());
                var lamp=Box("Автоматика Б",V(x,1.82f,-2.39f),V(.23f,.096f,.052f),signalRed,false);
                lamp.transform.SetParent(machine.transform,true);
                signals.Add(lamp.GetComponent<Renderer>());
                Sign(id,V(x,1.05f,-2.39f),.13f,Yaw(0),slate.color);
                Detail(V(x,1.04f,-2.31f),V(1.41f,1.9f,.08f),ice);
                Detail(V(x,2.11f,-1.55f),V(1.7f,.13f,1.65f),metal);
                Detail(V(x,1.42f,-2.37f),V(.33f,.33f,.038f),gold,Quaternion.Euler(0,0,45));
                Sign("!",V(x,1.42f,-2.398f),.26f,Yaw(0),chairMat.color);
                for(int i=0;i<6;i++) Detail(V(x,.29f+i*.08f,-2.37f),V(.85f,.037f,.04f),metal);
                Box("Ограждение щитовой",V(s*3.44f,1.18f,-1.85f),V(.13f,2.6f,4.1f),bronze);
            }
            BuildFence();
            frame=StreetFrame;
            foreach(int s in Both)
            {
                Detail(V(s*44,.4f-CampusLayout.Street,80.14f),V(46,.8f,.055f),limestone);
                LandscapeTree(V(s*72.4f,-.09f,83.5f),823+s,true);
                for(int j=0;j<4;j++)
                {
                    float z=24+j*10;
                    Rail(V(s*73,4.73f,z),V(s*74,5.22f,z),.096f,metal);
                    Detail(V(s*74.23f,5.2f,z),V(.65f,.14f,.26f),letterLight);
                    Rail(V(s*73,4.65f,z),V(s*73,4.65f,z+10),.027f,trim);
                }
            }
            // Low masonry kiosk and the snow-covered beds either side of the main approach.
            foreach(int s in Both)
            {
                Box("Кирпичная тумба",V(s*61,.8f,86.9f),V(2.7f,1.68f,1.25f),buffBrick);
                Detail(V(s*61,1.72f,86.9f),V(3,.19f,1.59f),bronze);
                Detail(V(s*61,1.29f,87.55f),V(2.62f,.55f,.08f),slate);
                for(int i=0;i<5;i++)
                {
                    float x=s*(23+i*10);
                    Detail(V(x,.014f,88.86f),V(9.96f,.044f,3.5f),ice);
                    Orb(V(x+2,.28f,88.81f),V(1.3f,.76f,1.24f),needles);
                }
            }
            frame=old;
        }
    }
}
