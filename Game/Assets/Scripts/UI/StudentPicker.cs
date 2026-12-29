using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        static readonly string[] Outfits = {
            "Синий пиджак", "Чёрное поло", "Жилет в клетку", "Кепка и полосы", "Белый костюм"
        };
        void DrawPicker(float x,float y)
        {
            int id=StudentLook.Selected;
            ui.Fill(x-18,y-12,490,610,Fade(Ink,.89f));
            ui.Text("ПЕРСОНАЖ",x,y,300,32,17,Gold,ui.Mono);
            ui.Text("0"+(id+1)+"   /   05",x+300,y,154,32,17,Safe,ui.Mono,TextAnchor.MiddleRight);
            DrawStudentModel(ui.Area(x,y+40,454,402));
            ui.Frame(x,y+40,454,402,Fade(Gold,.19f));
            ui.Text(Outfits[id],x,y+442,270,53,23,Ivory,ui.Bold);
            if(ui.Button(zoom>.5f?"В ПОЛНЫЙ РОСТ":"ЛИЦО",x+295,y+451,159,35))
            {
                zoom=zoom>.5f?0:1;
                pan=0;
            }
            ui.Text("ЛКМ   Вращение",x+12,y+46,180,28,14,Gold,ui.Mono);
            ui.Text("Колесо   Масштаб",x+268,y+46,174,28,14,Gold,ui.Mono,TextAnchor.MiddleRight);
            for(int i=0;i<Outfits.Length;i++)
            {
                float left=x+i*93;
                var area=ui.Area(left,y+501,82,82);
                bool hot=area.Contains(Event.current.mousePosition);
                GUI.color=i==id || hot?Color.white:Fade(Color.white,.68f);
                GUI.DrawTextureWithTexCoords(area,StudentLook.Atlas,StudentLook.Tile(i));
                GUI.color=Color.white;
                if(i==id || hot) ui.Frame(left,y+501,82,82,i==id?Ivory:Gold);
                if(i==id) ui.Fill(left,y+583,82,4,SignalRed);
                if(GUI.Button(area,GUIContent.none,GUIStyle.none)) StudentLook.Select(i);
            }
        }
    }
}
