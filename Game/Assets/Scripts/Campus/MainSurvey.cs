using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // 51–52. Wood panelling and shallow glazed cabinets, facing local -Z.
        static void PanelDisplay(float x,float z,float width,bool papers)
        {
            Detail(V(x,1.58f,z-.132f),V(width,3.16f,.064f),walnut);
            int panels=Mathf.CeilToInt(width/.83f);
            for(int j=0;j<panels;j++)
                Detail(V(x-width/2+j*width/panels,1.58f,z-.17f),V(.018f,3.15f,.015f),oakPanel);
            Detail(V(x,.12f,z-.18f),V(width,.23f,.04f),bronze);
            if(!papers || width<1.6f) return;
            Detail(V(x,1.59f,z-.205f),V(width-.33f,1.19f,.095f),silver);
            Detail(V(x,1.59f,z-.263f),V(width-.4f,1.11f,.028f),paper);
            int sheets=Mathf.FloorToInt((width-.55f)/.46f);
            for(int i=0;i<sheets;i++)
            {
                float u=x+(i-(sheets-1)*.5f)*.46f;
                Detail(V(u,1.55f,z-.29f),V(.35f,.56f,.014f),ivoryPaint);
                for(int line=0;line<7;line++)
                    Detail(V(u,1.72f-line*.043f,z-.301f),V(line%3==0?.17f:.28f,.01f,.009f),silver);
            }
            Detail(V(x,1.59f,z-.312f),V(width-.39f,1.1f,.01f),EntranceGlass);
        }

        static void MainPassage(int s,int f)
        {
            float y=f*H;
            if(f==0)
            {
                FrameOpening(V(s*15.3f,0,69),90*s,2.7f,ivoryPaint);
                // The side window and the radiator sit opposite the emergency stairs.
                Detail(V(s*71.86f,1.83f,69),V(.1f,1.98f,2.53f),porcelain);
                Detail(V(s*71.79f,1.84f,69),V(.05f,1.8f,2.35f),windowMat);
                Detail(V(s*71.74f,1.53f,69),V(.06f,.068f,2.36f),ice);
                Sill(V(s*71.62f,.89f,69),V(.56f,.08f,2.57f),ice);
                Radiator(V(s*71.63f,0,69),-90*s,1.23f);
            }
            if(f==1 || f==2)
            {
                FrameOpening(V(s*CampusLayout.CoreEdge,y,69),90*s,2.54f,walnut);
                if(f==1 && s>0)
                {
                    Box("Тумба",V(58,y+.49f,70.11f),V(1.47f,.96f,.52f),ice);
                    for(int i=-1;i<=1;i++)
                    {
                        Detail(V(58+i*.47f,y+.51f,69.83f),V(.43f,.86f,.04f),ivoryPaint);
                        Detail(V(58+i*.47f,y+.76f,69.79f),V(.14f,.034f,.05f),metal);
                    }
                }
            }
            if(f==3)
            {
                // Top of the gallery above the roof of the offices below.
                Detail(V(s*39.9f,y+.19f,58.07f),V(52.2f,.38f,.16f),buffBrick);
                Detail(V(s*39.9f,y+.41f,58.07f),V(52.2f,.06f,.24f),silver);
            }
        }

        static void VendingMachine(Vector3 p,Material body)
        {
            Box("Автомат",p+V(0,1.05f,0),V(1.07f,2.1f,.83f),body);
            Detail(p+V(0,1.25f,-.43f),V(.89f,1.32f,.048f),chairMat);
            for(int j=0;j<5;j++)
            {
                Detail(p+V(0,.7f+j*.24f,-.46f),V(.86f,.022f,.07f),glow);
                for(int k=-2;k<=2;k++)
                    Detail(p+V(k*.161f,.81f+j*.24f,-.46f),V(.107f,.17f,.065f),(k+j)%2==0?blue:red);
            }
            Detail(p+V(0,.33f,-.43f),V(.69f,.23f,.06f),trim);
        }

        static void HolidayTree(Vector3 p)
        {
            Box("Ёлка",p+V(0,.32f,0),V(.48f,.64f,.48f),walnut);
            for(int i=0;i<10;i++)
            {
                float radius=.81f-i*.074f;
                for(int j=0;j<9;j++)
                {
                    float a=2*Mathf.PI*j/9+i*.5f;
                    Vector3 branch=V(Mathf.Sin(a),0,Mathf.Cos(a))*radius;
                    Rail(p+V(0,1+i*.205f,0),p+branch+V(0,.55f+i*.205f,0),.21f,needles);
                    if(j%2==0) Orb(p+branch+V(0,.54f+i*.205f,0),V(.13f,.13f,.13f),
                        (j+i)%3==0?letterLight:(j+i)%2==0?blue:glow);
                }
            }
        }
    }
}
