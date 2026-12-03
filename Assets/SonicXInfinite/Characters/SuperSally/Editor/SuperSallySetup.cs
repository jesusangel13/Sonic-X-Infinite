using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class SuperSallySetup
{
    const string Root = "Assets/SonicXInfinite/Characters/SuperSally";
    [MenuItem("Sonic X Infinite/Super Sally/Preparar modelo y animaciones")]
    public static void Build()
    {
        Directory.CreateDirectory(Root + "/Materials");
        Directory.CreateDirectory(Root + "/Prefabs");
        Directory.CreateDirectory(Root + "/Reports");
        AssetDatabase.Refresh();
        foreach (var path in Directory.GetFiles(Root + "/Textures", "*.png"))
        {
            var importer = AssetImporter.GetAtPath(path.Replace('\\', '/')) as TextureImporter;
            if (!importer) continue;
            importer.textureType = Path.GetFileName(path).Contains("normal") ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }
        string modelPath = Root + "/Models/SuperSally_Rigged.fbx";
        Configure(modelPath, null);
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (!model) throw new InvalidOperationException("No se importo el modelo de Super Sally.");
        var sourceAnimator = model.GetComponent<Animator>();
        foreach (var path in Directory.GetFiles(Root + "/Animations", "*.fbx"))
            Configure(path.Replace('\\', '/'), sourceAnimator ? sourceAnimator.avatar : null);
        var clips = Directory.GetFiles(Root + "/Animations", "*.fbx")
            .SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p.Replace('\\', '/')).OfType<AnimationClip>())
            .Where(c => !c.name.StartsWith("__preview__")).ToArray();
        if (clips.Length < 4) throw new InvalidOperationException("Faltan clips de Super Sally.");
        string controllerPath = Root + "/Animations/SuperSally.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var machine = controller.layers[0].stateMachine;
        foreach (var stale in machine.states.Where(s => s.state.name == "SuperSally_Wyvern_Cinematica").ToArray()) machine.RemoveState(stale.state);
        foreach (var clip in clips)
        {
            var state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == clip.name);
            if (!state) state = machine.AddState(clip.name);
            state.motion = clip;
            if (AssetDatabase.GetAssetPath(clip).Contains("Idle_Vuelo")) machine.defaultState = state;
        }
        var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (!instance) throw new InvalidOperationException("No se pudo crear el prefab.");
        var report = new StringBuilder("SUPER SALLY — IMPORTACION UNITY\n");
        try
        {
            instance.name = "SuperSally_Visual";
            foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterials = renderer.sharedMaterials.Select(PrepareMaterial).ToArray();
            var animator = instance.GetComponent<Animator>() ?? instance.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            report.AppendLine("Avatar valido=" + (animator.avatar && animator.avatar.isValid));
            report.AppendLine("Huesos/Transforms=" + instance.GetComponentsInChildren<Transform>(true).Length);
            report.AppendLine("SkinnedMeshRenderers=" + instance.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length);
            report.AppendLine("Clips=" + clips.Length);
            foreach (var clip in clips)
            {
                clip.SampleAnimation(instance, Mathf.Min(.5f, clip.length));
                foreach (var skinned in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var baked = new Mesh();
                    skinned.BakeMesh(baked);
                    var size = baked.bounds.size;
                    if (!float.IsFinite(size.x) || !float.IsFinite(size.y) || !float.IsFinite(size.z))
                        throw new InvalidOperationException("Deformacion no finita: " + clip.name);
                    UnityEngine.Object.DestroyImmediate(baked);
                }
                report.AppendLine(clip.name + " duracion=" + clip.length + "s; muestreo 0.5s finito");
            }
            var idle = clips.FirstOrDefault(c => AssetDatabase.GetAssetPath(c).Contains("Idle_Vuelo"));
            if (idle) idle.SampleAnimation(instance, 0);
            PrefabUtility.SaveAsPrefabAsset(instance, Root + "/Prefabs/SuperSally_Visual.prefab");
            report.AppendLine("Prefab visual creado. No sustituye al jugador ni modifica escenas existentes.");
            report.AppendLine("Pruebas de importacion/muestreo en Editor; no Play Mode.");
            AssetDatabase.SaveAssets();
            File.WriteAllText(Root + "/Reports/Unity_Importacion.txt", report.ToString());
            Debug.Log(report.ToString());
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
    }
    static void Configure(string path, Avatar avatar)
    {
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (!importer) throw new InvalidOperationException("Falta FBX: " + path);
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = avatar ? ModelImporterAvatarSetup.CopyFromOther : ModelImporterAvatarSetup.CreateFromThisModel;
        if (avatar) importer.sourceAvatar = avatar;
        importer.importAnimation = path.Contains("/Animations/");
        importer.importBlendShapes = true;
        importer.SaveAndReimport();
        if (path.Contains("/Animations/"))
        {
            var clips = importer.defaultClipAnimations;
            foreach (var clip in clips)
            {
                clip.name = Path.GetFileNameWithoutExtension(path);
                clip.loopTime = path.Contains("Idle_Vuelo");
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }
    }
    static Material PrepareMaterial(Material original)
    {
        if (!original) return original;
        string name = original.name;
        string path = Root + "/Materials/" + Regex.Replace(name, "[^a-zA-Z0-9_-]", "_") + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("HDRP/Lit") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (!material) { material = new Material(shader) { name = name }; AssetDatabase.CreateAsset(material, path); }
        material.shader = shader;
        string token = name.Contains("Hair") ? "SuperSally_hair_" : name.Contains("cobrizo") ? "SuperSally_tail_" :
            name.Contains("Sally_Body") ? "SuperSally_skin_Sally_Body" : name == "SuperSally_material" ? "SuperSally_skin_material" :
            name.Contains("Ojos") ? "Iris_Cian" : name.Contains("Clothes") ? "Sally_Clothes_baseColor" : name.Contains("Blades") ? "Sally_Blades_baseColor" : null;
        Texture2D texture = null;
        if (token != null)
        {
            var file = Directory.GetFiles(Root + "/Textures", "*.png").FirstOrDefault(p => Path.GetFileName(p).StartsWith(token));
            if (file != null) texture = AssetDatabase.LoadAssetAtPath<Texture2D>(file.Replace('\\', '/'));
        }
        var color = name.Contains("jacket") ? new Color(.015f,.38f,.85f) : name.Contains("Bracers") ? new Color(.02f,.18f,.65f) : Color.white;
        foreach (var property in new[] { "_BaseColorMap", "_BaseMap", "_MainTex" }) if (material.HasProperty(property)) material.SetTexture(property, texture);
        foreach (var property in new[] { "_BaseColor", "_Color" }) if (material.HasProperty(property)) material.SetColor(property, color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", .38f);
        if (name.Contains("Blades") && material.HasProperty("_EmissiveColor")) material.SetColor("_EmissiveColor", new Color(.03f,.3f,.6f));
        EditorUtility.SetDirty(material);
        return material;
    }
}
