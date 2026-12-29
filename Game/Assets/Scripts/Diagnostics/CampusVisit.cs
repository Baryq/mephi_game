using UnityEngine;

namespace LastLecture
{
    // --visit is a local walkthrough. The regular launch keeps the story mechanics.
    public sealed class CampusVisit : MonoBehaviour
    {
        CampusGame game;
        bool legend=true;
        int wing,level;
        // The last benches are nearly a storey above the door, still on floor 1.
        static int VisitLevel(Vector3 p) =>
            Mathf.Abs(Mathf.Abs(p.x)-40)<9 && p.z>CampusLayout.SpurCenter-9 && p.z<CampusLayout.SpurBack
                ? 0 : Mathf.RoundToInt(p.y/CampusLayout.StoreyHeight);
        void Start()
        {
            game=GetComponent<CampusGame>();
            foreach(var npc in FindObjectsByType<CampusPatrol>(FindObjectsSortMode.None))
                npc.gameObject.SetActive(false);
            game.Visiting=true;
            game.RestorePower();
            game.GetComponent<RadiationEffects>().enabled=false;
        }

        void Update()
        {
            if(!game.Playing) return;
            if(Input.GetKeyDown(KeyCode.F9)) game.FastVisit=!game.FastVisit;
            if(Input.GetKeyDown(KeyCode.F1)) legend=!legend;
            if(Input.GetKeyDown(KeyCode.F6) || Input.GetKeyDown(KeyCode.F7))
            {
                string number=Input.GetKeyDown(KeyCode.F6)?"А-100":"Б-100";
                var hall=CampusLayout.Rooms(0,0).Find(r=>r.Number==number);
                bool approach=Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                game.Teleport(hall.Center+new Vector3(0,.1f,approach?23f:-5.95f));
                return;
            }
            bool jump=false;
            for(int i=0;i<4;i++)
                if(Input.GetKeyDown((KeyCode)((int)KeyCode.F2+i))) { wing=i; level=0; jump=true; }
            if(Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.PageDown))
            {
                var p=game.Player.position;
                wing=Mathf.Abs(p.x)>=88?(p.x>0?1:2):p.z<17?3:0;
                level=Mathf.Clamp(VisitLevel(p)
                    +(Input.GetKeyDown(KeyCode.PageUp)?1:-1),0,wing==3?1:3);
                jump=true;
            }
            if(jump)
            {
                if(wing==1 || wing==2 || (wing==3 && Input.GetKeyDown(KeyCode.F5))) level=Mathf.Max(1,level);
                float y=level*CampusLayout.StoreyHeight+.1f;
                Vector3 p=wing==0?new Vector3(0,y,level==0?73.1f:CampusLayout.MainAxis):
                    wing==3?CampusLayout.Fifty(game.Player.position.x<0 && !Input.GetKeyDown(KeyCode.F5)?-48:48,y,level==0?3:5):new Vector3(wing==1?99:-99,y,69);
                game.Teleport(p);
            }
        }

        void OnGUI()
        {
            if(!legend || !game || !game.Playing) return;
            var p=game.Player.position;
            int floor=Mathf.Clamp(1+VisitLevel(p),1,4);
            var style=new GUIStyle(GUI.skin.box) {fontSize=14,alignment=TextAnchor.MiddleCenter};
            style.normal.textColor=new Color(.91f,.93f,.96f);
            GUI.Box(new Rect(Screen.width/2f-350,Screen.height-168,700,64),
                "ОСМОТР     /     этаж "+floor+"      X "+p.x.ToString("F1")+"     Z "+p.z.ToString("F1")+
                "\nF2   Г      F3   А      F4   Б      F5   50      PgUp / PgDn   этаж      F1   скрыть"+
                "\nF6   А-100      F7   Б-100      Shift + F6 / F7   начало перехода    F9   скорость "+(game.FastVisit?"×2,5":"×1"),style);
        }
    }
}
