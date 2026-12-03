using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class RadicalHighExpansionBuilder
{
    public const string Reports="Backups/RadicalHigh_20261015_before_expansion";
    public const string Props="Assets/Source/Models/Props/";
    public const string Prefabs="Assets/Source/Prefabs/HE1/Common/RadicalHigh/";
    public const string Skyline=Props+"low_poly_night_city_building_skyline/";
    public const string Signs=Props+"taiwan_style_signboard_lowpoly/";
    static RadicalHighExpansionBuilder(){EditorApplication.delayCall+=Requested;}
    private static void Requested()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(File.Exists(Reports+"/import.request")){File.Delete(Reports+"/import.request");Import();}
        if(File.Exists(Reports+"/city.request")){File.Delete(Reports+"/city.request");City();}
        if(File.Exists(Reports+"/fit-city.request")){File.Delete(Reports+"/fit-city.request");FitCity();}
    }
    private static string Safe(string name)=>Regex.Replace(name,@"[^\w.-]","_");
    private static string Key(string name)=>Regex.Replace(name.ToLowerInvariant(),@"[^a-z0-9]","");
    public static Bounds BoundsOf(GameObject root)
    {
        Bounds bounds=default;bool first=true;
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
        {
            var b=filter.sharedMesh.bounds;
            for(int i=0;i<8;i++)
            {
                var p=filter.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);
            }
        }
        foreach(var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var b=skin.localBounds;
            for(int i=0;i<8;i++)
            {
                var p=skin.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);
            }
        }
        return bounds;
    }
    public static void FitCity()
    {
        var parent=GameObject.Find("RadicalHigh Supplied City");if(!parent)return;
        var text=new StringBuilder();
        foreach(Transform tower in parent.transform)
        {
            var collision=tower.GetComponent<BoxCollider>();var target=new Bounds(collision.center,collision.size);
            var visual=tower.GetChild(0);visual.localScale=Vector3.one;visual.localPosition=Vector3.zero;
            var fit=new GameObject("Model Fit").transform;fit.SetParent(tower,false);visual.SetParent(fit,false);
            var b=BoundsOf(visual.gameObject);fit.localScale=new Vector3(target.size.x*.96f/b.size.x,target.size.y/b.size.y,target.size.z*.96f/b.size.z);
            b=BoundsOf(visual.gameObject);fit.position+=new Vector3(target.center.x,target.min.y,target.center.z)-new Vector3(b.center.x,b.min.y,b.center.z);
            PrefabUtility.RecordPrefabInstancePropertyModifications(visual);
            var lod=tower.GetComponent<LODGroup>();lod.RecalculateBounds();
            text.AppendLine(tower.name+" target="+target+" result="+BoundsOf(visual.gameObject));
        }
        EditorSceneManager.MarkSceneDirty(parent.scene);EditorSceneManager.SaveScene(parent.scene);File.WriteAllText(Reports+"/city-fit.txt",text.ToString());
    }
    [MenuItem("Surge Engine/Radical Highway/Expansion/Import supplied materials")]
    public static void Import()
    {
        var report=new StringBuilder();
        var folders=Directory.GetDirectories(Props).Where(d=>File.Exists(d+"/scene.gltf")).Concat(new[]{"Assets/Source/Models/Props/2012_lexus_lfa_-_patrol","Assets/Source/Models/Props/helicopter_military"});
        foreach(var directory in folders)
        {
            string folder=directory.Replace('\\','/')+"/";
            var gltf=JObject.Parse(File.ReadAllText(folder+"scene.gltf"));
            Texture2D Texture(JToken token)
            {
                if(token==null)return null;
                int image=(int)gltf["textures"][(int)token["index"]]["source"];
                return AssetDatabase.LoadAssetAtPath<Texture2D>(folder+Uri.UnescapeDataString((string)gltf["images"][image]["uri"]));
            }
            foreach(string path in Directory.GetFiles(folder+"textures").Where(p=>!p.EndsWith(".meta")))
            {
                var importer=AssetImporter.GetAtPath(path.Replace('\\','/')) as TextureImporter;if(!importer)continue;
                bool normal=Path.GetFileName(path).Contains("normal");bool linear=normal||path.Contains("metallicRoughness")||path.Contains("HDRPMask");
                bool change=importer.maxTextureSize>2048||importer.sRGBTexture==linear||(normal&&importer.textureType!=TextureImporterType.NormalMap);
                if(!change)continue;
                importer.maxTextureSize=Math.Min(importer.maxTextureSize,2048);importer.sRGBTexture=!linear;
                if(normal)importer.textureType=TextureImporterType.NormalMap;
                importer.SaveAndReimport();
            }
            var materials=new Dictionary<string,Material>();
            foreach(var source in gltf["materials"])
            {
                string name=(string)source["name"];string path=folder+Safe(name)+"_HDRP.mat";
                var material=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!material){material=new Material(Shader.Find("HDRP/Lit")){name=name,enableInstancing=true};AssetDatabase.CreateAsset(material,path);}
                var pbr=source["pbrMetallicRoughness"];
                var color=pbr?["baseColorFactor"] as JArray;
                material.SetColor("_BaseColor",color!=null?new Color((float)color[0],(float)color[1],(float)color[2],(float)color[3]):Color.white);
                material.SetTexture("_BaseColorMap",Texture(pbr?["baseColorTexture"]));
                material.SetFloat("_Metallic",(float?)pbr?["metallicFactor"]??0);
                material.SetFloat("_Smoothness",1-((float?)pbr?["roughnessFactor"]??.65f));
                var normal=Texture(source["normalTexture"]);material.SetTexture("_NormalMap",normal);
                var orm=Texture(pbr?["metallicRoughnessTexture"]);
                if(orm){string mask=AssetDatabase.GetAssetPath(orm);mask=Path.ChangeExtension(mask,null)+"_HDRPMask.png";material.SetTexture("_MaskMap",AssetDatabase.LoadAssetAtPath<Texture2D>(mask));}
                var emission=Texture(source["emissiveTexture"]);material.SetTexture("_EmissiveColorMap",emission);
                var factor=source["emissiveFactor"] as JArray;
                var glow=factor!=null?new Color((float)factor[0],(float)factor[1],(float)factor[2]):Color.black;
                if(emission&&glow.maxColorComponent<.01f)glow=Color.white;
                material.SetColor("_EmissiveColor",glow*3);material.SetColor("_EmissiveColorLDR",glow);
                material.SetFloat("_DoubleSidedEnable",(bool?)source["doubleSided"]==true?1:0);
                if((string)source["alphaMode"]=="BLEND") {material.SetFloat("_SurfaceType",1);material.SetFloat("_BlendMode",0);material.SetFloat("_AlphaDstBlend",(float)BlendMode.OneMinusSrcAlpha);}
                HDMaterial.ValidateMaterial(material);EditorUtility.SetDirty(material);materials[Key(name)]=material;
            }
            foreach(string path in Directory.GetFiles(folder,"*.fbx"))
            {
                string assetPath=path.Replace('\\','/');
                if(Path.GetFileName(assetPath).StartsWith("Building_")){AssetDatabase.DeleteAsset(assetPath);continue;}
                var importer=AssetImporter.GetAtPath(assetPath) as ModelImporter;if(!importer)continue;
                var model=AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);if(!model)continue;
                foreach(var original in model.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())
                {
                    if(!materials.TryGetValue(Key(original.name),out var replacement))continue;
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),original.name),replacement);
                }
                importer.importCameras=false;importer.importLights=false;importer.importAnimation=false;importer.SaveAndReimport();
                model=AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                report.AppendLine(assetPath+" bounds="+BoundsOf(model)+" renderers="+model.GetComponentsInChildren<Renderer>().Length+" materials="+materials.Count);
                foreach(var filter in model.GetComponentsInChildren<MeshFilter>())report.AppendLine(" MESH "+filter.name+" "+filter.sharedMesh.bounds);
            }
        }
        AssetDatabase.SaveAssets();File.WriteAllText(Reports+"/import-results.txt",report.ToString());
    }
    [MenuItem("Surge Engine/Radical Highway/Expansion/Replace selected city buildings")]
    public static void City()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.name!="radicalHigh"||EditorApplication.isPlayingOrWillChangePlaymode||GameObject.Find("RadicalHigh Supplied City"))return;
        EditorSceneManager.SaveScene(scene,Reports+"/radicalHigh.before-city.unity",true);
        var map=GameObject.Find("Radical_Highway_Master");var originals=map.GetComponentsInChildren<MeshRenderer>(true);
        var models=Directory.GetFiles(Skyline,"Tower_*.fbx").OrderBy(p=>p).Select(p=>AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\','/'))).ToArray();
        var parent=new GameObject("RadicalHigh Supplied City");Undo.RegisterCreatedObjectUndo(parent,"Replace city buildings");
        var report=new StringBuilder();int count=0,hidden=0;
        foreach(var facade in originals.Where(r=>Regex.IsMatch(r.name,@"^(Expansion_)?Torre_\d+_Fachada$")))
        {
            var bounds=facade.bounds;string prefix=facade.name.Substring(0,facade.name.Length-"Fachada".Length);
            var tower=new GameObject("Night Tower "+count.ToString("D3"));tower.transform.SetParent(parent.transform,false);
            var visual=(GameObject)PrefabUtility.InstantiatePrefab(models[count%models.Length]);visual.transform.SetParent(tower.transform,false);
            var modelBounds=BoundsOf(visual);visual.transform.localScale=new Vector3(bounds.size.x*.96f/modelBounds.size.x,bounds.size.y/modelBounds.size.y,bounds.size.z*.96f/modelBounds.size.z);
            modelBounds=BoundsOf(visual);visual.transform.position+=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)-new Vector3(modelBounds.center.x,modelBounds.min.y,modelBounds.center.z);
            foreach(var renderer in visual.GetComponentsInChildren<Renderer>())GameObjectUtility.SetStaticEditorFlags(renderer.gameObject,StaticEditorFlags.BatchingStatic);
            var collision=tower.AddComponent<BoxCollider>();collision.center=bounds.center;collision.size=bounds.size;
            var lod=tower.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.003f,visual.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();
            foreach(var old in originals.Where(r=>r.name.StartsWith(prefix,StringComparison.Ordinal)))
            {Undo.RecordObject(old,"Replace building appearance");old.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(old);hidden++;}
            report.AppendLine(prefix+" -> "+models[count%models.Length].name+" originalBounds="+bounds);count++;
        }
        // Individual sign meshes are already separate objects in the supplied collection.
        var signModel=AssetDatabase.LoadAssetAtPath<GameObject>(Signs+"modelo1.fbx");
        var source=Object.Instantiate(signModel);source.hideFlags=HideFlags.HideAndDontSave;
        var pieces=source.GetComponentsInChildren<MeshFilter>().Where(f=>f.sharedMesh&&f.sharedMesh.vertexCount>12&&f.GetComponent<Renderer>()).ToArray();
        int signs=0;
        foreach(Transform tower in parent.transform)
        {
            if(signs>=96)break;var bounds=tower.GetComponent<BoxCollider>().bounds;if(Vector3.Distance(bounds.center,map.transform.position)>600)continue;
            var piece=pieces[signs%pieces.Length];var sign=new GameObject("Supplied illuminated sign "+signs);sign.transform.SetParent(tower,false);
            var filter=sign.AddComponent<MeshFilter>();filter.sharedMesh=piece.sharedMesh;
            var renderer=sign.AddComponent<MeshRenderer>();renderer.sharedMaterials=piece.GetComponent<Renderer>().sharedMaterials;
            sign.transform.rotation=piece.transform.rotation;var b=renderer.bounds;
            float scale=6/Mathf.Max(b.size.x,b.size.y,b.size.z);sign.transform.localScale=Vector3.one*scale;
            b=renderer.bounds;sign.transform.position+=new Vector3(bounds.center.x,bounds.max.y*.6f+bounds.min.y*.4f,bounds.min.z-1)-b.center;
            GameObjectUtility.SetStaticEditorFlags(sign,StaticEditorFlags.BatchingStatic);signs++;
        }
        Object.DestroyImmediate(source);
        File.WriteAllText(Reports+"/city-replacements.txt",$"Towers replaced={count}; original renderers preserved but hidden={hidden}; illuminated signs={signs}\n"+report);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    }
}
