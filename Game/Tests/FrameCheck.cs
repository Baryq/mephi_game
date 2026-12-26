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
            var camera=game.View;
            camera.enabled=false;
            var target=new RenderTexture(1920,1080,24);
            camera.targetTexture=target;
            Debug.Log($"FPS TEST {SystemInfo.graphicsDeviceName} {target.width}x{target.height} shadows={QualitySettings.shadowDistance}");
            var path=new[] {
                ("square",new Vector3(0,.1f,117),Vector3.back),
                ("lobby",new Vector3(0,.45f,84),Vector3.back),
                ("hall",new Vector3(16,3.44f,69),Vector3.right),
                ("wing",new Vector3(-99,3.44f,47),Vector3.back)
            };
            const int count=120;
            var times=new double[count];
            foreach(var (label,feet,direction) in path)
            {
                for(int i=-24;i<count;i++)
                {
                    game.Player.SetPositionAndRotation(feet+direction*(Mathf.Max(0,i)*4f/count),Quaternion.LookRotation(direction));
                    game.View.transform.localRotation=Quaternion.identity;
                    var t=Time.realtimeSinceStartupAsDouble;
                    camera.Render();
                    yield return null;
                    if(i>=0) times[i]=(Time.realtimeSinceStartupAsDouble-t)*1000;
                }
                Array.Sort(times);
                double total=0;
                foreach(double t in times) total+=t;
                Debug.Log($"FPS TEST {label} fps={count*1000/total:F1} p95={times[count*95/100-1]:F1}ms");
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
