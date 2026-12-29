using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void SurveyLobby()
        {
            var old=frame;
            frame=Matrix4x4.identity;
            // The columns frame the view from the doors, leaving the full corridor clear.
            foreach(float z in new[]{74.8f,71.35f})
            {
                Detail(V(0,3.10f,z),V(27.5f,.24f,.56f),hallPlaster);
                foreach(float x in new[]{-8.94f,-2.8f,2.8f,8.94f})
                {
                    Box("Колонна вестибюля",V(x,1.51f,z),V(.72f,3.02f,.72f),hallStone);
                    Detail(V(x,.09f,z),V(.82f,.18f,.82f),galleryStone);
                    Detail(V(x,2.93f,z),V(.84f,.13f,.84f),ivoryPaint);
                    Detail(V(x,.43f,z),V(.74f,.7f,.74f),navy);
                    Detail(V(x,.81f,z),V(.748f,.035f,.748f),gold);
                    foreach(int edge in Both)
                    {
                        ColumnWrap(V(x,0,z),edge*90);
                        ColumnWrap(V(x,0,z),edge==1?0:180);
                    }
                }
            }
            float rise=CampusLayout.FirstTurn(0)/CampusLayout.MainSteps;
            for(int i=0;i<CampusLayout.MainSteps;i++)
            {
                float z=CampusLayout.MainStart(0)-i*CampusLayout.MainTread(0),y=(i+.5f)*rise;
                Detail(V(0,y,z+.006f),V(3.96f,rise-.008f,.009f),navy);
                foreach(int s in Both)
                    Detail(V(s*(1.82f-.066f*i),y,z+.015f),V(.047f,rise-.009f,.01f),s>0?blue:red,Quaternion.Euler(0,0,s*21));
                if(i==1 || i==4 || i==7)
                    FrontText(i==7?"ДОРОГУ":i==4?"ОСИЛИТ":"ИДУЩИЙ",V(0,y,z+.021f),.108f,Color.white);
            }
            Detail(V(0,3.04f,62.72f),V(10.84f,.38f,.46f),hallPlaster);
            Detail(V(0,2.75f,62.86f),V(1.69f,.38f,.16f),chairMat);
            FrontText("14:22",V(0,2.75f,62.95f),.29f,new Color(1,.15f,.08f));
            foreach(int s in Both)
            {
                Cloakroom(s);
                for(int f=0;f<4;f++)
                {
                    float y=f*H,x=s*3.75f;
                    float end=CampusLayout.MainStart(f);
                    Box("Шахта лифта",V(x,y+1.7f,(58.6f+end)/2),V(3.3f,H,end-58.6f),hallPlaster);
                    Detail(V(x,y+1.12f,end+.04f),V(2.22f,2.24f,.08f),slate);
                    foreach(int k in Both)
                        Detail(V(x+k*.455f,y+1.07f,end+.11f),V(.895f,2.14f,.07f),silver);
                    Detail(V(x,y+2.42f,end+.08f),V(.45f,.24f,.06f),chairMat);
                    FrontText((f+1).ToString(),V(x,y+2.42f,end+.12f),.14f,letterLight.color);
                    Detail(V(x+s*1.23f,y+1.15f,end+.03f),V(.145f,.31f,.09f),metal);
                    Detail(V(x+s*1.23f,y+1.16f,end+.09f),V(.057f,.057f,.037f),letterLight);
                }
                Plant(V(s*9.67f,0,74.64f));
                Bench(V(s*11.35f,0,71.01f),180);
            }
            var hallFrame=frame;
            frame*=Matrix4x4.TRS(V(-7.23f,0,65.19f),Yaw(90),Vector3.one);
            ATM(-1.22f,silver,red);
            ATM(0,slate,copper);
            ATM(1.22f,railGreen,ice);
            frame=hallFrame;
            HolidayTree(V(-4.65f,H,66.39f));
            frame=old;
        }

        // White science graphics on all four faces of the blue plinth columns (23–24 Г).
        static void ColumnWrap(Vector3 p,int angle)
        {
            var save=frame;
            frame*=Matrix4x4.TRS(p,Yaw(angle),Vector3.one);
            Detail(V(0,1.9f,.367f),V(.733f,2.02f,.017f),ice);
            FrontText("НИЯУ МИФИ",V(0,2.72f,.384f),.081f,blue.color);
            Detail(V(0,2.62f,.378f),V(.54f,.013f,.003f),blue);
            for(int i=0;i<3;i++)
            {
                float a=i*Mathf.PI/3;
                Vector3 Point(float t)
                {
                    float x=.31f*Mathf.Cos(t),y=.101f*Mathf.Sin(t);
                    return V(x*Mathf.Cos(a)-y*Mathf.Sin(a),1.96f+x*Mathf.Sin(a)+y*Mathf.Cos(a),.383f);
                }
                for(int j=0;j<20;j++)
                    Rail(Point(j*Mathf.PI/10),Point((j+1)*Mathf.PI/10),.011f,i==0?copper:blue);
                Detail(Point(.7f+i*2),V(.053f,.053f,.016f),gold);
            }
            Detail(V(0,1.96f,.39f),V(.108f,.108f,.012f),navy,Quaternion.Euler(0,0,45));
            for(int j=0;j<6;j++)
                Detail(V(-.25f+j*.1f,1.18f+.13f*Mathf.Cos(j),.382f),V(.09f,.09f,.009f),
                    j%3==1?copper:blue,Quaternion.Euler(0,0,45));
            frame=save;
        }

        static void ATM(float x,Material body,Material accent)
        {
            Vector3 p=V(x,0,0);
            Box("Банкомат",p+V(0,.94f,0),V(1.04f,1.88f,.83f),body);
            Detail(p+V(0,.46f,.43f),V(.91f,.82f,.04f),accent);
            Detail(p+V(0,1.3f,.44f),V(.78f,.64f,.08f),chairMat);
            Detail(p+V(0,1.3f,.49f),V(.58f,.43f,.03f),steelBlue);
            Detail(p+V(0,.93f,.52f),V(.89f,.08f,.29f),metal);
            Detail(p+V(0,.63f,.47f),V(.45f,.064f,.07f),trim);
            for(int k=0;k<4;k++) Detail(p+V(-.34f,1.14f+k*.099f,.49f),V(.048f,.037f,.04f),ice);
            FrontText("БАНКОМАТ",p+V(0,1.75f,.43f),.083f,Color.white);
        }

        static void NewYearDisplay(float x)
        {
            var sky=Mat(new Color(.105f,.34f,.78f),true);
            Detail(V(x,1.9f,.09f),V(3.54f,2.01f,.14f),chairMat);
            Detail(V(x,1.9f,.168f),V(3.45f,1.92f,.025f),sky);
            FrontText("С НОВЫМ ГОДОМ",V(x,2.53f,.19f),.136f,Color.white);
            FrontText("2027",V(x,1.91f,.19f),.71f,Color.white);
            FrontText("НИЯУ МИФИ",V(x,1.23f,.19f),.115f,Color.white);
            foreach(int s in Both)
            for(int i=0;i<3;i++)
            {
                var point=V(x+s*(i==1?1.39f:1.13f),1.32f+.57f*i,.19f);
                for(int j=0;j<3;j++)
                    Detail(point,V(.018f,i==1?.36f:.2f,.008f),glow,Quaternion.Euler(0,0,60*j+15));
                Orb(point,V(.066f,.066f,.032f),gold);
            }
        }

        static void Cloakroom(int s)
        {
            var old=frame;
            frame=Matrix4x4.Translate(V(s*10.8f,0,67.5f));
            float c=-s*.65f;
            // Keep the 1.3 m staff passage clear all the way to the escape window.
            Box("Обшивка гардероба",V(c,1.61f,-.1f),V(4.7f,3.22f,.2f),walnut);
            Box("Фрамуга гардероба",V(s*2.35f,2.77f,-.1f),V(1.3f,.9f,.2f),walnut);
            for(int j=-3;j<=3;j++)
                Detail(V(c+j*.668f,1.6f,.008f),V(.651f,3.2f,.021f),oakPanel);
            foreach(float h in new[]{.12f,.79f,2.35f,3.12f})
                Detail(V(c,h,.036f),V(4.7f,h==.12f?.23f:.052f,.05f),walnut);
            foreach(float x in new[]{1.72f,2.92f})
                Detail(V(s*x,1.16f,0),V(.085f,2.32f,.22f),walnut);
            Detail(V(s*2.32f,2.32f,0),V(1.3f,.085f,.22f),walnut);
            Detail(V(s*2.32f,2.62f,.046f),V(1.21f,.31f,.066f),walnut);
            FrontText("ГАРДЕРОБ",V(s*2.32f,2.62f,.089f),.122f,Color.white);
            Box("Открытая дверь гардероба",V(s*2.83f,1.14f,-.59f),V(.08f,2.28f,1.17f),walnut);
            foreach(float h in new[]{.52f,1.64f})
                Detail(V(s*2.78f,h,-.59f),V(.03f,.89f,.96f),oakPanel);
            Detail(V(s*2.71f,1.03f,-.99f),V(.15f,.045f,.19f),silver);
            if(s>0)
            {
                frame=Matrix4x4.TRS(V(7.7f,0,65.44f),Yaw(-90),Vector3.one);
                Detail(V(0,1.61f,0),V(4.12f,3.22f,.07f),walnut);
                for(int i=-3;i<=3;i++)
                    Detail(V(i*.584f,1.61f,.041f),V(.57f,3.21f,.02f),oakPanel);
                NewYearDisplay(0);
            }
            else
            {
                foreach(int j in Both)
                {
                    float x=c+j*.99f;
                    Detail(V(x,1.64f,.051f),V(1.79f,1.25f,.065f),walnut);
                    Detail(V(x,1.64f,.09f),V(1.66f,1.12f,.025f),rosewood);
                    for(int i=-1;i<=1;i++)
                    {
                        Detail(V(x+i*.51f,1.64f,.111f),V(.44f,.72f,.022f),paper);
                        for(int k=0;k<6;k++)
                            Detail(V(x+i*.51f,1.82f-.066f*k,.126f),V(.32f,.022f,.009f),k==0?blue:slate);
                    }
                }
            }
            for(int row=0;row<4;row++)
            {
                float z=-1.52f-row*1.73f;
                Box("Вешалка",V(c,1.98f,z),V(4.16f,.055f,.055f),silver);
                foreach(int k in Both) Box("Стойка вешалки",V(c+k*2.05f,.99f,z),V(.055f,1.98f,.055f),bronze);
                for(int j=0;j<18;j++)
                {
                    float x=c+(j-8.5f)*.219f;
                    Detail(V(x,1.81f,z),V(.028f,.35f,.036f),bronze);
                    foreach(int k in Both) Rail(V(x,1.72f,z),V(x,1.56f,z+k*.25f),.023f,oakPanel);
                    if((j+row)%4!=0) Detail(V(x,1.04f,z),V(.19f,1.14f,.55f),j%3==0?slate:j%2==0?navy:trim);
                }
            }
            frame=old;
        }
    }
}
