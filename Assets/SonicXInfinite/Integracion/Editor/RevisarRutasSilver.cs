using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class RevisarRutasSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";
 static RevisarRutasSilver(){EditorApplication.update+=Tick;}
 static void Tick()
 {
  string request=Root+"Informes/rutas_silver.request";
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(request))return;
  var player=UnityEngine.Object.FindAnyObjectByType<AnimationStudyPlayer>();if(!player||!player.target)return;
  try{File.Delete(request);}catch(IOException){return;}
  var transforms=player.target.GetComponentsInChildren<Transform>(true).GroupBy(t=>t.name).Where(g=>g.Count()==1).ToDictionary(g=>g.Key,g=>g.First());
  var log=new StringBuilder();
  foreach(var clip in player.clips)
  {
   int matched=0,rebound=0,missing=0;
   foreach(var binding in AnimationUtility.GetCurveBindings(clip))
   {
    if(string.IsNullOrEmpty(binding.path)||player.target.transform.Find(binding.path)){matched++;continue;}
    string bone=binding.path.Split('/').Last();
    if(!transforms.TryGetValue(bone,out var transform)){missing++;continue;}
    var target=binding;target.path=AnimationUtility.CalculateTransformPath(transform,player.target.transform);
    // Audit only. Matching bone names does not prove equivalent bind/rest transforms.
    rebound++;
   }
   log.AppendLine($"{clip.name}: matched={matched} candidateNamesOnly={rebound} unresolved={missing}; NO CURVES MODIFIED; bind/rest comparison required");
  }
  AssetDatabase.SaveAssets();File.WriteAllText(Root+"Informes/Silver_Rutas_Unity.txt",log.ToString());
 }
}
