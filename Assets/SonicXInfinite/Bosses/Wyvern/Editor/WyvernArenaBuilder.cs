using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using SonicXInfinite.Wyvern;
using Object=UnityEngine.Object;

[InitializeOnLoad]public static class WyvernArenaBuilder
{
    public const string Root="Assets/SonicXInfinite/Bosses/Wyvern/",Sonic="Assets/SonicXInfinite/Characters/SuperSonicFrontiers/",ScenePath="Assets/SonicXInfinite/Tests/SuperSonic_Wyvern_Arena.unity",Log="Logs/WyvernArena_20261130/";
    static Dictionary<string,Texture2D> textures;static Dictionary<string,Material> materials;static List<string> report;
    static WyvernArenaBuilder(){EditorApplication.update+=Queue;}
    static void Queue(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;var path=Log+"build.request";if(!File.Exists(path))return;File.Delete(path);try{Build();}catch(Exception e){File.WriteAllText(Log+"build_error.txt",e.ToString());Debug.LogException(e);}}
    [MenuItem("Tools/Sonic X Infinite/Wyvern/Construir arena de pruebas")]
    public static void Build()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Salir de Play antes de construir.");
        Directory.CreateDirectory(Log);report=new List<string>();materials=new Dictionary<string,Material>();
        foreach(var folder in new[]{Root+"Materials",Root+"Animations",Root+"Prefabs",Root+"Reports",Sonic+"Animations","Assets/SonicXInfinite/Tests"})Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();PrepareImports();textures=AssetDatabase.FindAssets("t:Texture2D",new[]{Root+"Textures",Sonic+"Textures"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Texture2D>).GroupBy(t=>t.name).ToDictionary(g=>g.Key,g=>g.First());
        // Only clear the copied template. Existing level scenes are never edited or saved here.
        if(!File.Exists(ScenePath))AssetDatabase.CopyAsset("Assets/Source/Scenes/Template/GameplayScene.unity",ScenePath);
        var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);foreach(var go in scene.GetRootGameObjects())Object.DestroyImmediate(go);
        var root=new GameObject("Super Sonic vs Wyvern — Arena independiente");var manager=root.AddComponent<WyvernBattleManager>();manager.input=root.AddComponent<WyvernArenaInput>();manager.audio=root.AddComponent<WyvernAudioController>();manager.music=root.AddComponent<WyvernBattleMusicController>();root.AddComponent<WyvernCombatHUD>().battle=manager;
        manager.config=Config();Environment();Audio(manager);
        var camGO=new GameObject("Cámara de vuelo",typeof(Camera),typeof(AudioListener));camGO.tag="MainCamera";var cam=camGO.GetComponent<Camera>();cam.nearClipPlane=.15f;cam.farClipPlane=1400;cam.allowHDR=true;cam.backgroundColor=new Color(.18f,.27f,.4f);var hd=camGO.AddComponent<HDAdditionalCameraData>();hd.customRenderingSettings=true;
        hd.volumeLayerMask=1<<30;foreach(var field in new[]{FrameSettingsField.ExposureControl,FrameSettingsField.Postprocess,FrameSettingsField.Bloom,FrameSettingsField.Tonemapping}){hd.renderingPathCustomFrameSettings.SetEnabled(field,true);hd.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)field]=true;}
        manager.cameraRig=camGO.AddComponent<WyvernArenaCamera>();manager.cameraRig.battle=manager;
        var playerGO=new GameObject("Super Sonic — control de vuelo de pruebas",typeof(Rigidbody));manager.player=playerGO.AddComponent<SuperSonicFlightController>();manager.player.battle=manager;manager.player.input=manager.input;manager.player.view=cam.transform;
        manager.visuals=playerGO.AddComponent<SuperSonicVisuals>();manager.player.visuals=manager.visuals;manager.visuals.forms=new GameObject[3];manager.visuals.animators=new Animator[3];
        var sonicController=Controller(Sonic+"Models/Animaciones",Sonic+"Animations/SuperSonic_Arena.controller");
        string[] models={"Super_Sonic_Modelo","Super_Sonic_2","Cyber_Super_Sonic"};
        for(int i=0;i<3;i++)
        {
            var model=Model(Sonic+"Models/"+models[i]+".fbx",playerGO.transform,1.8f,false);model.name=models[i];
            // All three models share the named gameplay bones. Rename only their container root for transform-curve binding.
            foreach(var t in model.GetComponentsInChildren<Transform>(true))if(t.name=="chr_supersonic2"||t.name=="chr_supersoniccyber")t.name="chr_supersonic";
            var animator=BindAnimator(model,"chr_supersonic",sonicController,models[i]);
            foreach(var render in model.GetComponentsInChildren<Renderer>(true))if(render.name.Contains("Eye_gray")||render.name.Contains("Eye_circles")||render.name.Contains("Teeth_beast")||render.name.Contains("Teeth_cyb"))render.enabled=false;
            manager.visuals.forms[i]=model;manager.visuals.animators[i]=animator;model.SetActive(i==0);
        }
        manager.visuals.aura=Particles("Aura",playerGO.transform,Color.yellow,35,.4f,.3f,.65f,true);manager.visuals.boostTrail=Particles("Estela Boost",playerGO.transform,new Color(1,.65f,.05f),50,.6f,.4f,1.4f,false);manager.visuals.impact=Particles("Energía de transformación",playerGO.transform,Color.yellow,0,.5f,.15f,4,false,45);
        var cyloopGO=new GameObject("Trayectoria Quick Cyloop");cyloopGO.transform.SetParent(playerGO.transform,false);manager.visuals.cyloopTrail=cyloopGO.AddComponent<TrailRenderer>();manager.visuals.cyloopTrail.sharedMaterial=Simple("Trazo Cyloop",new Color(1,.7f,.05f),true);manager.visuals.cyloopTrail.time=2;manager.visuals.cyloopTrail.startWidth=.35f;manager.visuals.cyloopTrail.endWidth=.05f;manager.visuals.cyloopTrail.emitting=false;
        manager.combat=playerGO.AddComponent<SuperSonicCombatController>();manager.combat.battle=manager;
        var bossGO=new GameObject("Wyvern — IA aérea");manager.boss=bossGO.AddComponent<WyvernBossController>();manager.boss.battle=manager;
        var dragon=Model(Root+"Models/Wyvern_Completo.fbx",bossGO.transform,140,true);var bossAnimator=BindAnimator(dragon,"boss_dragon01",Controller(Root+"Models/Animaciones",Root+"Animations/Wyvern_Arena.controller"),"Wyvern");manager.boss.animator=bossAnimator;manager.boss.head=dragon.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.name=="Head");
        manager.effects=new ParticleSystem[12];for(int i=0;i<12;i++)manager.effects[i]=Particles("Impacto reutilizable "+i,root.transform,Color.yellow,0,.4f,.4f,9,false,35);
        var poolGO=new GameObject("Pool misiles",typeof(WyvernMissilePool));manager.missiles=poolGO.GetComponent<WyvernMissilePool>();manager.missiles.battle=manager;manager.missiles.missilePrefab=MissilePrefab();
        var energyGO=new GameObject("Pool energía",typeof(WyvernEnergyPool));manager.projectiles=energyGO.GetComponent<WyvernEnergyPool>();manager.projectiles.battle=manager;manager.projectiles.prefab=EnergyPrefab();
        playerGO.transform.position=new Vector3(0,65,-35);bossGO.transform.position=new Vector3(0,85,75);camGO.transform.position=playerGO.transform.position+new Vector3(0,4,-10);camGO.transform.LookAt(bossGO.transform.position);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.WriteAllLines(Log+"build_result.txt",report.Append("Escena guardada: "+ScenePath));Selection.activeGameObject=playerGO;WyvernExpansionTools.Apply();
    }
    static Animator BindAnimator(GameObject model,string rootName,RuntimeAnimatorController controller,string id)
    {
        foreach(var a in model.GetComponentsInChildren<Animator>(true))Object.DestroyImmediate(a);
        var rig=model.GetComponentsInChildren<Transform>(true).First(t=>t.name==rootName);var animator=rig.gameObject.AddComponent<Animator>();
        string path=Root+"Animations/"+id+"_ArenaAvatar.asset";var avatar=AssetDatabase.LoadAssetAtPath<Avatar>(path);if(!avatar){avatar=AvatarBuilder.BuildGenericAvatar(rig.gameObject,"");avatar.name=id+" Arena Generic";AssetDatabase.CreateAsset(avatar,path);}
        animator.avatar=avatar;animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;report.Add(id+" Animator en "+AnimationUtility.CalculateTransformPath(rig,model.transform)+" avatar válido "+avatar.isValid);return animator;
    }
    static void PrepareImports()
    {
        foreach(string path in AssetDatabase.FindAssets("t:Model",new[]{Sonic+"Models",Root+"Models"}).Select(AssetDatabase.GUIDToAssetPath))
        {
            var imp=AssetImporter.GetAtPath(path) as ModelImporter;if(!imp)continue;
            bool changed=imp.animationType!=ModelImporterAnimationType.Generic||!imp.importAnimation||imp.materialImportMode!=ModelImporterMaterialImportMode.ImportStandard;
            imp.animationType=ModelImporterAnimationType.Generic;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.importAnimation=true;imp.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;imp.animationCompression=ModelImporterAnimationCompression.Off;
            var clips=imp.defaultClipAnimations;foreach(var c in clips){c.loopTime=c.name.Contains("loop")||c.name.Contains("idle");c.lockRootHeightY=true;c.lockRootPositionXZ=true;c.lockRootRotation=true;c.keepOriginalOrientation=true;c.keepOriginalPositionY=true;c.keepOriginalPositionXZ=true;}
            if(changed||imp.clipAnimations.Length==0){imp.clipAnimations=clips;imp.SaveAndReimport();}
        }
        foreach(var path in AssetDatabase.FindAssets("t:Texture2D",new[]{Root+"Textures",Sonic+"Textures"}).Select(AssetDatabase.GUIDToAssetPath))
        {
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);bool normal=path.Contains("_nrm")||path.Contains("_nra");bool srgb=!(normal||path.Contains("_prm")||path.Contains("_alp"));
            if(imp.maxTextureSize!=2048||imp.sRGBTexture!=srgb||(normal&&imp.textureType!=TextureImporterType.NormalMap)){imp.maxTextureSize=2048;imp.sRGBTexture=srgb;if(normal)imp.textureType=TextureImporterType.NormalMap;imp.SaveAndReimport();}
        }
    }
    static AnimatorController Controller(string source,string target)
    {
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(target);if(controller)return controller;
        controller=AnimatorController.CreateAnimatorControllerAtPath(target);var sm=controller.layers[0].stateMachine;int count=0;
        foreach(var path in Directory.GetFiles(source,"*.fbx").OrderBy(p=>p))foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(path.Replace('\\','/')).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")))
        {
            string name=Path.GetFileNameWithoutExtension(path).Split('@').Last();if(sm.states.Any(s=>s.state.name==name))continue;var state=sm.AddState(name);state.motion=clip;count++;
            if(name=="idle_fly_loop"||name=="idle_loop")sm.defaultState=state;
            if(count<3)report.Add(path+" / "+clip.length+"s / primer canal "+AnimationUtility.GetCurveBindings(clip).FirstOrDefault().path);
        }
        report.Add("Controller "+target+": "+count+" clips");return controller;
    }
    static GameObject Model(string path,Transform parent,float size,bool longest)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!asset)throw new FileNotFoundException(path);var go=Object.Instantiate(asset,parent);go.name=asset.name;
        foreach(var c in go.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);var renderers=go.GetComponentsInChildren<Renderer>();var bounds=new Bounds();bool first=true;
        foreach(var r in renderers){r.sharedMaterials=r.sharedMaterials.Select(m=>MaterialFor(m?m.name:"Default",path.Contains("Wyvern"))).ToArray();if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);if(r is SkinnedMeshRenderer s)s.updateWhenOffscreen=true;}
        float dimension=longest?Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z):bounds.size.y;float scale=size/Mathf.Max(.001f,dimension);go.transform.localScale*=scale;
        if(!longest)go.transform.localPosition-=bounds.center*scale;
        report.Add(asset.name+" escala "+scale+" bounds "+bounds.size+" renderers "+renderers.Length);return go;
    }
    static Material MaterialFor(string name,bool wyvern)
    {
        string key=(wyvern?"Wyvern_":"Sonic_")+name;if(materials.TryGetValue(key,out var result))return result;
        string target=Root+"Materials/"+key+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(target);if(!mat){mat=new Material(Shader.Find("HDRP/Lit")){name=key};AssetDatabase.CreateAsset(mat,target);}
        string[] maps=Array.Empty<string>();
        if(wyvern){var line=File.ReadAllLines(Root+"Materials/SourceMaterialMap.txt").FirstOrDefault(l=>l.StartsWith(name+"|"));if(line!=null)maps=line.Split('|')[1].Split(',');}
        else
        {
            string part=name.Contains("eye")?"eye":name.Contains("cloth")?"cloth":name.Contains("skin")||name.Contains("mouth")?"skin":"fur";
            string prefix=part=="eye"?(name.Contains("supersonic2")||name.Contains("cyber")?"chr_supersonic2_eye":"chr_supersonic_eye"):name.Contains("cyb")?"chr_sonic_cybin01":"chr_supersonic_"+part;
            maps=new[]{prefix+"_abd",prefix+(part=="eye"?"_nra":"_nrm")};
        }
        string albedo=maps.FirstOrDefault(x=>x.EndsWith("_abd"));string normal=maps.FirstOrDefault(x=>x.EndsWith("_nrm")||x.EndsWith("_nra"));string emission=maps.FirstOrDefault(x=>x.EndsWith("_ems"));
        mat.SetColor("_BaseColor",Color.white);mat.SetFloat("_Metallic",wyvern?.55f:0);mat.SetFloat("_Smoothness",wyvern?.55f:.3f);
        if(albedo!=null&&textures.TryGetValue(albedo,out var tex))mat.SetTexture("_BaseColorMap",tex);else if(emission!=null&&textures.TryGetValue(emission,out var glow)){mat.SetTexture("_BaseColorMap",glow);report.Add("Base de pieza luminosa reconstruida desde emisión: "+name);}else report.Add("Mapa pendiente "+name+" "+albedo);
        if(normal!=null&&textures.TryGetValue(normal,out var n)){mat.SetTexture("_NormalMap",n);mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");}
        if(emission!=null&&textures.TryGetValue(emission,out var e)){mat.SetTexture("_EmissiveColorMap",e);mat.SetColor("_EmissiveColor",Color.white*1.5f);mat.SetFloat("_EmissiveExposureWeight",0);mat.EnableKeyword("_EMISSIVE_COLOR_MAP");}
        HDMaterial.ValidateMaterial(mat);materials[key]=mat;return mat;
    }
    static Material Simple(string name,Color color,bool glow=false)
    {
        string path=Root+"Materials/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find(glow?"HDRP/Unlit":"HDRP/Lit"));AssetDatabase.CreateAsset(mat,path);}mat.SetColor(glow?"_UnlitColor":"_BaseColor",color);if(!glow){mat.SetFloat("_Metallic",0);mat.SetFloat("_Smoothness",.25f);}else{mat.SetColor("_EmissiveColor",color*2);}HDMaterial.ValidateMaterial(mat);return mat;
    }
    static void Environment()
    {
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Suelo plano 800m";floor.transform.position=new Vector3(0,-1,0);floor.transform.localScale=new Vector3(800,2,800);floor.GetComponent<Renderer>().sharedMaterial=Simple("Suelo arena",new Color(.32f,.38f,.44f));
        var grid=new GameObject("Líneas de referencia");var lineMat=Simple("Líneas",new Color(.16f,.3f,.42f),true);
        for(int i=-20;i<=20;i++)for(int axis=0;axis<2;axis++){var go=new GameObject("Línea");go.transform.SetParent(grid.transform);var l=go.AddComponent<LineRenderer>();l.sharedMaterial=lineMat;l.widthMultiplier=.12f;l.positionCount=2;l.SetPositions(axis==0?new[]{new Vector3(i*20,.02f,-400),new Vector3(i*20,.02f,400)}:new[]{new Vector3(-400,.02f,i*20),new Vector3(400,.02f,i*20)});}
        var sun=new GameObject("Sol de pruebas",typeof(Light));var light=sun.GetComponent<Light>();light.type=LightType.Directional;light.intensity=35000;light.color=new Color(1,.93f,.8f);sun.transform.rotation=Quaternion.Euler(42,-30,0);sun.AddComponent<HDAdditionalLightData>();RenderSettings.sun=light;
        string path=Root+"Materials/ArenaSky.asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);}
        T Get<T>() where T:VolumeComponent{if(!profile.TryGet<T>(out var c)){c=profile.Add<T>(true);AssetDatabase.AddObjectToAsset(c,profile);}return c;}
        Get<VisualEnvironment>().skyType.Override((int)SkyType.Gradient);var sky=Get<GradientSky>();sky.top.Override(new Color(.04f,.12f,.3f));sky.middle.Override(new Color(.3f,.55f,.72f));sky.bottom.Override(new Color(.65f,.75f,.82f));sky.skyIntensityMode.Override(SkyIntensityMode.Lux);sky.desiredLuxValue.Override(18000);
        var exposure=Get<Exposure>();exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(13.5f);var bloom=Get<Bloom>();bloom.intensity.Override(.18f);Get<Tonemapping>().mode.Override(TonemappingMode.ACES);
        EditorUtility.SetDirty(profile);foreach(var component in profile.components)EditorUtility.SetDirty(component);
        var volume=new GameObject("Cielo e iluminación",typeof(Volume)).GetComponent<Volume>();volume.gameObject.layer=30;volume.priority=1000;volume.isGlobal=true;volume.sharedProfile=profile;
    }
    static ParticleSystem Particles(string name,Transform parent,Color color,float rate,float life,float size,float speed,bool play,int burst=0)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.playOnAwake=play;main.loop=rate>0;main.duration=1;main.startLifetime=life;main.startSize=size;main.startSpeed=speed;main.startColor=color;main.maxParticles=180;main.simulationSpace=ParticleSystemSimulationSpace.World;
        var emission=ps.emission;emission.rateOverTime=rate*.55f;if(burst>0)emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)burst)});var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.65f;var r=ps.GetComponent<ParticleSystemRenderer>();
        string tp=Root+"Materials/SoftParticle.asset";var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(tp);if(!texture){texture=new Texture2D(64,64,TextureFormat.RGBA32,false);var pixels=new Color[4096];for(int y=0;y<64;y++)for(int x=0;x<64;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))/31.5f;pixels[y*64+x]=new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-d),2));}texture.SetPixels(pixels);texture.Apply();AssetDatabase.CreateAsset(texture,tp);}
        var mat=Simple("Energía partículas",new Color(1,.8f,.15f,.38f),true);mat.SetTexture("_UnlitColorMap",texture);mat.SetFloat("_SurfaceType",1);mat.SetFloat("_BlendMode",0);mat.SetFloat("_ZWrite",0);HDMaterial.ValidateMaterial(mat);r.sharedMaterial=mat;return ps;
    }
    static GameObject MissilePrefab()
    {
        string path=Root+"Prefabs/WyvernMissile.prefab";var go=new GameObject("Misil Wyvern — modelo de estudio");
        var mesh=Model(Root+"Models/Wyvern_Missile.fbx",go.transform,2.8f,true);mesh.transform.localPosition=Vector3.zero;mesh.transform.localRotation=Quaternion.Euler(90,0,0);
        var m=go.AddComponent<WyvernMissile>();var t=go.AddComponent<TrailRenderer>();t.sharedMaterial=Simple("Estela misil",new Color(1,.2f,.05f),true);t.time=.6f;t.startWidth=.5f;t.endWidth=0;t.minVertexDistance=.15f;m.trail=t;
        m.propulsion=go.AddComponent<AudioSource>();m.propulsion.playOnAwake=false;m.propulsion.loop=true;m.propulsion.volume=.12f;m.propulsion.spatialBlend=.8f;m.propulsion.minDistance=4;m.propulsion.maxDistance=140;m.propulsion.dopplerLevel=0;m.propulsion.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/SFX/missileFly.wav");var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(Root+"Audio/WyvernArenaMix.mixer");if(mixer)m.propulsion.outputAudioMixerGroup=mixer.FindMatchingGroups("SFX").FirstOrDefault();
        var asset=PrefabUtility.SaveAsPrefabAsset(go,path);Object.DestroyImmediate(go);return asset;
    }
    static GameObject EnergyPrefab(){var go=GameObject.CreatePrimitive(PrimitiveType.Sphere);go.name="Energía Super Sonic";go.transform.localScale=Vector3.one*.65f;Object.DestroyImmediate(go.GetComponent<Collider>());go.GetComponent<Renderer>().sharedMaterial=Simple("Proyectil energía",new Color(1,.75f,.05f),true);var asset=PrefabUtility.SaveAsPrefabAsset(go,Root+"Prefabs/Energy.prefab");Object.DestroyImmediate(go);return asset;}
    static void Audio(WyvernBattleManager b)
    {
        var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(Root+"Audio/WyvernArenaMix.mixer");b.audio.mixer=mixer;if(mixer){b.audio.sfxGroup=mixer.FindMatchingGroups("SFX").FirstOrDefault();b.audio.voiceGroup=mixer.FindMatchingGroups("Voices").FirstOrDefault();b.music.group=mixer.FindMatchingGroups("Music").FirstOrDefault();}
        b.music.track=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Music/To Wake The Beast Inside Sonic Frontiers Wyvern's Theme.mp3");if(!b.music.track)throw new Exception("MP3 no importado");var importer=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(b.music.track));var settings=importer.defaultSampleSettings;settings.loadType=AudioClipLoadType.Streaming;importer.defaultSampleSettings=settings;importer.loadInBackground=true;importer.SaveAndReimport();
        if(mixer){b.audio.uiGroup=mixer.FindMatchingGroups("UI").FirstOrDefault();b.audio.ambienceGroup=mixer.FindMatchingGroups("Ambience").FirstOrDefault();}
        b.audio.sounds=AssetDatabase.FindAssets("t:AudioClip",new[]{Root+"Audio/SFX",Root+"Audio/Voices"}).Select(AssetDatabase.GUIDToAssetPath).Select(p=>new WyvernSound{id=Path.GetFileNameWithoutExtension(p),voice=p.Contains("Voices"),clip=AssetDatabase.LoadAssetAtPath<AudioClip>(p),gain=p.Contains("Voices")?.4f:.55f}).ToArray();report.Add("MP3 "+b.music.track.length+"s / SFX "+b.audio.sounds.Length);
    }
    static WyvernBattleConfig Config()
    {
        string path=Root+"WyvernArenaConfig.asset";var config=AssetDatabase.LoadAssetAtPath<WyvernBattleConfig>(path);if(!config){config=ScriptableObject.CreateInstance<WyvernBattleConfig>();AssetDatabase.CreateAsset(config,path);}
        string[] names={"Homing Attack","Combo básico","Sonic Boom","Homing Shot","Cyclone Kick","Cross Slash","Loop Kick","Spin Slash","Wild Rush","Stomp","Grand Slam","Phantom Rush","Quick Cyloop","Recovery Smash"};
        string[] clips={"homing_remove","combo_punch01","sonic_boom01","combo_homingshot01","combo_tornado","combo_crossslash01","combo_dropkick","combo_accel_kick01","combo_pursuit_loop","combo_stomp_finish","skill_combo_finish_riderkick01","combo_accel_punch01","combo_cyloop01_attack","skill_combo_pursuit_finish01_u"};
        config.skills=new SkillDefinition[14];for(int i=0;i<14;i++){var skill=(SuperSkill)i;config.skills[i]=new SkillDefinition{skill=skill,title=names[i],animation=clips[i],damage=i==1?35:i==12?300:75,range=9,windup=i==12?.3f:.18f,window=i==12?1.5f:.45f,recovery=.25f,cooldown=i==1?.65f:i==12?8:1.7f,hits=i==5||i==11?4:i==3?3:1,projectile=i==2||i==3||i==5,rush=i==0||i==4||i==6||i==8||i==9||i==10||i==13};}EditorUtility.SetDirty(config);return config;
    }
}


