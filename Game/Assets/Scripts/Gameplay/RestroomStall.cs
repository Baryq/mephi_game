using UnityEngine;

namespace LastLecture
{
    public sealed class RestroomStall : MonoBehaviour
    {
        public float Width=1.35f, Depth=2.8f;
        public bool Contains(Vector3 point)
        {
            Vector3 p=transform.InverseTransformPoint(point);
            return Mathf.Abs(p.x)<=Width/2 && Mathf.Abs(p.z)<=Depth/2 && p.y>=-.25f && p.y<2.4f;
        }
    }
}
