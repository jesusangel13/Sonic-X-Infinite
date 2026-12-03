using System.IO;
using System.Linq;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

[InitializeOnLoad]
// Authoring actions execute once on reload; gameplay validation remains opt-in.
public static class RadicalHighFinalization
{
    private const string Folder=RadicalHighExpansionBuilder.Reports;
    static RadicalHighFinalization(){EditorApplication.delayCall+=Requested;}
    private static void Requested()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(File.Exists(Folder+"/warning-ring.request")){File.Delete(Folder+"/warning-ring.request");WarningRing();}
        if(File.Exists(Folder+"/details.request")){File.Delete(Folder+"/details.request");Details();}
        if(File.Exists(Folder+"/build.request")){File.Delete(Folder+"/build.request");Build();}
        if(File.Exists(Folder+"/target-layers.request"))
        {
            File.Delete(Folder+"/target-layers.request");
            foreach(string file in Directory.GetFiles(RadicalHighExpansionBuilder.Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")||p.Contains("Military")))
            {
                string path=file.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(path);
                try{foreach(var target in root.GetComponentsInChildren<HomingTarget>())target.gameObject.layer=LayerMask.NameToLayer("Homing");PrefabUtility.SaveAsPrefabAsset(root,path);}
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        }
        if(File.Exists(Folder+"/validation-player.request"))
        {
            File.Delete(Folder+"/validation-player.request");var root=GameObject.Find("RadicalHigh Encounters");
            if(!root.GetComponent<RadicalHighDevelopmentMetrics>())root.AddComponent<RadicalHighDevelopmentMetrics>();
            EditorSceneManager.MarkSceneDirty(root.scene);EditorSceneManager.SaveScene(root.scene);
        }
        if(File.Exists(Folder+"/cleanup-unused.request"))
        {
            File.Delete(Folder+"/cleanup-unused.request");
            const string path="Assets/Source/Code/Gameplay/CommonObjects/PhysicsObjects/RadicalHighRuntimeBatching.cs";
            if(File.Exists(path)){File.Copy(path,Folder+"/runtime-batching-experiment.cs.txt",true);AssetDatabase.DeleteAsset(path);}
        }
    }
    [MenuItem("Surge Engine/Radical Highway/Expansion/Polish signs and vehicle audio")]
    public static void Details()
    {
        var roads=Object.FindAnyObjectByType<RadicalHighRoadNetwork>();
        var city=GameObject.Find("RadicalHigh Supplied City");int count=0;
        foreach(var sign in city.GetComponentsInChildren<MeshFilter>().Where(f=>f.name.StartsWith("Supplied illuminated sign")))
        {
            var building=sign.transform.parent.GetComponent<BoxCollider>().bounds;
            int index=roads.Nearest(building.center,out float distance,out _);var nearest=roads.sectors[index].Sample(distance,out _);
            var delta=nearest-building.center;Vector3 outward=Mathf.Abs(delta.x)/building.extents.x>Mathf.Abs(delta.z)/building.extents.z?new Vector3(Mathf.Sign(delta.x),0,0):new Vector3(0,0,Mathf.Sign(delta.z));
            var mesh=sign.sharedMesh;var vertices=mesh.vertices;var uv=mesh.uv;var triangles=mesh.triangles;float area=0;Quaternion source=Quaternion.identity;
            for(int i=0;i<triangles.Length;i+=3)
            {
                int a=triangles[i],b=triangles[i+1],c=triangles[i+2];var e1=vertices[b]-vertices[a];var e2=vertices[c]-vertices[a];float size=Vector3.Cross(e1,e2).sqrMagnitude;
                var t1=uv[b]-uv[a];var t2=uv[c]-uv[a];float determinant=t1.x*t2.y-t1.y*t2.x;if(size<=area||Mathf.Abs(determinant)<.000001f)continue;
                var tangent=(e1*t2.y-e2*t1.y)/determinant;var bitangent=(-e1*t2.x+e2*t1.x)/determinant;
                if(Vector3.Cross(tangent,bitangent).sqrMagnitude<.000001f)continue;
                source=Quaternion.LookRotation(Vector3.Cross(tangent,bitangent),bitangent);area=size;
            }
            var right=Vector3.Cross(outward,Vector3.up);sign.transform.rotation=Quaternion.LookRotation(Vector3.Cross(right,Vector3.up),Vector3.up)*Quaternion.Inverse(source);
            var bounds=RadicalHighExpansionBuilder.BoundsOf(sign.gameObject);
            var target=building.center+Vector3.Scale(outward,building.extents+Vector3.one*.3f);target.y=Mathf.Clamp(nearest.y+8,building.min.y+4,building.max.y-4);
            sign.transform.position+=target-bounds.center;
            foreach(var material in sign.GetComponent<Renderer>().sharedMaterials)
            {material.SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(material);EditorUtility.SetDirty(material);}
            count++;
        }
        foreach(string file in Directory.GetFiles(RadicalHighExpansionBuilder.Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")))
        {
            string path=file.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var agent=root.GetComponent<RadicalHighTrafficAgent>();agent.engine=root.GetComponents<AudioSource>().FirstOrDefault(a=>a.clip&&a.clip.name=="Vehicle Engine");
                if(agent.police)
                {
                    var audio=root.AddComponent<AudioSource>();audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Scenes/Stages/radical highway/Tire Skid.wav");audio.playOnAwake=false;audio.loop=true;audio.spatialBlend=1;audio.volume=.07f;audio.maxDistance=60;audio.minDistance=4;agent.skidAudio=audio;
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(city.scene);EditorSceneManager.SaveScene(city.scene);File.WriteAllText(Folder+"/details-applied.txt","Signs oriented from UV axes to face nearby existing roads, without mirroring. Count="+count+". Vehicle engine pitch and skid audio integrated.");
    }
    [MenuItem("Surge Engine/Radical Highway/Expansion/Build validation player")]
    public static void Build()
    {
        var options=new BuildPlayerOptions{scenes=new[]{"Assets/Source/Scenes/Stages/radicalHigh.unity"},locationPathName=Folder+"/Player/RadicalHigh.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development};
        var report=BuildPipeline.BuildPlayer(options);File.WriteAllText(Folder+"/build-result.txt",report.summary.result+" errors="+report.summary.totalErrors+" warnings="+report.summary.totalWarnings+" bytes="+report.summary.totalSize+" time="+report.summary.totalTime);
    }
    private static void WarningRing()
    {
        const int segments=64;var vertices=new Vector3[segments*2];var triangles=new int[segments*6];
        for(int i=0;i<segments;i++)
        {
            float angle=i*Mathf.PI*2/segments;var direction=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
            vertices[i*2]=direction*.44f;vertices[i*2+1]=direction*.5f;
            int a=i*2,b=a+1,c=((i+1)%segments)*2,d=c+1,t=i*6;
            triangles[t]=a;triangles[t+1]=c;triangles[t+2]=b;triangles[t+3]=b;triangles[t+4]=c;triangles[t+5]=d;
        }
        var mesh=new Mesh{name="Arcade impact warning ring"};mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,"Assets/Source/Models/Props/RadicalHigh_WarningRing.asset");
        string path=RadicalHighExpansionBuilder.Prefabs+"Arcade Air Hazard.prefab";var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            var warning=root.GetComponent<RadicalHighArcadeHazard>().warning;warning.GetComponent<MeshFilter>().sharedMesh=mesh;
            var mat=warning.GetComponent<Renderer>().sharedMaterial;mat.SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(mat);EditorUtility.SetDirty(mat);
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
        AssetDatabase.SaveAssets();
    }
}
