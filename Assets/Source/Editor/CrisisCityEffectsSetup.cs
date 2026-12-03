using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Player;

[InitializeOnLoad]
public static class CrisisCityEffectsSetup
{
    const string Folder="Backups/CrisisEffects_20261030";
    static CrisisCityEffectsSetup(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/setup.request"))return;
        try{File.Delete(Folder+"/setup.request");}catch(IOException){return;}
        try{Build();}catch(Exception e){File.WriteAllText(Folder+"/result.txt",e.ToString());Debug.LogException(e);}
    }
    static void Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(!scene.path.EndsWith("/jefe.unity"))throw new InvalidOperationException("Open jefe first");
        EditorSceneManager.SaveScene(scene,Folder+"/live-backup.unity",true);
        var root=GameObject.Find("Crisis City Silver Battle");if(!root)throw new InvalidOperationException("Imported city missing");
        var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Source/Shaders/CrisisCity/AnimatedLava.shadergraph");
        if(!shader)throw new InvalidOperationException("Lava graph not imported");
        string path="Assets/Source/Shaders/CrisisCity/AnimatedLava.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        mat.SetTexture("_MainTex",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Source/Models/CrisisCity/textures/bsl_lava01_baseColor.png"));
        mat.SetVector("_Offset",new Vector4(.025f,.012f,0,0));mat.SetFloat("_ColorMultiply",3f);
        var effects=root.transform.Find("Volcanic Effects");
        if(!effects){effects=new GameObject("Volcanic Effects").transform;effects.SetParent(root.transform,true);}
        int lava=0,fire=0,collision=0;
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
        {
            bool isLava=r.name.ToLowerInvariant().Contains("lava")||r.sharedMaterials.Any(m=>m&&m.name.ToLowerInvariant().Contains("lava"));
            if(isLava)
            {
                var materials=r.sharedMaterials;for(int i=0;i<materials.Length;i++)if(materials[i]&&materials[i].name.ToLowerInvariant().Contains("lava"))materials[i]=mat;r.sharedMaterials=materials;
                var bounds=r.bounds;string key="Lava "+lava++;
                if(!effects.Find(key))
                {
                    var zone=new GameObject(key);zone.transform.SetParent(effects,true);zone.transform.position=bounds.center;
                    var box=zone.AddComponent<BoxCollider>();box.isTrigger=true;box.size=new Vector3(bounds.size.x,Mathf.Max(1,bounds.size.y),bounds.size.z);zone.AddComponent<PlayerDamageObject>();
                    Smoke(zone.transform,bounds.center+Vector3.up,Color.gray,Mathf.Clamp(bounds.size.magnitude*.015f,1,8),false);
                }
            }
            string n=r.name.ToLowerInvariant();
            if(!isLava&&!r.GetComponent<Collider>()&&(n.Contains("wall")||n.Contains("rail")||n.Contains("metal")||n.Contains("rock")))
            {var mesh=r.GetComponent<MeshFilter>();if(mesh&&mesh.sharedMesh){var c=r.gameObject.AddComponent<MeshCollider>();c.sharedMesh=mesh.sharedMesh;collision++;}}
            if(fire<12&&n.Contains("buildings")&&r.bounds.size.y>15)
            {
                string key="Building Fire "+fire++;
                if(effects.Find(key))continue;
                var f=new GameObject(key).transform;f.SetParent(effects,true);
                var p=r.bounds.center+Vector3.up*r.bounds.extents.y;
                Smoke(f,p,new Color(1,.15f,.015f,.8f),3+(fire%3),true);
                Smoke(f,p+Vector3.up*4,new Color(.08f,.07f,.06f,.35f),6,false);
                if(fire<=3){var l=new GameObject("Warm glow").AddComponent<Light>();l.transform.SetParent(f,true);l.transform.position=p;l.type=LightType.Point;l.color=new Color(1,.2f,.02f);l.intensity=8;l.range=25;l.shadows=LightShadows.None;}
            }
        }
        EditorUtility.SetDirty(mat);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        File.WriteAllText(Folder+"/result.txt",$"Saved jefe. Lava surfaces={lava}, building fire sites={fire}, added collision meshes={collision}. Play verification pending.");
    }
    static void Smoke(Transform parent,Vector3 at,Color color,float size,bool flame)
    {
        var go=new GameObject(flame?"Flames":"Rising vapor");go.transform.SetParent(parent,true);go.transform.position=at;go.transform.rotation=Quaternion.Euler(-90,0,0);
        var ps=go.AddComponent<ParticleSystem>();var main=ps.main;main.startLifetime=flame?2:7;main.startSpeed=flame?3:1.5f;main.startSize=new ParticleSystem.MinMaxCurve(size*.3f,size);main.startColor=color;main.maxParticles=flame?60:35;main.simulationSpace=ParticleSystemSimulationSpace.World;main.cullingMode=ParticleSystemCullingMode.Automatic;
        var emission=ps.emission;emission.rateOverTime=flame?20:4;
        var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=12;shape.radius=size;
        var noise=ps.noise;noise.enabled=true;noise.strength=.5f;noise.frequency=.2f;
        var over=ps.colorOverLifetime;over.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(color,0),new GradientColorKey(flame?Color.red:color,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(color.a,.15f),new GradientAlphaKey(0,1)});over.color=gradient;
        var renderer=go.GetComponent<ParticleSystemRenderer>();
        var material=AssetDatabase.FindAssets("t:Material",new[]{"Assets/Source"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.IndexOf(flame?"fire":"smoke",StringComparison.OrdinalIgnoreCase)>=0).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault();
        if(material)renderer.sharedMaterial=material;
    }
}


