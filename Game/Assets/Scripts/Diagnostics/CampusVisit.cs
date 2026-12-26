using UnityEngine;

namespace LastLecture
{
    // --visit is a local walkthrough. The regular launch keeps the story mechanics.
    public sealed class CampusVisit : MonoBehaviour
    {
        CampusGame game;
        bool legend=true;
        int wing,level;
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
            if(Input.GetKeyDown(KeyCode.F1)) legend=!legend;
            bool jump=false;
            for(int i=0;i<4;i++)
                if(Input.GetKeyDown((KeyCode)((int)KeyCode.F2+i))) { wing=i; level=0; jump=true; }
            if(Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.PageDown))
            {
                var p=game.Player.position;
                wing=Mathf.Abs(p.x)>=88?(p.x<0?1:2):p.z<17?3:0;
                level=Mathf.Clamp(Mathf.RoundToInt(p.y/CampusLayout.StoreyHeight)
                    +(Input.GetKeyDown(KeyCode.PageUp)?1:-1),0,wing==3?1:3);
                jump=true;
            }
            if(jump)
            {
                float y=level*CampusLayout.StoreyHeight+.1f;
                Vector3 p=wing==0?new Vector3(0,y+(level==0?.44f:0),78.1f):
                    wing==3?new Vector3(44,y,6):new Vector3(wing==1?-99:99,y,69);
                game.Teleport(p);
            }
        }

        void OnGUI()
        {
            if(!legend || !game || !game.Playing) return;
            var p=game.Player.position;
            int floor=Mathf.Clamp(1+Mathf.RoundToInt(p.y/CampusLayout.StoreyHeight),1,4);
            var style=new GUIStyle(GUI.skin.box) {fontSize=14,alignment=TextAnchor.MiddleCenter};
            style.normal.textColor=new Color(.91f,.93f,.96f);
            GUI.Box(new Rect(Screen.width/2f-275,88,550,48),
                "ОСМОТР     /     этаж "+floor+"      X "+p.x.ToString("F1")+"     Z "+p.z.ToString("F1")+
                "\nF2   Г      F3   А      F4   Б      F5   50       PgUp / PgDn   этаж       F1   скрыть",style);
        }
    }
}
