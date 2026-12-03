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
[InitializeOnLoad]
public static class RadicalHighProReview
{
 static RadicalHighProReview(){EditorApplication.delayCall+=Run;}
 static void Run(){var folder=RadicalHighProAudit.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 if(File.Exists(folder+"/review.request")){File.Delete(folder+"/review.request");var b=new StringBuilder();var scene=SceneManager.GetActiveScene();foreach(var camera in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(c=>c.gameObject.scene==scene))b.AppendLine("CAMERA "+camera.name+" "+EditorJsonUtility.ToJson(camera)+" TRANSFORM "+EditorJsonUtility.ToJson(camera.transform));
 foreach(var root in scene.GetRootGameObjects()){var rs=root.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.enabled).ToArray();b.AppendLine("RENDER ROOT "+root.name+" renderers="+rs.Length+" materialSlots="+rs.Sum(r=>r.sharedMaterials.Length));}
 File.WriteAllText(folder+"/scene-after.txt",b.ToString());b.Clear();int missing=0;foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Source/Prefabs/UI"})){var path=AssetDatabase.GUIDToAssetPath(guid);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);foreach(var t in prefab.GetComponentsInChildren<TMP_Text>(true)){var glyphs=t.text.Where(c=>"áéíóúÁÉÍÓÚñÑüÜ¿¡".Contains(c)).Distinct();foreach(var c in glyphs)if(!t.font||!t.font.HasCharacter(c,true,true)){missing++;b.AppendLine("MISSING "+path+" "+c);} }}b.AppendLine("Spanish missing glyphs="+missing);File.WriteAllText(folder+"/ui-glyphs.txt",b.ToString());AssetDatabase.SaveAssets();}
 if(File.Exists(folder+"/menu.request")){File.Delete(folder+"/menu.request");EditorSceneManager.OpenScene("Assets/Source/Scenes/MainMenu.unity");}
 if(File.Exists(folder+"/layout.request")){File.Delete(folder+"/layout.request");var menu=SceneManager.GetActiveScene();foreach(var t in menu.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TMP_Text>(true))){t.enableAutoSizing=true;t.fontSizeMax=t.fontSize;t.fontSizeMin=Mathf.Min(t.fontSize,18);if(t.text=="Selecciona un nivel")t.text="ELIGE UN\nNIVEL";if(t.name.Contains("StageName")||t.text.Contains("Windmill Isle"))t.enableWordWrapping=false;EditorUtility.SetDirty(t);}EditorSceneManager.SaveScene(menu);}
 if(File.Exists(folder+"/return.request")){File.Delete(folder+"/return.request");EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/radicalHigh.unity");}
 }
}
