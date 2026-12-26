using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    // Bounded, same-floor A* only for obstructed routes. Shared scratch space is used
    // synchronously on the host's main thread. Each patrol keeps just its own waypoints.
    internal sealed class PatrolRoute
    {
        const int Size=81, Center=Size*Size/2;
        const float Cell=.46f;
        struct Node
        {
            public int parent;
            public float distance, score;
            public bool tested, clear, closed;
        }
        static readonly Node[] grid=new Node[Size*Size];
        static readonly List<int> open=new List<int>();
        static readonly Collider[] hits=new Collider[20];
        readonly List<Vector3> waypoints=new List<Vector3>();
        Vector3 origin,goal;
        float refresh;

        Vector3 Point(int i) => origin+new Vector3(i%Size-Size/2,0,i/Size-Size/2)*Cell;
        static Vector3 Low(Vector3 p) => p+Vector3.up*.48f;
        static Vector3 High(Vector3 p) => p+Vector3.up*1.52f;

        bool Clear(int i)
        {
            ref Node n=ref grid[i];
            if(n.tested) return n.clear;
            n.tested=true;
            Vector3 p=Point(i);
            int count=Physics.OverlapCapsuleNonAlloc(Low(p),High(p),.33f,hits,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(count>=hits.Length) return false;
            for(int j=0;j<count;j++)
            {
                if(hits[j] is CharacterController) continue;
                var door=hits[j].GetComponentInParent<HingedDoor>();
                if(!door || door.Locked || door.IsCabinet || door.IsOpen) return false;
            }
            n.clear=Physics.Raycast(Low(p),Vector3.down,1.05f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            return n.clear;
        }

        void Plan(Vector3 start,Vector3 target)
        {
            origin=start; goal=target;
            waypoints.Clear(); open.Clear();
            System.Array.Clear(grid,0,grid.Length);
            open.Add(Center);
            int closest=Center;
            float best=(origin-goal).sqrMagnitude;
            for(int budget=0;budget<420 && open.Count>0;budget++)
            {
                int slot=0;
                for(int i=1;i<open.Count;i++) if(grid[open[i]].score<grid[open[slot]].score) slot=i;
                int at=open[slot];
                open[slot]=open[open.Count-1]; open.RemoveAt(open.Count-1);
                grid[at].closed=true;
                float delta=(Point(at)-goal).sqrMagnitude;
                if(delta<best) { best=delta; closest=at; }
                if(best<.12f) break;
                if(at%Size==0 || at%Size==Size-1 || at<Size || at>=grid.Length-Size) continue;
                for(int dx=-1;dx<=1;dx++)
                for(int dz=-1;dz<=1;dz++)
                {
                    int next=at+dx+dz*Size;
                    ref Node n=ref grid[next];
                    if(n.closed || !Clear(next)) continue;
                    bool diagonal=dx!=0 && dz!=0;
                    if(diagonal && (!Clear(at+dx) || !Clear(at+dz*Size))) continue;
                    float distance=grid[at].distance+Cell*(diagonal?1.4142f:1);
                    if(n.distance>0 && n.distance<=distance) continue;
                    if(n.distance==0) open.Add(next);
                    n.parent=at; n.distance=distance;
                    n.score=distance+Vector3.Distance(Point(next),goal);
                }
            }
            for(int at=closest;at!=Center;at=grid[at].parent) waypoints.Add(Point(at));
        }

        internal Vector3 Next(Vector3 feet,Vector3 target,out HingedDoor door)
        {
            target.y=feet.y;
            door=null;
            Vector3 d=target-feet;
            if(d.sqrMagnitude<.09f) return target;
            if(!Physics.CapsuleCast(Low(feet),High(feet),.31f,d.normalized,out var wall,d.magnitude,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || wall.collider is CharacterController)
            {
                waypoints.Clear(); refresh=0;
                return target;
            }
            if(Time.time>=refresh || (goal-target).sqrMagnitude>1.5f)
            {
                Plan(feet,target);
                refresh=Time.time+.85f;
            }
            int i=waypoints.Count-1;
            while(i>=0 && (waypoints[i]-feet).sqrMagnitude<.065f) waypoints.RemoveAt(i--);
            Vector3 next=i<0?feet:waypoints[i];
            // Use the next part of the actual path, not a ray to the player through a wall.
            Vector3 toward=(next-feet).normalized;
            if(toward.sqrMagnitude>0 && Physics.SphereCast(feet+Vector3.up,.27f,toward,out var hit,1.03f))
            {
                var panel=hit.collider.GetComponentInParent<HingedDoor>();
                if(panel && !panel.Locked && !panel.IsCabinet && !panel.IsOpen) door=panel;
            }
            return next;
        }
        internal void Invalidate() { refresh=0; }
    }
}
