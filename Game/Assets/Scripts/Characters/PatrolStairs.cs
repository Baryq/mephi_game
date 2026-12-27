using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    // Same physical landings as the campus walkability checks.
    internal sealed class PatrolStairs
    {
        internal static readonly List<Vector3[]> Flights=Build();
        static List<Vector3[]> Build()
        {
            var flights=new List<Vector3[]>();
            Vector3 P(float x,float y,float z) => new Vector3(x,y,z);
            const float street=CampusLayout.Street;
            flights.Add(new[]{P(0,street,91.4f),P(0,0,85.8f)});
            flights.Add(new[]{P(0,street,21),P(0,0,16)});
            foreach(int s in new[]{-1,1})
            {
                // End inside the door so the regular route can handle the moving leaf.
                flights.Add(new[]{P(s*88.9f,street,CampusLayout.EndDoorZ),P(s*94,0,3)});
                flights.Add(new[]{P(s*89.4f,street,63),P(s*96.4f,0,63+s*.19f)});
                flights.Add(new[]{P(s*69,street,79),P(s*69+.19f,0,71.83f)});
                flights.Add(new[]{P(s*63,street,6),P(s*57,0,6)});
                for(int f=0;f<3;f++)
                {
                    float y=CampusLayout.StoreyHeight*f;
                    flights.Add(CampusLayout.WingEndRoute(s,f));
                    flights.Add(new[]{P(0,y,CampusLayout.StairStart+1),P(0,CampusLayout.Landing(f),CampusLayout.StairTurn),
                        P(s*CampusLayout.StairExit,y+CampusLayout.StoreyHeight,CampusLayout.StairTurn)});
                    flights.Add(new[]{P(s*69-1.88f,y,71.8f),P(s*69-1.88f,y+1.7f,77.2f),
                        P(s*69+.19f,y+1.7f,77.2f),P(s*69+.19f,y+3.4f,71.8f)});
                    flights.Add(new[]{P(s*96.4f,y,63-s*1.88f),P(s*90.8f,y+1.7f,63-s*1.88f),
                        P(s*90.8f,y+1.7f,63+s*.19f),P(s*96.4f,y+3.4f,63+s*.19f)});
                }
                flights.Add(new[]{P(s*52-1.42f,0,7),P(s*52-1.42f,1.7f,14),P(s*52+1.42f,1.7f,14),P(s*52+1.42f,3.4f,7)});
            }
            return flights;
        }

        Vector3[] flight;
        int index,increment;
        internal bool Active => flight!=null;
        internal void Reset() => flight=null;
        internal bool OnSteps => Active && index!=(increment>0?0:flight.Length-1);
        internal Vector3 Exit => flight[increment>0?flight.Length-1:0];

        static float Distance(Vector3 p,Vector3[] points)
        {
            float best=float.MaxValue;
            for(int i=1;i<points.Length;i++)
            {
                Vector3 d=points[i]-points[i-1];
                var q=points[i-1]+d*Mathf.Clamp01(Vector3.Dot(p-points[i-1],d)/d.sqrMagnitude);
                best=Mathf.Min(best,Vector3.Distance(q,p));
            }
            return best;
        }

        internal void Choose(Vector3 feet,Vector3 goal)
        {
            if(OnSteps) return;
            // Until the first step, reconsider the entrance if the runner turned back.
            if(Active && increment*(goal.y-feet.y)>.45f) return;
            Reset();
            if(Mathf.Abs(goal.y-feet.y)<.64f) return;
            bool up=goal.y>feet.y;
            float best=float.MaxValue;
            foreach(var path in Flights)
            {
                int from=up?0:path.Length-1;
                Vector3 entry=path[from],exit=path[path.Length-1-from];
                if(Mathf.Abs(entry.y-feet.y)>.6f) continue;
                float approach=Vector3.Distance(feet,entry);
                if(approach>24 && up) continue;
                // Don't mistake a jump or the raised vestibule for a floor change.
                bool streetFlight=path[0].y==CampusLayout.Street;
                if(streetFlight && (up?goal.y<-.4f:goal.y>CampusLayout.Street+.4f)) continue;
                if(!streetFlight && Mathf.Abs(goal.y-entry.y)<2.8f && Distance(goal,path)>2.1f) continue;
                float score=approach+Vector3.Distance(goal,exit);
                if(score>=best) continue;
                best=score; flight=path; index=from; increment=up?1:-1;
            }
        }

        internal Vector3 Next(Vector3 feet)
        {
            Vector3 d=flight[index]-feet;
            if(d.x*d.x+d.z*d.z<.035f && Mathf.Abs(d.y)<.34f)
            {
                index+=increment;
                if(index<0 || index>=flight.Length) { flight=null; return feet; }
            }
            return flight[index];
        }
    }
}
