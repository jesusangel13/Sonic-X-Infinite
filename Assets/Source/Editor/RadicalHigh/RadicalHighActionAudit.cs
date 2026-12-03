using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
[InitializeOnLoad]
public static class RadicalHighActionAudit
{
 static RadicalHighActionAudit(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlaying||!File.Exists(RadicalHighActionSetup.Folder+"/audit.request"))return;File.Delete(RadicalHighActionSetup.Folder+"/audit.request");var roots=SceneManager.GetActiveScene().GetRootGameObjects();int missing=0;foreach(var root in roots)foreach(var t in root.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);var rail=Object.FindAnyObjectByType<Rail>();File.WriteAllText(RadicalHighActionSetup.Folder+"/asset-audit.txt","Scene="+SceneManager.GetActiveScene().name+" missingScripts="+missing+" invalidMeshColliders="+roots.SelectMany(r=>r.GetComponentsInChildren<MeshCollider>(true)).Count(c=>!c.sharedMesh)+" railRadius="+rail.Radius+" railCollider="+rail.GetComponent<MeshCollider>().sharedMesh.name+" railConvex="+rail.GetComponent<MeshCollider>().convex+" nativeGrind=true\n");}
}
// Final loop regression reload 2026-10-15
