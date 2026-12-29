using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class RoomPreviewCapture : MonoBehaviour
    {
        public static void StartIfRequested(CampusGame game)
        {
            string[] args=Environment.GetCommandLineArgs();
            if(Array.IndexOf(args,"--visit")>=0) game.gameObject.AddComponent<CampusVisit>();
            int i=Array.IndexOf(args,"--campus-preview");
            if(i>=0 && i+1<args.Length)
                game.StartCoroutine(game.gameObject.AddComponent<RoomPreviewCapture>().Survey(game,args[i+1]));
            i=Array.IndexOf(args,"--room-preview");
            if(i>=0 && i+1<args.Length)
                game.StartCoroutine(game.gameObject.AddComponent<RoomPreviewCapture>().Capture(game,args[i+1]));
            i=Array.IndexOf(args,"--main-preview");
            if(i>=0 && i+1<args.Length)
                game.StartCoroutine(game.gameObject.AddComponent<RoomPreviewCapture>().MainCapture(game,args[i+1]));
        }

        IEnumerator MainCapture(CampusGame game,string prefix)
        {
            var camera=game.View;
            camera.transform.SetParent(null); camera.fieldOfView=85;
            camera.cullingMask &= ~(1<<2);
            game.Torch.enabled=false; game.View.GetComponent<HeldItems>().Show(null);
            game.enabled=false;
            var positions=new[]{new Vector3(0,2,119),new Vector3(15,2,106),
                new Vector3(0,1.9f,88),new Vector3(-5.4f,1.67f,79.25f),
                new Vector3(0,1.63f,77.2f),new Vector3(0,4.98f,69.65f),new Vector3(0,8.38f,69.65f),
                new Vector3(0,11.78f,69.65f),new Vector3(7,1.66f,71.8f)};
            var targets=new[]{new Vector3(0,7,80),new Vector3(0,5,80),
                new Vector3(0,2.2f,80),new Vector3(-5.4f,1.7f,78.25f),
                new Vector3(0,1.76f,65.6f),new Vector3(0,5.2f,60),new Vector3(0,8.6f,60),
                new Vector3(0,11.8f,60),new Vector3(10.3f,1.6f,67.5f)};
            string[] names={"square","facade","entrance","vestibule","lobby","stairs-2","stairs-3","floor-4","gallery"};
            for(int i=0;i<positions.Length;i++)
            {
                camera.transform.position=positions[i]; camera.transform.LookAt(targets[i]);
                CampusWorld.UpdateLights(positions[i]);
                yield return new WaitForSeconds(.5f);
                CampusWorld.UpdateLights(positions[i]); yield return null;
                Save(camera,prefix+"-"+names[i]+".png");
            }
            var doors=FindObjectsByType<HingedDoor>(FindObjectsSortMode.None);
            int locked=0,inward=0,outward=0;
            foreach(var door in doors)
            {
                if(door.RightLeaf || !door.Id.StartsWith("main-bay-")) continue;
                if(door.Locked) { locked++; HingedDoor.SetState(door.Id,true); if(door.IsOpen) Debug.LogError("Locked door opened"); }
                else if(door.Inward) inward++;
                else outward++;
            }
            if(locked!=2 || inward!=2 || outward!=2) Debug.LogError("Vestibule door test failed");
            Physics.SyncTransforms();
            for(int f=0;f<3;f++)
            {
                float start=f*CampusLayout.StoreyHeight;
                float mid=CampusLayout.FirstTurn(f);
                for(int i=0;i<CampusLayout.MainSteps;i++)
                {
                    float top=start+(mid-start)*(i+1)/CampusLayout.MainSteps;
                    float z=CampusLayout.MainStart(f)-(i+.5f)*CampusLayout.MainTread(f);
                    if(!Physics.Raycast(new Vector3(0,top+.08f,z),Vector3.down,.2f))
                        Debug.LogError("Central stair tread missing");
                }
                float landing=CampusLayout.Landing(f);
                foreach(int s in new[]{-1,1})
                {
                    for(int i=0;i<CampusLayout.SideSteps;i++)
                    {
                        float top=mid+(landing-mid)*(i+1)/CampusLayout.SideSteps;
                        float x=s*(2.1f+(i+.5f)*CampusLayout.SideTread);
                        if(!Physics.Raycast(new Vector3(x,top+.08f,CampusLayout.StairTurn),Vector3.down,.2f))
                            Debug.LogError("Side stair tread missing");
                    }
                    for(int i=0;i<CampusLayout.ReturnSteps;i++)
                    {
                        float top=landing+((f+1)*CampusLayout.StoreyHeight-landing)*(i+1)/CampusLayout.ReturnSteps;
                        float z=CampusLayout.ReturnStart+(i+.5f)*CampusLayout.ReturnTread;
                        if(!Physics.Raycast(new Vector3(s*CampusLayout.StairExit,top+.08f,z),Vector3.down,.2f))
                            Debug.LogError("Return stair tread missing");
                    }
                }
            }
            if(Physics.Raycast(new Vector3(0,1.65f,77.2f),Vector3.back,11.4f))
                Debug.LogError("Lobby approach blocked");
            Debug.Log("Main campus previews saved.");
            Application.Quit();
        }

        IEnumerator Capture(CampusGame game,string prefix)
        {
            foreach(var npc in FindObjectsByType<CampusPatrol>(FindObjectsSortMode.None)) npc.gameObject.SetActive(false);
            var rooms=FindObjectsByType<CampusRoom>(FindObjectsSortMode.None);
            CampusRoom room=null;
            foreach(var r in rooms)
                if(r.Number==CampusWorld.RollRoom) { room=r; break; }
            if(!room) { Debug.LogError("Preview room missing"); yield break; }
            var camera=game.View;
            camera.transform.SetParent(null);
            camera.fieldOfView=85;
            game.Torch.enabled=false;
            game.View.GetComponent<HeldItems>().Show(null);
            Vector3 position=room.transform.TransformPoint(new Vector3(room.Width/2-1.2f,1.6f,-room.Length/2+1.5f));
            game.Teleport(position);
            game.enabled=false;
            camera.transform.position=position;
            camera.transform.LookAt(room.transform.TransformPoint(new Vector3(0,1.5f,room.Length/2-.4f)));
            CampusWorld.UpdateLights(position);
            yield return new WaitForSeconds(.5f);
            CampusWorld.UpdateLights(position);
            yield return null;
            Save(camera,prefix+"-classroom.png");
            camera.transform.position=room.transform.TransformPoint(new Vector3(0,1.6f,-room.Length/2-3));
            camera.transform.LookAt(room.transform.TransformPoint(new Vector3(0,2.35f,-room.Length/2)));
            yield return null;
            Save(camera,prefix+"-door.png");
            camera.transform.position=room.transform.TransformPoint(new Vector3(0,1.6f,-room.Length/2-1.45f));
            camera.transform.LookAt(room.transform.TransformPoint(new Vector3(15,1.6f,-room.Length/2-1.45f)));
            yield return null;
            Save(camera,prefix+"-corridor.png");
            foreach(var r in rooms)
            {
                if(r.Kind!="classroom" || !r.Number.StartsWith("Б-2") ||
                    !int.TryParse(r.Number.Substring(r.Number.LastIndexOf('-')+1),out int id) || id%3!=0) continue;
                camera.transform.position=r.transform.TransformPoint(new Vector3(2,1.6f,-r.Length/2+2));
                camera.transform.LookAt(r.transform.TransformPoint(new Vector3(0,2,r.Length/2-1)));
                yield return new WaitForSeconds(.45f);
                CampusWorld.UpdateLights(camera.transform.position);
                yield return null;
                Save(camera,prefix+"-projector.png");
                break;
            }
            camera.transform.position=CampusWorld.MapPoint(new Vector3(0,2.1f,38));
            camera.transform.LookAt(CampusWorld.MapPoint(new Vector3(0,5.6f,29)));
            CampusWorld.UpdateLights(camera.transform.position);
            yield return new WaitForSeconds(.5f);
            CampusWorld.UpdateLights(camera.transform.position);
            yield return null;
            Save(camera,prefix+"-sign.png");
            foreach(string id in new [] {"50-201","50-202","50-203","50-204"})
            {
                CampusRoom facility=Array.Find(rooms,r=>r.Number==id);
                if(!facility) { Debug.LogError("Missing facility "+id); continue; }
                camera.transform.position=facility.transform.TransformPoint(new Vector3(facility.Width/2-1.5f,1.6f,-facility.Length/2+1.5f));
                camera.transform.LookAt(facility.transform.TransformPoint(new Vector3(0,1.5f,facility.Length/2-1)));
                yield return new WaitForSeconds(.45f);
                CampusWorld.UpdateLights(camera.transform.position);
                yield return null;
                Save(camera,prefix+"-"+id+".png");
            }
            var stalls=FindObjectsByType<RestroomStall>(FindObjectsSortMode.None);
            if(stalls.Length==0 || !stalls[0].Contains(stalls[0].transform.position) ||
                stalls[0].Contains(stalls[0].transform.TransformPoint(new Vector3(2,0,0))))
                Debug.LogError("Restroom bounds test failed");
            else
            {
                camera.transform.position=stalls[0].transform.TransformPoint(new Vector3(0,1.6f,-.95f));
                camera.transform.LookAt(stalls[0].transform.TransformPoint(new Vector3(0,.7f,.4f)));
                yield return new WaitForSeconds(.45f);
                CampusWorld.UpdateLights(camera.transform.position);
                yield return null;
                Save(camera,prefix+"-stall.png");
            }
            game.Decontaminate();
            game.AdvanceRadiation(1.79f);
            bool ok=game.Radiation==0;
            game.AdvanceRadiation(.02f);
            ok &= game.Radiation==1;
            game.Decontaminate();
            game.AdvanceRadiation(180);
            ok &= game.Radiation==100;
            game.Decontaminate();
            if(stalls.Length>0)
            {
                var actions=FindObjectsByType<WorldAction>(FindObjectsSortMode.None);
                var toilet=Array.Find(actions,a=>a.Stall==stalls[0]);
                if(!toilet) ok=false;
                else
                {
                    game.AdvanceRadiation(10);
                    game.Teleport(stalls[0].transform.TransformPoint(new Vector3(2,.1f,0)));
                    toilet.Use(game);
                    ok &= game.Radiation>0;
                    game.Teleport(stalls[0].transform.TransformPoint(new Vector3(0,.1f,-.8f)));
                    toilet.Use(game);
                    ok &= game.Radiation==0;
                }
            }
            if(!ok || game.Radiation!=0) Debug.LogError("Radiation test failed");
            Debug.Log("Room previews saved.");
            Application.Quit();
        }

        static void Save(Camera camera,string path)
        {
            var target=new RenderTexture(1440,810,24);
            var image=new Texture2D(1440,810,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            camera.targetTexture=target; camera.Render(); RenderTexture.active=target;
            image.ReadPixels(new Rect(0,0,1440,810),0,0); image.Apply();
            File.WriteAllBytes(path,image.EncodeToPNG());
            camera.targetTexture=null; RenderTexture.active=previous;
            Destroy(target); Destroy(image);
        }
    }
}
