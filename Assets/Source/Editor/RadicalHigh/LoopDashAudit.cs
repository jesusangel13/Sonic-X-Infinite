using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;

[InitializeOnLoad]
public static class LoopDashAudit
{
    const string Folder = "Backups/LoopDash_20261030";
    static LoopDashAudit() { EditorApplication.update += Tick; }
    static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Folder + "/audit.request")) return;
        File.Delete(Folder + "/audit.request");
        var b = new StringBuilder();
        b.AppendLine("Scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
        foreach (var m in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(m => m.name.Contains("_Loop_") && m.name.Contains("Asfalto")))
        {
            b.AppendLine($"MESH {m.name} vertices={m.sharedMesh.vertexCount} triangles={m.sharedMesh.triangles.Length / 3} bounds={m.sharedMesh.bounds} scale={m.transform.lossyScale}");
            var r = m.GetComponent<Renderer>();
            if (r) foreach (var material in r.sharedMaterials)
                if (material) b.AppendLine($"MATERIAL {AssetDatabase.GetAssetPath(material)} shader={material.shader.name} doubleSided={(material.HasProperty("_DoubleSidedEnable") ? material.GetFloat("_DoubleSidedEnable") : -1)}");
            foreach (var c in m.GetComponents<Collider>()) b.AppendLine($"COLLIDER {c.GetType().Name} enabled={c.enabled} trigger={c.isTrigger}");
        }
        foreach (var p in Object.FindObjectsByType<DashPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            b.AppendLine($"PANEL {p.name} position={p.transform.position} forward={p.transform.forward} scale={p.transform.lossyScale} data={EditorJsonUtility.ToJson(p)}");
        File.WriteAllText(Folder + "/audit.txt", b.ToString());
    }
}
