using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using SirLancelotShadow;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class LancelotSetup {
 public const string Root=ShadowUnityAudit.Root;
 public const string ScenePath=Root+"/Scenes/SirLancelot_AnimationTest.unity";
 static LancelotSetup(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(ShadowBaseline.Backup+"/setup.request"))return;File.Delete(ShadowBaseline.Backup+"/setup.request");try{Build();}catch(Exception e){File.WriteAllText(ShadowBaseline.Backup+"/setup-error.txt",e.ToString());Debug.LogException(e);}}
 static string Folder(string name){var path=Root+"/"+name;Directory.CreateDirectory(path);return path;}
 static T Store<T>(T o,string p) where T:Object {AssetDatabase.CreateAsset(o,p);return o;}
 static Material Material(string name,Texture2D texture,bool metal=false){
  var path=Folder("Materials")+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!m){m=new Material(Shader.Find("HDRP/Lit")){name=name,enableInstancing=true};Store(m,path);}
  m.SetColor("_BaseColor",Color.white);m.SetTexture("_BaseColorMap",texture);m.SetFloat("_Metallic",metal?.45f:0);m.SetFloat("_Smoothness",metal?.55f:.28f);
  m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_CullMode",0);m.SetFloat("_CullModeForward",0);m.EnableKeyword("_DOUBLESIDED_ON");EditorUtility.SetDirty(m);return m;
 }
 public static void Build(){
  if(File.Exists(Root+"/Prefabs/SirLancelotShadow.prefab"))throw new InvalidOperationException("Existing integration preserved. Use a dedicated repair instead of overwriting it.");
  var active=SceneManager.GetActiveScene();if(active.isDirty){EditorSceneManager.SaveScene(active,ShadowBaseline.Backup+"/ActiveScene_before_test.unity",true);EditorSceneManager.SaveScene(active);}
  File.WriteAllText(ShadowBaseline.Backup+"/preserved-scene-path.txt",active.path);
  var path=Root+"/Prepared/SirLancelot_reference.fbx";
  var avatar=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().First();
  var files=Directory.GetFiles(Root+"/Prepared","*.fbx").Where(p=>!p.Contains("SirLancelot_reference")).OrderBy(p=>Path.GetFileNameWithoutExtension(p)).ToArray();
  if(files.Length!=11)throw new InvalidOperationException("Expected 11 verified unique animation exports; found "+files.Length);
  var entries=new List<LancelotAnimationLibrary.Entry>();
  foreach(var f in files){
   var p=f.Replace('\\','/');var name=Path.GetFileNameWithoutExtension(p);var imp=(ModelImporter)AssetImporter.GetAtPath(p);
   imp.avatarSetup=ModelImporterAvatarSetup.CopyFromOther;imp.sourceAvatar=avatar;imp.motionNodeName="LancelotRig";
   var take=imp.defaultClipAnimations.First();take.name=name;take.loopTime=name=="caminata"||name=="boost"||name=="shadow patinaje"||name=="pose patinando rieles";
   take.lockRootRotation=true;take.lockRootHeightY=true;take.lockRootPositionXZ=true;take.keepOriginalOrientation=true;take.keepOriginalPositionY=true;take.keepOriginalPositionXZ=true;
   imp.clipAnimations=new[]{take};imp.SaveAndReimport();
   var clip=AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__preview__"));
   string cat=name.Contains("alas")?"Doom Wings":name=="doom spear"?"Doom Spears":name.Contains("riel")?"Grind":name.Contains("espada")||name=="homing attack"?"Sword Combat":name=="pose victoria"||name=="pisoton"?"Other":"Locomotion";
   entries.Add(new LancelotAnimationLibrary.Entry{label=name,category=cat,clip=clip,sourceFile="ANIMACIONES/todas las aniamciones en fbx/"+name+".fbx",sourceTake="Scene",wings=cat=="Doom Wings",sword=cat=="Sword Combat",loop=take.loopTime,statePath="Base Layer."+cat+"."+name});
  }
  entries=entries.OrderBy(e=>Array.IndexOf(new[]{"Locomotion","Sword Combat","Doom Wings","Doom Spears","Grind","Other"},e.category)).ThenBy(e=>e.label).ToList();
  var lib=Store(ScriptableObject.CreateInstance<LancelotAnimationLibrary>(),Folder("Animation")+"/LancelotAnimationLibrary.asset");lib.entries=entries.ToArray();EditorUtility.SetDirty(lib);
  var controller=AnimatorController.CreateAnimatorControllerAtPath(Folder("Animation")+"/SirLancelotShadow.controller");
  controller.AddParameter("PreviewState",AnimatorControllerParameterType.Int);controller.AddParameter("Play",AnimatorControllerParameterType.Trigger);controller.AddParameter("HasSword",AnimatorControllerParameterType.Bool);controller.AddParameter("HasWings",AnimatorControllerParameterType.Bool);
  var root=controller.layers[0].stateMachine;var machines=new Dictionary<string,AnimatorStateMachine>();
  foreach(var cat in entries.Select(e=>e.category).Distinct())machines[cat]=root.AddStateMachine(cat,new Vector3(300,80+machines.Count*100));
  for(int i=0;i<entries.Count;i++){
   var e=entries[i];var sm=machines[e.category];var state=sm.AddState(e.label,new Vector3(280,80+sm.states.Length*80));state.motion=e.clip;state.writeDefaultValues=true;
   if(e.label=="caminata")sm.defaultState=state;
   var tr=root.AddAnyStateTransition(state);tr.hasExitTime=false;tr.hasFixedDuration=true;tr.duration=.18f;tr.canTransitionToSelf=false;tr.AddCondition(AnimatorConditionMode.Equals,i,"PreviewState");tr.AddCondition(AnimatorConditionMode.If,0,"Play");
  }
  var enter=root.AddEntryTransition(machines["Locomotion"]);enter.AddCondition(AnimatorConditionMode.Greater,-1,"PreviewState");EditorUtility.SetDirty(controller);
  var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));model.name="Visual";
  var animator=model.GetComponent<Animator>();if(!animator)animator=model.AddComponent<Animator>();animator.avatar=avatar;animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
  foreach(var r in model.GetComponentsInChildren<Renderer>(true)){
   r.sharedMaterials=r.sharedMaterials.Select(m=>{
    var n=m.name;while(n.Length>4&&n[n.Length-4]=='.'&&int.TryParse(n.Substring(n.Length-3),out _))n=n.Substring(0,n.Length-4);
    string texName=n.StartsWith("chr_shadow_dwing")?(n.Contains("01")?"chr_shadow_dwing_body01_abd":"chr_shadow_dwing_body02_abd"):n;
    var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Prepared/Textures/"+texName+".png");
    if(!tex)throw new InvalidOperationException("Texture missing for "+m.name);
    return Material(n,tex,n.Contains("BODY01")||n.Contains("HELM")||n.Contains("SWD"));
   }).ToArray();
   if(r is SkinnedMeshRenderer sk){sk.updateWhenOffscreen=true;sk.quality=SkinQuality.Bone4;}
  }
  var body=model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name=="Body"||r.name=="Head").ToArray();
  var bounds=body[0].bounds;foreach(var r in body.Skip(1))bounds.Encapsulate(r.bounds);
  float factor=1.5f/bounds.size.y;model.transform.localScale=Vector3.one*factor;model.transform.localPosition=new Vector3(0,-bounds.min.y*factor,0);
  var main=new GameObject("Sir Lancelot Shadow");model.transform.SetParent(main.transform,false);
  var appearance=main.AddComponent<LancelotAppearance>();appearance.animator=animator;appearance.wingRenderers=model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name=="DoomWings").ToArray();appearance.sword=model.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Sword").gameObject;appearance.SetAppearance(false,false);
  var prefab=PrefabUtility.SaveAsPrefabAsset(main,Folder("Prefabs")+"/SirLancelotShadow.prefab");Object.DestroyImmediate(main);
  foreach(var config in new[]{(false,true,"Sword"),(true,false,"DoomWings"),(true,true,"DoomWings_Sword")}){
   var v=(GameObject)PrefabUtility.InstantiatePrefab(prefab);v.name="Sir Lancelot Shadow "+config.Item3;var a=v.GetComponent<LancelotAppearance>();a.SetAppearance(config.Item1,config.Item2);PrefabUtility.RecordPrefabInstancePropertyModifications(a);foreach(var r in a.wingRenderers)PrefabUtility.RecordPrefabInstancePropertyModifications(r);PrefabUtility.RecordPrefabInstancePropertyModifications(a.sword);PrefabUtility.SaveAsPrefabAsset(v,Folder("Prefabs")+"/SirLancelotShadow_"+config.Item3+".prefab");Object.DestroyImmediate(v);
  }
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var floor=GameObject.CreatePrimitive(PrimitiveType.Cylinder);floor.name="Animation pedestal";floor.transform.position=new Vector3(1,-.08f,0);floor.transform.localScale=new Vector3(7,.08f,7);var floorMat=Material("PreviewFloor",null);floorMat.SetColor("_BaseColor",new Color(.08f,.11f,.16f));floor.GetComponent<Renderer>().sharedMaterial=floorMat;
  var camera=new GameObject("Preview Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.transform.position=new Vector3(4.4f,2.5f,6.1f);camera.transform.LookAt(new Vector3(.5f,.9f,0));camera.fieldOfView=35;camera.nearClipPlane=.05f;camera.farClipPlane=80;camera.gameObject.AddComponent<AudioListener>();
  var hd=camera.gameObject.AddComponent<HDAdditionalCameraData>();hd.clearColorMode=HDAdditionalCameraData.ClearColorMode.Color;hd.backgroundColorHDR=new Color(.018f,.025f,.045f);
  var volume=new GameObject("Preview lighting volume").AddComponent<Volume>();volume.isGlobal=true;var profile=Store(ScriptableObject.CreateInstance<VolumeProfile>(),Folder("Scenes")+"/PreviewLighting.asset");volume.sharedProfile=profile;
  var exposure=profile.Add<Exposure>();exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(9);
  var environment=profile.Add<VisualEnvironment>();environment.skyType.Override((int)SkyType.Gradient);var sky=profile.Add<GradientSky>();sky.top.Override(new Color(.08f,.12f,.2f));sky.middle.Override(new Color(.25f,.3f,.4f));sky.bottom.Override(new Color(.05f,.07f,.1f));sky.exposure.Override(1);
  Light Key(string n,Vector3 angles,float lux,Color color){var l=new GameObject(n).AddComponent<Light>();l.type=LightType.Directional;l.color=color;l.transform.rotation=Quaternion.Euler(angles);l.intensity=lux;l.gameObject.AddComponent<HDAdditionalLightData>();return l;}
  Key("Preview key",new Vector3(35,-145,0),18000,Color.white);Key("Preview fill",new Vector3(25,40,0),8000,new Color(.65f,.8f,1));
  var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);instance.transform.position=new Vector3(1.2f,0,0);
  var panel=new GameObject("Animation viewer").AddComponent<LancelotPreviewPanel>();panel.character=instance.GetComponent<LancelotAppearance>();panel.library=lib;panel.selected=entries.FindIndex(e=>e.label=="caminata");
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,ScenePath);Selection.activeGameObject=instance;if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(1.2f,.9f,0),Quaternion.Euler(10,160,0),3);
  var report=new StringBuilder("Shared Generic Avatar: "+avatar.isValid+"; body bones=150; wing bones=63; applyRootMotion=false\nScale factor="+factor+" source bounds="+bounds+"\n");foreach(var e in entries)report.AppendLine(e.category+" | "+e.label+" | "+e.clip.length+"s | "+e.statePath+" | "+e.sourceFile);
  File.WriteAllText(ShadowBaseline.Backup+"/integration.txt",report.ToString());Debug.Log("SHADOW INTEGRATION SCENE SAVED");
 }
 [MenuItem("Sir Lancelot/Abrir escena de pruebas")]
 public static void Open(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath);}
 [MenuItem("Sir Lancelot/Seleccionar Animator Controller")]
 public static void Controller(){Selection.activeObject=AssetDatabase.LoadAssetAtPath<AnimatorController>(Root+"/Animation/SirLancelotShadow.controller");EditorGUIUtility.PingObject(Selection.activeObject);}
}
