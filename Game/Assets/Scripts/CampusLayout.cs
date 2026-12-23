using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    // Dimensions are estimates in metres. Unity units correspond to metres.
    public struct RoomPlan
    {
        public string Number;
        public float Left, Right, Depth, Height;
        public int Side;
        public float Width => Right - Left;
        public float ClearWidth => Width * CampusLayout.HorizontalScale - .14f;
        public float ClearDepth => Depth * CampusLayout.HorizontalScale - .21f;
        public float Center => (Left + Right) * .5f;
    }

    public struct AnnexRoom
    {
        public string Number;
        public Vector3 Center;
        public float Width, Length;
        public float Rotation;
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
        public const float HorizontalScale = 3f;
        public const float StoreyHeight = 3.4f, RoomDepth = 5.5f;
        public static string Prefix(int building) => new [] { "Г", "А", "Б", "50" }[building];
        public static float Width(int building) => building == 3 ? 40 : 48;

        // Physical coordinates in metres, with the B entrance at x=60.
        public static List<FacilityPlan> Facilities()
        {
            var plans=new List<FacilityPlan>();
            void Add(string number,string label,string kind,int floor,float x0,float x1,int side,int page=-1)
            {
                plans.Add(new FacilityPlan { Number=number,Label=label,Kind=kind,Floor=floor,Page=page,
                    Center=new Vector3((x0+x1)/2,floor*StoreyHeight,side==1?-41.25f:-60.75f),
                    Width=x1-x0,Length=16.5f,Rotation=side==1?0:180 });
            }
            Add("50-101","Столовая 1","dining",0,0,48,1,0);
            Add("50-102","Столовая 2","dining",0,-60,0,1,1);
            Add("50-111","Кухня 1","kitchen",0,0,46.5f,-1);
            Add("50-110","Туалет","restroom",0,46.5f,54.5f,-1);
            Add("50-112","Кухня 2","kitchen",0,-54.5f,0,-1);
            Add("50-201","Студенческий офис","office",1,24,48,1,2);
            Add("50-202","Кофейня","coffee",1,36,46.5f,-1,3);
            Add("50-210","Туалет","restroom",1,46.5f,54.5f,-1);
            Add("50-203","Буфет","buffet",1,0,36,-1,4);
            Add("50-204","Столовая 3","dining",1,-60,24,1,5);
            Add("50-214","Кухня 3","kitchen",1,-54.5f,0,-1);
            return plans;
        }

        public static int ToiletIndex(List<RoomPlan> rooms,int building)
        {
            int side=building==1?-1:1, best=-1;
            float stair=building==0?12:0, distance=float.MaxValue;
            for(int i=0;i<rooms.Count;i++)
                if(rooms[i].Side==side && Mathf.Abs(rooms[i].Center-stair)<distance)
                { best=i; distance=Mathf.Abs(rooms[i].Center-stair); }
            return best;
        }

        public static List<AnnexRoom> CourtyardRooms(int floor)
        {
            var result = new List<AnnexRoom>();
            int n = 51;
            foreach (int side in new [] { -1, 1 })
                for (int i = 0; i < 2; i++)
                    result.Add(new AnnexRoom { Number = "50-" + ((floor+1)*100+n++),
                        Center = new Vector3(side*14.15f, floor*StoreyHeight, -27.2f-i*5.2f),
                        Width = 5.2f, Length = 4.3f, Rotation = -side*90 });
            for (int i = 0; i < 6; i++)
                result.Add(new AnnexRoom { Number = "50-" + ((floor+1)*100+n++),
                    Center = new Vector3(-14f+i*5.6f, floor*StoreyHeight, -36.9f),
                    Width = 5.6f, Length = 3.8f, Rotation = 0 });
            return result;
        }

        public static List<float> Openings(int building, int floor, int side)
        {
            var result = new List<float>();
            if (floor == 0) result.Add(0);
            if (building == 0 && side == 1)
            {
                if (!result.Contains(0)) result.Add(0);
                result.Add(-3); result.Add(3);
            }
            if (building == 3 && side == -1) { result.Add(-16); result.Add(16); }
            bool inner = (building == 1 && side == 1) || (building == 2 && side == -1);
            if (floor == 1 && inner) { result.Add(-20); result.Add(20); }
            int stairSide = building == 0 || building == 1 ? -1 : 1;
            float stair = building == 0 ? 12 : 0;
            if (building != 0 && side == stairSide && !result.Contains(stair))
                result.Add(stair);
            result.Sort();
            return result;
        }

        public static List<RoomPlan> Rooms(int building, int floor)
        {
            var rooms = new List<RoomPlan>();
            for (int side = -1; side <= 1; side += 2)
            {
                float half = Width(building) / 2;
                float cursor = -half + .15f;
                int number = side == -1 ? 2 : 1;
                var gaps = Openings(building, floor, side);
                if(building==0 && side==-1)
                {
                    // The rear half of the central stair hall occupies this strip.
                    gaps.Remove(0);
                    gaps.Add(-3); gaps.Add(0); gaps.Add(3); gaps.Sort();
                }
                gaps.Add(half + 1.6f - .15f);
                foreach (float opening in gaps)
                {
                    float end = Mathf.Min(half - .15f, opening - 1.6f);
                    float length = end - cursor;
                    if (length >= 2.7f)
                    {
                        int count = Mathf.Clamp(Mathf.RoundToInt(length / 3.1f),1,Mathf.FloorToInt(length / 2.7f));
                        float total = 0;
                        var weights = new float[count];
                        for (int i = 0; i < count; i++)
                        {
                            weights[i] = 1 + .19f * Mathf.Sin((building + 1) * 7 + floor * 3 + side * 2 + i * 2.3f);
                            total += weights[i];
                        }
                        float x = cursor;
                        for (int i = 0; i < count; i++)
                        {
                            float right = i == count - 1 ? end :
                                x + 2.7f + (length-count*2.7f) * weights[i] / total;
                            rooms.Add(new RoomPlan { Number = Prefix(building) + "-" + ((floor + 1) * 100 + number),
                                Left = x, Right = right, Side = side, Depth = RoomDepth, Height = 3.2f });
                            number += 2;
                            x = right;
                        }
                    }
                    cursor = Mathf.Max(cursor, opening + 1.6f);
                }
            }
            return rooms;
        }
    }
}
