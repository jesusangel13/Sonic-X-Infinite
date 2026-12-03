using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
[InitializeOnLoad] public static class ConfigurarPersecucionSilver {
 const string R="Assets/SonicXInfinite/Integracion/Informes/",Q="Temp/SilverIntegrationRequests/chase_build.request";
 class Edge {public Vector3 a,b;public int count;}
 static ConfigurarPersecucionSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(!File.Exists(Q)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)return;try{File.Delete(Q);Build();}catch(Exception e){File.WriteAllText(R+"Persecucion_error.txt",e.ToString());Debug.LogException(e);}}
 static string Key(Vector3 p)=>$"{Mathf.RoundToInt(p.x*20)},{Mathf.RoundToInt(p.y*20)},{Mathf.RoundToInt(p.z*20)}";
 static void Build(){var scene=SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/jefe.unity")throw new Exception("Only jefe.");var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var run=boss.GetComponent<SilverChaseRun>();if(!run)run=boss.gameObject.AddComponent<SilverChaseRun>();run.battle=boss;boss.chaseRun=run;
  var dressing=scene.GetRootGameObjects().First(g=>g.name=="Silver Track Dressing");int cars=0;foreach(Transform car in dressing.transform){if(!car.GetComponent<SilverBoostBreakable>())car.gameObject.AddComponent<SilverBoostBreakable>();car.gameObject.layer=LayerMask.NameToLayer("Breakable");cars++;}
  var roads=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshCollider>(true)).Where(c=>c.sharedMesh&&(c.name+" "+c.sharedMesh.name).ToLowerInvariant().Contains("road")).ToHashSet();var edges=new Dictionary<string,Edge>();var triangles=new HashSet<string>();
  foreach(var road in roads){var mesh=road.sharedMesh;var verts=mesh.vertices;var indices=mesh.triangles;for(int i=0;i<indices.Length;i+=3){var a=road.transform.TransformPoint(verts[indices[i]]);var b=road.transform.TransformPoint(verts[indices[i+1]]);var c=road.transform.TransformPoint(verts[indices[i+2]]);var normal=Vector3.Cross(b-a,c-a).normalized;if(normal.y<.55f)continue;var ids=new[]{Key(a),Key(b),Key(c)};Array.Sort(ids,StringComparer.Ordinal);if(!triangles.Add(string.Join("|",ids)))continue;Add(a,b);Add(b,c);Add(c,a);}}
  void Add(Vector3 a,Vector3 b){var ka=Key(a);var kb=Key(b);var key=string.CompareOrdinal(ka,kb)<0?ka+"|"+kb:kb+"|"+ka;if(edges.TryGetValue(key,out var edge))edge.count++;else edges[key]=new Edge{a=a,b=b,count=1};}
  bool RoadAt(Vector3 p){return Physics.RaycastAll(p+Vector3.up*3,Vector3.down,6,~0,QueryTriggerInteraction.Ignore).Any(h=>roads.Contains(h.collider as MeshCollider)&&Mathf.Abs(h.point.y-p.y)<1.5f&&h.normal.y>.55f);}
  var group=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Silver Invisible Road Boundaries");if(!group)group=new GameObject("Silver Invisible Road Boundaries");else foreach(Transform child in group.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);Physics.SyncTransforms();int walls=0,rejected=0;
  foreach(var edge in edges.Values){if(edge.count!=1)continue;var direction=edge.b-edge.a;float length=direction.magnitude;if(length<.15f){rejected++;continue;}var midpoint=(edge.a+edge.b)*.5f;var side=Vector3.Cross(Vector3.up,direction).normalized;if(side.sqrMagnitude<.1f)continue;bool left=RoadAt(midpoint+side*.9f),right=RoadAt(midpoint-side*.9f);if(left==right){rejected++;continue;}var outside=left?-side:side;var go=new GameObject("Invisible roadside "+walls);go.layer=LayerMask.NameToLayer("Collision");go.transform.SetParent(group.transform);go.transform.SetPositionAndRotation(midpoint+outside*.15f+Vector3.up*14.8f,Quaternion.LookRotation(direction,Vector3.up));var collider=go.AddComponent<BoxCollider>();collider.size=new Vector3(.5f,30,length+.5f);go.AddComponent<SilverRoadBoundary>();GameObjectUtility.SetStaticEditorFlags(go,StaticEditorFlags.BatchingStatic);walls++;}
  EditorUtility.SetDirty(boss);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllText(R+"Persecucion_configuracion.txt",$"Scene jefe saved. Run uses existing SetInputDir and FStateGround; no Autorun flag interfering with Boost. Cruise=24, approach=32 limited by original normal topSpeed; W/stick forward lead 30 -> 11; Boost lead=8. Cars={cars} with boost-only damage and reset on death. Road colliders={roads.Count}; unique top triangles={triangles.Count}; roadside walls={walls}; discarded edges={rejected}. Walls follow exterior boundaries, no renderers. Full route inspection pending.");
 }
}

