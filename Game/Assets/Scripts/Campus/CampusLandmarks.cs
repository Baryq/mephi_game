using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void CampusGrounds()
        {
            // Courtyard service drives line up with the underpasses in photos 97 and 22.
            // Leave a real cut in the ground for the lower flights and the undercroft.
            // Cut out both halls and the descending end of each glass link.
            void Lawn(float left,float right,float from,float to)
                => Box("Кампус",V((left+right)/2,-.205f,(from+to)/2),V(right-left,.17f,to-from),grass);
            Lawn(-170,170,-98.5f,21.6f);
            // Recesses for the four low thresholds beyond the auditoriums.
            Lawn(-31,31,21.6f,24);
            foreach(int s in Both)
            {
                Lawn(s*109.5f-60.5f,s*109.5f+60.5f,21.6f,24);
                Lawn(s*40-7.08f,s*40+7.08f,21.6f,24);
            }
            Lawn(-31,31,24,42);
            Lawn(-38.5f,38.5f,42,45);
            Lawn(-170,170,45,53);
            foreach(int s in Both)
            {
                Lawn(s*109.5f-60.5f,s*109.5f+60.5f,24,42);
                Lawn(s*105.75f-64.25f,s*105.75f+64.25f,42,45);
            }
            Box("Кампус",V(0,-.205f,117.75f),V(340,.17f,61.5f),grass);
            foreach(int s in Both)
            {
                Lawn(s*91.9f-78.1f,s*91.9f+78.1f,53,70.5f);
                Lawn(s*39.9f-26.1f,s*39.9f+26.1f,70.5f,87);
                Lawn(s*121-49,s*121+49,70.5f,87);
                Lawn(s*69-3,s*69+3,83,87);
            }
            Box("Аллея",V(0,-.09f,18.8f),V(163,.12f,5.6f),asphalt);
            Box("Вход в 50",V(0,-.08f,16),V(6,.12f,4),paving);
            for(int i=0;i<17;i++)
            {
                LandscapeTree(V(-127+i*15,-.11f,-58-Mathf.Cos(i*2)*4),300+i,true);
                LandscapeTree(V(-118+i*15,-.11f,-68),340+i,i%3!=1);
            }
            foreach(int s in Both)
            {
                Box("Дорога под переходом",V(s*80,-.08f,42),V(14,.14f,141),asphalt);
                Box("Тротуар",V(s*65,-.093f,104),V(45,.14f,9),paving);
                Box("Подход к корпусу",V(s*80,-.065f,63),V(16,.12f,4),stone);
                Box("Подход к корпусу",V(s*68,-.064f,6),V(24,.12f,4),stone);
                Box("Подход к торцу",V(s*84,-.064f,CampusLayout.EndDoorZ),V(8,.12f,4),stone);
                Box("Тротуар",V(s*69,-.067f,86.75f),V(6,.12f,7.5f),paving);
                Box("Аллея у Г",V(s*40,-.088f,84),V(52,.12f,6),asphalt);
                for(int i=0;i<6;i++)
                {
                    LandscapeTree(V(s*(63+2*(i%2)),0,-37+i*6),380+i+s,true);
                    LandscapeTree(V(s*85,-.10f,-41+i*5),400+i+s,true);
                }
                for(int i=0;i<4;i++)
                {
                    float z=26+i*10;
                    Box("Бордюр",V(s*72.8f,.035f,z),V(.19f,.17f,9.96f),limestone);
                    Box("Бордюр",V(s*86.93f,.035f,z),V(.19f,.17f,9.96f),limestone);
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
                for(int i=0;i<9;i++) LandscapeTree(V(s*117,-.12f,6+i*11),220+i,true);
            }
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
