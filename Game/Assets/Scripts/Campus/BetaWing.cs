using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        // A fixed two-leaf panel shares the locked-handle interaction with the labs.
        // Local -Z faces the player. The jambs meet the corridor walls.
        static void FixedDoor(string id,string label,Vector3 position,float yaw,float width,Material finish,Material surround=null)
        {
            var save=frame;
            frame*=Matrix4x4.TRS(position,Yaw(yaw),Vector3.one);
            float span=Mathf.Min(width,1.96f);
            var panel=Box("Закрытая дверь "+id,V(0,1.14f,0),V(span,2.28f,.16f),metal);
            HingedDoor.SealedPanel(panel,id,silver);
            Box("Над дверью",V(0,2.84f,0),V(width,1.12f,.18f),surround?surround:ivoryPaint);
            foreach(int s in Both)
            {
                if(width>span) Box("Боковая стена",V(s*(span+width)/4,1.14f,0),V((width-span)/2,2.28f,.18f),surround?surround:ivoryPaint);
                Detail(V(s*span/4,1.14f,-.09f),V(span/2-.022f,2.22f,.035f),finish);
                Detail(V(s*span/2,1.15f,-.104f),V(.08f,2.3f,.09f),walnut);
                Detail(V(s*span/4,.095f,-.116f),V(span/2-.025f,.14f,.02f),slate);
            }
            Detail(V(0,2.29f,-.104f),V(span+.08f,.1f,.09f),walnut);
            Detail(V(0,1.64f,-.125f),V(.62f,.22f,.03f),paper);
            Sign(label,V(0,1.645f,-.145f),.096f,Yaw(0),navy.color);
            frame=save;
        }

        // Б-2, photos 2–4. A continuous graphic band between the light oak doors.
        // Б-3, photos 10–13. White poster mounts alternate with notice boards.
        static void BetaPanel(float x,float z,float w,RoomPlan room,int level)
        {
            float face=z-.116f;
            int index=Mathf.RoundToInt(room.Center.z+(x<0?4:0));
            if(level==1 && room.Depth>7)
            {
                Detail(V(x,1.54f,face),V(w-.015f,2.81f,.024f),ice);
                foreach(int s in Both)
                    Detail(V(x,.72f+s*.11f,face-.023f),V(w,.063f,.02f),s<0?red:blue);
                if(w>2.25f && index%3==0)
                {
                    Picture("Экспозиция Б",frame.MultiplyPoint3x4(V(x,1.53f,face-.06f)),
                        frame.rotation*Yaw(180),w-.12f,2.34f,science);
                    return;
                }
                float radius=Mathf.Min(.49f,w*.31f);
                var color=index%2==0?blue:red;
                for(int j=0;j<3;j++)
                {
                    float d=radius*(2-j*.18f);
                    Orb(V(x,1.58f,face-.04f-j*.012f),V(d,d,.017f),j==1?ice:color);
                }
                Sign(index%2==0?"E = mc²":"МИФИ",V(x,1.59f,face-.086f),radius*.35f,Yaw(0),Color.white);
                return;
            }
            if(x<0 || w<1.1f) return;
            float width=Mathf.Min(w-.24f,2.62f);
            Detail(V(x,1.61f,face),V(width,1.24f,.05f),index%2==0?walnut:silver);
            Detail(V(x,1.61f,face-.03f),V(width-.06f,1.18f,.02f),paper);
            for(int i=0;i<3;i++)
            {
                float u=x+(i-1)*width*.31f;
                Picture("Стенд кафедры",frame.MultiplyPoint3x4(V(u,1.86f,face-.05f)),
                    frame.rotation*Yaw(180),width*.27f,.43f,campusPhotos[(index+i)%10]);
                for(int j=0;j<5;j++) Detail(V(u,1.49f-j*.073f,face-.054f),V(width*.245f,.017f,.015f),slate);
            }
        }

        // The stairs by Б-209 face the reception hall (+Z), not the long corridor.
        static void BetaStair(int level)
        {
            float y=level*H;
            Box("Стена у марша Б",V(-94,y+1.7f,63),V(.14f,H,6),labCream);
            Box("Торец лестницы Б",V(-91,y+1.7f,60),V(6,H,.14f),labCream);
            Box("Стена со стороны стойки",V(-95.75f,y+1.7f,66),V(3.5f,H,.16f),ivoryPaint);
            Slab(-97.5f,-94,60,66,y,stone);
            Slab(-94,-88,64.5f,66,y,stone);
            if(level==0)
            {
                WingStreetDoor(-1,63);
                Slab(-90,-88,60,64.5f,Street,stone);
                Slab(-94,-90,60,61.5f,Street,stone);
                Box("Низ стены",V(-91,Street/2,60),V(6,-Street,.14f),stone);
                Box("Низ фасада",V(-88,Street/2,60.75f),V(.18f,-Street,1.5f),stone);
                Box("Основание марша Б",V(-93,Street/2,63),V(2,-Street,3),stone);
                Box("Стена входного марша",V(-90,.8f,63),V(.12f,5.1f,3),labCream);
                Box("Стена у поворота",V(-91,.8f,66),V(6,5.1f,.16f),labCream);
                Box("Ограждение у входа",V(-89,.61f,64.51f),V(2,1.22f,.13f),labCream);
                var old=frame;
                frame=Matrix4x4.TRS(V(-91,0,64.5f),Yaw(180),Vector3.one);
                LowerFlight(0,0,3,1.89f,silver);
                frame=old;
                Lamp(V(-89,1.48f,61.22f),true);
            }
            else
            {
                Box("Стена между кабинетом и холлом",V(-97.5f,y+1.7f,64),V(.16f,H,4),ivoryPaint);
                Slab(-90,-88,60,64.5f,y,stone);
                Box("Ограждение площадки",V(-90,y+.53f,62.25f),V(.08f,1.06f,4.5f),EntranceGlass);
                Detail(V(-90,y+1.08f,62.25f),V(.09f,.07f,4.5f),silver);
                Radiator(V(-88.27f,y,62.6f),-90,1.78f);
            }
            Lamp(V(-91.9f,y+3.1f,65.23f),true);
            Detail(V(-93.89f,y+1.77f,65.17f),V(.07f,.76f,.72f),navy);
            Sign((level+1).ToString(),V(-93.845f,y+1.77f,65.17f),.42f,Yaw(-90),Color.white);
            JunctionFlights(-1,level);
        }

        static void JunctionFlights(int side,int level)
        {
            float y=level*H;
            var route=CampusLayout.JunctionStairRoute(side,level);
            float center=(route[0].x+route[3].x)/2;
            if(level==3)
            {
                Box("Ограждение верхнего этажа",V(center+side,y+.55f,64.5f),V(2,1.1f,.08f),slate);
                return;
            }
            Slab(center-2,center+2,60,61.5f,y+H/2,stone);
            foreach(int s in Both)
            {
                float rail=center-side*s*.045f, baseY=y+(s<0?0:H);
                for(int i=0;i<10;i++)
                {
                    float top=baseY+(s<0?i+1:-i)*.17f, z=64.5f-(i+.5f)*.3f;
                    Box("Ступень у перехода",V(center-side*s,top-.12f,z),V(1.94f,.24f,.303f),stone);
                    Detail(V(center-side*s,top+.001f,z+.115f),V(1.92f,.005f,.06f),slate);
                    Detail(V(rail,top+.46f,z),V(.034f,1.04f,.034f),silver);
                }
                Beam("Поручень у перехода",V(rail,baseY+1,64.5f),V(rail,y+2.7f,61.5f),.066f,walnut,true);
            }
        }

        static void BetaJunction(int level)
        {
            float y=level*H;
            // Photos 1 and 9. The hall spans both rows up to the windows.
            foreach(int s in Both)
            {
                float x=-99+s*6.25f;
                Detail(V(x,y+.008f,69.5f),V(9.49f,.016f,6.98f),level==1?paths[2]:paths[4]);
                Detail(V(x,y+3.157f,69.5f),V(9.49f,.08f,6.98f),corridorCeiling);
                Lamp(V(x,y+3.06f,69.5f),true);

            }
            if(level==1)
            {
                // Photo 1-Б: the second floor ends at the desk. Only the
                // outer shell of the wing continues behind this unbroken wall.
                Box("Стена у холла",V(-99,y+1.7f,73),V(22,H,.18f),ivoryPaint);
                Detail(V(-99,y+.08f,72.88f),V(22,.16f,.06f),slate);
                Detail(V(-99,y+3.157f,71.75f),V(3,.08f,2.5f),corridorCeiling);
                Detail(V(-99,y+.008f,71.75f),V(3,.016f,2.5f),paths[2]);
                Lamp(V(-99,y+3.05f,71.8f),true);
                Picture("Панно за стойкой",V(-99,y+1.67f,72.89f),Yaw(180),4.3f,2.48f,science);
                foreach(int side in Both)
                {
                    float x=-99+side*5.4f;
                    Picture("Выставка МИФИ",V(x,y+1.71f,72.89f),Yaw(180),3.7f,1.8f,campusPhotos[6+side]);
                    Plant(V(-99+side*2.7f,y,72.24f));
                }
                Box("Стойка информации",V(-99,y+.52f,71.36f),V(3.1f,1.04f,.78f),ivoryPaint);
                Detail(V(-99,y+1.06f,71.36f),V(3.24f,.08f,.9f),walnut);
                Detail(V(-99,y+.12f,70.94f),V(3.12f,.17f,.05f),slate);
                Detail(V(-99,y+.87f,70.94f),V(3.12f,.06f,.05f),gold);
                Detail(V(-98.55f,y+1.22f,71.42f),V(.074f,.33f,.08f),slate);
                Detail(V(-98.55f,y+1.47f,71.42f),V(.83f,.49f,.07f),chairMat);
                Sign("НИЯУ МИФИ",V(-99,y+.57f,70.945f),.2f,Yaw(0),navy.color);
            }
            for(int j=0;j<3;j++) Bench(V(-102.2f-j*2.35f,y,66.55f),0);
            if(level==3)
            {
                FixedDoor("B4-stop","ЗАКРЫТО",V(-99,y,CampusLayout.BetaDoorZ),180,3,rosewood);
                return;
            }
            if(level==2)
            {
                // A glazed stair door and a plant at the far end (13–14).
                Plant(V(-99,y,.72f));
                foreach(int s in Both)
                    Box("Обрамление лестницы",V(-97.5f,y+1.6f,2+s*1.52f),V(.12f,3.2f,.96f),labCream);
                Box("Притолока лестницы",V(-97.5f,y+2.86f,2),V(.15f,.76f,2.1f),labCream);
                foreach(int s in Both) Detail(V(-97.5f,y+1.26f,2+s),V(.18f,2.52f,.09f),ice);
                // Open glazed leaf parked parallel to the stair landing.
                Box("Стеклянная створка",V(-96.58f,y+1.2f,1.05f),V(1.76f,2.4f,.046f),EntranceGlass);
                foreach(int s in Both)
                {
                    Detail(V(-96.58f+s*.85f,y+1.2f,1.05f),V(.1f,2.4f,.11f),ice);
                    Detail(V(-96.58f,y+1.2f+s*1.14f,1.05f),V(1.79f,.12f,.11f),ice);
                }
                Detail(V(-96.58f,y+.39f,1.05f),V(1.79f,.75f,.08f),ice);
                Detail(V(-95.84f,y+1.13f,1.15f),V(.047f,.37f,.062f),silver);
                return;
            }
            // Photo 1. Registration counter, freestanding screen, soft seats and posters.
            Box("Колонна",V(-101.4f,y+1.6f,70.32f),V(.66f,3.2f,.66f),ivoryPaint);
            Detail(V(-101.4f,y+2.22f,69.935f),V(1.48f,.86f,.13f),chairMat);
            Picture("Экран Б",V(-101.4f,y+2.22f,69.86f),Yaw(180),1.39f,.79f,campusPhotos[3]);
            for(int i=0;i<3;i++)
            {
                float x=-102.2f-i*2.35f;
                Picture("Фотовыставка",V(x,y+1.8f,66.13f),Yaw(0),2.15f,1.39f,campusPhotos[i+2]);
                var fabric=i==0?blue:i==1?red:gold;
                var p=V(-108.5f,y,68+i*1.54f);
                Orb(p+V(0,.29f,0),V(1.38f,.68f,1.24f),fabric);
                Orb(p+V(-.38f,.55f,0),V(.78f,1.06f,1.17f),fabric);
                Box("Пуф",p+V(0,.23f,0),V(1,.46f,.95f),fabric);
            }
            Box("Экран проектора",V(-95.75f,y+1.6f,66.18f),V(3.14f,1.86f,.12f),slate);
            Picture("Проекция",V(-95.75f,y+1.6f,66.25f),Yaw(0),3.02f,1.74f,reading);
            // 3–6. Recess at the junction, dark mural around the gallery portal.
            Box("Стена у галереи",V(-92.75f,y+1.7f,8),V(9.5f,H,.18f),navy);
            Box("Возврат у галереи",V(-97.5f,y+1.7f,10.5f),V(.18f,H,5),ivoryPaint);
            BetaGallery(y);
            for(int i=0;i<3;i++)
            {
                Detail(V(-105,y+.015f,9.67f+i*1.33f),V(9,.023f,1.33f),galleryStone);
                Lamp(V(-102-i*3,y+3.13f,11),true);
            }
        }

        static void BetaGallery(float y)
        {
            // Doorway to the return flight beside the service window.
            Box("Стена лестницы Б",V(-97.5f,y+1.7f,1.05f),V(.18f,H,2.1f),ivoryPaint);
            Box("Косяк лестницы Б",V(-97.5f,y+1.7f,3.95f),V(.18f,H,.1f),ivoryPaint);
            Box("Над дверью Б",V(-97.5f,y+2.87f,3),V(.18f,1.06f,1.8f),ivoryPaint);
            HingedDoor.Create(root,V(-97.5f,y,3),Yaw(90),1.8f,2.34f,.08f,silver,metal,"stairs-B-2",false,false,heavy:true);
            var hand=Mat(Color.white);
            hand.mainTexture=Resources.Load<Texture2D>("BetaHand");
            var crop=new Rect(.30f,.372f,.306f,.296f);
            foreach(int side in Both)
            {
                float width=side<0?.77f:1.41f;
                float z=side<0?4+width/2:8-width/2;
                Box("Простенок галереи Б",V(-97.5f,y+1.7f,z),V(.2f,H,width),navy);
                Detail(V(-97.5f,y+1.2f,5.68f+side*.91f),V(.26f,2.4f,.095f),porcelain);
                Detail(V(-88.12f,y+1.25f,6+side*1.26f),V(.16f,2.5f,.56f),porcelain);
            }
            Box("Портал галереи Б",V(-97.5f,y+2.9f,5.68f),V(.2f,1,1.82f),navy);
            Detail(V(-97.5f,y+2.4f,5.68f),V(.26f,.11f,1.93f),porcelain);
            Detail(V(-97.63f,y+2.65f,5.68f),V(.065f,.3f,.83f),emergency);
            Sign("ВЫХОД",V(-97.68f,y+2.65f,5.68f),.146f,Yaw(90),Color.white);
            Picture("Кибернетика",V(-97.393f,y+1.54f,7.3f),Yaw(90),1.315f,2.96f,hand,crop);
            var saved=frame;
            var chalk=Mat(new Color(.022f,.023f,.033f));
            var hex=new Mesh();
            var vertices=new Vector3[6];
            for(int j=0;j<6;j++)
                vertices[j]=V(Mathf.Cos(j*Mathf.PI/3),Mathf.Sin(j*Mathf.PI/3),0);
            hex.vertices=vertices;
            hex.triangles=new[]{0,1,2,0,2,3,0,3,4,0,4,5};
            hex.RecalculateNormals();
            // The arc is tangent to the central panel and meets both jambs.
            const float radius=15.6f;
            for(int i=-8;i<=8;i++)
            {
                float angle=i*.0364f;
                frame=Matrix4x4.TRS(V(-92.75f+radius*Mathf.Sin(angle),y,4.14f+radius*(1-Mathf.Cos(angle))),
                    Yaw(-angle*Mathf.Rad2Deg),Vector3.one);
                Box("Дуга галереи",V(0,1.7f,0),V(.577f,H,.14f),navy);
                for(int j=0;j<4;j++)
                {
                    float h=1.46f+.87f*Mathf.Sin(angle*15+j*.34f);
                    float next=1.46f+.87f*Mathf.Sin((angle+.0364f)*15+j*.34f);
                    Rail(V(-.284f,h,.078f),V(.284f,next,.078f),.012f,j<2?steelBlue:blue);
                    Orb(V(-.28f,h,.086f),V(.052f,.052f,.024f),ice);
                }
                if(Mathf.Abs(i)<=4)
                    for(int j=0;j<2;j++)
                    {
                        var matrix=frame*Matrix4x4.Translate(V(0,.84f+j*.67f+(i%2==0?.33f:0),.102f));
                        QueueGeometry(hex,matrix*Matrix4x4.Scale(V(.375f,.375f,1)),steelBlue,detailLayer);
                        QueueGeometry(hex,matrix*Matrix4x4.TRS(V(0,0,.005f),Yaw(0),V(.36f,.36f,1)),chalk,detailLayer);
                    }
                if(i==6 || i== -7)
                    Picture("Принт руки",frame.MultiplyPoint3x4(V(0,1.55f,.13f)),frame.rotation,1.42f,2.77f,hand,crop);
            }
            frame=saved;
            Sign("Оставь свой след...",V(-92.75f,y+2.58f,4.37f),.285f,Yaw(180),Color.white);
            for(int i=0;i<3;i++)
                Detail(V(-95.91f+i*3.165f,y+.012f,6),V(3.164f,.023f,3.88f),galleryStone);
            foreach(float z in new[]{8.58f,9.61f,12.41f})
            {
                Detail(V(-97.625f,y+1.53f,z),V(.08f,2.14f,.87f),wood);
                Detail(V(-97.678f,y+1.53f,z),V(.038f,2.03f,.77f),oakPanel);
                Orb(V(-97.722f,y+1.45f,z+.31f),V(.058f,.056f,.056f),metal);
            }
            Detail(V(-97.65f,y+1.52f,10.99f),V(.125f,2.22f,1.72f),red);
            for(int i=0;i<8;i++)
                for(int j=0;j<14;j++)
                    Orb(V(-97.72f,y+.62f+j*.13f,11.76f-i*.068f),V(.019f,.05f-i*.005f,.05f-i*.005f),ice);
            Sign("ЗАРЯДИСЬ ЭНЕРГИЕЙ",V(-97.74f,y+1.97f,10.88f),.114f,Yaw(90),Color.white);
            Sign("НИЯУ МИФИ",V(-97.74f,y+1.81f,10.88f),.118f,Yaw(90),Color.white);
            Box("Скамья для зарядки",V(-97.91f,y+.22f,10.99f),V(.56f,.44f,1.74f),blue);
            Detail(V(-97.91f,y+.47f,10.99f),V(.59f,.06f,1.77f),porcelain);
            Detail(V(-98.2f,y+.36f,10.99f),V(.04f,.106f,.18f),porcelain);
        }
    }
}
