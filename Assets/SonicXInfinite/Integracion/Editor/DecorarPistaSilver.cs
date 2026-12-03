using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class DecorarPistaSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";const string Request="Temp/SilverIntegrationRequests/decorate.request";
 [Serializable]class Placement{public string id;public float x,y,z,qx,qy,qz,qw;}
 [Serializable]class Data{public Placement[] placements;}
 static DecorarPistaSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request)||SceneManager.GetActiveScene().isDirty)return;string mode;try{mode=File.ReadAllText(Request);File.Delete(Request);}catch(IOException){return;}try{if(mode.Trim()=="start")BuildStart();else Build(mode.Trim()=="extend");}catch(Exception e){File.WriteAllText(Root+"Informes/DecoracionSilver_error.txt",e.ToString());Debug.LogException(e);}}
 static Vector3 Map(Vector3 p,int mapping){if((mapping&4)!=0)p=new Vector3(p.z,p.y,p.x);if((mapping&1)!=0)p.x=-p.x;if((mapping&2)!=0)p.z=-p.z;return p;}
 static bool Road(Vector3 p,out RaycastHit hit){
  var hits=Physics.RaycastAll(p+Vector3.up*15,Vector3.down,40,~0,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance);
  foreach(var h in hits){string name=h.collider.name.ToLowerInvariant();var mesh=h.collider as MeshCollider;if(mesh&&mesh.sharedMesh)name+=" "+mesh.sharedMesh.name.ToLowerInvariant();
   if(h.normal.y<.8f||Mathf.Abs(h.point.y-p.y)>8||name.Contains("lava")||name.Contains("billboard")||name.Contains("build"))continue;
   if(!name.Contains("road")&&!name.Contains("bridge")&&!name.Contains("freeway")&&!name.Contains("collision"))continue;
   hit=h;return true;}
  hit=default;return false;
 }
 static void Build(bool extend=false){
  var scene=SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/jefe.unity")throw new InvalidOperationException("Open jefe before decorating.");
  var existing=scene.GetRootGameObjects().FirstOrDefault(o=>o.name=="Silver Track Dressing");if(existing&&!extend)throw new InvalidOperationException("Existing dressing preserved; do not duplicate.");
  var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();if(!boss||boss.debrisPrefabs.Length==0)throw new InvalidOperationException("Original vehicle prefabs missing.");
  var spawn=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).First(t=>t.name=="SpawnPoint");
  var data=JsonUtility.FromJson<Data>(File.ReadAllText(Root+"Informes/bsl_vehicle_points.json"));Physics.SyncTransforms();int best=0,bestCount=-1;var scores=new List<string>();
  for(int mapping=0;mapping<8;mapping++){int count=data.placements.Count(p=>Road(Map(new Vector3(p.x,p.y,p.z),mapping),out _));scores.Add(mapping+":"+count);if(count>bestCount){bestCount=count;best=mapping;}}
  if(bestCount<20)throw new InvalidOperationException("Too few source placements match real road; scores="+string.Join(",",scores));
  var root=existing?existing:new GameObject("Silver Track Dressing");if(!existing){SceneManager.MoveGameObjectToScene(root,scene);root.AddComponent<SilverTrackVisibility>();}var accepted=existing?root.transform.Cast<Transform>().Select(t=>t.position).ToList():new List<Vector3>();var names=root.transform.Cast<Transform>().Select(t=>t.name).ToHashSet();var log=new List<string>{"Original bsl throw-down object placements adapted as stationary road dressing. Not an exact original scene reconstruction.","Coordinate mapping candidates="+string.Join(",",scores)+"; chosen="+best};int rejected=0;
  foreach(var p in data.placements){
   if(names.Contains("bsl vehicle "+p.id))continue;
   var point=Map(new Vector3(p.x,p.y,p.z),best);if(accepted.Any(a=>(a-point).sqrMagnitude<144)||(spawn.position-point).sqrMagnitude<625||!Road(point,out var road)){rejected++;continue;}
   var rotation=new Quaternion(p.qx,p.qy,p.qz,p.qw);var direction=Vector3.ProjectOnPlane(Map(rotation*Vector3.forward,best),road.normal);if(direction.sqrMagnitude<.1f)direction=Vector3.ProjectOnPlane(Vector3.right,road.normal);
   var wrapper=new GameObject("bsl vehicle "+p.id);wrapper.transform.SetParent(root.transform);wrapper.transform.SetPositionAndRotation(road.point,Quaternion.LookRotation(direction.normalized,road.normal));
   var prefab=boss.debrisPrefabs[accepted.Count%boss.debrisPrefabs.Length];var visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);visual.transform.SetParent(wrapper.transform,false);
   var renderers=visual.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
   if(bounds.size.y>Mathf.Max(bounds.size.x,bounds.size.z))visual.transform.localRotation=Quaternion.Euler(90,0,0)*visual.transform.localRotation;
   bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);wrapper.transform.position+=Vector3.up*(road.point.y-bounds.min.y+.035f);
   bool fits=true;foreach(var corner in new[]{new Vector3(bounds.min.x,road.point.y,bounds.min.z),new Vector3(bounds.min.x,road.point.y,bounds.max.z),new Vector3(bounds.max.x,road.point.y,bounds.min.z),new Vector3(bounds.max.x,road.point.y,bounds.max.z)})if(!Road(corner,out var contact)||Mathf.Abs(contact.point.y-road.point.y)>1){fits=false;break;}
   if(!fits){UnityEngine.Object.DestroyImmediate(wrapper);rejected++;continue;}
   var localBounds=new Bounds();bool first=true;foreach(var mesh in visual.GetComponentsInChildren<MeshFilter>()){var b=mesh.sharedMesh.bounds;for(int i=0;i<8;i++){var v=b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));v=wrapper.transform.InverseTransformPoint(mesh.transform.TransformPoint(v));if(first){localBounds=new Bounds(v,Vector3.zero);first=false;}else localBounds.Encapsulate(v);}}
   wrapper.layer=LayerMask.NameToLayer("Collision");var collider=wrapper.AddComponent<BoxCollider>();collider.center=localBounds.center;collider.size=localBounds.size*.92f;
   foreach(var material in renderers.SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct()){material.enableInstancing=true;EditorUtility.SetDirty(material);}
   accepted.Add(point);log.Add("CONFIGURED "+p.id+" at "+wrapper.transform.position+"; road="+road.collider.name);if(accepted.Count>=120)break;
  }
  log.Add("Vehicles="+accepted.Count+"; rejected="+rejected+"; spacing>=12m; spawn clearance>=25m; footprints ray-tested; visibility distance=200m. Manual visual route validation pending.");
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Root+"Informes/"+(extend?"DecoracionSilver_extension.txt":"DecoracionSilver.txt"),log);
 }
 static void BuildStart(){
  var scene=SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/jefe.unity")throw new InvalidOperationException("Open jefe first.");var root=scene.GetRootGameObjects().Single(g=>g.name=="Silver Track Dressing");
  if(root.transform.Cast<Transform>().Any(t=>t.name.StartsWith("Start vehicle")))return;
  var spawn=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).First(t=>t.name=="SpawnPoint");var forward=Mathf.Abs(spawn.forward.x)>Mathf.Abs(spawn.forward.z)?Vector3.right*Mathf.Sign(spawn.forward.x):Vector3.forward*Mathf.Sign(spawn.forward.z);var right=Vector3.Cross(Vector3.up,forward);var templates=root.transform.Cast<Transform>().Take(5).ToArray();int count=0;
  for(int i=0;i<5;i++){
   var p=spawn.position+forward*(45+i*40)+right*(i%2==0?3.8f:-3.8f);if(!Road(p,out var road))continue;
   var car=UnityEngine.Object.Instantiate(templates[i%templates.Length].gameObject,root.transform);car.name="Start vehicle "+(i+1);car.transform.SetPositionAndRotation(road.point,Quaternion.LookRotation(forward,road.normal));var renderers=car.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);car.transform.position+=Vector3.up*(road.point.y-bounds.min.y+.035f);
   bool fits=true;foreach(var corner in new[]{new Vector3(bounds.min.x,road.point.y,bounds.min.z),new Vector3(bounds.min.x,road.point.y,bounds.max.z),new Vector3(bounds.max.x,road.point.y,bounds.min.z),new Vector3(bounds.max.x,road.point.y,bounds.max.z)})if(!Road(corner,out var hit)||Mathf.Abs(hit.point.y-road.point.y)>1){fits=false;break;}
   if(!fits){UnityEngine.Object.DestroyImmediate(car);continue;}count++;
  }
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.AppendAllText(Root+"Informes/DecoracionSilver.txt","\nOpening road staging vehicles="+count+". Additional reference-inspired edge placement; source placements retained. Total="+root.transform.childCount+"\n");
 }
}
