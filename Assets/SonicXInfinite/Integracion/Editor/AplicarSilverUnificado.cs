using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class AplicarSilverUnificado
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 static AplicarSilverUnificado(){EditorApplication.update+=Tick;}
 static void Tick()
 {
  string request=Root+"Informes/silver_unificado.request";
  if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(request))return;
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  if(scene.path!=Root+"Scenes/Animaciones_Demostracion.unity"||scene.isDirty)return;
  try{File.Delete(request);}catch(IOException){return;}
  try
  {
   var player=UnityEngine.Object.FindAnyObjectByType<AnimationStudyPlayer>();
   string path=Root+"Personajes/Silver/Modelo/Silver_Unificado.fbx";
   var importer=(ModelImporter)AssetImporter.GetAtPath(path);
   if(importer&&(importer.avatarSetup!=ModelImporterAvatarSetup.CreateFromThisModel||importer.animationCompression!=ModelImporterAnimationCompression.Off))
   {importer.animationType=ModelImporterAnimationType.Generic;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;importer.animationCompression=ModelImporterAnimationCompression.Off;importer.optimizeGameObjects=false;importer.SaveAndReimport();}
   var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
   var clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).OrderBy(c=>c.name).ToArray();
   if(!player||!model||clips.Length!=44)throw new InvalidOperationException("Expected demo, model and exactly 44 unified clips. Found clips="+clips.Length);
   var obj=(GameObject)PrefabUtility.InstantiatePrefab(model,scene);
   var animator=obj.GetComponent<Animator>()??obj.AddComponent<Animator>();animator.applyRootMotion=false;
   if(player.target)UnityEngine.Object.DestroyImmediate(player.target.gameObject);
   player.target=animator;player.clips=clips;
   int textured=0;Directory.CreateDirectory(Root+"Materiales/Silver");
   var textures=Directory.GetFiles(Root+"Personajes/Silver/Texturas","*.png");
   foreach(var renderer in obj.GetComponentsInChildren<Renderer>())
   {
    var slots=renderer.sharedMaterials;
    for(int i=0;i<slots.Length;i++)
    {
     string name=slots[i]?slots[i].name:"SilverMaterial"+i;string safe=string.Concat(name.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c));string materialPath=Root+"Materiales/Silver/"+safe+".mat";
     var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(!material){material=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(material,materialPath);}
     string family=new[]{"body","cell","cloth","eye","fur","mouth"}.FirstOrDefault(n=>name.IndexOf(n,StringComparison.OrdinalIgnoreCase)>=0);
     // Verified against image nodes in the source Blender materials.
     if(name.IndexOf("mouth",StringComparison.OrdinalIgnoreCase)>=0||name.IndexOf("nose",StringComparison.OrdinalIgnoreCase)>=0)family="body";
     if(name.IndexOf("shoe",StringComparison.OrdinalIgnoreCase)>=0||name.IndexOf("ring",StringComparison.OrdinalIgnoreCase)>=0)family="cloth";
     if(name.IndexOf("light",StringComparison.OrdinalIgnoreCase)>=0)family="light";
     string texturePath=family==null?null:textures.FirstOrDefault(p=>Path.GetFileName(p).IndexOf("_"+family,StringComparison.OrdinalIgnoreCase)>=0);
     if(texturePath!=null){material.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath.Replace('\\','/')));textured++;}
     material.SetTextureScale("_BaseColorMap",Vector2.one);material.SetTextureOffset("_BaseColorMap",Vector2.zero);
     material.SetColor("_BaseColor",Color.white);material.SetFloat("_Smoothness",.35f);EditorUtility.SetDirty(material);slots[i]=material;
    }
    renderer.sharedMaterials=slots;
   }
   var bounds=new Bounds(obj.transform.position,Vector3.zero);foreach(var r in obj.GetComponentsInChildren<Renderer>())bounds.Encapsulate(r.bounds);
   var camera=UnityEngine.Object.FindAnyObjectByType<Camera>();float distance=Mathf.Max(.1f,bounds.size.magnitude*.8f);camera.transform.position=bounds.center+new Vector3(0,bounds.size.y*.12f,distance);camera.transform.LookAt(bounds.center);
   foreach(var light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.type==LightType.Directional){light.transform.rotation=Quaternion.Euler(25,155,0);light.intensity=10000;}
   string profilePath=Root+"Materiales/Silver/StudyExposure.asset";
   var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
   if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,profilePath);}
   if(!profile.TryGet<Exposure>(out var exposure)){exposure=profile.Add<Exposure>(true);AssetDatabase.AddObjectToAsset(exposure,profile);}
   exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(12);EditorUtility.SetDirty(exposure);EditorUtility.SetDirty(profile);
   if(!profile.TryGet<Bloom>(out var bloom)){bloom=profile.Add<Bloom>(true);AssetDatabase.AddObjectToAsset(bloom,profile);}bloom.intensity.Override(0);EditorUtility.SetDirty(bloom);
   var volume=UnityEngine.Object.FindAnyObjectByType<Volume>();if(!volume)volume=new GameObject("Study exposure").AddComponent<Volume>();volume.isGlobal=true;volume.sharedProfile=profile;
   EditorUtility.SetDirty(player);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   File.WriteAllText(Root+"Informes/Silver_unificado_Unity.txt",$"Unified source: clips={clips.Length}; renderers={obj.GetComponentsInChildren<Renderer>().Length}; textured material slots={textured}. Previous remapped clips no longer assigned. Full playback validation pending.");
  }
  catch(Exception e){File.WriteAllText(Root+"Informes/Silver_unificado_Error.txt",e.ToString());Debug.LogException(e);}
 }
}
