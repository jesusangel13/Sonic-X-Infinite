using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class CorregirRaizSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";const string Request="Temp/SilverIntegrationRequests/root_motion.request";
 static CorregirRaizSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request))return;try{File.Delete(Request);}catch(IOException){return;}try{
  string path=Root+"Personajes/Silver/Modelo/Silver_Unificado.fbx";var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var reference=model.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Reference");string motionPath=AnimationUtility.CalculateTransformPath(reference,model.transform);var importer=(ModelImporter)AssetImporter.GetAtPath(path);importer.motionNodeName=motionPath;importer.SaveAndReimport();
  File.WriteAllText(Root+"Informes/Silver_raiz_Unity.txt","Generic root-motion source="+motionPath+"; animator applyRootMotion remains false. Original Blender source unchanged. Playback verification pending.");
 }catch(Exception e){File.WriteAllText(Root+"Informes/Silver_raiz_error.txt",e.ToString());Debug.LogException(e);}}
}
