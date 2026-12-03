using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering.HighDefinition;
using SirLancelotShadow;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.GoalRing;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class LancelotBossSetup {
 public const string Root="Assets/Source/Characters/SirLancelotShadow/Boss";
 public const string Scene="Assets/Source/Scenes/Stages/radicalHigh.unity";
 static LancelotBossSetup(){EditorApplication.update+=Requested;}
 static void Requested(){if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)return;if(File.Exists(LancelotBossAudit.Report+"/setup.request")){File.Delete(LancelotBossAudit.Report+"/setup.request");try{Build();}catch(Exception e){File.WriteAllText(LancelotBossAudit.Report+"/setup-error.txt",e.ToString());Debug.LogException(e);}}}
 static T Asset<T>(T value,string path)where T:Object{AssetDatabase.CreateAsset(value,path);return value;}
 static Texture2D Tex(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/DoomSpear/Textures/"+n+".png");
 static Material Lit(string name,string texture,Color emission,float metal=0){
  string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!m)m=Asset(new Material(Shader.Find("HDRP/Lit")){name=name,enableInstancing=true},path);
  m.SetColor("_BaseColor",Color.white);if(texture!=null)m.SetTexture("_BaseColorMap",Tex(texture));
  m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",.45f);m.SetColor("_EmissiveColor",emission);m.SetColor("_EmissiveColorLDR",new Color(1,.6f,.1f));m.SetFloat("_EmissiveExposureWeight",0);
  if(emission.maxColorComponent>0){m.EnableKeyword("_EMISSIVE_COLOR_MAP");if(texture!=null)m.SetTexture("_EmissiveColorMap",Tex(texture.Contains("Tip")?texture:texture.Contains("Spiral")?texture:"EnergyGold_Emission"));}
  if(metal>0){m.SetTexture("_MaskMap",Tex("Obsidian_HDRP_MaskMap"));m.SetTexture("_NormalMap",Tex("Obsidian_Normal"));m.SetFloat("_NormalScale",.25f);}
  HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);return m;
 }
 [MenuItem("Sir Lancelot/Combate/Integrar jefe en Radical Highway")]
 public static void Build(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Salir de Play antes de integrar.");
  var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(active.isDirty)EditorSceneManager.SaveScene(active,LancelotBossAudit.Report+"/scene-before-setup.unity",true);
  EditorSceneManager.OpenScene(Scene);
  if(Object.FindAnyObjectByType<LancelotBossEncounter>())throw new InvalidOperationException("El jefe ya existe. Se conserva la integración actual.");
  Directory.CreateDirectory(Root+"/Prefabs");Directory.CreateDirectory(Root+"/Materials");
  AssetDatabase.Refresh();
  foreach(string id in AssetDatabase.FindAssets("t:Texture2D",new[]{Root+"/DoomSpear/Textures"})){
   string p=AssetDatabase.GUIDToAssetPath(id);var ti=(TextureImporter)AssetImporter.GetAtPath(p);
   if(p.Contains("Normal"))ti.textureType=TextureImporterType.NormalMap;
   if(p.Contains("MaskMap")||p.Contains("Roughness"))ti.sRGBTexture=false;
   ti.maxTextureSize=1024;ti.SaveAndReimport();
  }
  string fbx=Root+"/DoomSpear/DoomSpear_GameReady.fbx";var importer=(ModelImporter)AssetImporter.GetAtPath(fbx);
  importer.animationType=ModelImporterAnimationType.Generic;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;importer.importAnimation=true;importer.isReadable=false;
  var clips=importer.defaultClipAnimations;if(clips.Length!=1)throw new Exception("Se esperaba un take de energía real.");clips[0].name="DoomSpear_EnergyLoop";clips[0].loopTime=true;clips[0].lockRootPositionXZ=true;clips[0].lockRootHeightY=true;clips[0].lockRootRotation=true;importer.clipAnimations=clips;importer.SaveAndReimport();
  var mats=new[]{Lit("Nucleo dorado","EnergyGold_BaseColor",new Color(10,5,.5f)),Lit("Punta blanca","TipWarmWhite_BaseColor",new Color(14,11,6)),Lit("Fragmentos negros","Obsidian_BaseColor",Color.black,.28f),Lit("Espirales","Spiral_Emission",new Color(10,3,.2f)),Lit("Particulas doradas","TipWarmWhite_BaseColor",new Color(10,6,1))};
  var energyController=AnimatorController.CreateAnimatorControllerAtPath(Root+"/DoomSpear/DoomSpear.controller");
  energyController.layers[0].stateMachine.AddState("Energia").motion=AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__"));
  var projectile=new GameObject("Doom Spear dorada y negra");var v=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));v.transform.SetParent(projectile.transform,false);v.transform.localScale=Vector3.one*.65f;
  foreach(var r in v.GetComponentsInChildren<Renderer>())r.sharedMaterials=r.sharedMaterials.Select(m=>m.name.ToLower().Contains("obsidian")?mats[2]:m.name.ToLower().Contains("filament")||m.name.ToLower().Contains("spiral")?mats[3]:m.name.ToLower().Contains("tip")?mats[1]:m.name.ToLower().Contains("mote")||m.name.ToLower().Contains("particle")?mats[4]:mats[0]).ToArray();
  var sp=projectile.AddComponent<LancelotDoomSpear>();sp.animator=v.GetComponentInChildren<Animator>();sp.animator.runtimeAnimatorController=energyController;sp.animator.applyRootMotion=false;sp.emissive=v.GetComponentsInChildren<Renderer>().Where(r=>r.sharedMaterials.All(m=>m!=mats[2])).ToArray();
  var line=new GameObject("Aviso de apuntado").AddComponent<LineRenderer>();line.transform.SetParent(projectile.transform,false);line.positionCount=2;line.startWidth=.025f;line.endWidth=.035f;line.sharedMaterial=mats[3];line.startColor=new Color(1,.65f,.1f,.8f);line.endColor=new Color(1,.2f,.05f,.3f);line.enabled=false;sp.warning=line;
  var spearPrefab=PrefabUtility.SaveAsPrefabAsset(projectile,Root+"/Prefabs/DoomSpear.prefab").GetComponent<LancelotDoomSpear>();Object.DestroyImmediate(projectile);
  string original="Assets/Source/Characters/SirLancelotShadow";
  string ctrl=Root+"/LancelotBoss.controller";if(!AssetDatabase.CopyAsset(original+"/Animation/SirLancelotShadow.controller",ctrl))throw new Exception("No se pudo crear la variante del Animator original.");
  var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrl);controller.AddParameter("PlaybackSpeed",AnimatorControllerParameterType.Float);var parameters=controller.parameters;parameters.Last(p=>p.name=="PlaybackSpeed").defaultFloat=1;controller.parameters=parameters;
  var root=controller.layers[0].stateMachine;foreach(var t in root.anyStateTransitions.ToArray())root.RemoveAnyStateTransition(t);
  void States(AnimatorStateMachine sm){foreach(var s in sm.states){s.state.speedParameter="PlaybackSpeed";s.state.speedParameterActive=true;}foreach(var child in sm.stateMachines)States(child.stateMachine);}
  States(root);var lib=AssetDatabase.LoadAssetAtPath<LancelotAnimationLibrary>(original+"/Animation/LancelotAnimationLibrary.asset");
  var neutral=root.AddState("Neutral",new Vector3(250,-120));neutral.motion=lib.entries.First(e=>e.label=="caminata").clip;neutral.speedParameter="PlaybackSpeed";neutral.speedParameterActive=true;root.defaultState=neutral;
  // Preserve all eleven original clips and groups. The combat state machine owns the transitions.
  EditorUtility.SetDirty(controller);
  var plaza=Object.FindObjectsByType<MeshRenderer>().Single(r=>r.name=="S39_Plaza_Final_Asfalto").bounds;
  var body=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(original+"/Prefabs/SirLancelotShadow.prefab"));body.name="Sir Lancelot Shadow — Jefe de Radical Highway";
  var a=body.GetComponent<LancelotAppearance>();a.animator.runtimeAnimatorController=controller;a.animator.applyRootMotion=false;
  var boss=body.AddComponent<LancelotBossEncounter>();boss.appearance=a;boss.library=lib;boss.spearPrefab=spearPrefab;
  boss.arena=new Bounds(new Vector3(plaza.center.x,plaza.max.y,plaza.center.z),new Vector3(plaza.size.x-2,8,plaza.size.z-2));
  boss.bossSpawn=new Vector3(plaza.center.x,plaza.max.y,plaza.center.z-5);boss.sonicRetry=new Vector3(plaza.center.x,plaza.max.y+1.05f,plaza.max.z-7);boss.entranceForward=Vector3.back;
  body.transform.SetPositionAndRotation(boss.bossSpawn,Quaternion.identity);
  var weapon=body.AddComponent<LancelotSwordSocket>();boss.weapon=weapon;weapon.sword=a.sword.transform;weapon.hand=a.sword.transform.parent;weapon.handPosition=weapon.sword.localPosition;weapon.handEuler=weapon.sword.localEulerAngles;weapon.handScale=weapon.sword.localScale;
  var spine=body.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="mixamorig:Spine2");
  var socket=new GameObject("Espada — anclaje de espalda").transform;socket.SetParent(spine,false);weapon.back=socket;
  // Fit sword's longest mesh axis diagonally across the back, keeping its original scale.
  var mf=weapon.sword.GetComponent<MeshFilter>();var longAxis=mf.sharedMesh.bounds.size;Vector3 axis=longAxis.x>longAxis.y&&longAxis.x>longAxis.z?Vector3.right:longAxis.y>longAxis.z?Vector3.up:Vector3.forward;
  Quaternion desired=Quaternion.FromToRotation(axis,new Vector3(.5f,-.85f,0).normalized);
  socket.rotation=Quaternion.identity;socket.position=body.transform.position+Vector3.up*.95f-Vector3.forward*.22f;
  weapon.backEuler=(Quaternion.Inverse(socket.rotation)*desired).eulerAngles;weapon.backPosition=-(desired*Vector3.Scale(mf.sharedMesh.bounds.center,weapon.sword.lossyScale))/spine.lossyScale.x;
  a.SetAppearance(false,true);weapon.SetHand(false);
  var collider=body.AddComponent<CapsuleCollider>();collider.center=Vector3.up*.8f;collider.radius=.65f;collider.height=1.6f;collider.isTrigger=true;body.layer=LayerMask.NameToLayer("Enemy");
  var target=new GameObject("Homing — vulnerabilidad del jefe");target.transform.SetParent(body.transform,false);target.transform.localPosition=Vector3.up*.9f;target.layer=LayerMask.NameToLayer("Homing");target.AddComponent<SphereCollider>().isTrigger=true;boss.homingTarget=target.AddComponent<HomingTarget>();boss.homingTarget.SetDistanceThreshold(1);
  var trail=new GameObject("Estela roja de Boost").AddComponent<TrailRenderer>();trail.transform.SetParent(body.transform,false);trail.transform.localPosition=Vector3.up*.75f;trail.sharedMaterial=Lit("Boost rojo",null,new Color(7,.05f,.35f));trail.time=.28f;trail.startWidth=.65f;trail.endWidth=0;trail.minVertexDistance=.15f;trail.emitting=false;boss.boostTrail=trail;
  boss.cues=body.AddComponent<AudioSource>();boss.cues.playOnAwake=false;boss.cues.volume=.5f;boss.cues.spatialBlend=0;
  AudioClip Sound(string n)=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/"+n+".wav");
  boss.boostSound=Sound("Boost oscuro");boss.swordSound=Sound("Espada");boss.spearCharge=Sound("Carga Doom");boss.spearRelease=Sound("Lanza Doom");boss.wingSound=Sound("Alas Doom");boss.victorySound=Sound("Victoria Shadow");boss.defeatSound=Sound("Fin del juego");boss.hitSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Scenes/Stages/radical highway/Arcade Impact.wav");
  boss.impactPool=new ParticleSystem[4];
  for(int i=0;i<4;i++){
   var p=new GameObject("Impacto Doom Pool "+i).AddComponent<ParticleSystem>();p.transform.SetParent(body.transform.parent);
   var main=p.main;main.loop=false;main.playOnAwake=false;main.duration=.65f;main.startLifetime=new ParticleSystem.MinMaxCurve(.2f,.5f);main.startSpeed=new ParticleSystem.MinMaxCurve(1,4);main.startSize=new ParticleSystem.MinMaxCurve(.025f,.09f);main.startColor=new Color(1,.45f,.02f);main.maxParticles=32;
   var emission=p.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,18)});var shape=p.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.25f;
   var col=p.colorOverLifetime;col.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(new Color(1,.3f,.01f),1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});col.color=gradient;
   p.GetComponent<ParticleSystemRenderer>().sharedMaterial=mats[3];p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);boss.impactPool[i]=p;
  }
  var cam=new GameObject("Lancelot — cámara de secuencia independiente").AddComponent<Camera>();cam.depth=50;cam.nearClipPlane=.05f;cam.farClipPlane=1300;cam.fieldOfView=36;cam.transform.position=body.transform.position+new Vector3(4,2,7);cam.transform.LookAt(body.transform.position+Vector3.up);cam.gameObject.AddComponent<HDAdditionalCameraData>();cam.enabled=false;boss.cinematicCamera=cam;
  var key=new GameObject("Lancelot — luz de secuencia").AddComponent<Light>();key.type=LightType.Point;key.range=12;key.color=new Color(.6f,.72f,1);key.intensity=3500;key.gameObject.AddComponent<HDAdditionalLightData>();key.transform.SetParent(cam.transform,false);key.enabled=false;boss.cinematicKey=key;
  boss.levelGoal=Object.FindAnyObjectByType<GoalRing>();if(!boss.levelGoal)throw new Exception("La meta original no está en la escena.");
  boss.hud=CreateHUD();
  var group=new GameObject("Sir Lancelot — combate integrado");body.transform.SetParent(group.transform,true);cam.transform.SetParent(group.transform,true);boss.hud.transform.SetParent(group.transform,true);foreach(var p in boss.impactPool)p.transform.SetParent(group.transform,true);
  PrefabUtility.SaveAsPrefabAsset(group,Root+"/Prefabs/LancelotBossEncounter.prefab");
  EditorSceneManager.MarkSceneDirty(body.scene);EditorSceneManager.SaveScene(body.scene);AssetDatabase.SaveAssets();
  File.WriteAllText(LancelotBossAudit.Report+"/integration.txt","Existing plaza="+plaza+"\nArena="+boss.arena+"\nSpawn="+boss.bossSpawn+" retry="+boss.sonicRetry+"\nExisting goal="+boss.levelGoal.transform.position+"\nOne body, one sword. Original controller copied; all original motions retained. Cameras unchanged; added independent cinematic camera.\n");
  Selection.activeGameObject=body;Debug.Log("LANCELOT BOSS INTEGRATED");
 }
 static RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max,Vector2 low,Vector2 high){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=low;r.offsetMax=high;return r;}
 static Image Panel(string name,Transform parent,Vector2 min,Vector2 max,Vector2 low,Vector2 high,Color color){var r=Rect(name,parent,min,max,low,high);var image=r.gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;return image;}
 static TMP_Text Text(string name,string content,Transform parent,Vector2 min,Vector2 max,Vector2 low,Vector2 high,int size,Color color){var r=Rect(name,parent,min,max,low,high);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.text=content;t.font=TMP_Settings.defaultFontAsset;t.fontSize=size;t.color=color;t.fontStyle=FontStyles.Bold;t.enableWordWrapping=false;t.raycastTarget=false;return t;}
 static Button Button(string name,Transform parent,float y){var p=Panel(name,parent,new Vector2(0,1),new Vector2(0,1),new Vector2(48,y-48),new Vector2(505,y),new Color(.13f,.07f,.16f,.95f));p.raycastTarget=true;var b=p.gameObject.AddComponent<Button>();b.targetGraphic=p;var colors=b.colors;colors.highlightedColor=new Color(.8f,.1f,.35f);colors.selectedColor=new Color(.85f,.12f,.4f);colors.pressedColor=new Color(.25f,.6f,1);b.colors=colors;Text(name+" Texto",name,p.transform,Vector2.zero,Vector2.one,new Vector2(20,0),Vector2.zero,22,Color.white).alignment=TextAlignmentOptions.MidlineLeft;return b;}
 static LancelotBossHUD CreateHUD(){
  var canvas=new GameObject("Lancelot — interfaz de combate",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=canvas.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=150;var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
  var hud=canvas.AddComponent<LancelotBossHUD>();
  var health=Rect("Vida del jefe",canvas.transform,new Vector2(.27f,.86f),new Vector2(.98f,.985f),Vector2.zero,Vector2.zero);hud.healthGroup=health.gameObject.AddComponent<CanvasGroup>();hud.healthGroup.alpha=0;hud.healthGroup.blocksRaycasts=false;
  Panel("Fondo",health,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,new Color(.025f,.01f,.045f,.88f));
  Text("Nombre","SIR LANCELOT SHADOW",health,new Vector2(0,.62f),new Vector2(.8f,1),new Vector2(20,0),Vector2.zero,25,Color.white);
  hud.phaseText=Text("Fase","",health,new Vector2(0,.36f),new Vector2(.85f,.62f),new Vector2(20,0),Vector2.zero,13,new Color(1,.3f,.48f));
  hud.healthText=Text("Salud","12 / 12",health,new Vector2(.85f,.5f),Vector2.one,Vector2.zero,new Vector2(-16,-8),18,Color.white);hud.healthText.alignment=TextAlignmentOptions.MidlineRight;
  Panel("Pista",health,new Vector2(0,.13f),new Vector2(1,.25f),new Vector2(20,0),new Vector2(-20,0),new Color(.17f,.05f,.12f));hud.healthFill=Panel("Vida",health,new Vector2(0,.13f),new Vector2(1,.25f),new Vector2(20,0),new Vector2(-20,0),new Color(.9f,.03f,.26f));
  // Built-in white sprite enables Filled mode without adding a texture asset.
  hud.healthFill.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");hud.healthFill.type=Image.Type.Filled;hud.healthFill.fillMethod=Image.FillMethod.Horizontal;
  hud.warningText=Text("Aviso","",canvas.transform,new Vector2(.12f,.75f),new Vector2(.88f,.83f),Vector2.zero,Vector2.zero,23,new Color(1,.8f,.3f));hud.warningText.alignment=TextAlignmentOptions.Center;
  var defeat=Rect("Fin del juego",canvas.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);hud.defeatGroup=defeat.gameObject.AddComponent<CanvasGroup>();
  Panel("Veladura",defeat,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,new Color(.015f,.005f,.035f,.34f));
  var card=Rect("Tarjeta de derrota",defeat,Vector2.zero,new Vector2(.47f,1),Vector2.zero,Vector2.zero);hud.defeatCard=card;
  Panel("Panel oscuro",card,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,new Color(.025f,.008f,.04f,.94f));Panel("Linea magenta",card,new Vector2(.985f,0),Vector2.one,Vector2.zero,Vector2.zero,new Color(.95f,.03f,.3f));
  Text("Lugar","RADICAL HIGHWAY  /  DUELO FINAL",card,new Vector2(0,1),new Vector2(1,1),new Vector2(48,-98),new Vector2(-20,-65),15,new Color(.3f,.7f,1));
  var title=Text("Titulo","FIN DEL\nJUEGO",card,new Vector2(0,1),new Vector2(1,1),new Vector2(44,-270),new Vector2(-20,-120),70,Color.white);title.enableWordWrapping=true;
  Text("Derrotado","DERROTADO POR\nSIR LANCELOT SHADOW",card,new Vector2(0,1),new Vector2(1,1),new Vector2(48,-350),new Vector2(-20,-286),21,new Color(1,.27f,.4f));
  hud.retry=Button("Reintentar",card,-398);hud.menu=Button("Volver al menú",card,-458);hud.exit=Button("Salir del nivel",card,-518);
  Text("Ayuda","Esquiva la carga. Contraataca al recuperarse.",card,Vector2.zero,new Vector2(1,0),new Vector2(48,40),new Vector2(-10,80),14,new Color(.7f,.73f,.82f));
  defeat.gameObject.SetActive(false);return hud;
 }
 [MenuItem("Sir Lancelot/Combate/Actualizar detalles del jefe")]
 public static void Polish(){
  string path=Root+"/Prefabs/DoomSpear.prefab";var p=PrefabUtility.LoadPrefabContents(path);
  try{
   var source=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/DoomSpear/DoomSpear_GameReady.fbx").GetComponentInChildren<SkinnedMeshRenderer>();
   var renderer=p.GetComponentInChildren<SkinnedMeshRenderer>();
   renderer.sharedMaterials=source.sharedMaterials.Select(m=>AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/"+(m.name.ToLower().Contains("obsidian")?"Fragmentos negros":m.name.ToLower().Contains("filament")?"Espirales":m.name.ToLower().Contains("tip")?"Punta blanca":m.name.ToLower().Contains("mote")?"Particulas doradas":"Nucleo dorado")+".mat")).ToArray();
   PrefabUtility.SaveAsPrefabAsset(p,path);
  }finally{PrefabUtility.UnloadPrefabContents(p);}
  var boss=Object.FindAnyObjectByType<LancelotBossEncounter>();if(boss){
   var r=(RectTransform)boss.hud.healthGroup.transform;r.anchorMin=new Vector2(.27f,.86f);r.anchorMax=new Vector2(.98f,.985f);r.offsetMin=r.offsetMax=Vector2.zero;
   if(boss.arenaRings==null||boss.arenaRings.Length==0){
    var holder=new GameObject("Anillos originales — recursos del duelo");holder.transform.SetParent(boss.transform.parent,false);
    var ringPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/Ring.prefab");
    var rings=new System.Collections.Generic.List<SurgeEngine.Source.Code.Gameplay.CommonObjects.Collectables.Ring>();
    for(int side=-1;side<=1;side+=2)for(int i=0;i<6;i++){
     var ring=(GameObject)PrefabUtility.InstantiatePrefab(ringPrefab);ring.name="Anillo del duelo "+side+" "+i;ring.transform.SetParent(holder.transform,true);ring.transform.position=boss.arena.center+new Vector3(side*7.5f,.65f,-8+i*4);rings.Add(ring.GetComponent<SurgeEngine.Source.Code.Gameplay.CommonObjects.Collectables.Ring>());
    }boss.arenaRings=rings.ToArray();
   }
   var hd=boss.cinematicCamera.GetComponent<HDAdditionalCameraData>();hd.stopNaNs=true;hd.customRenderingSettings=true;hd.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.MotionBlur,false);
   EditorSceneManager.MarkSceneDirty(boss.gameObject.scene);EditorSceneManager.SaveScene(boss.gameObject.scene);
   PrefabUtility.SaveAsPrefabAsset(boss.transform.parent.gameObject,Root+"/Prefabs/LancelotBossEncounter.prefab");
  }
  AssetDatabase.SaveAssets();
 }
}
