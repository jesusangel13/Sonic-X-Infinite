using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;

public static class LoopApexPanels
{
    public static void Run()
    {
        const string scene = "Assets/Source/Scenes/Stages/radicalHigh.unity";
        File.Copy(scene, "Backups/LoopDash_20261030/before-apex.unity", true);
        EditorSceneManager.OpenScene(scene);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/DashPanel.prefab");
        if (!prefab) throw new InvalidOperationException("Original panel missing");
        var plans = new List<(Vector3 p, Quaternion q, string name)>();
        Physics.SyncTransforms();
        foreach (var loop in UnityEngine.Object.FindObjectsByType<RadicalLoopCamera>(FindObjectsSortMode.None))
        {
            // Authored loop centerline at half traversal; surface inward normal points down.
            var top = loop.Entry + loop.Lateral * (loop.lateralShift * .5f) + Vector3.up * (2 * loop.radius);
            for (int lane = 0; lane < 5; lane++)
            {
                var expected = top + loop.Lateral * ((lane - 2) * 2.15f);
                if (!Physics.Raycast(expected - Vector3.up * 4, Vector3.up, out var hit, 8, 1, QueryTriggerInteraction.Ignore)
                    || Vector3.Dot(hit.normal, Vector3.down) < .8f)
                    throw new InvalidOperationException($"Apex surface check failed: {loop.name}, lane {lane}");
                var tangent = Vector3.ProjectOnPlane(-loop.Heading, hit.normal).normalized;
                plans.Add((hit.point + hit.normal * .03f, Quaternion.LookRotation(tangent, hit.normal), loop.name + " Apex Panel " + (lane + 1)));
            }
        }
        if (plans.Count == 0) throw new InvalidOperationException("No loops found");
        foreach (var plan in plans)
        {
            var obj = GameObject.Find(plan.name);
            if (!obj) obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            obj.name = plan.name;
            obj.transform.SetPositionAndRotation(plan.p, plan.q);
            var panel = obj.GetComponent<DashPanel>();
            var data = new SerializedObject(panel);
            data.FindProperty("speed").floatValue = 60;
            data.FindProperty("isStartVelocityConstant").boolValue = true;
            data.FindProperty("outOfControl").floatValue = .1f;
            data.FindProperty("isUseDelayCamera").boolValue = false;
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(panel);
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        File.WriteAllText("Backups/LoopDash_20261030/apex-result.txt", $"Saved {plans.Count} apex panels at minimum speed 60. Play tests pending.");
    }
}
