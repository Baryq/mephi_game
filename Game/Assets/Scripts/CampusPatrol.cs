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
        Quaternion[] restRotations;
        float walkPhase;
        static readonly Dictionary<string,Material> characterMaterials = new Dictionary<string,Material>();
        bool keyTaken;
        public static CampusPatrol Guard { get; private set; }
        public bool CanTakeKey(Vector3 player)
        {
            Vector3 delta=player-transform.position; delta.y=0;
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
            p.body=go.AddComponent<CharacterController>(); p.body.height=1.9f;
            p.body.center=Vector3.up*.95f; p.body.radius=.3f;
            p.MakeModel(isGuard,index); all.Add(p);
            if(isGuard) Guard=p;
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
        static Material CharacterMaterial(string name)
        {
            if(characterMaterials.TryGetValue(name,out var existing) && existing) return existing;
            Color c;
            switch(name)
            {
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
                g.transform.localPosition=new Vector3(.25f,1.45f,.32f);
                lamp=g.AddComponent<Light>(); lamp.type=LightType.Spot; lamp.range=13;
                lamp.spotAngle=48; lamp.intensity=4; lamp.shadows=LightShadows.Soft;
            }
        }
        public static void Distraction(Vector3 point)
        {
            foreach(var p in all) if(p && Vector3.Distance(p.transform.position,point)<18)
            { p.destination=point; p.investigateUntil=Time.time+7; }
        }
        public static void HearVoice(Vector3 point,float range)
        {
            foreach(var p in all)
                if(p && !p.chasing && Vector3.Distance(p.transform.position,point)<range)
                {
                    p.destination=point;
                    p.investigateUntil=Time.time+5;
                }
        }
        void OnDestroy() { all.Remove(this); if(Guard==this) Guard=null; }
        void Update()
        {
            var game=CampusGame.Instance;
            if(!game || !game.Player || game.Won || Cursor.lockState!=CursorLockMode.Locked) return;
            Vector3 player=game.Player.position;
            Vector3 eye=transform.position+Vector3.up*1.55f;
            Vector3 delta=player+Vector3.up*1.15f-eye;
            float range=guard?13:9;
            bool visible=delta.magnitude<range &&
                Vector3.Angle(transform.forward,delta)<(guard?24:48);
            if(visible && Physics.Raycast(eye,delta.normalized,out RaycastHit hit,delta.magnitude+.15f))
                visible=hit.transform==game.Player || hit.transform.IsChildOf(game.Player);
            if(visible)
            {
                chasing=true; lost=0; destination=player;
            }
            else if(chasing)
            {
                lost+=Time.deltaTime;
                if(lost>2.5f) { chasing=false; investigateUntil=Time.time+3; }
            }
            if(chasing && Vector3.Distance(transform.position,player)<1.25f)
            {
                game.Teleport(CampusWorld.MapPoint(new Vector3(0,.2f,39))); chasing=false;
                game.Message("Патруль заметил тебя. Возврат на площадь."); return;
            }
            Vector3 target;
            if(chasing || Time.time<investigateUntil) target=destination;
            else
            {
                target=home+axis*(direction*(guard?12:8));
                if(Vector3.Distance(transform.position,target)<.7f)
                {
                    pause+=Time.deltaTime;
                    if(pause>(guard?7.5f:1.3f)) { direction=-direction; pause=0; }
                    return;
                }
            }
            Vector3 d=target-transform.position; d.y=0;
            if(d.sqrMagnitude<.16f) return;
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),Time.deltaTime*5);
            body.Move((transform.forward*(chasing?3.5f:1.55f)+Vector3.down*2)*Time.deltaTime);
            if(restRotations!=null)
            {
                walkPhase+=Time.deltaTime*(chasing?11f:6.5f);
                float swing=Mathf.Sin(walkPhase)*(chasing?32f:20f);
                leftLeg.localRotation=Quaternion.AngleAxis(swing,Vector3.right)*restRotations[0];
                rightLeg.localRotation=Quaternion.AngleAxis(-swing,Vector3.right)*restRotations[1];
                leftArm.localRotation=Quaternion.AngleAxis(-swing*.7f,Vector3.right)*restRotations[2];
                rightArm.localRotation=Quaternion.AngleAxis(swing*.7f,Vector3.right)*restRotations[3];
            }
        }
    }
}
