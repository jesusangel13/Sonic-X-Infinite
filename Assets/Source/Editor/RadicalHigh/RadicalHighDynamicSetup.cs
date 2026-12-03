using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighDynamicSetup
{
 public const string Folder="Backups/RadicalHigh_20261015_before_dynamic_destruction";
 const string Props="Assets/Source/Models/Props/";
 const string Prefabs="Assets/Source/Prefabs/HE1/Common/RadicalHigh/";
 static readonly string[] Packages={"asia_building","asian_themed_low_poly_night_city_buildings","various_low-poly_street_lights","abandoned_street_lights_pack","traffic_barricade","traffic_light"};
 static StringBuilder report=new();
 static RadicalHighDynamicSetup(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/setup.request"))return;File.Delete(Folder+"/setup.request");Apply();}
 static string Safe(string n)=>System.Text.RegularExpressions.Regex.Replace(n,@"[^\w.-]","_");
 static string Key(string n)=>Safe(n.Split('.')[0]).ToLowerInvariant();
 static Material Mat(string path,Color color,float glow=0)
 {
  var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(m,path);}m.enableInstancing=true;m.SetColor("_BaseColor",color);m.SetColor("_EmissiveColor",color*glow);HDMaterial.ValidateMaterial(m);return m;
 }
 static void Import()
 {
  foreach(var pack in Packages)
  {
   string folder=Props+pack+"/";var gltf=JObject.Parse(File.ReadAllText(folder+"scene.gltf"));
   Texture2D Texture(JToken tok){if(tok==null)return null;int img=(int)gltf["textures"][(int)tok["index"]]["source"];return AssetDatabase.LoadAssetAtPath<Texture2D>(folder+Uri.UnescapeDataString((string)gltf["images"][img]["uri"]));}
   foreach(var tex in (Directory.Exists(folder+"textures/")?Directory.GetFiles(folder+"textures/","*",SearchOption.TopDirectoryOnly):Array.Empty<string>()).Where(p=>!p.EndsWith(".meta")))
   {var ti=AssetImporter.GetAtPath(tex.Replace('\\','/')) as TextureImporter;if(!ti)continue;ti.maxTextureSize=pack.Contains("building")?2048:1024;ti.textureCompression=TextureImporterCompression.Compressed;ti.sRGBTexture=!tex.Contains("normal")&&!tex.Contains("Roughness")&&!tex.Contains("HDRPMask");if(tex.Contains("normal"))ti.textureType=TextureImporterType.NormalMap;ti.SaveAndReimport();}
   var mats=new Dictionary<string,Material>();
   foreach(var src in gltf["materials"])
   {
    string key=Key((string)src["name"]);if(mats.ContainsKey(key))continue;
    var m=Mat(folder+key+"_HDRP.mat",Color.white);var pbr=src["pbrMetallicRoughness"];var c=pbr?["baseColorFactor"] as JArray;m.SetColor("_BaseColor",c!=null?new Color((float)c[0],(float)c[1],(float)c[2],(float)c[3]):Color.white);m.SetTexture("_BaseColorMap",Texture(pbr?["baseColorTexture"]));m.SetFloat("_Smoothness",1-((float?)pbr?["roughnessFactor"]??.6f));m.SetFloat("_Metallic",(float?)pbr?["metallicFactor"]??0);m.SetTexture("_NormalMap",Texture(src["normalTexture"]));
    var orm=Texture(pbr?["metallicRoughnessTexture"]);if(orm)m.SetTexture("_MaskMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(AssetDatabase.GetAssetPath(orm),null)+"_HDRPMask.png"));
    var emission=Texture(src["emissiveTexture"]);m.SetTexture("_EmissiveColorMap",emission);m.SetColor("_EmissiveColor",emission?Color.white*3:key=="light"?new Color(2,2.5f,3):Color.black);m.SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(m);mats[key]=m;EditorUtility.SetDirty(m);
   }
   foreach(var file in Directory.GetFiles(folder,"*.fbx"))
   {
    var path=file.Replace('\\','/');var importer=AssetImporter.GetAtPath(path) as ModelImporter;if(!importer)continue;importer.importCameras=false;importer.importLights=false;importer.importAnimation=false;importer.isReadable=true;
    var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);foreach(var old in model.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())if(mats.TryGetValue(Key(old.name),out var replacement))importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),old.name),replacement);
    importer.SaveAndReimport();
   }
   report.AppendLine("Imported "+pack+" HDRP materials="+mats.Count);
  }
 }
 static ParticleSystem Particle(Transform parent,string name,Color color,bool loop)
 {
  var template=Object.FindAnyObjectByType<RadicalHighImpactPool>().GetComponentsInChildren<ParticleSystem>(true).First();var p=Object.Instantiate(template,parent);p.name=name;p.transform.localPosition=Vector3.up;p.gameObject.SetActive(true);p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=p.main;main.loop=loop;main.playOnAwake=false;main.stopAction=ParticleSystemStopAction.None;main.startLifetime=loop?1.3f:.3f;main.startSize=loop?.65f:.15f;main.startSpeed=loop?1.8f:5;main.startColor=color;main.maxParticles=loop?24:10;var em=p.emission;em.rateOverTime=loop?8:0;em.SetBursts(loop?Array.Empty<ParticleSystem.Burst>():new[]{new ParticleSystem.Burst(0,8)});var a=p.GetComponent<AudioSource>();if(a)Object.DestroyImmediate(a);return p;
 }
 public static void Configure(GameObject root,RadicalHighDestructionSequence.DestructionKind kind,int hits)
 {
  var d=root.GetComponent<RadicalHighDestructible>();if(!d)d=root.AddComponent<RadicalHighDestructible>();d.ConfigureHealth(hits,kind==RadicalHighDestructionSequence.DestructionKind.Helicopter?10:5);d.SetRecycling(true);
  var s=root.GetComponent<RadicalHighDestructionSequence>();if(!s)s=root.AddComponent<RadicalHighDestructionSequence>();s.kind=kind;s.reactionDuration=kind==RadicalHighDestructionSequence.DestructionKind.Helicopter?3.2f:2.4f;s.cleanupDuration=kind==RadicalHighDestructionSequence.DestructionKind.Helicopter?5.5f:6;
  if(!s.smoke)s.smoke=Particle(root.transform,"Damage Smoke",new Color(.16f,.17f,.2f,.55f),true);if(!s.sparks)s.sparks=Particle(root.transform,"Impact Sparks",new Color(1,.5f,.1f),false);
  s.impactAudio=root.GetComponent<RadicalHighTrafficAgent>()?.collisionAudio;
  if(!s.impactAudio){var a=new GameObject("Damage Impact 3D");a.transform.SetParent(root.transform,false);s.impactAudio=a.AddComponent<AudioSource>();s.impactAudio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Source/Scenes/Stages/radical highway/Arcade Impact.wav");s.impactAudio.playOnAwake=false;s.impactAudio.spatialBlend=1;s.impactAudio.volume=.5f;s.impactAudio.minDistance=5;s.impactAudio.maxDistance=120;}
 }
 static GameObject Fit(GameObject model,Transform parent,float height)
 {
  var g=(GameObject)PrefabUtility.InstantiatePrefab(model);g.transform.SetParent(parent,false);var b=RadicalHighExpansionBuilder.BoundsOf(g);g.transform.localScale*=height/b.size.y;b=RadicalHighExpansionBuilder.BoundsOf(g);g.transform.position+=parent.position-new Vector3(b.center.x,b.min.y,b.center.z);return g;
 }
 static void Target(GameObject g,Vector3 at)
 {
  g.layer=LayerMask.NameToLayer("Breakable");var t=new GameObject("Homing Target");t.transform.SetParent(g.transform,false);t.transform.localPosition=at;t.layer=LayerMask.NameToLayer("Homing");t.AddComponent<SphereCollider>().isTrigger=true;t.AddComponent<HomingTarget>().SetDistanceThreshold(.85f);
 }
 static GameObject Barrier(string file,int index)
 {
  var root=new GameObject("Destructible Construction Barrier "+index);var visual=Fit(AssetDatabase.LoadAssetAtPath<GameObject>(file),root.transform,1.5f);var bounds=RadicalHighExpansionBuilder.BoundsOf(visual);var box=root.AddComponent<BoxCollider>();box.center=bounds.center;box.size=bounds.size;
  Target(root,Vector3.up*.9f);Configure(root,RadicalHighDestructionSequence.DestructionKind.Barricade,1);
  var s=root.GetComponent<RadicalHighDestructionSequence>();var pieces=new List<Rigidbody>();
  foreach(var f in visual.GetComponentsInChildren<MeshFilter>())
  {
   var source=f.sharedMesh;var verts=source.vertices;var uv=source.uv;var triangles=source.triangles;var matrix=root.transform.worldToLocalMatrix*f.transform.localToWorldMatrix;var groups=new List<int>[6];for(int i=0;i<6;i++)groups[i]=new();
   for(int i=0;i<triangles.Length;i+=3){var c=matrix.MultiplyPoint3x4((verts[triangles[i]]+verts[triangles[i+1]]+verts[triangles[i+2]])/3);int row=Mathf.Clamp((int)(c.y/1.51f*3),0,2);int side=c.x>0?1:0;groups[row*2+side].AddRange(new[]{triangles[i],triangles[i+1],triangles[i+2]});}
   for(int group=0;group<6;group++)
   {
    var ids=groups[group].Distinct().ToArray();if(ids.Length<3)continue;var points=ids.Select(i=>matrix.MultiplyPoint3x4(verts[i])).ToArray();var b=new Bounds(points[0],Vector3.zero);foreach(var p in points)b.Encapsulate(p);var mesh=new Mesh{name="Barrier Fragment "+group,indexFormat=IndexFormat.UInt32};mesh.vertices=points.Select(p=>p-b.center).ToArray();if(uv.Length==verts.Length)mesh.uv=ids.Select(i=>uv[i]).ToArray();var map=ids.Select((v,i)=>(v,i)).ToDictionary(p=>p.v,p=>p.i);mesh.triangles=groups[group].Select(i=>map[i]).ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Props+"traffic_barricade/Fragment_"+index+"_"+group+".asset");var part=new GameObject("Panel and support fragment "+group);part.transform.SetParent(root.transform,false);part.transform.localPosition=b.center;part.AddComponent<MeshFilter>().sharedMesh=mesh;part.AddComponent<MeshRenderer>().sharedMaterial=f.GetComponent<Renderer>().sharedMaterial;part.AddComponent<BoxCollider>().size=Vector3.Max(b.size,Vector3.one*.05f);var rb=part.AddComponent<Rigidbody>();rb.mass=4;rb.isKinematic=true;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;pieces.Add(rb);part.SetActive(false);
   }
  }
  s.fragments=pieces.ToArray();var path=Prefabs+"Construction Barrier "+index+".prefab";var saved=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return saved;
 }
 public static void Apply()
 {
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.name!="radicalHigh")throw new InvalidOperationException("Radical Highway must be open");EditorSceneManager.SaveScene(scene,Folder+"/radicalHigh.saved-current.unity",true);Import();
  var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();
  foreach(var file in Directory.GetFiles(Prefabs,"*.prefab").Where(p=>p.Contains("Nissan")||p.Contains("Lexus")))
  {var path=file.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(path);try{Configure(root,RadicalHighDestructionSequence.DestructionKind.Vehicle,1);PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}}
  foreach(var a in Object.FindObjectsByType<RadicalHighTrafficAgent>())Configure(a.gameObject,RadicalHighDestructionSequence.DestructionKind.Vehicle,1);
  var jet=Object.FindObjectsByType<RadicalHighAirEncounter>().First(a=>a.jet);
  foreach(var air in Object.FindObjectsByType<RadicalHighAirEncounter>().Where(a=>!a.jet)){Configure(air.gameObject,RadicalHighDestructionSequence.DestructionKind.Helicopter,3);air.GetComponent<RadicalHighDestructionSequence>().buildingTargets=jet.buildingTargets;air.GetComponent<RadicalHighDestructible>().SetImpactPool(director.impacts);}
  var parent=GameObject.Find("RadicalHigh Urban Detail");if(parent)throw new InvalidOperationException("Urban detail already integrated; refusing duplicate objects");parent=new GameObject("RadicalHigh Urban Detail");
  var barriers=Directory.GetFiles(Props+"traffic_barricade","Barrier_*.fbx").OrderBy(p=>p).Select((p,i)=>Barrier(p.Replace('\\','/'),i)).ToArray();
  int barricadeCount=0,ringCount=0,poleCount=0;
  var ring=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/Ring.prefab");var ringGroup=new GameObject("Native Ring Triplets");ringGroup.transform.SetParent(parent.transform);
  var signal=AssetDatabase.LoadAssetAtPath<GameObject>(Props+"traffic_light/Signal.fbx");var poles=Directory.GetFiles(Props+"abandoned_street_lights_pack","Pole_*.fbx").Select(p=>AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\','/'))).ToArray();
  foreach(var road in director.roads.sectors){road.Prepare();if(road.Length<110)continue;int n=Array.IndexOf(director.roads.sectors,road);
   float d=Mathf.Clamp(road.Length*.45f,30,road.Length-45);var p=road.Sample(d,out var h);var side=Vector3.Cross(Vector3.up,h).normalized;
   var group=new GameObject(road.name+" - three rings");group.transform.SetParent(ringGroup.transform);
   for(int i=0;i<3;i++){var g=(GameObject)PrefabUtility.InstantiatePrefab(ring);g.transform.SetParent(group.transform);g.transform.position=road.Sample(d+i*4,out _)+Vector3.up*1;ringCount++;}
   if(n%3==0){var b=(GameObject)PrefabUtility.InstantiatePrefab(barriers[n%barriers.Length]);b.transform.SetParent(parent.transform);b.transform.SetPositionAndRotation(p+side*4.5f,Quaternion.LookRotation(h));b.GetComponent<RadicalHighDestructible>().SetImpactPool(director.impacts);barricadeCount++;}
   if(n%4==0){var pole=Fit(poles[n%poles.Length],parent.transform,8);pole.transform.position+=p+side*10-parent.transform.position;pole.transform.rotation=Quaternion.LookRotation(h);pole.name="Supplied Utility Pole "+n;poleCount++;if(n%8==0){var sig=Fit(signal,parent.transform,4.5f);sig.transform.position+=p-side*8-parent.transform.position;sig.transform.rotation=Quaternion.LookRotation(-h);sig.name="Supplied Traffic Signal "+n;}}
  }
  // Replace a limited selection of existing skyline visuals, keeping their original colliders.
  var towers=GameObject.Find("RadicalHigh Supplied City").transform.Cast<Transform>().ToArray();var models=Directory.GetFiles(Props+"asian_themed_low_poly_night_city_buildings","Tower_*.fbx").OrderBy(p=>p).Select(p=>AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\','/'))).ToArray();int replaced=0;
  for(int i=0;i<towers.Length;i+=11)
  {
   var tower=towers[i];var box=tower.GetComponent<BoxCollider>();if(!box)continue;var target=box.bounds;
   foreach(var r in tower.GetComponentsInChildren<Renderer>())r.enabled=false;
   var model=i%33==0?AssetDatabase.LoadAssetAtPath<GameObject>(Props+"asia_building/Building.fbx"):models[replaced%models.Length];var g=Fit(model,tower,target.size.y);var b=RadicalHighExpansionBuilder.BoundsOf(g);g.transform.localScale=Vector3.Scale(g.transform.localScale,new Vector3(target.size.x*.96f/b.size.x,1,target.size.z*.96f/b.size.z));b=RadicalHighExpansionBuilder.BoundsOf(g);g.transform.position+=new Vector3(target.center.x,target.min.y,target.center.z)-new Vector3(b.center.x,b.min.y,b.center.z);var lod=tower.GetComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.006f,g.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();replaced++;
  }
  ReplaceLamps(parent.transform);
  foreach(var renderer in parent.GetComponentsInChildren<MeshRenderer>()){renderer.shadowCastingMode=ShadowCastingMode.Off;foreach(var m in renderer.sharedMaterials)if(m)m.enableInstancing=true;}
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);report.AppendLine($"Integrated: barriers={barricadeCount}, rings={ringCount} groups={ringCount/3}, poles={poleCount}, selected skyline replacements={replaced}");File.WriteAllText(Folder+"/integration.txt",report.ToString());
 }
 static void ReplaceLamps(Transform parent)
 {
  var map=GameObject.Find("Radical_Highway_Master");var candidates=map.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.enabled&&(r.name.Contains("Farola")||r.name.Contains("Poste_Luz"))).ToArray();var models=Directory.GetFiles(Props+"various_low-poly_street_lights","Lamp_*.fbx").OrderBy(p=>p).Select(p=>AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\','/'))).ToArray();int count=0;
  foreach(var cluster in candidates.GroupBy(r=>r.name.Replace("_LED","").Replace("_Poste","").Replace("_Brazo","").Replace("_Luz","")))
  {
   var list=cluster.ToArray();if(list.Length==0)continue;var b=list[0].bounds;foreach(var r in list)b.Encapsulate(r.bounds);if(b.size.y<1)continue;var g=Fit(models[count%models.Length],parent,Mathf.Clamp(b.size.y,5,8));g.transform.position+=new Vector3(b.center.x,b.min.y,b.center.z)-parent.position;g.name="Supplied Street Lamp "+count;foreach(var old in list)old.enabled=false;count++;
  }
  report.AppendLine("Replaced lamp clusters="+count+" candidates="+candidates.Length);
 }
}
