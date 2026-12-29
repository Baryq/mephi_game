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
            if(!Application.isBatchMode) yield return new WaitForEndOfFrame();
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
            bool yardView=role=="yardview";
            bool vaultTest=role=="windowview" || yardView || role=="vault";
            if(role=="observer" || role=="shoulder" || vaultTest)
            {
                bool watch=role=="observer" || role=="windowview" || yardView;
                var opening=CampusWorld.Routes.First(r=>r.Access==Access.Vault);
                var sill=opening.Sill;
                var gate=FindObjectsByType<HingedDoor>().Where(d=>d.Id.StartsWith("main-bay-") && d.RightLeaf)
                    .OrderByDescending(d=>d.transform.position.z).ThenBy(d=>d.transform.position.x).First();
                var frame=gate.transform;
                Teleport(yardView ? new Vector3(sill.x+1.6f,opening.Floor(true)+.05f,sill.z-1.64f) :
                    vaultTest ? (watch ? new Vector3(sill.x-2.15f,.05f,sill.z+1.73f) :
                    new Vector3(sill.x,opening.Floor(true)+.05f,sill.z-1)) :
                    frame.TransformPoint(watch?new Vector3(2.16f,.05f,2.37f):new Vector3(.38f,.05f,.95f)));
                Player.rotation=Quaternion.Euler(0,yaw=vaultTest&&!watch?0:180,0);
                Physics.SyncTransforms();
                if(watch) session.Host(); else session.Join("127.0.0.1");
                Debug.Log("SHOULDER ready "+role);
                yield return Until(()=>session.Students.Any(),"connected");
                if(watch)
                {
                    var peer=session.Students.First();
                    var path=Environment.GetEnvironmentVariable("TRAVERSAL_SHOTS");
                    View.transform.LookAt(vaultTest?sill+(yardView?new Vector3(0,-.17f,-.48f):new Vector3(0,.22f,.54f)):frame.TransformPoint(.37f,.84f,.18f));
                    View.fieldOfView=yardView?80:vaultTest?63:51;
                    Torch.intensity=.32f;
                    Torch.enabled=true;
                    CampusWorld.UpdateLights(Player.position);
                    var rt=new RenderTexture(960,540,24);
                    var tex=new Texture2D(960,540,TextureFormat.RGB24,false);
                    float start=Time.time,next=0;
                    bool leaned=false,passed=false;
                    while(Time.time-start<7)
                    {
                        float t=Time.time-start;
                        if(vaultTest)
                        {
                            leaned|=peer.Pose==StudentPose.Vault && peer.Feet.y>sill.y-.1f;
                            passed|=peer.Pose==StudentPose.Stand && Mathf.Abs(peer.Feet.x-sill.x)<.2f &&
                                peer.Feet.z>sill.z+.85f && Mathf.Abs(peer.Feet.y)<.13f;
                        }
                        else if(peer.Pose==StudentPose.Push && peer.Progress>.23f && peer.Progress<.55f)
                        {
                            gate.PushFrame(out _,out var n,out _);
                            leaned|=Vector3.Dot(peer.transform.right,n)>.8f;
                        }
                        if(!vaultTest) passed|=gate.IsOpen && frame.InverseTransformPoint(peer.Feet).z<-.6f;
                        if(t>=next)
                        {
                            next=t+1f/30;
                            View.targetTexture=rt; View.Render(); View.targetTexture=null;
                            var old=RenderTexture.active; RenderTexture.active=rt;
                            tex.ReadPixels(new Rect(0,0,960,540),0,0); tex.Apply(); RenderTexture.active=old;
                            System.IO.File.WriteAllBytes(path+"/"+Mathf.RoundToInt(t*1000).ToString("D5")+".jpg",tex.EncodeToJPG(94));
                        }
                        yield return null;
                    }
                    Check(leaned,vaultTest?"observer sees vault":"observer sees right shoulder"); Check(passed,"observer sees passage");
                    Destroy(rt); Destroy(tex);
                }
                else if(vaultTest)
                {
                    yield return new WaitForSeconds(1.7f);
                    controller.Move(Vector3.down*.14f);
                    Check(controller.isGrounded && StartWindow(opening,true),"vault from courtyard");
                    while(Busy) { AnimateMovement(Time.deltaTime); yield return null; }
                    Check(Player.position.z>sill.z && controller.enabled,"vault inside");
                    yield return new WaitForSeconds(1.25f);
                    Check(StartWindow(opening,false),"vault back");
                    while(Busy) { AnimateMovement(Time.deltaTime); yield return null; }
                    Check(Player.position.z<sill.z && controller.enabled,"vault outside");
                    yield return new WaitForSeconds(3);
                }
                else
                {
                    yield return new WaitForSeconds(1.7f);
                    pressing=gate; pushEye=View.transform.localPosition;
                    awaitingPush=true; hands.Hide(); session.Push(gate,true);
                    yield return Until(()=>gate.Pusher==session.Self,"shoulder granted");
                    while(pressing && !gate.IsOpen)
                    {
                        PoseTime=gate.PushProgress;
                        FollowLeaf(Time.deltaTime);
                        yield return null;
                    }
                    Check(gate.IsOpen,"shoulder complete");
                    Check(!gate.OtherLeaf.IsOpen && gate.OtherLeaf.SwingFraction==0,"other leaf stays closed");
                    yield return new WaitForSeconds(3);
                }
                Debug.Log("SHOULDER done failures="+failures);
                Application.Quit(failures); yield break;
            }
            if(role=="intro")
            {
                string path=Environment.GetEnvironmentVariable("TRAVERSAL_SHOTS")??"traversal";
                CampusWorld.SetBlackout(true);
                Torch.enabled=false;
                View.transform.localRotation=Quaternion.Euler(15,0,0);
                Haunting(Player.position);
                yield return ActionShot(path,"entry");
                var room=HingedDoor.Find("room-"+CampusWorld.RollRoom);
                Teleport(room.transform.TransformPoint(.94f,.045f,6.6f));
                Physics.SyncTransforms();
                var center=CampusWorld.RollBook-Vector3.up*.8f;
                View.transform.LookAt(center+Vector3.up*.775f-Vector3.forward*.43f);
                yield return ActionShot(path,"red");
                Check(Physics.Raycast(View.transform.position,View.transform.forward,out var hit,2.1f) && hit.collider.name=="Парта","desktop reachable");
                TouchBook();
                EnterDesk(center); UpdateDesk(1);
                Player.rotation=Quaternion.LookRotation(room.transform.position-Player.position);
                View.transform.localRotation=Quaternion.identity;
                yield return ActionShot(path,"desk");
                Application.Quit(failures);
                yield break;
            }
            var high=CampusWorld.Routes.First(r=>r.Access==Access.Boost);
            var upper=CampusWorld.Routes.First(r=>r.Access==Access.Ladder);
            var unit=CampusWorld.Generators[0];
            var spawnPoint=CampusWorld.MapPoint(new Vector3(0,.15f,39));
            var approach=CampusWorld.GatePoint+Vector3.back*1.35f+Vector3.up*.06f;
            if(role=="gate")
            {
                string path=Environment.GetEnvironmentVariable("TRAVERSAL_SHOTS")??"traversal";
                Teleport(spawnPoint);
                View.transform.LookAt(spawnPoint+new Vector3(-.2f,.77f,-1.92f));
                CampusWorld.UpdateLights(Player.position);
                yield return ActionShot(path,"tools");
                session.ClaimGear(Cutters); SyncHeld();
                Teleport(approach+Vector3.back*3);
                View.transform.LookAt(CampusWorld.GatePoint+Vector3.up*1.3f);
                CampusWorld.UpdateLights(Player.position);
                yield return ActionShot(path,"fence");
                Teleport(approach);
                View.transform.LookAt(CampusWorld.GatePoint+Vector3.up*1.1f);
                held.MoveCutters(.45f);
                yield return ActionShot(path,"cut");
                Application.Quit(failures); yield break;
            }
            Check(CampusWorld.Generators.Count==2,"two courtyard generators");
            var panel=FindObjectsByType<HingedDoor>(FindObjectsSortMode.None)
                .Where(d=>d.Id.StartsWith("room-") && Mathf.Abs(d.transform.position.y)<.2f)
                .OrderBy(d=>d.Id,StringComparer.Ordinal).First();
            var door=HingedDoor.Find("cabinet-0");
            var heavy=FindObjectsByType<HingedDoor>().OrderBy(d=>d.Id,StringComparer.Ordinal).First(d=>d.Id.StartsWith("main-bay-") && d.RightLeaf);
            var locked=FindObjectsByType<HingedDoor>().OrderBy(d=>d.Id,StringComparer.Ordinal).First(d=>d.Id.StartsWith("main-bay-") && d.Locked);
            var guard=CampusPatrol.Guard;
            var targetField=typeof(CampusPatrol).GetField("destination",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            Vector3 Heard() => (Vector3)targetField.GetValue(guard);
            if(role=="stairs")
            {
                var patrols=FindObjectsByType<CampusPatrol>();
                Check(patrols.Length==4 && patrols.Count(p=>p.GetComponentInChildren<Light>())==1,"one guard and three teachers");
                Teleport(new Vector3(3,.05f,111));
                Check(patrols.All(n=>Physics.GetIgnoreCollision(controller,n.GetComponent<CharacterController>())),"doorway passage");
                foreach(bool desk in new[]{true,false})
                {
                    Vector3 feet=guard.transform.position+guard.transform.forward*4;
                    var action=desk?StudentPose.UnderDesk:StudentPose.Enter;
                    var hidden=desk?StudentPose.UnderDesk:StudentPose.Hidden;
                    Check(guard.Locate(7,action,.05f,ref feet),"seen entry "+action);
                    var lamp=guard.GetComponentInChildren<Light>(); lamp.enabled=false;
                    Check(guard.Locate(7,hidden,1,ref feet),"remembers "+hidden);
                    guard.Locate(7,StudentPose.Stand,0,ref feet);
                    Check(!guard.Locate(7,action,.05f,ref feet) && !guard.Locate(7,hidden,1,ref feet),"unseen "+hidden);
                    lamp.enabled=true;
                }
                var body=guard.GetComponent<CharacterController>();
                var chase=typeof(CampusPatrol).GetField("chasing",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var state=typeof(CampusPatrol).GetField("stairs",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var stairs=(PatrolStairs)state.GetValue(guard);
                var middle=CampusLayout.CentralRoute(1,0);
                body.enabled=false;
                guard.transform.SetPositionAndRotation(middle[0]+Vector3.forward*3+Vector3.up*.06f,Quaternion.Euler(0,180,0));
                body.enabled=true;
                Teleport(middle[0]+Vector3.up*.06f);
                Physics.SyncTransforms();
                guard.Pursue(this,.02f);
                Check((bool)chase.GetValue(guard),"sees player at foot of main stairs");
                for(int i=1;i<=270;i++)
                {
                    float t=i/90f;
                    Teleport((t<1?Vector3.Lerp(middle[0],middle[1],t):t<2?Vector3.Lerp(middle[1],middle[2],t-1):Vector3.Lerp(middle[2],middle[3],t-2))+Vector3.up*.08f);
                    if(i%14==0) session.Step();
                    guard.Pursue(this,.02f);
                }
                for(int i=0;i<350 && guard.transform.position.y<3.32f;i++) guard.Pursue(this,.02f);
                Check(guard.transform.position.y>3.3f,"live pursuit round landing "+guard.transform.position);
                stairs.Reset();
                Teleport(new Vector3(3,.05f,111));
                chase.SetValue(guard,true);
                foreach(var path in PatrolStairs.Flights)
                foreach(bool up in new[]{true,false})
                {
                    var startAt=up?path.First():path.Last();
                    var goal=up?path.Last():path.First();
                    body.enabled=false; guard.transform.position=startAt+Vector3.up*.06f; body.enabled=true;
                    Physics.SyncTransforms();
                    targetField.SetValue(guard,goal);
                    for(int i=0;i<600;i++)
                    {
                        guard.Navigate(this,.02f);
                        if(!stairs.Active && Vector3.Distance(goal,guard.transform.position)<.4f) break;
                    }
                    Check(!stairs.Active && Vector3.Distance(goal,guard.transform.position)<.4f,
                        "flight "+startAt+" to "+goal+" reached "+guard.transform.position);
                    if(stairs.Active) stairs.Reset();
                }
                Debug.Log("ACTIONS DONE stairs failures="+failures);
                Application.Quit(failures); yield break;
            }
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
                Teleport(new Vector3(high.Sill.x+(host?-.35f:.35f),high.Floor(true)+.04f,high.Sill.z-1.2f));
                if(host)
                {
                    braced=true;
                    yield return Until(()=>session.Students.Any(s=>s.Pose==StudentPose.Boost),"boost replicated");
                    braced=false;
                    yield return Until(()=>panel.Holder>0,"remote door brace");
                    session.PushOpen(panel);
                    Check(!panel.IsOpen,"host respects brace");
                    yield return Until(()=>panel.Rest>0,"remote brace released");
                    yield return Until(()=>heavy.PushProgress>.1f && !heavy.IsOpen,"host sees gradual push");
                    yield return Until(()=>heavy.IsOpen,"host sees heavy open");
                    Check(!heavy.OtherLeaf.IsOpen && heavy.OtherLeaf.SwingFraction==0,"host sees only right leaf");
                    yield return Until(()=>session.Unlocked,"host sees cut");
                    yield return Until(()=>BlockedFor(unit)>0,"host sees generator fault");
                    StartRepair(unit);
                    Check(!repairing,"host cannot bypass lock");
                    yield return new WaitForSeconds(.45f);
                    AdvancePower(60); session.SyncPower();
                }
                else
                {
                    yield return Until(()=>session.CanBoost(high),"partner crouched");
                    Check(StartWindow(high,true),"boost accepted");
                    yield return new WaitForSeconds(.5f);
                    if(Busy) AnimateMovement(2);
                    Teleport(panel.transform.TransformPoint(0,.05f,1));
                    yield return new WaitForSeconds(.4f);
                    session.Hold(panel,true);
                    yield return Until(()=>panel.Holder==session.Self,"client brace granted");
                    yield return new WaitForSeconds(.35f);
                    session.Hold(panel,false);
                    yield return Until(()=>panel.Rest>0,"client brace recovery");
                    Teleport(heavy.transform.TransformPoint(.2f,.05f,-1));
                    yield return new WaitForSeconds(.45f);
                    session.Push(heavy,true);
                    yield return Until(()=>heavy.PushProgress>.1f && !heavy.IsOpen,"client gradual push");
                    yield return Until(()=>heavy.IsOpen,"client heavy open");
                    Check(!heavy.OtherLeaf.IsOpen && heavy.OtherLeaf.SwingFraction==0,"client sees only right leaf");
                    Teleport(spawnPoint); yield return new WaitForSeconds(.45f);
                    session.ClaimGear(Cutters);
                    yield return Until(()=>Equipped==Cutters,"client took cutters");
                    Teleport(approach); yield return new WaitForSeconds(.45f);
                    session.Cut("start");
                    yield return Until(()=>session.Cutting==session.Self && session.CutSeconds>=4,"timed cut");
                    session.Cut("finish");
                    yield return Until(()=>session.Unlocked,"client sees cut");
                    Teleport(unit.transform.position+Vector3.back*1.55f-Vector3.up*.94f);
                    yield return new WaitForSeconds(.35f);
                    StartRepair(unit);
                    StepRepair(0,true);
                    yield return Until(()=>BlockedFor(unit)>0,"client sees generator fault");
                    yield return Until(()=>BlockedFor(unit)==0,"shared lock expired");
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
                // Patrols are frozen here. Test quieter signals before the high-priority ringtone.
                var stepPoint=guard.transform.position+Vector3.right*3;
                var talkPoint=guard.transform.position-Vector3.right*3;
                if(host)
                {
                    yield return Until(()=>Vector3.Distance(Heard(),stepPoint)<.12f,"host hears client step");
                    yield return Until(()=>Vector3.Distance(Heard(),talkPoint)<.12f,"host hears client voice");
                }
                else
                {
                    Teleport(stepPoint); yield return new WaitForSeconds(.4f);
                    session.Step(); yield return new WaitForSeconds(.35f);
                    Teleport(talkPoint); yield return new WaitForSeconds(.4f);
                    session.PublishVoice(Convert.ToBase64String(Enumerable.Repeat((byte)64,3200).ToArray()));
                }
                var roomDoor=HingedDoor.Find("room-"+CampusWorld.RollRoom);
                Teleport(roomDoor.transform.TransformPoint(.65f,.06f,.64f));
                yield return new WaitForSeconds(.4f);
                Teleport(CampusWorld.MapPoint(new Vector3(0,.15f,39)));
                yield return new WaitForSeconds(.5f);
                session.ClaimGear(host?Second:First);
                yield return Until(()=>Equipped==(host?Second:First),"phone acquired");
                yield return Until(()=>session.RadioPartner(session.Self)>=0,"paired phones");
                if(host)
                {
                    Teleport(approach);
                    for(int i=0;i<80;i++) guard.Navigate(this,.02f);
                    var motor=guard.GetComponent<CharacterController>();
                    motor.enabled=false;
                    guard.transform.position=approach+Vector3.back*2;
                    motor.enabled=true;
                    Physics.SyncTransforms();
                }
                yield return new WaitForSeconds(.5f);
                Check(Vector3.Distance(Player.position,session.Students.First().Feet)>24,"outside voice range");
                session.PublishVoice(Convert.ToBase64String(Enumerable.Repeat((byte)64,3200).ToArray()),true);
                yield return Until(()=>voice.Receiving,"remote radio");
                if(host) Check(Vector3.Distance(Heard(),approach)<.12f,"guard hears radio by receiver");
                yield return new WaitForSeconds(.5f);
                if(!host) session.SwitchRadio();
                yield return Until(()=>session.RadioPartner(session.Self)<0,"radio off");
                yield return new WaitForSeconds(.5f);
                if(!host) session.SwitchRadio();
                yield return Until(()=>session.RadioPartner(session.Self)>=0,"radio back on");
                yield return new WaitForSeconds(.4f);
                if(!host) session.DropGear(First);
                yield return Until(()=>session.Placed(First),"phone shared");
                Check(session.RadioPartner(session.Self)<0,"dropped phone disconnects radio");
                if(host) session.Dial(Second);
                yield return Until(()=>session.CallDelay>0 && session.Placed(First),"phone cooldown");
                Teleport(CampusWorld.RollBook-Vector3.up*.8f+Vector3.right);
                yield return new WaitForSeconds(.4f);
                if(!host) TouchBook();
                yield return Until(()=>Calling,"shared roll call");
                yield return new WaitForSeconds(.4f);
                if(host)
                {
                    session.AdvanceCall(9);
                    Check(!Answered,"standing cannot clear");
                    crouch=true; session.AdvanceCall(9); crouch=false;
                }
                yield return Until(()=>Answered,"shared silence");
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
                avatar.Initialize(12,0); avatar.SetPose(guard.transform.position+Vector3.right*4,0,StudentPose.Stand,0);
                var field=typeof(LocalSession).GetField("avatars",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var peers=(System.Collections.Generic.Dictionary<int,RemoteStudent>)field.GetValue(session);
                peers.Add(12,avatar);
                voice.Receive(12,Convert.ToBase64String(bytes));
                Check(Vector3.Distance(Heard(),avatar.Feet)<.02f,"remote speech investigate");
                voice.Remove(12); peers.Remove(12); Destroy(avatar.gameObject);
                for(int i=0;i<50;i++) guard.Navigate(this,.02f);
                Check(!Steps.Travel(Vector3.zero,true,false) && !Steps.Travel(Vector3.right*3,true,true)
                    && !Steps.Travel(Vector3.right,false,false),"stationary, silent and airborne");
                Check(Steps.Travel(Vector3.right*.3f,true,false) && Resources.Load<AudioClip>("Footfall"),"ordinary footfall");
                var body=guard.GetComponent<CharacterController>();
                void PlaceGuard(Vector3 pos)
                {
                    body.enabled=false;
                    guard.transform.position=pos;
                    body.enabled=true;
                    Physics.SyncTransforms();
                }
                PlaceGuard(panel.transform.TransformPoint(0,.05f,-1.2f));
                Teleport(panel.transform.TransformPoint(0,.05f,1));
                Physics.SyncTransforms();
                session.Step();
                Vector3 mark=Heard();
                Check(Vector3.Distance(mark,Player.position)<.02f,"step behind door");
                CampusPatrol.HearStep(guard.transform.position+Vector3.right*10);
                Check(mark==Heard(),"distant step ignored");
                session.Hold(panel,true);
                for(int i=0;i<195;i++) { session.AdvanceDoors(.02f); guard.Navigate(this,.02f); }
                Check(panel.Holder==session.Self && !panel.IsOpen && panel.transform.InverseTransformPoint(guard.transform.position).z<0,"held 3.9 seconds");
                session.AdvanceDoors(.11f); guard.Navigate(this,.02f);
                Check(panel.Holder<0 && panel.Rest>7.9f && panel.IsOpen,"patrol pushes through");
                panel.Toggle(this);
                Check(panel.IsOpen,"cannot instantly shut");
                yield return new WaitForSeconds(.6f);
                Physics.SyncTransforms();
                for(int i=0;i<65;i++) guard.Navigate(this,.02f);
                Check(panel.transform.InverseTransformPoint(guard.transform.position).z>0,"patrol crosses threshold");
                session.AdvanceDoors(2.1f); panel.Toggle(this); session.Hold(panel,true);
                Check(!panel.IsOpen && panel.Holder<0,"cannot chain brace");
                session.AdvanceDoors(6); session.Hold(panel,true);
                Check(panel.Holder==session.Self,"brace recovered");
                session.Hold(panel,false);
                var yard=CampusWorld.MapPoint(new Vector3(0,.05f,35));
                block.transform.position=yard+Vector3.up;
                block.transform.localScale=new Vector3(1,2,2);
                block.SetActive(true);
                PlaceGuard(yard-Vector3.right*3);
                var noise=yard+Vector3.right*3;
                CampusPatrol.HearStep(noise);
                Check(Heard()==mark,"wall muffles step");
                CampusPatrol.HearVoice(noise,12);
                Check(Heard()==noise,"loud voice behind obstacle");
                Teleport(noise+Vector3.forward*3);
                for(int i=0;i<220;i++) guard.Navigate(this,.02f);
                Check(Vector3.Distance(guard.transform.position,noise)<.65f && Heard()==noise,"detour to last sound");
                block.SetActive(false);
                foreach(var route in CampusWorld.Routes)
                {
                    Teleport(new Vector3(route.Sill.x,route.Floor(true)+.05f,route.Sill.z-1));
                    Physics.SyncTransforms();
                    controller.Move(Vector3.down*.14f);
                    Check(controller.isGrounded && route.AtWindow(Player.position,true),"grounded approach "+route.Access);
                    if(route.Access!=Access.Vault) Check(!StartWindow(route,true),"blocked "+route.Access);
                    else
                    {
                        Check(StartWindow(route,true),"vault "+route.Sill);
                        if(Busy) AnimateMovement(2);
                        Check(controller.enabled && route.AtWindow(Player.position,false),"vault lands");
                        Check(StartWindow(route,false),"vault return");
                        if(Busy) AnimateMovement(2);
                        Check(controller.enabled && route.AtWindow(Player.position,true),"vault lands outside");
                    }
                }
                Grab(); session.LadderAction("place");
                Check(!LadderPlaced,"wrong site rejected");
                Teleport(foot); session.LadderAction("place");
                Check(LadderPlaced && Equipped==null,"solo placed");
                if(visuals)
                {
                    Teleport(new Vector3(-96,.05f,-7));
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
                PlaceGuard(door.transform.TransformPoint(0,.05f,2));
                var hiddenFeet=Player.position;
                CampusPatrol.HearRadio(hiddenFeet,session.Self,door);
                Check(Vector3.Distance(Heard(),door.transform.TransformPoint(0,.05f,.75f))<.05f &&
                    !guard.Locate(session.Self,StudentPose.Hidden,1,ref hiddenFeet),"radio draws guard without instant catch");
                PlaceGuard(door.transform.TransformPoint(0,.05f,1.05f));
                Check(guard.Locate(session.Self,StudentPose.Hidden,1,ref hiddenFeet),"radio reveals hiding place up close");
                LeaveLocker(); if(Busy) AnimateMovement(1);
                Check(!Busy && controller.enabled && !session.Occupied(door.Id),"left locker");
                Teleport(heavy.transform.TransformPoint(.2f,.05f,-1));
                session.Push(heavy,true);
                session.AdvanceDoors(1.5f);
                var hinge=heavy.GetComponentInChildren<DoorLeaf>().transform;
                Check(!heavy.IsOpen && Mathf.Abs(Quaternion.Angle(Quaternion.identity,hinge.localRotation)-52.5f)<.2f,"heavy halfway");
                session.Push(heavy,false);
                yield return new WaitForSeconds(.4f);
                Check(!heavy.IsOpen && Quaternion.Angle(Quaternion.identity,hinge.localRotation)<.1f,"push cancelled");
                pressing=heavy;
                pushEye=View.transform.localPosition;
                pushStride=0;
                session.Push(heavy,true);
                for(int frame=1;frame<150;frame++)
                {
                    session.AdvanceDoors(.02f);
                    PoseTime=heavy.PushProgress;
                    Physics.SyncTransforms();
                    FollowLeaf(.02f);
                    if(frame==75) Check(heavy.transform.InverseTransformPoint(Player.position).z>.05f &&
                        Pose==StudentPose.Push,"push follows moving leaf");
                    if(frame==75)
                    {
                        heavy.PushFrame(out _,out var normal,out _);
                        Check(Vector3.Dot(Player.right,normal)>.85f && View.transform.localPosition.y<pushEye.y,
                            "push right shoulder and head lean");
                        Check(!View.GetComponentsInChildren<Transform>().Any(t=>t.name=="Рука"),"push hides hands");
                        StopPush();
                        Check(View.transform.localPosition==pushEye,"push restores camera");
                        yield return new WaitForSeconds(.4f);
                        Check(heavy.SwingFraction>0 && heavy.SwingFraction<.5f,"push return stops short of player");
                        pressing=heavy;
                        session.Push(heavy,true);
                        session.AdvanceDoors((.5f-heavy.PushProgress)*HingedDoor.PushDuration);
                    }
                }
                Check(heavy.transform.InverseTransformPoint(Player.position).z>.72f,"push walks through threshold");
                session.AdvanceDoors(.03f);
                Check(heavy.IsOpen,"heavy full push");
                var left=heavy.OtherLeaf;
                Physics.SyncTransforms();
                bool Solid(HingedDoor leaf) => Physics.Raycast(leaf.PassageCenter+Vector3.up-leaf.transform.forward,
                    leaf.transform.forward,out var hit,1.35f) && hit.collider.GetComponentInParent<WorldAction>()?.Door==leaf;
                Check(Solid(left) && !Solid(heavy) && left.SwingFraction==0,"right passage only");
                Teleport(left.PassageCenter-left.transform.forward+Vector3.up*.05f);
                session.Push(left,true); session.AdvanceDoors(3.01f);
                Check(heavy.IsOpen && left.IsOpen,"second leaf opens independently");
                heavy.Toggle(this);
                yield return new WaitForSeconds(.65f);
                Physics.SyncTransforms();
                Check(Solid(heavy) && !Solid(left) && left.IsOpen,"left passage only");
                var lab=FindObjectsByType<HingedDoor>().First(d=>d.Id.StartsWith("lab-"));
                session.TryHandle(lab,0);
                Check(lab.Checking && lab.Locked && !lab.IsOpen && lab.GetComponentInChildren<WorldAction>().Door==lab,"locked lab handle");
                Teleport(locked.transform.TransformPoint(.1f,.05f,-1));
                Message("");
                pressing=locked; checkingElapsed=0;
                session.TryHandle(locked,0);
                WorkDoor();
                Check(Notice!="Дверь заперта" && !locked.Prompt.Contains("заперта"),"no early locked notice");
                yield return new WaitForSeconds(.29f);
                var lever=locked.GetComponentInChildren<DoorLeaf>().transform.Find("Ось ручки");
                Check(locked.Checking && Quaternion.Angle(Quaternion.identity,lever.localRotation)>1,"handle moves");
                yield return new WaitForSeconds(.65f);
                checkingElapsed=HingedDoor.CheckDuration;
                WorkDoor();
                Check(!pressing && Notice=="Дверь заперта","locked notice after attempt");
                Check(!locked.Checking && !locked.IsOpen && Quaternion.Angle(Quaternion.identity,lever.localRotation)<.1f,"locked handle returns");
                Teleport(approach);
                StartRepair(unit); session.Cut("start");
                Check(!repairing && session.Cutting<0,"no bypass without cutters");
                Teleport(spawnPoint); session.ClaimGear(Cutters);
                Check(Equipped==Cutters,"spawn cutters");
                Teleport(approach); session.Cut("start"); session.TickGate(3.9f);
                Check(!session.Unlocked,"not instant");
                session.Cut("stop"); session.TickGate(1);
                Check(!session.Unlocked && session.CutSeconds==0,"cancel cut");
                session.Cut("start"); session.TickGate(4); session.Cut("finish"); session.TickGate(.02f);
                session.TickGate(1); Physics.SyncTransforms();
                Check(session.Unlocked && !Physics.Raycast(approach+Vector3.up,Vector3.forward,2.1f),"opened passage");
                StartRepair(unit); Check(!repairing,"must walk inside");
                Teleport(unit.transform.position+Vector3.back*1.55f-Vector3.up*.94f);
                Face(unit.transform.position);
                StartRepair(unit);
                StepRepair(0,true);
                Check(!Power && !Busy && contacts==0 && miss && BlockedFor(unit)==60,"miss");
                AdvancePower(59); StartRepair(unit);
                Check(!repairing && BlockedFor(unit)==1,"minute lock");
                AdvancePower(1); StartRepair(unit);
                Check(repairing,"retry after minute");
                for(int failed=2;failed<=3;failed++)
                {
                    for(int i=1;i<failed;i++) { PoseTime=Sector/360; StepRepair(0,true); StepRepair(.5f,false); }
                    StepRepair(0,true);
                    Check(!Busy && !Power && BlockedFor(unit)==60,"miss contact "+failed);
                    AdvancePower(60); StartRepair(unit);
                }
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
                Check(!Power && miss && contacts==0 && !Busy && BlockedFor(unit)==60,"missed revolution");
                AdvancePower(60); StartRepair(unit);
                StopRepair();
                Check(!Busy && controller.enabled && BlockedFor(unit)==0,"cancel repair");
                Debug.Log("ACTIONS ROOM "+CampusWorld.RollRoom+" "+CampusWorld.RollDoor+" "+CampusWorld.RollBook);
                Check(CampusWorld.Shards.Count==5,"glass fields");
                Teleport(CampusWorld.RollDoor+Vector3.up*.05f);
                Teleport(CampusWorld.MapPoint(new Vector3(0,.15f,39)));
                Physics.SyncTransforms(); session.ClaimGear(First); session.ClaimGear(Second);
                session.DropGear(First);
                Check(session.Placed(First),"phone placed");
                session.Dial(Second); session.AdvanceCall(.1f);
                Check(session.Ringing,"phone rings");
                session.AdvanceCall(20);
                Teleport(CampusWorld.RollBook-Vector3.up*.8f+Vector3.right);
                TouchBook();
                Check(Calling && !Answered && Books==0,"roll call armed");
                EnterDesk(CampusWorld.RollBook-Vector3.up*.8f); UpdateDesk(1);
                Check(!controller.enabled && Pose==StudentPose.UnderDesk,"under desk");
                session.AdvanceCall(4); session.Step(); session.AdvanceCall(.2f);
                Check(session.Silence==0 && !Answered,"noise resets silence");
                session.AdvanceCall(1); session.AdvanceCall(7.1f);
                Check(Answered && !Calling,"roll call cleared");
                Teleport(returnPoint); TouchBook();
                Check(Books==1 && controller.enabled,"notebook released");
            }
            Debug.Log("ACTIONS DONE "+role+" failures="+failures);
            Application.Quit(failures);
        }
    }
}
