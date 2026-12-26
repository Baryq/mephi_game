using UnityEngine;
namespace LastLecture
{
    internal sealed class ArchiveShutter : MonoBehaviour
    {
        internal bool Open;
        void Update()
        {
            if(!Open) return;
            Vector3 size=transform.localScale;
            float amount=Mathf.Min(size.y,Time.deltaTime*2.7f);
            if(amount>=size.y) { gameObject.SetActive(false); return; }
            transform.localScale=size-Vector3.up*amount;
            transform.position+=Vector3.up*(amount*.5f);
        }
    }
}
