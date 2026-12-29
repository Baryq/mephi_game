using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using LastLecture;
using UnityEditor;
using UnityEngine;

public static class RoomReport
{
    // Keep existing batch entry points on the same output path as the editor.
    public static void BuildVersion() => ProjectTools.BuildWindows();
    public static void BuildMainCampus() => ProjectTools.BuildWindows();
    public static void BuildHall() => ProjectTools.BuildWindows();
    [MenuItem("Last Lecture/Build surveyed campus")]
    public static void BuildSurvey() => ProjectTools.BuildWindows();

    [MenuItem("Last Lecture/Export room dimensions")]
    public static void Export()
    {
        var csv=new StringBuilder("Корпус;Этаж;Помещение;Тип;Ширина м;Длина м;Высота м;Площадь м2;X;Z;Поворот\n");
        var ids=new HashSet<string>();
        int count=0;
        void Row(int building,int floor,string id,float width,float length,float height,string kind,Vector3 center,float rotation)
        {
            if(!ids.Add(id) || width<=0 || length<=0 || height<=0)
                throw new InvalidOperationException("Invalid room: "+id);
            string F(float value) => value.ToString("F2",CultureInfo.InvariantCulture);
            csv.AppendLine(CampusLayout.Prefix(building)+";"+(floor+1)+";"+id+";"+kind+";"+
                F(width)+";"+F(length)+";"+F(height)+";"+F(width*length)+";"+F(center.x)+";"+F(center.z)+";"+F(rotation));
            count++;
        }
        for(int b=0;b<4;b++)
            for(int f=0;f<(b==3?2:CampusLayout.FloorCount);f++)
            {
                if(b==3)
                {
                    foreach(var room in CampusLayout.Facilities())
                        if(room.Floor==f) Row(b,f,room.Number,room.Width-.28f,room.Length-.2f,3.2f,room.Kind,room.Center,room.Rotation);
                }
                else
                {
                    foreach(var room in CampusLayout.Rooms(b,f))
                        Row(b,f,room.Number,room.ClearWidth,room.ClearDepth,room.Height,room.Kind,room.Center,room.Rotation);
                }
            }
        string directory=Path.GetFullPath(Path.Combine(Application.dataPath,"../Reports"));
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory,"room-dimensions.csv"),csv.ToString(),new UTF8Encoding(true));
        string template=File.ReadAllText(Path.Combine(Application.dataPath,"Editor/CampusPlan.txt"));
        var doors=new List<string>();
        foreach(var room in CampusLayout.Facilities())
        {
            var offsets=Array.ConvertAll(room.Entrances,x=>x.ToString("0.##",CultureInfo.InvariantCulture));
            doors.Add("'"+room.Number+"':["+string.Join(",",offsets)+"]");
        }
        template=template.Replace("/*DOORS*/","{"+string.Join(",",doors)+"}");
        File.WriteAllText(Path.Combine(directory,"Campus.html"),
            template.Replace("<!--ROOMS-->",csv.ToString().Trim().Replace("&","&amp;").Replace("<","&lt;")));
        Debug.Log("Exported "+count+" rooms to "+directory);
    }
}
