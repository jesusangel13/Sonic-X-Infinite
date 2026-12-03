using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;

[InitializeOnLoad]
public static class ConfigurarBatallaJefe
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 const string ScenePath="Assets/Source/Scenes/Stages/jefe.unity";
 [Serializable] class MaterialInfo{public string name,baseColor;}
 [Serializable] class ExportInfo{public MaterialInfo[] materials;}
 static ConfigurarBatallaJefe(){EditorApplication.update+=Tick;}
 static void Tick(){string request="Temp/SilverIntegrationRequests/configurar_jefe.request";if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(request))return;
  if(SceneManager.GetActiveScene().isDirty)return;File.Delete(request);try{Build();}catch(Exception e){File.WriteAllText(Root+"Informes/Jefe_configuracion_error.txt",e.ToString());Debug.LogException(e);}}
 static void Build(){
  var silver=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Personajes/Silver/Modelo/Silver_Unificado.fbx");
  var debris=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Personajes/Silver/Objetos/Silver_Objetos_Rigidos.fbx");
  if(!silver||!debris)throw new InvalidOperationException("Silver and original rigid props must finish importing.");
  var scene=EditorSceneManager.OpenScene(ScenePath);
  var previous=scene.GetRootGameObjects().FirstOrDefault(o=>o.name=="Silver Battle");
  if(previous){var existing=previous.GetComponent<SilverChaseBattle>();if(!existing)throw new InvalidOperationException("Unknown existing encounter root.");existing.energyMaterial=EnergyMaterial();ConfigureGoal(existing,scene);EditorUtility.SetDirty(existing);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();return;}
  var all=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>(true)).ToArray();
  var spawn=all.FirstOrDefault(t=>t.name=="SpawnPoint");if(!spawn)throw new InvalidOperationException("Original SpawnPoint missing.");
  var report=new List<string>{"Scene: "+scene.path,"Spawn unchanged: "+spawn.position};
  var root=new GameObject("Silver Battle");SceneManager.MoveGameObjectToScene(root,scene);root.transform.position=spawn.position+spawn.forward*22+Vector3.up*4;
  var model=(GameObject)PrefabUtility.InstantiatePrefab(silver,scene);model.transform.SetParent(root.transform,false);
  var demo=AssetDatabase.LoadAssetAtPath<SceneAsset>(Root+"Scenes/Animaciones_Demostracion.unity");
  // Reuse the repaired material assets, keeping source model and materials unchanged.
  foreach(var renderer in model.GetComponentsInChildren<Renderer>()){
   var slots=renderer.sharedMaterials;for(int i=0;i<slots.Length;i++){var path=Root+"Materiales/Silver/"+slots[i].name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material)slots[i]=material;}renderer.sharedMaterials=slots;
  }
  var boss=root.AddComponent<SilverChaseBattle>();boss.body=model.GetComponent<Animator>();boss.actions=AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(silver)).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
  boss.energyMaterial=EnergyMaterial();
  var enemy=root.AddComponent<SphereCollider>();enemy.isTrigger=true;enemy.radius=1;enemy.center=Vector3.up;root.layer=LayerMask.NameToLayer("Enemy");
  var homing=new GameObject("Silver Homing Target");homing.transform.SetParent(root.transform,false);homing.transform.localPosition=Vector3.up;homing.layer=LayerMask.NameToLayer("Homing");homing.AddComponent<HomingTarget>().SetDistanceThreshold(1.2f);var homingCollider=homing.AddComponent<SphereCollider>();homingCollider.radius=.8f;homingCollider.isTrigger=true;
  Directory.CreateDirectory(Root+"Prefabs/Silver");Directory.CreateDirectory(Root+"Materiales/SilverObjetos");
  var map=new Dictionary<string,Material>();var export=JsonUtility.FromJson<ExportInfo>(File.ReadAllText(Root+"Informes/Silver_objetos_exportacion.json"));
  foreach(var entry in export.materials){
   var matPath=Root+"Materiales/SilverObjetos/"+entry.name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);if(!mat){mat=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(mat,matPath);}if(!string.IsNullOrEmpty(entry.baseColor))mat.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+entry.baseColor));mat.SetTextureScale("_BaseColorMap",Vector2.one);mat.SetColor("_BaseColor",Color.white);EditorUtility.SetDirty(mat);map[entry.name]=mat;
  }
  var prefabs=new List<GameObject>();
  foreach(var filter in debris.GetComponentsInChildren<MeshFilter>()){
   if(!filter.sharedMesh||filter.sharedMesh.vertexCount<500)continue;
   var bounds=filter.sharedMesh.bounds;var size=Vector3.Scale(bounds.size,filter.transform.lossyScale);float biggest=Mathf.Max(Mathf.Abs(size.x),Mathf.Abs(size.y),Mathf.Abs(size.z));if(biggest<1||biggest>15)continue;
   var obj=new GameObject(filter.name);obj.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterials=filter.GetComponent<MeshRenderer>().sharedMaterials.Select(m=>map.TryGetValue(m.name,out var mapped)?mapped:m).ToArray();
   obj.transform.localScale=filter.transform.lossyScale*Mathf.Min(1,4.5f/biggest);obj.transform.rotation=filter.transform.rotation;prefabs.Add(PrefabUtility.SaveAsPrefabAsset(obj,Root+"Prefabs/Silver/"+filter.name+".prefab"));UnityEngine.Object.DestroyImmediate(obj);
  }
  if(prefabs.Count==0)throw new InvalidOperationException("No suitable original props; inspect dimensions.");boss.debrisPrefabs=prefabs.ToArray();
  ConfigureGoal(boss,scene);
  int lava=0;foreach(var renderer in all.Select(t=>t.GetComponent<Renderer>()).Where(r=>r)){
   bool isLava=renderer.name.IndexOf("lava",StringComparison.OrdinalIgnoreCase)>=0||renderer.sharedMaterials.Any(m=>m&&m.name.IndexOf("lava",StringComparison.OrdinalIgnoreCase)>=0);
   if(isLava&&!renderer.GetComponent<LavaSurfaceMotion>()){renderer.gameObject.AddComponent<LavaSurfaceMotion>();lava++;}
  }
  report.Add("Silver clips="+boss.actions.Length+"; rigid original props="+prefabs.Count+"; lava renderers animated="+lava);
  report.Add("Original Sonic/HUD/rings/boost/music/camera/spawn components not edited. Encounter and lava require Play Mode testing. Not an exact recreation of the reference.");
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Root+"Informes/Jefe_configuracion.txt",report);
 }
 static Material EnergyMaterial(){Directory.CreateDirectory(Root+"Materiales/SilverObjetos");var path=Root+"Materiales/SilverObjetos/Telekinesis.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(!material){material=new Material(Shader.Find("HDRP/Unlit"));AssetDatabase.CreateAsset(material,path);}material.SetColor("_UnlitColor",new Color(.05f,1,.6f));material.SetColor("_EmissiveColor",new Color(.05f,2,1));EditorUtility.SetDirty(material);return material;}
 static void ConfigureGoal(SilverChaseBattle boss,Scene scene){if(boss.victoryGoal)return;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/GoalRing/GoalRing.prefab");if(!prefab)throw new InvalidOperationException("Original goal prefab missing.");var goal=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);goal.name="Silver Victory Goal";goal.transform.SetParent(boss.transform,false);goal.SetActive(false);boss.victoryGoal=goal;}
}

