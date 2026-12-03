using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.HUD;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class LancelotRaceSetup {
 const string Root=LancelotRaceAudit.Root,Reports=LancelotRaceAudit.Reports;
 static LancelotRaceSetup(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)return;foreach(var mode in new[]{"build","polish"})if(File.Exists(Reports+"/"+mode+".request")){File.Delete(Reports+"/"+mode+".request");try{if(mode=="build")Build();else Polish();}catch(Exception e){File.WriteAllText(Reports+"/"+mode+"-error.txt",e.ToString());Debug.LogException(e);}}}
 [MenuItem("Sir Lancelot/Carrera/Preparar carrera sobre carretera original")]
 public static void Build(){
  if(EditorApplication.isPlaying)throw new Exception("Salir de Play antes de preparar.");
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.path!=LancelotBossSetup.Scene)throw new Exception("Abrir radicalHigh primero.");
  var boss=Object.FindAnyObjectByType<LancelotBossEncounter>();if(boss.race)throw new Exception("La carrera ya está integrada; no se duplica.");
  var parent=boss.transform.parent;var route=new GameObject("Trazado de carrera · asfalto original").AddComponent<LancelotRaceRoute>();route.transform.SetParent(parent,false);
  var points=new List<Vector3>();var ups=new List<Vector3>();var names=new List<string>();var log=new List<string>();
  var map=GameObject.Find("Radical_Highway_Master");
  foreach(var f in map.GetComponentsInChildren<MeshFilter>().Where(f=>System.Text.RegularExpressions.Regex.IsMatch(f.name,@"^S\d+[a-z]?_.+_Asfalto$")).OrderBy(f=>int.Parse(System.Text.RegularExpressions.Regex.Match(f.name,@"\d+").Value)).ThenBy(f=>f.name)){
   var mesh=f.sharedMesh;var v=mesh.vertices;var uv=mesh.uv;
   var rows=Enumerable.Range(0,v.Length).GroupBy(i=>Mathf.Round(uv[i].y*10000)/10000).OrderBy(g=>g.Key).Select(g=>new {left=g.Where(i=>uv[i].x<.05f).Select(i=>f.transform.TransformPoint(v[i])).Distinct().ToArray(),right=g.Where(i=>uv[i].x>.95f).Select(i=>f.transform.TransformPoint(v[i])).Distinct().ToArray()}).Where(g=>g.left.Length>0&&g.right.Length>0).Select(g=>new {l=g.left.Aggregate(Vector3.zero,(a,b)=>a+b)/g.left.Length,r=g.right.Aggregate(Vector3.zero,(a,b)=>a+b)/g.right.Length}).ToArray();
   if(rows.Length<2)throw new Exception("Sin filas UV: "+f.name);
   var centers=rows.Select(r=>(r.l+r.r)*.5f).ToArray();
   float seam=points.Count==0?0:Vector3.Distance(points[^1],centers[0]);if(seam>1)throw new Exception("Costura discontinua "+f.name+" "+seam);
   for(int i=0;i<rows.Length;i++){var tangent=(centers[Mathf.Min(i+1,rows.Length-1)]-centers[Mathf.Max(i-1,0)]).normalized;var side=(rows[i].r-rows[i].l).normalized;var normal=Vector3.Cross(tangent,side).normalized;if(i==0&&normal.y<0)side=-side;normal=Vector3.Cross(tangent,side).normalized;
    // Keep a consistent handedness across inverted loop sections.
    if(i>0&&Vector3.Dot(normal,ups[^1])<0)normal=-normal;
    var p=centers[i]+normal*.325f;if(points.Count>0&&Vector3.Distance(points[^1],p)<.02f)continue;points.Add(p);ups.Add(normal);names.Add(f.name);
   }log.Add(f.name+" samples="+rows.Length+" seam="+seam);
  }
  route.points=points.ToArray();route.ups=ups.ToArray();route.sectors=names.ToArray();route.distances=new float[points.Count];for(int i=1;i<points.Count;i++)route.distances[i]=route.distances[i-1]+Vector3.Distance(points[i-1],points[i]);
  log.Add("LENGTH "+route.Length+" SAMPLES "+points.Count);File.WriteAllLines(Reports+"/race-route.txt",log);
  // New derivative clip/controller: no existing animation or controller asset is overwritten.
  string fbx=Root+"/SpinDash/SpinDash_Prepared.fbx";var imp=(ModelImporter)AssetImporter.GetAtPath(fbx);imp.animationType=ModelImporterAnimationType.Generic;imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;imp.importAnimation=true;imp.SaveAndReimport();
  var clip=Object.Instantiate(AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__")));clip.name="spindash";
  AnimationUtility.SetAnimationEvents(clip,new[]{new AnimationEvent{time=31f/24,functionName="SwitchToSphere"}});AssetDatabase.CreateAsset(clip,Root+"/SpinDash/spindash.anim");
  string ctrl=Root+"/LancelotRace.controller";AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(boss.appearance.animator.runtimeAnimatorController),ctrl);var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrl);var machine=controller.layers[0].stateMachine.AddStateMachine("Race",new Vector3(800,0));var state=machine.AddState("SpinDash");state.motion=clip;state.speedParameter="PlaybackSpeed";state.speedParameterActive=true;
  boss.appearance.animator.runtimeAnimatorController=controller;
  var spin=boss.appearance.animator.gameObject.AddComponent<SpinDashController>();spin.characterParts=boss.appearance.GetComponentsInChildren<Renderer>(true).Where(r=>!boss.appearance.wingRenderers.Contains(r)&&!r.transform.IsChildOf(boss.weapon.sword)).ToArray();
  var ball=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/SpinDash/SpinSphere.fbx"));ball.name="Esfera original de Spin Dash";ball.transform.SetParent(boss.transform,false);ball.transform.localScale=Vector3.one;ball.transform.localPosition=Vector3.up*.55f;
  foreach(var r in ball.GetComponentsInChildren<Renderer>())r.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Characters/SirLancelotShadow/Materials/CH_LN_BODY01_DIF_M3.mat");spin.sphereMesh=ball;ball.SetActive(false);
  var race=boss.gameObject.AddComponent<LancelotRaceController>();boss.race=race;race.boss=boss;race.route=route;race.spin=spin;race.Initialize();
  foreach(var panel in Object.FindObjectsByType<DashPanel>()){var adapter=panel.gameObject.AddComponent<LancelotDashPanelAdapter>();adapter.speed=new SerializedObject(panel).FindProperty("speed").floatValue;}
  // Preserve the old arena rings as disabled children; no roadside resource is removed.
  if(boss.arenaRings!=null)foreach(var ring in boss.arenaRings)if(ring)ring.gameObject.SetActive(false);
  BuildQTE(race);EditorUtility.SetDirty(boss);EditorUtility.SetDirty(controller);EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
  Capture(route,70,"start-road");File.WriteAllText(Reports+"/build-complete.txt",DateTime.Now+"\n"+route.Length+"m\n"+points.Count+" samples");
 }
 static RectTransform Rect(string name,Transform parent,Vector2 min,Vector2 max){var go=new GameObject(name,typeof(RectTransform));var rt=go.GetComponent<RectTransform>();rt.SetParent(parent,false);rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=rt.offsetMax=Vector2.zero;return rt;}
 static void BuildQTE(LancelotRaceController race){
  var canvas=race.boss.hud.GetComponentInParent<Canvas>();var panel=Rect("Ataque final · QTE de Surge",canvas.transform,new Vector2(.25f,.56f),new Vector2(.75f,.78f));panel.gameObject.AddComponent<Image>().color=new Color(.02f,.015f,.06f,.92f);
  var qte=race.gameObject.AddComponent<LancelotRaceQTE>();race.qte=qte;qte.race=race;qte.panel=panel.gameObject;
  var title=Rect("Aviso",panel,new Vector2(.03f,.66f),new Vector2(.97f,.96f)).gameObject.AddComponent<TextMeshProUGUI>();title.font=race.boss.hud.warningText.font;title.fontSize=22;title.alignment=TextAlignmentOptions.Center;title.color=Color.white;qte.title=title;
  var bar=Rect("Tiempo",panel,new Vector2(.04f,.06f),new Vector2(.96f,.12f)).gameObject.AddComponent<Image>();bar.color=new Color(1,.2f,.32f);bar.type=Image.Type.Filled;bar.fillMethod=Image.FillMethod.Horizontal;qte.bar=bar;
  qte.icons=new Image[5];for(int i=0;i<5;i++){var icon=Rect("Botón Surge "+i,panel,new Vector2(.08f+i*.175f,.24f),new Vector2(.205f+i*.175f,.57f)).gameObject.AddComponent<Image>();icon.preserveAspect=true;qte.icons[i]=icon;}
  var native=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/UI/StageHUD/QTE/QTE_UI.prefab").GetComponentInChildren<QuickTimeEventUI>(true);var list=new SerializedObject(native).FindProperty("quickTimeEventUIButtons");
  for(int i=0;i<list.arraySize;i++){var p=list.GetArrayElementAtIndex(i);qte.deviceSprites.Add(new QTEButtonSprites{device=(SurgeEngine.Source.Code.Core.Character.System.GameDevice)p.FindPropertyRelative("device").enumValueIndex,aButtonSprite=(Sprite)p.FindPropertyRelative("aButtonSprite").objectReferenceValue,bButtonSprite=(Sprite)p.FindPropertyRelative("bButtonSprite").objectReferenceValue,xButtonSprite=(Sprite)p.FindPropertyRelative("xButtonSprite").objectReferenceValue,yButtonSprite=(Sprite)p.FindPropertyRelative("yButtonSprite").objectReferenceValue,LBButtonSprite=(Sprite)p.FindPropertyRelative("LBButtonSprite").objectReferenceValue,RBButtonSprite=(Sprite)p.FindPropertyRelative("RBButtonSprite").objectReferenceValue});}
  qte.Hide();
 }
 public static void Capture(LancelotRaceRoute route,float distance,string file){
  var go=new GameObject("Temporary route inspection camera");var camera=go.AddComponent<Camera>();camera.enabled=false;var p=route.Sample(distance,out var r);camera.transform.SetPositionAndRotation(p+r*new Vector3(1,13,-22),r);camera.transform.LookAt(p+r*Vector3.forward*34);camera.farClipPlane=2500;camera.fieldOfView=65;var rt=new RenderTexture(960,600,24);camera.targetTexture=rt;camera.Render();var prior=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(960,600,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,960,600),0,0);image.Apply();File.WriteAllBytes(Reports+"/"+file+".png",image.EncodeToPNG());RenderTexture.active=prior;Object.DestroyImmediate(image);Object.DestroyImmediate(rt);Object.DestroyImmediate(go);
 }
 public static void Polish(){
  var race=Object.FindAnyObjectByType<LancelotRaceController>();var boss=race.boss;var anim=boss.appearance.animator;var controller=(AnimatorController)anim.runtimeAnimatorController;
  race.qte.bar.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
  int north=Array.FindIndex(race.route.sectors,n=>n.StartsWith("S24_"));race.startDistance=race.route.distances[north]+25;
  var rb=boss.GetComponent<Rigidbody>();if(!rb)rb=boss.gameObject.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
  // A dedicated panel probe uses an existing collision layer without changing the layer matrix.
  if(!boss.transform.Find("Contacto exclusivo con Dash Panels")){var probe=new GameObject("Contacto exclusivo con Dash Panels");probe.transform.SetParent(boss.transform,false);probe.layer=LayerMask.NameToLayer("Character");var contact=probe.AddComponent<SphereCollider>();contact.radius=.6f;contact.center=Vector3.up*.35f;contact.isTrigger=true;}
  if(controller.layers.Length==1){
   var mask=new AvatarMask{name="Doom Spears · torso original"};mask.AddTransformPath(anim.transform,true);for(int i=0;i<mask.transformCount;i++){string path=mask.GetTransformPath(i);mask.SetTransformActive(i,path.Contains("mixamorig:Spine2"));}AssetDatabase.CreateAsset(mask,Root+"/DoomSpearsUpperBody.mask");
   var sm=new AnimatorStateMachine{name="Doom Upper Body"};AssetDatabase.AddObjectToAsset(sm,controller);var state=sm.AddState("Lanzamiento original");state.motion=boss.library.entries.First(e=>e.label=="doom spear").clip;
   controller.AddLayer(new AnimatorControllerLayer{name="Doom Upper Body",stateMachine=sm,avatarMask=mask,defaultWeight=0,blendingMode=AnimatorLayerBlendingMode.Override});
  }
  race.spin.characterParts=boss.appearance.GetComponentsInChildren<Renderer>(true).Where(r=>(r is SkinnedMeshRenderer||r.transform==boss.weapon.sword)&&!boss.appearance.wingRenderers.Contains(r)&&!r.transform.IsChildOf(race.spin.sphereMesh.transform)).ToArray();
  if(boss.cues){var mixer=AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>("Assets/Resources/Audio/RadicalHighMix.mixer");if(mixer)boss.cues.outputAudioMixerGroup=mixer.FindMatchingGroups("").FirstOrDefault();}
  race.Initialize();
  var sphere=race.spin.sphereMesh;bool active=sphere.activeSelf;sphere.SetActive(true);var sr=sphere.GetComponentInChildren<Renderer>();float originalDiameter=sr.bounds.size.y;sphere.transform.localScale*=1.05f/Mathf.Max(.00001f,originalDiameter);sphere.SetActive(active);File.WriteAllText(Reports+"/sphere-scale.txt","Imported diameter="+originalDiameter+" normalized diameter="+sr.bounds.size.y+" localScale="+sphere.transform.localScale);
  if(!race.GetComponent<LancelotRaceEnergy>()){
   var energy=race.gameObject.AddComponent<LancelotRaceEnergy>();energy.race=race;energy.anchors=new[]{anim.GetComponentsInChildren<Transform>().First(t=>t.name=="mixamorig:LeftFoot"),anim.GetComponentsInChildren<Transform>().First(t=>t.name=="mixamorig:RightFoot"),boss.transform};energy.red=new LineRenderer[3];energy.black=new LineRenderer[3];
   var red=AssetDatabase.LoadAssetAtPath<Material>(LancelotBossSetup.Root+"/Materials/Boost rojo.mat");var black=new Material(Shader.Find("HDRP/Lit")){name="Energía negra"};black.SetColor("_BaseColor",new Color(.012f,.004f,.015f));AssetDatabase.CreateAsset(black,Root+"/EnergiaNegra.mat");
   for(int i=0;i<3;i++)foreach(bool dark in new[]{true,false}){var line=new GameObject((dark?"Sombra":"Relámpago rojo")+i).AddComponent<LineRenderer>();line.transform.SetParent(boss.transform,false);line.positionCount=7;line.useWorldSpace=true;line.sharedMaterial=dark?black:red;line.startWidth=dark?.065f:.023f;line.endWidth=dark?.035f:.012f;line.enabled=false;if(dark)energy.black[i]=line;else energy.red[i]=line;}
  }
  foreach(var sector in new[]{"S01_","S03_","S07_","S09_","S11_","S16_","S20_","S22_","S24_","S28_","S36_"}){int i=Array.FindIndex(race.route.sectors,n=>n.StartsWith(sector));if(i>=0)Capture(race.route,race.route.distances[i]+45,"candidate-"+sector);}
  var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/SpinDash/spindash.anim");var reference=boss.library.entries.First(e=>e.label=="shadow patinaje").clip;
  var paths=AnimationUtility.GetCurveBindings(reference).Select(b=>b.path).ToHashSet();File.WriteAllLines(Reports+"/spin-binding-check.txt",AnimationUtility.GetCurveBindings(clip).Select(b=>b.path).Distinct().Select(p=>(paths.Contains(p)?"MATCH ":"NEW ")+p));
  EditorUtility.SetDirty(controller);EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());File.WriteAllText(Reports+"/polish-complete.txt",DateTime.Now.ToString());
 }
}
