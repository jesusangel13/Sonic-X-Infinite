using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;

// Explicit editor operation: preflight every surface before changing the scene.
public static class LoopDashPanelSetup
{
    [MenuItem("Surge Engine/Radical Highway/Place five loop entrance and exit panels")]
    public static void Build()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/DashPanel.prefab");
        if (!prefab) throw new InvalidOperationException("Original DashPanel prefab missing.");
        var plans = new List<(Vector3 position, Quaternion rotation, string name, string row, Vector3 center)>();
        var physics=AssetDatabase.LoadAssetAtPath<SurgeEngine.Source.Code.Infrastructure.Config.PhysicsConfig>("Assets/Source/Config/PhysicsConfig.asset");
        if(!physics)throw new InvalidOperationException("Original Sonic physics config missing.");
        Physics.SyncTransforms();
        foreach (var loop in UnityEngine.Object.FindObjectsByType<RadicalLoopCamera>(FindObjectsSortMode.None))
        {
            if (!loop.entrance || !loop.exit) throw new InvalidOperationException("Missing loop markers.");
            for (int end = 0; end < 2; end++)
            {
                var marker = end == 0 ? loop.entrance : loop.exit;
                var center = end==0?loop.Entry-loop.Heading*12:loop.Entry+loop.Lateral*loop.lateralShift+loop.Heading*12;
                string row=loop.name.Substring(0,3)+" — "+(end==0?"Entrada":"Salida");
                for (int lane = 0; lane < 5; lane++)
                {
                    var p = center + marker.right * ((lane - 2) * 2.15f);
                    if (!Physics.Raycast(p + Vector3.up * 3, Vector3.down, out var hit, 6, 1, QueryTriggerInteraction.Ignore)
                        || Vector3.Dot(hit.normal, Vector3.up) < .9f)
                        throw new InvalidOperationException($"Inspect road surface at {loop.name}, end {end}, lane {lane}: {p}");
                    plans.Add((hit.point+hit.normal*.03f, Quaternion.LookRotation(Vector3.ProjectOnPlane(marker.forward, hit.normal), hit.normal), $"{row} — Panel {lane + 1}",row,center));
                }
            }
        }
        if (plans.Count == 0) throw new InvalidOperationException("Open Radical Highway with its loop markers first.");
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Place loop dash panels");
        var used = new HashSet<DashPanel>();
        var existing = UnityEngine.Object.FindObjectsByType<DashPanel>(FindObjectsSortMode.None);
        var root=GameObject.Find("Radical Highway — Loop Dash Panels");
        if(!root){root=new GameObject("Radical Highway — Loop Dash Panels");Undo.RegisterCreatedObjectUndo(root,"Create panel groups");}
        int reused=0,created=0;
        foreach (var plan in plans)
        {
            DashPanel panel = null;
            var forward=plan.rotation*Vector3.forward;var right=plan.rotation*Vector3.right;
            panel=existing.Where(candidate=>!used.Contains(candidate)&&Mathf.Abs(candidate.transform.position.y-plan.center.y)<2&&Mathf.Abs(Vector3.Dot(candidate.transform.position-plan.center,right))<7&&Mathf.Abs(Vector3.Dot(candidate.transform.position-plan.center,forward))<100&&Vector3.Dot(candidate.transform.forward,forward)>.95f)
                .OrderBy(candidate=>Vector3.Distance(candidate.transform.position,plan.position)).FirstOrDefault();
            if (!panel)
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Undo.RegisterCreatedObjectUndo(obj, "Create original panel");
                panel = obj.GetComponent<DashPanel>();
                created++;
            }
            else reused++;
            used.Add(panel);
            var row=root.transform.Find(plan.row);
            if(!row){var go=new GameObject(plan.row);Undo.RegisterCreatedObjectUndo(go,"Create row");go.transform.SetParent(root.transform,false);row=go.transform;}
            Undo.SetTransformParent(panel.transform,row,"Organize loop row");
            Undo.RecordObject(panel.gameObject,"Name panel");panel.name=plan.name;
            Undo.RecordObject(panel.transform, "Align panel");
            panel.transform.SetPositionAndRotation(plan.position, plan.rotation);
            panel.transform.localScale = Vector3.one;
            var data = new SerializedObject(panel);
            data.FindProperty("speed").floatValue = physics.topSpeed;
            data.FindProperty("outOfControl").floatValue = .15f;
            data.FindProperty("isStartVelocityConstant").boolValue = true;
            data.FindProperty("isUseDelayCamera").boolValue = false;
            data.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(panel.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(panel);
        }
        Undo.CollapseUndoOperations(group);
        Debug.Log($"Placed/reused {plans.Count} original panels. Inspect all rows and test normal/Boost traversal before saving.");
        File.WriteAllText(LoopDashPanelAudit.Folder+"/placement.txt",$"Rows={plans.Select(p=>p.row).Distinct().Count()} Panels={plans.Count} Reused={reused} Created={created} NativeMinimumSpeed={physics.topSpeed}\n");
    }
}
