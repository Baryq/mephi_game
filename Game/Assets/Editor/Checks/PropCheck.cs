using UnityEditor;
using UnityEngine;
using LastLecture;

public static class PropCheck
{
    [MenuItem("Last Lecture/Check prop models")]
    public static void Run()
    {
        foreach(string kind in new [] {"torch","battery","ladder","installedLadder","glove","cloak","Ключ КПП"})
        {
            var root=PropModels.Create(kind,null);
            try
            {
                var renderers=root.GetComponentsInChildren<Renderer>(true);
                if(renderers.Length==0) throw new System.Exception("Empty prop: "+kind);
                Bounds bounds=renderers[0].bounds;
                foreach(var r in renderers)
                {
                    bounds.Encapsulate(r.bounds);
                    foreach(var m in r.sharedMaterials)
                    {
                        if(!m || !m.name.StartsWith("Prop")) throw new System.Exception("Unmapped material in "+kind);
                        if((m.name=="PropRubber" || m.name=="PropPaint" || m.name=="PropSteel" ||
                            m.name=="PropOilskin" || m.name=="PropBody" || m.name=="PropCellLabel" || m.name=="PropTorchLabel") && !m.mainTexture)
                            throw new System.Exception("Missing texture: "+m.name);
                    }
                }
                Debug.Log("Prop verified: "+kind+" bounds="+bounds+" renderers="+renderers.Length);
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
