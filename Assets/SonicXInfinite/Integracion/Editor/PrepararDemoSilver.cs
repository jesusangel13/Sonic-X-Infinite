using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class PrepararDemoSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 static PrepararDemoSilver(){EditorApplication.update+=Tick;}
 static void Tick()
 {
  var request=Root+"Informes/demo_silver.request";
  if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(request)||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)return;
  try{File.Delete(request);}catch(IOException){return;}
  try{Build();}catch(Exception e){File.WriteAllText(Root+"Informes/DemoSilver_Error.txt",e.ToString());Debug.LogException(e);}
 }
 static void Build()
 {
  string destination=Root+"Scenes/Animaciones_Demostracion.unity";
  if(File.Exists(destination))throw new InvalidOperationException("Existing demonstration will not be overwritten.");
  var source=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Personajes/Silver/Modelo/Silver_Model_Rig_PRUEBA.fbx");
  if(!source)throw new InvalidOperationException("Silver import pending.");
  Directory.CreateDirectory(Root+"Personajes/Silver/Clips");
  var clips=new List<AnimationClip>();var log=new List<string>();
  foreach(var file in Directory.GetFiles(Root+"Personajes/Silver/Animaciones","*.fbx").OrderBy(p=>p))
  {
   var imported=AssetDatabase.LoadAllAssetsAtPath(file.Replace('\\','/')).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
   if(imported.Length!=1){log.Add("PENDIENTE "+file+" clips="+imported.Length);continue;}
   string path=Root+"Personajes/Silver/Clips/"+Path.GetFileNameWithoutExtension(file)+".anim";
   var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
   if(!clip){clip=UnityEngine.Object.Instantiate(imported[0]);clip.name=imported[0].name;AssetDatabase.CreateAsset(clip,path);}
   clips.Add(clip);log.Add("IMPORTADO sin prueba completa: "+clip.name+" seconds="+clip.length+" fps="+clip.frameRate);
  }
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var silver=(GameObject)PrefabUtility.InstantiatePrefab(source,scene);
  var animator=silver.GetComponent<Animator>();if(!animator)animator=silver.AddComponent<Animator>();
  var player=new GameObject("Silver — 44 acciones por revisar").AddComponent<AnimationStudyPlayer>();player.target=animator;player.clips=clips.ToArray();
  var renderers=silver.GetComponentsInChildren<Renderer>();var bounds=new Bounds(silver.transform.position,Vector3.zero);foreach(var r in renderers)bounds.Encapsulate(r.bounds);
  var camera=new GameObject("Study camera").AddComponent<Camera>();camera.backgroundColor=new Color(.08f,.09f,.12f);camera.clearFlags=CameraClearFlags.SolidColor;float distance=Mathf.Max(3,bounds.size.magnitude*1.3f);camera.transform.position=bounds.center+new Vector3(0,bounds.size.y*.15f,-distance);camera.transform.LookAt(bounds.center);camera.farClipPlane=Mathf.Max(1000,distance*4);
  var light=new GameObject("Study light").AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(35,-25,0);light.intensity=3;
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,destination);File.WriteAllLines(Root+"Informes/Silver_Clips_Unity.txt",log);
 }
}
