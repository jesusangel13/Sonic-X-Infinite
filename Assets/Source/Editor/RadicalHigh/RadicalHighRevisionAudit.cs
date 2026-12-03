using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Object=UnityEngine.Object;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
[InitializeOnLoad] public static class RadicalHighRevisionAudit {
 public const string Folder="Backups/RadicalHigh_20261020_before_results_routes_vfx";
 static RadicalHighRevisionAudit(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/inspect.request"))return;File.Delete(Folder+"/inspect.request");try{
 var b=new StringBuilder();var scene=SceneManager.GetActiveScene();EditorSceneManager.SaveScene(scene,Folder+"/scene-current.unity",true);
 foreach(var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None)) b.AppendLine("CAMERA "+c.GetInstanceID()+" "+EditorJsonUtility.ToJson(c)+" "+EditorJsonUtility.ToJson(c.transform));File.WriteAllText(Folder+"/cameras-before.txt",b.ToString()); b.Clear();
 foreach(var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None)) b.AppendLine("AUDIO "+Path(a.transform)+" clip="+AssetDatabase.GetAssetPath(a.clip)+" vol="+a.volume+" range="+a.minDistance+"/"+a.maxDistance+" spatial="+a.spatialBlend+" active="+a.gameObject.activeInHierarchy+" loop="+a.loop+" mixer="+a.outputAudioMixerGroup);
 foreach(var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))b.AppendLine("TEXT "+Path(t.transform)+"="+t.text+" size="+t.rectTransform.sizeDelta+" pos="+t.transform.position);
 foreach(var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(l.name.Contains("Farola")||Path(l.transform).Contains("Lamp"))b.AppendLine("LIGHT "+Path(l.transform)+" "+l.type+" power="+l.intensity+" range="+l.range+" active="+l.gameObject.activeInHierarchy+" pos="+l.transform.position);
 File.WriteAllText(Folder+"/scene-audit.txt",b.ToString());b.Clear();
 var prefab=PrefabUtility.LoadPrefabContents("Assets/Source/Prefabs/HE1/GoalRing/GoalRingScreen.prefab");try{foreach(var t in prefab.GetComponentsInChildren<RectTransform>(true)){var txt=t.GetComponent<TMP_Text>();b.AppendLine(Path(t)+" size="+t.sizeDelta+" anchor="+t.anchorMin+"/"+t.anchorMax+" at="+t.anchoredPosition+" text="+(txt?txt.text:"")+" components="+string.Join(",",t.GetComponents<Component>().Select(c=>c.GetType().Name)));}File.WriteAllText(Folder+"/results-audit.txt",b.ToString());}finally{PrefabUtility.UnloadPrefabContents(prefab);} Debug.Log("REVISION AUDIT COMPLETE");}catch(Exception e){File.WriteAllText(Folder+"/audit-error.txt",e.ToString());}}
 static string Path(Transform t)=>t.parent?Path(t.parent)+"/"+t.name:t.name;
}
