using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // Local +Z points into the room from the half-landing.
        static void LibraryLevel(RoomPlan room,bool upper)
        {
            // Both levels fit within 42 m. Split out the furniture without
            // culling the slabs, balcony guard, entrance or structural walls.
            float h=CampusLayout.Landing(upper?2:1)-room.Center.y;
            const float opening=3.45f;
            // Each balcony soffit follows the outline of its slab.
            if(upper) Detail(V(0,h-.19f,0),V(18.89f,.024f,29.8f),ceilingMat);
            else
            {
                Detail(V(0,h-.19f,-11),V(18.89f,.024f,8),ceilingMat);
                Detail(V(0,h-.19f,14),V(18.89f,.024f,2),ceilingMat);
                foreach(int s in Both) Detail(V(s*6.45f,h-.19f,3),V(6,.024f,20),ceilingMat);
            }
            if(upper)
            {
                Slab(-9.5f,9.5f,-15,-7,0,parquet);
                Slab(-9.5f,9.5f,13,15,0,parquet);
                GalleryGuard(V(-opening,0,-7),V(opening,0,-7));
                GalleryGuard(V(-opening,0,13),V(opening,0,13));
                foreach(int s in Both)
                {
                    Slab(s*6.475f-3.025f,s*6.475f+3.025f,-7,13,0,parquet);
                    GalleryGuard(V(s*opening,0,-7),V(s*opening,0,13));
                    Plant(V(s*2.39f,0,-7.66f));
                    Plant(V(s*1.41f,0,-7.65f));
                }
                foreach(float z in new[]{-5f,0f,5f,10f})
                {
                    Detail(V(0,h-.31f,z),V(1.38f,.26f,.71f),ivoryPaint);
                    Lamp(V(0,h-.48f,z),false);
                }
            }
            else
            {
                Slab(-9.5f,9.5f,-15,15,0,parquet);
                Detail(V(0,2.94f,14.8f),V(6.78f,5.88f,.1f),walnut);
                Picture("Панно читального зала",frame.MultiplyPoint3x4(V(0,3.04f,14.73f)),frame.rotation*Yaw(180),6.6f,5.47f,science);
                detailLayer=Furnishings;
                foreach(int s in Both) ReadingTable(V(s*1.43f,0,2.77f),17.5f,wood,0,s);
                Box("Торец общего стола",V(0,.75f,-5.7f),V(2.11f,.08f,.57f),wood);
                Box("Каталог",V(3.21f,.76f,-13.85f),V(.7f,1.52f,.47f),ice);
                Detail(V(3.21f,1.23f,-13.59f),V(.58f,.39f,.08f),steelBlue);
                Orb(V(0,h-.49f,-11.2f),V(.82f,.42f,.82f),glow);
                Detail(V(0,h-.26f,-11.2f),V(.06f,.49f,.06f),metal);
                detailLayer=0;
            }
            foreach(int s in Both)
            {
                Box("Простенок библиотеки",V(s*5.31f,h/2,-14.92f),V(8.38f,h,.16f),mint);
                Detail(V(s*1.6f,1.19f,-14.79f),V(.96f,2.38f,.08f),walnut);
                Detail(V(s*1.6f,1.19f,-15.04f),V(.96f,2.38f,.08f),walnut);
                for(int j=0;j<5;j++)
                {
                    float z=-7+j*5;
                    Box("Колонна читального зала",V(s*3.47f,h/2,z),V(.62f,h,.68f),mint);
                    Detail(V(s*3.47f,h-.28f,z),V(.75f,.2f,.86f),ivoryPaint);
                    Lamp(V(s*6.26f,h-.22f,z+.14f),false);
                    Detail(V(s*6.55f,h-.21f,z-1.6f),V(5.68f,.12f,.25f),ivoryPaint);
                }
                for(int i=0;i<8;i++)
                {
                    float z=-7.65f+i*2.96f;
                    Detail(V(s*9.34f,1.64f,z),V(.14f,1.88f,2.94f),ice);
                    Detail(V(s*9.25f,1.64f,z),V(.06f,1.74f,2.84f),litGlass);
                    Detail(V(s*9.19f,1.64f,z),V(.08f,1.74f,.043f),ice);
                    Detail(V(s*9.14f,1.64f,z+1.23f),V(.14f,1.84f,.47f),mint);
                    Sill(V(s*9.09f,.7f,z),V(.47f,.08f,2.93f),ice);
                    Radiator(V(s*9.12f,0,z),-90*s,1.94f);
                }
                Lamp(V(s*4.3f,h-.22f,-11.84f),false);
                detailLayer=Furnishings;
                for(int j=0;j<3;j++)
                    ReadingTable(V(s*6.53f,0,-3.85f+j*5.97f),4.45f,upper&&s<0?walnut:wood,upper&&s<0?4:0,0);
                Bookshelf(V(s*6.91f,0,14.29f),180);
                Bookshelf(V(s*8.83f,0,-11.61f),-s*90);
                if(upper)
                {
                    Bookshelf(V(s*6.82f,0,-11.42f),-s*90);
                    Bookshelf(V(s*4.78f,0,-11.42f),-s*90);
                }
                else
                {
                    for(int i=0;i<2;i++)
                    {
                        Box("Планшет каталога",V(s*3.54f,.95f,-8.25f-i*1.6f),V(.88f,1.9f,1.59f),walnut);
                        for(int k=0;k<11;k++)
                            Detail(V(s*3.54f,.18f+k*.15f,-8.25f-i*1.6f),V(.95f,.106f,1.57f),oakPanel);
                    }
                }
                detailLayer=0;
            }
            detailLayer=Furnishings;
            Box("Выдача книг",V(-3.13f,.48f,-12.1f),V(2.89f,.96f,.75f),oakPanel);
            Detail(V(-3.13f,.98f,-12.1f),V(3.03f,.07f,.88f),walnut);
            Detail(V(-2.87f,1.23f,-12.1f),V(.12f,.5f,.12f),silver);
            Detail(V(-2.87f,1.42f,-12.1f),V(.61f,.41f,.085f),chairMat);
            for(int i=0;i<4;i++) Detail(V(-3.96f,1.04f+i*.054f,-12.1f),V(.32f,.052f,.42f),i%2==0?blue:paper);
            detailLayer=0;
            Box("Вход в библиотеку",V(0,(h+2.25f)/2,-14.92f),V(2.24f,h-2.25f,.16f),walnut);
            Sign(upper?"БИБЛИОТЕКА   •   2":"БИБЛИОТЕКА   •   1",V(0,2.49f,-15.03f),.142f,Yaw(0),Color.white);
            HingedDoor.Create(root,room.Entrance,frame.rotation,2.24f,2.25f,.1f,walnut,metal,
                "room-"+room.Number,false,false,glazed:true,doubleLeaf:true);
        }

        static void GalleryGuard(Vector3 a,Vector3 b)
        {
            Vector3 span=b-a;
            Box("Ограждение балкона",(a+b)*.5f+Vector3.up*.51f,
                V(Mathf.Abs(span.x)+.05f,1.02f,Mathf.Abs(span.z)+.05f),silver).GetComponent<Renderer>().enabled=false;
            for(int j=1;j<=4;j++) Rail(a+Vector3.up*(j*.25f),b+Vector3.up*(j*.25f),j==4?.064f:.027f,silver);
            int n=Mathf.CeilToInt(span.magnitude/1.26f);
            for(int j=0;j<=n;j++) Detail(a+span*((float)j/n)+V(0,.51f,0),V(.046f,1.02f,.046f),silver);
        }

        static void Bookshelf(Vector3 p,int angle)
        {
            var old=frame;
            frame*=Matrix4x4.TRS(p,Yaw(angle),Vector3.one);
            Box("Книжный стеллаж",V(0,1.06f,0),V(3.42f,2.12f,.37f),walnut);
            Material[] covers={navy,rosewood,ivoryPaint,stairGreen,blue,slate,gold};
            for(int i=0;i<6;i++)
            {
                float y=.105f+i*.33f;
                Detail(V(0,y,.09f),V(3.43f,.045f,.63f),oakPanel);
                for(int j=0;j<30;j++)
                {
                    int k=17*i+j*29+(int)(p.x+20);
                    float height=.205f+.014f*(k%7),x=(j-14.5f)*.109f;
                    Detail(V(x,y+.024f+height/2,.287f),V(.106f,height,.213f),covers[(k+k/9)%covers.Length]);
                    if(j%3!=1) Detail(V(x,y+.09f,.396f),V(.09f,.031f,.008f),paper);
                }
            }
            for(int i=0;i<4;i++) Detail(V(-1.69f+i*1.127f,1.06f,.06f),V(.045f,2.12f,.67f),oakPanel);
            frame=old;
        }

        static void ReadingTable(Vector3 p,float length,Material top,int computers,int side)
        {
            float width=side==0?1.31f:.77f;
            Box("Читальный стол",p+V(0,.75f,0),V(width,.075f,length),top);
            int count=Mathf.RoundToInt(length/1.12f);
            for(int j=0;j<count;j++)
            {
                float z=((j+.5f)/count-.5f)*length;
                if(j%2==0 || j==count-1) Detail(p+V(0,.36f,z),V(width-.12f,.72f,.08f),silver);
                foreach(int s in Both)
                {
                    if(side!=0 && side!=s) continue;
                    Vector3 seat=p+V(s*(width/2+.28f),0,z);
                    Detail(seat+V(0,.44f,0),V(.45f,.069f,.48f),rosewood);
                    Detail(seat+V(.216f*s,.74f,0),V(.058f,.51f,.46f),rosewood);
                    foreach(int k in Both)
                        foreach(int leg in Both)
                            Detail(seat+V(leg*.19f,.21f,k*.18f),V(.03f,.42f,.03f),silver);
                    if(j>=computers) continue;
                    Detail(p+V(.11f*s,.98f,z),V(.12f,.36f,.099f),silver);
                    Detail(p+V(.11f*s,1.18f,z),V(.075f,.4f,.67f),chairMat);
                    Detail(p+V(.154f*s,1.18f,z),V(.014f,.34f,.59f),steelBlue);
                    Detail(p+V(.46f*s,.81f,z),V(.21f,.04f,.51f),chairMat);
                }
            }
        }
    }
}
