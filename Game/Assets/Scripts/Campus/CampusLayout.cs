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
        public float DoorOffset => Number=="А-223" ? Center.z-CampusLayout.ALandingDoorZ : Kind=="tiered" ? Width/2-1.52f : 0;
        public Vector3 Entrance => Center + Quaternion.Euler(0,Rotation,0)*
            new Vector3(DoorOffset,IsSpurHall?CampusLayout.SpurLevel:0,-Depth/2);
    }

    public struct FacilityPlan
    {
        public string Number, Label, Kind;
        public Vector3 Center;
        public float Width, Length, Rotation;
        public int Floor, Page;
        public float[] Entrances
        {
            get
            {
                if(Kind=="office" || Kind=="dining")
                {
                    var offsets=new float[8];
                    for(int i=0;i<8;i++)
                    {
                        int pane=i%4;
                        offsets[i]=(i<4?-7.5f:7.5f)+(pane<2?pane-2:pane-1)*1.04f;
                    }
                    return offsets;
                }
                return Number=="50-203"?new[]{-4f}:Number=="50-205"?new[]{-3f,2.81f}:new[]{0f};
            }
        }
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
        public const float SpurCenter=36.2f, SpurBack=SpurCenter+9, SpurTop=SpurBack+3;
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
        public const float StairStart=65.6f, StairTurn=57.3f, StairExit=6.6f;
        public const float StairBack=56, StairFront=58.6f, FlightEdge=7.8f, CoreEdge=FlightEdge;
        public const int MainSteps=8, SideSteps=6, ReturnSteps=10;
        public const float SideTread=3.3f/SideSteps, ReturnStart=60.6f, ReturnTread=(StairStart-ReturnStart)/ReturnSteps;
        public static float FirstTurn(int f) => f*StoreyHeight+(f==0?1.16f:1.04f);
        public static Vector3[] CentralRoute(int side,int f) => new[]{
            new Vector3(0,f*StoreyHeight,StairStart+1),
            new Vector3(0,FirstTurn(f),StairTurn),
            new Vector3(side*StairExit,Landing(f),StairTurn),
            new Vector3(side*StairExit,(f+1)*StoreyHeight,StairStart+1)};
        public static float MainStart(int f) => f==0?62.6f:StairStart;
        public static float MainTread(int f) => (MainStart(f)-StairFront)/MainSteps;
        public const float LowerLevel=-.64f, LowerTurn=-1.92f, YardDoorZ=56.95f;
        public const float CampusSide=110, DiningRear=-16, GateZ=123, FrontLimit=128;
        public const float WingEdge = 88, MainEnd = 72, HallEdge = 13.8f;
        public const float EndDoorZ=2.45f, EndFlightStart=92.8f, EndFlightTurn=89.7f;
        public static float EndStart(int side) => side<0?93.65f:EndFlightStart;
        public static Vector3[] WingEndRoute(int side,int level)
        {
            float y=level*StoreyHeight, mid=y+StoreyHeight/2;
            float entry=side*(EndStart(side)+.6f), turn=side*(WingEdge+EndFlightTurn)/2;
            return new[]{new Vector3(entry,y,1),new Vector3(turn,mid,1),
                new Vector3(turn,mid,3),new Vector3(entry,y+StoreyHeight,3)};
        }
        public static float JunctionDoorZ(int side) => side>0?60:63;
        public static Vector3[] JunctionStreetRoute(int side)
        {
            float x=side>0?93:-91;
            return new[]{new Vector3(side*89,Street,JunctionDoorZ(side)),new Vector3(side*89,Street,60.75f),
                new Vector3(x,Street,60.75f),new Vector3(x,0,65.35f)};
        }
        public static Vector3[] JunctionStairRoute(int side,int level)
        {
            float y=level*StoreyHeight;
            float lower=side>0?95:-93,upper=side>0?93:-91;
            return new[]{new Vector3(lower,y,65.35f),new Vector3(lower,y+StoreyHeight/2,60.75f),
                new Vector3(upper,y+StoreyHeight/2,60.75f),new Vector3(upper,y+StoreyHeight,65.35f)};
        }
        static readonly string[] Names = { "Г", "А", "Б", "50" };
        public static string Prefix(int building) => Names[building];
        public static bool MainLink(int level) => level >= 1 && level < FloorCount;
        public static bool DiningLink(int level) => level == 1;
        public const float BetaDoorZ=60, ALandingDoorZ=2.6f, DiningStairX=45, CanteenRear=-44;
        // The local upper flight exits at z=1. Both wing portals lie on DiningAxis.
        public const float FiftyOffset=DiningAxis-1, DiningDoorZ=FiftyOffset, VehicleGateZ=8+FiftyOffset;
        public const float OfficeRear=-30, VestibuleDepth=5.4f;
        public const float CanteenBoundary=CanteenRear+FiftyOffset, OfficeBoundary=OfficeRear+FiftyOffset;
        public static float RearBoundary(float x) => x>26 && x<56?CanteenBoundary:x< -26 && x> -56?OfficeBoundary:DiningRear;
        public static Vector3 Fifty(float x,float y,float z) => new Vector3(x,y,z+FiftyOffset);
        public static bool EndFlight(int side,int level) => level<(side<0?2:3);
        public static Vector3[] DiningRoute(int side)
        {
            float start=side*(DiningStairX+1), turn=side*(DiningStairX-6);
            return new[]{Fifty(start,0,3),Fifty(turn,StoreyHeight/2,3),
                new Vector3(turn,StoreyHeight/2,DiningAxis),new Vector3(start,StoreyHeight,DiningAxis)};
        }
        public static float CorridorStart(int side,int level) => side<0 && level==3 ? BetaDoorZ : 1;
        public static float EndOfCorridor(int side,int level) => level==1 ? (side<0?70.5f:77) : level==0 ? 87 : 73;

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
                                Center=new Vector3(-s*40,0,SpurCenter),Rotation=180,Width=18,Depth=18});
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
                        0,36,19,30,180,level<3?"library":"lecture");
                }
                return rooms;
            }

            if(level==0) return rooms;
            bool a=building==1;
            int inner=a?1:-1;
            int outer=-inner;
            // A and B have different sequences. The inner side reserves z=4..8
            // for the link to 50, 60..66 for the stairs and 66..72 for the G junction.
            if(a)
            {
                // Numbering and relative bay lengths follow the three marked А plans.
                if(level==1)
                {
                    Row(outer,0,66,"223*2.7 219 217 215 213 211*2 209ст*2 209*2 207*2 205*2");
                    Row(outer,66,70,"205ст");
                    Row(inner,8,60,"226*3 224 224а 222а 222 220*2 218*2 216 ?*1.35 214");
                }
                else if(level==2)
                {
                    Row(outer,0,73,"313 309*2 307*5 305 305ст*2 303 301*5 301а");
                    Row(inner,4,60,"320 318 316*5 314 312*5 ?*1.5 300");
                }
                else
                {
                    Row(outer,0,73,"419 417*2 411*2 409*3 407 405*2 403*4 401а*2 401");
                    Row(inner,4,60,"416 414 412*5 410 408*5 ?*1.5 406");
                }
            }
            else
            {
                // Б, sheets 2–4. Keep the recess opposite the bridge clear on 2.
                if(level==1)
                {
                    Add("222",105.25f,2.25f,4.5f,9.5f,90,"closed");
                    Add("220",105.25f,6.75f,4.5f,9.5f,90,"closed");
                    Row(outer,13,66,"218 216 214 212ст 212 210 208");
                    Row(inner,13,60,"221*2 219*2 217*2 215*2 213*2 211 ?*1.5");
                }
                else if(level==2)
                {
                    Row(outer,0,66,"322 320*2 318*2 316*4 314а*2 314 312 310 308 306*2");
                    Row(inner,4,60,"319*3 317*4 315 313 311 309 307*2 ?*1.5");
                }
                else Row(outer,BetaDoorZ,66,"404 402");
                // Small rooms facing the corridor beside the stair landing.
                Add(new[]{"","209","305","405"}[level],96.5f,61,2,2,-90,"service");
            }
            if(level>=2 && a)
            {
                Add(level==2?"304":"304 (верх)",-99,80,22,14,0);
                if(level==2) Add("302",-99,90.5f,22,7,0,"closedRear");
                else for(int i=-1;i<=1;i++)
                    Add(new[]{"400-2","400-1","400-3"}[i+1],-99+i*22f/3,90.5f,22f/3,7,0,"closedRear");
            }
            else if(level>=2) Add(level==2?"302":"304",99,83.5f,22,21,0,"lecture");
            if(MainLink(level))
            {
                string[] pair=(a?new[]{"","212 210","308 306","404-I 404-II"}:
                    new[]{"","205 207","301 303","401 403"})[level].Split(' ');
                for(int i=0;i<2;i++) Add(pair[i],(a?-88:72)+4+i*8,64.5f,8,6,180,"seminar");
            }
            if(a && level>=2)
                for(int i=0;i<rooms.Count;i++)
                {
                    var r=rooms[i];
                    if(r.Kind!="closedRear") r.Kind="closed";
                    rooms[i]=r;
                }
            return rooms;
        }

        public static List<FacilityPlan> Facilities()
        {
            var plans=new List<FacilityPlan>();
            // World X runs from Б to А. The two shorter dining rooms open
            // sideways into their lobbies, leaving the gallery wall for photographs.
            void Add(string number,string label,string kind,float x,float z,float w,float d,float yaw,int page,int floor=1)
            {
                plans.Add(new FacilityPlan { Number=number,Label=label,Kind=kind,Floor=floor,Page=page,
                    Center=Fifty(x,floor*StoreyHeight,z), Width=w,Length=d,Rotation=yaw });
            }
            Add("50-101","Atomic Coffee","coffee",34.3f,3.35f,5,4.4f,-90,-1,0);
            Add("50-WC-1","WC Ж","restroom",40,-5.75f,4,7.5f,180,-1,0);
            Add("50-WC-2","WC М","restroom",44,-5.75f,4,7.5f,180,-1,0);
            Add("50-201","Студенческий офис","office",-41,(OfficeRear-2)/2,30,-2-OfficeRear,180,2);
            Add("50-202","Atomic Coffee","coffee",-53.4f,5.25f,5,5,0,3);
            Add("50-203","Буфет","buffet",-15,-4,16,22,90,4);
            Add("50-204","Оранжевая столовая","dining",41,(CanteenRear-2)/2,30,-2-CanteenRear,180,5);
            Add("50-205","Буфет","buffet",15,-1,10,22,-90,-1);
            return plans;
        }
    }
}
