using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
[InitializeOnLoad] public static class ShadowBaseline {
 public const string Backup="Backups/SirLancelotShadow_20261020_before_import";
 static ShadowBaseline(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Backup+"/baseline.request"))return;File.Delete(Backup+"/baseline.request");
  var s=SceneManager.GetActiveScene();
  EditorSceneManager.SaveScene(s,Backup+"/ActiveScene_unsaved_snapshot.unity",true);
  File.WriteAllText(Backup+"/active-scene.txt",s.path+" dirty="+s.isDirty+" snapshotSaved=true");
  Debug.Log("SHADOW BASELINE SNAPSHOT SAVED");
 }
}
