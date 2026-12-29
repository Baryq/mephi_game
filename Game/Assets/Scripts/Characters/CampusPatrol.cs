using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public sealed class CampusPatrol : MonoBehaviour
    {
        static readonly List<CampusPatrol> all = new List<CampusPatrol>();
        Vector3 home, destination, axis=Vector3.right;
        bool guard, chasing;
        int direction=1;
        float investigateUntil, lost, pause;
        CharacterController body;
        Light lamp;
        GameObject keyModel;
        Transform leftLeg, rightLeg, leftArm, rightArm;
        Transform mask;
        Quaternion maskRest;
        Quaternion[] restRotations;
        float walkPhase;
        static readonly Dictionary<string,Material> characterMaterials = new Dictionary<string,Material>();
        bool keyTaken;
        public static CampusPatrol Guard { get; private set; }
        public bool CanTakeKey(Vector3 player)
        {
            Vector3 delta=player-transform.position; if(Mathf.Abs(delta.y)>1.5f) return false; delta.y=0;
            return guard && !keyTaken && !chasing && delta.magnitude<1.8f &&
                Vector3.Dot(transform.forward,delta.normalized)<-.55f;
        }
        public static void RemoveGuardKey()
        {
            if(!Guard) return;
            Guard.keyTaken=true;
            if(Guard.keyModel) Destroy(Guard.keyModel);
        }
        public static void Create(Vector3 position, bool isGuard, int index)
        {
            var go=new GameObject(isGuard?"Охранник":"Преподаватель "+index);
            go.transform.position=position+Vector3.up*.08f;
            var p=go.AddComponent<CampusPatrol>(); p.home=position; p.guard=isGuard;
            if(index==1 || index==2) p.axis=Vector3.forward;
            go.transform.rotation=Quaternion.LookRotation(p.axis);
            p.body=go.AddComponent<CharacterController>(); p.body.height=1.9f;
            p.body.center=Vector3.up*.95f; p.body.radius=.3f;
            p.body.stepOffset=.36f;
            foreach(var other in all) if(other) Physics.IgnoreCollision(other.body,p.body);
            p.MakeModel(isGuard,index); all.Add(p);
            if(isGuard && !Guard) Guard=p;
            else if(isGuard && p.keyModel) p.keyModel.SetActive(false);
        }
        internal static void AllowPassage(CharacterController player)
        {
            foreach(var p in all) if(p && p.body.enabled) Physics.IgnoreCollision(player,p.body);
        }
        void Part(PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var g=GameObject.CreatePrimitive(type); g.transform.SetParent(transform,false);
            g.transform.localPosition=pos; g.transform.localScale=scale;
            Destroy(g.GetComponent<Collider>());
            var m=new Material(Shader.Find("Standard")); m.color=color;
            g.GetComponent<Renderer>().sharedMaterial=m;
        }
        static Transform FindPart(Transform root,string name)
        {
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
                if(t.name==name || t.name.StartsWith(name+".")) return t;
            return null;
        }
        void LateUpdate()
        {
            if(!mask || !CampusGame.Instance || !CampusGame.Instance.Playing) return;
            float beat=Time.time+(guard?1.3f:home.x);
            float tilt=chasing ? 0 : Mathf.Sin(beat*1.21f)*5;
            float pitch=chasing ? -6 : Mathf.Sin(beat*.85f)*3;
            var target=Quaternion.Euler(pitch,0,tilt)*maskRest;
            mask.localRotation=Quaternion.Slerp(mask.localRotation,target,Time.deltaTime*(chasing?9:3));
        }

        static Material CharacterMaterial(string name)
        {
            if(characterMaterials.TryGetValue(name,out var existing) && existing) return existing;
            Color c;
            switch(name)
            {
                case "Ash": c=new Color(.64f,.60f,.51f); break;
                case "Clay": c=new Color(.45f,.40f,.32f); break;
                case "Void": c=new Color(.008f,.009f,.01f); break;
                case "Glint": c=new Color(1,.83f,.49f); break;
                case "SkinWarm": c=new Color(.62f,.38f,.25f); break;
                case "SkinLight": c=new Color(.76f,.52f,.37f); break;
                case "SkinDeep": c=new Color(.38f,.22f,.15f); break;
                case "HairDark": c=new Color(.055f,.039f,.033f); break;
                case "HairGrey": c=new Color(.36f,.34f,.30f); break;
                case "HairBrown": c=new Color(.19f,.085f,.043f); break;
                case "Navy": c=new Color(.035f,.065f,.12f); break;
                case "Charcoal": c=new Color(.065f,.075f,.085f); break;
                case "Olive": c=new Color(.16f,.19f,.12f); break;
                case "Burgundy": c=new Color(.25f,.055f,.075f); break;
                case "Cream": c=new Color(.76f,.70f,.57f); break;
                case "Blue": c=new Color(.15f,.27f,.39f); break;
                case "Leather": c=new Color(.055f,.035f,.025f); break;
                case "Sole": c=new Color(.025f,.028f,.032f); break;
                case "Brass": c=new Color(.62f,.39f,.12f); break;
                case "Eye": c=new Color(.022f,.026f,.025f); break;
                default: return null;
            }
            var m=new Material(Shader.Find("Standard")); m.name=name; m.color=c;
            m.SetFloat("_Glossiness",name=="Brass" || name=="Leather" ? .5f : .22f);
            if(name=="Glint")
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor",c*1.35f);
            }
            if(name=="Void") m.SetFloat("_Glossiness",0);
            characterMaterials[name]=m; return m;
        }
        void MakeModel(bool security,int index)
        {
            string modelName=security?"Guard":"Teacher_0"+(index%3+1);
            var prefab=Resources.Load<GameObject>("Characters/"+modelName);
            if(prefab)
            {
                var model=Instantiate(prefab,transform,false);
                foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=renderer.sharedMaterials;
                    for(int i=0;i<mats.Length;i++) if(mats[i])
                    {
                        string n=mats[i].name.Replace(" (Instance)","");
                        var m=CharacterMaterial(n); if(m) mats[i]=m;
                    }
                    renderer.sharedMaterials=mats;
                }
                mask=FindPart(model.transform,"MaskPivot");
                if(mask) maskRest=mask.localRotation;
                leftLeg=FindPart(model.transform,"Leg_L"); rightLeg=FindPart(model.transform,"Leg_R");
                leftArm=FindPart(model.transform,"Arm_L"); rightArm=FindPart(model.transform,"Arm_R");
                if(leftLeg && rightLeg && leftArm && rightArm)
                    restRotations=new [] {leftLeg.localRotation,rightLeg.localRotation,leftArm.localRotation,rightArm.localRotation};
            }
            else
            {
                Color coat=new Color(.12f,.16f,.22f), skin=new Color(.58f,.44f,.34f);
                Part(PrimitiveType.Capsule,new Vector3(0,1.08f,0),new Vector3(.53f,.52f,.36f),coat);
                Part(PrimitiveType.Sphere,new Vector3(0,1.72f,0),Vector3.one*.32f,skin);
                foreach(int s in new [] {-1,1})
                {
                    Part(PrimitiveType.Capsule,new Vector3(s*.14f,.38f,0),new Vector3(.18f,.38f,.19f),coat);
                    Part(PrimitiveType.Capsule,new Vector3(s*.36f,1.06f,0),new Vector3(.16f,.38f,.17f),coat);
                }
            }
            if(guard)
            {
                var hook=new GameObject("Key ring");
                hook.transform.SetParent(transform,false);
                hook.transform.localPosition=new Vector3(.26f,.88f,-.2f);
                keyModel=PropModels.Create("Ключ КПП",hook.transform);
                keyModel.transform.localScale=Vector3.one*1.6f;
                keyModel=hook;
                var g=new GameObject("Patrol light"); g.transform.SetParent(transform,false);
                Transform grip=rightArm;
                if(leftArm && rightArm && transform.InverseTransformPoint(leftArm.position).x>0) grip=leftArm;
                raisedArm=grip;
                if(grip) grip.rotation=Quaternion.AngleAxis(-71,transform.right)*grip.rotation;
                g.transform.localPosition=new Vector3(.23f,1.22f,.81f);
                g.transform.localRotation=Quaternion.Euler(12,0,0);
                var torch=PropModels.Create("torch",g.transform).transform;
                torch.localPosition=Vector3.back*.197f;
                lamp=g.AddComponent<Light>(); lamp.type=LightType.Spot; lamp.range=13;
                lamp.spotAngle=48; lamp.intensity=12; lamp.shadows=LightShadows.Soft;
                lamp.color=new Color(1,.91f,.69f);
                g.AddComponent<PatrolBeam>();
            }
        }
        Transform raisedArm;
        internal bool CanSee(Vector3 point)
        {
            if(guard && (!lamp || !lamp.isActiveAndEnabled || lamp.intensity<=0)) return false;
            Vector3 eye=guard?lamp.transform.position:transform.position+Vector3.up*1.55f;
            Vector3 delta=point-eye;
            float range=guard?lamp.range:9;
            float half=guard?lamp.spotAngle*.5f:48;
            Vector3 direction=guard?lamp.transform.forward:transform.forward;
            if(delta.sqrMagnitude>range*range || Vector3.Dot(direction,delta.normalized)<Mathf.Cos(half*Mathf.Deg2Rad)) return false;
            if(!Physics.Linecast(eye,point,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return true;
            if(hit.transform!=CampusGame.Instance.Player) return false;
            // A host standing between the beam and a teammate must not mask a wall farther on.
            foreach(var blocker in Physics.RaycastAll(eye,delta.normalized,delta.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                if(blocker.transform!=CampusGame.Instance.Player) return false;
            return true;
        }
        readonly PatrolRoute route=new PatrolRoute();
        readonly PatrolStairs stairs=new PatrolStairs();
        readonly Dictionary<int,Vector3> witnessed=new Dictionary<int,Vector3>();
        int radioListener=-1;
        Vector3 radioEntrance;

        internal bool Locate(int who,StudentPose pose,float progress,ref Vector3 feet)
        {
            bool desk=pose==StudentPose.UnderDesk;
            bool entering=pose==StudentPose.Enter || desk;
            if(!entering && pose!=StudentPose.Hidden) witnessed.Remove(who);
            else if(witnessed.TryGetValue(who,out var entrance))
            {
                if((entrance-feet).sqrMagnitude<8) { feet=entrance; return true; }
                witnessed.Remove(who);
            }
            if(pose==StudentPose.Hidden)
            {
                if(who!=radioListener || Time.time>=investigateUntil ||
                   (feet-radioEntrance).sqrMagnitude>2.25f || (transform.position-radioEntrance).sqrMagnitude>1.44f ||
                   Physics.Linecast(transform.position+Vector3.up,radioEntrance+Vector3.up)) return false;
                feet=radioEntrance;
                return true;
            }
            bool low=pose==StudentPose.Duck || pose==StudentPose.Brace;
            if(entering && progress<.7f)
            {
                float eye=desk?Mathf.Lerp(1.48f,.33f,Mathf.SmoothStep(0,1,progress/.45f)):1.45f-progress*.65f;
                if(CanSee(feet+Vector3.up*eye) || CanSee(feet+Vector3.up*(eye*.7f)))
                { witnessed[who]=feet; return true; }
            }
            if(desk)
            {
                if((feet-transform.position).sqrMagnitude>16 || !CanSee(feet+Vector3.up*.29f)) return false;
                witnessed[who]=feet;
                return true;
            }
            return !entering && (CanSee(feet+Vector3.up*(low?.78f:1.15f)) || CanSee(feet+Vector3.up*(low?.52f:1.52f)));
        }
        HingedDoor pushing;
        float pressure,waitForSwing,scan,attention;
        Quaternion facing;
        public static void Distraction(Vector3 point) => Hear(point,18);
        public static void HearVoice(Vector3 point,float range) => Hear(point,range);
        internal static void HearStep(Vector3 point) => Hear(point,Footsteps.Range);
        internal static bool Nearby(Vector3 point,float radius) =>
            all.Exists(p=>p && (p.transform.position-point).sqrMagnitude<radius*radius);
        internal static void HearRadio(Vector3 point,int listener,HingedDoor cabinet) =>
            Hear(point,8,listener,cabinet);
        static void Hear(Vector3 point,float range,int listener=-1,HingedDoor cabinet=null)
        {
            foreach(var p in all)
            {
                if(!p || (p.chasing && p.lost<.15f)) continue;
                var delta=point-p.transform.position;
                if(Mathf.Abs(delta.y)>2.25f || delta.sqrMagnitude>=range*range) continue;
                float radius=range;
                if(Physics.Linecast(p.transform.position+Vector3.up*1.15f,point+Vector3.up,out var hit,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && !(hit.collider is CharacterController))
                    radius*=hit.collider.GetComponentInParent<HingedDoor>() ? .78f : .55f;
                float strength=radius-delta.magnitude;
                if(strength<=0 || strength<p.attention) continue;
                p.attention=strength*.7f;
                p.chasing=false;
                p.radioListener=cabinet?listener:-1;
                p.destination=cabinet?cabinet.transform.TransformPoint(0,.05f,.75f):point;
                p.radioEntrance=p.destination;
                p.scan=p.pause=0;
                p.investigateUntil=Time.time+7+delta.magnitude/2.1f;
            }
        }
        void OnDestroy() { all.Remove(this); if(Guard==this) Guard=null; }
        internal static string Snapshot()
        {
            var line=new System.Text.StringBuilder("N");
            foreach(var p in all)
            {
                var v=p.transform.position;
                line.Append(System.FormattableString.Invariant($"|{v.x:F2}|{v.y:F2}|{v.z:F2}|{p.transform.eulerAngles.y:F1}|{(p.chasing?1:0)}"));
            }
            return line.ToString();
        }
        internal static void ApplySnapshot(string line)
        {
            var fields=line.Split('|');
            if(fields.Length!=1+5*all.Count) return;
            for(int i=0;i<all.Count;i++)
            {
                Vector4 v=default;
                for(int j=0;j<4;j++)
                {
                    if(!float.TryParse(fields[1+5*i+j],System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,out float n) || !(Mathf.Abs(n)<1000)) return;
                    v[j]=n;
                }
                var p=all[i];
                p.chasing=fields[5+i*5]=="1";
                if((p.transform.position-new Vector3(v.x,v.y,v.z)).sqrMagnitude>.0004f) p.Stride(.067f);
                p.transform.SetPositionAndRotation(new Vector3(v.x,v.y,v.z),Quaternion.Euler(0,v.w,0));
            }
        }

        void Update()
        {
            var game=CampusGame.Instance;
            if(lamp)
            {
                var mount=transform.position+Vector3.up*1.27f;
                lamp.enabled=!Physics.Linecast(mount,lamp.transform.position,out var barrier) ||
                    (game && barrier.transform==game.Player);
            }
            if(!game || !game.Player || game.Won || game.Session.IsClient ||
                (!game.Session.Multiplayer && Cursor.lockState!=CursorLockMode.Locked)) return;
            Pursue(game,Time.deltaTime);
        }
        internal void Pursue(CampusGame game,float dt)
        {
            float best=float.PositiveInfinity;
            int id=-1;
            Vector3 player=default;
            void Observe(Vector3 feet,int who,StudentPose pose,float progress)
            {
                if(!Locate(who,pose,progress,ref feet)) return;
                float dist=(feet-transform.position).sqrMagnitude;
                if(dist>=best) return;
                best=dist; id=who; player=feet;
            }
            Observe(game.Player.position,game.Session.Self,game.Pose,game.PoseTime);
            foreach(var remote in game.Session.Students)
                if(remote) Observe(remote.Feet,remote.Id,remote.Pose,remote.Progress);
            if(id>=0) { radioListener=-1; chasing=true; lost=scan=attention=0; destination=player; }
            else if(chasing)
            {
                lost+=dt;
                if(lost>2.5f) { chasing=false; investigateUntil=Time.time+5; }
            }
            if(id>=0 && Vector3.Distance(transform.position,player)<(guard?1.58f:1.25f) &&
                (!witnessed.ContainsKey(id) || !Physics.Linecast(transform.position+Vector3.up,player+Vector3.up)))
            {
                witnessed.Remove(id);
                game.Session.Catch(id); chasing=false; investigateUntil=0; return;
            }
            Navigate(game,dt);
        }
        internal void Navigate(CampusGame game,float dt)
        {
            attention=Mathf.Max(0,attention-10*dt);
            if(waitForSwing>0) { waitForSwing-=dt; return; }
            Vector3 target;
            bool searching=Time.time<investigateUntil;
            if(chasing || searching) target=destination;
            else
            {
                target=home+axis*(direction*(guard?12:8));
                if(Vector3.Distance(transform.position,target)<.7f)
                {
                    pause+=dt;
                    if(pause>(guard?7.5f:1.3f)) { direction=-direction; pause=0; }
                    return;
                }
            }
            stairs.Choose(transform.position,target);
            if(stairs.Active)
            {
                Vector3 exit=stairs.Exit;
                target=stairs.Next(transform.position);
                if(!stairs.Active)
                {
                    if(!chasing && searching && Mathf.Abs(destination.y-exit.y)>.65f) destination=exit;
                    route.Invalidate();
                    return;
                }
                if(searching) investigateUntil=Mathf.Max(investigateUntil,Time.time+4);
            }
            Vector3 d=target-transform.position; d.y=0;
            HingedDoor door=null;
            Vector3 next=stairs.OnSteps?target:route.Next(transform.position,target,out door);
            if(pushing!=door) { pushing=door; pressure=0; }
            Vector3 step=next-transform.position; step.y=0;
            if(door)
            {
                transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(step),dt*250);
                pressure+=dt;
                if(pressure>=.32f) game.Session.PressDoor(door);
                if(searching) investigateUntil=Mathf.Max(investigateUntil,Time.time+3);
                if(pressure>=.65f && door.Holder<0)
                {
                    game.Session.PushOpen(door);
                    waitForSwing=.48f;
                    route.Invalidate();
                }
                return;
            }
            if(stairs.OnSteps)
            {
                if(step.sqrMagnitude>.0001f)
                    transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(step),dt*320);
                body.Move(Vector3.ClampMagnitude(step,dt*(chasing?3.15f:2.25f))-Vector3.up*(dt*4));
                Stride(dt);
                return;
            }
            if((!stairs.Active && d.sqrMagnitude<.25f) || step.sqrMagnitude<.001f)
            {
                if(searching && !chasing)
                {
                    if(scan==0) facing=transform.rotation;
                    scan+=dt;
                    transform.rotation=facing*Quaternion.Euler(0,72*Mathf.Sin(scan*2),0);
                    if(scan>=Mathf.PI) investigateUntil=0;
                }
                return;
            }
            scan=0;
            transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(step),dt*250);
            if(Vector3.Dot(transform.forward,step.normalized)<.35f) return;
            float speed=chasing?3.5f:searching?2.45f:1.55f;
            body.Move(Vector3.ClampMagnitude(step,speed*dt)+Vector3.down*(2*dt));
            Stride(dt);
        }
        void Stride(float step)
        {
            if(restRotations!=null)
            {
                walkPhase+=step*(chasing?11f:6.5f);
                float swing=Mathf.Sin(walkPhase)*(chasing?32f:20f);
                leftLeg.localRotation=Quaternion.AngleAxis(swing,Vector3.right)*restRotations[0];
                rightLeg.localRotation=Quaternion.AngleAxis(-swing,Vector3.right)*restRotations[1];
                if(leftArm!=raisedArm) leftArm.localRotation=Quaternion.AngleAxis(-swing*.7f,Vector3.right)*restRotations[2];
                if(rightArm!=raisedArm) rightArm.localRotation=Quaternion.AngleAxis(swing*.7f,Vector3.right)*restRotations[3];
            }
        }
    }
}
