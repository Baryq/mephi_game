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
            const float streetY=CampusLayout.Street;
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
                foreach(float z in new[]{CampusLayout.EndDoorZ,63f})
                    Path("Wing door "+s+" "+z,P(82*s,streetY,z),P(89*s,streetY,z),true);
                Path("50 door "+s,P(57*s,0,6),P(0,0,6),true);
                Path("100 spur "+s,P(40*s,0,68),P(40*s,0,45.55f));
            }
            foreach(int s in new[]{-1,1})
            {
                Path("G exit "+s,P(s*69,streetY,78.99f),P(s*69,streetY,81.4f),true);
                for(int f=0;f<4;f++)
                    Path("G stair access "+s,P(s*69,3.4f*f,69),P(s*69,3.4f*f,71.9f));
            }
            for(int f=0;f<4;f++)
            {
                float y=f*CampusLayout.StoreyHeight;
                Path("Straight G "+f,P(-71,y,69),P(71,y,69));
                if(f==0) continue;
                foreach(var room in CampusLayout.Rooms(0,f))
                    if(room.Center.z>69 && Mathf.Abs(room.Entrance.z-70.5f)>.01f)
                        Fail("frontage "+room.Number);
            }
            Path("50 centre",P(0,0,16),P(0,0,6),true);
            foreach(int s in new[]{-1,1})
            {
                Path("ground G "+s,P(s*15.3f,0,69),P(s*71,0,69));
                Path("underpass "+s,P(s*80,streetY,91),P(s*80,streetY,5));
                Path("vestibule "+s,P(s*5.4f,0,86),P(s*5.4f,0,75.71f),true);
                for(int f=1;f<=3;f++)
                    Path("upper landing "+s,P(s*9.1f,3.4f*f,57.3f),P(s*9.1f,3.4f*f,69));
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
                    float y=3.4f*f;
                    var end=CampusLayout.WingEndRoute(s,f);
                    Climb("wing end up "+s,P(s*99,y,3),P(end[0].x,y,3),end[0],end[1],end[2],end[3],P(s*99,y+3.4f,3));
                    Climb("wing end down "+s,end[3],end[2],end[1],end[0],P(end[0].x,y,3),P(s*99,y,3));
                    var landing=P(0,CampusLayout.Landing(f),57.3f);
                    var upper=P(s*9.1f,y+3.4f,57.3f);
                    Climb("central "+s,P(0,y,69),landing,upper,P(s*9.1f,y+3.4f,69));
                    Climb("central down "+s,P(s*9.1f,y+3.4f,69),upper,landing,P(0,y,69));
                    Climb("side G "+s,P(s*69-1.88f,y,71.8f),P(s*69-1.88f,y+1.7f,77.2f),
                        P(s*69+.19f,y+1.7f,77.2f),P(s*69+.19f,y+3.4f,71.8f));
                    Climb("wing "+s,P(s*96.4f,y,63-s*1.88f),P(s*90.8f,y+1.7f,63-s*1.88f),
                            P(s*90.8f,y+1.7f,63+s*.19f),P(s*96.4f,y+3.4f,63+s*.19f));
                }
                Climb("dining "+s,P(s*52-1.42f,0,7),P(s*52-1.42f,1.7f,14),P(s*52+1.42f,1.7f,14),P(s*52+1.42f,3.4f,7));
            }
            foreach(int s in new[]{-1,1})
            {
                Climb("G cloakroom window "+s,P(s*11.65f,0,59.15f),P(s*13.11f,0,59.15f),
                    P(s*13.11f,0,69),P(s*11,0,69));
                Climb("G lobby "+s,P(s*5.4f,0,76.8f),P(s*5.4f,0,69),P(s*16,0,69));
                Climb("G lower "+s,P(s*6.6f,0,69),P(s*6.6f,-.64f,57.3f),P(0,-1.92f,57.3f),
                    P(0,-2.7f,60.9f),P(0,-1.92f,57.3f),P(-s*6.6f,-.64f,57.3f),P(-s*6.6f,0,69));
                Path("Power "+s,P(60+s*1.8f,streetY,43),P(60+s*1.8f,streetY,45.4f));
                if(!Physics.Raycast(CampusWorld.GatePoint+P(s*1.8f,1,-1),Vector3.forward,1.3f))
                    Fail("open fence "+s);
                Path("Balcony "+s,P(s*4.48f,5.1f,45.6f),P(s*4.48f,5.1f,24));
            }
            if(CampusWorld.Generators.Count!=2) Fail("courtyard generator count");
            foreach(var unit in CampusWorld.Generators)
            {
                Vector3 at=unit.transform.position;
                if(Vector3.Distance(at,CampusLayout.PowerYard)>3 ||
                    !Physics.Raycast(at+P(0,.61f,-1.55f),P(0,-.61f,1.55f),out var hit,2f) ||
                    hit.collider.GetComponentInParent<WorldAction>()!=unit) Fail("generator access "+unit.Id);
            }
            if(!Physics.Raycast(P(0,-1.8f,60),Vector3.forward,2.4f)) Fail("basement open");
            if(!Physics.Raycast(P(0,12.1f,65.6f),Vector3.back,2.5f)) Fail("roof open");
            int sills=0;
            foreach(var sill in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
            {
                if(sill.name!="Подоконник") continue;
                sills++;
                if(!sill.enabled || sill.isTrigger || !sill.Raycast(new Ray(sill.bounds.center+Vector3.up,Vector3.down),out _,1.1f))
                    Fail("sill "+sill.transform.position);
            }
            Debug.Log("CAMPUS physical sills="+sills);
            // Jump from the gallery with the same launch speed and gravity as in play.
            foreach(int s in new[]{-1,1})
            {
                paths++;
                float x=s*40;
                game.Teleport(P(x,10.26f,68.93f));
                float velocity=7;
                for(int i=0;i<53;i++)
                {
                    velocity-=22*.016f;
                    walker.Move(P(0,velocity,i<9?0:-3.2f)*.016f);
                }
                Vector3 p=walker.transform.position;
                if(Mathf.Abs(p.y-11.125f)>.12f || !Physics.Raycast(p+Vector3.up*.15f,Vector3.down,out var hit,.33f)
                    || hit.collider.name!="Подоконник") Fail("gallery jump "+p);
                else clear++;
                walker.enabled=false;
                if(!Physics.Raycast(P(s*69-1.88f,12.25f,73),Vector3.forward,2.4f)) Fail("side roof open "+s);
            }
            var doors=FindObjectsByType<HingedDoor>(FindObjectsSortMode.None);
            int pairs=0,singles=0;
            foreach(var door in doors)
            {
                if(door.IsCabinet) continue;
                bool main=door.Id.StartsWith("main-bay-");
                if(main) pairs++; else singles++;
                bool auditorium=door.Id.StartsWith("room-Г-40");
                if(door.GetComponentsInChildren<DoorLeaf>().Length!=(main||auditorium||door.Id=="room-Г-Библиотека"||door.Id=="room-Г-Читальный зал"?2:1)) Fail("leaf count "+door.Id);
                if(!door.Locked) HingedDoor.SetState(door.Id,true);
            }
            if(pairs!=6) Fail("main vestibule");
            yield return new WaitForSeconds(.65f);
            Physics.SyncTransforms();
            // Exercise open leaves too. A hinge or handle must not catch the player.
            for(int f=0;f<3;f++)
            {
                float y=CampusLayout.Landing(f);
                Climb("Library access "+f,P(0,f*3.4f,69),P(0,y,57.3f),P(0,y,55),P(0,y,51));
            }
            Climb("50 centre porch",P(0,streetY,21),P(0,0,12),P(0,streetY,21));
            foreach(int s in new[]{-1,1})
            {
                foreach(float z in new[]{CampusLayout.EndDoorZ,63f})
                {
                    var yard=P(84*s,streetY,z);
                    var foot=P(89*s,streetY,z);
                    var hall=P(99*s,0,z==63?63+s*.19f:3);
                    Climb("Wing entrance "+s+" "+z,yard,foot,hall,foot,yard);
                }
                var far=CampusLayout.WingEndRoute(s,0);
                Climb("Wing far landing "+s,P(84*s,streetY,CampusLayout.EndDoorZ),P(89*s,streetY,CampusLayout.EndDoorZ),P(95.5f*s,0,3),P(95.5f*s,0,1),
                    far[0],far[1],far[2],far[3],P(99*s,3.4f,3));
                Climb("Wing near landing "+s,P(84*s,streetY,63),P(96.4f*s,0,63+s*.19f),
                    P(s*96.4f,0,63-s*1.88f),P(s*90.8f,1.7f,63-s*1.88f),
                    P(s*90.8f,1.7f,63+s*.19f),P(s*96.4f,3.4f,63+s*.19f));
                Climb("50 porch "+s,P(s*64,streetY,6),P(s*53,0,6),P(s*64,streetY,6));
                Climb("Main doors "+s,P(5.4f*s,streetY,92),P(5.4f*s,0,82),P(5.4f*s,0,69),
                    P(5.4f*s,0,82),P(5.4f*s,streetY,92));
                var turn=P(6.6f*s,-.64f,CampusLayout.YardDoorZ);
                Climb("G courtyard doors "+s,P(6.6f*s,0,67),turn,P(s*13.4f,0,CampusLayout.YardDoorZ),turn,P(6.6f*s,0,67));
                var lane=P(s*69+.19f,0,71.83f);
                var exit=P(s*69,streetY,79.13f);
                var street=P(s*69,streetY,84.2f);
                Climb("G outside "+s,P(s*69,0,69),lane,exit,street);
                Climb("G inside "+s,street,exit,lane,P(s*69,0,69));
                Climb("G side landing "+s,street,exit,lane,P(s*69-1.88f,0,71.83f),
                    P(s*69-1.88f,1.7f,77.2f),P(s*69+.19f,1.7f,77.2f),P(s*69+.19f,3.4f,71.8f));
                Climb("From hall to wing "+s,P(0,0,76),P(0,0,69),P(s*16,0,69));
            }
            int halls=0;
            foreach(var plan in CampusLayout.Rooms(0,3))
            {
                if(plan.Kind!="tiered") continue;
                halls++;
                foreach(int s in new[]{-1,1})
                {
                    Vector3 entry=plan.Center+P(s*plan.DoorOffset,0,-plan.Depth/2);
                    Path(plan.Number+" open "+s,entry-Vector3.forward*.89f,entry+Vector3.forward*.92f);
                }
                float half=plan.Width/2;
                Vector3 aisle=plan.Center+P(0,0,plan.Depth/2-1.04f);
                var rear=plan.Center+P(-plan.DoorOffset,0,-plan.Depth/2);
                var first=plan.Center+P(plan.DoorOffset,0,-plan.Depth/2);
                var top=rear+P(0,.82f,3.05f);
                var window=aisle+P(-plan.DoorOffset,.82f,0);
                Climb(plan.Number+" tiers",aisle+P(half-3,0,0),window);
                Climb(plan.Number+" rear aisle",rear-Vector3.forward,top,window,top,rear-Vector3.forward);
                Climb(plan.Number+" to board",rear-Vector3.forward,top,window,
                    aisle+P(half-3,0,0),first+Vector3.forward,first-Vector3.forward);
                Climb(plan.Number+" inner aisle",rear-Vector3.forward,top,rear+P(1.59f,.82f,1.04f),
                    first+Vector3.forward,first-Vector3.forward);
            }
            if(halls!=8) Fail("Г-401 through Г-408");
            int beforeSpur=paths,clearBeforeSpur=clear;
            foreach(var hall in CampusLayout.Rooms(0,0))
            {
                if(!hall.IsSpurHall) continue;
                var p=hall.Center;
                const float low=CampusLayout.SpurLevel;
                var gallery=p+P(0,0,13.2f);
                var foyer=p+P(0,low,7.45f);
                Climb(hall.Number+" descend",gallery,foyer);
                Climb(hall.Number+" return",foyer,gallery);
                foreach(int s in new[]{-1,1})
                {
                    float x=s*CampusLayout.SpurAisleX;
                    var corner=p+P(x,low-.16f,7.45f);
                    var foot=p+P(x,low-.16f,-2.18f);
                    var front=p+P(x,0,-5.95f);
                    var yard=p+P(x,streetY,-13.6f);
                    var bottom=p+P(s*6.62f,0,-5.95f);
                    var top=p+P(s*6.62f,3.12f,8.28f);
                    var inside=HingedDoor.Find("room-"+hall.Number+(s>0?"-left":""));
                    var outside=HingedDoor.Find("yard-"+hall.Number+(s>0?"-left":"-right"));
                    if(!inside || !outside || !inside.IsOpen || !outside.IsOpen ||
                        Vector3.Distance(inside.transform.position,foyer+P(s*CampusLayout.SpurDoorX,0,0))>.02f ||
                        Vector3.Distance(outside.transform.position,p+P(x,-.32f,-8.94f))>.02f)
                        Fail(hall.Number+" doors "+s);
                    Climb(hall.Number+" side door "+s,foyer,corner);
                    Path(hall.Number+" glazing "+s,corner,foot);
                    Climb(hall.Number+" rise "+s,foot,front);
                    Path(hall.Number+" board "+s,front,p+P(0,0,-5.95f));
                    Climb(hall.Number+" yard "+s,front,p+P(x,-.32f,-8.12f),yard);
                    Climb(hall.Number+" through "+s,gallery,foyer,corner,foot,front,yard);
                    Climb(hall.Number+" from yard "+s,yard,front,foot,corner,foyer,gallery);
                    Climb(hall.Number+" up "+s,bottom,top);
                    Climb(hall.Number+" down "+s,top,bottom);
                }
            }
            if(paths-beforeSpur!=40) Fail("А-100 and Б-100 coverage");
            Debug.Log("CAMPUS А-100 / Б-100 checks="+(clear-clearBeforeSpur)+"/"+(paths-beforeSpur));
            foreach(var door in doors)
            {
                if(door.IsCabinet || door.Locked) continue;
                foreach(var leaf in door.GetComponentsInChildren<DoorLeaf>())
                    if(Quaternion.Angle(leaf.transform.localRotation,Quaternion.identity)<89) Fail("swing "+door.Id);
                HingedDoor.SetState(door.Id,false);
            }
            yield return new WaitForSeconds(.65f);
            foreach(var door in doors)
                foreach(var leaf in door.GetComponentsInChildren<DoorLeaf>())
                    if(Quaternion.Angle(leaf.transform.localRotation,Quaternion.identity)>1) Fail("close "+door.Id);
            Debug.Log("CAMPUS singles="+singles+" pairs="+pairs);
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
                if(r.Number=="А-100" || r.Number=="Б-100") p.y=CampusLayout.SpurLevel;
                if(r.Kind=="tiered")
                {
                    Vector3 side=r.transform.right*r.DoorOffset;
                    foreach(int s in new[]{-1,1})
                    {
                        Vector3 entrance=p+s*side;
                        var door=HingedDoor.Find("room-"+r.Number+(s<0?"-rear":""));
                        if(!door || Vector3.Distance(entrance,door.transform.position)>.02f) Fail("door "+r.Number);
                        Path(r.Number+" door "+s,entrance-r.transform.forward*.94f,entrance+r.transform.forward*.85f,true);
                    }
                    Path(r.Number+" rear landing",p-side+r.transform.forward*2.9f+Vector3.up*.82f,
                            p-side+r.transform.forward*(r.Length-.9f)+Vector3.up*.82f);
                }
                else Path(r.Number,p-r.transform.forward*.94f,p+r.transform.forward*.85f,true);
            }
            Debug.Log("CAMPUS rooms="+rooms.Length+" checks="+clear+"/"+paths+" errors="+errors);
            CampusWorld.SetPower();
            var shots=new List<(string name,Vector3 position,Vector3 target)> {
                ("lobby",P(0,1.63f,77.45f),P(0,1.7f,65.6f)),
                ("G-220",P(5.42f,5.04f,66.52f),P(-1,4.87f,70.5f)),
                ("G-2-axis",P(11.9f,5.02f,69),P(-12,5.02f,69)),
                ("G-4-axis",P(11.9f,11.83f,69),P(-12,11.83f,69)),
                ("G-roof",P(0,11.81f,69.75f),P(0,12.45f,63.6f)),
                ("G-402-inner",P(37.1f,12.66f,73.43f),P(42.4f,11.44f,71.34f)),
                ("G-402-back",P(37.03f,11.87f,70.95f),P(37.6f,11.62f,75.5f)),
                ("G-402-aisle",P(37.3f,12.65f,78.9f),P(46.4f,11.6f,78.1f)),
                ("G-402-rear",P(37.12f,12.66f,78.45f),P(37.12f,11.87f,70.55f)),
                ("G-side-roof",P(67.32f,11.88f,71.5f),P(67.14f,12.09f,75.2f)),
                ("G-sill",P(40.9f,11.83f,69.65f),P(37.56f,11.15f,67.82f)),
                ("G-side-exit",P(71.11f,1.15f,77.24f),P(68.98f,.54f,79.97f)),
                ("G-side-A",P(71.1f,1.59f,72.54f),P(69.71f,1.06f,79.8f)),
                ("G-side-B",P(-66.91f,1.61f,72.54f),P(-68.22f,.98f,79.8f)),
                ("G-side-window",P(68.64f,3.41f,77.28f),P(67.68f,4.72f,73.17f)),
                ("G-court-door",P(-5.86f,1.11f,57.35f),P(-7.8f,.55f,56.93f)),
                ("G-court",P(14.98f,1.6f,55.23f),P(7.84f,1.22f,56.95f)),
                ("G-bridge",P(-76.5f,1.68f,80.8f),P(-80,3.67f,70.5f)),
                ("G-hangers",P(-9.85f,1.53f,68.59f),P(-10.32f,1.63f,65.71f)),
                ("G-doors",P(5.4f,1.67f,77.58f),P(5.4f,1.33f,73.8f)),
                ("G-lower-turn",P(6.62f,1.02f,57.22f),P(1.1f,-.79f,57.4f)),
                ("G-basement",P(7.5f,1.65f,76.8f),P(11.3f,.38f,76.8f)),
                ("G-stairwell",P(0,5.06f,69.8f),P(1.7f,6.12f,59.3f)),
                ("G-info",P(0,3.78f,51.57f),P(3.44f,3.48f,48.3f)),
                ("G-columns",P(5.5f,1.68f,74.45f),P(-2.44f,1.46f,67.1f)),
                ("G-cloakroom",P(-5.3f,1.67f,70.21f),P(-10.15f,1.52f,67.5f)),
                ("G-lower",P(6.6f,1.65f,63.15f),P(6.5f,.12f,57)),
                ("G-landing",P(0,3.55f,59.6f),P(0,3.28f,53)),
                ("G-reading",P(0,3.76f,46.94f),P(0,4.4f,26)),
                ("G-balcony",P(0,6.73f,45.83f),P(0,4.24f,33)),
                ("G-study",P(4.55f,6.73f,44.08f),P(6.34f,6.29f,36)),
                ("G-generators",P(60,1.7f,41),P(60,1.24f,48.4f)),
                ("square",P(8,2,119),P(0,6.6f,87)),
                ("G-hall",P(-16f,4.99f,69),P(-38f,4.76f,69)),
                ("A-2",P(99f,5,47),P(99f,4.85f,24)),
                ("A-lab",P(99f,8.4f,29),P(99f,8.3f,57)),
                ("B",P(-99f,5,35),P(-99f,4.8f,58)),
                ("G-B",P(-72.5f,5,69),P(-88f,4.89f,69)),
                ("G-A",P(87f,8.4f,69),P(72f,8.32f,69)),
                ("gallery",P(60f,5,6),P(82f,4.9f,6)),
                ("underpass",P(-82f,1.76f,84),P(-79f,5.5f,69)),
                ("50",P(43,5,5.85f),P(53,4.77f,8.5f)),
                ("coffee",P(-26.4f,5,8.8f),P(-33,4.8f,13.4f)),
                ("office",P(-37,5,5.85f),P(-30,4.78f,2)),
                ("courtyard",P(80,2,23),P(70,4,6)),
                ("G4",P(61f,11.8f,69),P(42f,11.75f,69)),
                ("G-402",P(37.1f,12.67f,74.45f),P(51.7f,12.04f,75.2f)),
                ("G-402-board",P(49.8f,11.89f,71.65f),P(52.3f,12.18f,75.2f)),
                ("G-402-rows",P(51.52f,11.85f,76.25f),P(43.5f,11.81f,75.2f)),
                ("G-404",P(5,11.82f,68.1f),P(-2,11.68f,70.5f)),
                ("G-1",P(60f,1.61f,69),P(39f,1.45f,69)),
                ("G-3",P(-2.2f,8.43f,66.73f),P(1.41f,8.15f,70.5f)),
                ("G-tree",P(-9.4f,5,68.26f),P(-4,4.92f,66.2f)),
                ("G-stair",P(-68.8f,11.8f,71.9f),P(-70.6f,9.78f,77.7f)),
                ("G-media",P(87f,11.8f,69),P(72f,11.53f,69)),
                ("G-spur",P(40,1.6f,64.7f),P(40,1.37f,45)),
                ("G-yard",P(56f,1.76f,39.6f),P(58f,1.41f,49)),
                ("G-rear",P(.43f,-.31f,56.7f),P(0,-2.62f,61.38f)),
                ("G-lift",P(-1.3f,1.66f,70.43f),P(-4.15f,1.4f,65.63f)),
                ("G-exit",P(70,1.62f,84),P(69,1.28f,80)),
                ("G-vestibule",P(0,1.65f,72.25f),P(0,1.39f,78.25f)),
                ("50-stairs",P(49.8f,1.6f,5.4f),P(51,2.35f,12)),
                ("B-stair",P(-96.9f,5,62.9f),P(-91f,5.86f,62.1f))
            };
            foreach(var hall in CampusLayout.Rooms(0,0))
            {
                if(!hall.IsSpurHall) continue;
                var p=hall.Center;
                shots.Add((hall.Number+"-gallery",p+P(0,1.63f,22.9f),p+P(0,.74f,8.3f)));
                shots.Add((hall.Number+"-steps",p+P(0,1.6f,12.95f),p+P(0,.03f,7.2f)));
                shots.Add((hall.Number+"-foyer",p+P(0,.69f,9.19f),p+P(0,.46f,6.1f)));
                shots.Add((hall.Number+"-door",p+P(3.92f,.66f,7.45f),p+P(6.15f,.43f,7.43f)));
                shots.Add((hall.Number+"-aisle",p+P(8.04f,.5f,.43f),p+P(8.04f,.89f,-6.5f)));
                shots.Add((hall.Number+"-rear",p+P(8.04f,1.6f,-5.22f),p+P(8.04f,.59f,-8.9f)));
                shots.Add((hall.Number+"-yard",p+P(1.71f,1.74f,-17.07f),p+P(0,2.18f,-8.98f)));
                shots.Add((hall.Number,p+P(-4.18f,1.61f,-5.29f),p+P(6,1.73f,-5.58f)));
                shots.Add((hall.Number+"-windows",p+P(2.18f,1.61f,-5.65f),p+P(-5,1.73f,-3.18f)));
                shots.Add((hall.Number+"-board",p+P(-2.87f,2.38f,-1.47f),p+P(0,2.45f,-8.6f)));
                shots.Add((hall.Number+"-rows",p+P(0,1.55f,-6.27f),p+P(0,4.36f,3)));
                shots.Add((hall.Number+"-piano",p+P(1.46f,1.55f,-5.59f),p+P(5.91f,2.03f,-7.72f)));
                shots.Add((hall.Number+"-upper",p+P(6.6f,4.42f,6.21f),p+P(-1,2.82f,-5.85f)));
            }
            foreach(string id in new[]{"Г-207","Б-109","Г-Библиотека","50-101"})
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
