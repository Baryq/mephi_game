using System;
using System.Collections;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        IEnumerator DeviceCheck(string mode)
        {
            foreach(var patrol in FindObjectsByType<CampusPatrol>(FindObjectsSortMode.None)) patrol.enabled=false;
            bool ok=true;
            void Verify(bool value,string label)
            {
                if(!value) { ok=false; Debug.LogError("FAIL "+label); }
                else Debug.Log("PASS "+label);
            }
            IEnumerator Wait(Func<bool> test,string label)
            {
                float until=Time.realtimeSinceStartup+13;
                while(!test() && Time.realtimeSinceStartup<until) yield return null;
                Verify(test(),label);
            }
            yield return new WaitForSeconds(.45f);
            if(mode=="host" || mode=="client")
            {
                bool server=mode=="host";
                if(server) session.Host(); else session.Join("127.0.0.1");
                yield return Wait(()=>session.Multiplayer,"connected");
                yield return new WaitForSeconds(1);
                session.ClaimGear(server?First:Second);
                yield return Wait(()=>Equipped==(server?First:Second),"acquired");
                if(server) session.DropGear(First);
                yield return Wait(()=>session.Placed(First),"ground");
                if(!server)
                {
                    session.ClaimGear(First);
                    yield return Wait(()=>Equipped==First,"transfer");
                    session.DropGear(First);
                    yield return Wait(()=>session.Placed(First),"returned");
                    session.Dial(Second);
                }
                else yield return Wait(()=>session.Ringing,"ringing on host");
                yield return Wait(()=>session.CallDelay>170 && session.Placed(First),"shared cooldown");
                if(server)
                {
                    session.ClaimGear(Pad);
                    session.ConnectPad();
                    session.DropGear(Pad);
                }
                yield return Wait(()=>session.Linked && session.Placed(Pad),"shared access");
                if(!server)
                {
                    session.ClaimGear(Pad);
                    yield return Wait(()=>Equipped==Pad && session.Linked,"tablet transferred");
                }
                Teleport(new Vector3(-10.2f,.45f,85.45f));
                yield return new WaitForSeconds(.6f);
                if(!server)
                {
                    session.ClaimGear("main-right");
                    yield return Wait(()=>WearingCloak,"client protected");
                    Discard(Slots.Length);
                    yield return Wait(()=>!HasCloak,"client unprotected");
                }
                else
                {
                    yield return Wait(()=>session.Placed("main-right"),"cloak on ground");
                    session.ClaimGear("main-right");
                    Verify(WearingCloak,"host protected");
                }
                yield return new WaitForSeconds(.75f);
            }
            else
            {
                Cursor.visible=false;
                CampusWorld.UpdateLights(Player.position);
                yield return Snapshot(mode,"start");
                session.ClaimGear(First); session.ClaimGear(Second); session.ClaimGear(Pad);
                Verify(Equipped==Pad && Slots[0]==First && Slots[1]==Second,"three devices");
                OpenInventory(); inspected=1;
                yield return Snapshot(mode,"items");
                Lock(true); SyncHeld();
                session.DropGear(First);
                Verify(session.Placed(First),"dropped");
                session.Dial(Second);
                session.ClaimGear(First);
                Verify(session.Ringing && Slots[0]==null,"locked while ringing");
                session.AdvanceCall(6);
                Verify(session.Placed(First) && session.CallDelay>170,"retained");
                session.ClaimGear(First); session.DropGear(First); session.Dial(Second);
                Verify(!session.Ringing && session.CallDelay>170,"pickup cannot bypass cooldown");
                session.AdvanceCall(160);
                Verify(!session.Ringing,"no early spam");
                for(int i=0;i<140 && !session.Ringing;i++) session.AdvanceCall(1);
                Verify(session.Ringing && Slots[1]==Second,"spam");
                session.AdvanceCall(6);
                session.AdvanceCall(160);
                Verify(!session.Ringing,"spam cooldown");
                session.Dial(Second);
                Verify(session.Ringing && session.CallDelay>179,"repeat call");
                session.AdvanceCall(6);
                Selected=Array.IndexOf(Slots,Pad);
                SyncHeld();
                yield return new WaitForSeconds(.35f);
                BeginTablet();
                yield return new WaitForSeconds(.3f);
                Verify(padMotion>0 && padMotion<1,"raising tablet");
                yield return Snapshot(mode,"raise");
                yield return new WaitForSeconds(.42f);
                Verify(padMotion==1,"full screen");
                StepSignal(1,0); StepSignal(1,0);
                StepSignal(0,1); Verify(row==2,"gate");
                yield return Snapshot(mode,"circuit");
                foreach(char d in "UUDDDDUURRUURLDDRDR")
                {
                    StepSignal(d=='R'?1:d=='L'?-1:0,d=='U'?-1:d=='D'?1:0);
                }
                Connect(29);
                Verify(relay==4 && !session.Linked,"timer");
                Connect(1);
                Verify(session.Linked && monitor,"linked");
                for(int i=0;i<3;i++)
                {
                    ShowFeed(i); yield return new WaitForSeconds(.25f);
                    CampusWorld.UpdateLights(monitor.transform.position);
                    yield return Snapshot(mode,"cam"+i);
                }
                CloseTablet(); session.DropGear(Pad); session.ClaimGear(Pad);
                BeginTablet(); Verify(monitor && Equipped==Pad,"access retained"); CloseTablet();
                Teleport(new Vector3(-10.2f,.45f,85.45f));
                session.ClaimGear("main-right"); Verify(WearingCloak,"protected");
                Discard(Slots.Length); Verify(!WearingCloak && !HasCloak,"unprotected");
                var cape=Array.Find(FindObjectsByType<WorldAction>(FindObjectsSortMode.None),a=>a.Kind=="cloak");
                Verify(cape && cape.GetComponent<BoxCollider>().size.y<.2f,"cloak flat");
                yield return new WaitForSeconds(.44f);
                View.transform.LookAt(cape.transform.position);
                yield return Snapshot(mode,"ground");
                session.ClaimGear("main-right"); Verify(WearingCloak,"recovered");
                Lock(false); options=true;
                yield return Snapshot(mode,"settings");
                options=false; Lock(true);
                var battery=Array.Find(FindObjectsByType<WorldAction>(FindObjectsInactive.Include,FindObjectsSortMode.None),a=>a.Kind=="battery");
                Teleport(battery.transform.position);
                session.ClaimGear(battery.Id);
                Teleport(CampusWorld.MapPoint(new Vector3(-3,.1f,39))+Vector3.right);
                session.ClaimGear("flashlight-spawn");
                ReplaceBattery();
                Verify(Charge==BatteryCharge && Array.IndexOf(Slots,"Батарейка")<0,"battery consumed");
                session.DropGear("Фонарик"); session.ClaimGear("flashlight-spawn");
                Verify(Equipped=="Фонарик" && Charge==BatteryCharge,"charge retained");
            }
            Debug.Log("DEVICE CHECK "+(ok?"PASSED":"FAILED"));
            Application.Quit(ok?0:1);
        }
    }
}
