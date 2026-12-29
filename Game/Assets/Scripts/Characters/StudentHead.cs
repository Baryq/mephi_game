using UnityEngine;

namespace LastLecture
{
    internal sealed partial class StudentLook
    {
        void Head()
        {
            float cx=Pick(262,265,259,267,259),cy=Pick(181,204,208,176,178);
            float span=Pick(155,146,139,160,163), width=Pick(52,54,46,49,49);
            float unit=(chin-eye)/span;
            float nose=Pick(39,56,52,54,63),mouth=Pick(83,91,92,95,102);
            var path=new[]{new Section(-145,0,0),new Section(-118,76,88),new Section(-80,96,109),
                new Section(-35,100,119),new Section(-14,99,118),new Section(0,98,116),
                new Section(25,99,118),new Section(51,97,116),new Section(86,92,107,0,8),
                new Section(106,86,94,0,17),new Section(124,76,79,0,29),
                new Section(142,49,52,0,54),new Section(151,27,34,0,67),new Section(155,0,0,0,81)};
            faceStart=vertices.Count;
            Rings(78,56,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                var q=At(path,t);
                float y=q.y*span/155, x=s*q.r, ax=Mathf.Abs(x);
                float z=q.z+c*q.d;
                if(!rear)
                {
                    z+=c*s*s*38;
                    z+=Bell(y-100,38)*Bell(x,30)*5;
                    z+=Bell(x,13)*Bell(y-nose*.61f,39)*20+Bell(x,16)*Bell(y-nose,14)*14;
                    z+=Bell(ax-16,9)*Bell(y-nose,9)*12;
                    z+=Bell(ax-43,27)*(Bell(y+20,11)*6-Bell(y,12)*7+Bell(y-39,25)*6);
                    z+=Bell(x,34)*(Bell(y-mouth,13)*8+Bell(y-span+20,16)*6);
                }
                p=new Vector3(x*width/100,eye+y*unit,17+z*.51f);
                float u=x*Pick(1,.97f,.88f,1.04f,1.02f);
                float limit=Pick(92,88,81,92,94)-Ease(46,111,y)*19;
                u=Mathf.Clamp(u,-limit,limit);
                float v=y;
                if(rear)
                {
                    u=Pick(76,75,67,81,79)*s;
                    v=78+12*c;
                }
                tex=new Vector2((id%3*512+cx-u)/1536,1-(id/3*512+cy+v)/1024);
                w=Joint(1);
            },1);
            faceEnd=vertices.Count;
            for(int sign=-1;sign<=1;sign+=2)
            {
                if(id==2 || id==3)
                {
                    Rings(8,6,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                        float reach=width*(.91f+.19f*Ease(0,.52f,t));
                        p=new Vector3(sign*reach+s*1.1f,eye-2-3*t+c*1.1f,59-49*t);
                        tex=Sheet(id==2?249:66,id==2?337:589);
                        w=Joint(1);
                    });
                }
                float earX=Pick(1100,1094,1057,1076,1084);
                Rings(14,12,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                    float f=Mathf.Sin(t*Mathf.PI);
                    p=new Vector3(sign*(width-1+f*2)+s*8*f,eye-5+39*t,12+c*12*f-5*t);
                    tex=Sheet(earX-c*8*f,Pick(110,110,105,90,96)+31*t);
                    w=Joint(1);
                });
            }
            Hair();
        }
        void Hair()
        {
            float crown=Pick(24,14,16,19,19);
            float radius=Pick(56,65,58,59,55);
            float center=Pick(262,265,259,267,259);
            float frontLine=Pick(63,77,73,65,41), nape=Pick(160,162,165,146,145);
            hairStart=vertices.Count;
            Rings(38,64,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                float a=Mathf.Abs(s);
                float bang=Pick(5,13,9,0,5);
                float lockWave=Mathf.Sin(11*s+3*t)+.47f*Mathf.Sin(23*s-7*t);
                float sideLine=eye+Pick(-2,8,17,5,0);
                float line=rear?Mathf.Lerp(sideLine,nape,Ease(0,.84f,-c)):
                    Mathf.Lerp(frontLine,sideLine,Ease(.65f,1,a))+bang*(.4f*lockWave+.42f*s)*(1-a);

                if(id==3) line=rear?101:69+32*a*a;
                float y=Mathf.Lerp(crown,line,t);
                float lift=1-Mathf.Pow(Mathf.Max(0,1-(y-crown)/Pick(70,87,83,60,67)),2);
                float r=Mathf.Sqrt(Mathf.Max(0,lift));
                float curl=(id==3?0:id==1?2.7f:1.45f)*lockWave;
                float edge=1-.20f*Ease(.87f,1,t);
                float x=(radius+curl)*r*s*edge;
                float z=9+(rear?77:73)*r*c*edge;
                if(id==3 && !rear) z+=12*Ease(.42f,1,t)*c;
                if(id==2) z+=5*a*r;
                if(id==4) z+=4*c;
                p=new Vector3(x,y+curl*r,z);
                float tx=s*r*Pick(106,122,113,111,101);
                float low=Pick(74,99,115,85,49)+a*Pick(24,18,14,6,25);
                float ty=Mathf.Lerp(23+24*a,low,t);
                tex=new Vector2((id%3*512+center-tx)/1536,1-(id/3*512+ty)/1024);
                w=Joint(1);
            },1);
            hairEnd=vertices.Count;
            if(id!=3) return;
            Rings(18,30,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                float length=rear?Mathf.Lerp(33,62,-c):33-31*c;
                float k=(1-.24f*t*t)*Mathf.Min(1,t*8);
                p=new Vector3(53*s*k,84+t*length,11+c*k*69);
                tex=Sheet(back+33*s,110+23*t);
                w=Joint(1);
            });
            Rings(12,28,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                float f=Mathf.Sin(Mathf.PI*t);
                p=new Vector3(54*s*f,65+8*t+9*s*s*f,62+45*c*f);
                tex=Sheet(242-s*f*41,46+t*10);
                w=Joint(1);
            });
        }
    }
}
