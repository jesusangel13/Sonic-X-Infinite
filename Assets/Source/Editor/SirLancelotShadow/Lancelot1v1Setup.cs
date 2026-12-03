using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
using System.Linq;
using TMPro;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.Sound.Characters.Sonic;
using SurgeEngine.Source.Code.Infrastructure.Config;
using SurgeEngine.Source.Code.Infrastructure.Config.Sonic;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class Lancelot1v1Setup {
 public const string Reports="Backups/Lancelot1v1_20261021";
 static Lancelot1v1Setup(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)return;if(File.Exists(Reports+"/poses.request")){File.Delete(Reports+"/poses.request");Poses();}if(!File.Exists(Reports+"/setup.request"))return;File.Delete(Reports+"/setup.request");try{Setup();}catch(Exception e){File.WriteAllText(Reports+"/setup-error.txt",e.ToString());Debug.LogException(e);}}
 static void Poses(){
  var race=Object.FindAnyObjectByType<LancelotRaceController>();var boss=race.boss;var clip=System.Array.Find(boss.library.entries,e=>e.label=="pose victoria").clip;
  var go=Object.Instantiate(boss.appearance.animator.gameObject);var animator=go.GetComponent<Animator>();animator.runtimeAnimatorController=null;
  go.transform.SetPositionAndRotation(boss.appearance.animator.transform.position,boss.appearance.animator.transform.rotation);go.transform.localScale=boss.appearance.animator.transform.lossyScale;
  var cam=Object.Instantiate(boss.cinematicCamera);cam.enabled=false;var p=boss.transform.position;cam.transform.position=p+boss.transform.rotation*new Vector3(2.3f,1.4f,3.8f);cam.transform.LookAt(p+boss.transform.up*.7f);cam.fieldOfView=35;
  var rt=new RenderTexture(360,480,24);cam.targetTexture=rt;var prior=RenderTexture.active;
  var original=boss.appearance.GetComponentsInChildren<Renderer>();var visibility=new bool[original.Length];for(int i=0;i<original.Length;i++){visibility[i]=original[i].enabled;original[i].enabled=false;}
  try{for(int i=0;i<16;i++){clip.SampleAnimation(go,clip.length*i/16);cam.Render();RenderTexture.active=rt;var tex=new Texture2D(360,480,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,360,480),0,0);tex.Apply();File.WriteAllBytes(Reports+"/References/victory_"+i.ToString("00")+".png",tex.EncodeToPNG());Object.DestroyImmediate(tex);}}
  finally{for(int i=0;i<original.Length;i++)original[i].enabled=visibility[i];RenderTexture.active=prior;Object.DestroyImmediate(rt);Object.DestroyImmediate(cam.gameObject);Object.DestroyImmediate(go);}
 }
 static RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
 public static void Setup(){
  if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=LancelotBossSetup.Scene)EditorSceneManager.OpenScene(LancelotBossSetup.Scene);
  var race=Object.FindAnyObjectByType<LancelotRaceController>();if(!race)throw new Exception("Falta la carrera existente.");var boss=race.boss;var hud=boss.hud;
  CreatePresentation(boss);
  race.isolation=race.GetComponent<LancelotRaceIsolation>()??race.gameObject.AddComponent<LancelotRaceIsolation>();
  race.boostAudio=race.GetComponent<LancelotRaceBoostAudio>()??race.gameObject.AddComponent<LancelotRaceBoostAudio>();
  var sonic=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Sonic/+ Sonic.prefab").GetComponentInChildren<BoostSound>(true);
  var source=new SerializedObject(sonic);var dest=new SerializedObject(race.boostAudio);
  dest.FindProperty("startEvent").boxedValue=source.FindProperty("boostSound").boxedValue;dest.FindProperty("loopEvent").boxedValue=source.FindProperty("boostLoopSound").boxedValue;dest.ApplyModifiedPropertiesWithoutUndo();
  var physics=AssetDatabase.LoadAssetAtPath<PhysicsConfig>("Assets/Source/Config/PhysicsConfig.asset");var boost=AssetDatabase.LoadAssetAtPath<BoostConfig>("Assets/Source/Config/Sonic/BoostConfig.asset");
  race.cruise=physics.topSpeed;race.normalMaximum=physics.maxSpeed;race.acceleration=physics.accelerationRate;race.deceleration=physics.maxDecelerationRate;race.maxSpeed=physics.topSpeed*boost.TopSpeedMultiplier;race.catchupSpeed=race.maxSpeed;race.boostAcceleration=boost.Acceleration;race.boostStartSpeed=boost.StartSpeed;
  hud.healthGroup.alpha=0;hud.healthGroup.gameObject.SetActive(false);
  if(!hud.introductionGroup){
   var band=Rect("Presentación del rival",hud.transform,new Vector2(0,.15f),new Vector2(1,.28f));band.gameObject.AddComponent<Image>().color=new Color(.55f,.015f,.12f,.94f);
   hud.introductionGroup=band.gameObject.AddComponent<CanvasGroup>();hud.introductionGroup.alpha=0;hud.introductionGroup.blocksRaycasts=false;
   var accent=Rect("Acento magenta",band,new Vector2(0,0),new Vector2(1,.045f));accent.gameObject.AddComponent<Image>().color=new Color(1,.05f,.3f);
   var text=Rect("Nombre del rival",band,new Vector2(.03f,.05f),new Vector2(.97f,.95f)).gameObject.AddComponent<TextMeshProUGUI>();text.font=hud.warningText.font;text.text="SIR LANCELOT SHADOW";text.fontStyle=FontStyles.Bold;text.fontSize=44;text.enableAutoSizing=true;text.fontSizeMin=20;text.fontSizeMax=44;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
  }
  var qte=race.qte;var qr=(RectTransform)qte.panel.transform;qr.anchorMin=new Vector2(.22f,.42f);qr.anchorMax=new Vector2(.78f,.62f);qr.offsetMin=qr.offsetMax=Vector2.zero;
  qte.panel.GetComponent<Image>().color=new Color(.015f,.01f,.035f,.78f);qte.title.enableAutoSizing=true;qte.title.fontSizeMin=14;qte.title.fontSizeMax=24;
  qte.bar.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");qte.bar.type=Image.Type.Filled;
  if(hud.exit)hud.exit.gameObject.SetActive(false);
  foreach(var t in hud.defeatGroup.GetComponentsInChildren<TMP_Text>(true)){if(t.text.Contains("Esquiva la carga"))t.text="Reintenta la carrera y completa la secuencia final.";if(t.text.Contains("DUELO FINAL"))t.text="RADICAL HIGHWAY  /  CARRERA 1 VS. 1";}
  race.Initialize();EditorUtility.SetDirty(race);EditorUtility.SetDirty(hud);EditorUtility.SetDirty(race.boostAudio);EditorSceneManager.MarkSceneDirty(race.gameObject.scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(race.gameObject.scene);
  File.WriteAllText(Reports+"/setup-complete.txt",DateTime.Now+"\nS24, static presentation, no health HUD, encounter isolation.\nSonic cruise="+race.cruise+" acceleration="+race.acceleration+" boostMax="+race.maxSpeed+" boostAcceleration="+race.boostAcceleration+"\nFMOD exact references: "+race.boostAudio.startEvent+" / "+race.boostAudio.loopEvent);
 }
 static void CreatePresentation(LancelotBossEncounter boss){
  const string path="Assets/Source/Characters/SirLancelotShadow/Race/Presentacion_Quieta.anim";
  if(AssetDatabase.LoadAssetAtPath<AnimationClip>(path))return;
  // A held pose, not a new gameplay animation: reference T-pose legs/hips,
  // with the relaxed upper body sampled from the animator's original walk clip.
  var model=Object.Instantiate(boss.appearance.animator.gameObject);model.GetComponent<Animator>().runtimeAnimatorController=null;
  var bones=model.GetComponentsInChildren<Transform>(true);var positions=bones.Select(t=>t.localPosition).ToArray();var rotations=bones.Select(t=>t.localRotation).ToArray();
  boss.library.entries.First(e=>e.label=="caminata").clip.SampleAnimation(model,.5f);
  for(int i=0;i<bones.Length;i++){var bonePath=AnimationUtility.CalculateTransformPath(bones[i],model.transform);if(!bonePath.Contains("mixamorig:Spine")){bones[i].localPosition=positions[i];bones[i].localRotation=rotations[i];}}
  var clip=new AnimationClip{name="Presentación quieta · pose T y brazos originales",frameRate=24};
  foreach(var t in bones){if(t==model.transform)continue;var relative=AnimationUtility.CalculateTransformPath(t,model.transform);
   var p=t.localPosition;var q=t.localRotation;
   void Curve(string property,float value){AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(relative,typeof(Transform),property),AnimationCurve.Constant(0,1,value));}
   Curve("m_LocalPosition.x",p.x);Curve("m_LocalPosition.y",p.y);Curve("m_LocalPosition.z",p.z);Curve("m_LocalRotation.x",q.x);Curve("m_LocalRotation.y",q.y);Curve("m_LocalRotation.z",q.z);Curve("m_LocalRotation.w",q.w);
  }
  clip.EnsureQuaternionContinuity();AssetDatabase.CreateAsset(clip,path);var controller=(AnimatorController)boss.appearance.animator.runtimeAnimatorController;
  var machine=controller.layers[0].stateMachine.stateMachines.First(s=>s.stateMachine.name=="Race").stateMachine;var state=machine.AddState("Presentation",new Vector3(260,0));state.motion=clip;EditorUtility.SetDirty(controller);Object.DestroyImmediate(model);
 }
}
