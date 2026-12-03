using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighPursuitSetup
{
 public const string Folder="Backups/RadicalHigh_20261015_before_continuous_pursuit";
 static RadicalHighPursuitSetup(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;if(File.Exists(Folder+"/wheels.request")){File.Delete(Folder+"/wheels.request");var p=RadicalHighExpansionBuilder.Prefabs+"Nissan GT-R Traffic.prefab";var root=PrefabUtility.LoadPrefabContents(p);try{var report=new System.Text.StringBuilder();Wheels(root,root.GetComponent<RadicalHighTrafficAgent>(),report);PrefabUtility.SaveAsPrefabAsset(root,p);File.AppendAllText(Folder+"/integration.txt",report.ToString());}finally{PrefabUtility.UnloadPrefabContents(root);}}if(!File.Exists(Folder+"/setup.request"))return;File.Delete(Folder+"/setup.request");Apply();}
 static void Apply()
 {
  var report=new System.Text.StringBuilder();
  foreach(string file in Directory.GetFiles(RadicalHighExpansionBuilder.Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")))
  {
   var path=file.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(path);
   try{var agent=root.GetComponent<RadicalHighTrafficAgent>();agent.maximumSpeed=64;agent.acceleration=18;Wheels(root,agent,report);PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
  }
  var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();director.maxPolice=4;director.maxCivilians=3;
  foreach(var agent in Object.FindObjectsByType<RadicalHighTrafficAgent>()){agent.enabled=true;agent.maximumSpeed=64;agent.acceleration=18;}
  var escorts=Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet).ToList();
  if(escorts.Count<2)
  {
   var root=Object.Instantiate(escorts[0].gameObject,escorts[0].transform.parent);root.name="Military Right Pursuit Escort";root.transform.position+=Vector3.right*25;escorts.Add(root.GetComponent<RadicalHighAirEncounter>());
  }
  for(int i=0;i<escorts.Count;i++){escorts[i].flank=i%2==0?-1:1;escorts[i].director=director;}
  var jet=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet);
  var city=GameObject.Find("RadicalHigh Supplied City");var targets=new List<Transform>();
  foreach(Transform tower in city.transform)
  {
   if(!tower.TryGetComponent<BoxCollider>(out var box))continue;
   var marker=new GameObject("Environmental rooftop target").transform;marker.SetParent(tower,false);var b=box.bounds;marker.position=new Vector3(b.center.x,b.max.y+2,b.center.z);targets.Add(marker);
  }
  jet.buildingTargets=targets.ToArray();
  var effectRoot=new GameObject("Pooled Distant Building Spectacle");effectRoot.transform.SetParent(director.transform,false);var effect=effectRoot.AddComponent<RadicalHighBuildingEvent>();
  var template=director.impacts.GetComponentsInChildren<ParticleSystem>(true).First();
  effect.fire=Object.Instantiate(template,effectRoot.transform);effect.fire.name="Building Fire";effect.fire.transform.localPosition=Vector3.zero;effect.fire.gameObject.SetActive(true);var fm=effect.fire.main;fm.playOnAwake=false;fm.stopAction=ParticleSystemStopAction.None;fm.startSize=6;fm.startSpeed=14;fm.startLifetime=1.2f;fm.maxParticles=80;effect.fire.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  effect.smoke=Object.Instantiate(template,effectRoot.transform);effect.smoke.name="Building Smoke";effect.smoke.transform.localPosition=Vector3.zero;effect.smoke.gameObject.SetActive(true);var sm=effect.smoke.main;sm.playOnAwake=false;sm.stopAction=ParticleSystemStopAction.None;sm.startSize=7;sm.startSpeed=5;sm.startLifetime=4;sm.startColor=new Color(.13f,.15f,.18f,.65f);sm.maxParticles=70;effect.smoke.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  effect.blast=effectRoot.AddComponent<AudioSource>();effect.blast.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Scenes/Stages/radical highway/Arcade Impact.wav");effect.blast.playOnAwake=false;effect.blast.spatialBlend=1;effect.blast.volume=.5f;effect.blast.pitch=.65f;effect.blast.minDistance=25;effect.blast.maxDistance=400;
  var light=new GameObject("Building Flash");light.transform.SetParent(effectRoot.transform,false);effect.flash=light.AddComponent<Light>();effect.flash.type=LightType.Point;effect.flash.range=45;effect.flash.intensity=0;effect.flash.color=new Color(1,.3f,.06f);effect.flash.shadows=LightShadows.None;light.AddComponent<HDAdditionalLightData>();
  effect.fallingOrb=Object.Instantiate(director.hazardPrefab.projectile,effectRoot.transform);effect.fallingOrb.localScale=Vector3.one*1.2f;
  foreach(var collider in effectRoot.GetComponentsInChildren<Collider>())Object.DestroyImmediate(collider);
  effectRoot.SetActive(false);jet.buildingEvent=effect;
  jet.trail=jet.gameObject.AddComponent<TrailRenderer>();jet.trail.time=.7f;jet.trail.startWidth=1.2f;jet.trail.endWidth=0;jet.trail.minVertexDistance=5;jet.trail.sharedMaterial=director.hazardPrefab.projectile.GetComponent<Renderer>().sharedMaterial;jet.trail.emitting=false;jet.trail.shadowCastingMode=ShadowCastingMode.Off;
  AssetDatabase.SaveAssets();var scene=director.gameObject.scene;EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.WriteAllText(Folder+"/integration.txt",report+"\nPolice limit=4 civilian limit=3 flank escorts="+escorts.Count+" building targets="+targets.Count+". No original camera, route mesh or music changes.");
 }
 static void Wheels(GameObject root,RadicalHighTrafficAgent agent,System.Text.StringBuilder report)
 {
  var spins=new List<Transform>();var newRenderers=new List<Renderer>();
  var parts=root.GetComponentsInChildren<MeshRenderer>().Where(r=>r.enabled&&!r.transform.IsChildOf(root.transform.Find("Distance LOD"))&&r.sharedMaterial&&System.Text.RegularExpressions.Regex.IsMatch(r.sharedMaterial.name,"tire|tyre|rim|wheel",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).ToArray();
  foreach(var part in parts)
  {
   var filter=part.GetComponent<MeshFilter>();if(!filter||!filter.sharedMesh.isReadable)continue;var mesh=filter.sharedMesh;var verts=mesh.vertices;var normals=mesh.normals;var uv=mesh.uv;var tris=mesh.triangles;var matrix=root.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix;
   var groups=new List<int>[4];for(int g=0;g<4;g++)groups[g]=new List<int>();
   for(int i=0;i<tris.Length;i+=3){var center=matrix.MultiplyPoint3x4((verts[tris[i]]+verts[tris[i+1]]+verts[tris[i+2]])/3);int g=(center.x>0?1:0)+(center.z>0?2:0);groups[g].Add(tris[i]);groups[g].Add(tris[i+1]);groups[g].Add(tris[i+2]);}
   for(int g=0;g<4;g++)
   {
    if(groups[g].Count==0)continue;var indices=groups[g].Distinct().ToArray();var converted=indices.Select(i=>matrix.MultiplyPoint3x4(verts[i])).ToArray();var bounds=new Bounds(converted[0],Vector3.zero);foreach(var v in converted)bounds.Encapsulate(v);
    var wheel=new GameObject("Animated wheel "+g+" "+part.name);wheel.transform.SetParent(root.transform,false);wheel.transform.localPosition=bounds.center;var copy=new Mesh{name=wheel.name,indexFormat=IndexFormat.UInt32};copy.vertices=converted.Select(v=>v-bounds.center).ToArray();if(uv.Length==verts.Length)copy.uv=indices.Select(i=>uv[i]).ToArray();var map=indices.Select((v,i)=>(v,i)).ToDictionary(p=>p.v,p=>p.i);copy.triangles=groups[g].Select(i=>map[i]).ToArray();copy.RecalculateNormals();copy.RecalculateBounds();
    string path="Assets/Source/Models/Props/"+root.name.Replace(' ','_')+"_Wheel_"+spins.Count+".asset";AssetDatabase.CreateAsset(copy,path);wheel.AddComponent<MeshFilter>().sharedMesh=copy;var renderer=wheel.AddComponent<MeshRenderer>();renderer.sharedMaterial=part.sharedMaterial;newRenderers.Add(renderer);spins.Add(wheel.transform);
   }
   part.enabled=false;
  }
  agent.wheels=spins.ToArray();var lod=root.GetComponent<LODGroup>();var levels=lod.GetLODs();levels[0].renderers=levels[0].renderers.Where(r=>!parts.Contains(r)).Concat(newRenderers).ToArray();lod.SetLODs(levels);lod.RecalculateBounds();report.AppendLine(root.name+" animated wheel parts="+spins.Count);
 }
}
