using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace LastLecture
{
    // One coordinate system in metres for the builder, the floor guide and the room export.
    // X runs from A to B. Z runs from building 50 towards the square.
    public struct RoomPlan
    {
        public string Number, Kind;
        public Vector3 Center;
        public float Width, Depth, Rotation;
        public float ClearWidth => Width - .28f;
        public float ClearDepth => Depth - .21f;
        public Vector3 Entrance => Center - Quaternion.Euler(0, Rotation, 0) * Vector3.forward * (Depth/2);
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
        public float Width, Length, Height;
        public float Area => Width * Length;
    }

    public static class CampusLayout
    {
        public const int FloorCount = 4;
        public const float HorizontalScale = 3f; // legacy square and pickup positions only
        public const float StoreyHeight = 3.4f, MainAxis = 69, WingAxis = 99, DiningAxis = 6;
        public const float WingEdge = 88, MainEnd = 72, HallEdge = 13.8f;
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
                rooms.Add(new RoomPlan { Number=prefix+id, Kind=kind, Center=new Vector3(x,y,z),
                    Width=w, Depth=d, Rotation=yaw });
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
                    if(building==0) Add(id,p+w/2,MainAxis+side*6.25f,w,9.5f,side>0?0:180);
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
                        Row(-1,-38.5f,-HallEdge,"109 111 113 115*2");
                        Row(-1,HallEdge,38.5f,"117 119 121 123*2 123б");
                        Row(-1,41.5f,72,"125 127 129*2 ?Б*2");
                        Row(1,-66,-HallEdge,"102*2 104*2 106*2 108 110*2 112 114 116 118");
                        Row(1,HallEdge,66,"120*2 126*3 128*2 130*2 131 132*2");
                        foreach(int s in new[]{-1,1})
                            rooms.Add(new RoomPlan {Number=(s<0?"А":"Б")+"-100",Kind="lecture",
                                Center=new Vector3(s*40,0,33),Rotation=180,Width=18,Depth=18});
                        break;
                    case 1:
                        Row(-1,-72,-HallEdge,"?А*2 201*2 203 205*3 207*3 209 211 213*2");
                        Row(-1,HallEdge,72,"217*2 219 221 223 223а 225 227а*2 227 229 231а 231 ?Б*2");
                        Row(1,-66,-HallEdge,"202*2 204*2 206*2 208 210*5 218*2");
                        Row(1,HallEdge,66,"222*2 224*3 226*2 228 230*2 232а 232 234*2");
                        Add("220",0,83,8,7.8f,0);
                        break;
                    case 2:
                        Row(-1,-72,-HallEdge,"?А*2 301а 301 303 305*2 307а 307 309 311 313*2 315*2");
                        Row(-1,HallEdge,72,"317 319 321*2 323 325*2 325а*2 327 331*3 ?Б*2");
                        Row(1,-66,-HallEdge,"302*2 304*2 306*2 308 310*2 312*2 314*2");
                        Row(1,HallEdge,66,"320*3 322*2 324 326а 326б 328*2 330*2");
                        Add("316",0,83,8,7.8f,0);
                        break;
                    case 3:
                        Row(1,-66,-HallEdge,"401*3 402*4 403*5");
                        Row(1,HallEdge,66,"406*4 407*4 408*3");
                        Add("404",-4,83,8,7.8f,0);
                        Add("405",4,83,8,7.8f,0);
                        Row(-1,-72,-66,"?А");
                        Row(-1,66,72,"?Б");
                        break;
                }
                Add(new[]{"Актовый зал","Читальный зал","Библиотека","Конференц-зал"}[level],
                    0,38,19,30,180,level==1||level==2?"library":"lecture");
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
                    "123*2 123а 121 119*2 119а*2 117 106*2 115 113 111а*2 111 109 107ст*2 107 105 103 101",
                    "223*2 219 217 215 213 211*2 209ст*2 209*2 207*2 205*2 205ст*2 201*2 203*2",
                    "313 309*2 307*5 305 305ст*2 303 301*5 301а",
                    "419 417*2 411*2 409*3 407 405*2 403*4 403а*2 401"}[level]);
                Row(inner,8,60,new[]{
                    "130 128 126 124*2 122*2 122а 120 118*2 116*2 114 ?",
                    "226*3 224 224а 222а 222 220*2 218*2 216 214 ?",
                    "320 318 316*5 314 312*5 310 ?",
                    "416 414 412*5 410 408*5 406 ?"}[level]);
                if(level<2) Row(inner,72,level==1?84:87,level==0?"112 110 108*2 104":"208 206 206а 206б");
            }
            else
            {
                Row(outer,0,EndOfCorridor(level),new[]{
                    "128 124*3 122 120 118*2 116 114а*2 114 112 110*2 108*2 106а*2 106 104*3",
                    "222 220 218*2 216*2 214*2 212ст*2 212*2 210*2 208*2 205а 204*3",
                    "322 320*2 318*2 316*4 314а*2 314 312 310 308 306*2",
                    "415*2 414*2 414а 412 410*2 408г*2 408а 408 406а 406*2 404 402"}[level]);
                Row(inner,8,60,new[]{
                    "115*2 113а 113 111*2 109*5 107 ?",
                    "221*2 219*2 217*2 215*2 213*2 211 209 ?",
                    "319*3 317*4 315 313 311 309 307*2 305 ?",
                    "417*2 413а 413*3 409б 409а 407в*2 407б 407а 407 405 ?"}[level]);
                if(level<2) Row(inner,72,87,level==0?"105а*2 105 103*2 101":"203 201*3");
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
                    Center=new Vector3((x0+x1)/2,floor*StoreyHeight,DiningAxis+side*(2+depth/2)),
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
