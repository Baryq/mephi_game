using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class RoomPreviewCapture
    {
        static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);

        IEnumerator Survey(CampusGame game,string prefix)
        {
            foreach(var npc in FindObjectsByType<CampusPatrol>(FindObjectsSortMode.None)) npc.gameObject.SetActive(false);
            var cam=game.View;
            cam.transform.SetParent(null); cam.fieldOfView=78;
            cam.cullingMask &= ~(1<<2);
            game.enabled=false; game.Torch.enabled=false;
            cam.GetComponent<HeldItems>().Show(null);
            game.Player.GetComponent<CharacterController>().enabled=false;
            yield return null;
            Physics.SyncTransforms();
            int errors=0,paths=0,clear=0;
            void Fail(string label) { Debug.LogError("CAMPUS FAIL "+label); errors++; }

            // Sweep a standing character through each link before restoring power or
            // opening any doors. Fixed barriers are not exempted by the doorway checks.
            void Path(string label,Vector3 start,Vector3 end,bool allowDoor=false)
            {
                paths++;
                int steps=Mathf.CeilToInt((end-start).magnitude/.21f);
                for(int i=0;i<=steps;i++)
                {
                    Vector3 p=Vector3.Lerp(start,end,(float)i/steps);
                    if(!Physics.Raycast(p+Vector3.up*.27f,Vector3.down,.55f))
                    { Fail(label+" missing floor "+p); return; }
                    foreach(var col in Physics.OverlapCapsule(p+Vector3.up*.38f,p+Vector3.up*1.48f,.315f))
                    {
                        if(allowDoor && col.GetComponentInParent<HingedDoor>()) continue;
                        Fail(label+" at "+p+" hit "+col.name+" "+col.transform.position); return;
                    }
                }
                clear++;
            }
            foreach(int s in new[]{-1,1})
            {
                for(int f=0;f<4;f++)
                {
                    float y=CampusLayout.StoreyHeight*f;
                    if(f>0) Path("G to wing "+s+" level "+(f+1),P(12*s,y,69),P(99*s,y,69));
                    Path("Wing "+s+" level "+(f+1),P(99*s,y,2),P(99*s,y,CampusLayout.EndOfCorridor(f)-1));
                    if(f==1) Path("Gallery 50 "+s,P(99*s,y,6),P(0,y,6));
                }
                Path("Wing entrance "+s,P(80*s,0,69),P(99*s,0,69),true);
                Path("Wing back door "+s,P(70*s,0,6),P(99*s,0,6),true);
                Path("50 door "+s,P(69*s,0,6),P(0,0,6),true);
                Path("100 spur "+s,P(40*s,0,68),P(40*s,0,41),true);
            }
            Path("50 centre",P(0,0,18),P(0,0,6),true);
            foreach(int s in new[]{-1,1})
            {
                Path("ground G "+s,P(s*15.3f,0,69),P(s*71,0,69));
                Path("underpass "+s,P(s*80,0,91),P(s*80,0,5));
                Path("vestibule "+s,P(s*7.5f,.44f,91),P(s*7.5f,.44f,76),true);
                for(int f=0;f<=3;f++)
                {
                    float y=3.4f*f;
                    Path("rear corridor "+s,P(s*11.83f,y,59),P(s*11.83f,y,62.6f));
                    if(f>0) Path("upper landing "+s,P(s*11.83f,y,62),P(s*11.83f,y,76.4f));
                }
            }
            // Exercise the same movement component used in play, including its step offset.
            var walker=game.Player.GetComponent<CharacterController>();
            void Climb(string label,params Vector3[] points)
            {
                paths++;
                game.Teleport(points[0]+Vector3.up*.08f);
                for(int j=1;j<points.Length;j++)
                {
                    for(int step=0;step<220;step++)
                    {
                        Vector3 diff=points[j]-walker.transform.position; diff.y=0;
                        if(diff.sqrMagnitude<.008f) break;
                        walker.Move(diff.normalized*.084f-Vector3.up*.05f);
                    }
                    if(Vector3.Distance(walker.transform.position,points[j])>.31f)
                    {
                        Fail(label+" stopped at "+walker.transform.position+" wanted "+points[j]);
                        walker.enabled=false;
                        return;
                    }
                }
                clear++; walker.enabled=false;
            }
            foreach(int s in new[]{-1,1})
            {
                for(int f=0;f<3;f++)
                {
                    float y=3.4f*f, g=f==0?.44f:y;
                    Climb("central "+s,P(0,g,76),P(0,(g+y+3.4f)/2,68.5f),P(s*11.7f,y+3.4f,68.5f));
                    Climb("side G "+s,P(s*69-1.88f,y,71.8f),P(s*69-1.88f,y+1.7f,77.2f),
                        P(s*69+.19f,y+1.7f,77.2f),P(s*69+.19f,y+3.4f,71.8f));
                    if(s<0 || f>0)
                        Climb("wing "+s,P(s*96.4f,y,63-s*1.88f),P(s*90.8f,y+1.7f,63-s*1.88f),
                            P(s*90.8f,y+1.7f,63+s*.19f),P(s*96.4f,y+3.4f,63+s*.19f));
                }
                Climb("dining "+s,P(s*52-1.42f,0,7),P(s*52-1.42f,1.7f,14),P(s*52+1.42f,1.7f,14),P(s*52+1.42f,3.4f,7));
            }
            var all=FindObjectsByType<WorldAction>(FindObjectsSortMode.None);
            foreach(string k in new[]{"book","page"})
            {
                var ids=new HashSet<string>();
                foreach(var a in all) if(a.Kind==k && !ids.Add(a.Id)) Fail("duplicate "+k+" "+a.Id);
                Debug.Log("CAMPUS "+k+" count="+ids.Count);
                if(ids.Count!=(k=="book"?9:18)) Fail("incorrect "+k+" count");
            }
            var rooms=FindObjectsByType<CampusRoom>(FindObjectsSortMode.None);
            var unique=new HashSet<string>();
            foreach(var r in rooms)
            {
                if(!unique.Add(r.Number)) Fail("duplicate room "+r.Number);
                Vector3 p=r.transform.position-r.transform.forward*((r.Length+.21f)/2);
                Path(r.Number,p-r.transform.forward*.94f,p+r.transform.forward*.85f,true);
            }
            Debug.Log("CAMPUS rooms="+rooms.Length+" checks="+clear+"/"+paths+" errors="+errors);
            CampusWorld.SetPower();
            var shots=new List<(string name,Vector3 position,Vector3 target)> {
                ("lobby",P(0,2.01f,84),P(0,2,70)),
                ("square",P(8,2,119),P(0,6.6f,87)),
                ("G-hall",P(16,4.99f,69),P(38,4.76f,69)),
                ("A-2",P(-99,5,47),P(-99,4.85f,24)),
                ("A-lab",P(-99,8.4f,29),P(-99,8.3f,57)),
                ("B",P(99,5,35),P(99,4.8f,58)),
                ("G-B",P(72.5f,5,69),P(88,4.89f,69)),
                ("G-A",P(-87,8.4f,69),P(-72,8.32f,69)),
                ("gallery",P(-60,5,6),P(-82,4.9f,6)),
                ("underpass",P(82,1.76f,84),P(79,5.5f,69)),
                ("50",P(43,5,5.85f),P(53,4.77f,8.5f)),
                ("coffee",P(26.4f,5,8.8f),P(33,4.8f,13.4f)),
                ("office",P(37,5,5.85f),P(30,4.78f,2)),
                ("courtyard",P(80,2,23),P(70,4,6)),
                ("G4",P(59,11.8f,68.7f),P(37,11.75f,64)),
                ("50-stairs",P(49.8f,1.6f,5.4f),P(51,2.35f,12)),
                ("B-stair",P(96.9f,5,62.9f),P(91,5.86f,62.1f))
            };
            foreach(string id in new[]{"Г-207","А-100","Б-109","Г-Библиотека","50-101"})
            {
                var r=Array.Find(rooms,x=>x.Number==id);
                if(!r) { Fail("absent "+id); continue; }
                shots.Add((id,r.transform.TransformPoint(P(r.Kind=="library"?0:-r.Width*.34f,1.6f,-r.Length*.39f)),
                    r.transform.TransformPoint(P(r.Width*.13f,1.37f,r.Length*.1f))));
            }
            foreach(var shot in shots)
            {
                cam.transform.position=shot.position; cam.transform.LookAt(shot.target);
                yield return new WaitForSeconds(.42f);
                CampusWorld.UpdateLights(shot.position); yield return null;
                Save(cam,prefix+"-"+shot.name+".png");
            }
            Debug.Log("CAMPUS finished shots="+shots.Count+" errors="+errors);
            Application.Quit(errors==0?0:1);
        }
    }
}
