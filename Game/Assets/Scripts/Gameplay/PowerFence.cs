using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        internal static Transform Gate;
        internal static GameObject Padlock;
        internal static Vector3 GatePoint => CampusLayout.PowerYard+new Vector3(0,0,-3.86f);
        internal static bool InsideFence(Vector3 feet)
        {
            Vector3 p=feet-CampusLayout.PowerYard;
            return Mathf.Abs(p.x)<3.42f && p.z> -3.86f && p.z<.2f && Mathf.Abs(p.y)<.8f;
        }
        static void BuildFence()
        {
            foreach(float x in new[]{-3.44f,-1.04f,1.04f,3.44f})
                Box("Стойка ограды",V(x,1.12f,-3.86f),V(.106f,2.38f,.13f),bronze);
            foreach(int s in new[]{-1,0,1})
            {
                bool sliding=s==0;
                float width=sliding?1.98f:2.34f;
                var panel=new GameObject(sliding?"Калитка":"Сетка");
                panel.transform.position=GatePoint+V(s*2.24f,1.12f,sliding?-.11f:0);
                panel.transform.SetParent(root,true);
                var box=panel.AddComponent<BoxCollider>(); box.size=V(width,2.24f,.08f);
                if(sliding)
                {
                    Gate=panel.transform;
                    var action=panel.AddComponent<WorldAction>(); action.Kind="gate";
                }
                var cube=panel.AddComponent<MeshFilter>();
                var source=GameObject.CreatePrimitive(PrimitiveType.Cube);
                source.SetActive(false);
                var mesh=source.GetComponent<MeshFilter>().sharedMesh;
                Object.Destroy(source);
                var parts=new List<CombineInstance>();
                void Bar(Vector3 pos,Vector3 size,float angle=0)
                {
                    parts.Add(new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS(pos,Quaternion.Euler(0,0,angle),size)});
                }
                foreach(int side in Both)
                {
                    Bar(V(side*(width/2-.024f),0,0),V(.048f,2.24f,.053f));
                    Bar(V(0,side*1.09f,0),V(width,.06f,.057f));
                    for(float k=-2.2f;k<2.3f;k+=.135f)
                    {
                        float lo=Mathf.Max(-width/2,-1.09f-k),hi=Mathf.Min(width/2,1.09f-k);
                        if(hi<=lo) continue;
                        float x=(hi+lo)/2;
                        Bar(V(x,side*(x+k),0),V((hi-lo)*1.4142f,.011f,.011f),45*side);
                    }
                }
                var grid=new Mesh(); grid.CombineMeshes(parts.ToArray());
                cube.sharedMesh=grid;
                panel.AddComponent<MeshRenderer>().sharedMaterial=silver;
                if(!sliding) continue;
                Padlock=new GameObject("Замок"); Padlock.transform.SetParent(Gate,false);
                void LockPart(Vector3 p,Vector3 size,Material mat,float angle=0)
                {
                    var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
                    g.GetComponent<Collider>().enabled=false;
                    g.transform.SetParent(Padlock.transform,false); g.transform.localPosition=p;
                    g.transform.localRotation=Quaternion.Euler(0,0,angle);
                    g.transform.localScale=size; g.GetComponent<Renderer>().sharedMaterial=mat;
                }
                LockPart(V(.91f,.02f,-.062f),V(.43f,.12f,.064f),bronze);
                foreach(int side in Both) LockPart(V(.81f+.074f*side,.025f,-.139f),V(.037f,.21f,.04f),silver);
                LockPart(V(.81f,.13f,-.139f),V(.184f,.04f,.04f),silver);
                LockPart(V(.81f,-.132f,-.14f),V(.26f,.198f,.11f),gold);
                LockPart(V(.81f,-.13f,-.2f),V(.038f,.072f,.016f),slate);
                LockPart(V(0,.27f,-.053f),V(.32f,.32f,.025f),gold,45);
                LockPart(V(0,.3f,-.072f),V(.041f,.135f,.015f),slate);
                LockPart(V(0,.178f,-.072f),V(.042f,.042f,.015f),slate);
            }
        }
    }

    public sealed partial class LocalSession
    {
        internal const float CutTime=4;
        internal int Cutting=-1;
        internal float CutSeconds;
        internal bool Unlocked;
        float slide;
        bool confirmed;
        string GateState => $"Y|{Cutting}|{Mathf.RoundToInt(CutSeconds*1000)}|{(Unlocked?1:0)}";
        bool CanCut(int who)
        {
            var actor=Participant(who);
            return actor && gear.TryGetValue(CampusGame.Cutters,out var tool) && tool.holder==who &&
                Vector3.Distance(actor.position,CampusWorld.GatePoint)<2.15f;
        }
        internal void Cut(string verb)
        {
            if(IsClient) upstream.Send("y|"+verb);
            else CutRequest(Self,verb);
        }
        void CutRequest(int id,string verb)
        {
            if(verb=="start" && !Unlocked && Cutting<0 && CanCut(id))
            { Cutting=id; CutSeconds=0; confirmed=false; }
            if(Cutting==id)
            {
                if(verb=="stop") { Cutting=-1; CutSeconds=0; }
                if(verb=="finish") confirmed=true;
            }
            if(host) Broadcast(GateState,null);
        }
        void ReadGate(Peer peer,string line)
        {
            if(host) { if(line.StartsWith("y|")) CutRequest(peer.Id,line.Substring(2)); return; }
            var f=line.Split('|');
            if(f.Length!=4 || f[0]!="Y" || !int.TryParse(f[1],out int id) || !int.TryParse(f[2],out int ms)) return;
            Cutting=id; CutSeconds=ms*.001f; Unlocked=f[3]=="1";
        }
        internal void TickGate(float dt)
        {
            if(Cutting>=0)
            {
                CutSeconds+=dt;
                if(!IsClient)
                {
                    if(!CanCut(Cutting) || CutSeconds>CutTime+3) CutRequest(Cutting,"stop");
                    else if(confirmed && CutSeconds>=CutTime)
                    {
                        Unlocked=true;
                        CutRequest(Cutting,"stop");
                        CampusPatrol.Distraction(CampusWorld.GatePoint);
                    }
                }
            }
            if(!CampusWorld.Gate) return;
            if(CampusWorld.Padlock.activeSelf==Unlocked) CampusWorld.Padlock.SetActive(!Unlocked);
            float next=Mathf.MoveTowards(slide,Unlocked?1:0,dt*1.2f);
            if(slide==next) return;
            slide=next;
            CampusWorld.Gate.position=CampusWorld.GatePoint+new Vector3(-2.16f*Mathf.SmoothStep(0,1,slide),1.12f,-.11f);
        }
    }

    public sealed partial class CampusGame
    {
        internal const string Cutters="Кусачки";
        bool cutting,finishing;
        internal string GatePrompt => session.Unlocked?"Проход открыт":session.Cutting>=0?"Замок срезают":
            Equipped==Cutters?"Зажать E · Срезать замок":"Нужны кусачки со старта";
        void EndCut()
        {
            if(!cutting) return;
            cutting=false;
            if(!session.Unlocked && !finishing) session.Cut("stop");
            else if(session.Unlocked) Message("Замок срезан. Проход открыт");
            held.MoveCutters(0);
        }
        void GateInput()
        {
            bool aim=focus && focus.Kind=="gate" && !session.Unlocked;
            if(!aim || Equipped!=Cutters || !Input.GetKey(KeyCode.E) || !controller.isGrounded ||
                Vector3.Distance(Player.position,CampusWorld.GatePoint)>=2.15f)
            {
                EndCut();
                if(aim && Equipped==Cutters) actionHint="Подойди к калитке и удерживай E";
                return;
            }
            if(!cutting && session.Cutting<0)
            {
                cutting=true; finishing=false; session.Cut("start");
            }
            if(!cutting || session.Cutting!=session.Self) return;
            float t=Mathf.Clamp01(session.CutSeconds/LocalSession.CutTime);
            held.MoveCutters(t);
            actionHint="Срезаешь замок    /    "+(LocalSession.CutTime*(1-t)).ToString("0.0")+" с";
            if(t>=1 && !finishing) { finishing=true; session.Cut("finish"); }
        }
    }
}
