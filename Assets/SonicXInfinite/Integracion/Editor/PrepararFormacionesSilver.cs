using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class PrepararFormacionesSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";const string Request="Temp/SilverIntegrationRequests/formations.request";
 [Serializable]class Mat {public string name,baseColor;}
 [Serializable]class Prop {public string name;public Mat[] materials;public string[] errors;}
 [Serializable]class Data {public Prop[] objects;}
 static PrepararFormacionesSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request)||SceneManager.GetActiveScene().isDirty)return;try{File.Delete(Request);}catch(IOException){return;}try{Build();}catch(Exception e){File.WriteAllText(Root+"Informes/Formaciones_error.txt",e.ToString());Debug.LogException(e);}}
 static void Build(){
  var data=JsonUtility.FromJson<Data>(File.ReadAllText(Root+"Informes/Objetos_animados_materiales.json"));var report=new StringBuilder("Independent rigs; five baked mesh samples per action. Not a complete fidelity or gameplay certification.\n");
  Directory.CreateDirectory(Root+"Prefabs/Silver/Animados");
  foreach(var prop in data.objects){
   if(prop.errors.Length>0)throw new InvalidOperationException("Source texture errors: "+prop.name);
   string path=Root+"Personajes/Silver/Objetos/Animados/"+prop.name+".fbx";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
   var importer=(ModelImporter)AssetImporter.GetAtPath(path);importer.animationType=ModelImporterAnimationType.Generic;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;importer.optimizeGameObjects=false;importer.animationCompression=ModelImporterAnimationCompression.Off;
   Directory.CreateDirectory(Root+"Materiales/SilverObjetos/"+prop.name);
   foreach(var item in prop.materials){if(string.IsNullOrEmpty(item.baseColor))throw new InvalidOperationException("Missing diffuse source: "+item.name);string materialPath=Root+"Materiales/SilverObjetos/"+prop.name+"/"+item.name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(!material){material=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(material,materialPath);}material.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+item.baseColor));material.SetTextureScale("_BaseColorMap",Vector2.one);material.SetColor("_BaseColor",Color.white);EditorUtility.SetDirty(material);importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),item.name),material);}
   importer.SaveAndReimport();var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var actions=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();if(actions.Length!=1)throw new InvalidOperationException("Expected one own action: "+prop.name+" actual="+actions.Length);
   var preview=EditorSceneManager.NewPreviewScene();var clone=(GameObject)PrefabUtility.InstantiatePrefab(model,preview);var baked=new Mesh();bool finite=true;float biggest=0;
   try{for(int step=0;step<5;step++){actions[0].SampleAnimation(clone,actions[0].length*step/4);foreach(var renderer in clone.GetComponentsInChildren<SkinnedMeshRenderer>()){renderer.BakeMesh(baked);foreach(var v in baked.vertices)if(float.IsNaN(v.x)||float.IsNaN(v.y)||float.IsNaN(v.z)||float.IsInfinity(v.x)||float.IsInfinity(v.y)||float.IsInfinity(v.z))finite=false;biggest=Mathf.Max(biggest,baked.bounds.size.magnitude);}}}
   finally{UnityEngine.Object.DestroyImmediate(baked);EditorSceneManager.ClosePreviewScene(preview);}
   if(!finite)throw new InvalidOperationException("Nonfinite prop animation: "+prop.name);
   var root=new GameObject(prop.name+" formation");var visual=(GameObject)PrefabUtility.InstantiatePrefab(model);visual.transform.SetParent(root.transform,false);visual.transform.localScale*=.15f;var player=root.AddComponent<SilverAnimatedFormation>();player.animator=visual.GetComponent<Animator>();player.action=actions[0];
   PrefabUtility.SaveAsPrefabAsset(root,Root+"Prefabs/Silver/Animados/"+prop.name+".prefab");UnityEngine.Object.DestroyImmediate(root);
   report.AppendLine($"{prop.name}; clips=1; durationSeconds={actions[0].length:F4}; importedFrameRate={actions[0].frameRate}; sourceWorkFPS=25; finite={finite}; maxMeshLocalBounds={biggest:F4}; materialSlots={prop.materials.Length}; prefabScale=.15. Native frame rate not inferred.");
  }
  var active=SceneManager.GetActiveScene();if(active.path=="Assets/Source/Scenes/Stages/jefe.unity"){
   var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();if(boss){boss.meteorFormation=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Silver/Animados/Bsl_obj_meteorsmash.prefab");EditorUtility.SetDirty(boss);EditorSceneManager.MarkSceneDirty(active);EditorSceneManager.SaveScene(active);report.AppendLine("Large original formation assigned to last-hit phase. Runtime visual/collision test pending.");}}
  AssetDatabase.SaveAssets();File.WriteAllText(Root+"Informes/Formaciones_Unity.txt",report.ToString());
 }
}
