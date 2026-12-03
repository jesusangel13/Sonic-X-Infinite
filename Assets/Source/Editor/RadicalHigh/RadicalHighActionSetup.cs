using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using SurgeEngine.Source.Code.Core.Character.System.IK;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighActionSetup
{
 public const string Folder="Backups/RadicalHigh_20261015_before_ambush_grind";
 static RadicalHighActionSetup(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;if(File.Exists(Folder+"/rail-offset.request")){File.Delete(Folder+"/rail-offset.request");var road=Object.FindAnyObjectByType<RadicalHighRoadNetwork>().sectors.First(r=>r.name.StartsWith("S01_"));road.Sample(68,out var h);var side=Vector3.Cross(Vector3.up,h).normalized;foreach(Transform child in GameObject.Find("RadicalHigh Optional Grind").transform)child.position+=side*.3f;EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());}if(!File.Exists(Folder+"/action.request"))return;File.Delete(Folder+"/action.request");Apply();}
 static AudioClip Clip(string n)=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Scenes/Stages/radical highway/"+n+".wav");
 static void Traffic(RadicalHighTrafficAgent a)
 {
  if(!a.collisionAudio){var g=new GameObject("Collision Audio 3D");g.transform.SetParent(a.transform,false);a.collisionAudio=g.AddComponent<AudioSource>();}
  var s=a.collisionAudio;s.clip=Clip("Arcade Impact");s.spatialBlend=1;s.playOnAwake=false;s.minDistance=5;s.maxDistance=95;s.rolloffMode=AudioRolloffMode.Logarithmic;s.dopplerLevel=.2f;s.priority=100;
  if(a.police){a.maximumSpeed=72;a.acceleration=22;}
 }
 static Material NewMaterial(string file,Color color,Color emission)
 {
  var path="Assets/Source/Materials/Stages/RadicalHigh/"+file+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(m,path);}m.SetColor("_BaseColor",color);m.SetColor("_EmissiveColor",emission);m.SetFloat("_Metallic",.65f);m.SetFloat("_Smoothness",.55f);return m;
 }
 public static void Apply()
 {
  foreach(string file in Directory.GetFiles(RadicalHighExpansionBuilder.Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")))
  {var p=file.Replace('\\','/');var g=PrefabUtility.LoadPrefabContents(p);try{Traffic(g.GetComponent<RadicalHighTrafficAgent>());PrefabUtility.SaveAsPrefabAsset(g,p);}finally{PrefabUtility.UnloadPrefabContents(g);}}
  foreach(var a in Object.FindObjectsByType<RadicalHighTrafficAgent>())Traffic(a);
  string sonic="Assets/Source/Prefabs/HE1/Sonic/+ Sonic.prefab";var sonicRoot=PrefabUtility.LoadPrefabContents(sonic);try{var so=new SerializedObject(sonicRoot.GetComponentInChildren<CharacterIKController>());so.FindProperty("plantedOffset").floatValue=.12f;so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.SaveAsPrefabAsset(sonicRoot,sonic);}finally{PrefabUtility.UnloadPrefabContents(sonicRoot);}
  var music=Object.FindObjectsByType<AudioSource>().First(s=>s.clip&&AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(s.clip))=="f71a104d96e8d874daaf6454db66d80d");music.loop=true;EditorUtility.SetDirty(music);
  File.AppendAllText(Folder+"/integration.txt","Music="+music.clip.name+" loop=true length="+music.clip.length+" matchingSources="+Object.FindObjectsByType<AudioSource>().Count(s=>s.clip==music.clip)+"\n");
  var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();director.maxPolice=4;director.maxCivilians=3;
  foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet))
  {
   if(!air.engine)air.engine=air.GetComponentsInChildren<AudioSource>(true).FirstOrDefault(s=>s.clip&&s.clip.name.Contains("Helicopter"));
   if(!air.engine){var audio=new GameObject("Rotor Audio 3D");audio.transform.SetParent(air.transform,false);air.engine=audio.AddComponent<AudioSource>();air.engine.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Models/Props/helicopter_military/Helicoptero  Efecto de sonido.mp3");air.engine.playOnAwake=true;}
   foreach(var legacy in air.GetComponentsInChildren<PoliceHelicopterAI>())legacy.enabled=false;
   foreach(var legacy in air.GetComponents<RadicalHighHelicopterMotion>())legacy.enabled=false;
   File.AppendAllText(Folder+"/integration.txt","AIR "+air.name+" rotor="+air.engine.clip?.name+" mainRotor="+air.mainRotor?.name+"\n");
   if(air.engine){air.engine.spatialBlend=1;air.engine.volume=.55f;air.engine.minDistance=12;air.engine.maxDistance=130;air.engine.rolloffMode=AudioRolloffMode.Logarithmic;air.engine.dopplerLevel=.3f;air.engine.loop=true;}
   if(!air.muzzleFlash)
   {
    var template=director.impacts.GetComponentsInChildren<ParticleSystem>(true).First();air.muzzleFlash=Object.Instantiate(template,air.transform);air.muzzleFlash.name="Arcade Muzzle Flash";air.muzzleFlash.transform.localPosition=Vector3.forward*3;air.muzzleFlash.gameObject.SetActive(true);var main=air.muzzleFlash.main;main.loop=false;main.playOnAwake=false;main.startLifetime=.12f;main.startSize=.7f;main.startSpeed=1;main.maxParticles=6;main.stopAction=ParticleSystemStopAction.None;var em=air.muzzleFlash.emission;em.rateOverTime=0;em.SetBursts(new[]{new ParticleSystem.Burst(0,4)});air.muzzleFlash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
    var sound=air.muzzleFlash.GetComponent<AudioSource>();if(!sound)sound=air.muzzleFlash.gameObject.AddComponent<AudioSource>();sound.clip=Clip("Arcade Warning");sound.loop=false;sound.playOnAwake=false;sound.spatialBlend=1;sound.volume=.16f;sound.pitch=1.7f;sound.minDistance=8;sound.maxDistance=100;air.attackAudio=sound;
   }
  }
  if(!GameObject.Find("RadicalHigh Optional Grind"))CreateGrind(director);
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(director.gameObject.scene);EditorSceneManager.SaveScene(director.gameObject.scene);File.AppendAllText(Folder+"/integration.txt","Police: maximum 4, primary quota 3, secondary maximum 1. Collision audio, 2 escorts with 3D rotor/arcade flash. Original cameras and roads preserved.\n");
 }
 static void CreateGrind(RadicalHighEncounterDirector director)
 {
  var road=director.roads.sectors.First(s=>s.name.StartsWith("S01_"));road.Prepare();var origin=road.Sample(68,out var heading);var side=Vector3.Cross(Vector3.up,heading).normalized;
  var parent=new GameObject("RadicalHigh Optional Grind");var root=new GameObject("Optional Rail - Engine Grind");root.transform.SetParent(parent.transform);root.transform.SetPositionAndRotation(origin+side*4.4f,Quaternion.LookRotation(heading));
  var container=root.AddComponent<SplineContainer>();var spline=new Spline();foreach(var p in new[]{new float3(0,.9f,0),new float3(.5f,1.7f,14),new float3(.2f,1.7f,34),new float3(-1.5f,.55f,52)})spline.Add(new BezierKnot(p),TangentMode.AutoSmooth);container.Spline=spline;
  var collider=root.AddComponent<MeshCollider>();var rail=root.AddComponent<Rail>();var serial=new SerializedObject(rail);serial.FindProperty("container").objectReferenceValue=container;serial.FindProperty("radius").floatValue=.12f;serial.ApplyModifiedPropertiesWithoutUndo();root.layer=LayerMask.NameToLayer("Rail");
  var material=NewMaterial("RadicalHigh_GrindBlue",new Color(.04f,.18f,.3f),new Color(.04f,1.6f,3));var gen=root.AddComponent<RailMeshGenerator>();var gs=new SerializedObject(gen);gs.FindProperty("railWidth").floatValue=.5f;gs.FindProperty("railHeight").floatValue=.2f;gs.FindProperty("splineResolution").intValue=64;gs.FindProperty("material").objectReferenceValue=material;gs.ApplyModifiedPropertiesWithoutUndo();
  typeof(RailMeshGenerator).GetMethod("InitializeComponents",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(gen,null);typeof(RailMeshGenerator).GetMethod("GenerateRailMesh",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(gen,null);
  var mesh=Object.Instantiate(root.GetComponent<MeshFilter>().sharedMesh);mesh.name="RadicalHigh Optional Engine Rail";AssetDatabase.CreateAsset(mesh,"Assets/Source/Models/RadicalHigh_OptionalRail.asset");Object.DestroyImmediate(gen);root.GetComponent<MeshFilter>().sharedMesh=mesh;root.GetComponent<Renderer>().sharedMaterial=material;collider.sharedMesh=mesh;collider.convex=false;collider.isTrigger=false;
  // Reuse the existing ring's mesh, without its pickup/goal components.
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/Ring.prefab");var filter=prefab.GetComponentInChildren<MeshFilter>();var ring=new GameObject("Giant Ring - Optional Grind Entrance");ring.transform.SetParent(parent.transform);var mf=ring.AddComponent<MeshFilter>();var mr=ring.AddComponent<MeshRenderer>();mf.sharedMesh=filter.sharedMesh;mr.sharedMaterial=NewMaterial("RadicalHigh_GrindRingGold",new Color(1,.62f,.025f),new Color(3,1.1f,.02f));
  var b=filter.sharedMesh.bounds;Vector3 axis=b.size.x<b.size.y&&b.size.x<b.size.z?Vector3.right:b.size.y<b.size.z?Vector3.up:Vector3.forward;ring.transform.SetPositionAndRotation(road.Sample(59,out _)+side*4.4f+Vector3.up*3,Quaternion.LookRotation(heading)*Quaternion.FromToRotation(axis,Vector3.forward));float scale=4.4f/Mathf.Max(b.size.x,b.size.y,b.size.z);ring.transform.localScale=Vector3.one*scale;ring.transform.position-=ring.transform.TransformVector(b.center);
  File.AppendAllText(Folder+"/integration.txt","Optional rail: 52m over existing S01 road, entry 68m, exit 120m (80m before loop), native Rail/Spline/Grind; giant ring uses original ring mesh.\n");
 }
}

