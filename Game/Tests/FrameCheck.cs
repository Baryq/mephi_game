using System;
using System.Collections;
using UnityEngine;

namespace LastLecture
{
    // Test build only. Explicitly render the scene even if the player window is hidden.
    public sealed class FrameCheck : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"--fps-test")>=0)
                new GameObject("Frame check").AddComponent<FrameCheck>();
        }

        IEnumerator Start()
        {
            var game=CampusGame.Instance;
            game.GetComponent<VoiceChat>().enabled=false;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            CampusGame.SetShadows(Array.IndexOf(Environment.GetCommandLineArgs(),"--simple-shadows")>=0?1:2);
            var camera=game.View;
            camera.enabled=false;
            var target=new RenderTexture(1920,1080,24);
            camera.targetTexture=target;
            Debug.Log($"FPS TEST {SystemInfo.graphicsDeviceName} {target.width}x{target.height} shadows={QualitySettings.shadowDistance}");
            var path=new[] {
                ("square",new Vector3(0,.1f,117),Vector3.back),
                ("lobby",new Vector3(0,.05f,74),Vector3.back),
                ("hall",new Vector3(16,3.44f,69),Vector3.right),
                ("wing",new Vector3(99,3.44f,47),Vector3.back),
                ("library",new Vector3(0,2.18f,46.94f),Vector3.back),
                ("gallery",new Vector3(61,10.26f,69),Vector3.left),
                ("approach",new Vector3(40,.04f,60),Vector3.back),
                ("auditorium",new Vector3(38,.04f,27.5f),Vector3.forward)
            };
            bool compareShadows=Array.IndexOf(Environment.GetCommandLineArgs(),"--compare-shadows")>=0;
            if(compareShadows)
            {
                var gallery=Array.Find(path,p=>p.Item1=="gallery");
                path=Array.ConvertAll(new[]{2,1,0,1,0,2,0,2,1},mode=>
                    ("gallery"+mode,gallery.Item2,gallery.Item3));
            }
            int count=compareShadows?120:240;
            var times=new double[count];
            foreach(var (label,feet,direction) in path)
            {
                if(compareShadows) CampusGame.SetShadows(label[label.Length-1]-'0');
                game.Teleport(feet);
                var motion=label=="auditorium"?Vector3.right:direction;
                for(int i=-24;i<count;i++)
                {
                    game.Player.SetPositionAndRotation(feet+motion*(Mathf.Max(0,i)*4f/count),Quaternion.LookRotation(direction));
                    game.View.transform.localRotation=Quaternion.identity;
                    var t=Time.realtimeSinceStartupAsDouble;
                    camera.Render();
                    yield return null;
                    if(i>=0) times[i]=(Time.realtimeSinceStartupAsDouble-t)*1000;
                }
                Array.Sort(times);
                double total=0;
                foreach(double t in times) total+=t;
                int visible=0,lights=0;
                long triangles=0;
                foreach(var filter in FindObjectsByType<MeshFilter>())
                {
                    if(!filter.TryGetComponent<Renderer>(out var renderer) || !renderer.enabled ||
                        !renderer.isVisible || !filter.sharedMesh) continue;
                    visible++;
                    var mesh=filter.sharedMesh;
                    for(int i=0;i<mesh.subMeshCount;i++) triangles+=mesh.GetIndexCount(i)/3;
                }
                foreach(var lamp in FindObjectsByType<Light>()) if(lamp.enabled) lights++;
                Debug.Log($"FPS TEST {label} fps={count*1000/total:F1} p95={times[count*95/100-1]:F1}ms visible={visible} tris={triangles} lights={lights}");
                var previous=RenderTexture.active;
                RenderTexture.active=target;
                var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.dataPath,"../"+label+".jpg"),image.EncodeToJPG(90));
                Destroy(image);
                RenderTexture.active=previous;
            }
            camera.targetTexture=null;
            Destroy(target);
            Application.Quit();
        }
    }
}
