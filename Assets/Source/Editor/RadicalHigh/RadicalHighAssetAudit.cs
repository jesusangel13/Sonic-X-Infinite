using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Moves are deliberately explicit; third-party packages and engine resources retain their layout.
[InitializeOnLoad]
public static class RadicalHighAssetAudit
{
    private const string Reports = "Backups/RadicalHigh_20261014_before_repair";
    static RadicalHighAssetAudit() { EditorApplication.delayCall += Requested; }
    private static void Requested()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(Reports + "/organize.request"))
        { File.Delete(Reports + "/organize.request"); Organize(); }
        if (File.Exists(Reports + "/audit.request"))
        { File.Delete(Reports + "/audit.request"); Audit(); }
    }
    [MenuItem("Surge Engine/Radical Highway/Organize reviewed assets")]
    public static void Organize()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!Directory.Exists(Reports + "/Assets")) throw new IOException("Original backup is required.");
        var text = new StringBuilder();
        Move("Assets/Source/Scenes/Stages/RadicalHigh_RoadCollisionMeshes.asset", "Assets/Source/Models/RadicalHigh_RoadSurfaceMeshes.asset", text);
        const string stage = "Assets/Source/Scenes/Stages/Radical_Highway_Blender_4.2/";
        Move(stage + "Radical_Highway_Master.blend1", stage + "09_Backups/Radical_Highway_Master.blend1", text);
        Move("Assets/radical.mixer", "Assets/Source/Scenes/Stages/radical highway/radical.mixer", text);
        Move("Assets/Source/Models/Props/helicopter_military/scripts/PoliceHelicopterAI.cs", "Assets/Source/Code/Gameplay/CommonObjects/PhysicsObjects/PoliceHelicopterAI.cs", text);
        AssetDatabase.SaveAssets();
        File.WriteAllText(Reports + "/organization-moves.txt", text.ToString());
        Audit();
    }
    private static void Move(string source, string destination, StringBuilder text)
    {
        if (!File.Exists(source)) return;
        string guid = AssetDatabase.AssetPathToGUID(source);
        string error = AssetDatabase.MoveAsset(source, destination);
        if (!string.IsNullOrEmpty(error)) throw new IOException(error);
        if (AssetDatabase.AssetPathToGUID(destination) != guid) throw new IOException("Asset GUID changed: " + destination);
        text.AppendLine(source + " -> " + destination + " GUID=" + guid + " preserved");
    }
    [MenuItem("Surge Engine/Radical Highway/Audit asset references")]
    public static void Audit()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var text = new StringBuilder();
        string[] assets = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/")).ToArray();
        foreach (var group in assets.Where(p => !AssetDatabase.IsValidFolder(p)).GroupBy(Path.GetDirectoryName).OrderBy(g => g.Key))
            text.AppendLine("FOLDER " + group.Key + " files=" + group.Count());
        var scenes = assets.Where(p => p.EndsWith(".unity")).ToArray();
        var used = AssetDatabase.GetDependencies(scenes, true);
        text.AppendLine("SCENES=" + scenes.Length + " dependencies=" + used.Length);
        File.WriteAllLines(Reports + "/scene-dependencies.txt", used);
        // Read imported prefab contents without instantiating or running their scripts.
        foreach (string path in assets.Where(p => p.EndsWith(".prefab")))
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (root) Check(root, path, text);
        }
        var active = SceneManager.GetActiveScene();
        foreach (string path in scenes)
        {
            // Preview scenes isolate inspection from existing scene setup and avoid execution.
            Scene preview = default;
            try
            {
                preview = EditorSceneManager.OpenPreviewScene(path);
                foreach (var root in preview.GetRootGameObjects()) Check(root, path, text);
                text.AppendLine("SCENE scanned " + path);
            }
            catch (Exception ex) { text.AppendLine("SCENE ERROR " + path + " " + ex.Message); }
            finally { if (preview.IsValid()) EditorSceneManager.ClosePreviewScene(preview); }
        }
        SceneManager.SetActiveScene(active);
        File.WriteAllText(Reports + "/asset-reference-audit.txt", text.ToString());
        File.WriteAllText(Reports + "/audit-complete.txt", DateTime.Now.ToString("O"));
    }
    private static void Check(GameObject root, string path, StringBuilder text)
    {
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
        {
            int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject);
            if (missing > 0) text.AppendLine("MISSING SCRIPT " + path + " object=" + transform.name + " count=" + missing);
            foreach (var component in transform.GetComponents<Component>().Where(c => c))
            {
                var serialized = new SerializedObject(component);
                var property = serialized.GetIterator();
                while (property.NextVisible(true))
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null && property.objectReferenceInstanceIDValue != 0)
                        text.AppendLine("MISSING REFERENCE " + path + " object=" + transform.name + " " + component.GetType().Name + "." + property.propertyPath);
            }
        }
    }
}
