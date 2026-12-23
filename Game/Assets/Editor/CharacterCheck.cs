using UnityEditor;
using UnityEngine;
using System.IO;

public static class CharacterCheck
{
    [MenuItem("Last Lecture/Check character models")]
    public static void Run()
    {
        foreach(string name in new [] {"Teacher_01","Teacher_02","Teacher_03","Guard"})
        {
            var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Characters/"+name+".fbx");
            if(!model) throw new System.Exception("Missing character: "+name);
            var renderers=model.GetComponentsInChildren<Renderer>(true);
            if(renderers.Length==0) throw new System.Exception("Empty character: "+name);
            Bounds bounds=renderers[0].bounds;
            foreach(var r in renderers) bounds.Encapsulate(r.bounds);
            var parts=model.GetComponentsInChildren<Transform>(true);
            foreach(string part in new [] {"Leg_L","Leg_R","Arm_L","Arm_R"})
                if(!System.Array.Exists(parts,t=>t.name==part || t.name.StartsWith(part+"."))) throw new System.Exception("Missing pivot "+part);
            if(bounds.size.y<1.6f || bounds.size.y>2.2f) throw new System.Exception("Unexpected size "+name+" "+bounds.size);
            Debug.Log("Character verified: "+name+" bounds="+bounds+" renderers="+renderers.Length+
                " material="+renderers[0].sharedMaterial.name);
        }
    }
}
