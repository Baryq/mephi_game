using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void CampusGrounds()
        {
            // Courtyard service drives line up with the underpasses in photos 97 and 22.
            Box("Кампус",V(0,-.205f,25),V(340,.17f,247),grass);
            Box("Аллея",V(0,-.09f,19),V(163,.12f,6),asphalt);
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
                Box("Подход к корпусу",V(s*80,-.065f,69),V(16,.12f,4),stone);
                Box("Подход к корпусу",V(s*72,-.064f,6),V(32,.12f,4),stone);
                Box("Тротуар",V(s*69,-.067f,85),V(6,.12f,11),paving);
                Box("Аллея у Г",V(s*44,-.088f,84),V(60,.12f,6),asphalt);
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
                    Lamp(V(s*80,3.03f,z),false);
                    Lamp(V(s*86.5f,3.08f,z),false);
                }
                Lamp(V(s*86.45f,3.05f,6),false);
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
                    Lamp(V(s*73,4.7f,z),false);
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
            for(int i=-2;i<=2;i++) Lamp(V(i*4,3.6f,145),false);
        }

        static void MainLandmarks()
        {
            // Reception, two silver terminals, the green terminal and clock are visible
            // together at 03:47 in the long recording and in stills 73–75.
            foreach(int s in Both)
            {
                int count=s>0?2:1;
                for(int i=0;i<count;i++)
                {
                    float x=s*(3.74f+i*1.12f);
                    Material body=s<0?leaf:i==0?silver:copper;
                    Box("Терминал",V(x,1.43f,71.16f),V(.91f,1.98f,.7f),body);
                    Detail(V(x,1.88f,71.54f),V(.73f,.65f,.07f),metal);
                    Detail(V(x,1.88f,71.59f),V(.65f,.52f,.03f),litGlass);
                    Detail(V(x,1.36f,71.65f),V(.69f,.095f,.27f),slate);
                    Detail(V(x,1.11f,71.54f),V(.35f,.07f,.03f),metal);
                    FrontText("МИФИ",V(x,2.31f,71.53f),.095f);
                }
                Plant(V(s*8.46f,.44f,72.22f));
            }
            Detail(V(0,2.96f,75.2f),V(1.54f,.43f,.15f),chairMat);
            FrontText("14:22",V(0,2.96f,75.29f),.28f,new Color(1,.17f,.08f));
            Box("Стойка информации",V(9.92f,.97f,80),V(1.28f,1.06f,4.7f),hallStone);
            Detail(V(9.92f,1.535f,80),V(1.42f,.09f,4.86f),walnut);
            Detail(V(9.96f,1.83f,80),V(.11f,.48f,.78f),chairMat);
            Sign("НИЯУ МИФИ",V(9.24f,1.13f,80),.25f,Yaw(90),new Color(.14f,.18f,.24f));
            for(int i=0;i<2;i++)
            {
                float z=77.8f+i*4.8f;
                Detail(V(-10.65f,1.03f,z),V(.7f,1.17f,1.36f),walnut);
                Detail(V(-10.65f,1.88f,z),V(.69f,.53f,1.34f),EntranceGlass);
                Detail(V(-10.65f,2.16f,z),V(.72f,.06f,1.4f),bronze);
                for(int j=0;j<3;j++) Detail(V(-10.65f,1.67f,z-.4f+j*.4f),V(.38f,.085f,.27f),paper);
            }
            for(int f=1;f<=3;f++)
            foreach(int s in Both)
            {
                float y=f*H;
                Plant(V(s*8.75f,y,76.8f));
                Bench(V(s*11.87f,y,80.8f),-s*90);
                Header(V(s*14.15f,y,69),s*90,s<0?"ПЕРЕХОД В А":"ПЕРЕХОД В Б");
            }
        }
    }
}
