using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void EntranceVestibule(int side)
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(V(side*56,0,0),Yaw(-side*90),Vector3.one);
            const float length=CampusLayout.VestibuleDepth;
            foreach(int s in Both)
            {
                Detail(V(s*1.89f,.14f,length/2),V(.05f,.28f,length),slate);
                Box("Стекло тамбура",V(s*1.33f,1.23f,length),V(1.16f,2.46f,.04f),EntranceGlass);
                foreach(float h in new[]{.22f,1.1f,2.43f})
                    Detail(V(s*1.33f,h,length),V(1.16f,h<.3f?.44f:.09f,.12f),bronze);
                Detail(V(s*.77f,1.23f,length),V(.09f,2.46f,.13f),bronze);
            }
            Box("Стена над тамбуром",V(0,2.93f,length),V(3.86f,.94f,.13f),hallStone);
            Detail(V(0,2.7f,length+.09f),V(.94f,.28f,.04f),emergency);
            Sign("ВЫХОД",V(0,2.7f,length+.13f),.14f,Yaw(180),Color.white);
            Detail(V(0,.026f,length/2),V(3.75f,.023f,length-.12f),slate);
            for(int i=0;i<49;i++) Detail(V(0,.04f,.16f+i*.105f),V(3.65f,.01f,.025f),metal);
            Lamp(V(0,3.07f,length/2),false);
            HingedDoor.Create(root,frame.MultiplyPoint3x4(V(0,0,length)),frame.rotation,1.46f,2.44f,.09f,
                bronze,metal,"vestibule-50-"+side,false,false,true,inward:true);
            frame=saved;
        }

        static void Bar(float x,float y,float z,int side,int n)
        {
            Box("Барный стол",V(x,y+1.03f,z),V(n*.94f,.075f,.57f),walnut);
            foreach(int end in Both)
                Detail(V(x+end*(n*.47f-.12f),y+.49f,z),V(.06f,.98f,.48f),metal);
            for(int i=0;i<n;i++)
            {
                var p=V(x+(i-(n-1)*.5f)*.94f,y,z-side*.7f);
                Box("Барный стул",p+V(0,.7f,0),V(.41f,.065f,.42f),chairMat);
                Detail(p+V(0,.91f,-side*.19f),V(.41f,.39f,.05f),chairMat);
                foreach(int l in Both)
                foreach(int k in Both)
                    Detail(p+V(l*.17f,.34f,k*.164f),V(.032f,.68f,.032f),metal);
                Detail(p+V(0,.26f,side*.164f),V(.36f,.03f,.03f),silver);
            }
        }

        static void UpperCoffeeSeating()
        {
            Bar(-53.38f,H,-1.51f,-1,5);
            Bar(-48.03f,H,7.41f,1,5);
            FoodCourtBin(V(-45.1f,H,7.32f));
        }

        static void FoodCourtBin(Vector3 origin)
        {
            var saved=frame;
            frame*=Matrix4x4.Translate(origin);
            Box("Урна фудкорта",V(0,.52f,0),V(.84f,1.04f,.84f),silver);
            Detail(V(0,.06f,0),V(.86f,.12f,.86f),metal);
            Detail(V(0,.55f,-.425f),V(.74f,.79f,.017f),metal);
            Detail(V(0,.55f,-.439f),V(.71f,.76f,.018f),silver);
            Detail(V(.262f,.82f,-.458f),V(.103f,.033f,.036f),slate);
            Detail(V(0,1.03f,0),V(.87f,.055f,.87f),metal);
            // Sloped return hood with a recessed flap and triangular end panels.
            var hood=new Mesh();
            hood.vertices=new[]{V(-.416f,1.04f,-.42f),V(-.416f,1.4f,.42f),V(-.416f,1.04f,.42f),
                                V(.416f,1.04f,-.42f),V(.416f,1.4f,.42f),V(.416f,1.04f,.42f)};
            hood.triangles=new[]{0,2,1,3,4,5,1,2,4,4,2,5};
            hood.RecalculateNormals();
            QueueGeometry(hood,frame,silver,detailLayer);
            var incline=Quaternion.Euler(-23.2f,0,0);
            Detail(V(0,1.226f,0),V(.87f,.052f,.938f),metal,incline);
            Detail(V(0,1.258f,-.016f),V(.71f,.022f,.62f),blackTable,incline);
            Detail(V(0,1.323f,.074f),V(.65f,.025f,.41f),slate,incline);
            Detail(V(0,1.40f,.38f),V(.87f,.05f,.07f),silver);
            frame=saved;
        }

        static void CoffeeSeating()
        {
            // Photo 1. Tall stools line both the window and the short return.
            for(int i=0;i<5;i++) Bar(36+i*3.48f,0,7.39f,1,3);
            Bar(35,0,-1.58f,-1,5);
            // Chilled drinks next to the washrooms on the entrance side.
            Box("Холодильник",V(46.82f,1.01f,-1.47f),V(.96f,2.02f,.87f),navy);
            Detail(V(46.82f,1.04f,-1.024f),V(.8f,1.47f,.03f),blackTable);
            Sign("НАПИТКИ",V(46.82f,1.886f,-1.014f),.116f,Yaw(180),ice.color);
            for(int i=0;i<5;i++)
            {
                Detail(V(46.82f,.337f+i*.284f,-.964f),V(.78f,.029f,.15f),silver);
                for(int j=0;j<5;j++)
                    RoundDetail(V(46.52f+j*.15f,.46f+i*.284f,-.954f),.104f,.215f,
                        i==0?blue:i==1?red:i==2?gold:i==3?mint:ice);
            }
            Detail(V(46.82f,1.04f,-.873f),V(.83f,1.5f,.024f),EntranceGlass);
            Detail(V(41.8f,2.89f,7.68f),V(17.5f,.09f,.11f),silver);
            for(int i=0;i<5;i++)
            for(int j=0;j<8;j++)
            {
                float x=33.46f+i*3.61f+j*.124f;
                Detail(V(x,1.85f,7.68f),V(.153f,2,.021f),j<2?steelBlue:ice,Yaw(27));
            }
        }

        // Photo 23. The closed service room occupies the former left portal.
        static void BankCorner()
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(V(52,H,5.25f),Yaw(90),Vector3.one);
            Box("Стена банка",V(0,H/2,2),V(5.5f,H,4),ivoryPaint);
            const float x=-1.38f;
            var panel=Box("Металлическая дверь банка",V(x,1.16f,-.062f),V(1.34f,2.32f,.11f),silver);
            HingedDoor.SealedPanel(panel,"50-bank",gold);
            foreach(int side in Both)
            {
                Detail(V(x+side*.69f,1.18f,-.085f),V(.07f,2.36f,.1f),slate);
                Detail(V(x+.66f,1.16f+side*.75f,-.15f),V(.056f,.16f,.06f),metal);
            }
            Detail(V(x,2.34f,-.08f),V(1.44f,.076f,.11f),slate);
            var orange=Mat(new Color(.96f,.235f,.055f));
            var atm=V(2.12f,0,-.38f);
            Box("Банкомат ИПБ",atm+V(0,.89f,0),V(.83f,1.78f,.69f),silver);
            Detail(atm+V(0,1.84f,0),V(.9f,.27f,.72f),orange);
            Sign("ИПБ Банк",atm+V(0,1.84f,-.37f),.115f,Yaw(0),Color.white);
            Detail(atm+V(0,.46f,-.35f),V(.71f,.86f,.028f),orange);
            Detail(atm+V(0,1.332f,-.36f),V(.68f,.54f,.05f),slate);
            Detail(atm+V(0,1.36f,-.396f),V(.46f,.337f,.027f),steelBlue);
            Sign("ИПБ",atm+V(0,1.39f,-.418f),.082f,Yaw(0),Color.white);
            Detail(atm+V(0,1.01f,-.43f),V(.76f,.096f,.27f),metal);
            Detail(atm+V(0,.78f,-.365f),V(.59f,.078f,.04f),chairMat);
            Detail(atm+V(.213f,.91f,-.37f),V(.16f,.054f,.046f),mint);
            for(int i=0;i<4;i++) for(int j=0;j<3;j++)
                Detail(atm+V(i*.057f-.12f,1.07f,-.403f-j*.058f),V(.046f,.024f,.043f),i==3?mint:ice);
            Detail(V(.46f,1.71f,-.043f),V(1.37f,.54f,.052f),orange);
            Sign("ИПБ Банк",V(.46f,1.71f,-.081f),.185f,Yaw(0),Color.white);
            frame=saved;
        }

        static Mesh unitCylinder;
        static void RoundDetail(Vector3 p,float diameter,float height,Material finish)
        {
            if(!unitCylinder)
            {
                var primitive=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                unitCylinder=primitive.GetComponent<MeshFilter>().sharedMesh;
                primitive.SetActive(false);
                Object.Destroy(primitive);
            }
            QueueGeometry(unitCylinder,Matrix4x4.TRS(frame.MultiplyPoint3x4(p),frame.rotation,
                V(diameter,height/2,diameter)),finish,detailLayer);
        }

        // Both Atomic counters face the stairs. Only the existing end wall is
        // clad. The low sides of the counter surround an open work area.
        static void AtomicCounter(FacilityPlan plan)
        {
            bool upper=plan.Floor==1;
            var saved=frame;
            // Keep the neon on the end wall beside the bridge. Only the bar faces the aisle.
            if(upper) frame*=Matrix4x4.Rotate(Yaw(-90));
            float back=plan.Length/2-.21f;
            Detail(V(0,1.6f,back),V(5,3.2f,.09f),blackTable);
            for(int i=-24;i<=24;i++) Detail(V(i*.102f,1.6f,back-.07f),V(.068f,3.2f,.08f),chairMat);
            var cyan=Mat(new Color(.035f,.46f,1),true);
            Sign("Atomic Coffee",V(0,2.57f,back-.14f),.44f,Yaw(0),new Color(.06f,.79f,1));
            Detail(V(0,2.19f,back-.14f),V(3.62f,.023f,.04f),cyan);
            foreach(int side in Both)
            {
                var lamp=Group(root,"Подсветка Atomic Coffee").gameObject.AddComponent<Light>();
                lamp.transform.position=frame.MultiplyPoint3x4(V(side*1.18f,2.61f,back-.48f));
                lamp.range=2.55f; lamp.intensity=2.24f; lamp.color=new Color(.025f,.24f,1);
                RegisterLight(lamp,false);
                if(upper) continue;
                Box("Боковая стойка",V(side*1.87f,.525f,(back-.55f)/2),V(.52f,1.05f,back+.42f),walnut);
                Detail(V(side*1.87f,1.08f,(back-.55f)/2),V(.57f,.064f,back+.42f),blackTable);
            }
            frame=saved;
            if(upper)
            {
                Box("Торец стойки",V(1.9f,.52f,1.08f),V(.47f,1.04f,2.4f),walnut);
                Detail(V(1.9f,1.06f,1.08f),V(.5f,.08f,2.4f),blackTable);
                Detail(V(0,1.6f,2.57f),V(4.7f,3.2f,.11f),chairMat);
                for(int level=0;level<2;level++)
                {
                    float y=2.06f+.54f*level;
                    Detail(V(0,y,2.32f),V(3.96f,.065f,.4f),walnut);
                    Detail(V(0,y-.04f,2.15f),V(3.91f,.018f,.02f),glow);
                    for(int i=0;i<10;i++)
                    {
                        float x=-1.67f+i*.361f;
                        if(level==0) RoundDetail(V(x,y+.13f,2.31f),.16f,.19f,ice);
                        else
                        {
                            Detail(V(x,y+.19f,2.31f),V(.23f,.31f,.16f),i%3==0?copper:oakPanel);
                            Detail(V(x,y+.19f,2.22f),V(.128f,.105f,.02f),paper);
                        }
                    }
                }
            }
            Box("Стойка Atomic Coffee",V(0,.52f,-.53f),V(4.29f,1.04f,.76f),walnut);
            for(int i=-22;i<=22;i++) Detail(V(i*.093f,.54f,-.924f),V(.067f,.95f,.046f),oakPanel);
            Detail(V(0,1.061f,-.53f),V(4.42f,.079f,.89f),blackTable);
            Detail(V(0,.988f,-.961f),V(4.29f,.028f,.037f),glow);
            Till(V(upper?1.18f:-1.39f,1.11f,-.53f));
            if(upper) PastryCase(-.99f,-.53f,7,1.12f);
            float rear=back-.52f;
            Box("Рабочий стол бариста",V(0,.48f,rear),V(3.3f,.96f,.63f),slate);
            Detail(V(0,.99f,rear),V(3.35f,.07f,.67f),silver);
            // Espresso group heads, drip tray, steam wand and bean grinder.
            var p=upper?V(.78f,1.025f,rear):V(.98f,1.11f,-.36f);
            Detail(p+V(0,.33f,.08f),V(1.23f,.65f,.45f),metal);
            Detail(p+V(0,.56f,-.19f),V(1.26f,.26f,.26f),silver);
            Detail(p+V(0,.04f,-.21f),V(1.24f,.08f,.41f),silver);
            for(int i=-1;i<=1;i++)
            {
                var q=p+V(.36f*i,0,-.22f);
                Detail(q+V(0,.49f,-.11f),V(.16f,.046f,.02f),cyan);
                Detail(q+V(0,.363f,0),V(.136f,.138f,.14f),blackTable);
                Detail(q+V(.12f,.34f,-.032f),V(.2f,.04f,.052f),chairMat);
                RoundDetail(q+V(0,.146f,0),.143f,.125f,ice);
                RoundDetail(q+V(0,.21f,0),.127f,.009f,walnut);
                Detail(q+V(.086f,.15f,0),V(.041f,.062f,.03f),ice);
            }
            Rail(p+V(-.6f,.49f,-.23f),p+V(-.73f,.16f,-.34f),.032f,silver);
            Detail(V(-1.02f,1.28f,rear),V(.36f,.52f,.39f),silver);
            RoundDetail(V(-1.02f,1.74f,rear),.37f,.4f,walnut);
            Detail(V(-1.02f,1.94f,rear),V(.4f,.052f,.4f),blackTable);
            for(int i=0;i<(upper?3:6);i++)
            {
                float x=upper?-.66f+i*.235f:-.35f+i*.267f;
                RoundDetail(V(x,1.22f,rear),.151f,.4f,i%2==0?copper:greenWall);
                RoundDetail(V(x,1.48f,rear),.06f,.125f,ice);
                Detail(V(x,1.27f,rear-.078f),V(.106f,.11f,.014f),paper);
            }
            for(int i=0;i<4;i++)
            {
                float x=(upper?.29f:.48f)+i*.31f;
                RoundDetail(V(x,upper?1.8f:1.84f,upper?rear:-.32f),.154f,.159f,ice);
                RoundDetail(V(x,upper?1.884f:1.924f,upper?rear:-.32f),.159f,.014f,slate);
            }
            if(plan.Page>=0) Action("Loose page",V(.49f,1.123f,-.679f),V(.28f,.035f,.38f),paper,"page","50-"+plan.Page);
        }
    }
}
