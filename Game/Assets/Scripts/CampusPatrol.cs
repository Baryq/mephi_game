using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public sealed class CampusPatrol : MonoBehaviour
    {
        static readonly List<CampusPatrol> all = new List<CampusPatrol>();
        Vector3 home, destination;
        bool guard, chasing;
        int direction=1;
        float investigateUntil, lost, pause;
        CharacterController body;
        Light lamp;
        public static void Create(Vector3 position, bool isGuard, int index)
        {
            var go=new GameObject(isGuard?"Охранник":"Преподаватель "+index);
            go.transform.position=position+Vector3.up*.08f;
            var p=go.AddComponent<CampusPatrol>(); p.home=position; p.guard=isGuard;
            p.body=go.AddComponent<CharacterController>(); p.body.height=1.9f;
            p.body.center=Vector3.up*.95f; p.body.radius=.3f;
            p.MakeModel(isGuard); all.Add(p);
        }
        void Part(PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var g=GameObject.CreatePrimitive(type); g.transform.SetParent(transform,false);
            g.transform.localPosition=pos; g.transform.localScale=scale;
            Destroy(g.GetComponent<Collider>());
            var m=new Material(Shader.Find("Standard")); m.color=color;
            g.GetComponent<Renderer>().sharedMaterial=m;
        }
        void MakeModel(bool security)
        {
            Color coat=security?new Color(.12f,.16f,.22f):new Color(.25f,.19f,.17f);
            Color skin=new Color(.58f,.44f,.34f);
            Part(PrimitiveType.Capsule,new Vector3(0,1.08f,0),new Vector3(.53f,.52f,.36f),coat);
            Part(PrimitiveType.Sphere,new Vector3(0,1.72f,0),Vector3.one*.32f,skin);
            foreach(int s in new [] {-1,1})
            {
                Part(PrimitiveType.Capsule,new Vector3(s*.14f,.38f,0),new Vector3(.18f,.38f,.19f),coat);
                Part(PrimitiveType.Capsule,new Vector3(s*.36f,1.06f,0),new Vector3(.16f,.38f,.17f),coat);
            }
            if(guard)
            {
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
        void OnDestroy() { all.Remove(this); }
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
                game.Teleport(new Vector3(0,.2f,9)); chasing=false;
                game.Message("Патруль заметил тебя. Возврат на площадь."); return;
            }
            Vector3 target;
            if(chasing || Time.time<investigateUntil) target=destination;
            else
            {
                target=home+Vector3.right*(direction*(guard?9:8));
                if(Vector3.Distance(transform.position,target)<.7f)
                {
                    pause+=Time.deltaTime;
                    if(pause>1.3f) { direction=-direction; pause=0; }
                    return;
                }
            }
            Vector3 d=target-transform.position; d.y=0;
            if(d.sqrMagnitude<.16f) return;
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),Time.deltaTime*5);
            body.Move((transform.forward*(chasing?3.5f:1.55f)+Vector3.down*2)*Time.deltaTime);
        }
    }
}
