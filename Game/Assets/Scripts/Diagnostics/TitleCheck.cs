using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        static bool checkingReturn;
        void StartTitleCheck()
        {
            var args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"--title-check");
            if(index<0 || index+2>=args.Length) return;
            if(checkingReturn)
            {
                Debug.Log("TITLE RETURN PASSED");
                Application.Quit(); return;
            }
            StartCoroutine(CheckTitle(args[index+1],args[index+2]));
        }
        IEnumerator CheckTitle(string mode,string prefix)
        {
            yield return new WaitForSeconds(.65f);
            if(Player || voice) { Debug.LogError("Premature game"); Application.Quit(1); yield break; }
            if(mode=="music")
            {
                var source=titleCamera.GetComponent<AudioSource>();
                var samples=new float[1024];
                float peak=0;
                for(int i=0;i<60;i++)
                {
                    yield return null;
                    AudioListener.GetOutputData(samples,0);
                    foreach(float sample in samples) peak=Mathf.Max(peak,Mathf.Abs(sample));
                }
                Debug.Log($"MENU MUSIC playing={source.isPlaying} loop={source.loop} time={source.time} volume={source.volume} master={AudioListener.volume} peak={peak}");
                bool ok=source.isPlaying && source.loop && source.time>0 && peak>0;
                float saved=musicVolume;
                SetMusicVolume(0);
                yield return new WaitForSeconds(.4f);
                AudioListener.GetOutputData(samples,0);
                float muted=0;
                foreach(float sample in samples) muted=Mathf.Max(muted,Mathf.Abs(sample));
                SetMusicVolume(saved);
                Debug.Log($"MUSIC muted peak={muted} restored={source.volume}");
                ok &= muted==0 && Mathf.Approximately(source.volume,saved);
                BeginMatch();
                yield return null;
                Application.Quit(ok && !source ? 0 : 1);
                yield break;
            }
            networks=LocalSession.Interfaces();
            if(mode=="solo")
            {
                int savedLimit=frameLimit;
                bool valid=true;
                foreach(int limit in frameLimits)
                {
                    SetFrameLimit(limit);
                    valid &= QualitySettings.vSyncCount==(limit==0?1:0) &&
                             Application.targetFrameRate==(limit==0?-1:limit);
                }
                SetFrameLimit(savedLimit);
                if(!valid) { Debug.LogError("Frame limit failed"); Application.Quit(1); yield break; }
                Debug.Log("FRAME LIMIT CHECK PASSED");
                int savedShadows=(int)QualitySettings.shadows;
                for(int i=0;i<shadowLabels.Length;i++)
                {
                    SetShadows(i);
                    valid &= (int)QualitySettings.shadows==i;
                }
                SetShadows(savedShadows);
                if(!valid) { Debug.LogError("Shadow mode failed"); Application.Quit(1); yield break; }
                Debug.Log("SHADOW CHECK PASSED");
                yield return Snapshot(prefix,"title");
                page=Page.Settings; yield return Snapshot(prefix,"options");
                page=Page.Network; yield return Snapshot(prefix,"network");
                session.CreateRoom();
                yield return Snapshot(prefix,"lobby");
                Back();
                page=Page.Loading;
                yield return new WaitForSeconds(.45f);
                if(!Player || session.Active) { Debug.LogError("Solo failed"); Application.Quit(1); yield break; }
                checkingReturn=true;
                ReturnToTitle();
                yield break;
            }
            if(mode=="host")
            {
                session.CreateRoom();
                if(session.Hosting) File.WriteAllText(prefix+".room",session.Code("127.0.0.1"));
            }
            else
            {
                page=Page.Network;
                string code=File.ReadAllText(prefix+".room");
                session.JoinRoom((code[0]=='A'?"B":"A")+code.Substring(1));
                yield return new WaitForSeconds(1);
                if(session.Active || session.InRoom || Player) { Debug.LogError("Bad code accepted"); Application.Quit(1); yield break; }
                Debug.Log("INVALID CODE REJECTED");
                session.JoinRoom(code);
            }
            float until=Time.realtimeSinceStartup+18;
            while(session.Occupants!=2 && Time.realtimeSinceStartup<until) yield return null;
            if(session.Occupants!=2 || Player) { Debug.LogError("Room failed "+session.Status); Application.Quit(1); yield break; }
            Debug.Log("LOBBY PASSED "+mode);
            if(mode=="host") { yield return new WaitForSeconds(1); session.LaunchRoom(); }
            until=Time.realtimeSinceStartup+22;
            while((!Player || !session.Avatar(mode=="host"?2:0)) && Time.realtimeSinceStartup<until) yield return null;
            if(Player && session.Multiplayer && session.Avatar(mode=="host"?2:0))
                Debug.Log("MATCH PASSED "+mode);
            else Debug.LogError("Match failed "+session.Status);
            yield return new WaitForSeconds(1);
            Application.Quit();
        }
    }
}
