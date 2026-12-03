using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighDynamicFinalize
{
 static RadicalHighDynamicFinalize(){EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var folder=RadicalHighDynamicSetup.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"/finalize.request"))return;File.Delete(folder+"/finalize.request");var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();
  var barriers=Object.FindObjectsByType<RadicalHighDestructionSequence>().Where(s=>s.kind==RadicalHighDestructionSequence.DestructionKind.Barricade).OrderBy(s=>s.transform.position.x).ToArray();int count=0;
  for(int i=0;i<barriers.Length;i++)
  {
   if(i%3==0)continue;var old=barriers[i].gameObject;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(RadicalHighExpansionBuilder.Prefabs+"Construction Barrier "+(i%3)+".prefab");var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab);g.transform.SetParent(old.transform.parent);g.transform.SetPositionAndRotation(old.transform.position,old.transform.rotation);g.GetComponent<RadicalHighDestructible>().SetImpactPool(director.impacts);PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(g.GetComponent<RadicalHighDestructible>());Object.DestroyImmediate(old);count++;
  }
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(director.gameObject.scene);EditorSceneManager.SaveScene(director.gameObject.scene);File.AppendAllText(folder+"/integration.txt","Barrier variants distributed: 3 shapes, six instances changed to the other two supplied variants.\n");
 }
}
