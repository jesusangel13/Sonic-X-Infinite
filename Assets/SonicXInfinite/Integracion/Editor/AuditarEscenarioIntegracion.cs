using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class AuditarEscenarioIntegracion
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 static AuditarEscenarioIntegracion(){EditorApplication.update+=Tick;}
 static void Tick(){
  string request=Root+"Informes/auditar_escenario.request";
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(request))return;
  var scene=SceneManager.GetActiveScene();if(!scene.path.StartsWith(Root+"Scenes/"))return;
  File.Delete(request);
  var output=new StringBuilder("name;centerX;centerY;centerZ;sizeX;sizeY;sizeZ;colliders\n");
  foreach(var root in scene.GetRootGameObjects())foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true)){
   var b=renderer.bounds;output.AppendLine(FormattableString.Invariant($"{renderer.name.Replace(';','_')};{b.center.x};{b.center.y};{b.center.z};{b.size.x};{b.size.y};{b.size.z};{renderer.GetComponents<Collider>().Length}"));
  }
  File.WriteAllText(Root+"Informes/"+scene.name+"_superficies.csv",output.ToString());
  int fixedMaterials=0;
  foreach(var guid in AssetDatabase.FindAssets("t:Material",new[]{Root+"Materiales"})){
   var material=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
   if(material.HasProperty("_BaseColorMap")&&material.GetTextureScale("_BaseColorMap")==Vector2.zero){material.SetTextureScale("_BaseColorMap",Vector2.one);EditorUtility.SetDirty(material);fixedMaterials++;}
  }
  AssetDatabase.SaveAssets();File.WriteAllText(Root+"Informes/Materiales_UV_corregidos.txt",fixedMaterials.ToString());
 }
}
