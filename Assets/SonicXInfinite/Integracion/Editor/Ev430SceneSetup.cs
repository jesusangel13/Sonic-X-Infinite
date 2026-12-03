using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;
using UnityEngine.Video;
using SonicXInfinite.Integracion;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class Ev430SceneSetup {
 const string F=Ev430ImportSetup.Folder,Q=Ev430ImportSetup.Requests;
 static Ev430SceneSetup(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Q+"ev430_scene.request"))return;File.Delete(Q+"ev430_scene.request");try{Build();File.WriteAllText(Q+"ev430_scene.done","OK");}catch(Exception e){File.WriteAllText(Q+"ev430_scene.done",e.ToString());Debug.LogException(e);}}
 static Ev430MaterialInfo Info(Material m,Ev430Montage d)=>d.materials.FirstOrDefault(i=>i.name==m.name.Replace("_FBX",""));
 static Material Convert(Material original,Ev430Montage d){
  string safe=string.Concat(original.name.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c));string path=F+"Materiales/"+safe+".mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);var info=Info(original,d);bool sky=original.name.ToLowerInvariant().Contains("sky");
  if(!mat){mat=new Material(Shader.Find(sky?"HDRP/Unlit":"HDRP/Lit")){name=original.name+" HDRP"};AssetDatabase.CreateAsset(mat,path);}
  Texture tex=info!=null&&!string.IsNullOrEmpty(info.diffuse)?AssetDatabase.LoadAssetAtPath<Texture2D>(info.diffuse):original.mainTexture;
  Texture normal=info!=null&&!string.IsNullOrEmpty(info.normal)?AssetDatabase.LoadAssetAtPath<Texture2D>(info.normal):original.HasProperty("_BumpMap")?original.GetTexture("_BumpMap"):null;
  bool character=original.name.StartsWith("chr_")||original.name.StartsWith("sonic_");bool clip=info!=null&&info.alphaClip;
  var color=info!=null&&info.color?.Length==4?new Color(info.color[0],info.color[1],info.color[2],info.color[3]):Color.white;
  if(sky){mat.SetTexture("_UnlitColorMap",tex);mat.SetColor("_UnlitColor",color);}else{
   mat.SetTexture("_BaseColorMap",tex);mat.SetColor("_BaseColor",color);mat.SetFloat("_Metallic",character?0:Mathf.Min(info?.metallic??0,.35f));mat.SetFloat("_Smoothness",1-(info?.roughness??.7f));
   if(normal){mat.SetTexture("_NormalMap",normal);mat.SetFloat("_NormalScale",.65f);}
   bool lava=original.name.ToLowerInvariant().Contains("lava");var emission=info!=null&&!string.IsNullOrEmpty(info.emission)?AssetDatabase.LoadAssetAtPath<Texture2D>(info.emission):null;
   if(lava){mat.SetTexture("_EmissiveColorMap",emission?emission:tex);mat.SetColor("_EmissiveColor",new Color(1.4f,.9f,.5f));}
   else if(original.name.ToLowerInvariant().Contains("light")&&character){mat.SetTexture("_EmissiveColorMap",tex);mat.SetColor("_EmissiveColor",new Color(.3f,.8f,1)*.6f);}
  }
  mat.SetFloat("_DoubleSidedEnable",1);mat.SetFloat("_AlphaCutoffEnable",clip?1:0);mat.SetFloat("_AlphaCutoff",.3f);
  HDMaterial.ValidateMaterial(mat);EditorUtility.SetDirty(mat);return mat;
 }
 static Mesh ArmsMesh(SkinnedMeshRenderer sk){
  const string path=F+"Datos/Silver_solo_brazos.asset";var copy=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(copy)return copy;
  var mesh=sk.sharedMesh;copy=Object.Instantiate(mesh);copy.name="Silver — máscara de brazos para plano 02";var weights=mesh.boneWeights;var bones=sk.bones;
  bool Arm(int index)=>index<bones.Length&&bones[index]&&new[]{"Shoulder_","UpperArm_","ForeArm_","Elbow_","Hand_","Wrist_","Pinky","Thumb","Index","Middle","Ring"}.Any(n=>bones[index].name.StartsWith(n));
  bool Selected(int v){var w=weights[v];return w.weight0>.18f&&Arm(w.boneIndex0)||w.weight1>.18f&&Arm(w.boneIndex1)||w.weight2>.18f&&Arm(w.boneIndex2)||w.weight3>.18f&&Arm(w.boneIndex3);}
  int kept=0;for(int sub=0;sub<mesh.subMeshCount;sub++){var triangles=mesh.GetTriangles(sub);var selected=new List<int>();for(int t=0;t<triangles.Length;t+=3)if(Selected(triangles[t])&&Selected(triangles[t+1])&&Selected(triangles[t+2])){selected.Add(triangles[t]);selected.Add(triangles[t+1]);selected.Add(triangles[t+2]);}kept+=selected.Count/3;copy.SetTriangles(selected,sub,false);}
  AssetDatabase.CreateAsset(copy,path);File.WriteAllText(Q+"hand-mask.txt","Arm triangles="+kept+"; original skin weights/bind poses retained; only the presentation instance swaps this mesh during cut 02.");return copy;
 }
 static Vector3 Feet(SkinnedMeshRenderer sk){var mesh=new Mesh();sk.BakeMesh(mesh,true);var scale=sk.transform.lossyScale;var matrix=sk.localToWorldMatrix*Matrix4x4.Scale(new Vector3(1/scale.x,1/scale.y,1/scale.z));var bounds=new Bounds(matrix.MultiplyPoint3x4(mesh.vertices[0]),Vector3.zero);foreach(var v in mesh.vertices)bounds.Encapsulate(matrix.MultiplyPoint3x4(v));Object.DestroyImmediate(mesh);return new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);}
 public static void Build(){
  if(Application.dataPath.Replace('\\','/')!="D:/SurgeEngine-main/SurgeEngine-main/Assets"||UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Source/Scenes/Stages/jefe.unity")throw new Exception("Proyecto o escena incorrectos.");
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Silver ev430 — Cinemática 3D")&&File.Exists(Q+"ev430_scene.done")&&File.ReadAllText(Q+"ev430_scene.done").Contains("Exception")){scene=EditorSceneManager.OpenScene(scene.path);}else if(scene.isDirty)EditorSceneManager.SaveScene(scene);
  Directory.CreateDirectory(F+"Materiales");
  var data=JsonUtility.FromJson<Ev430Montage>(File.ReadAllText(F+"Datos/ev430_runtime.json"));
  foreach(string texturePath in Directory.GetFiles(F+"Modelo/Texturas","*.png"))if(texturePath.ToLowerInvariant().Contains("_nrm")){var ti=(TextureImporter)AssetImporter.GetAtPath(texturePath);if(ti&&ti.textureType!=TextureImporterType.NormalMap){ti.textureType=TextureImporterType.NormalMap;ti.sRGBTexture=false;ti.SaveAndReimport();}}
  var b=Object.FindAnyObjectByType<SilverChaseBattle>();if(!b||!b.presentation)throw new Exception("Falta la batalla de Silver existente.");
  var sequence=b.GetComponent<SilverIntro3D>();if(!sequence)sequence=b.gameObject.AddComponent<SilverIntro3D>();
  var pivot=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Silver ev430 — Cinemática 3D");if(pivot)throw new Exception("La secuencia ya existe; revisar antes de duplicar.");
  pivot=new GameObject("Silver ev430 — Cinemática 3D");pivot.layer=31;sequence.contentPivot=pivot.transform;
  var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Ev430ImportSetup.Model));model.transform.SetParent(pivot.transform,false);
  foreach(var t in model.GetComponentsInChildren<Transform>(true))t.gameObject.layer=31;
  foreach(var animator in model.GetComponentsInChildren<Animator>(true))animator.enabled=false;
  foreach(var camera in model.GetComponentsInChildren<Camera>(true)){camera.enabled=false;camera.usePhysicalProperties=true;camera.gateFit=Camera.GateFitMode.Horizontal;}
  var materials=new Dictionary<Material,Material>();int missing=0;
  foreach(var r in model.GetComponentsInChildren<Renderer>(true)){
   var slots=r.sharedMaterials;for(int i=0;i<slots.Length;i++)if(slots[i]){if(!materials.TryGetValue(slots[i],out var converted)){converted=Convert(slots[i],data);materials.Add(slots[i],converted);if(!(converted.HasProperty("_BaseColorMap")?converted.GetTexture("_BaseColorMap"):converted.GetTexture("_UnlitColorMap")))missing++;}slots[i]=converted;}r.sharedMaterials=slots;
   if(r is SkinnedMeshRenderer sk)sk.updateWhenOffscreen=true;
   if(slots.Any(m=>m&&m.name.ToLowerInvariant().Contains("lava"))){var motion=r.gameObject.AddComponent<LavaSurfaceMotion>();motion.flow=new Vector2(.009f,.004f);motion.pulse=.07f;}
  }
  var rig=model.AddComponent<Ev430CurveRig>();rig.data=AssetDatabase.LoadAssetAtPath<Ev430CurveSet>(F+"Datos/Curvas_originales.asset");if(!rig.data||rig.data.transforms.Length==0)throw new Exception("Faltan curvas preparadas.");rig.Evaluate(rig.data.duration,true);
  sequence.rig=rig;sequence.shotCameras=model.GetComponentsInChildren<Camera>(true).Where(c=>c.name.StartsWith("Camera_")).ToArray();sequence.silver=model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="chr_Silver_HD.001");sequence.silverFullMesh=sequence.silver.sharedMesh;sequence.silverArmsMesh=ArmsMesh(sequence.silver);
  var sonic=model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="chr_Sonic_HD.001");sequence.endSonicFoot=Feet(sonic);var silverFoot=Feet(sequence.silver);sequence.endForward=Vector3.ProjectOnPlane(silverFoot-sequence.endSonicFoot,Vector3.up).normalized;
  var cameraGO=new GameObject("ev430 cámara de montaje",typeof(Camera),typeof(HDAdditionalCameraData));cameraGO.transform.SetParent(b.transform,false);var output=cameraGO.GetComponent<Camera>();output.cullingMask=1<<31;output.depth=30;output.clearFlags=CameraClearFlags.Skybox;output.enabled=false;sequence.outputCamera=output;var hd=cameraGO.GetComponent<HDAdditionalCameraData>();hd.antialiasing=HDAdditionalCameraData.AntialiasingMode.SubpixelMorphologicalAntiAliasing;hd.volumeLayerMask=~0;
  var vg=new GameObject("ev430 atmósfera local",typeof(Volume));vg.transform.SetParent(b.transform,false);vg.layer=31;var volume=vg.GetComponent<Volume>();volume.isGlobal=true;volume.priority=150;volume.sharedProfile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/SonicXInfinite/Integracion/Materiales/SilverAmbiente/CrisisCity_Atmosfera.asset");sequence.cinematicVolume=volume;
  var audioGO=new GameObject("ev430 efectos originales",typeof(AudioSource));audioGO.transform.SetParent(b.transform,false);var audio=audioGO.GetComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=0;audio.loop=false;audio.volume=.85f;
  var mixer=Resources.Load<UnityEngine.Audio.AudioMixer>("Audio/RadicalHighMix");audio.outputAudioMixerGroup=mixer.FindMatchingGroups("Effects").FirstOrDefault()??mixer.FindMatchingGroups("Efectos").FirstOrDefault();sequence.effects=audio;
  string timelinePath=F+"ev430_3D.playable";var timeline=AssetDatabase.LoadAssetAtPath<TimelineAsset>(timelinePath);if(!timeline){timeline=ScriptableObject.CreateInstance<TimelineAsset>();AssetDatabase.CreateAsset(timeline,timelinePath);}else foreach(var tr in timeline.GetOutputTracks().ToArray())timeline.DeleteTrack(tr);
  timeline.editorSettings.frameRate=30;timeline.durationMode=TimelineAsset.DurationMode.FixedLength;timeline.fixedDuration=16;
  var ct=timeline.CreateTrack<ControlTrack>(null,"Curvas originales FBX · 30 FPS");var control=ct.CreateDefaultClip();control.start=0;control.duration=16;var ca=(ControlPlayableAsset)control.asset;ca.active=false;ca.updateDirector=false;ca.updateParticle=false;ca.updateITimeControl=true;ca.searchHierarchy=false;var reference=new PropertyName("ev430_original_curves");ca.sourceGameObject.exposedName=reference;
  var at=timeline.CreateTrack<AudioTrack>(null,"5532 ev430 · solo efectos");var sound=at.CreateDefaultClip();var aa=(AudioPlayableAsset)sound.asset;aa.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SonicXInfinite/Integracion/Audio/Silver/Intro3D/5532_ev430_Efectos.wav");sound.duration=Mathf.Min(16,aa.clip.length);
  var director=b.presentation.director;if(!director){var dg=new GameObject("ev430 Timeline 3D");dg.transform.SetParent(b.transform,false);director=dg.AddComponent<PlayableDirector>();}director.playOnAwake=false;director.timeUpdateMode=DirectorUpdateMode.GameTime;director.extrapolationMode=DirectorWrapMode.None;director.playableAsset=timeline;director.SetReferenceValue(reference,model);director.SetGenericBinding(at,audio);sequence.director=director;sequence.montageJson=AssetDatabase.LoadAssetAtPath<TextAsset>(F+"Datos/ev430_runtime.json");
  var canvasGO=new GameObject("ev430 márgenes cinematográficos",typeof(RectTransform),typeof(Canvas));canvasGO.transform.SetParent(b.transform,false);var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32750;sequence.barsCanvas=canvas;sequence.bars=new RectTransform[4];for(int i=0;i<4;i++){var go=new GameObject("Margen "+i,typeof(RectTransform),typeof(Image));go.transform.SetParent(canvasGO.transform,false);go.GetComponent<Image>().color=Color.black;go.GetComponent<Image>().raycastTarget=false;sequence.bars[i]=go.GetComponent<RectTransform>();}
  var psiGO=new GameObject("ev430 pulso celeste",typeof(ParticleSystem));psiGO.transform.SetParent(b.transform,false);var ps=psiGO.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.playOnAwake=false;main.loop=false;main.duration=.6f;main.startLifetime=.5f;main.startSpeed=.07f;main.startSize=.09f;main.maxParticles=20;var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,18)});var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.04f;var mat=new Material(Shader.Find("HDRP/Unlit"));mat.name="Pulso celeste de telequinesis";mat.SetColor("_UnlitColor",new Color(.15f,1,1.6f));mat.SetColor("_EmissiveColor",new Color(.15f,1,1.6f)*2);AssetDatabase.CreateAsset(mat,F+"Materiales/Pulso_telequinesis.mat");ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=mat;sequence.psiFlash=ps;sequence.psiHand=sequence.silver.bones.First(t=>t.name=="Hand_R");
  if(b.presentation.video){b.presentation.video.enabled=false;EditorUtility.SetDirty(b.presentation.video);}b.presentation.video=null;b.presentation.sequence3D=sequence;
  foreach(var video in Object.FindObjectsByType<VideoPlayer>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(v=>v.gameObject.scene==scene)){video.Stop();video.playOnAwake=false;video.enabled=false;}
  if(b.presentation.director)b.presentation.director.playOnAwake=false;if(b.presentation.cinematicCamera)b.presentation.cinematicCamera.enabled=false;
  rig.Evaluate(0,true);sequence.Cancel();EditorUtility.SetDirty(b.presentation);EditorUtility.SetDirty(sequence);EditorUtility.SetDirty(timeline);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  File.WriteAllText(Q+"ev430_scene_audit.txt",$"Model renderers={model.GetComponentsInChildren<Renderer>(true).Length}; materials={materials.Count}; without diffuse={missing}; cameras={sequence.shotCameras.Length}; clip seconds={rig.data.duration}; offset={rig.data.sourceOffset}; endSonic={sequence.endSonicFoot}; endForward={sequence.endForward}; sound={aa.clip.length}; Timeline=16 seconds at 30 FPS.\n");
 }
}

