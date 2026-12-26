using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace LastLecture
{
    // Copy to Assets/Scripts in a test build. Run with --actions-check solo, host or client.
    public sealed partial class CampusGame
    {
        int failures;
        IEnumerator ActionShot(string prefix,string label)
        {
            yield return new WaitForSeconds(.25f);
            CampusWorld.UpdateLights(Player.position);
            yield return null;
            yield return new WaitForEndOfFrame();
            yield return null;
            var target=new RenderTexture(Screen.width,Screen.height,24);
            View.targetTexture=target;
            View.Render();
            View.targetTexture=null;
            var active=RenderTexture.active;
            RenderTexture.active=target;
            var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0); tex.Apply();
            System.IO.File.WriteAllBytes(prefix+"-"+label+".png",tex.EncodeToPNG());
            RenderTexture.active=active;
            Destroy(target); Destroy(tex);
            if(label=="dial")
            {
                // The hidden Windows player can skip IMGUI repaint. Inspect the same GPU
                // dial texture used by the live HUD, independently from the camera pass.
                if(!dial) dial=MakeDial();
                var rt=RenderTexture.GetTemporary(dial.width,dial.height,0);
                Graphics.Blit(dial,rt);
                RenderTexture.active=rt;
                var copy=new Texture2D(dial.width,dial.height);
                copy.ReadPixels(new Rect(0,0,dial.width,dial.height),0,0);
                copy.Apply();
                System.IO.File.WriteAllBytes(prefix+"-sector.png",copy.EncodeToPNG());
                bool matches=true;
                for(int deg=0;deg<360;deg++)
                {
                    if(Mathf.Abs(Mathf.Abs(Mathf.DeltaAngle(sector,deg))-HalfWidth)<1) continue;
                    float a=deg*Mathf.Deg2Rad;
                    var pixel=copy.GetPixel((int)(256+199*Mathf.Sin(a)),(int)(256+199*Mathf.Cos(a)));
                    matches &= (pixel.g-pixel.r>.18f)==(Mathf.Abs(Mathf.DeltaAngle(sector,deg))<HalfWidth);
                }
                Check(matches,"dial sector matches hit test");
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(rt); Destroy(copy);
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RunChecks()
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"--actions-check");
            if(i<0 || i+1>=args.Length) return;
            if(!Instance) StartGame();
            Instance.hudPreview=true; Instance.voice.enabled=false;
            Instance.StartCoroutine(Instance.CheckActions(args[i+1]));
        }
        void Check(bool success,string label)
        {
            Debug.Log("ACTIONS "+(success?"OK ":"FAIL ")+label);
            if(!success) failures++;
        }
        IEnumerator Until(Func<bool> done,string name)
        {
            float timeout=Time.realtimeSinceStartup+22;
            while(!done() && Time.realtimeSinceStartup<timeout) yield return null;
            Check(done(),name);
        }
        IEnumerator CheckActions(string role)
        {
            foreach(var npc in FindObjectsByType<CampusPatrol>(FindObjectsSortMode.None)) npc.enabled=false;
            yield return null;
            var high=CampusWorld.Routes.First(r=>r.Access==Access.Boost);
            var upper=CampusWorld.Routes.First(r=>r.Access==Access.Ladder);
            var unit=FindObjectsByType<WorldAction>(FindObjectsSortMode.None).First(a=>a.Kind=="power");
            var door=HingedDoor.Find("cabinet-0");
            var ladder=CampusWorld.LadderPickup;
            Vector3 foot=CampusWorld.LadderPosition+Vector3.back*.64f;
            void Grab()
            {
                Teleport(ladder.transform.position+Vector3.back);
                session.LadderAction("take");
                Check(Equipped=="Стремянка","solo grip");
            }
            if(role=="host" || role=="client")
            {
                bool host=role=="host";
                if(host)
                {
                    Grab(); Teleport(foot); Physics.SyncTransforms(); session.Host();
                }
                else
                {
                    Teleport(foot+Vector3.right);
                    session.Join("127.0.0.1");
                }
                yield return Until(()=>session.Students.Any(),"connected");
                yield return new WaitForSeconds(.4f);
                Check(ladder.activeSelf && Equipped==null,"solo carry cleared on join");
                if(host)
                {
                    session.LadderAction("take");
                    session.LadderAction("place");
                    Check(session.Ladder.Waiting && !LadderPlaced,"one cannot place");
                }
                else
                {
                    yield return Until(()=>session.Ladder.Prompt.Contains("Помочь"),"second grip requested");
                    session.LadderAction("take");
                }
                yield return Until(()=>session.Ladder.Carrying,"paired");
                yield return new WaitForSeconds(.45f);
                if(host) session.LadderAction("drop");
                yield return Until(()=>ladder.activeSelf,"drop");
                if(host) session.LadderAction("take");
                else
                {
                    yield return Until(()=>session.Ladder.Prompt.Contains("Помочь"),"second invite");
                    session.LadderAction("take");
                }
                yield return Until(()=>session.Ladder.Carrying,"paired again");
                if(System.Array.IndexOf(Environment.GetCommandLineArgs(),"--disconnect-check")>=0)
                {
                    if(!host) { yield return new WaitForSeconds(.7f); session.Stop(); }
                    else
                    {
                        yield return Until(()=>!session.Multiplayer && ladder.activeSelf,"drop on disconnect");
                        session.LadderAction("take");
                        Check(Equipped=="Стремянка","solo fallback");
                    }
                    Debug.Log("ACTIONS DONE disconnect "+role+" failures="+failures);
                    Application.Quit(failures);
                    yield break;
                }
                if(!host) session.LadderAction("place");
                yield return Until(()=>LadderPlaced,"placed for both");
                Teleport(new Vector3(host?99.35f:98.65f,.04f,-1.2f));
                if(host)
                {
                    braced=true;
                    yield return Until(()=>session.Students.Any(s=>s.Pose==StudentPose.Boost),"boost replicated");
                    braced=false;

                }
                else
                {
                    yield return Until(()=>session.CanBoost(high),"partner crouched");
                    Check(StartWindow(high,true),"boost accepted");
                    yield return new WaitForSeconds(.5f);
                    if(Busy) AnimateMovement(2);
                    Teleport(unit.transform.position+Vector3.back*2.7f-Vector3.up*.79f);
                    yield return new WaitForSeconds(.35f);
                    StartRepair(unit);
                    for(int i=0;i<3;i++)
                    {
                        PoseTime=Sector/360;
                        StepRepair(0,true);
                        StepRepair(.5f,false);
                    }
                }
                yield return Until(()=>Power,"power shared");
                if(host)
                {
                    Teleport(door.transform.TransformPoint(0,.05f,1)); HideIn(door); AnimateMovement(1.3f);
                    Check(Hidden,"host hidden");
                    yield return new WaitForSeconds(1.2f);
                    LeaveLocker(); AnimateMovement(1.4f);
                    AdvancePower(200);
                }
                else
                {
                    yield return Until(()=>session.Occupied(door.Id),"cabinet occupied");
                    Teleport(door.transform.TransformPoint(0,.05f,1)); HideIn(door);
                    Check(!Busy,"second occupant denied");
                }
                yield return Until(()=>!Power && !session.Occupied(door.Id),"outage and release");
                yield return new WaitForSeconds(.35f);
                session.Stop();
            }
            else
            {
                bool visuals=role=="visual";
                string prefix=Environment.GetEnvironmentVariable("TRAVERSAL_SHOTS")??"traversal";
                void Face(Vector3 target)
                {
                    View.transform.LookAt(target);
                    CampusWorld.UpdateLights(Player.position);
                    Physics.SyncTransforms();
                }
                Physics.SyncTransforms();
                var guard=CampusPatrol.Guard;
                var lamp=guard.GetComponentInChildren<Light>();
                Teleport(new Vector3(3,.05f,111));
                Vector3 on=lamp.transform.position+lamp.transform.forward*4;
                Check(guard.CanSee(on),"beam centre");
                Check(!guard.CanSee(lamp.transform.position+lamp.transform.TransformDirection(new Vector3(.5f,0,1))*4),"outside cone");
                lamp.enabled=false; Check(!guard.CanSee(on),"lamp off"); lamp.enabled=true;
                var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.transform.position=(lamp.transform.position+on)*.5f; Physics.SyncTransforms();
                Check(!guard.CanSee(on),"wall occludes"); block.SetActive(false);
                if(visuals) { Face((on+guard.transform.position)*.5f+Vector3.up*.83f); yield return ActionShot(prefix,"beam"); }
                var bytes=Enumerable.Repeat((byte)64,3200).ToArray();
                var avatar=new GameObject("speech").AddComponent<RemoteStudent>();
                avatar.Initialize(12); avatar.SetPose(guard.transform.position+Vector3.right*4,0,StudentPose.Stand,0);
                var field=typeof(LocalSession).GetField("avatars",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var peers=(System.Collections.Generic.Dictionary<int,RemoteStudent>)field.GetValue(session);
                peers.Add(12,avatar);
                voice.Receive(12,Convert.ToBase64String(bytes));
                var targetField=typeof(CampusPatrol).GetField("destination",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                Check(Vector3.Distance((Vector3)targetField.GetValue(guard),avatar.Feet)<.02f,"remote speech investigate");
                voice.Remove(12); peers.Remove(12); Destroy(avatar.gameObject);
                foreach(var route in CampusWorld.Routes)
                {
                    Teleport(new Vector3(route.Sill.x,.05f,route.Sill.z-1));
                    Physics.SyncTransforms();
                    if(route.Access!=Access.Vault) Check(!StartWindow(route,true),"blocked "+route.Access);
                    else
                    {
                        Check(StartWindow(route,true),"vault "+route.Sill);
                        if(Busy) AnimateMovement(2);
                        Check(controller.enabled && Player.position.z>route.Sill.z,"vault lands");
                    }
                }
                Grab(); session.LadderAction("place");
                Check(!LadderPlaced,"wrong site rejected");
                Teleport(foot); session.LadderAction("place");
                Check(LadderPlaced && Equipped==null,"solo placed");
                if(visuals)
                {
                    Teleport(new Vector3(96,.05f,-7));
                    Face(upper.Sill-Vector3.up*1.6f); yield return ActionShot(prefix,"yard");
                }
                Teleport(foot); Physics.SyncTransforms();
                Check(StartWindow(upper,true),"climb");
                if(Busy)
                {
                    AnimateMovement(1.8f);
                    Check(Player.position.y>1 && Player.position.y<3.6f,"mid-climb");
                    if(visuals) yield return ActionShot(prefix,"climb");
                    AnimateMovement(2);
                }
                Check(controller.enabled && Vector3.Distance(Player.position,CampusWorld.LadderLanding)<.2f,"landing");
                Check(History.Contains("archive|"),"archive opened");
                Check(StartWindow(upper,false),"descent");
                if(Busy) AnimateMovement(4);
                Check(controller.enabled && Vector3.Distance(Player.position,foot)<.2f,"back outside");
                Teleport(door.transform.TransformPoint(0,.05f,1));
                HideIn(door); if(Busy) AnimateMovement(1.2f);
                Check(Hidden && !door.IsOpen && !Torch.enabled && session.Occupied(door.Id),"hidden");
                if(visuals) { CampusWorld.UpdateLights(Player.position); yield return new WaitForSeconds(.5f); yield return ActionShot(prefix,"hidden"); }
                LeaveLocker(); if(Busy) AnimateMovement(1);
                Check(!Busy && controller.enabled && !session.Occupied(door.Id),"left locker");
                Teleport(unit.transform.position+Vector3.back*2.7f-Vector3.up*.79f);
                Face(unit.transform.position);
                StartRepair(unit);
                StepRepair(0,true);
                Check(!Power && contacts==0 && miss,"miss");
                StepRepair(1,false);
                for(int i=1;i<=3;i++)
                {
                    PoseTime=Sector/360;
                    if(visuals && i==2) yield return ActionShot(prefix,"dial");
                    StepRepair(0,true);
                    Check(Power==(i==3),"contact "+i);
                    StepRepair(.5f,false);
                }
                AdvancePower(200);
                Check(!Power && PowerCycle==2,"outage");
                StartRepair(unit);
                StepRepair(4,false);
                StepRepair(.03f,false);
                Check(!Power && miss && contacts==0,"missed revolution");
                StopRepair();
                Check(!Busy && controller.enabled,"cancel repair");
            }
            Debug.Log("ACTIONS DONE "+role+" failures="+failures);
            Application.Quit(failures);
        }
    }
}
