using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    internal enum Access { Vault, Boost, Ladder }

    internal sealed class WindowRoute
    {
        public readonly Vector3 Sill;
        public readonly Access Access;
        public WindowRoute(Vector3 sill, Access access) { Sill=sill; Access=access; }
        // All service windows face south. The approach is measured from the outside wall.
        public bool AtWindow(Vector3 feet,bool outside)
        {
            Vector3 offset=feet-Sill;
            float depth=outside?-offset.z:offset.z;
            float floor=outside?0:Access==Access.Ladder?CampusLayout.StoreyHeight:0;
            return Mathf.Abs(feet.y-floor)<.48f && Mathf.Abs(offset.x)<1.02f && depth>.1f && depth<2.1f;
        }
    }

    public static partial class CampusWorld
    {
        internal static readonly List<WindowRoute> Routes=new List<WindowRoute>();
        internal static GameObject LadderPickup, InstalledLadder;
        public static Vector3 LadderPosition => new Vector3(-95.3f,0,-1.15f);
        public static Vector3 LadderLanding => new Vector3(LadderPosition.x,H+.06f,1.12f);
        static readonly List<Renderer> signals=new List<Renderer>();
        internal static readonly List<WorldAction> Generators=new List<WorldAction>();
        static Material signalRed,signalGreen;

        // A real gap through the wall, with a low ledge, a high two-person ledge or a ladder.
        static void ServiceFacade(float x,float y,float z,float width,float opening,Access access)
        {
            float left=x-width/2, right=x+width/2;
            const float half=1.1f;
            if(opening-half>left) Facade((left+opening-half)/2,y,z,180,opening-half-left);
            if(opening+half<right) Facade((right+opening+half)/2,y,z,180,right-opening-half);
            float sill=access==Access.Boost?1.66f:.98f;
            var old=frame;
            frame=Matrix4x4.Translate(V(opening,y,z));
            Routes.Add(new WindowRoute(V(opening,y+sill,z),access));
            Box("Простенок окна",V(0,(sill-.08f)/2,0),V(2.2f,sill-.08f,.23f),buffBrick);
            Box("Подоконник",V(0,sill-.04f,0),V(2.2f,.08f,.52f),limestone);
            Box("Перемычка окна",V(0,3.2f,0),V(2.2f,.4f,.22f),buffBrick);
            foreach(int s in Both)
            {
                Box("Рама",V(s*1.04f,1.5f+sill/2,0),V(.12f,3-sill,.23f),ice);
                Detail(V(s*.84f,sill-.039f,-.265f),V(.24f,.079f,.02f),letterLight);
                Detail(V(s*.84f,sill-.039f,.265f),V(.24f,.079f,.02f),letterLight);
            }
            Detail(V(0,3,0),V(2.2f,.09f,.25f),ice);
            Detail(V(0,sill-.24f,-.14f),V(1.86f,.29f,.07f),navy);
            Sign(access==Access.Boost?"ПОДСАДКА   /   2":access==Access.Ladder?"Б   /   02":"ОКНО",
                V(0,sill-.24f,-.18f),.154f,Quaternion.identity,Color.white);
            frame=old;
        }

        static void ServiceYard()
        {
            var old=frame;
            frame=Matrix4x4.identity;
            // The window enters a service room. The automatic shutter opens on arrival.
            Desk(V(-96.65f,H,.52f));
            Action("Loose page",V(-96.65f,H+.87f,.52f),V(.28f,.035f,.38f),paper,"page","2-page-1");
            foreach(float x in new[]{-97.42f,-94.08f})
                Box("Стена архива",V(x,H+1.7f,1),V(.16f,H,2),wornWall);
            Box("Стена архива",V(-95.75f,H+2.93f,1.92f),V(3.18f,.94f,.16f),wornWall);
            archiveGate=Box("Рольставни архива",V(-95.75f,H+1.23f,1.92f),V(3.18f,2.46f,.16f),slate);
            archiveGate.AddComponent<ArchiveShutter>();
            Sign("АРХИВ   /   ОКНО СО ДВОРА",V(-95.75f,H+2.8f,2.01f),.15f,Yaw(180),Color.white);
            Lamp(V(-95.75f,H+3.175f,1),true);
            foreach(int side in Both)
                Porch(V(side*97,0,0),180,14,2.4f,false);
            for(int i=-3;i<=3;i++)
                Detail(LadderPosition+V(.24f*i,.013f,0),V(.116f,.018f,.84f),i%2==0?letterLight:slate,Yaw(25));
            Detail(V(LadderPosition.x,2.1f,-.42f),V(2.64f,.55f,.08f),navy);
            Sign("СТРЕМЯНКА   /   Б-2",V(LadderPosition.x,2.1f,-.465f),.2f,Quaternion.identity,Color.white);
            frame=old;
        }

        static GameObject archiveGate;
        internal static void OpenArchive() => archiveGate.GetComponent<ArchiveShutter>().Open=true;
        public static void PlaceLadder(Vector3 p)
        {
            InstalledLadder=new GameObject("Стремянка Б-2");
            var ladder=InstalledLadder.transform;
            ladder.SetParent(root,false);
            Vector3 span=V(0,H+.98f,-.22f)-V(0,0,p.z);
            ladder.SetPositionAndRotation(p,Quaternion.FromToRotation(Vector3.up,span.normalized));
            ladder.localScale=V(1,span.magnitude/3.6f,1);
            PropModels.Create("installedLadder",ladder);
        }
    }
}
