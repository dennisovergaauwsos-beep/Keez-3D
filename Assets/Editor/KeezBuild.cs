using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
public static class KeezBuild {
 public static void BuildAndroid() {
 Directory.CreateDirectory("Assets/Scenes");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var root=new GameObject("Keez"); root.AddComponent<Keez.BoardPreview>();
 EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
 PlayerSettings.productName="Keez 3D";
 PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"nl.keez3d.game");
 EditorUserBuildSettings.buildAppBundle=false;
 Directory.CreateDirectory("build/Android");
 var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Main.unity"},"build/Android/Keez3D.apk",BuildTarget.Android,BuildOptions.None);
 if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Android build failed");
 }
}