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
    public static void BuildVersion()
        => BuildAt("Builds/LayoutUpdate");

    public static void BuildMainCampus()
        => BuildAt("Builds/MainCampus");

    public static void BuildHall()
        => BuildAt("Builds/HallUpdate");

    static void BuildAt(string directory)
    {
        Export();
        Directory.CreateDirectory(directory);
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new [] { "Assets/Scenes/Campus.unity" },
            locationPathName=directory+"/LastLecture.exe",
            target=BuildTarget.StandaloneWindows64, options=BuildOptions.None
        });
        if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("Windows build failed: "+result.summary.result);
    }

    [MenuItem("Last Lecture/Export room dimensions")]
    public static void Export()
    {
        var csv=new StringBuilder("Корпус;Этаж;Помещение;Тип;Ширина м;Длина м;Высота м;Площадь м2\n");
        var ids=new HashSet<string>();
        int count=0;
        void Row(int building,int floor,string id,float width,float length,float height,string kind)
        {
            if(!ids.Add(id) || width<=0 || length<=0 || height<=0)
                throw new InvalidOperationException("Invalid room: "+id);
            string F(float value) => value.ToString("F2",CultureInfo.InvariantCulture);
            csv.AppendLine(CampusLayout.Prefix(building)+";"+(floor+1)+";"+id+";"+kind+";"+
                F(width)+";"+F(length)+";"+F(height)+";"+F(width*length));
            count++;
        }
        for(int b=0;b<4;b++)
            for(int f=0;f<(b==3?2:CampusLayout.FloorCount);f++)
            {
                if(b==3)
                {
                    foreach(var room in CampusLayout.Facilities())
                        if(room.Floor==f) Row(b,f,room.Number,room.Width-.14f,room.Length-.2f,3.2f,room.Kind);
                }
                else
                {
                    var rooms=CampusLayout.Rooms(b,f);
                    int toilet=CampusLayout.ToiletIndex(rooms,b);
                    for(int i=0;i<rooms.Count;i++)
                        Row(b,f,rooms[i].Number,rooms[i].ClearWidth,rooms[i].ClearDepth,rooms[i].Height,
                            i==toilet?"restroom":"classroom");
                }
            }
        string directory=Path.GetFullPath(Path.Combine(Application.dataPath,"../Reports"));
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory,"room-dimensions.csv"),csv.ToString(),new UTF8Encoding(true));
        Debug.Log("Exported "+count+" rooms to "+directory);
    }
}
