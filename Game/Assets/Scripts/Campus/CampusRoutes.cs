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
        public static Vector3 LadderPosition => new Vector3(94,0,-1.15f);
        public static Vector3 LadderLanding => new Vector3(94,H+.06f,1.12f);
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
            // Close the ruined first flight, including the gap beside the rubble.
            Box("Заграждение",V(95.32f,1.58f,63),V(.13f,3.16f,5.84f),slate);
            Detail(V(95.4f,1.65f,63),V(.06f,.64f,3.9f),navy);
            Sign("Б-2   /   ОКНО У ГЕНЕРАТОРА",V(95.45f,1.66f,63),.19f,Yaw(-90),Color.white);
            // The window enters a service room. The automatic shutter opens on arrival.
            Desk(V(90,H,1.45f));
            Action("Loose page",V(90,H+.87f,1.45f),V(.28f,.035f,.38f),paper,"page","2-page-1");
            Box("Стена архива",V(97.36f,H+2.93f,2),V(.2f,.94f,4),wornWall);
            archiveGate=Box("Рольставни архива",V(97.36f,H+1.23f,2),V(.18f,2.46f,4),slate);
            archiveGate.AddComponent<ArchiveShutter>();
            Sign("АРХИВ   /   ОКНО СО ДВОРА",V(97.5f,H+2.8f,2),.15f,Yaw(-90),Color.white);
            Lamp(V(90,H+3.06f,1.5f),true);
            Box("Площадка обслуживания",V(94,-.13f,-3.45f),V(19,.26f,6.9f),paving);
            for(int i=-3;i<=3;i++)
                Detail(LadderPosition+V(.24f*i,.013f,0),V(.116f,.018f,.84f),i%2==0?letterLight:slate,Yaw(25));
            Detail(V(94,2.1f,-.42f),V(2.64f,.55f,.08f),navy);
            Sign("СТРЕМЯНКА   /   Б-2",V(94,2.1f,-.465f),.2f,Quaternion.identity,Color.white);
            signals.Clear();
            Generators.Clear();
            signalRed=Mat(new Color(1,.15f,.04f),true);
            signalGreen=Mat(new Color(.1f,1,.54f),true);
            Generator(V(88.5f,0,-4.65f));
            Generator(V(100.6f,0,-4.65f));
            frame=old;
        }

        static GameObject archiveGate;
        internal static void OpenArchive() => archiveGate.GetComponent<ArchiveShutter>().Open=true;
        static void Generator(Vector3 p)
        {
            string id="Б-"+(Generators.Count+1);
            var machine=Action("Дизель-генератор "+id,p+V(0,.84f,0),V(3.2f,1.6f,1.42f),steelBlue,"power",id);
            Generators.Add(machine.GetComponent<WorldAction>());
            Detail(p+V(0,.12f,0),V(3.44f,.24f,1.56f),trim);
            Detail(p+V(0,1.68f,0),V(3.37f,.1f,1.55f),silver);
            foreach(int s in Both)
            {
                float z=s*.735f;
                Detail(p+V(-.62f,.9f,z),V(1.54f,1.13f,.04f),slate);
                for(int i=0;i<11;i++) Detail(p+V(-.62f,.4f+.096f*i,z+s*.04f),V(1.42f,.035f,.055f),silver);
                Detail(p+V(.89f,.94f,z),V(1.06f,.94f,.035f),navy);
                Detail(p+V(.89f,1.015f,z+s*.03f),V(.81f,.23f,.025f),metal);
                for(int i=0;i<4;i++) Detail(p+V(.6f+i*.19f,.72f,z+s*.04f),V(.103f,.11f,.065f),i==0?red:ice);
                Sign("ДГУ   /   "+id,p+V(.89f,1.24f,z+s*.035f),.126f,Yaw(s<0?0:180),Color.white);
            }
            Detail(p+V(-.93f,1.95f,0),V(.19f,.62f,.19f),slate);
            Detail(p+V(-1.07f,2.27f,0),V(.47f,.15f,.19f),slate);
            var generatorSignal=Box("Автоматика Б",p+V(.87f,1.84f,0),V(.33f,.21f,.33f),signalRed,false).GetComponent<Renderer>();
            generatorSignal.transform.SetParent(machine.transform,true);
            signals.Add(generatorSignal);
        }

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
