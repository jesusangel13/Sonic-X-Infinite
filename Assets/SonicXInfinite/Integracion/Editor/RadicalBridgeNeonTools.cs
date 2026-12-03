using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RadicalBridgeNeonTools
{
    const string Dir="Logs/RadicalBridgeNeon_20261126/";
    static RadicalBridgeNeonTools(){EditorApplication.update+=Tick;}
    static void Apply()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Source/Scenes/Stages/radicalHigh.unity"||scene.isDirty)throw new Exception("Save the main Radical Highway scene before lighting setup.");
        var renderers=UnityEngine.Object.FindObjectsByType<Renderer>().Where(r=>r.enabled).ToArray();
        var tunnel=renderers.Single(r=>r.name=="RH1_00389_w06a10_s15_tunnel01");
        var gate=renderers.Single(r=>r.name=="RH1_00350_w06a10_s15_course01");
        var root=GameObject.Find("Radical Highway — neón del puente");if(root)throw new Exception("Lighting already applied; refusing to duplicate.");
        root=new GameObject("Radical Highway — neón del puente");
        const string folder="Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Materials/BridgeNeon/";
        Directory.CreateDirectory(folder);
        int slots=0;
        foreach(var renderer in renderers.Where(r=>r==tunnel||(Mathf.Abs(r.bounds.center.x)<22&&r.bounds.center.z>110&&r.bounds.center.z<215&&r.bounds.center.y>35&&r.bounds.center.y<90)))
        {
            var materials=renderer.sharedMaterials;
            for(int i=0;i<materials.Length;i++)
            {
                var original=materials[i];if(!original||!original.HasProperty("_EmissiveColorMap")||!original.GetTexture("_EmissiveColorMap"))continue;
                if(!(original.name.Contains("tunnel")||original.name.Contains("arrow_a")||original.name.Contains("tollgate")||original.name.Contains("lamp_a")))continue;
                string path=folder+original.name+"_Neon.mat";
                var material=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!material){material=new Material(original);AssetDatabase.CreateAsset(material,path);}
                material.SetColor("_EmissiveColor",Color.white*(original.name.Contains("arrow_a")?28:12));
                material.SetFloat("_UseEmissiveIntensity",0);material.SetFloat("_EmissiveExposureWeight",.35f);material.EnableKeyword("_EMISSIVE_COLOR_MAP");
                EditorUtility.SetDirty(material);materials[i]=material;slots++;
            }
            renderer.sharedMaterials=materials;
        }
        var b=tunnel.bounds;var warm=new Color(1,.65f,.3f);var cyan=new Color(.12f,.65f,1);var purple=new Color(.62f,.16f,1);
        for(int i=0;i<3;i++)AddLight(root.transform,"Interior cálido "+i,new Vector3(b.center.x,b.max.y-3,Mathf.Lerp(b.min.z,b.max.z,(i+1)/4f)),warm,900,13);
        for(int i=0;i<2;i++)AddLight(root.transform,"Entrada azul "+i,new Vector3(b.center.x+(i==0?-1:1)*b.extents.x*.65f,b.center.y+1.5f,b.min.z+2),cyan,450,10);
        var g=gate.bounds;
        var spot=AddLight(root.transform,"Foco sobre el acceso",new Vector3(g.center.x,g.max.y+1,g.min.z-2),new Color(.7f,.82f,1),1600,26);
        spot.type=LightType.Spot;spot.spotAngle=85;spot.transform.rotation=Quaternion.LookRotation(Vector3.down,Vector3.forward);
        AddLight(root.transform,"Paneles violetas",new Vector3(g.center.x,g.min.y+g.size.y*.3f,g.min.z-2),purple,450,13);
        foreach(var lamp in renderers.Where(r=>r.name.Contains("w06_ds_lamp_a_ins")&&r.bounds.center.z>140&&r.bounds.center.z<180&&Mathf.Abs(r.bounds.center.x)<15))AddLight(root.transform,"Baliza del peaje",lamp.bounds.center+Vector3.down*.5f,new Color(1,.22f,.08f),250,7);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Dir+"applied.json",JsonConvert.SerializeObject(new{scene=scene.path,emissiveSlots=slots,lights=root.GetComponentsInChildren<Light>().Length,tunnel=tunnel.name,panels="Existing original purple dotted-arrow emission maps; materials cloned for this area only."},Formatting.Indented));
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(b.center.x,b.center.y+2,b.min.z+4),Quaternion.Euler(-8,0,0),5);
    }
    static Light AddLight(Transform parent,string name,Vector3 position,Color color,float intensity,float range)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.position=position;
        var light=go.AddComponent<Light>();light.type=LightType.Point;light.color=color;light.lightUnit=LightUnit.Candela;light.intensity=intensity;light.range=range;light.shadows=LightShadows.None;
        go.AddComponent<HDAdditionalLightData>();return light;
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||(!File.Exists(Dir+"audit.request")&&!File.Exists(Dir+"apply.request")))return;
        if(File.Exists(Dir+"apply.request")){File.Delete(Dir+"apply.request");try{Apply();}catch(Exception e){File.WriteAllText(Dir+"error.txt",e.ToString());}return;}
        File.Delete(Dir+"audit.request");
        try
        {
            if(SceneManager.GetActiveScene().path!="Assets/Source/Scenes/Stages/radicalHigh.unity")throw new Exception("Main Radical Highway scene must be active.");
            var rows=UnityEngine.Object.FindObjectsByType<Renderer>().Where(r=>r.enabled&&(r.name.IndexOf("peage",StringComparison.OrdinalIgnoreCase)>=0||r.name.IndexOf("tunnel",StringComparison.OrdinalIgnoreCase)>=0||r.name.IndexOf("bridge",StringComparison.OrdinalIgnoreCase)>=0||r.name.IndexOf("panel",StringComparison.OrdinalIgnoreCase)>=0||r.name.IndexOf("frame",StringComparison.OrdinalIgnoreCase)>=0||r.name.IndexOf("search",StringComparison.OrdinalIgnoreCase)>=0||(Mathf.Abs(r.bounds.center.x)<20&&r.bounds.center.z>100&&r.bounds.center.z<215&&r.bounds.center.y>35&&r.bounds.center.y<90))).Select(r=>new{name=r.name,position=r.transform.position.ToString("F3"),rotation=r.transform.eulerAngles.ToString("F3"),center=r.bounds.center.ToString("F3"),size=r.bounds.size.ToString("F3"),materials=r.sharedMaterials.Select(m=>m?new{name=m.name,path=AssetDatabase.GetAssetPath(m),texture=m.mainTexture?AssetDatabase.GetAssetPath(m.mainTexture):null}:null)});
            File.WriteAllText(Dir+"audit.json",JsonConvert.SerializeObject(rows,Formatting.Indented));
        }
        catch(Exception e){File.WriteAllText(Dir+"error.txt",e.ToString());}
    }
}



