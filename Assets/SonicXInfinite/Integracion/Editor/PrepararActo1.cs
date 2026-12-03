using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class PrepararActo1
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 static PrepararActo1(){EditorApplication.update+=Tick;}
 static void Tick()
 {
  string request=Root+"Informes/preparar_acto1.request";
  if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(request))return;
  if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)return;
  try{File.Delete(request);}catch(IOException){return;}
  try{Build();}catch(Exception e){File.WriteAllText(Root+"Informes/Acto1_Error.txt",e.ToString());Debug.LogException(e);}
 }
 [Serializable] class MaterialInfo { public string name,baseColor,normal; }
 [Serializable] class ExportInfo { public MaterialInfo[] materials;public bool instance_count_equal; }
 [MenuItem("Surge Engine/Integración/Preparar Radical Highway Acto 1")]
 public static void Build()
 {
  if(EditorApplication.isPlayingOrWillChangePlaymode||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Save current scene and exit Play Mode first.");
  string destination=Root+"Scenes/RadicalHighway_Act1_Sonic.unity";
  if(File.Exists(destination))throw new InvalidOperationException("Work scene already exists; inspect it instead of overwriting.");
  var report=JsonUtility.FromJson<ExportInfo>(File.ReadAllText(Root+"Informes/RadicalHighway_exportacion.json"));
  if(!report.instance_count_equal)throw new InvalidOperationException("Instance transport verification failed.");
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Escenarios/RadicalHighwayAct1/RadicalHighwayAct1_Evaluado.fbx");
  if(!prefab)throw new InvalidOperationException("FBX import pending.");
  var scene=EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/jefe.unity");
  // Save as an independent scene before modifying any object.
  if(!EditorSceneManager.SaveScene(scene,destination))throw new IOException("Cannot create independent scene.");
  var geometry=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name.IndexOf("geometry",StringComparison.OrdinalIgnoreCase)>=0);
  if(!geometry)throw new InvalidOperationException("Existing geometry container missing.");
  foreach(var child in geometry.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
  var world=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);world.name="Shadow Generations w06a10 — Sonic adaptation";world.transform.SetParent(geometry,false);
  var materials=new Dictionary<string,Material>();
  Directory.CreateDirectory(Root+"Materiales/RadicalHighwayAct1");
  foreach(var item in report.materials)
  {
   string safe=string.Concat(item.name.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c));
   string path=Root+"Materiales/RadicalHighwayAct1/"+safe+".mat";
   var material=AssetDatabase.LoadAssetAtPath<Material>(path);
   if(!material){material=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(material,path);}
   if(!string.IsNullOrEmpty(item.baseColor)){var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+item.baseColor);material.SetTexture("_BaseColorMap",tex);}
   material.SetTextureScale("_BaseColorMap",Vector2.one);material.SetTextureOffset("_BaseColorMap",Vector2.zero);
   material.SetColor("_BaseColor",Color.white);material.SetFloat("_Smoothness",.35f);EditorUtility.SetDirty(material);materials[item.name]=material;
  }
  int renderers=0;
  foreach(var renderer in world.GetComponentsInChildren<MeshRenderer>(true))
  {
   var slots=renderer.sharedMaterials;for(int i=0;i<slots.Length;i++)if(slots[i]&&materials.TryGetValue(slots[i].name,out var material))slots[i]=material;
   renderer.sharedMaterials=slots;renderers++;
  }
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  File.WriteAllText(Root+"Informes/Acto1_Unity.txt",$"CONFIGURADO: independent scene {destination}; renderers={renderers}; materials={materials.Count}. Original jefe unchanged. PENDIENTE: surface classification, LOD/break states, colliders, spawn, checkpoints, rails, goal, Sonic traversal and Play Mode validation. This is not yet a playable adaptation.");
 }
}
