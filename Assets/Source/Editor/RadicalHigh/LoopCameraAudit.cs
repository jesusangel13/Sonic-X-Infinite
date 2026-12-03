using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;

[InitializeOnLoad]
public static class LoopCameraAudit
{
    public const string Folder="Backups/LoopCameras_20261029";
    public const string Scene="Assets/Source/Scenes/Stages/radicalHigh.unity";
    static LoopCameraAudit(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Folder+"/audit.request"))return;
        File.Delete(Folder+"/audit.request");
        var b=new StringBuilder();
        foreach(var path in new[]{"Assets/Source/Scenes/Stages/WindmillIsle_Act1.unity","Assets/Source/Scenes/Stages/WindmillIsle_Act4.unity",Scene})
        {
            EditorSceneManager.OpenScene(path);b.AppendLine("SCENE "+path);
            foreach(var cam in Object.FindObjectsByType<ObjCameraBase>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                b.AppendLine("CAM "+cam.name+" "+cam.GetType().Name+" at="+cam.transform.position+" data="+EditorJsonUtility.ToJson(cam));
            foreach(var vol in Object.FindObjectsByType<ChangeVolumeCamera>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                b.AppendLine("VOL "+vol.name+" at="+vol.transform.position+" rot="+vol.transform.eulerAngles+" box="+vol.GetComponent<BoxCollider>()?.size+" target="+vol.Target?.name+" data="+EditorJsonUtility.ToJson(vol));
            if(path!=Scene)continue;
            foreach(var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(m=>m.name.Contains("Loop")&&m.name.Contains("Asfalto")))
            {
                var mesh=mf.sharedMesh;var tr=mf.transform;
                b.AppendLine("LOOP "+mf.name+" at="+tr.position+" scale="+tr.lossyScale+" localBounds="+mesh.bounds+" worldBounds="+mf.GetComponent<Renderer>().bounds+" vertices="+mesh.vertexCount);
                var vertices=mesh.vertices;var sb=new StringBuilder("x,y,z\n");foreach(var v in vertices){var p=tr.TransformPoint(v);sb.AppendLine(p.x+","+p.y+","+p.z);}File.WriteAllText(Folder+"/"+mf.name+".csv",sb.ToString());
            }
        }
        File.WriteAllText(Folder+"/scene-audit.txt",b.ToString());
    }
}
