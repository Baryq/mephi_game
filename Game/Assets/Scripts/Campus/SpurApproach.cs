using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        const float FoyerY=CampusLayout.SpurLevel, FoyerZ=-7.45f;
        const float SpurTread=.34f, SpurFlight=CampusLayout.SpurSteps*SpurTread;
        const float AisleY=FoyerY-.16f, ExitY=-.32f;
        static Material spurSteps,foyerTiles,aisleTiles;

        static void SpurTileMaterials()
        {
            spurSteps=new Material(paths[5]){mainTextureScale=V2(.75f,.15f)};
            foyerTiles=new Material(paths[5]){mainTextureScale=V2(5,1.3f)};
            aisleTiles=new Material(paths[5]){mainTextureScale=V2(.5f,3.7f)};
        }

        // Start is the top edge of a flight running towards local -Z.
        static void SpurFlightDown(float x,float width,float start,string name,int steps=CampusLayout.SpurSteps)
        {
            for(int i=0;i<steps;i++)
            {
                float y=-.16f*(i+1),z=start-(i+.5f)*SpurTread;
                Box(name,V(x,y-.092f,z),V(width,.184f,SpurTread),spurSteps);
                if(i<steps-1)
                    Detail(V(x,y+.004f,z-SpurTread/2+.028f),V(width-.03f,.008f,.042f),metal);
            }
        }

        // Photos 10, 27, 28. World coordinates here, before the room frame is applied.
        static void SpurGallery(float x)
        {
            const float top=CampusLayout.SpurTop, back=CampusLayout.SpurBack;
            SpurFlightDown(x,2.88f,top,"Спуск в предхолл");
            Slab(x-1.5f,x+1.5f,back,top-SpurFlight,FoyerY,paths[5]);
            Detail(V(x,.03f,top+.034f),V(2.82f,.014f,.066f),metal);
            foreach(int s in Both)
            {
                float u=x+s*1.5f;
                Box("Цоколь перехода",V(u,-.28f,back+1.5f),V(.23f,1.56f,3),hallPlaster);
                Box("Нижняя обвязка",V(u,.065f,(top+58)/2),V(.2f,.37f,58-top),limestone);
                Box("Остекление перехода",V(u,1.67f,(back+58)/2),V(.036f,2.94f,58-back),EntranceGlass);
                Box("Верхняя обвязка",V(u,3.15f,(back+58)/2),V(.18f,.18f,58-back),hallPlaster);
                for(int i=0;i<=8;i++)
                {
                    float z=back+i*1.6f;
                    Detail(V(u,1.67f,z),V(.16f,2.94f,.065f),chairMat);
                    if(i<8) Detail(V(u+s*.063f,1.68f,z+.8f),V(.056f,2.88f,.055f),ice);
                }
                Sill(V(u,.527f,back+1.5f),V(.55f,.06f,3),limestone);
                Detail(V(u-s*.18f,1.08f,(top+58)/2),V(.12f,.098f,58-top),wood);
                foreach(float y in new[]{.33f,.56f})
                    Detail(V(u-s*.19f,y,(top+58)/2),V(.095f,.097f,58-top),ice);
                Detail(V(u-s*.23f,.025f,(top+58)/2),V(.18f,.014f,58-top),slate);
                Detail(V(u-s*.32f,1.14f,back+.09f),V(.31f,4.2f,.22f),ivoryPaint);
            }
            Detail(V(x,3.18f,(back+58)/2),V(3,.07f,58-back),ivoryPaint);
            Detail(V(x,3.109f,(back+58)/2),V(.083f,.076f,58-back),ice);
            Detail(V(x,2.38f,back+.12f),V(2.4f,1.58f,.26f),ivoryPaint);
        }

        static void SpurApproach(RoomPlan room)
        {
            float h=room.Height;
            const float landing=4.98f;
            // Keep the entire front platform at gallery height. The slab under the
            // seating block also closes the riser faces along the two lower aisles.
            Slab(-TierEdge,TierEdge,-9,-5.9f,FoyerY,foyerTiles);
            Box("Основание амфитеатра",V(0,FoyerY/2,(-5.9f+landing)/2),
                V(2*TierEdge,-FoyerY,5.9f+landing),cream);
            Slab(-TierEdge,TierEdge,landing,9,0,parquet);
            Box("Цоколь сцены",V(0,-.74f,(landing+9)/2),V(2*TierEdge,1.12f,9-landing),limestone);
            Box("Цоколь фойе",V(0,-1.22f,-7.45f),V(2*TierEdge,.16f,3.1f),limestone);
            Detail(V(0,.01f,4.61f),V(14.55f,.02f,.74f),aisleFloor);

            Box("Перемычка над входом",V(0,(h+1.6f)/2,-9),V(2.68f,h-1.6f,.18f),buffBrick);
            Box("Потолок предхолла",V(0,2.22f,FoyerZ),V(2*TierEdge,.72f,3.1f),ivoryPaint);
            Detail(V(0,.44f,-5.934f),V(2*TierEdge,2.8f,.064f),cream);
            Detail(V(0,2.2f,-8.89f),V(17.8f,.73f,.04f),cream);
            Detail(V(0,1.685f,FoyerZ),V(.034f,.35f,.034f),silver);
            Lamp(V(0,1.51f,FoyerZ),false);
            foreach(int s in Both)
            {
                Box("Стена предхолла",V(s*5.17f,(h+FoyerY)/2,-9),V(7.66f,h-FoyerY,.18f),buffBrick);
                Detail(V(s*5.17f,.44f,-8.89f),V(7.66f,2.8f,.045f),cream);
                Lamp(V(s*4.52f,1.81f,FoyerZ),false);
                SpurSideDoor(room,s);
                SpurSidePassage(s,landing);
            }
            // Flush cabinet fronts and the blue vertical marker visible from the gallery.
            for(int j=-7;j<=7;j++)
            {
                float x=j*.706f;
                Detail(V(x,.19f,-6.02f),V(.695f,2.16f,.12f),paper);
                Detail(V(x+.272f,.115f,-6.103f),V(.029f,.162f,.054f),bronze);
            }
            Detail(V(0,.34f,-6.139f),V(.85f,2.07f,.055f),navy);
            Detail(V(0,1.273f,-6.175f),V(.71f,.032f,.018f),gold);
            Sign("МИФИ",V(0,.96f,-6.18f),.145f,Yaw(0),paper.color);
            Sign(room.Number,V(0,.39f,-6.18f),.187f,Yaw(0),Color.white);
            Sign("<        >",V(0,-.17f,-6.18f),.116f,Yaw(0),Color.white);
            SpurYardFacade(room);
        }

        static void SpurSideDoor(RoomPlan room,int s)
        {
            var saved=frame;
            frame*=Matrix4x4.TRS(V(s*CampusLayout.SpurDoorX,FoyerY,FoyerZ),Yaw(s*90),Vector3.one);
            foreach(int edge in Both)
            {
                Box("Простенок предхолла",V(edge*1.08f,1.41f,0),V(.94f,2.82f,.16f),cream);
                Detail(V(edge*.638f,1.1f,0),V(.077f,2.2f,.228f),walnut);
                Detail(V(edge*1.07f,.07f,0),V(.85f,.14f,.22f),slate);
            }
            Box("Перемычка двери",V(0,2.51f,0),V(1.22f,.62f,.16f),cream);
            Detail(V(0,2.21f,0),V(1.35f,.078f,.228f),walnut);
            Detail(V(0,2.486f,-.1f),V(.86f,.288f,.048f),navy);
            Sign(room.Number,V(0,2.49f,-.134f),.144f,Yaw(0),Color.white);
            Detail(V(0,2.486f,.1f),V(.86f,.288f,.048f),emergency);
            Sign("КОРПУС Г",V(0,2.49f,.134f),.108f,Yaw(180),Color.white);
            HingedDoor.Create(root,frame.MultiplyPoint3x4(Vector3.zero),frame.rotation,
                1.2f,2.18f,.08f,oakPanel,metal,"room-"+room.Number+(s<0?"-left":""),false,false);
            frame=saved;
        }

        static void SpurSidePassage(int s,float landing)
        {
            float width=9-TierEdge,x=s*(9-width/2),foot=landing-SpurFlight-SpurTread;
            Slab(x-width/2,x+width/2,-9,foot,AisleY,aisleTiles);
            Detail(V(s*(TierEdge-.026f),FoyerY+.006f,FoyerZ),V(.052f,.012f,2.96f),honeyOak);
            SpurFlightDown(x,width,landing,"Подъём к доске",CampusLayout.SpurSteps+1);
            Slab(x-width/2,x+width/2,landing,6.65f,0,parquet);
            Slab(x-width/2,x+width/2,6.65f,7.12f,ExitY/2,spurSteps);
            Slab(x-width/2,x+width/2,7.12f,9,ExitY,aisleTiles);
            Box("Цоколь под витражом",V(s*8.94f,-.65f,0),V(.15f,1.32f,18),cream);
            foreach(float edge in new[]{6.65f,7.12f})
                Detail(V(x,(edge<7?0:ExitY/2)+.004f,edge-.029f),V(width-.08f,.008f,.052f),slate);

            Box("Откос у входа",V(x,AisleY+.08f,-8.93f),V(width,.16f,.14f),cream);
            Box("Борт выхода",V(s*TierEdge,ExitY/2,7.82f),V(.11f,-ExitY,2.36f),cream);
            float rail=s*8.72f;
            for(int i=0;i<3;i++)
            {
                float y=.37f+i*.34f;
                var mat=i==2?honeyOak:ice;
                Rail(V(rail,y+AisleY,-8.88f),V(rail,y+AisleY,foot),.077f,mat);
                Rail(V(rail,y+AisleY,foot),V(rail,y,landing),.077f,mat);
                Rail(V(rail,y,landing),V(rail,y,6.65f),.077f,mat);
                Rail(V(rail,y,6.65f),V(rail,y+ExitY,7.59f),.077f,mat);
                Rail(V(rail,y+ExitY,7.59f),V(rail,y+ExitY,8.85f),.077f,mat);
            }
            foreach(float z in new[]{-7.5f,-4.5f,-1.5f,1.5f,foot,landing,7.5f})
                Detail(V(rail,.52f+(z<=foot?AisleY:z>7?ExitY:0),z),V(.061f,1.05f,.061f),metal);
            // The higher stair parapet must continue to the lower floor along the aisle.
            Box("Откос прохода",V(s*7.343f,AisleY/2,-.46f),V(.074f,-AisleY,10.88f),cream);
            Detail(V(s*TierEdge,2.29f,FoyerZ),V(.126f,.55f,3.1f),cream);
        }

        // Photo 38. Both single leaves open out towards the alley, in line with the aisles.
        static void SpurYardFacade(RoomPlan room)
        {
            float h=room.Height;
            const float axis=CampusLayout.SpurAisleX, half=.61f, lintel=2.23f+ExitY;
            void Pier(float x,float w,float y,float height)
            {
                Box("Стена со двора",V(x,y,8.94f),V(w,height,.12f),buffBrick);
                Detail(V(x,y,8.855f),V(w,height,.05f),cream);
            }
            Pier(0,(axis-half)*2,h/2,h);
            Detail(V(0,1.14f,9.016f),V((axis-half)*2,2.28f,.026f),hallPlaster);
            Detail(V(0,.14f,9.038f),V((axis-half)*2,.28f,.03f),slate);
            Detail(V(0,h-.84f,9.018f),V(14.4f,.42f,.042f),chairMat);
            for(int i=-2;i<=2;i++)
                Detail(V(0,h-.84f+.084f*i,9.05f),V(14.4f,.029f,.05f),metal);
            foreach(int s in Both)
            {
                float x=s*axis, outer=9-axis-half;
                Pier(s*(9-outer/2),outer,(h+ExitY)/2,h-ExitY);
                Pier(s*(axis-half-.06f),.12f,ExitY/2,-ExitY);
                Pier(x,2*half,(h+lintel)/2,h-lintel);
                foreach(int edge in Both)
                    Detail(V(x+edge*half,(lintel+ExitY)/2,8.94f),V(.067f,lintel-ExitY,.264f),slate);
                Detail(V(x,lintel,8.94f),V(1.3f,.074f,.264f),slate);
                Detail(V(x,2.476f,8.774f),V(.81f,.263f,.065f),emergency);
                Sign("ВЫХОД",V(x,2.48f,8.734f),.132f,Yaw(0),Color.white);
                HingedDoor.Create(root,frame.MultiplyPoint3x4(V(x,ExitY,8.94f)),frame.rotation,
                    1.18f,2.21f,.08f,slate,metal,"yard-"+room.Number+(s<0?"-left":"-right"),false,false,heavy:true);
                Detail(V(x,2.45f,9.66f),V(1.91f,.127f,1.43f),slate);
                Detail(V(x,2.535f,9.66f),V(1.94f,.054f,1.46f),limestone);
                Detail(V(x,2.367f,9.65f),V(.74f,.042f,.186f),glow);
                Detail(V(x,2.89f,9.046f),V(.89f,.33f,.068f),navy);
                Sign(room.Number,V(x,2.9f,9.09f),.16f,Yaw(180),Color.white);
                Slab(x-.96f,x+.96f,9,10.48f,ExitY,stone);
                Box("Цоколь выхода",V(x,-1.15f,9.74f),V(1.92f,1.3f,1.48f),limestone);
                Box("Под площадкой",V(s*(9+TierEdge)/2,-.25f,5.815f),V(9-TierEdge,.14f,1.67f),limestone);
                Box("Цоколь прохода",V(s*(9+TierEdge)/2,-.81f,6.99f),V(9-TierEdge,.98f,4.02f),limestone);
                EntranceFlight(x,10.48f,1.92f,.32f,ExitY,8);
            }
        }
    }
}
