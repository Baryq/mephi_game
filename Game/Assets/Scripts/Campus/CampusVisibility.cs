using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastLecture
{
    // The campus is generated at runtime. Only a solid, static rectangle may
    // occlude a whole renderer, never a room number, a window or a door state.
    internal sealed class CampusVisibility : MonoBehaviour
    {
        const float Travel=.35f;
        readonly List<Bounds> walls=new();
        readonly List<Batch> batches=new();
        // Bound the work on a step even in a dense corridor. Skipping a
        // potential occluder can only leave extra geometry visible.
        readonly Cover[] nearby=new Cover[10];
        Vector3 lastEye;
        bool valid;

        struct Batch
        {
            public Renderer renderer;
            public Vector3 min,max;
            public ShadowCastingMode shadows;
            public bool hidden;
        }

        internal void Track(Renderer renderer,Bounds bounds)
        {
            batches.Add(new Batch {renderer=renderer,min=bounds.min,max=bounds.max,shadows=renderer.shadowCastingMode});
        }

        internal void AddBox(Matrix4x4 matrix)
        {
            Vector3 x=matrix.GetColumn(0),y=matrix.GetColumn(1),z=matrix.GetColumn(2);
            // Restrict to axis-aligned boxes, allowing roundoff from quarter turns.
            if(Mathf.Abs(x.y)+Mathf.Abs(y.x)+Mathf.Abs(y.z)+Mathf.Abs(z.y)>.001f ||
               Mathf.Min(Mathf.Abs(x.x)+Mathf.Abs(z.z),Mathf.Abs(x.z)+Mathf.Abs(z.x))>.001f) return;
            var size=new Vector3(Mathf.Abs(x.x)+Mathf.Abs(z.x),Mathf.Abs(y.y),Mathf.Abs(x.z)+Mathf.Abs(z.z));
            int axis=Thinnest(size);
            if(size[axis]<.02f || size[axis]>1 || size[(axis+1)%3]<1.4f || size[(axis+2)%3]<1.4f) return;
            walls.Add(new Bounds(matrix.GetColumn(3),size));
        }

        static int Thinnest(Vector3 v) => v.y<v.x && v.y<v.z?1:v.x<v.z?0:2;

        // Project the four edges away from the entire box of possible eye
        // positions until the next refresh. Test the most exposed bounds corner
        // against each edge. Partial coverage always keeps the original draw.
        struct Cover
        {
            public float distance;
            int axis;
            float plane,sign;
            Vector2 min,max,lower,upper;
            static float Slope(float delta,float depth) => delta/(delta>0?depth-Travel:depth+Travel);

            public bool Set(Bounds wall,Vector3 eye,float distanceSquared)
            {
                distance=distanceSquared;
                axis=Thinnest(wall.size);
                int u=(axis+1)%3, v=(axis+2)%3;
                plane=wall.center[axis];
                sign=Mathf.Sign(plane-eye[axis]);
                float depth=Mathf.Abs(plane-eye[axis]);
                if(depth<wall.extents[axis]+Travel+.3f) return false;
                min=new Vector2(wall.min[u]+.02f,wall.min[v]+.02f);
                max=new Vector2(wall.max[u]-.02f,wall.max[v]-.02f);
                lower=new Vector2(Slope(min.x-eye[u]+Travel,depth),Slope(min.y-eye[v]+Travel,depth));
                upper=new Vector2(Slope(eye[u]+Travel-max.x,depth),Slope(eye[v]+Travel-max.y,depth));
                return true;
            }

            public bool Hides(in Vector3 lo,in Vector3 hi)
            {
                if(axis==0) return Covers(lo.x,hi.x,lo.y,hi.y,lo.z,hi.z);
                if(axis==1) return Covers(lo.y,hi.y,lo.z,hi.z,lo.x,hi.x);
                return Covers(lo.z,hi.z,lo.x,hi.x,lo.y,hi.y);
            }

            bool Covers(float a,float b,float left,float right,float bottom,float top)
            {
                float near=sign>0?a-plane:plane-b;
                if(near<=0) return false;
                float far=sign>0?b-plane:plane-a;
                return left>min.x+lower.x*(lower.x>0?far:near) &&
                       right<max.x-upper.x*(upper.x>0?far:near) &&
                       bottom>min.y+lower.y*(lower.y>0?far:near) &&
                       top<max.y-upper.y*(upper.y>0?far:near);
            }
        }

        void OnPreCull()
        {
            var eye=transform.position;
            if(valid && (eye-lastEye).sqrMagnitude<Travel*Travel) return;
            lastEye=eye;
            valid=true;
            int count=0;
            Cover cover=default;
            foreach(var wall in walls)
            {
                float distance=wall.SqrDistance(eye);
                if(distance>=36 || count==nearby.Length && distance>=nearby[count-1].distance ||
                   !cover.Set(wall,eye,distance)) continue;
                if(count<nearby.Length) count++;
                int slot=count-1;
                while(slot>0 && distance<nearby[slot-1].distance)
                {
                    nearby[slot]=nearby[slot-1];
                    slot--;
                }
                nearby[slot]=cover;
            }
            for(int i=0;i<batches.Count;i++)
            {
                var b=batches[i];
                bool hidden=false;
                for(int j=0;j<count;j++)
                    if(nearby[j].Hides(b.min,b.max)) { hidden=true; break; }
                if(hidden!=b.hidden) SetHidden(i,b,hidden);
            }
        }

        void SetHidden(int index,Batch batch,bool hidden)
        {
            if(!batch.renderer) return;
            if(batch.shadows==ShadowCastingMode.Off) batch.renderer.forceRenderingOff=hidden;
            else batch.renderer.shadowCastingMode=hidden?ShadowCastingMode.ShadowsOnly:batch.shadows;
            batch.hidden=hidden;
            batches[index]=batch;
        }

        void OnDisable()
        {
            valid=false;
            for(int i=0;i<batches.Count;i++)
                if(batches[i].hidden) SetHidden(i,batches[i],false);
        }
    }
}
