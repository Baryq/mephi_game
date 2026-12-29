using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static Material skyPaint,poolPaint,parquet,chalk,lectureGlass,acoustic,shade,ivoryPaint,
            stairGreen,railGreen,emergency,neon,oakPanel;
        static Material[] campusPhotos;

        static void MainSurveyMaterials()
        {
            skyPaint=Mat(new Color(.73f,.885f,.94f));
            poolPaint=Mat(new Color(.39f,.755f,.90f));
            parquet=Surface("wooden_floor_01",V2(4,2));
            chalk=Mat(new Color(.036f,.205f,.18f));
            lectureGlass=Mat(new Color(.49f,.625f,.74f),true);
            acoustic=Surface("night_ceiling",V2(2.4f,1.3f));
            shade=Mat(new Color(.72f,.79f,.81f));
            ivoryPaint=Mat(new Color(.82f,.79f,.74f));
            stairGreen=Mat(new Color(.68f,.89f,.56f));
            railGreen=Mat(new Color(.12f,.56f,.31f));
            emergency=Mat(new Color(.05f,.44f,.24f),true);
            neon=Mat(new Color(.97f,.075f,.036f),true);
            oakPanel=new Material(wood){color=new Color(.64f,.43f,.28f)};
            SpurHallMaterials();
            LabMaterials();
            campusPhotos=new Material[10];
            for(int i=0;i<campusPhotos.Length;i++)
                campusPhotos[i]=Surface("Gallery"+i,Vector2.one);
        }

        // Photos 53–54, 58. The wide white mounts contain views of the campus.
        static void HallExhibition(RoomPlan room)
        {
            float z=-room.Depth/2,free=2*room.DoorOffset-2.1f;
            Detail(V(0,2.88f,z-.16f),V(room.Width,.125f,.14f),ice);
            Detail(V(0,2.76f,z-.13f),V(room.Width,.022f,.045f),silver);
            int id=int.Parse(room.Number.Substring(2));
            if(id==404 || id==405)
            {
                Detail(V(-1.85f,1.18f,z-.115f),V(.84f,2.36f,.044f),silver);
                Detail(V(-1.85f,1.18f,z-.15f),V(.8f,2.33f,.03f),ivoryPaint);
                Detail(V(-2.16f,1.11f,z-.21f),V(.033f,.14f,.08f),gold);
                Detail(V(1.33f,.46f,z-.14f),V(.14f,.12f,.06f),ice);
                return;
            }
            if(id==403)
            {
                free-=3.9f;
                for(int k=0;k<2;k++)
                {
                    float x=room.Width/2-3.04f-k*.85f;
                    Detail(V(x,1.22f,z-.134f),V(.85f,2.44f,.039f),silver);
                    Detail(V(x,1.22f,z-.156f),V(.81f,2.39f,.026f),ivoryPaint);
                    Detail(V(x-.29f,1.15f,z-.19f),V(.038f,.17f,.044f),gold);
                }
            }
            int cols=Mathf.Clamp(Mathf.FloorToInt(free/1.26f),3,8);
            for(int col=0;col<cols;col++)
            for(int row=0;row<2;row++)
            {
                float u=(col-(cols-1)*.5f)*1.25f-(id==403?1.57f:0),v=1.3f+.7f*row;
                Detail(V(u,v,z-.133f),V(1.17f,.62f,.055f),chairMat);
                Detail(V(u,v,z-.168f),V(1.11f,.56f,.023f),ivoryPaint);
                var photo=campusPhotos[(id+col+row*5)%campusPhotos.Length];
                Picture("Фотовыставка",frame.MultiplyPoint3x4(V(u,v,z-.183f)),frame.rotation*Yaw(180),.87f,.49f,photo);
                Detail(V(u-.42f,v-.343f,z-.164f),V(.28f,.047f,.03f),metal);
            }
        }

        static void Radiator(Vector3 p,float yaw,float width)
        {
            var save=frame;
            int previous=detailLayer;
            detailLayer=Furnishings;
            frame*=Matrix4x4.TRS(p,Yaw(yaw),Vector3.one);
            Detail(V(0,.43f,0),V(width,.56f,.12f),ice);
            int fins=Mathf.RoundToInt(width/.073f);
            for(int i=0;i<fins;i++)
                Detail(V(width*((i+.5f)/fins-.5f),.43f,.073f),V(.047f,.535f,.055f),porcelain);
            foreach(int s in Both) Detail(V(s*(width/2+.065f),.54f,0),V(.19f,.048f,.048f),silver);
            detailLayer=previous;
            frame=save;
        }

        static void GalleryWindows(int s,float y)
        {
            float center=39.9f*s;
            Sill(V(center,y+.89f,67.84f),V(52.2f,.07f,.65f),porcelain);
            Detail(V(center,y+2.89f,67.78f),V(52.2f,.33f,.55f),ivoryPaint);
            for(int i=0;i<13;i++)
            {
                float x=s*(15.8f+i*4.01f);
                Radiator(V(x,y,67.77f),0,1.22f);
                Detail(V(x+1.94f,y+1.55f,67.72f),V(.26f,3.1f,.42f),ivoryPaint);
                if(i%3==0) AddWindowLight(V(x,y+1.87f,68.32f));
            }
            if(s>0)
            {
                // Dark terminal with a sloping reader next to the exhibit.
                Box("Терминал галереи",V(17.02f,y+.68f,70.07f),V(.61f,1.35f,.48f),blue);
                Detail(V(17.02f,y+1.34f,69.91f),V(.64f,.52f,.12f),slate,Quaternion.Euler(-28,0,0));
                Detail(V(17.02f,y+1.37f,69.85f),V(.53f,.41f,.028f),litGlass,Quaternion.Euler(-28,0,0));
            }
        }

        // 40–42, 49, 55–56. Long window ledge, heating pipes and ceiling cable tray.
        static void LinkDetails(int s,int f)
        {
            float y=f*H,x=80*s;
            Sill(V(x,y+.9f,70.13f),V(16,.083f,.72f),ice);
            Detail(V(x,y+2.87f,67.91f),V(16,.085f,.39f),silver);
            for(int j=0;j<6;j++)
            {
                Detail(V(x-7+j*2.7f,y+2.98f,67.91f),V(.045f,.29f,.42f),metal);
                Radiator(V(x-6.6f+j*2.64f,y,70.22f),180,1.3f);
            }
            FrameOpening(V(s*71.8f,y,69),s*90,2.4f,oakPanel);
            if(f!=3 || s<0) return;
            Detail(V(84,y+2.58f,67.69f),V(1.73f,.36f,.048f),rosewood);
            FrontText("МЕДИА",V(84,y+2.59f,67.724f),.215f,neon.color*1.6f);
            Detail(V(84,y+2.825f,67.93f),V(1.58f,.02f,.14f),neon);
            foreach(int j in Both)
            {
                float u=80+j*2.25f;
                Detail(V(u,y+1.09f,70.1f),V(.68f,.33f,.4f),j<0?red:chairMat);
                Detail(V(u,y+1.28f,70.1f),V(.38f,.085f,.14f),metal);
                foreach(int k in Both) Detail(V(u+k*.2f,y+1.1f,70.09f),V(.05f,.35f,.44f),trim);
            }
        }

        static void FrameOpening(Vector3 p,float angle,float clear,Material finish)
        {
            var old=frame;
            frame*=Matrix4x4.TRS(p,Yaw(angle),Vector3.one);
            float width=(3-clear)/2;
            foreach(int s in Both)
                Box("Косяк",V(s*(1.5f-width/2),1.22f,0),V(width,2.44f,.19f),finish);
            Box("Фрамуга",V(0,2.75f,0),V(3,.62f,.19f),finish);
            Detail(V(0,2.66f,-.11f),V(.65f,.2f,.03f),emergency);
            Sign("ВЫХОД",V(0,2.66f,-.13f),.11f,Yaw(0),Color.white);
            frame=old;
        }

        static void SpurDetails(int side)
        {
            float x=side*40;
            FrameOpening(V(x,0,58.15f),180,1.87f,slate);
            Detail(V(x-.69f,.38f,58.3f),V(.53f,.76f,.055f),silver);
            Detail(V(x-.69f,1.58f,58.3f),V(.51f,1.62f,.044f),EntranceGlass);
            Detail(V(x-.433f,1.19f,58.3f),V(.059f,2.38f,.085f),slate);
            foreach(int s in Both)
            {
                Detail(V(x+s*1.29f,1.21f,58.28f),V(.41f,2.33f,.045f),EntranceGlass);
                if(s>0 || side>0) continue;
                Detail(V(x+s*1.445f,1.65f,62.76f),V(.065f,1.35f,4.35f),ice);
                Picture("Стенд у перехода",V(x+s*1.39f,1.65f,62.76f),Yaw(-s*90),4.21f,1.25f,reading);
            }
            for(int i=0;i<5;i++) Detail(V(x,.012f,49.88f+i*3.36f),V(3.36f,.022f,3),paths[4],Yaw(90));
            if(side<0) Bench(V(x-1.11f,0,62.6f),90);
            else
            {
                Box("Стол у А-100",V(x-1.09f,.77f,65.6f),V(.7f,.08f,1.52f),wood);
                foreach(int k in Both) Detail(V(x-1.09f,.39f,65.6f+k*.68f),V(.63f,.78f,.07f),oakPanel);
            }
        }
    }
}
