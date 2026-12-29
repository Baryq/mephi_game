using System;
using System.Globalization;
using UnityEngine;

namespace LastLecture
{
    // One world object, including during carry. Only the host changes grips or commits placement.
    internal sealed class LadderCarry
    {
        const string Item="Стремянка";
        enum Mode { Ground, Waiting, Pair, Solo, Installed }
        readonly CampusGame game;
        readonly LocalSession session;
        readonly GameObject pickup;
        readonly Transform carried;
        Mode mode;
        int first=-1, second=-1;
        Vector3 ground;
        public bool Installed => mode==Mode.Installed;
        public bool Carrying => mode==Mode.Pair && HasGrip(session.Self);
        public bool Waiting => mode==Mode.Waiting && first==session.Self;
        bool HasGrip(int id) => id==first || id==second;
        public string Prompt => !session.Multiplayer ? "Подобрать стремянку" :
            mode!=Mode.Waiting ? "Взяться · нужны двое" : Waiting ? "Отпустить стремянку" : "Помочь напарнику";
        public string Snapshot => FormattableString.Invariant($"L|{(int)mode}|{first}|{second}|{ground.x:F2}|{ground.y:F2}|{ground.z:F2}");

        public LadderCarry(CampusGame owner,LocalSession local)
        {
            game=owner; session=local; pickup=CampusWorld.LadderPickup;
            ground=pickup.transform.position;
            carried=new GameObject("Вдвоём").transform;
            carried.SetParent(pickup.transform.parent,false);
            var model=PropModels.Create("installedLadder",carried).transform;
            model.localScale=new Vector3(.84f,.62f,.85f);
            model.localPosition=Vector3.down*1.116f;
            carried.gameObject.SetActive(false);
        }

        public void Receive(string[] a)
        {
            if(a.Length!=7 || !int.TryParse(a[1],out int state) || !int.TryParse(a[2],out int left) ||
                !int.TryParse(a[3],out int right)) return;
            Vector3 p=default;
            for(int i=0;i<3;i++)
            {
                if(!float.TryParse(a[i+4],NumberStyles.Float,CultureInfo.InvariantCulture,out float v) || !(Mathf.Abs(v)<1000)) return;
                p[i]=v;
            }
            ground=p;
            Apply((Mode)state,left,right);
        }

        void Apply(Mode next,int a=-1,int b=-1)
        {
            bool had=Carrying || mode==Mode.Solo || Waiting;
            mode=next; first=a; second=b;
            if(mode!=Mode.Solo)
            {
                int i=Array.IndexOf(game.Slots,Item);
                if(i>=0)
                {
                    game.Slots[i]=null;
                    if(game.Selected==i) game.Selected=-1;
                }
            }
            pickup.transform.position=ground;
            pickup.SetActive(mode==Mode.Ground || mode==Mode.Waiting);
            carried.gameObject.SetActive(mode==Mode.Pair);
            if(Installed && !CampusWorld.InstalledLadder) CampusWorld.PlaceLadder(CampusWorld.LadderPosition);
            if(CampusWorld.InstalledLadder) CampusWorld.InstalledLadder.SetActive(Installed);
            if(Installed && had) game.Message("Лестница установлена. Пробел — подняться");
            else if(Waiting) game.Message("Нужны двое. Напарник должен нажать E у лестницы");
            else if(Carrying) game.Message("Несите лестницу к окну за корпусом Б");
            else if(had && mode==Mode.Ground) game.Message("Стремянка осталась на земле");
            if(!session.IsClient) session.SyncLadder();
        }

        public bool InPlace(Vector3 feet)
        {
            return feet.z<-.25f && Mathf.Abs(feet.y-CampusWorld.LadderPosition.y)<.45f && Vector3.Distance(feet,CampusWorld.LadderPosition)<2.65f;
        }
        public void Request(int id,string action)
        {
            var player=session.Participant(id);
            if(!player || Installed) return;
            if(action=="place")
            {
                if(!HasGrip(id) || !InPlace(player.position)) return;
                if(mode==Mode.Solo && !session.Multiplayer && game.Equipped==Item) Apply(Mode.Installed);
                else if(mode==Mode.Pair && BothInPlace()) Apply(Mode.Installed);
                return;
            }
            if(action=="drop" && HasGrip(id)) { Drop(); return; }
            if(action!="take" || Vector3.Distance(player.position,ground)>3.6f) return;
            var hand=player.position+Vector3.up;
            if(Physics.Linecast(hand,ground+Vector3.up*.85f,out var obstruction) &&
                obstruction.transform!=pickup.transform && obstruction.transform!=game.Player) return;
            if(mode==Mode.Ground)
            {
                if(session.Multiplayer) Apply(Mode.Waiting,id);
                else if(game.TakeTool(Item)) Apply(Mode.Solo,id);
            }
            else if(mode==Mode.Waiting)
            {
                if(first==id) Drop();
                else if(session.Participant(first) && Vector3.Distance(session.Participant(first).position,player.position)<=3.5f)
                    Apply(Mode.Pair,first,id);
            }
        }

        public bool BothInPlace()
        {
            var a=session.Participant(first); var b=session.Participant(second);
            return a && b && InPlace(a.position) && InPlace(b.position);
        }
        public void OnJoin() { if(mode==Mode.Solo) Drop(); }
        public void OnLeave(int id)
        {
            if(HasGrip(id) || (mode==Mode.Waiting && !session.Multiplayer)) Drop();
        }
        public void Stop()
        {
            if(mode==Mode.Pair || mode==Mode.Waiting) Drop();
        }
        void Drop()
        {
            if(mode!=Mode.Waiting)
            {
                var a=session.Participant(first);
                if(a)
                {
                    // Set it down beside the carrier, without trapping them inside the pickup.
                    for(int i=0;i<9;i++)
                    {
                        Vector3 candidate=a.position+(i==8?Vector3.zero:Quaternion.Euler(0,45*i,0)*a.forward);
                        if(!Physics.Raycast(candidate+Vector3.up*.35f,Vector3.down,out var hit,2f)) continue;
                        if(i<8 && (Physics.Linecast(a.position+Vector3.up,hit.point+Vector3.up) ||
                            Physics.CheckBox(hit.point+Vector3.up*.88f,new Vector3(.43f,.78f,.26f)))) continue;
                        ground=hit.point+Vector3.up*.04f;
                        break;
                    }
                }
            }
            Apply(Mode.Ground);
        }
        public Vector3 Limit(Vector3 move)
        {
            if(!Carrying) return move;
            var other=session.Participant(first==session.Self?second:first);
            if(!other) return Vector3.zero;
            Vector3 away=game.Player.position-other.position; away.y=0;
            if(away.sqrMagnitude>2.65f*2.65f && Vector3.Dot(move,away)>0) move=Vector3.ProjectOnPlane(move,away);
            return move;
        }
        public void Tick()
        {
            if(mode!=Mode.Waiting && mode!=Mode.Pair) return;
            var a=session.Participant(first);
            if(mode==Mode.Waiting)
            {
                if(!session.IsClient && (!a || Vector3.Distance(a.position,ground)>3.7f)) Drop();
                return;
            }
            var b=session.Participant(second);
            if(!a || !b) return;
            Vector3 axis=b.position-a.position;
            if(!session.IsClient && (axis.sqrMagnitude>16 || Mathf.Abs(axis.y)>1.55f ||
                (Physics.Linecast(a.position+Vector3.up,b.position+Vector3.up,out var hit) && hit.transform!=game.Player)))
            { Drop(); return; }
            if(axis.sqrMagnitude<.04f) axis=a.right;
            Vector3 center=(a.position+b.position)*.5f+Vector3.up*(.95f+.025f*Mathf.Sin(Time.time*6));
            carried.SetPositionAndRotation(center,Quaternion.LookRotation(Vector3.up,axis.normalized));
        }
    }
}
