using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class RoomPreviewCapture
    {
        static Vector3 P(float x,float y,float z) => new Vector3(x,y,z);

        static Vector3 F(float x,float y,float z) => CampusLayout.Fifty(x,y,z);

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
                    if(f>0) Path("Wing "+s+" level "+(f+1),P(99*s,y,CampusLayout.CorridorStart(s,f)+1),P(99*s,y,CampusLayout.EndOfCorridor(s,f)-1));
                    if(f==1)
                    {
                        Path("50 wing "+s,P(99*s,y,6),P(88*s,y,6));
                        Path("50 bridge "+s,P(88*s,y,6),P(56*s,y,6));
                        Path("50 landing to bridge "+s,F(56*s,y,1),F(46*s,y,1));
                        Path("50 corner "+s,F(48*s,y,1),F(48*s,y,6));
                        Path("Gallery 50 "+s,F(48*s,y,6),F(0,y,6));
                    }
                }
                foreach(float z in new[]{CampusLayout.EndDoorZ,CampusLayout.JunctionDoorZ(s)})
                    Path("Wing door "+s+" "+z,P(82*s,streetY,z),P(89*s,streetY,z),true);
                Path("50 door "+s,F(57*s,0,0),F(50*s,0,0),true);
                Path("100 spur "+s,P(40*s,0,68),P(40*s,0,CampusLayout.SpurTop+.55f));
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
            Path("50 gate approach",P(0,streetY,20),F(0,streetY,9));
            for(int f=1;f<=3;f++)
                Path("Б landing "+f,P(-91,3.4f*f,65.35f),P(-91,3.4f*f,68.5f));
            foreach(int s in new[]{-1,1})
            {
                Path("ground G "+s,P(s*15.3f,0,69),P(s*71,0,69));
                Path("underpass "+s,P(s*80,streetY,91),P(s*80,streetY,5));
                Path("vestibule "+s,P(s*5.4f,0,86),P(s*5.4f,0,75.71f),true);
                for(int f=1;f<=3;f++)
                    Path("upper landing "+s,P(s*6.6f,3.4f*f,65.72f),P(s*6.6f,3.4f*f,69));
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
                    if(CampusLayout.EndFlight(s,f))
                    {
                        var end=CampusLayout.WingEndRoute(s,f);
                        var approach=P(s*(f<=1?96:99),y,3);
                        Climb("wing end up "+s,approach,P(end[0].x,y,3),end[0],end[1],end[2],end[3],P(s*(f==0?96:99),y+3.4f,3));
                        Climb("wing end down "+s,end[3],end[2],end[1],end[0],P(end[0].x,y,3),approach);
                    }
                    var path=CampusLayout.CentralRoute(s,f);
                    Climb("central "+s,P(0,y,69),path[1],path[2],path[3],P(s*6.6f,y+3.4f,69));
                    Climb("central down "+s,P(s*6.6f,y+3.4f,69),path[2],path[1],P(0,y,69));
                    Climb("side G "+s,P(s*69-1.88f,y,71.8f),P(s*69-1.88f,y+1.7f,77.2f),
                        P(s*69+.19f,y+1.7f,77.2f),P(s*69+.19f,y+3.4f,71.8f));
                    var junction=CampusLayout.JunctionStairRoute(s,f);
                    Climb("Junction up "+s+" "+f,junction);
                    System.Array.Reverse(junction);
                    Climb("Junction down "+s+" "+f,junction);
                }
                Climb("dining "+s,CampusLayout.DiningRoute(s));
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
                Path("Balcony "+s,P(s*4.48f,5.1f,43.6f),P(s*4.48f,5.1f,22));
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
            foreach(string id in new[]{"stairs-A-lobby","stairs-A-2","stairs-B-2"})
            {
                var metalDoor=HingedDoor.Find(id);
                if(!metalDoor || !metalDoor.Heavy || metalDoor.IsOpen || metalDoor.Locked) Fail("heavy stair door "+id);
            }
            Path("Display approach",P(0,0,65.4f),P(6.88f,0,65.4f));
            var landing=HingedDoor.Find("stairs-A-2");
            var opposite=HingedDoor.Find("room-А-223");
            if(!landing || !opposite || landing.Locked || landing.IsOpen ||
               Mathf.Abs(landing.transform.position.z-opposite.transform.position.z)>.01f ||
               Vector3.Dot(landing.transform.forward,opposite.transform.forward)>-.99f)
                Fail("А-223 landing doors");
            // Sample the fixed wall before the open vestibule leaves cross the rays.
            foreach(int s in new[]{-1,1})
            for(int i=0;i<18;i++)
            {
                float x=47.54f+.42f*i;
                if(!Physics.Raycast(F(s*x,1.38f,0),Vector3.back,out var wallHit,2.1f)
                    || Mathf.Abs(wallHit.distance-1.91f)>.04f)
                    Fail("50 uneven wall "+s+" "+x+" hit "+wallHit.collider+" at "+wallHit.distance);
            }
            var doors=FindObjectsByType<HingedDoor>(FindObjectsSortMode.None);
            int pairs=0,singles=0;
            foreach(var door in doors)
            {
                if(door.IsCabinet) continue;
                bool main=door.Id.StartsWith("main-bay-");
                if(main) { if(!door.RightLeaf) pairs++; } else singles++;
                bool auditorium=door.Id.StartsWith("room-Г-40");
                bool paired=main||auditorium||door.Id=="room-Г-Библиотека"||door.Id=="room-Г-Читальный зал";
                if(paired && !door.Locked && !door.OtherLeaf) Fail("missing second leaf "+door.Id);
                if(door.GetComponentsInChildren<DoorLeaf>().Length!=(paired && door.Locked?2:1)) Fail("leaf count "+door.Id);
                if(!door.Locked) HingedDoor.SetState(door.Id,true);
            }
            if(pairs!=6) Fail("main vestibule");
            yield return new WaitForSeconds(.65f);
            Physics.SyncTransforms();
            Path("А-223 across landing",P(96,3.4f,2.6f),P(101.6f,3.4f,2.6f));
            // Exercise open leaves too. A hinge or handle must not catch the player.
            for(int f=0;f<3;f++)
            {
                float y=CampusLayout.Landing(f);
                foreach(int side in new[]{-1,1})
                {
                    var route=CampusLayout.CentralRoute(side,f);
                    var corner=P(side*6.6f,y,54.89f);
                    Climb("Library access "+f+" "+side,route[0],route[1],route[2],corner,P(0,y,54.89f),P(0,y,49),
                        P(0,y,54.89f),corner,route[2],route[3]);
                }
            }
            // The closed doorways are physical barriers even with all other doors open.
            foreach(string id in new[]{"B4-stop","50-left","50-right","50-side","50-bank","conference-1","conference-2","staff-50-203","staff-50-205","room-Б-220","room-Б-222"})
            {
                var door=HingedDoor.Find(id);
                if(!door || !door.Locked) { Fail("missing lock "+id); continue; }
                HingedDoor.SetState(id,true);
                Vector3 p=door.transform.position+Vector3.up;
                var dir=door.transform.forward;
                if(door.IsOpen || !Physics.Raycast(p-dir,dir,out var hit,1.3f) ||
                    hit.collider.GetComponentInParent<HingedDoor>()!=door) Fail("open "+id);
            }
            for(int i=-7;i<=7;i++)
            {
                if(!Physics.Raycast(F(i*.5f,streetY+1,9),Vector3.back,out var hit,1.5f)
                    || hit.collider.name!="Железные ворота 50") Fail("gate gap "+i);
                if(Physics.Raycast(F(i*.5f,.5f,6),Vector3.down,1.25f)) Fail("extra ground floor "+i);
            }
            foreach(int s in new[]{-1,1})
            {
                foreach(float z in new[]{CampusLayout.EndDoorZ,CampusLayout.JunctionDoorZ(s)})
                {
                    var yard=P(84*s,streetY,z);
                    if(z==CampusLayout.JunctionDoorZ(s))
                    {
                        var entry=CampusLayout.JunctionStreetRoute(s);
                        Climb("Wing street "+s,yard,entry[0],entry[1],entry[2],entry[3],entry[2],entry[1],entry[0],yard);
                        var up=CampusLayout.JunctionStairRoute(s,0);
                        Climb("Street to junction "+s,yard,entry[0],entry[1],entry[2],entry[3],up[0],up[1],up[2],up[3],
                            P(up[3].x,3.4f,69),P(85*s,3.4f,69));
                        continue;
                    }
                    var foot=P(89*s,streetY,z);
                    var hall=P(96*s,0,3);
                    if(!Physics.Raycast(hall+Vector3.up,s*Vector3.right,1.8f)) Fail("unsealed wing "+s+" "+z);
                    Climb("Wing entrance "+s+" "+z,yard,foot,hall,foot,yard);
                }
                var far=CampusLayout.WingEndRoute(s,0);
                Climb("Wing far landing "+s,P(84*s,streetY,CampusLayout.EndDoorZ),P(89*s,streetY,CampusLayout.EndDoorZ),P(95.5f*s,0,3),P(95.5f*s,0,1),
                    far[0],far[1],far[2],far[3],P(99*s,3.4f,3));
                var dining=CampusLayout.DiningRoute(s);
                var outer=HingedDoor.Find("entry-"+(56*s)+"-"+CampusLayout.DiningDoorZ);
                var inner=HingedDoor.Find("vestibule-50-"+s);
                if(!outer || !inner || !outer.IsOpen || !inner.IsOpen ||
                   Mathf.Abs(Vector3.Distance(outer.transform.position,inner.transform.position)-CampusLayout.VestibuleDepth)>.01f)
                    Fail("50 vestibule "+s);
                Climb("50 through to wing "+s,dining[0],dining[1],dining[2],dining[3],
                    P(56*s,3.4f,6),P(72*s,3.4f,6),P(88*s,3.4f,6),P(99*s,3.4f,6));
                var porch=F(s*52,0,0);
                var foyer=F(s*49,0,0);
                Climb("50 porch "+s,F(s*64,streetY,0),porch,foyer,
                    dining[0],dining[1],dining[2],dining[3],F(dining[3].x,3.4f,6),
                    dining[3],dining[2],dining[1],dining[0],foyer,porch,F(s*64,streetY,0));
                Climb("Main doors "+s,P(5.4f*s,streetY,92),P(5.4f*s,0,82),P(5.4f*s,0,69),
                    P(5.4f*s,0,82),P(5.4f*s,streetY,92));
                var turn=P(6.6f*s,-.64f,CampusLayout.YardDoorZ);
                Climb("G courtyard doors "+s,P(6.6f*s,0,67),turn,P(s*13.4f,-.64f,CampusLayout.YardDoorZ),P(s*17,streetY,CampusLayout.YardDoorZ),turn,P(6.6f*s,0,67));
                var lane=P(s*69+.19f,0,71.83f);
                var exit=P(s*69,streetY,79.13f);
                var street=P(s*69,streetY,84.2f);
                Climb("G outside "+s,P(s*69,0,69),lane,exit,street);
                Climb("G inside "+s,street,exit,lane,P(s*69,0,69));
                Climb("G side landing "+s,street,exit,lane,P(s*69-1.88f,0,71.83f),
                    P(s*69-1.88f,1.7f,77.2f),P(s*69+.19f,1.7f,77.2f),P(s*69+.19f,3.4f,71.8f));
                Climb("From hall to wing "+s,P(0,0,76),P(0,0,69),P(s*16,0,69));
            }
            foreach(var plan in CampusLayout.Facilities())
            foreach(float dx in plan.Entrances)
            {
                var rot=Quaternion.Euler(0,plan.Rotation,0);
                var p=plan.Center+rot*P(dx,0,-plan.Length/2);
                var forward=rot*Vector3.forward;
                if(plan.Kind=="coffee")
                {
                    // There is no doorway. Approach to within half a metre of the counter.
                    var order=plan.Center-forward*1.43f;
                    Path(plan.Number+" coffee",p-forward*1.1f,order);
                    if(!Physics.Raycast(order+Vector3.up*.83f,forward,out var counter,.62f) ||
                        counter.collider.name!="Стойка Atomic Coffee") Fail(plan.Number+" counter");
                }
                else Path(plan.Number+" leaf "+dx,p-forward*1.1f,p+forward*1.25f);
            }
            for(int x=-109;x<=-89;x++)
                if(!Physics.Raycast(P(x,4.7f,72.52f),Vector3.forward,out var wallHit,.7f) || wallHit.collider.name!="Стена у холла")
                    Fail("Б reception wall "+x);
            if(!Physics.Raycast(P(-99,4,69),Vector3.forward,out var deskHit,2.1f) ||
                deskHit.collider.name!="Стойка информации" || Mathf.Abs(deskHit.collider.transform.position.x+99)>.01f)
                Fail("Б reception axis");
            Vector3 Office(float x,float z,float h=0) => F(-41-x,3.4f+h,-16-z);
            foreach(int side in new[]{-1,1})
            {
                Path("Office to conference "+side,Office(side*7.5f,-12.5f),Office(side*7.5f,13.07f));
                foreach(float z in new[]{-2.35f,3.42f})
                {
                    Climb("Screening room "+side+" "+z,Office(side*2.43f,z-1.52f),Office(side*2.43f,z-5.24f,.96f),Office(side*2.43f,z-1.52f));
                }
                for(int i=0;i<5;i++)
                foreach(float z in new[]{-1f,1f})
                    if(!Physics.Raycast(F(side*(51+i),1.55f,0),z<0?Vector3.back:Vector3.forward,2.03f))
                        Fail("Vestibule side gap "+side+" "+i);
            }
            foreach(float z in new[]{4.4f,7.6f})
                if(!Physics.Raycast(P(96.78f,4.7f,z),Vector3.right,1) ||
                   !Physics.Raycast(P(88.94f,4.7f,z),Vector3.left,1)) Fail("Link reveal "+z);
            Path("Office computers",Office(12.22f,-11),Office(12.22f,11.1f));
            Path("Office study tables",Office(-11.49f,-11),Office(-11.49f,11.1f));
            Path("50 cloakroom clearance",F(-46,0,0),F(-46,0,7));
            Path("50 shortened hall",F(-37,0,5),F(-45,0,5));
            foreach(int s in new[]{-1,1})
            {
                Path("50 flush door "+s,F(s*47.92f,0,-1.28f),F(s*50.07f,0,-1.28f));
            }
            Path("Buffet staff door",F(-10,3.4f,.65f),F(-5,3.4f,.65f));
            Path("Buffet display case",F(9,3.4f,-2.14f),F(9,3.4f,2.4f));
            Path("Orange to buffet",F(32,3.4f,-4),F(23,3.4f,-4));
            Climb("Б-209 to desk",P(-91,3.4f,65.35f),P(-91,3.4f,69),P(-99,3.4f,69),P(-99,3.4f,70.42f));
            Path("Orange serving aisle",F(41,3.4f,-4),F(41,3.4f,-35));
            Path("Tray return aisle",F(28.7f,3.4f,-8),F(28.7f,3.4f,-35));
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
            // Heavy leaves return at most nine degrees per rendered frame.
            yield return new WaitForSeconds(.65f);
            for(int tick=0;tick<13;tick++) yield return null;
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
                if(r.Kind!="tiered") p+=r.transform.right*r.DoorOffset;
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
            foreach(string id in new[]{"Б-201","Б-202","Б-203","Б-204","Б-206","Б-220","Б-222"})
                if(unique.Contains(id)) Fail("unexpected classroom "+id);
            // The connection stays open even after closing all interactive doors.
            Path("Buffet permanent passage",F(23,3.4f,-4),F(32,3.4f,-4));
            if(!Physics.Raycast(F(26.87f,3.86f,-4),Vector3.back,out var leafHit,1.1f) ||
               leafHit.collider.name!="Открытая дверь в буфет" || leafHit.collider.GetComponentInParent<WorldAction>())
                Fail("Buffet leaf must be fixed on the left inside the canteen");
            int boundsChecked=0;
            void Boundary(Vector3 point,Vector3 outward)
            {
                foreach(float height in new[]{.7f,3.8f,12f})
                {
                    bool found=false;
                    foreach(var hit in Physics.RaycastAll(point+Vector3.up*height-outward, outward,1.05f))
                        if(hit.collider.name=="Граница кампуса" && Mathf.Abs(hit.distance-1)<.01f) found=true;
                    if(!found) Fail("campus edge "+point);
                    else boundsChecked++;
                }
            }
            foreach(int s in new[]{-1,1})
                for(int z=-16;z<=128;z+=2) Boundary(P(s*110,streetY,z),s*Vector3.right);
            foreach(int s in new[]{-1,1})
            for(int z=-18;z>=CampusLayout.RearBoundary(s*41);z-=2)
            {
                Boundary(P(26*s,streetY,z),s*Vector3.left);
                Boundary(P(56*s,streetY,z),s*Vector3.right);
            }
            for(int x=-110;x<=110;x+=2)
            {
                Boundary(P(x,streetY,CampusLayout.RearBoundary(x)),Vector3.back);
                Boundary(P(x,streetY,128),Vector3.forward);
            }
            foreach(int s in new[]{-1,1})
            {
                Path("50 side hall "+s,F(s*28,3.4f,6),F(s*28,3.4f,0));
                Path("50 foyer "+s,F(s*55,0,0),F(s*46,0,0),true);
            }
            Path("50 buffet right leaf",F(31,3.4f,1.81f),F(24,3.4f,1.81f));
            Path("50 buffet aisle",F(24,3.4f,1.81f),F(23,3.4f,-2.14f));
            Path("50 buffet counter",F(23,3.4f,-2.14f),F(8,3.4f,-2.14f));
            // The public face of the new service counter is at local X=7.35.
            var orderPoint=F(7.85f,3.4f,-1);
            Path("50 buffet centre",F(23,3.4f,-1),orderPoint);
            if(!Physics.Raycast(orderPoint+Vector3.up*.83f,Vector3.left,out var tillHit,.6f) ||
               tillHit.collider.name!="Стойка буфета") Fail("50 buffet order point");
            Path("50 office buffet",F(-29,3.4f,0),F(-24,3.4f,0));
            Path("50 walnut screen",F(-24,3.4f,0),F(-22,3.4f,1.37f));
            Path("50 pastries",F(-22,3.4f,1.37f),F(-7,3.4f,1.37f));
            Path("50 window tables",F(-17.67f,3.4f,1.37f),F(-17.67f,3.4f,-11.2f));
            for(int i=0;i<2;i++)
            {
                float z=-4.5f-3.69f*i;
                Path("50 buffet seating "+i,F(-24,3.4f,z),F(-7,3.4f,z));
            }
            for(int i=0;i<15;i++)
                if(!Physics.Raycast(F(-25.8f+i*.49f,5.25f,0),Vector3.back,1.4f)) Fail("Buffet screen gap "+i);
            foreach(int s in new[]{-1,1})
            {
                Path("50 straight "+s,P(46*s,3.4f,6),P(99*s,3.4f,6));
                for(int i=0;i<14;i++)
                {
                    float x=s*(38.25f+i*.5f);
                    if(!Physics.Raycast(F(x,6.12f,4.7f),Vector3.back,1) ||
                       !Physics.Raycast(F(x,6.12f,.7f),Vector3.back,1)) Fail("Stair side gap "+x);
                }
                for(int i=0;i<8;i++)
                {
                    float z=.25f+.5f*i;
                    if(!Physics.Raycast(F(s*37.4f,6.16f,z),Vector3.right*s,1) ||
                        Physics.Raycast(F(s*45.6f,5,z),Vector3.left*s,1)!=(i>=4)) Fail("Stair access "+s+" "+z);
                }
            }
            Path("50 lower coffee",F(37,0,5.63f),F(37,0,3.35f));
            Path("50 coffee wall seating",F(-55.45f,3.4f,.12f),F(-50.65f,3.4f,.12f));
            Path("50 coffee window seating",F(-50.51f,3.4f,5.85f),F(-43.93f,3.4f,5.85f));
            Path("50 upper coffee",F(-49,3.4f,1),F(-49,3.4f,5.25f));
            Path("50 WC approach",F(45.54f,0,-1),F(39,0,-1));
            if(!Physics.Raycast(F(27,4.52f,.69f),Vector3.left,out var fixedLeaf,1.2f) ||
               fixedLeaf.collider.name!="Левая створка закрыта" ||
               !Physics.Raycast(F(26.65f,4.52f,1.81f),Vector3.forward,out var heldLeaf,1.1f) ||
               heldLeaf.collider.name!="Правая створка наружу") Fail("50 lobby buffet leaf orientation");
            for(int x=-24;x<=24;x+=2)
                if(Physics.Raycast(F(x,4,-14),Vector3.down,1)) Fail("50 rear infill "+x);
            foreach(var r in CampusLayout.Rooms(2,3))
                if(r.Center.z<CampusLayout.BetaDoorZ) Fail("beyond locked door "+r.Number);
            if(CampusWorld.RollRoom!="Б-212") Fail("roll call room");
            Path("spawn to gate",P(0,streetY,117),P(0,streetY,122.4f));
            if(!Array.Exists(all,a=>a.Kind=="exit" && Mathf.Abs(a.transform.position.z-CampusLayout.GateZ)<.01f))
                Fail("exit gate");
            Debug.Log("CAMPUS perimeter="+boundsChecked);
            int windowCount=0;
            foreach(var room in rooms)
            {
                if(room.Kind!="classroom" && room.Kind!="seminar" && room.Kind!="tiered") continue;
                float eye=room.Kind=="tiered"?2.43f:1.75f;
                Vector3 wall=room.transform.TransformPoint(P(0,eye,(room.Length+.21f)/2));
                bool glazed=false;
                foreach(var hit in Physics.RaycastAll(wall-room.transform.forward*.64f,room.transform.forward,1.08f))
                {
                    if(hit.collider.name=="Оконное стекло") glazed=true;
                    else if(hit.collider.name!="Граница кампуса" || hit.collider.GetComponent<Renderer>().enabled) Fail("blocked window "+room.Number+" "+hit.collider.name);
                }
                if(!glazed) Fail("no glass "+room.Number);
                else windowCount++;
            }
            Debug.Log("CAMPUS classroom windows="+windowCount);
            int sealedLabs=0,supports=0;
            foreach(var col in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
            {
                if(col.name!="Опора перехода") continue;
                supports++;
                if(col.bounds.min.y>streetY || !Physics.Raycast(col.bounds.center-Vector3.up*2.22f,Vector3.down,.38f))
                    Fail("suspended column "+col.bounds.center);
            }
            if(supports!=12) Fail("bridge support count");
            foreach(int wing in new[]{1,2})
                if(CampusLayout.Rooms(wing,0).Count!=0) Fail("ground wing rooms");
            foreach(int f in new[]{2,3})
            foreach(var plan in CampusLayout.Rooms(1,f))
            {
                if(unique.Contains(plan.Number) || HingedDoor.Find("room-"+plan.Number)) Fail("lab interior "+plan.Number);
                if(plan.Kind=="closedRear") continue;
                var panel=HingedDoor.Find("lab-"+plan.Number);
                if(!panel || !panel.Locked) { Fail("missing lock "+plan.Number); continue; }
                HingedDoor.SetState(panel.Id,true);
                if(panel.IsOpen) Fail("lab unlocked "+plan.Number);
                Vector3 dir=Quaternion.Euler(0,plan.Rotation,0)*Vector3.forward;
                if(!Physics.Raycast(plan.Entrance-dir*.84f+Vector3.up,dir,out var doorHit,1.5f)
                    || doorHit.collider.name!="Закрытая лаборатория "+plan.Number
                    || doorHit.collider.GetComponentInParent<HingedDoor>()!=panel) Fail("open lab "+plan.Number);
                else sealedLabs++;
            }
            foreach(var item in all)
            {
                var p=item.transform.position;
                if((item.Kind=="page" || item.Kind=="book") && ((Mathf.Abs(p.x)>88 && p.y<3.4f) ||
                    (p.x<-88 && p.y>10 && p.z<CampusLayout.BetaDoorZ) ||
                    (p.x>72 && p.y>=6.8f))) Fail("unreachable "+item.Id);
            }
            Debug.Log("CAMPUS closed lab doors="+sealedLabs+" bridge supports="+supports);
            int groundSamples=0,gaps=0;
            for(float x=-109.75f;x<110;x+=.5f)
            for(float z=(CampusLayout.RearBoundary(x))+.25f;z<128;z+=.5f)
            {
                if(Mathf.Abs(x)<7.8f && z>=56 && z<67.5f) continue;
                groundSamples++;
                if(!Physics.CheckSphere(P(x,streetY-.23f,z),.045f,~0,QueryTriggerInteraction.Ignore)) gaps++;
            }
            if(gaps!=0) Fail("ground gaps "+gaps);
            Debug.Log("CAMPUS ground samples="+groundSamples);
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
                ("cloak-left",P(6.11f,1.58f,67.8f),P(7.8f,1.07f,63.4f)),
                ("cloak-right",P(-6.11f,1.58f,67.8f),P(-7.8f,1.07f,63.4f)),
                ("G-court-door",P(-5.86f,1.11f,57.35f),P(-7.8f,.55f,56.93f)),
                ("G-court",P(17.4f,.12f,55.5f),P(10.4f,.44f,56.95f)),
                ("G-court-other",P(-17.4f,.12f,55.5f),P(-10.4f,.44f,56.95f)),
                ("G-yard-vestibule",P(8.13f,.96f,56.95f),P(10.4f,.7f,56.95f)),
                ("G-bridge",P(-76.5f,1.68f,80.8f),P(-80,3.67f,70.5f)),
                ("G-hangers",P(-13.09f,1.59f,69.43f),P(-12.13f,1.47f,65.71f)),
                ("G-doors",P(5.4f,1.67f,77.58f),P(5.4f,1.33f,73.8f)),
                ("G-lower-turn",P(6.62f,1.02f,57.22f),P(1.1f,-.79f,57.4f)),
                ("G-basement",P(7.5f,1.65f,76.8f),P(11.3f,.38f,76.8f)),
                ("G-stairwell",P(0,5.06f,69.8f),P(1.7f,6.12f,59.3f)),
                ("G-info",P(0,3.78f,51.57f),P(3.44f,3.48f,48.3f)),
                ("G-columns",P(5.5f,1.68f,74.45f),P(-2.44f,1.46f,67.1f)),
                ("G-cloakroom",P(-5.3f,1.67f,70.21f),P(-10.15f,1.52f,67.5f)),
                ("G-lower",P(6.6f,1.65f,63.15f),P(6.5f,.12f,57)),
                ("G-foyer-low",P(6.6f,3.75f,54.6f),P(-3,3.57f,53.42f)),
                ("G-foyer-high",P(6.6f,6.73f,54.6f),P(-3,6.55f,53.42f)),
                ("G-link-view",P(67.4f,11.83f,68.6f),P(75,11.6f,65.6f)),
                ("G-landing",P(6.56f,3.75f,57.91f),P(1.37f,3.48f,54.13f)),
                ("G-return",P(6.56f,3.75f,56.84f),P(5.93f,4.69f,65.9f)),
                ("G-return-down",P(-5.91f,5.04f,67.26f),P(-6.07f,3.57f,58.4f)),
                ("G-return-3",P(6.25f,8.43f,66.94f),P(6.03f,6.53f,57.65f)),
                ("G-library-2",P(-6.57f,6.73f,57.44f),P(-1.5f,6.48f,54.9f)),
                ("G-cross",P(0,2.77f,57.37f),P(5.26f,3.47f,57.28f)),
                ("A-4",P(99,11.83f,52),P(99,11.68f,21)),
                ("A-career-glass",P(97.98f,5,69.61f),P(100.5f,5.32f,73.75f)),
                ("G-screen-wide",P(.79f,1.58f,68.53f),P(3.33f,1.59f,62.66f)),
                ("50-islands",Office(7.5f,-3.78f,1.57f),Office(10.27f,-6.71f,1.13f)),
                ("A-career",P(98.67f,5,65.1f),P(99.98f,4.96f,71.22f)),
                ("B-gallery",P(-88.61f,5,6.46f),P(-96.4f,4.97f,5.51f)),
                ("B-chalk",P(-92.65f,5,7.77f),P(-92.75f,5,4.3f)),
                ("B-charge",P(-102.45f,5,11.44f),P(-97.6f,4.94f,10.38f)),
                ("B-metal",P(-100,5,4.26f),P(-97.5f,4.87f,3)),
                ("50-wall-seats",Office(4.3f,-9,1.58f),Office(0,-13,1.11f)),
                ("50-facade",P(34,.3f,21),P(31,1.5f,14)),
                ("A-hall",P(98.74f,5,68.48f),P(90,4.88f,67.64f)),
                ("A-rosatom",P(94.19f,5,68.9f),P(90,4.78f,66.81f)),
                ("A-G-stairs",P(92.28f,5,70.54f),P(93.91f,4.47f,65.27f)),
                ("A-G-exit",P(94.66f,4.98f,65.05f),P(90.05f,4.86f,68.62f)),
                ("G-open-door",P(13.13f,1.55f,69.49f),P(12.23f,1.44f,65.42f)),
                ("G-2027",P(2.64f,1.61f,68.44f),P(7.68f,1.6f,65.43f)),
                ("G-timber",P(-9.72f,1.58f,70.58f),P(-11.33f,1.56f,67.5f)),
                ("50-short-hall",F(-42.25f,1.62f,5.9f),F(-36,1.48f,3.4f)),
                ("50-clearance",F(-49.94f,1.59f,2),F(-45.42f,1.51f,4.63f)),
                ("A-third",P(92,8.42f,68.65f),P(98,8.21f,71.9f)),
                ("A-entrance",P(81.67f,.02f,55.64f),P(88.1f,.12f,60.87f)),
                ("A-foundations",P(80,.02f,75.61f),P(80,1.28f,63)),
                ("A-landing",P(93.03f,1.63f,65.61f),P(95,1.95f,61.88f)),
                ("G-reading",P(0,3.76f,46.94f),P(0,4.4f,26)),
                ("G-balcony",P(0,6.73f,45.83f),P(0,4.24f,33)),
                ("G-study",P(4.55f,6.73f,44.08f),P(6.34f,6.29f,36)),
                ("G-generators",P(60,1.7f,41),P(60,1.24f,48.4f)),
                ("A-304",P(98,8.4f,68.3f),P(98,8.3f,73)),
                ("G-sign",P(9,16.9f,86),P(0,15.2f,80)),
                ("G-title",P(0,15.8f,101),P(0,15,80)),
                ("checkpoint",P(0,1.4f,108),P(0,1,123)),
                ("boundary",P(91,1.2f,-8),P(78,.65f,-16)),
                ("50-tables",F(-24.6f,5.46f,-6.27f),F(-13,4.46f,-6.24f)),
                ("50-screen",F(-27.55f,5,0),F(-22,4.76f,-.79f)),
                ("50-stair-grille",F(50.7f,5,.95f),F(45,4.97f,1.8f)),
                ("50-A223",P(99,5,8),P(99,5,1.8f)),
                ("50-A-stair",P(100.06f,5,4.45f),P(97.5f,4.88f,2.54f)),
                ("50-bin",F(-43.32f,5,4.97f),F(-46.71f,4.28f,7.14f)),
                ("50-coffee-bar",F(-53.36f,5,.14f),F(-53.36f,5,5.34f)),
                ("50-from-B",F(-57,5,1),F(-51,4.9f,3.5f)),
                ("50-coffee-seats",F(-49.54f,5,4.57f),F(-52.72f,4.72f,-1.22f)),
                ("50-coffee-window",F(-51,5,4.1f),F(-47,4.7f,7.38f)),
                ("50-frame",F(30,5,6),F(20,5,6)),
                ("50-bank",F(46.43f,5,5.75f),F(51,4.93f,2.6f)),
                ("50-A",F(46,5,1),F(56,5,1.12f)),
                ("50-B",F(-46,5,1),F(-56,5,1.4f)),
                ("50-from-A",F(52.31f,5,1.67f),F(43,4.94f,1.93f)),
                ("50-buffet-doors",F(32,5,3.93f),F(26,4.87f,2.53f)),
                ("50-counter",F(-11.48f,5,-4.5f),F(-6,4.8f,-4)),
                ("50-coffee",F(37.8f,1.59f,5.81f),F(33.32f,1.57f,3.46f)),
                ("50-coffee-turn",F(38.62f,3.26f,2.83f),F(33.5f,1.51f,3.46f)),
                ("50-wc",F(45.48f,1.6f,1.24f),F(43.16f,1.47f,-1.89f)),
                ("50-blinds",F(35.9f,1.6f,5.18f),F(45,1.43f,7.23f)),
                ("50-vestibule",F(-54.9f,1.58f,0),F(-52,1.43f,0)),
                ("50-cloak",F(-45.86f,1.6f,.37f),F(-50.18f,1.4f,3.98f)),
                ("50-cubes",F(-30.8f,5,3.8f),F(-30.8f,4.96f,-2)),
                ("50-doors",F(-41,5,7),F(-41,4.85f,-1)),
                ("50-belt",F(29,5,-11),F(27.5f,4.24f,-29)),
                ("50-service",F(30.2f,5,-32.8f),F(35,4.69f,-37.4f)),
                ("50-kitchen",F(42,5,-31),F(41,4.99f,-37)),
                ("50-buffet-link",F(29.63f,5,-3.15f),F(26,4.78f,-4.36f)),
                ("B-exit",P(-91,5,64.9f),P(-96,5,69)),
                ("50-short",F(0,82,-17),F(0,0,-18)),
                ("50-rear",F(53.9f,5,-2.9f),F(40,4.85f,-19)),
                ("50-office",Office(7.46f,-12.82f,1.61f),Office(6,5.5f,1.53f)),
                ("50-office-left",Office(-7.6f,-11.2f,1.6f),Office(-5.3f,4.2f,1.51f)),
                ("50-lounge",Office(-9.43f,10.5f,1.59f),Office(-2.39f,2.54f,1.4f)),
                ("50-computers",Office(8.13f,-10.84f,1.66f),Office(11.64f,-4.11f,1.4f)),
                ("50-conference",Office(3.26f,5.64f,1.65f),Office(5.89f,13.92f,1.51f)),
                ("50-tandem",Office(-5.41f,-10.68f,1.71f),Office(-1.32f,-2.25f,1.49f)),
                ("50-cinema",Office(6.76f,-8.64f,1.6f),Office(2.42f,-4.65f,1.54f)),
                ("50-screening",Office(0,-7.55f,2.21f),Office(0,-2.35f,1.41f)),
                ("50-exit-A",F(45.96f,1.6f,3.38f),F(50.6f,1.52f,-.79f)),
                ("50-exit-B",F(-45.81f,1.6f,3.86f),F(-50.6f,1.49f,-.56f)),
                ("50-dining-buffet",F(24.68f,5,1.8f),F(14,4.82f,-1.78f)),
                ("50-buffet-video",F(8.13f,5,-1.88f),F(24,4.81f,-1.36f)),
                ("50-buffet-menu",F(9.8f,5,-1.8f),F(4.3f,4.84f,-1.2f)),
                ("50-buffet-window",F(9,5,-1.03f),F(12.54f,4.48f,-5.43f)),
                ("50-office-sofas",Office(-9.24f,-9.23f,1.54f),Office(-12.15f,1.75f,1.37f)),
                ("50-study",Office(-7.3f,-9.6f,1.63f),Office(-10.14f,-4.77f,1.22f)),
                ("50-staff",F(-10,5,.88f),F(-4.37f,4.93f,-1.48f)),
                ("50-A-passage",P(93.67f,5,5.45f),P(97.47f,4.91f,6.06f)),
                ("50-A-leaves",P(91.54f,5,6.53f),P(87.76f,4.89f,5.98f)),
                ("50-left",F(50.05f,1.6f,0),F(42,1.6f,2.4f)),
                ("50-gallery",F(19.45f,5,5.51f),F(6,4.9f,6.65f)),
                ("50-foyer",F(-50.05f,1.6f,0),F(-42,1.6f,2.4f)),
                ("50-buffet",F(-24.13f,5,1.32f),F(-15,4.82f,-2.28f)),
                ("B-hall",P(-97,5,68.65f),P(-104,4.94f,69.36f)),
                ("B-desk",P(-99,5,66.4f),P(-99,4.87f,71.5f)),
                ("B-screen",P(-101.6f,5,70.28f),P(-93.1f,4.89f,66.1f)),
                ("B-link",P(-98.5f,5,5.74f),P(-89,4.83f,6.47f)),
                ("B-220",P(-98.4f,5,8.94f),P(-100.5f,4.92f,5.75f)),
                ("B-3",P(-99,8.43f,43),P(-99,8.31f,8)),
                ("B-4",P(-99,11.81f,64.9f),P(-99,11.67f,60)),
                ("50-entry",F(-2.41f,.04f,14.62f),F(0,.66f,8)),
                ("base-50",F(24,.03f,20),F(28,1.36f,14)),
                ("base-window",P(29.6f,-.91f,31.2f),P(31,-.64f,30.2f)),
                ("lane-A",P(54,.08f,20.6f),P(30,.15f,19)),
                ("lane-B",P(-54,.08f,20.6f),P(-30,.15f,19)),
                ("rear-A",P(84,.3f,-9),P(97,.55f,0)),
                ("rear-B",P(-84,.3f,-9),P(-97,.55f,0)),
                ("base-post",P(76,-.8f,58),P(79,-1.62f,62)),
                ("base-A",P(24,-.3f,19),P(33,0,30)),
                ("base-B",P(-24,-.3f,19),P(-33,0,30)),
                ("base-library",P(18,-.3f,26),P(8,1,33)),
                ("square",P(8,2,119),P(0,6.6f,87)),
                ("G-hall",P(-16f,4.99f,69),P(-38f,4.76f,69)),
                ("A-2",P(99f,5,47),P(99f,4.85f,24)),
                ("A-lab",P(99f,8.4f,29),P(99f,8.3f,57)),
                ("B",P(-99f,5,35),P(-99f,4.8f,58)),
                ("G-B",P(-72.5f,5,69),P(-88f,4.89f,69)),
                ("G-A",P(87f,8.4f,69),P(72f,8.32f,69)),
                ("gallery",P(60f,5,6),P(82f,4.9f,6)),
                ("underpass",P(-82f,1.76f,84),P(-79f,5.5f,69)),
                ("50",F(28,5,5.75f),F(46,4.86f,5)),
                ("coffee",F(-48.52f,5,2.4f),F(-55,5,3.4f)),
                ("office",Office(-8.1f,-8.9f,1.6f),Office(-2.7f,4.2f,1.47f)),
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
                ("G-lift",P(-1.3f,1.66f,67.43f),P(-4.15f,1.4f,62.63f)),
                ("G-exit",P(70,1.62f,84),P(69,1.28f,80)),
                ("G-vestibule",P(0,1.65f,72.25f),P(0,1.39f,78.25f)),
                ("50-stairs",F(48.5f,1.6f,4.85f),F(41,2.1f,2)),
                ("B-stair",P(-91,5,68.4f),P(-92,4.52f,61))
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
            foreach(string id in new[]{"Г-207",CampusWorld.RollRoom,"А-211","А-220","Г-Библиотека","50-204"})
            {
                var r=Array.Find(rooms,x=>x.Number==id);
                if(!r) { Fail("absent "+id); continue; }
                shots.Add((id,r.transform.TransformPoint(P(r.Kind=="library"?0:-r.Width*.34f,1.6f,-r.Length*.39f)),
                    r.transform.TransformPoint(P(r.Width*.13f,1.37f,r.Length*.1f))));
            }
            foreach(int f in new[]{2,3})
            foreach(var r in CampusLayout.Rooms(1,f))
            {
                if(r.Number!="А-403" && r.Number!="А-316" && r.Number!="А-320" && r.Number!="А-409") continue;
                shots.Add((r.Number,P(r.Entrance.x>99?98.02f:99.98f,3.4f*f+1.6f,r.Entrance.z-1.05f),r.Entrance+P(0,1.35f,0)));
            }
            foreach(string id in new[]{"Г-220","Г-207","А-211",CampusWorld.RollRoom})
            {
                var room=Array.Find(rooms,x=>x.Number==id);
                shots.Add((id+"-window",room.transform.TransformPoint(P(0,1.64f,room.Length/2-2)),
                    room.transform.TransformPoint(P(.25f,1.51f,room.Length/2+3))));
            }
            foreach(var shot in shots)
            {
                cam.transform.position=shot.position; cam.transform.LookAt(shot.target);
                yield return new WaitForSeconds(.42f);
                CampusWorld.UpdateLights(shot.position); yield return null;
                Save(cam,prefix+"-"+shot.name+".png");
            }
            var heavy=Array.Find(doors,d=>d.Id=="yard-А-100-left");
            heavy.Inward=true;
            heavy.SetPush(0,.35f);
            heavy.PushFrame(out var contact,out var normal,out var passage);
            cam.transform.position=contact-normal*.31f+Vector3.up*1.52f;
            cam.transform.rotation=Quaternion.LookRotation(passage)*Quaternion.Euler(6,-3,-4);
            CampusWorld.UpdateLights(cam.transform.position);
            yield return null;
            Save(cam,prefix+"-shoulder.png");
            Debug.Log("CAMPUS finished shots="+(shots.Count+1)+" errors="+errors);
            Application.Quit(errors==0?0:1);
        }
    }
}
