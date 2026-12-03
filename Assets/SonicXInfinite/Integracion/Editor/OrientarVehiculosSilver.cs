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
public static class OrientarVehiculosSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/";const string Request="Temp/SilverIntegrationRequests/orient_cars.request";
 static OrientarVehiculosSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request)||SceneManager.GetActiveScene().isDirty)return;try{File.Delete(Request);}catch(IOException){return;}try{Build();}catch(Exception e){File.WriteAllText(Root+"Informes/Vehiculos_orientacion_error.txt",e.ToString());Debug.LogException(e);}}
 static List<Vector3> Points(GameObject obj,Transform relative=null){var points=new List<Vector3>();foreach(var f in obj.GetComponentsInChildren<MeshFilter>())foreach(var vertex in f.sharedMesh.vertices){var p=f.transform.TransformPoint(vertex);points.Add(relative?relative.InverseTransformPoint(p):p);}return points;}
 static Quaternion PrincipalFrame(List<Vector3> points){
  Vector3 center=Vector3.zero;foreach(var p in points)center+=p;center/=points.Count;var matrix=new double[3,3];var vectors=new double[3,3];for(int i=0;i<3;i++)vectors[i,i]=1;
  foreach(var point in points){var p=point-center;for(int i=0;i<3;i++)for(int j=0;j<3;j++)matrix[i,j]+=p[i]*p[j];}
  for(int iteration=0;iteration<32;iteration++){
   int a=0,b=1;for(int i=0;i<3;i++)for(int j=i+1;j<3;j++)if(Math.Abs(matrix[i,j])>Math.Abs(matrix[a,b])){a=i;b=j;}
   if(Math.Abs(matrix[a,b])<.0000001)break;double angle=.5*Math.Atan2(2*matrix[a,b],matrix[b,b]-matrix[a,a]);double c=Math.Cos(angle),s=Math.Sin(angle);var rotation=new double[3,3];for(int i=0;i<3;i++)rotation[i,i]=1;rotation[a,a]=rotation[b,b]=c;rotation[a,b]=s;rotation[b,a]=-s;
   var temp=new double[3,3];var result=new double[3,3];var next=new double[3,3];
   for(int i=0;i<3;i++)for(int j=0;j<3;j++)for(int k=0;k<3;k++)temp[i,j]+=matrix[i,k]*rotation[k,j];
   for(int i=0;i<3;i++)for(int j=0;j<3;j++)for(int k=0;k<3;k++){result[i,j]+=rotation[k,i]*temp[k,j];next[i,j]+=vectors[i,k]*rotation[k,j];}
   matrix=result;vectors=next;
  }
  var sorted=Enumerable.Range(0,3).OrderBy(i=>matrix[i,i]).ToArray();Vector3 Axis(int index)=>new Vector3((float)vectors[0,index],(float)vectors[1,index],(float)vectors[2,index]).normalized;
  var up=Axis(sorted[0]);var forward=Axis(sorted[2]);if(Vector3.Dot(up,Vector3.up)<0)up=-up;if(Vector3.Dot(forward,Vector3.forward)<0)forward=-forward;
  float min=points.Min(p=>Vector3.Dot(p-center,up)),max=points.Max(p=>Vector3.Dot(p-center,up));int bottom=points.Count(p=>Vector3.Dot(p-center,up)<Mathf.Lerp(min,max,.25f)),top=points.Count(p=>Vector3.Dot(p-center,up)>Mathf.Lerp(min,max,.75f));if(top>bottom*1.3f)up=-up;
  return Quaternion.LookRotation(forward,up);
 }
 static void Build(){
  var scene=SceneManager.GetActiveScene();if(scene.path!="Assets/Source/Scenes/Stages/jefe.unity")throw new InvalidOperationException("Open jefe.");var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var log=new List<string>();
  foreach(var prefab in boss.debrisPrefabs){string path=AssetDatabase.GetAssetPath(prefab);var contents=PrefabUtility.LoadPrefabContents(path);try{var points=Points(contents);contents.transform.rotation=Quaternion.Inverse(PrincipalFrame(points))*contents.transform.rotation;PrefabUtility.SaveAsPrefabAsset(contents,path);log.Add("Aligned own rigid prefab "+prefab.name);}finally{PrefabUtility.UnloadPrefabContents(contents);}}
  var dressing=scene.GetRootGameObjects().First(g=>g.name=="Silver Track Dressing");int count=0;
  foreach(Transform car in dressing.transform){
   var visual=car.GetChild(0);var source=boss.debrisPrefabs.FirstOrDefault(p=>visual.name.Replace("(Clone)","").Trim()==p.name);if(source){visual.localRotation=source.transform.localRotation;visual.localScale=source.transform.localScale;}
   var points=Points(car.gameObject,car);var bounds=new Bounds(points[0],Vector3.zero);foreach(var p in points)bounds.Encapsulate(p);var collider=car.GetComponent<BoxCollider>();collider.center=bounds.center;collider.size=bounds.size*.92f;
   var hits=Physics.RaycastAll(car.position+Vector3.up*15,Vector3.down,50,~0,QueryTriggerInteraction.Ignore);var road=hits.Where(h=>h.collider.transform!=car&&h.normal.y>.8f&&h.collider.name.IndexOf("road",StringComparison.OrdinalIgnoreCase)>=0).OrderBy(h=>h.distance).FirstOrDefault();
   if(road.collider){float minimum=Points(car.gameObject).Min(p=>p.y);car.position+=Vector3.up*(road.point.y-minimum+.035f);}log.Add(car.name+" dimensions="+bounds.size+" source="+(source?source.name:"unmatched"));count++;
  }
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();log.Add("Updated parked instances and simple colliders="+count+". Principal geometry axes used; visual orientation review required.");File.WriteAllLines(Root+"Informes/Vehiculos_orientacion.txt",log);
 }
}

