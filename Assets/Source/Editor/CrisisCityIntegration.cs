using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class CrisisCityIntegration
{
    const string Folder="Backups/CrisisCity_20261030";
    static CrisisCityIntegration(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/integrate.request"))return;
        try { File.Delete(Folder+"/integrate.request"); } catch(IOException) { return; }
        try { Build(); } catch(Exception e){File.WriteAllText(Folder+"/integration-result.txt",e.ToString());Debug.LogException(e);}
    }
    static void Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.path!="Assets/Source/Scenes/Stages/jefe.unity")throw new InvalidOperationException("Open jefe first; other scenes are never modified.");
        EditorSceneManager.SaveScene(scene,Folder+"/jefe-live-backup.unity",true);
        var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Models/CrisisCity/CrisisCity.fbx");
        if(!model)throw new InvalidOperationException("FBX has not imported yet.");
        var geometry=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name.IndexOf("GEOMETRY",StringComparison.OrdinalIgnoreCase)>=0)?.gameObject;
        if(!geometry)throw new InvalidOperationException("Existing GEOMETRY root missing.");
        var root=geometry.transform.Find("Crisis City Silver Battle");
        if(!root){var obj=(GameObject)PrefabUtility.InstantiatePrefab(model,scene);obj.name="Crisis City Silver Battle";obj.transform.SetParent(geometry.transform,false);root=obj.transform;}
        int colliders=0;
        foreach(var mesh in root.GetComponentsInChildren<MeshFilter>(true))
        {
            string n=mesh.name.ToLowerInvariant();
            if(!(n.Contains("asphalt")||n.Contains("ground")||n.Contains("road")||n.Contains("bridge")||n.Contains("concrete")))continue;
            if(!mesh.sharedMesh||mesh.GetComponent<Collider>())continue;
            var collider=mesh.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=mesh.sharedMesh;collider.convex=false;colliders++;
        }
        Physics.SyncTransforms();
        var spawn=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).FirstOrDefault(t=>t.name=="SpawnPoint");
        bool placed=false;
        if(spawn)
        {
            foreach(var road in root.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name.ToLowerInvariant().Contains("asphalt")).OrderBy(r=>Vector3.Distance(r.bounds.center,spawn.position)))
            {
                var b=road.bounds;
                if(Physics.Raycast(b.center+Vector3.up*(b.extents.y+10),Vector3.down,out var hit,b.size.y+20,1,QueryTriggerInteraction.Ignore)&&Vector3.Dot(hit.normal,Vector3.up)>.95f)
                {spawn.position=hit.point+Vector3.up*1.1f;spawn.rotation=Quaternion.LookRotation(b.size.z>b.size.x?Vector3.forward:Vector3.right);PrefabUtility.RecordPrefabInstancePropertyModifications(spawn);placed=true;break;}
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject=root.gameObject;
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.FrameSelected();
        File.WriteAllText(Folder+"/integration-result.txt",$"Saved jefe. Meshes={root.GetComponentsInChildren<MeshFilter>(true).Length}; added static colliders={colliders}; spawn raycast placement={placed}. Visual, gameplay, material and performance verification pending.");
    }
}
