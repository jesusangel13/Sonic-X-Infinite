using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using SurgeEngine.Source.Code.UI.Pages.Baseline;
using UnityEngine.UI;
[InitializeOnLoad] public static class InfiniteMenuAudit {
 const string Dir="Backups/SonicXInfiniteMenu_20261031";
 static InfiniteMenuAudit(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Dir+"/audit.request"))return;
 File.Delete(Dir+"/audit.request");try{
 var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(active.isDirty){File.WriteAllText(Dir+"/audit.txt","STOP: current scene has unsaved changes: "+active.path);return;}
 var original=active.path; EditorSceneManager.OpenScene("Assets/Source/Scenes/MainMenu.unity");var b=new StringBuilder();
 foreach(var p in UnityEngine.Object.FindObjectsByType<Page>(FindObjectsInactive.Include,FindObjectsSortMode.None))b.AppendLine("PAGE "+PathOf(p.transform));
 foreach(var p in UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None)){b.AppendLine("BUTTON "+PathOf(p.transform));for(int i=0;i<p.onClick.GetPersistentEventCount();i++)b.AppendLine(" -> "+p.onClick.GetPersistentTarget(i)+"."+p.onClick.GetPersistentMethodName(i));}
 foreach(var p in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include,FindObjectsSortMode.None))b.AppendLine("CANVAS "+PathOf(p.transform)+" sort="+p.sortingOrder);
 foreach(var p in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(x=>x && (x.GetType().Name.Contains("Music")||x.GetType().Name.Contains("Audio")||x.GetType().Name.Contains("PageController"))))b.AppendLine("SYSTEM "+p.GetType().FullName+" "+PathOf(p.transform)+"\n"+EditorJsonUtility.ToJson(p,true));
 File.WriteAllText(Dir+"/audit.txt",b.ToString());EditorSceneManager.OpenScene(original);
 }catch(Exception e){File.WriteAllText(Dir+"/audit.txt",e.ToString());}}
 static string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
}
