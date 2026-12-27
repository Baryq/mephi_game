using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace LastLecture
{
    // One coordinate system in metres for the builder, the floor guide and the room export.
    // X increases towards А. Plans are drawn with -X to the right. Z runs from building 50 towards the square.
    public struct RoomPlan
    {
        public string Number, Kind;
        public Vector3 Center;
        public float Width, Depth, Rotation;
        public float ClearWidth => Width - .28f;
        public float ClearDepth => Depth - .21f;
        public bool IsSpurHall => Number=="А-100" || Number=="Б-100";
        public float Height => IsSpurHall ? 6f : Kind=="tiered" ? 4.65f :
            Kind=="library" && Center.y<CampusLayout.StoreyHeight ?
                CampusLayout.Landing(1)-CampusLayout.Landing(0)-.2f : 3.2f;
        public float DoorOffset => Kind=="tiered" ? Width/2-1.52f : 0;
        public Vector3 Entrance => Center + Quaternion.Euler(0,Rotation,0)*
            new Vector3(DoorOffset,IsSpurHall?CampusLayout.SpurLevel:0,-Depth/2);
    }

    public struct FacilityPlan
    {
        public string Number, Label, Kind;
        public Vector3 Center;
        public float Width, Length, Rotation;
        public int Floor, Page;
    }

    public sealed class CampusRoom : MonoBehaviour
    {
        public string Number;
        public string Kind;
        public float Width, Length, Height, DoorOffset;
        public float Area => Width * Length;
    }

    public static class CampusLayout
    {
        public const int FloorCount = 4;
        public const int SpurSteps=6;
        public const float SpurLevel=-SpurSteps*.16f, SpurDoorX=6.15f, SpurAisleX=8.04f;
        // Indoor plans retain their first-floor datum, including split landings.
        public const float Street=-StoreyHeight/2;
        public static readonly Vector3 PowerYard=new Vector3(60,Street,50);
        public static float Landing(int floor) => floor==0 ? 2.12f : (floor+.5f)*StoreyHeight;
        public static int Wing(int side) => side>0 ? 1 : 2;
        public const float HorizontalScale = 3f; // legacy square and pickup positions only
        public const float StoreyHeight = 3.4f, MainAxis = 69, WingAxis = 99, DiningAxis = 6;
        // The same axes drive the floors, player checks and patrol routes.
        public const float StairStart=65.6f, StairTurn=57.3f, StairExit=9.1f;
        public const float StairBack=56, StairFront=58.6f, FlightEdge=7.8f, CoreEdge=10.4f;
        public const int MainSteps=12;
        public const float MainTread=(StairStart-StairFront)/MainSteps;
        public const float LowerLevel=-.64f, LowerTurn=-1.92f, YardDoorZ=56.95f;
        public const float WingEdge = 88, MainEnd = 72, HallEdge = 13.8f;
        public const float EndDoorZ=2.45f, EndFlightStart=92.8f, EndFlightTurn=89.7f;
        public static Vector3[] WingEndRoute(int side,int level)
        {
            float y=level*StoreyHeight, mid=y+StoreyHeight/2;
            float entry=side*(EndFlightStart+.6f), turn=side*(WingEdge+EndFlightTurn)/2;
            return new[]{new Vector3(entry,y,1),new Vector3(turn,mid,1),
                new Vector3(turn,mid,3),new Vector3(entry,y+StoreyHeight,3)};
        }
        static readonly string[] Names = { "Г", "А", "Б", "50" };
        public static string Prefix(int building) => Names[building];
        public static bool MainLink(int level) => level >= 1 && level < FloorCount;
        public static bool DiningLink(int level) => level == 1;
        public static float EndOfCorridor(int level) => level < 2 ? 87 : 73;

        // The photos show room boundaries, not measured dimensions. Numbers run in plan
        // order. A * suffix gives the relative frontage in bays. A ? marks a WC.
        public static List<RoomPlan> Rooms(int building, int level)
        {
            var rooms = new List<RoomPlan>();
            float y = level * StoreyHeight;
            string prefix = Prefix(building) + "-";
            void Add(string id, float x, float z, float w, float d, float yaw, string kind="classroom")
            {
                if (id.StartsWith("?")) { kind="restroom"; id="WC-"+(level+1)+id.Substring(1); }
                rooms.Add(new RoomPlan { Number=prefix+id, Kind=kind, Center=new Vector3(-x,y,z),
                    Width=w, Depth=d, Rotation=-yaw });
            }
            void Row(int side, float from, float to, string bays)
            {
                string[] cells=bays.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
                float Weight(string cell) => cell.Contains("*")
                    ? float.Parse(cell.Split('*')[1],CultureInfo.InvariantCulture) : 1;
                float sum=0;
                foreach(string cell in cells) sum+=Weight(cell);
                float p=from;
                foreach(string cell in cells)
                {
                    float w=(to-from)*Weight(cell)/sum;
                    string id=cell.Split('*')[0];
                    if(building==0) Add(id,p+w/2,MainAxis+side*6.25f,w,9.5f,side>0?0:180,
                        level==3 && side>0?"tiered":"classroom");
                    else Add(id,(building==1?-WingAxis:WingAxis)+side*6.25f,p+w/2,w,9.5f,side*90);
                    p+=w;
                }
            }

            // Photographs 43–53, 57 (23-29-49). The stair hall and the two
            // ground-floor spurs are real breaks in the classroom frontage.
            if(building==0)
            {
                switch(level)
                {
                    case 0:
                        Row(-1,-72,-41.5f,"?А*2 101 103 105 107");
                        Row(-1,-38.5f,-HallEdge,"109а 109 111 113 115*2");
                        Row(-1,HallEdge,38.5f,"117 119 121 123*2 123б");
                        Row(-1,41.5f,72,"125 127 129*2 ?Б*2");
                        Row(1,-66,-HallEdge,"102*2 104*2 106*2 108 110*2 114 116 118");
                        Row(1,HallEdge,66,"120*2 126*3 128*2 130*2 131 132*2");
                        foreach(int s in new[]{-1,1})
                            rooms.Add(new RoomPlan {Number=(s<0?"А":"Б")+"-100",Kind="lecture",
                                Center=new Vector3(-s*40,0,33),Rotation=180,Width=18,Depth=18});
                        break;
                    case 1:
                        Row(-1,-72,-CoreEdge,"?А*2 201*2 203 205*3 207*3 209 211 213*2");
                        Row(-1,CoreEdge,72,"217*2 219 221 223 223а 225 227а*2 227 229 231а 231 ?Б*2");
                        Row(1,-66,-7,"202*2 204*2 206*2 208 210*4 218*2");
                        Row(1,7,66,"222*2 224*3 226*2 228 230*2 223в 232 234*2");
                        Row(1,-7,7,"220");
                        break;
                    case 2:
                        Row(-1,-72,-CoreEdge,"?А*2 301*3 305*2 307*2 309*2 313*2 315*2");
                        Row(-1,CoreEdge,72,"317 319 321*3 325*2 327*3 331*3 ?Б*2");
                        Row(1,-66,-HallEdge,"302 304 306 310 312 314");
                        Row(1,HallEdge,66,"320*3 322*2 324*3 328*2 330*2");
                        Row(1,-HallEdge,HallEdge,"316");
                        break;
                    case 3:
                        Row(1,-66,-HallEdge,"401*3 402*4 403*5");
                        Row(1,HallEdge,66,"406*4 407*4 408*3");
                        // The two central rooms take up the full frontage above the vestibule.
                        Row(1,-HallEdge,HallEdge,"404*15.8 405*11.8");
                        // Photo 58: the window gallery reaches both end stairwells.
                        break;
                }
                // Doors open on the split stair landings, not the classroom slabs.
                if(level>0)
                {
                    y=Landing(level-1);
                    Add(new[]{"","Читальный зал","Библиотека","Конференц-зал"}[level],
                        0,38,19,30,180,level<3?"library":"lecture");
                }
                return rooms;
            }

            bool a=building==1;
            int inner=a?1:-1;
            int outer=-inner;
            // A and B have different sequences. The inner side reserves z=4..8
            // for the link to 50, 60..66 for the stairs and 66..72 for the G junction.
            if(a)
            {
                Row(outer,0,level==1?84:EndOfCorridor(level),new[]{
                    "123 121 119 117 106 115 111 109 107 103",
                    "223 217 213 211 209 207 205 201 203",
                    "309*3 307*4 305*2 303*2 301*5",
                    "417*3 411*2 409*3 405*3 403*4 401*3"}[level]);
                Row(inner,8,60,new[]{
                    "130*2 126*3 122*3 118*3 116*3 ?",
                    "226*3 224*2 222*2 220*2 218*2 214*2 ?",
                    "320*3 316*5 314*2 312*5 ?",
                    "416*3 412*5 410*2 408*5 ?"}[level]);
                if(level<2) Row(inner,72,level==1?84:87,level==0?"112 108":"208 206");
            }
            else
            {
                Row(outer,0,EndOfCorridor(level),new[]{
                    "128 124 120 118 114 110 108 106 104",
                    "222 218 216 214 212 210 208 205а 204",
                    "322*3 318*2 316*4 314*3 310*2 306*3",
                    "415 414 410 408г 408 406 402"}[level]);
                Row(inner,8,60,new[]{
                    "115*2 113*2 111*2 109*5 107*2 ?",
                    "221*2 219*2 217*2 215*2 213*2 209*2 ?",
                    "319*3 317*4 315*2 311*2 307*3 ?",
                    "417*3 413*3 409а*2 407*3 405*2 ?"}[level]);
                if(level<2) Row(inner,72,87,level==0?"105 103":"203 201");
            }
            if(level<2)
            {
                if(a && level==1)
                {
                    foreach(int i in new[]{-1,0,1}) Add(new[]{"202б","202","202а"}[i+1],-99+i*7,90.5f,7,7,0);
                }
                else Add(level==0?"102":"202",a?-99:99,90.5f,22,7,0);
            }
            else
            {
                Add(level==2?(a?"304":"302"):(a?"404":"404-зал"),a?-99:99,83.5f,22,21,0,"lecture");
            }
            if(MainLink(level))
            {
                string[] pair=(a?new[]{"","212 210","308 306","404-I 404-II"}:
                    new[]{"","205 207","301 303","401 403"})[level].Split(' ');
                for(int i=0;i<2;i++) Add(pair[i],(a?-88:72)+4+i*8,64.5f,8,6,180,"seminar");
            }
            return rooms;
        }

        public static List<FacilityPlan> Facilities()
        {
            var plans=new List<FacilityPlan>();
            void Add(string number,string label,string kind,int floor,float x0,float x1,int side,int page=-1)
            {
                float depth=side<0 ? 13 : 7;
                plans.Add(new FacilityPlan { Number=number,Label=label,Kind=kind,Floor=floor,Page=page,
                    Center=new Vector3(-(x0+x1)/2,floor*StoreyHeight,DiningAxis+side*(2+depth/2)),
                    Width=x1-x0,Length=depth,Rotation=side==1?0:180 });
            }
            Add("50-101","Столовая 1","dining",0,0,44,-1,0);
            Add("50-102","Столовая 2","dining",0,-44,0,-1,1);
            Add("50-111","Кухня 1","kitchen",0,3,33,1);
            Add("50-110","Туалет","restroom",0,33,41,1);
            Add("50-112","Кухня 2","kitchen",0,-41,-3,1);
            Add("50-201","Студенческий офис","office",1,16,44,-1,2);
            Add("50-202","Кофейня","coffee",1,25,41,1,3);
            Add("50-210","Туалет","restroom",1,17,25,1);
            Add("50-203","Буфет","buffet",1,0,16,-1,4);
            Add("50-204","Столовая 3","dining",1,-44,0,-1,5);
            Add("50-214","Кухня 3","kitchen",1,-41,17,1);
            return plans;
        }
    }
}
