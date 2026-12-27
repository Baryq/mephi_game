using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material cream,deskOak,benchOak,honeyOak,blackEnamel,greenBoards,projection,aisleFloor;
        static Material soffit,reflector,curtainGlass,blinds,diffuser,contactShade;
        const int SpurRows=13;
        const float SpurRise=.26f, FirstTier=5.1f, TierEdge=7.32f;

        static void SpurHallMaterials()
        {
            SpurTileMaterials();
            cream=new Material(hallPlaster){color=new Color(1.16f,1.04f,.77f)};
            deskOak=new Material(wood){color=new Color(.78f,.6f,.37f),mainTextureScale=V2(5,.36f)};
            benchOak=new Material(wood){color=new Color(.53f,.34f,.165f),mainTextureScale=V2(1,.32f)};
            honeyOak=new Material(wood){color=new Color(1.06f,.87f,.49f)};
            aisleFloor=new Material(parquet){mainTextureScale=V2(4,.25f)};
            blackEnamel=Mat(new Color(.054f,.055f,.065f));
            blackEnamel.SetFloat("_Glossiness",.13f);
            curtainGlass=new Material(Resources.Load<Shader>("Shaders/SpurGlass"));
            contactShade=new Material(Resources.Load<Shader>("Shaders/SpurContact"));
            var bounce=Resources.Load<Shader>("Shaders/SpurDiffuse");
            Material Diffuse(float r,float g,float b) => new Material(bounce){color=new Color(r,g,b)};
            soffit=Diffuse(.79f,.77f,.725f);
            reflector=Diffuse(.595f,.61f,.65f);
            projection=Diffuse(.98f,.99f,1);
            blinds=Diffuse(.78f,.8f,.84f);
            diffuser=Diffuse(1.13f,1.19f,1.22f);
            greenBoards=Mat(Color.white);
            greenBoards.SetFloat("_Glossiness",.16f);

            // Arc-shaped traces of a damp eraser, spread across the three panels.
            const int w=1536,h=256;
            var map=new Texture2D(w,h,TextureFormat.RGB24,true);
            var pixels=new Color32[w*h];
            var rng=new System.Random(100);
            Color green=new Color(.18f,.435f,.348f);
            for(int j=0;j<h;j++) for(int i=0;i<w;i++)
                pixels[j*w+i]=green*(.91f+.19f*Mathf.PerlinNoise(i*.018f,j*.022f)+.05f*(float)rng.NextDouble());
            for(int k=0;k<85;k++)
            {
                int x=rng.Next(w),y=rng.Next(h),radius=rng.Next(52,135);
                float start=rng.Next(628)*.01f, arc=rng.Next(65,210)*.01f;
                for(int line=0;line<32;line++)
                {
                    float r=radius+line, alpha=.003f+.042f*(float)rng.NextDouble();
                    for(int t=0;t<270;t++)
                    {
                        float a=start+t*arc/270;
                        int u=x+(int)(r*Mathf.Cos(a)),v=y+(int)(.64f*r*Mathf.Sin(a));
                        if(u<0 || u>=w || v<0 || v>=h) continue;
                        int i=u+w*v;
                        pixels[i]=Color.Lerp(pixels[i],Color.white,alpha*Mathf.Sin(t*Mathf.PI/270));
                    }
                }
            }
            map.SetPixels32(pixels); map.Apply(true,true);
            greenBoards.mainTexture=map;
        }

        // Local +Z runs from the sunken foyer towards the board and the courtyard.
        static void SpurHall(RoomPlan r)
        {
            float h=r.Height;
            SpurApproach(r);
            Box("Крыша амфитеатра",V(0,h+.23f,0),V(18.14f,.22f,18.22f),buffBrick);
            Detail(V(0,(h+2.55f)/2,-8.89f),V(17.8f,h-2.55f,.04f),cream);
            foreach(int s in Both)
            {
                Box("Витраж аудитории",V(s*8.95f,3,0),V(.04f,6,18),curtainGlass);
                for(int i=0;i<=12;i++)
                    Detail(V(s*8.94f,3,9-i*1.5f),V(.16f,6.16f,i%3==0?.106f:.058f),chairMat);
                foreach(float y in new[]{.08f,1.97f,3.98f,5.97f})
                    Detail(V(s*8.94f,y,0),V(.17f,.095f,18),chairMat);
                Detail(V(s*8.74f,5.79f,6.61f),V(.24f,.21f,4.54f),porcelain);
                for(int i=0;i<3;i++)
                {
                    float drop=s<0?4.72f:.68f;
                    float z=8.23f-1.5f*i;
                    Detail(V(s*8.72f,5.74f-drop/2,z),V(.031f,drop,1.46f),blinds);
                    Detail(V(s*8.72f,5.74f-drop,z),V(.045f,.055f,1.46f),ice);
                }
                for(int i=-1;i<=1;i++) AddWindowLight(V(s*7.9f,2.88f,i*5.2f));
            }
            detailLayer=Furnishings;
            SpurCeiling(h);
            SpurPlatform();
            SpurSeating();
            detailLayer=0;
        }

        static void SpurCeiling(float h)
        {
            Detail(V(0,h+.09f,0),V(18,.14f,18),ivoryPaint);
            Detail(V(0,h-.04f,8.02f),V(17.88f,.12f,1.78f),soffit);
            Detail(V(0,h-.24f,8.07f),V(12.4f,.29f,1.55f),soffit);
            for(int i=-5;i<=5;i++)
            {
                float x=i*1.62f;
                Detail(V(x,h-.04f,-.89f),V(1.06f,.12f,16.04f),soffit);
                if(i==5) break;
                x+=.81f;
                for(int j=0;j<20;j++)
                {
                    float z=-8.49f+j*.8f;
                    bool lit=j<8 && j%3!=2;
                    Detail(V(x,h-.006f,z),V(.56f,.03f,.79f),lit?diffuser:j%4==2?chairMat:reflector);
                    Detail(V(x,h-.044f,z+.39f),V(.56f,.075f,.024f),soffit);
                    if(j%4==2) for(int k=-3;k<=3;k++)
                        Detail(V(x,h-.028f,z+k*.093f),V(.52f,.025f,.022f),reflector);
                }
            }
            foreach(int s in Both)
            {
                float x=s*2.03f;
                Detail(V(x,h-.36f,-.75f),V(.046f,.72f,.046f),metal);
                Detail(V(x,h-.76f,-.75f),V(.52f,.18f,.41f),reflector);
                Orb(V(x+s*.11f,h-.76f,-.54f),V(.15f,.15f,.13f),blackEnamel);
                for(int i=0;i<7;i++) Detail(V(x-s*.19f,h-.76f,-.89f+i*.042f),V(.15f,.087f,.016f),silver);
            }
            for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++)
            {
                var go=new GameObject("Свет амфитеатра");
                go.transform.SetParent(root);
                go.transform.position=frame.MultiplyPoint3x4(V(i*5, j<0?5.25f:4.39f, j*5.83f));
                var l=go.AddComponent<Light>();
                l.range=9.6f; l.intensity=j<0?1.33f:j==0?1.52f:2.56f;
                l.color=j<=0?new Color(.88f,.95f,1):new Color(1,.975f,.92f);
                RegisterLight(l);
            }
        }

        static void SpurPlatform()
        {
            Detail(V(0,1.58f,8.782f),V(10.21f,1.47f,.085f),ice);
            Detail(V(0,1.58f,8.73f),V(10.14f,1.4f,.032f),greenBoards);
            for(int i=-1;i<=1;i++)
            {
                float x=i*3.39f;
                Detail(V(x,.855f,8.65f),V(1.47f,.045f,.22f),ice);
                Detail(V(x+.24f,.89f,8.61f),V(.11f,.026f,.026f),porcelain);
            }
            foreach(int s in Both)
            {
                Detail(V(s*1.695f,1.58f,8.702f),V(.032f,1.42f,.036f),ice);
                foreach(float y in new[]{.89f,2.27f})
                    Detail(V(s*1.695f,y,8.679f),V(.08f,.055f,.022f),metal);
                float x=s*2.08f;
                Detail(V(x,4.01f,8.41f),V(3.82f,2.89f,.103f),blackEnamel);
                Detail(V(x,4.01f,8.351f),V(3.7f,2.77f,.022f),projection);
                foreach(int edge in Both)
                    Rail(V(x+edge*1.68f,2.54f,8.79f),V(x+edge*1.68f,2.68f,8.41f),.055f,silver);
                x=s*6.86f;
                Detail(V(x,4.43f,8.52f),V(.11f,.12f,.62f),blackEnamel);
                Rail(V(x,4.1f,8.81f),V(x,4.43f,8.28f),.052f,blackEnamel);
                var save=frame;
                frame*=Matrix4x4.TRS(V(x,4.83f,8.28f),Quaternion.Euler(-10,s*23,0),Vector3.one);
                Detail(Vector3.zero,V(.58f,.86f,.51f),blackEnamel);
                Detail(V(0,.255f,-.265f),V(.34f,.18f,.035f),chairMat);
                Orb(V(0,-.116f,-.256f),V(.416f,.416f,.035f),chairMat);
                Detail(V(.14f,-.36f,-.266f),V(.05f,.04f,.02f),copper);
                frame=save;
                Detail(V(s*5.56f,1.55f,8.805f),V(.19f,.11f,.03f),ice);
            }
            foreach(int s in Both)
            {
                float x=s*1.06f;
                Box("Демонстрационный стол",V(x,.8f,7.14f),V(2.115f,.09f,.91f),honeyOak);
                Box("Панель стола",V(x,.418f,6.76f),V(2.1f,.75f,.07f),honeyOak);
                foreach(int edge in Both)
                    Detail(V(x+edge*.99f,.41f,7.14f),V(.066f,.79f,.84f),deskOak);
                Detail(V(x,.135f,6.714f),V(2.1f,.13f,.043f),deskOak);
            }
            Detail(V(-.47f,.025f,7.14f),V(6.26f,.002f,1.74f),contactShade);
            Box("Кафедра",V(-2.61f,.41f,7.18f),V(.95f,.8f,.78f),honeyOak);
            Detail(V(-2.61f,.914f,7.21f),V(.73f,.16f,.48f),silver,Quaternion.Euler(14,0,0));
            Detail(V(-2.61f,1.004f,7.23f),V(.59f,.015f,.37f),slate,Quaternion.Euler(14,0,0));
            SpurChair(-2.56f,8.15f,honeyOak);

            // Upright piano with a raised fallboard, seven octaves and two pedals.
            const float piano=-6.28f;
            Detail(V(piano,.025f,8.29f),V(2.25f,.002f,1.22f),contactShade);
            Box("Пианино",V(piano,.65f,8.47f),V(1.61f,1.28f,.47f),benchOak);
            Detail(V(piano,1.3f,8.45f),V(1.66f,.052f,.54f),benchOak);
            Detail(V(piano,.98f,8.148f),V(1.46f,.36f,.063f),deskOak,Quaternion.Euler(12,0,0));
            Detail(V(piano,.736f,8.09f),V(1.61f,.094f,.34f),benchOak);
            for(int i=0;i<52;i++)
            {
                float x=piano+(i-25.5f)*.027f;
                Detail(V(x,.796f,8.023f),V(.025f,.034f,.17f),porcelain);
                if(i%7!=1 && i%7!=4 && i<51)
                    Detail(V(x+.0135f,.822f,8.058f),V(.016f,.038f,.099f),blackEnamel);
            }
            foreach(int s in Both)
            {
                Detail(V(piano+s*.758f,.44f,8.06f),V(.086f,.82f,.205f),benchOak);
                Detail(V(piano+s*.064f,.09f,8.145f),V(.055f,.033f,.23f),gold);
            }
            SpurChair(piano,7.46f,honeyOak);
        }

        static void SpurChair(float x,float z,Material timber)
        {
            Detail(V(x,.027f,z),V(.91f,.002f,.83f),contactShade);
            Box("Стул",V(x,.47f,z),V(.43f,.042f,.42f),timber);
            Detail(V(x,.82f,z-.19f),V(.43f,.16f,.033f),timber);
            foreach(int s in Both)
            {
                Detail(V(x+s*.18f,.42f,z-.185f),V(.028f,.83f,.028f),metal);
                Detail(V(x+s*.18f,.24f,z+.185f),V(.028f,.47f,.028f),metal);
            }
        }

        static void SpurSeating()
        {
            float top=(SpurRows-1)*SpurRise;
            Box("Верхняя площадка",V(0,top-.09f,-8.4f),V(TierEdge*2,.18f,1),aisleFloor);
            for(int row=0;row<SpurRows;row++)
            {
                float y=row*SpurRise,z=FirstTier-row-.5f;
                // Two treads and the upper landing bridge the lower foyer.
                float bottom=row>=SpurRows-2?2.54f:0;
                if(row>0)
                    Box("Ступень амфитеатра",V(0,(y+bottom)/2,z),V(TierEdge*2,y-bottom,1),aisleFloor);
                foreach(int s in Both)
                {
                    float x=s*TierEdge;
                    Box("Борт лестницы",V(x,(y+bottom+.84f)/2,z),V(.13f,y+.84f-bottom,1),cream);
                    if(row>0)
                        Detail(V(s*6.62f,y+.006f,z+.46f),V(1.25f,.014f,.073f),honeyOak);
                }
                float desk=z+.29f,seat=z-.218f;
                Detail(V(0,y+(row==0?.024f:.004f),z),V(12.88f,.002f,.998f),contactShade);
                Box("Парта",V(0,y+.794f,desk),V(12,.054f,.389f),deskOak);
                Box("Щит парты",V(0,y+.471f,desk+.157f),V(12,.592f,.05f),benchOak);
                Box("Скамья",V(0,y+.446f,seat),V(12,.031f,.351f),benchOak);
                for(int j=0;j<20;j++)
                {
                    float x=(j-9.5f)*.6f;
                    Detail(V(x,y+.463f,seat),V(.59f,.037f,.36f),benchOak);
                    Detail(V(x,y+.736f,seat-.19f),V(.593f,.276f,.045f),benchOak,Quaternion.Euler(-7,0,0));
                }
                for(int j=0;j<=10;j++)
                {
                    float x=(j-5)*1.194f;
                    Detail(V(x,y+.045f,z),V(.048f,.061f,.93f),chairMat);
                    Detail(V(x,y+.394f,desk+.105f),V(.04f,.75f,.055f),chairMat);
                    Detail(V(x,y+.394f,seat-.176f),V(.04f,.74f,.043f),chairMat);
                    Detail(V(x,y+.401f,seat),V(.042f,.062f,.43f),chairMat);
                    Detail(V(x,y+.471f,desk+.185f),V(.009f,.59f,.008f),bronze);
                    foreach(float dy in new[]{.31f,.685f})
                        Detail(V(x,y+dy,desk+.194f),V(.021f,.021f,.011f),silver);
                }
            }
            foreach(int s in Both)
            {
                float x=s*TierEdge;
                float angle=Mathf.Atan(SpurRise);
                Detail(V(x,top/2+.92f,-1.4f),V(.142f,.52f,13/Mathf.Cos(angle)),cream,Quaternion.Euler(angle*Mathf.Rad2Deg,0,0));
                Rail(V(x,1.07f,FirstTier),V(x,top+1.33f,-7.9f),.093f,honeyOak);
                Box("Борт площадки",V(x,top+.645f,-8.4f),V(.14f,1.29f,1),cream);
                Detail(V(x,top+1.33f,-8.4f),V(.095f,.095f,1),honeyOak);
                // Keep the turn at the top of the side stairs clear.
                for(int i=0;i<3;i++)
                    Box("Ограждение у витража",V(x,.38f+i*.34f,7.74f),V(.09f,.078f,2.16f),honeyOak);
                Detail(V(x,.54f,6.67f),V(.105f,1.08f,.105f),honeyOak);
            }
            foreach(float y in new[]{4.08f,5.11f})
            {
                Detail(V(0,y+.46f,-8.78f),V(16.6f,.054f,.054f),ice);
                for(int i=0;i<6;i++)
                {
                    float x=(i-2.5f)*2.89f;
                    Detail(V(x,y,-8.76f),V(1.25f,.77f,.112f),silver);
                    for(int j=-5;j<=5;j++)
                        Detail(V(x+j*.115f,y,-8.665f),V(.078f,.832f,.165f),porcelain);
                }
            }
        }
    }
}
