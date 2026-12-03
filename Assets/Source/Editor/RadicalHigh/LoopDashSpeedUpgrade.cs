using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;

public static class LoopDashSpeedUpgrade
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Source/Scenes/Stages/radicalHigh.unity");
        int count = 0;
        foreach (var panel in Object.FindObjectsByType<DashPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var data = new SerializedObject(panel);
            float before = data.FindProperty("speed").floatValue;
            data.FindProperty("speed").floatValue = Mathf.Max(before, 60f);
            data.FindProperty("isStartVelocityConstant").boolValue = true;
            data.FindProperty("isUseDelayCamera").boolValue = false;
            data.FindProperty("outOfControl").floatValue = Mathf.Min(data.FindProperty("outOfControl").floatValue, .15f);
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(panel);
            count++;
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        File.WriteAllText("Backups/LoopDash_20261030/speed-result.txt", $"Updated {count} scene panels to minimum 60; preserved faster incoming Boost. Play Mode validation pending.");
    }
}
