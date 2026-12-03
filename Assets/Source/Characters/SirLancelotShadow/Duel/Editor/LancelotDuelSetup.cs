using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SirLancelotShadow.Boss;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class LancelotDuelSetup
{
    public const string Folder="Backups/LancelotDuel_20261109";
    public const string Scene="Assets/Source/Scenes/Stages/radicalHigh.unity";
    const string AssetsFolder="Assets/Source/Characters/SirLancelotShadow/Duel";
    static LancelotDuelSetup(){EditorApplication.update+=Tick;}
    static void Tick(){
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/setup.request"))return;
        File.Delete(Folder+"/setup.request");
        try{Setup();File.WriteAllText(Folder+"/setup.done","OK");}
        catch(Exception e){File.WriteAllText(Folder+"/setup.done",e.ToString());Debug.LogException(e);}
    }
    static AnimatorState AddPose(AnimatorStateMachine machine,string name,AnimationClip source,float time,LancelotBossEncounter boss){
        var path=AssetsFolder+"/"+name+".anim";
        var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if(!clip){
            var model=Object.Instantiate(boss.appearance.animator.gameObject);
            model.hideFlags=HideFlags.HideAndDontSave;model.GetComponent<Animator>().runtimeAnimatorController=null;
            source.SampleAnimation(model,time);
            clip=new AnimationClip{name=name+" · pose del clip original",frameRate=24};
            foreach(var bone in model.GetComponentsInChildren<Transform>(true)){
                if(bone==model.transform)continue;
                var relative=AnimationUtility.CalculateTransformPath(bone,model.transform);var p=bone.localPosition;var q=bone.localRotation;
                void Curve(string property,float value){AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(relative,typeof(Transform),property),AnimationCurve.Constant(0,1,value));}
                Curve("m_LocalPosition.x",p.x);Curve("m_LocalPosition.y",p.y);Curve("m_LocalPosition.z",p.z);
                Curve("m_LocalRotation.x",q.x);Curve("m_LocalRotation.y",q.y);Curve("m_LocalRotation.z",q.z);Curve("m_LocalRotation.w",q.w);
            }
            clip.EnsureQuaternionContinuity();AssetDatabase.CreateAsset(clip,path);Object.DestroyImmediate(model);
        }
        var state=machine.states.Select(s=>s.state).FirstOrDefault(s=>s.name==name)??machine.AddState(name);
        state.motion=clip;state.speed=1;state.writeDefaultValues=true;return state;
    }
    static float MeasureStride(LancelotBossEncounter boss,AnimationClip clip){
        var model=Object.Instantiate(boss.appearance.animator.gameObject);model.hideFlags=HideFlags.HideAndDontSave;
        model.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
        model.GetComponent<Animator>().runtimeAnimatorController=null;
        var feet=model.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="mixamorig:LeftFoot"||t.name=="mixamorig:RightFoot").ToArray();
        float accumulated=0;var prior=new Vector3[feet.Length];
        const int samples=120;
        for(int i=0;i<=samples;i++){
            clip.SampleAnimation(model,clip.length*i/samples);
            for(int f=0;f<feet.Length;f++){
                var current=feet[f].position;
                if(i>0&&current.z<prior[f].z)accumulated+=prior[f].z-current.z;
                prior[f]=current;
            }
        }
        Object.DestroyImmediate(model);
        // Each planted foot's rearward sweep measures distance per full gait cycle.
        return feet.Length==2?accumulated:0;
    }
    static float MeasureSole(LancelotBossEncounter boss,AnimationClip clip){
        var model=Object.Instantiate(boss.appearance.animator.gameObject);model.hideFlags=HideFlags.HideAndDontSave;
        model.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);model.GetComponent<Animator>().runtimeAnimatorController=null;clip.SampleAnimation(model,.5f);
        float sole=float.PositiveInfinity,foot=float.PositiveInfinity;int vertices=0;
        foreach(var bone in model.GetComponentsInChildren<Transform>(true))if(bone.name=="mixamorig:LeftFoot"||bone.name=="mixamorig:RightFoot")foot=Mathf.Min(foot,bone.position.y);
        foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
            var mesh=skin.sharedMesh;if(!mesh)continue;var bones=skin.bones;var weights=mesh.boneWeights;var points=mesh.vertices;var bind=mesh.bindposes;
            bool Foot(int index)=>index<bones.Length&&bones[index]&&(bones[index].name.Contains("Foot")||bones[index].name.Contains("Toe"));
            for(int v=0;v<weights.Length;v++){
                var w=weights[v];if(!((w.weight0>.25f&&Foot(w.boneIndex0))||(w.weight1>.25f&&Foot(w.boneIndex1))||(w.weight2>.25f&&Foot(w.boneIndex2))||(w.weight3>.25f&&Foot(w.boneIndex3))))continue;
                Vector3 value=Vector3.zero;void Apply(int index,float weight){if(weight>0&&index<bones.Length&&bones[index])value+=bones[index].localToWorldMatrix.MultiplyPoint3x4(bind[index].MultiplyPoint3x4(points[v]))*weight;}
                Apply(w.boneIndex0,w.weight0);Apply(w.boneIndex1,w.weight1);Apply(w.boneIndex2,w.weight2);Apply(w.boneIndex3,w.weight3);
                sole=Mathf.Min(sole,value.y);vertices++;
            }
        }
        float result=foot-sole;Object.DestroyImmediate(model);
        File.WriteAllText(Folder+"/sole-measurement.txt",$"Foot={foot}; sole={sole}; belowFootBone={result}; weightedVertices={vertices}");
        if(vertices==0||result<0||result>.4f)throw new Exception("Revisar medida de la suela: "+result);
        return result;
    }
    static Material Material(string name,Color color){
        var path=AssetsFolder+"/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(Shader.Find("HDRP/Unlit")){name=name};AssetDatabase.CreateAsset(mat,path);}
        mat.SetColor("_UnlitColor",color);mat.SetColor("_EmissiveColor",new Color(color.r,color.g,color.b)*1.5f);
        mat.SetFloat("_SurfaceType",1);mat.SetFloat("_BlendMode",0);HDMaterial.ValidateMaterial(mat);EditorUtility.SetDirty(mat);return mat;
    }
    static Material Distortion(){
        var path=AssetsFolder+"/RefraccionRadial.png";
        if(!File.Exists(path)){
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false,true);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                float dx=(x-31.5f)/31.5f,dy=(y-31.5f)/31.5f;float edge=Mathf.Clamp01(1-Mathf.Sqrt(dx*dx+dy*dy));
                texture.SetPixel(x,y,new Color(.5f+dx*edge*.12f,.5f+dy*edge*.12f,.02f*edge,edge));
            }
            texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.sRGBTexture=false;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
        }
        var material=Material("Distorsión Chaos",new Color(0,0,0,0));
        material.SetFloat("_DistortionEnable",1);material.SetFloat("_DistortionOnly",1);material.SetFloat("_DistortionScale",2);material.SetFloat("_DistortionBlurScale",.1f);
        material.SetTexture("_DistortionVectorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path));HDMaterial.ValidateMaterial(material);return material;
    }
    static ParticleSystem Effect(Transform parent,string name,Material bright,Material dark){
        var transform=parent.Find(name);if(!transform){transform=new GameObject(name).transform;transform.SetParent(parent,false);}
        ParticleSystem Part(Transform anchor,string label,Material material,bool shards){
            var child=anchor.Find(label);if(!child){child=new GameObject(label).transform;child.SetParent(anchor,false);}
            var ps=child.GetComponent<ParticleSystem>();if(!ps)ps=child.gameObject.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.playOnAwake=false;main.loop=false;main.duration=.8f;main.startLifetime=shards?.65f:.85f;main.startSpeed=shards?3:1;
            main.startSize=shards?.09f:.5f;main.maxParticles=shards?50:20;main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.startColor=Color.white;
            var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)(shards?42:16))});
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.45f;
            var alpha=ps.colorOverLifetime;alpha.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.9f,.12f),new GradientAlphaKey(0,1)});alpha.color=gradient;
            var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,.25f,1,shards?.1f:1.8f));
            var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.renderMode=shards?ParticleSystemRenderMode.Stretch:ParticleSystemRenderMode.Billboard;renderer.lengthScale=shards?1.8f:1;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            return ps;
        }
        var root=Part(transform,"Destellos",bright,true);Part(root.transform,"Humo oscuro",dark,false);
        var distortion=Part(root.transform,"Onda de distorsión",Distortion(),false);
        var dm=distortion.main;dm.startLifetime=.45f;dm.startSpeed=0;dm.startSize=2.5f;dm.maxParticles=1;
        var de=distortion.emission;de.SetBursts(new[]{new ParticleSystem.Burst(0,1)});
        return root;
    }
    [MenuItem("Sir Lancelot/Duelo/Configurar duelo sin QTE")]
    public static void Setup(){
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty && !(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path==Scene && File.Exists(Folder+"/setup.done") && File.ReadAllText(Folder+"/setup.done").Contains("MissingComponentException")))throw new Exception("La escena tiene cambios sin guardar.");
        EditorSceneManager.OpenScene(Scene);
        var boss=Object.FindAnyObjectByType<LancelotBossEncounter>();var race=boss.race;
        var duel=boss.GetComponent<LancelotDuelPresentation>();if(!duel)duel=boss.gameObject.AddComponent<LancelotDuelPresentation>();duel.boss=boss;boss.duel=duel;
        boss.finalPhaseHealth=2;boss.hitInvulnerability=1.2f;boss.hitReactionSeconds=.9f;boss.contactDistance=3;
        if(race.qte){race.qte.Hide();race.qte.enabled=false;if(race.qte.panel)race.qte.panel.SetActive(false);EditorUtility.SetDirty(race.qte);}
        var clip=boss.library.entries.First(e=>e.label=="caminata").clip;
        duel.walkClipSeconds=clip.length;
        float stride=MeasureStride(boss,clip);
        if(stride<.15f||stride>5)throw new Exception("La medición de la zancada requiere revisión: "+stride);
        duel.walkMetersPerCycle=stride;duel.soleBelowFootBone=MeasureSole(boss,clip);
        var controller=(AnimatorController)boss.appearance.animator.runtimeAnimatorController;
        var machine=controller.layers[0].stateMachine.stateMachines.First(s=>s.stateMachine.name=="Race").stateMachine;
        AddPose(machine,"HitReaction",clip,.5f,boss);AddPose(machine,"Exhausted",clip,1.45f,boss);
        boss.appearance.animator.applyRootMotion=false;
        var hd=boss.cinematicCamera.GetComponent<HDAdditionalCameraData>();if(hd)hd.antialiasing=HDAdditionalCameraData.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        var red=Material("Energía carmesí",new Color(1,.025f,.08f,.9f));
        var dark=Material("Sombra violeta",new Color(.025f,.005f,.05f,.78f));
        var blue=Material("Impacto azul Sonic",new Color(.025f,.4f,1,.9f));
        duel.departure=Effect(boss.transform,"Desaparición Chaos",red,dark);
        duel.arrival=Effect(boss.transform,"Aparición Chaos",red,dark);
        duel.finalImpact=Effect(boss.transform,"Homing final Sonic",blue,dark);
        duel.teleportSound=boss.wingSound?boss.wingSound:boss.spearCharge;
        boss.hud.healthGroup.alpha=0;boss.hud.healthGroup.gameObject.SetActive(false);
        foreach(var text in boss.hud.defeatGroup.GetComponentsInChildren<TMPro.TMP_Text>(true)){
            if(text.text.Contains("secuencia final"))text.text="Ataca durante las aperturas y remata con Homing Attack cuando esté agotado.";
            if(text.text.Contains("CARRERA 1 VS. 1"))text.text="RADICAL HIGHWAY  /  DUELO 1 VS. 1";
        }
        EditorUtility.SetDirty(controller);EditorUtility.SetDirty(boss);EditorUtility.SetDirty(duel);EditorUtility.SetDirty(race);EditorUtility.SetDirty(boss.appearance.animator);
        EditorSceneManager.MarkSceneDirty(boss.gameObject.scene);EditorSceneManager.SaveScene(boss.gameObject.scene);AssetDatabase.SaveAssets();
        File.WriteAllText(Folder+"/configuration.txt",$"Health={boss.maxHealth}; damage={boss.damagePerHit}; finalThreshold={boss.finalPhaseHealth}; immunity={boss.hitInvulnerability}\nOriginal walk={clip.name}; duration={clip.length}; measured meters/cycle={stride}; walk speed={stride/clip.length}\nQTE disabled; existing route, rig, controller and Music references retained.\nNo authored teleport or damage clip was found. Hit/exhaustion states hold samples of the original walk; VFX signal vulnerability.\n");
    }
}

