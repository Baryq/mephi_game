using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // Continuous high collision volumes also stop jumps from sills.
        // Visible metal railings only occupy the gaps between buildings.
        static void Perimeter()
        {
            const float edge=CampusLayout.CampusSide, rear=CampusLayout.DiningRear, front=CampusLayout.FrontLimit;
            void Edge(Vector3 center,float angle,float length,bool visible)
            {
                var old=frame;
                frame*=Matrix4x4.TRS(center,Yaw(angle),Vector3.one);
                if(!visible)
                    Box("Граница кампуса",V(0,7,.2f),V(length+1,26,.4f),metal).GetComponent<Renderer>().enabled=false;
                else
                {
                    Detail(V(0,.15f,0),V(length,.6f,.29f),stone);
                    foreach(float y in new[]{.51f,2.12f}) Detail(V(0,y,0),V(length,.074f,.09f),slate);
                    int n=Mathf.CeilToInt(length/2.5f);
                    for(int i=0;i<=n*12;i++)
                    {
                        bool post=i%12==0;
                        float t=post?.114f:.029f;
                        Detail(V(length*(i/(12f*n)-.5f),1.31f,0),V(t,post?1.95f:1.72f,t),post?slate:metal);
                    }
                }
                frame=old;
            }
            // Follow both projecting wings, keeping the courtyard between them empty.
            foreach(int s in Both)
            {
                float back=CampusLayout.RearBoundary(s*41);
                Edge(V(s*(edge+56)/2,0,rear),180,edge-56,false);
                Edge(V(s*41,0,back),180,30,false);
                Edge(V(s*26,0,(rear+back)/2),-90*s,rear-back,false);
                Edge(V(s*56,0,(rear+back)/2),90*s,rear-back,false);
            }
            Edge(V(0,0,rear),180,52,false);
            Edge(V(0,0,rear),180,52,true);
            Edge(V(0,0,front),0,2*edge,false);
            foreach(int s in Both)
            {
                Edge(V(s*edge,0,(front+rear)/2),s*90,front-rear,false);
                Edge(V(s*edge,0,rear/2),s*90,-rear,true);
                Edge(V(s*edge,0,(front+94)/2),s*90,front-94,true);
                Edge(V(s*(edge+56)/2,0,rear),180,edge-56,true);
                Edge(V(s*(edge+43.5f)/2,0,front),0,edge-43.5f,true);
            }
        }

        static void CampusGrounds()
        {
            // Courtyard service drives line up with the underpasses in photos 97 and 22.
            // Continuous soil below all exterior surfaces. Only the basement stairs
            // descend below grade. Keep their footprint clear.
            void Lawn(float left,float right,float from,float to)
            {
                Box("Кампус",V((left+right)/2,-.32f,(from+to)/2),V(right-left,.4f,to-from),grass);
            }
            const float edge=CampusLayout.CampusSide;
            Lawn(26,56,CampusLayout.CanteenBoundary,CampusLayout.DiningRear);
            Lawn(-56,-26,CampusLayout.OfficeBoundary,CampusLayout.DiningRear);
            Lawn(-edge,edge,CampusLayout.DiningRear,56);
            Lawn(-edge,-7.8f,56,67.5f);
            Lawn(7.8f,edge,56,67.5f);
            Lawn(-edge,edge,67.5f,CampusLayout.FrontLimit);
            // Keep the central crossing clear of the library and the vehicle gate at 50.
            Box("Заезд к воротам",V(0,-.093f,16.11f),V(8.4f,.12f,6.22f),asphalt);
            Box("Проход у библиотеки",V(0,-.09f,20.05f),V(20,.12f,1.7f),asphalt);
            foreach(int s in Both)
            {
                Box("Аллея",V(s*45.75f,-.09f,18.85f),V(71.5f,.12f,6.6f),asphalt);
                Box("Подход к 50",V(s*6.4f,-.09f,17.35f),V(7.2f,.12f,3.7f),asphalt);
            }
            Perimeter();
            foreach(int s in Both)
            {
                Box("Дорога под переходом",V(s*80,-.08f,48),V(14,.14f,128),asphalt);
                Box("Тротуар",V(s*65,-.093f,104),V(45,.14f,9),paving);
                Box("Подход к корпусу",V(s*80,-.065f,CampusLayout.JunctionDoorZ(s)),V(16,.12f,4),stone);
                Box("Подход к корпусу",V(s*68,-.064f,CampusLayout.DiningDoorZ),V(24,.12f,4),stone);
                Box("Подход к торцу",V(s*84,-.064f,CampusLayout.EndDoorZ),V(8,.12f,4),stone);
                Box("Тротуар",V(s*69,-.067f,86.75f),V(6,.12f,7.5f),paving);
                Box("Аллея у Г",V(s*40,-.088f,84),V(52,.12f,6),asphalt);
                for(int i=0;i<3;i++)
                {
                    LandscapeTree(V(s*(63+2*(i%2)),0,-12+i*4),380+i+s,true);
                    LandscapeTree(V(s*85,-.10f,-12+i*4),400+i+s,true);
                }
                for(int i=0;i<4;i++)
                {
                    float start=21.02f+i*10;
                    float end=Mathf.Min(start+9.96f,CampusLayout.JunctionDoorZ(s)-2);
                    foreach(float x in new[]{72.8f,86.93f})
                        Box("Бордюр",V(s*x,.035f,(start+end)/2),V(.19f,.17f,end-start),limestone);
                }
                foreach(float z in new[]{63.5f,68.7f})
                {
                    Lamp(V(s*80,3.17f-Street,z),false);
                    Lamp(V(s*86.5f,3.17f-Street,z),false);
                }
                Lamp(V(s*86.45f,3.17f-Street,6),false);
                for(int i=0;i<8;i++)
                {
                    LandscapeTree(V(s*(66+i%2*4),-.10f,25+i*4.22f),42+i*7+s,i%3!=0);
                    LandscapeTree(V(s*(13+i%2*5),-.11f,27+i*3.92f),115+i*3+s,true);
                }
                for(int i=0;i<6;i++) LandscapeTree(V(s*(16+i*10),-.11f,89),80+i,i%2==0);
                for(int i=0;i<5;i++)
                {
                    float z=12+i*20;
                    Detail(V(s*73,2.4f,z),V(.11f,4.8f,.11f),metal);
                    Detail(V(s*73,4.84f,z),V(.5f,.14f,.5f),glow);
                    Lamp(V(s*73,4.72f,z),false);
                    Bench(V(s*72,0,z+2),90*s);
                }
            }
            frame*=Matrix4x4.Translate(V(0,0,CampusLayout.GateZ-147));
            // Low checkpoint building seen from the square. Leave the key gate clear.
            foreach(int s in Both)
            {
                float x=s*25;
                Box("КПП",V(x,1.9f,149),V(37,3.8f,6),buffBrick);
                for(int j=0;j<10;j++)
                {
                    float xx=x-16+j*3.56f;
                    Detail(V(xx,1.85f,145.88f),V(3.49f,1.85f,.15f),facadeGlass);
                    Detail(V(xx,1.85f,145.78f),V(.05f,1.86f,.05f),silver);
                }
                Box("Стойка КПП",V(s*6.2f,1.9f,145.1f),V(.36f,3.8f,.42f),limestone);
            }
            Box("Козырёк КПП",V(0,4,148.2f),V(88,.44f,9.3f),limestone);
            Sign("НИЯУ МИФИ",V(0,3.99f,143.5f),.34f,Quaternion.identity);
            for(int i=-2;i<=2;i++) Lamp(V(i*4,3.73f,145),false);
        }

    }
}
