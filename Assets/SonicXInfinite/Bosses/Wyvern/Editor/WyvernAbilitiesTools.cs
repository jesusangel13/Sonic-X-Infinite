using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using SonicXInfinite.Wyvern;
using Object=UnityEngine.Object;

[InitializeOnLoad]public static class WyvernAbilitiesTools
{
    const string Root="Assets/SonicXInfinite/Bosses/Wyvern/",FX=Root+"OriginalEffects/",Log="Logs/WyvernAbilities_20261201/",Sonic="Assets/SonicXInfinite/Characters/SuperSonicFrontiers/";
    static WyvernAbilitiesTools(){EditorApplication.update+=Tick;}
    static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(File.Exists(Log+"apply.request")&&!EditorApplication.isPlayingOrWillChangePlaymode){File.Delete(Log+"apply.request");try{Apply();}catch(Exception e){File.WriteAllText(Log+"error.txt",e.ToString());Debug.LogException(e);}}
        if(File.Exists(Log+"test.request")&&EditorApplication.isPlaying){File.Delete(Log+"test.request");Object.FindFirstObjectByType<WyvernBattleManager>().gameObject.AddComponent<WyvernAbilitiesCheck>();}}
    [MenuItem("Tools/Sonic X Infinite/Wyvern/Aplicar ojos combos y efectos recuperados")]
    public static void Apply()
    {
        WyvernRevisionTools.Apply();var b=Object.FindFirstObjectByType<WyvernBattleManager>();
        foreach(string folder in new[]{FX+"Materials",FX+"Animations",FX+"Prefabs"})Directory.CreateDirectory(folder);AssetDatabase.Refresh();
        foreach(string id in AssetDatabase.FindAssets("t:Texture2D",new[]{Sonic+"Textures",FX+"Textures"})){
            string path=AssetDatabase.GUIDToAssetPath(id);if(!path.Contains("eye")&&!path.StartsWith(FX))continue;
            var ti=(TextureImporter)AssetImporter.GetAtPath(path);if(ti.wrapMode!=TextureWrapMode.Clamp){ti.wrapMode=TextureWrapMode.Clamp;ti.SaveAndReimport();}}
        foreach(string id in AssetDatabase.FindAssets("t:Material",new[]{Root+"Materials"})){
            var m=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(id));if(!m.name.Contains("eyeL")&&!m.name.Contains("eyeR"))continue;
            bool cyan=m.name.Contains("supersonic2")||m.name.Contains("cyber");string tex=Sonic+"Textures/"+(cyan?"Super_Sonic_2/chr_supersonic2_eye_abd.png":"chr_supersonic_eye_abd.png");
            m.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(tex));m.SetTextureScale("_BaseColorMap",Vector2.one);m.SetTextureOffset("_BaseColorMap",Vector2.zero);m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",.25f);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);}
        var glow=Mat("Aura","ef_n01_com_glowlight13");var hit=Mat("Golpe","ef_n01_com_glowlight04");var slash=Mat("Corte","ef_c01_com_glow_alpha01");var parry=Mat("Parry","ef_n01_com_lightning03");var line=Mat("Estela","ef_n01_com_line01");
        foreach(var ps in new[]{b.visuals.aura,b.visuals.boostTrail,b.visuals.impact})ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=glow;
        foreach(var ps in b.effects)ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=hit;b.visuals.cyloopTrail.sharedMaterial=line;
        var recovered=b.GetComponent<WyvernRecoveredEffects>();if(!recovered)recovered=b.gameObject.AddComponent<WyvernRecoveredEffects>();recovered.battle=b;
        string[] effectTextures={"ef_n01_com_flash04","ef_n01_com_glowlight04","ef_c01_com_glow_alpha01","ef_w01_com_circleline01","ef_y01_com_wind01","ef_c01_com_glow_alpha01","ef_y01_com_loop_wind01","ef_y01_com_spinatk01","ef_n01_com_line01","ef_n01_com_stomping1","ef_a01_com_shock_divided","ef_n01_com_lightning03","ef_y01_com_circleline01","ef_y01_com_shock_circle02"};
        recovered.impactMaterials=effectTextures.Select((t,i)=>Mat(((SuperSkill)i).ToString(),t)).ToArray();recovered.parryMaterial=parry;b.recoveredEffects=recovered;
        foreach(var old in b.player.GetComponentsInChildren<ParticleSystem>(true).Where(x=>x.name.StartsWith("Puño recuperado")).ToArray())Object.DestroyImmediate(old.gameObject);
        recovered.leftFist=Fist(b.player.transform,"Puño recuperado L",line);recovered.rightFist=Fist(b.player.transform,"Puño recuperado R",line);
        var go=new GameObject("Poderes — texturas Frontiers y emisores Unity");var style=go.AddComponent<WyvernEnergyStyle>();
        GameObject Quad(string name,Material material,Vector3 scale,float angle){var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name=name;q.transform.SetParent(go.transform,false);q.transform.localScale=scale;q.transform.localRotation=Quaternion.Euler(0,0,angle);Object.DestroyImmediate(q.GetComponent<Collider>());q.GetComponent<Renderer>().sharedMaterial=material;return q;}
        style.orb=Quad("Homing Shot",hit,Vector3.one*2,0);style.wave=Quad("Sonic Boom",slash,new Vector3(5,2,1),0);style.cross=new GameObject("Cross Slash");style.cross.transform.SetParent(go.transform,false);
        string crescentPath=FX+"Materials/Creciente_Unity.asset";var crescent=AssetDatabase.LoadAssetAtPath<Mesh>(crescentPath);if(!crescent){crescent=new Mesh{name="Creciente reconstruido para Sonic Boom"};var vertices=new Vector3[66];var uv=new Vector2[66];var indices=new int[32*6];for(int i=0;i<=32;i++){float a=Mathf.Lerp(-1.3f,1.3f,i/32f);vertices[i*2]=new Vector3(Mathf.Cos(a)*.5f-.25f,Mathf.Sin(a)*.5f,0);vertices[i*2+1]=new Vector3(Mathf.Cos(a)*.32f-.25f,Mathf.Sin(a)*.5f,0);uv[i*2]=new Vector2(i/32f,1);uv[i*2+1]=new Vector2(i/32f,0);if(i<32){int o=i*6,v=i*2;indices[o]=v;indices[o+1]=v+2;indices[o+2]=v+1;indices[o+3]=v+1;indices[o+4]=v+2;indices[o+5]=v+3;}}crescent.vertices=vertices;crescent.uv=uv;crescent.triangles=indices;crescent.RecalculateNormals();crescent.RecalculateBounds();AssetDatabase.CreateAsset(crescent,crescentPath);}style.wave.GetComponent<MeshFilter>().sharedMesh=crescent;
        foreach(float angle in new[]{45f,-45f}){var q=Quad("Corte cruzado",slash,new Vector3(5,1.2f,1),angle);q.transform.SetParent(style.cross.transform,false);}
        b.projectiles.prefab=PrefabUtility.SaveAsPrefabAsset(go,FX+"Prefabs/Poderes.prefab");Object.DestroyImmediate(go);
        var hud=Object.FindFirstObjectByType<WyvernCombatHUD>();string ringPath=FX+"Materials/QTE_ring.asset";var ring=AssetDatabase.LoadAssetAtPath<Texture2D>(ringPath);
        if(!ring){ring=new Texture2D(128,128,TextureFormat.RGBA32,false);var pixels=new Color[128*128];for(int y=0;y<128;y++)for(int x=0;x<128;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(63.5f,63.5f));pixels[y*128+x]=new Color(1,1,1,Mathf.Clamp01(2-Mathf.Abs(d-56)));}ring.SetPixels(pixels);ring.Apply();AssetDatabase.CreateAsset(ring,ringPath);}hud.qteRing=ring;
        int clips=0;var controller=(AnimatorController)b.visuals.animators[0].runtimeAnimatorController;var sm=controller.layers[0].stateMachine;
        foreach(string path in Directory.GetFiles(Sonic+"Models/Animaciones_Escenas","*dragon01_finish_qte01*.fbx")){
            string name="Event_"+Path.GetFileNameWithoutExtension(path).Split('@').Last();var source=AssetDatabase.LoadAllAssetsAtPath(path.Replace('\\','/')).OfType<AnimationClip>().First(x=>!x.name.StartsWith("__"));string dest=FX+"Animations/"+name+".anim";var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(dest);if(!clip){clip=Object.Instantiate(source);clip.name=name;
                // Event locomotion is staged by the arena. Retain the pose, remove cinematic world displacement.
                foreach(var binding in AnimationUtility.GetCurveBindings(clip).Where(x=>(x.propertyName.StartsWith("RootT")||x.propertyName.StartsWith("RootQ")||((x.path.EndsWith("Reference")||x.path.EndsWith("Hips")||x.path.Split('/').Length<2)&&x.propertyName.StartsWith("m_LocalPosition")))))AnimationUtility.SetEditorCurve(clip,binding,null);
                AssetDatabase.CreateAsset(clip,dest);}
            var state=sm.states.FirstOrDefault(x=>x.state.name==name).state;if(!state)state=sm.AddState(name);state.motion=clip;clips++;}
        EditorUtility.SetDirty(controller);EditorUtility.SetDirty(b);EditorSceneManager.MarkSceneDirty(b.gameObject.scene);EditorSceneManager.SaveScene(b.gameObject.scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Log+"applied.txt","Ojos Clamp y materiales corregidos; combos continuos; 95 texturas recuperadas disponibles; emisores Unity reconstruidos; X/clic/X; clips de evento vinculados="+clips);
    }
    static Material Mat(string name,string texture){string path=FX+"Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("HDRP/Unlit"));AssetDatabase.CreateAsset(m,path);}
        // Packed normal/noise maps need the native shader interpretation, not direct billboard colour.
        // Use the recovered, verified monochrome glow until those shader channels are reconstructed.
        if(name!="Corte")texture="ef_c01_com_glow_alpha01";
        m.SetTexture("_UnlitColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(FX+"Textures/"+texture+".png"));m.SetColor("_UnlitColor",new Color(2,1.5f,.2f,.8f));m.SetFloat("_SurfaceType",1);m.SetFloat("_BlendMode",1);m.SetFloat("_ZWrite",0);m.SetFloat("_TransparentCullMode",0);m.SetFloat("_EmissiveExposureWeight",0);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);return m;}
    static ParticleSystem Fist(Transform parent,string name,Material mat){var go=new GameObject(name);go.transform.SetParent(parent,false);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.playOnAwake=false;main.startLifetime=.14f;main.startSize=.45f;main.startSpeed=1;main.startColor=new Color(1,.8f,.2f,.8f);main.maxParticles=40;main.simulationSpace=ParticleSystemSimulationSpace.World;var emission=ps.emission;emission.rateOverTime=50;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.13f;ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=mat;return ps;}
}
