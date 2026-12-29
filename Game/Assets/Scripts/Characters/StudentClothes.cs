using UnityEngine;

namespace LastLecture
{
    internal sealed partial class StudentLook
    {
        void Trunk()
        {
            float neck=Pick(44,43,34,36,39),collar=Pick(189,186,191,180,180);
            float shoulder=Pick(147,139,112,124,134), chest=Pick(129,116,94,98,110);
            float waist=Pick(130,113,80,97,102),hip=Pick(141,134,115,116,126);
            float fullness=Pick(25,10,-10,-4,0);
            var path=new[]{
                new Section(chin-56,neck-6,43,0,1),new Section(chin-16,neck,49,0,4),
                new Section(collar,neck,52),new Section(collar+6,neck+10,60),
                new Section(215,shoulder*.61f,72),new Section(239,shoulder*.95f,78),
                new Section(261,shoulder,86),new Section(318,chest+6,98+fullness*.42f,0,5),
                new Section(353,chest,99+fullness*.5f,0,5),new Section(408,waist+4,91+fullness,0,6),
                new Section(455,waist,89+fullness,0,6),new Section(497,waist+6,92+fullness,0,7),
                new Section(516,id==1?119:waist+8,93+fullness,0,6),
                new Section(530,id==1?110:waist+11,90+fullness,0,5),
                new Section(552,id==1?113:hip-4,94+fullness*.65f),
                new Section(594,hip,99+fullness*.48f,0,-4),new Section(623,hip,99+fullness*.4f,0,-5),
                new Section(639,hip-1,98+fullness*.35f,0,-6),new Section(647,hip-4,96,0,-6),
                new Section(659,hip-9,79,0,-7),new Section(670,hip-22,55,0,-9),
                new Section(677,hip*.53f,34,0,-10),new Section(679,0,0)};
            Rings(66,40,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                var q=At(path,t);
                float y=q.y;
                float flat=Ease(204,258,y)*(1-Ease(620,710,y));
                float a=Mathf.Abs(s);
                float x=q.r*s*(1+.14f*flat*c*c);
                float z=q.z+q.d*c*(1+.24f*flat*s*s);
                if(id==0 || id==1)
                {
                    float round=Bell(y-(id==0?483:461),id==0?123:86);
                    x+=s*round*(id==0?18:9);
                    if(!rear) z+=round*c*c*(id==0?64:30);
                }
                if(id==4) x*=1-.09f*Bell(y-446,96);
                float folds=(Mathf.Sin(y*.14f+s*7)+.5f*Mathf.Sin(y*.35f+s*15))*Bell(y-478,80);
                if(id==1 || id==3) z+=folds*2*c;
                if((id==0 || id==4) && !rear)
                    z+=6*Bell(a-.38f,.085f)*Bell(y-340,160);
                if(id==2 && !rear) z+=8*Bell(y-342,44)*Bell(a-.43f,.36f);
                p=new Vector3(x,y,z);
                float u=s*q.r*.954f;
                if(y<collar) u*=.79f;
                float edge=neck-5+Mathf.Max(0,y-collar-4)*1.59f;
                u=Mathf.Clamp(u,-edge,edge);
                if(id==2 && !rear && y>486 && y<599 && u>14) u=-u;
                if(id==2 && rear && y>467 && u>72) u=-u;
                float v=rear && y<225?y-5:y;
                if(id==1 && y>=196 && y<248) v+=Mathf.Abs(s)*9*Bell(y-213,22);
                if(id==2 && y>183 && y<256) u=Mathf.Clamp(u,-34-Mathf.Max(0,y-201)*1.32f,34+Mathf.Max(0,y-201)*1.32f);
                if(id==3 && y>560 && y<645) v-=Bell(y-610,24)*a*a*17;
                tex=Sheet(rear?back+u:front-u,v);
                w=Joint(1,0,Ease(518,692,y));
            });
            collarEnd=vertices.Count;
            if(id==2) Bag();
        }

        void Bag()
        {
            Rings(9,8,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                p=new Vector3(27+10*t+5*s,457+44*t,92+15*t+3*c);
                tex=Sheet(212-13*t+s*4,457+41*t);
                w=Joint(1);
            });
            Rings(16,24,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                float y=t*2-1;
                float k=Mathf.Pow(Mathf.Max(0,1-Mathf.Pow(y,8)),.125f);
                float x=54*Mathf.Sign(s)*Mathf.Pow(Mathf.Abs(s),.42f)*k;
                p=new Vector3(78+x,543+y*53,92+28*Mathf.Sign(c)*Mathf.Pow(Mathf.Abs(c),.42f)*k-x*.32f);
                tex=Sheet(161-x*.84f,543+y*45);
                w=Joint(1,0,Ease(518,692,p.y));
            });
        }

        void Arm(int side)
        {
            int sign=side==0?-1:1, upper=2+side,lower=4+side;
            float start=Pick(139,134,108,119,128), elbow=Pick(167,157,130,140,151);
            float wrist=Pick(182,185,162,177,181),radius=Pick(35,34,26,29,30);
            float cuff=Pick(605,381,472,426,599);
            pivots[upper]=Point(start*sign,262,0);
            pivots[lower]=Point((elbow+Pick(21,9,0,0,0))*sign,449,0);
            bool rolled=id==2 || id==3;
            var path=new[]{
                new Section(235,0,0,start-7),new Section(245,radius*.7f,30,start-4),
                new Section(273,radius,49,start),new Section(315,radius+1,51,start+7),
                new Section(359,radius+1,46,elbow-9),
                new Section(378,radius+1,44,elbow-6),
                new Section(390,radius,42,elbow-4),
                new Section(413,radius+(id==3?6:0),41,elbow-2),
                new Section(433,id==3?29:radius,38,elbow),
                new Section(445,id==3?25:radius-1,36,elbow),
                new Section(468,id==2?30:radius-2,36,elbow+4),
                new Section(477,id==2?23:radius-2,34,elbow+5),
                new Section(507,rolled?22:radius-3,33,Mathf.Lerp(elbow,wrist,.48f),4),
                new Section(553,rolled?17:id==1?23:radius-5,28,wrist-6,8),
                new Section(589,rolled?13:id==1?17:radius-9,24,wrist,13),
                new Section(600,rolled || id==1?13:radius-8,24,wrist,15),
                new Section(609,15,20,wrist,17),new Section(620,15,21,wrist,19)};
            Rings(51,20,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                var q=At(path,t);
                float y=q.y;
                float ripple=Bell(y-424,48)*Mathf.Sin(y*.27f+s*5)*(id==1?0:1.9f);
                p=new Vector3(sign*q.x+s*(q.r+ripple),y,q.z+c*(q.d+ripple));
                p.x+=sign*Pick(21,9,0,0,0)*Ease(268,443,y);
                float mid=q.x;
                if(id==0) mid-=4;
                if(id==4 && y>525) mid-=4;
                if(id==2 && y>480) mid+=1;
                if(id==1 && y>390) mid-=2;
                if(id==1 && y>504) mid-=4*Ease(504,600,y);
                float u=sign*mid+s*q.r*.71f;
                float v=Mathf.Max(y,252);
                if(id==1 || rolled) v+=Mathf.Sign(s*sign)*-4*Bell(y-cuff,17);
                // Sample inside the sleeve silhouette, including the narrow bare forearms.
                if(y<302) u*=Mathf.Lerp(.84f,1,Ease(241,302,y));
                if(rolled && y>cuff+6)
                {
                    float f=Mathf.InverseLerp(cuff,590,y);
                    float axis=id==2?Mathf.Lerp(132,162,f):Mathf.Lerp(144,176,f);
                    u=sign*axis+s*Mathf.Lerp(15,8,f);
                    tex=Sheet(front-u,v);
                }
                else tex=Sheet(rear?back+u*(id==0?1.013f:.99f):front-u,v);
                w=y<330?Joint(1,upper,Ease(228,307,y)):Joint(upper,lower,Ease(406,482,y));
            });
            Hand(side,wrist,lower);
        }

        void Hand(int side,float wrist,int bone)
        {
            int sign=side==0?-1:1;
            wrist+=Pick(21,9,0,0,0);
            float size=id==2?.82f:1;
            float skinX=Pick(34,58,70,65,58),skinY=Pick(631,640,637,632,642);
            var palm=new[]{new Section(601,12,17),new Section(622,16,24),new Section(647,16,28),
                new Section(660,13,26),new Section(666,5,21),new Section(668,0,0)};
            Rings(10,16,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                var q=At(palm,t);
                p=new Vector3(sign*(wrist+3)+s*q.r*size,q.y,21+c*q.d*size);
                tex=Sheet(skinX-s*10,skinY+(q.y-638)*.43f);
                w=Joint(bone);
            });
            for(int j=0;j<5;j++)
            {
                bool thumb=j==4;
                float length=new[]{41,52,57,51,43}[j]*size;
                Rings(9,8,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                    float r=(thumb?8:6.4f)*size*(1-.23f*t)*Mathf.Sqrt(1-Mathf.Pow(t,10));
                    float x=thumb?-8-14*t:4-4*t-7*t*t;
                    float z=thumb?36+16*t:1+j*13-6*t;
                    p=new Vector3(sign*(wrist+x)+s*r,(thumb?626:650)+length*t,z+c*r);
                    tex=Sheet(skinX+7*s,skinY-5+t*18);
                    w=Joint(bone);
                });
            }
        }

        void Leg(int side)
        {
            int sign=side==0?-1:1,thigh=6+side, shin=8+side;
            float hip=Pick(65,68,58,59,61),knee=Pick(73,75,68,72,76),ankle=Pick(91,92,87,84,89);
            float width=Pick(47,58,57,38,37),hem=Pick(1145,1175,1185,1137,1140);
            pivots[thigh]=Point(sign*hip,655,0);
            pivots[shin]=Point(sign*knee,910,3);
            var path=new[]{
                new Section(576,0,0,hip),new Section(610,hip*.83f,78,hip),
                new Section(646,hip,94,hip, -5),new Section(684,hip+1,93,hip,-4),
                new Section(725,hip-2,85,hip+1),new Section(794,(hip+width)*.5f,73,knee-5),
                new Section(861,width+1,59,knee-3,4),new Section(895,width,56,knee,6),
                new Section(922,width+1,57,knee+2,3),new Section(980,width+2,60,knee+4,-3),
                new Section(1050,width,51,ankle-6,-3),new Section(1106,width-3,49,ankle-2),
                new Section(hem-16,width,50,ankle),new Section(hem,id==2?59:width-4,49,ankle),
                new Section(hem+3,0,0,ankle)};
            Rings(56,24,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                var q=At(path,t);
                float y=q.y;
                float crease=(Bell(y-884,37)+Bell(y-hem+30,35))*Mathf.Sin(y*.195f+c*6+s*2)*(id==2?.4f:2.7f);
                p=new Vector3(sign*q.x+s*(q.r+crease),y,q.z+c*(q.d+crease));
                float u=sign*q.x+s*q.r*.68f;
                float v=Mathf.Min(y,hem-9);
                if(rear) v+=Pick(24,16,7,23,17)*Ease(900,1130,y);
                tex=Sheet(rear?back+u:front-u,v);
                w=y<800?Joint(0,thigh,Ease(601,732,y)):Joint(thigh,shin,Ease(846,958,y));
            });
            Shoe(sign,shin,ankle);
        }
        void Shoe(int sign,int bone,float ankle)
        {
            float heel=Pick(1157,1161,1105,1126,1144);
            var shoe=new[]{new Section(119,0,0,0,0),new Section(94,32,40,0,0),
                new Section(64,39,55,0,5),new Section(46,41,81,0,25),new Section(35,42,96,0,39),
                new Section(20,43,98,0,39),new Section(15,44,99,0,39),new Section(4,44,98,0,39),
                new Section(0,40,92,0,39),new Section(0,0,0,0,39)};
            Rings(18,24,(float t,float s,float c,bool rear,out Vector3 p,out Vector2 tex,out BoneWeight w)=>{
                var q=At(shoe,t);
                float z=q.z+q.d*c;
                p=new Vector3(sign*(ankle+z*.073f)+q.r*s,floor-q.y,z);
                float h=Mathf.Min(q.y,Mathf.Lerp(47,20,Ease(8,108,z)));
                tex=Sheet(heel-(z+57)*.86f,floor-6-h*.83f);
                w=Joint(bone);
            });
        }
    }
}
