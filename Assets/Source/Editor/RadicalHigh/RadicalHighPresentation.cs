using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RadicalHighPresentation
{
    private const string Reports="Backups/RadicalHigh_20261014_before_repair";
    private static double nextRequest;
    static RadicalHighPresentation(){}
    private static void Requests()
    {
        if(EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.timeSinceStartup<nextRequest) return;
        nextRequest=EditorApplication.timeSinceStartup+1;
        if(File.Exists(Reports+"/night.request")){File.Delete(Reports+"/night.request");ApplyNight();}
        if(File.Exists(Reports+"/tune-night.request")){File.Delete(Reports+"/tune-night.request");TuneNight();}
        if(File.Exists(Reports+"/optimize.request")){File.Delete(Reports+"/optimize.request");Optimize();}
        if(File.Exists(Reports+"/shadow-distance.request"))
        {
            File.Delete(Reports+"/shadow-distance.request");
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Source/Volume/Sky/RadicalHighNight.asset");
            Component<HDShadowSettings>(profile).maxShadowDistance.Override(180);
            EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();
            File.WriteAllText(Reports+"/shadow-distance-applied.txt","Night-only shadow range 500m default -> 180m; cascade resolution/count retained.\n");
        }
    }
    [MenuItem("Surge Engine/Radical Highway/Inspect rendering")]
    public static void Inspect()
    {
        var scene=SceneManager.GetActiveScene(); if(scene.name!="radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var text=new StringBuilder();
        foreach(var volume in Object.FindObjectsByType<Volume>().Where(v=>v.gameObject.scene==scene))
        {
            text.AppendLine($"VOLUME {volume.name} global={volume.isGlobal} priority={volume.priority} profile={AssetDatabase.GetAssetPath(volume.sharedProfile)}");
            if(volume.sharedProfile) foreach(var component in volume.sharedProfile.components) text.AppendLine(component.name+" "+EditorJsonUtility.ToJson(component));
        }
        foreach(var light in Object.FindObjectsByType<Light>().Where(l=>l.gameObject.scene==scene))
            text.AppendLine($"LIGHT {light.name} {light.type} enabled={light.enabled} active={light.gameObject.activeInHierarchy} intensity={light.intensity} range={light.range} HD={light.GetComponent<HDAdditionalLightData>()!=null} color={light.color} shadows={light.shadows}");
        var map=GameObject.Find("Radical_Highway_Master");
        if(map)
        {
            var renderers=map.GetComponentsInChildren<MeshRenderer>(true);
            text.AppendLine($"RENDERERS total={renderers.Length} enabled={renderers.Count(r=>r.enabled)} collisionHelpers={renderers.Count(r=>r.name.StartsWith("COL_")&&r.enabled)}");
            foreach(var mat in renderers.SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())
                text.AppendLine($"MAT {mat.name} shader={mat.shader.name} asset={AssetDatabase.GetAssetPath(mat)} base={(mat.HasProperty("_BaseColor")?mat.GetColor("_BaseColor"):Color.black)} emission={(mat.HasProperty("_EmissiveColor")?mat.GetColor("_EmissiveColor"):Color.black)}");
        }
        File.WriteAllText(Reports+"/rendering-inspection.txt",text.ToString());
    }

    [MenuItem("Surge Engine/Radical Highway/Improve night visibility")]
    public static void TuneNight()
    {
        var scene=SceneManager.GetActiveScene(); if(scene.name!="radicalHigh") return;
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Source/Volume/Sky/RadicalHighNight.asset");
        Component<Exposure>(profile).fixedExposure.Override(1.5f);
        foreach(var light in Object.FindObjectsByType<Light>().Where(l=>l.gameObject.scene==scene))
        {
            if(light.type==LightType.Directional) light.intensity=25;
            else if(light.name.Contains("Farola")) light.intensity=220;
            EditorUtility.SetDirty(light); PrefabUtility.RecordPrefabInstancePropertyModifications(light);
        }
        var red=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Materials/Stages/RadicalHigh/City_Rojo_Acero.mat");
        red.SetColor("_EmissiveColor",new Color(.12f,.002f,.001f)); EditorUtility.SetDirty(red);
        EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("Surge Engine/Radical Highway/Optimize measured rendering cost")]
    public static void Optimize()
    {
        var scene=SceneManager.GetActiveScene(); if(scene.name!="radicalHigh") return;
        EditorSceneManager.SaveScene(scene,Reports+"/radicalHigh.before-optimization.unity",true);
        int helpers=0, shadowless=0, batched=0;
        var map=GameObject.Find("Radical_Highway_Master");
        foreach(var renderer in map.GetComponentsInChildren<MeshRenderer>(true))
        {
            Undo.RecordObject(renderer,"Optimize static city rendering");
            if(renderer.name.StartsWith("COL_")) {renderer.enabled=false;helpers++;}
            else
            {
                var filter=renderer.GetComponent<MeshFilter>();
                var roadCollider=renderer.GetComponent<MeshCollider>();
                if(filter&&roadCollider&&roadCollider.sharedMesh&&AssetDatabase.GetAssetPath(roadCollider.sharedMesh)=="Assets/Source/Models/RadicalHigh_RoadSurfaceMeshes.asset")
                {
                    // Render the same repaired surface used by physics. The original
                    // inward-facing FBX is retained; vertices, UVs, and routes are unchanged.
                    Undo.RecordObject(filter,"Match road visuals to repaired collision");
                    filter.sharedMesh=roadCollider.sharedMesh; PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                }
                var flags=GameObjectUtility.GetStaticEditorFlags(renderer.gameObject);
                GameObjectUtility.SetStaticEditorFlags(renderer.gameObject,flags|StaticEditorFlags.BatchingStatic);
                batched++;
                if(renderer.name.Contains("Ventana")||renderer.name.Contains("Carril")||renderer.name.Contains("Linea_")||renderer.name.Contains("Flecha")||renderer.name.Contains("Farola_LED"))
                {renderer.shadowCastingMode=ShadowCastingMode.Off;shadowless++;}
            }
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer.gameObject);
        }
        var lightReport=new StringBuilder();
        foreach(var light in map.GetComponentsInChildren<Light>(true))
        {
            lightReport.AppendLine($"{light.name} oldRange={light.range}");
            if(light.type==LightType.Point)
            {
                Undo.RecordObject(light,"Limit local light influence"); light.range=Mathf.Min(light.range,22);
                var hd=light.GetComponent<HDAdditionalLightData>();
                if(hd){Undo.RecordObject(hd,"Limit light fade");hd.fadeDistance=150; if(light.name.Contains("Farola"))hd.volumetricDimmer=0;PrefabUtility.RecordPrefabInstancePropertyModifications(hd);}
                PrefabUtility.RecordPrefabInstancePropertyModifications(light);
            }
        }
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Source/Volume/Sky/RadicalHighNight.asset");
        Component<Fog>(profile).volumeSliceCount.Override(128);
        EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Reports+"/optimization-changes.txt",$"Hidden duplicate collision renderers={helpers}; static renderers marked for batching={batched}; decorative shadow casters disabled={shadowless}; fog depth slices 512->128; local point influence capped at 22m. No geometry removed.\n"+lightReport);
    }

    private static T Component<T>(VolumeProfile profile) where T:VolumeComponent
    {
        if(profile.TryGet<T>(out var component)) return component;
        component=profile.Add<T>(true); AssetDatabase.AddObjectToAsset(component,profile); return component;
    }
    [MenuItem("Surge Engine/Radical Highway/Apply night lighting")]
    public static void ApplyNight()
    {
        var scene=SceneManager.GetActiveScene(); if(scene.name!="radicalHigh" || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var volume=Object.FindObjectsByType<Volume>().First(v=>v.gameObject.scene==scene&&v.name=="Sky");
        const string path="Assets/Source/Volume/Sky/RadicalHighNight.asset";
        if(AssetDatabase.LoadAssetAtPath<VolumeProfile>(path)) return;
        EditorSceneManager.SaveScene(scene,Reports+"/radicalHigh.before-night.unity",true);
        var profile=ScriptableObject.CreateInstance<VolumeProfile>(); profile.name="RadicalHighNight"; AssetDatabase.CreateAsset(profile,path);
        foreach(var old in volume.sharedProfile.components)
        {
            var copy=Object.Instantiate(old); copy.name=old.name; profile.components.Add(copy); AssetDatabase.AddObjectToAsset(copy,profile);
        }
        Undo.RecordObject(volume,"Radical Highway night"); volume.sharedProfile=profile;
        var environment=Component<VisualEnvironment>(profile); environment.skyType.Override((int)SkyType.Gradient);
        var sky=Component<GradientSky>(profile); sky.active=true;
        sky.top.Override(new Color(.008f,.015f,.045f)); sky.middle.Override(new Color(.04f,.065f,.14f)); sky.bottom.Override(new Color(.012f,.02f,.045f));
        sky.skyIntensityMode.Override(SkyIntensityMode.Exposure); sky.exposure.Override(0);
        var exposure=Component<Exposure>(profile); exposure.mode.Override(ExposureMode.Fixed); exposure.fixedExposure.Override(2.5f);
        var bloom=Component<Bloom>(profile); bloom.intensity.Override(.22f); bloom.threshold.Override(1); bloom.scatter.Override(.65f);
        var fog=Component<Fog>(profile); fog.color.Override(new Color(.025f,.04f,.08f)); fog.tint.Override(new Color(.2f,.3f,.55f)); fog.meanFreePath.Override(1600);
        if(profile.TryGet<CloudLayer>(out var clouds)) { clouds.opacity.Override(.5f); clouds.layerA.tint.Override(new Color(.12f,.16f,.25f)); clouds.layerA.exposure.Override(-1); }
        foreach(var staticSky in Object.FindObjectsByType<StaticLightingSky>().Where(s=>s.gameObject.scene==scene))
        { Undo.RecordObject(staticSky,"Night sky reference"); staticSky.profile=profile; }
        foreach(var light in Object.FindObjectsByType<Light>().Where(l=>l.gameObject.scene==scene))
        {
            Undo.RecordObject(light,"Night lighting");
            if(light.type==LightType.Directional) {light.color=new Color(.38f,.53f,1);light.intensity=8;}
            else if(light.name.Contains("Farola") || light.name.Contains("Galeria_Luz")) {light.enabled=true;light.intensity=140;}
            else if(light.name.Contains("Baliza")) light.intensity=90;
            EditorUtility.SetDirty(light); PrefabUtility.RecordPrefabInstancePropertyModifications(light);
        }
        var map=GameObject.Find("Radical_Highway_Master");
        var replacements=new System.Collections.Generic.Dictionary<Material,Material>();
        foreach(var original in map.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())
        {
            string materialPath="Assets/Source/Materials/Stages/RadicalHigh/City_"+original.name+".mat";
            var material=new Material(original){name="City_"+original.name,enableInstancing=true};
            if(material.HasProperty("_EmissiveColor"))
            {
                Color emission=material.GetColor("_EmissiveColor");
                if(original.name!="Ventana_Apagada") material.SetColor("_EmissiveColor",emission*2.5f);
            }
            AssetDatabase.CreateAsset(material,materialPath); replacements.Add(original,material);
        }
        var white=new Material(replacements.First(p=>p.Key.name=="Ventana_Fria").Value){name="City_Ventana_Blanca"};
        white.SetColor("_BaseColor",new Color(.8f,.87f,1)); white.SetColor("_EmissiveColor",new Color(3,3.2f,3.5f));
        AssetDatabase.CreateAsset(white,"Assets/Source/Materials/Stages/RadicalHigh/City_Ventana_Blanca.mat");
        int index=0;
        foreach(var renderer in map.GetComponentsInChildren<MeshRenderer>(true))
        {
            var materials=renderer.sharedMaterials;
            for(int i=0;i<materials.Length;i++) if(materials[i]&&replacements.TryGetValue(materials[i],out var replacement))
                materials[i]=materials[i].name=="Ventana_Fria"&&index++%3==0?white:replacement;
            Undo.RecordObject(renderer,"Night materials"); renderer.sharedMaterials=materials; PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }
        EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        foreach(var window in Resources.FindObjectsOfTypeAll<EditorWindow>().Where(w=>w.titleContent.text=="Profiler")) window.Close();
        File.WriteAllText(Reports+"/night-applied.txt","Separate HDRP volume and scene-only material copies. Fixed night exposure, gradient sky, dark existing clouds, warm/cool/white/off windows, emissive bridge and signs; existing streetlights lit. Cameras untouched.\n");
    }
}
