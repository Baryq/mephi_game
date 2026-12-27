using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class ProjectTools
{
    const string ScenePath = "Assets/Scenes/Campus.unity";

    [MenuItem("Last Lecture/Prepare campus scene")]
    public static void Prepare()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new [] {new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("Campus scene prepared. Press Play to generate the campus.");
    }

    [MenuItem("Last Lecture/Build Windows")]
    public static void BuildWindows() => BuildAt("Builds/Windows");
    public static void BuildHallReview() => BuildAt("Builds/Windows_Hall");
    static void BuildAt(string output)
    {
        if(!File.Exists(ScenePath)) Prepare();
        RoomReport.Export();
        Directory.CreateDirectory(output);
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new [] {ScenePath}, locationPathName=output+"/LastLecture.exe",
            target=BuildTarget.StandaloneWindows64, options=BuildOptions.None
        });
        if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Windows build failed: "+result.summary.result);
        File.Copy("Reports/Campus.html",output+"/Campus.html",true);
        File.WriteAllText(output+"/Visit.cmd","@echo off\r\nstart \"\" \"%~dp0LastLecture.exe\" --visit\r\n");
        File.WriteAllText(output+"/RollCall.cmd","@echo off\r\nstart \"\" \"%~dp0LastLecture.exe\" --roll-call\r\n");
        if(File.Exists("README_RU.md")) File.Copy("README_RU.md",output+"/README_RU.txt",true);
    }
}
