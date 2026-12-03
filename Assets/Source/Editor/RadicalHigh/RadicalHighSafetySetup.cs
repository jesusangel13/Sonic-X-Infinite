using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.UI;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighSafetySetup
{
 public const string Folder="Backups/RadicalHigh_20261015_before_barriers_void";
 static RadicalHighSafetySetup(){EditorApplication.delayCall+=Run;}
 static bool Rail(MeshFilter f)=>System.Text.RegularExpressions.Regex.IsMatch(f.name,@"^S\d+[a-z]?_.+_(Baranda|Borde)(\.\d+)?$")||System.Text.RegularExpressions.Regex.IsMatch(f.name,@"^(Barrera_Obra|Final_Proteccion_Cabina)(\.\d+|_Base(\.\d+)?)?$");
 static void Run()
 {
  if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/apply.request"))return;File.Delete(Folder+"/apply.request");
  var root=GameObject.Find("Radical_Highway_Master");if(!root)return;
  const string path="Assets/Source/Models/RadicalHigh_BarrierCollisionMeshes.asset";
  var sb=new StringBuilder();int added=0,reversed=0,total=0;var all=root.GetComponentsInChildren<MeshFilter>(true);var rail=all.Where(Rail).ToArray();
  foreach(var f in rail)
  {
   var mesh=f.sharedMesh;var v=mesh.vertices;var tri=mesh.triangles;var center=mesh.bounds.center;double volume=0;
   for(int i=0;i<tri.Length;i+=3)volume+=Vector3.Dot(v[tri[i]]-center,Vector3.Cross(v[tri[i+1]]-center,v[tri[i+2]]-center))/6.0;
   var collider=f.GetComponent<MeshCollider>();if(!collider){collider=Undo.AddComponent<MeshCollider>(f.gameObject);added++;}Undo.RecordObject(collider,"Repair static highway protection");
   if(volume<0)
   {
    var derived=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().FirstOrDefault(m=>m.name==f.name+"_OutwardCollision");
    if(!derived){derived=Object.Instantiate(mesh);derived.name=f.name+"_OutwardCollision";for(int s=0;s<derived.subMeshCount;s++){var t=derived.GetTriangles(s);for(int i=0;i<t.Length;i+=3)(t[i+1],t[i+2])=(t[i+2],t[i+1]);derived.SetTriangles(t,s);}derived.RecalculateNormals();if(!AssetDatabase.LoadMainAssetAtPath(path))AssetDatabase.CreateAsset(derived,path);else AssetDatabase.AddObjectToAsset(derived,path);}collider.sharedMesh=derived;reversed++;
   }
   else collider.sharedMesh=mesh;
   collider.convex=false;collider.isTrigger=false;collider.enabled=true;PrefabUtility.RecordPrefabInstancePropertyModifications(collider);total++;
   sb.AppendLine(f.name+" volume="+volume+" triangles="+tri.Length/3+" collider="+collider.sharedMesh.name);
  }
  // The authored tubes end at road boundaries. Audit each rail endpoint against its
  // nearest neighbour; do not fill unmatched ends (they can be route openings).
  var ends=new List<(string name,Vector3 point)>();
  foreach(var f in rail.Where(f=>f.name.Contains("Baranda")))
  {
   var m=f.sharedMesh;var uv=m.uv;var v=m.vertices;if(uv.Length!=v.Length)continue;
   var rows=new SortedDictionary<float,List<Vector3>>();for(int i=0;i<v.Length;i++){float k=Mathf.Round(uv[i].y*10000)/10000;if(!rows.ContainsKey(k))rows[k]=new();rows[k].Add(f.transform.TransformPoint(v[i]));}
   if(rows.Count<2)continue;foreach(var row in new[]{rows.First().Value,rows.Last().Value}){var distinct=row.Distinct().ToArray();ends.Add((f.name,distinct.Aggregate(Vector3.zero,(a,b)=>a+b)/distinct.Length));}
  }
  foreach(var e in ends){var near=ends.Where(o=>o.name!=e.name).OrderBy(o=>(o.point-e.point).sqrMagnitude).First();sb.AppendLine("SEAM "+e.name+" at "+e.point+" nearest="+near.name+" distance="+Vector3.Distance(e.point,near.point));}
  var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();var safety=director.GetComponent<RadicalHighVoidSafety>();if(!safety)safety=Undo.AddComponent<RadicalHighVoidSafety>(director.gameObject);
  safety.deathHeight=all.Where(f=>System.Text.RegularExpressions.Regex.IsMatch(f.name,@"^S\d+[a-z]?_.+_Asfalto$")).Min(f=>f.GetComponent<Renderer>().bounds.min.y)-25;
  foreach(var screen in Object.FindObjectsByType<PointMarkerLoadingScreen>(FindObjectsInactive.Include,FindObjectsSortMode.None)){screen.restartAtInitialSpawn=true;EditorUtility.SetDirty(screen);PrefabUtility.RecordPrefabInstancePropertyModifications(screen);}
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(root.scene);EditorSceneManager.SaveScene(root.scene);
  sb.AppendLine($"TOTAL={total} ADDED={added} REVERSED={reversed} voidHeight={safety.deathHeight} fixedDelta={Time.fixedDeltaTime}");File.WriteAllText(Folder+"/integration.txt",sb.ToString());
 }
}
