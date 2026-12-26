using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace LastLecture
{
    // Standalone smoke test with real world interactions and post-IMGUI frame captures.
    public sealed partial class CampusGame
    {
        bool hudPreview;
        void StartHudPreview()
        {
            var args=Environment.GetCommandLineArgs();
            int test=Array.IndexOf(args,"--devices-check");
            if(test>=0 && test+1<args.Length)
            {
                hudPreview=true; voice.enabled=false;
                StartCoroutine(DeviceCheck(args[test+1]));
                return;
            }
            int i=Array.IndexOf(args,"--hud-preview");
            if(i<0 || i+1>=args.Length) return;
            hudPreview=true;
            voice.enabled=false;
            Application.runInBackground=true;
            StartCoroutine(PreviewEquipment(args[i+1]));
        }

        IEnumerator Snapshot(string prefix,string label)
        {
            yield return null;
            yield return new WaitForEndOfFrame();
            var tex=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(prefix+"-"+label+".png",tex.EncodeToPNG());
            Destroy(tex);
        }

        IEnumerator PreviewEquipment(string prefix)
        {
            foreach(var patrol in FindObjectsByType<CampusPatrol>(FindObjectsSortMode.None))
                patrol.enabled=false;
            Cursor.lockState=CursorLockMode.None;
            Cursor.visible=false;
            yield return null;
            SyncHeld();
            CampusWorld.UpdateLights(Player.position);
            yield return new WaitForSeconds(.85f);
            yield return Snapshot(prefix,"spawn");
            var cape=Array.Find(FindObjectsByType<WorldAction>(FindObjectsSortMode.None),a=>a.Kind=="cloak");
            if(!cape) { Debug.LogError("Cloak pickup missing"); Application.Quit(1); yield break; }
            Teleport(new Vector3(-10.2f,.45f,92.45f));
            var target=cape.GetComponent<Collider>().bounds.center;
            View.transform.LookAt(target);
            Physics.SyncTransforms();
            bool valid=Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit hit,3.2f) &&
                hit.collider.GetComponentInParent<WorldAction>()==cape;
            focus=cape;
            TakeTool("Фонарик"); BatteryInstalled();
            TakeTool("Батарейка"); TakeTool("Стремянка"); TakeTool("Ключ КПП");
            Selected=0;
            torchOn=false;
            SyncHeld();
            AdvanceRadiation(1.8f*42+1.4f);
            yield return new WaitForSeconds(.45f);
            CampusWorld.UpdateLights(Player.position);
            NoticeUntil=0;
            yield return Snapshot(prefix,"station");
            cape.Use(this);
            focus=null;
            AdvanceRadiation(10000);
            valid &= HasCloak && WearingCloak && Radiation==42 && Equipped=="Фонарик" && !cape.gameObject.activeSelf;
            OpenInventory();
            yield return Snapshot(prefix,"inventory");
            inspected=Slots.Length;
            yield return Snapshot(prefix,"cloak");
            UseInspected();
            AdvanceRadiation(.5f);
            valid &= HasCloak && !WearingCloak && Radiation==43;
            UseInspected();
            Decontaminate();
            AdvanceRadiation(180);
            valid &= WearingCloak && Radiation==0;
            ToggleCloak();
            AdvanceRadiation(1.8f*48+.1f);
            ToggleCloak();
            AdvanceRadiation(500);
            valid &= WearingCloak && Radiation==48 && Charge==BatteryCharge;
            Lock(false);
            yield return Snapshot(prefix,"pause");
            paused=false;
            Cursor.visible=false;
            Teleport(new Vector3(18,0,69));
            torchOn=true;
            SyncHeld();
            View.transform.rotation=Quaternion.LookRotation(Vector3.right);
            yield return new WaitForSeconds(.5f);
            CampusWorld.UpdateLights(Player.position);
            NoticeUntil=0;
            yield return Snapshot(prefix,"protected");
            Teleport(new Vector3(29.4f,0,69));
            var teacher=GameObject.Find("Преподаватель 0");
            if(teacher)
            {
                teacher.transform.forward=Vector3.left;
                View.transform.LookAt(teacher.transform.position+Vector3.up*1.35f);
                SyncHeld();
                yield return new WaitForSeconds(.32f);
                CampusWorld.UpdateLights(Player.position);
                yield return Snapshot(prefix,"patrol");
            }
            ToggleCloak();
            AdvanceRadiation(1.8f*35);
            yield return null;
            NoticeUntil=0;
            yield return Snapshot(prefix,"critical");
            AdvanceRadiation(300);
            valid &= Radiation==100;
            Decontaminate();
            valid &= Radiation==0 && HasCloak;
            if(valid) Debug.Log("HUD CHECK PASSED. Reach, inventory, cloak, dose timing, reset and cap.");
            else Debug.LogError("HUD CHECK FAILED. First ray hit "+(hit.collider?hit.collider.name:"nothing"));
            Application.Quit(valid?0:1);
        }
    }
}
