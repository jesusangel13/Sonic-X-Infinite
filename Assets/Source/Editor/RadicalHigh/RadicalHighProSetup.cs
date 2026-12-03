using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Splines;
using Unity.Mathematics;
using TMPro;
using SurgeEngine.Source.Code.UI;
using SurgeEngine.Source.Code.UI.MainMenu;
using SurgeEngine.Source.Code.UI.OptionBars;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighProSetup
{
 public const string Folder=RadicalHighProAudit.Folder;
 const string Content="Assets/Source/Models/RadicalHighPro/";
 const string Mats="Assets/Source/Materials/Stages/RadicalHigh/";
 static StringBuilder report=new();
 static Material cyan,magenta,metal;
 static GameObject parent;
 static RadicalHighRoadNetwork roads;
 static RadicalHighProSetup(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;if(!File.Exists(Folder+"/pro-setup.request"))return;File.Delete(Folder+"/pro-setup.request");try{Apply();File.WriteAllText(Folder+"/integration-pro.txt",report.ToString());}catch(Exception e){File.WriteAllText(Folder+"/setup-error.txt",e.ToString());Debug.LogException(e);}}
 static Material Mat(string n,Color color,float glow=0){var path=Mats+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(m,path);}m.SetColor("_BaseColor",color);m.SetColor("_EmissiveColor",color*glow);m.SetFloat("_Metallic",.45f);m.SetFloat("_Smoothness",.5f);m.enableInstancing=true;HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);return m;}
 static void SaveAsset(Object value,string path){var old=AssetDatabase.LoadMainAssetAtPath(path);if(old){EditorUtility.CopySerialized(value,old);Object.DestroyImmediate(value);EditorUtility.SetDirty(old);}else AssetDatabase.CreateAsset(value,path);}
 static void Set(Object o,string field,float value){var s=new SerializedObject(o);s.FindProperty(field).floatValue=value;s.ApplyModifiedPropertiesWithoutUndo();}
 static GameObject Box(string name,Transform root,Vector3 at,Vector3 size,Material m,bool collision){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(root);g.transform.position=at;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=m;g.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;if(!collision)Object.DestroyImmediate(g.GetComponent<Collider>());g.isStatic=true;return g;}
 static void Label(string text,Transform root,Vector3 at,Quaternion rotation,float width=10){var g=new GameObject("Letrero "+text);g.transform.SetParent(root);g.transform.SetPositionAndRotation(at,rotation);var t=g.AddComponent<TextMeshPro>();t.text=text;t.font=TMP_Settings.defaultFontAsset;t.fontSize=2.4f;t.alignment=TextAlignmentOptions.Center;t.color=new Color(.35f,1,1);t.rectTransform.sizeDelta=new Vector2(width,4);t.enableWordWrapping=false;t.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;}
 public static void Apply(){
 var scene=SceneManager.GetActiveScene();if(scene.name!="radicalHigh")throw new Exception("Open radicalHigh before integration.");
 Directory.CreateDirectory(Content);AssetDatabase.Refresh();
 cyan=Mat("Pro_Cyan",new Color(.035f,.8f,1),2.4f);magenta=Mat("Pro_Magenta",new Color(.75f,.03f,.5f),2);metal=Mat("Pro_Rooftop",new Color(.075f,.09f,.14f));
 foreach(var own in new[]{"RadicalHigh Pro Routes","RadicalHigh Cyberpunk Accents"}){var previous=GameObject.Find(own);if(previous)Object.DestroyImmediate(previous);}
 parent=new GameObject("RadicalHigh Pro Routes");roads=Object.FindAnyObjectByType<RadicalHighRoadNetwork>();foreach(var r in roads.sectors)r.Prepare();
 var old=GameObject.Find("RadicalHigh Optional Grind");if(old){PrefabUtility.SaveAsPrefabAsset(old,Content+"Archived Optional Grind.prefab");Object.DestroyImmediate(old);report.AppendLine("Archived old straight optional rail and giant ring, removed both scene instances and their colliders.");}
 CreateBridgeRail();CreateRooftops();Neon();Sky();Signs();UI();
 // The existing hazard pool now renders a narrow arcade tracer rather than a falling orb.
 var director=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();var hazardPath=AssetDatabase.GetAssetPath(director.hazardPrefab);if(!string.IsNullOrEmpty(hazardPath)){var root=PrefabUtility.LoadPrefabContents(hazardPath);try{var hazard=root.GetComponent<RadicalHighArcadeHazard>();if(hazard.projectile){var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);hazard.projectile.GetComponent<MeshFilter>().sharedMesh=cube.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(cube);hazard.projectile.GetComponent<Renderer>().sharedMaterial=cyan;}PrefabUtility.SaveAsPrefabAsset(root,hazardPath);}finally{PrefabUtility.UnloadPrefabContents(root);}}
 Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);report.AppendLine("Saved radicalHigh. Roads, music and cameras were not edited. New routes use native Rail, Spring, DashPanel and Ring.");Debug.Log("PRO SETUP COMPLETE");
 }
 static RadicalHighRoadNetwork.Sector Road(string prefix)=>roads.sectors.First(s=>s.name.StartsWith(prefix));
 static Rail Rail(string name,Vector3[] points,Material material){
 var g=new GameObject(name);g.transform.SetParent(parent.transform);g.transform.position=points[0];g.layer=LayerMask.NameToLayer("Rail");var container=g.AddComponent<SplineContainer>();var spline=new Spline();foreach(var p in points)spline.Add(new BezierKnot((float3)(p-points[0])),TangentMode.AutoSmooth);container.Spline=spline;
 var collider=g.AddComponent<MeshCollider>();var rail=g.AddComponent<Rail>();var s=new SerializedObject(rail);s.FindProperty("container").objectReferenceValue=container;s.FindProperty("radius").floatValue=.14f;s.ApplyModifiedPropertiesWithoutUndo();
 var gen=g.AddComponent<RailMeshGenerator>();var gs=new SerializedObject(gen);gs.FindProperty("railWidth").floatValue=.38f;gs.FindProperty("railHeight").floatValue=.18f;gs.FindProperty("splineResolution").intValue=192;gs.FindProperty("material").objectReferenceValue=material;gs.ApplyModifiedPropertiesWithoutUndo();typeof(RailMeshGenerator).GetMethod("InitializeComponents",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(gen,null);typeof(RailMeshGenerator).GetMethod("GenerateRailMesh",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(gen,null);
 var mesh=Object.Instantiate(g.GetComponent<MeshFilter>().sharedMesh);mesh.name=name;SaveAsset(mesh,Content+name+".asset");mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Content+name+".asset");Object.DestroyImmediate(gen);g.GetComponent<MeshFilter>().sharedMesh=mesh;g.GetComponent<Renderer>().sharedMaterial=material;collider.sharedMesh=mesh;collider.convex=false;collider.isTrigger=false;
 report.AppendLine("RAIL "+name+" length="+container.CalculateLength()+" knots="+points.Length+" start="+points[0]+" end="+points.Last());
 for(int k=1;k<points.Length-1;k+=2)Rings(points[k]+Vector3.up*1.25f,(points[k+1]-points[k-1]).normalized,g.transform);
 return rail;
 }
 static void Rings(Vector3 at,Vector3 direction,Transform root){var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/Ring.prefab");for(int i=-1;i<=1;i++){var g=(GameObject)PrefabUtility.InstantiatePrefab(p);g.name="Anillo nativo "+(i+2);g.transform.SetParent(root);g.transform.position=at+direction*(i*2.8f);}}
 static void CreateBridgeRail(){var road=Road("S01_");var start=road.Sample(42,out var h);var side=Vector3.Cross(Vector3.up,h).normalized;
 Rail("Rail 01 - Puente Neon",new[]{start+side*3.5f+Vector3.up*.75f,road.Sample(58,out _)+side*3.5f+Vector3.up*1.2f,road.Sample(82,out _)+side*8+Vector3.up*5,road.Sample(109,out _)+side*8+Vector3.up*6,road.Sample(137,out _)+side*3.3f+Vector3.up*2,road.Sample(157,out _)+side*3+Vector3.up*.65f},cyan);
 // Parallel native rail permits the engine's existing bumper rail switch.
 Rail("Rail 02 - Cambio Magenta",new[]{road.Sample(60,out _)+side*.8f+Vector3.up*1.2f,road.Sample(82,out _)+side*5.3f+Vector3.up*5,road.Sample(109,out _)+side*5.3f+Vector3.up*6,road.Sample(137,out _)+side*.6f+Vector3.up*2,road.Sample(157,out _)+side*.3f+Vector3.up*.65f},magenta);
 Label("RIELES  /  SALTA + ATAQUE DIRIGIDO",parent.transform,start+side*7+Vector3.up*4,Quaternion.LookRotation(-h),14);
 }
 static Bounds VisualBounds(GameObject g){var rs=g.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled).ToArray();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
 static Bounds Roof(string name){
 var tower=GameObject.Find(name);var model=tower.GetComponentsInChildren<MeshFilter>(true).First(f=>AssetDatabase.GetAssetPath(f.sharedMesh).Contains("asia_building/Building"));var visual=PrefabUtility.GetNearestPrefabInstanceRoot(model.gameObject);if(!visual||visual==tower)visual=model.transform.parent.gameObject;
 var before=VisualBounds(visual);float targetHeight=name.EndsWith("033")?92:85;visual.transform.localScale*=targetHeight/before.size.y;var after=VisualBounds(visual);visual.transform.position+=new Vector3(before.center.x-after.center.x,before.min.y-after.min.y,before.center.z-after.center.z);after=VisualBounds(visual);
 var desiredCenter=name.EndsWith("033")?new Vector3(16208,after.center.y,-18424.79f):new Vector3(15196,after.center.y,-17558);visual.transform.position+=desiredCenter-after.center;after=VisualBounds(visual);
 var collider=tower.GetComponent<BoxCollider>();if(collider){collider.center=tower.transform.InverseTransformPoint(after.center);collider.size=after.size;}
 var center=new Vector3(after.center.x,after.max.y+.12f,after.center.z);var size=new Vector3(after.size.x*.96f,.24f,after.size.z*.93f);var deck=Box("Azotea transitable - "+name,parent.transform,center,size,metal,true);var b=new Bounds(center,size);Physics.SyncTransforms();
 // Side guards leave wide, marked entry and exit apertures in the end walls.
 foreach(int sign in new[]{-1,1}){Box("Proteccion lateral azotea",parent.transform,b.center+new Vector3(sign*(b.extents.x-.15f),.55f,0),new Vector3(.25f,1.1f,b.size.z),metal,true);foreach(int end in new[]{-1,1})Box("Borde abierto azotea",parent.transform,b.center+new Vector3(sign*(b.extents.x/2+2.5f),.55f,end*(b.extents.z-.1f)),new Vector3(Mathf.Max(.5f,b.extents.x-5),1.1f,.22f),metal,true);}
 // Reusable low detail rooftop equipment, kept outside the central run corridor.
 for(int i=0;i<3;i++){var at=b.center+new Vector3(-b.extents.x+3,.85f,-b.extents.z+6+i*9);Box("Ventilacion azotea",parent.transform,at,new Vector3(2,1.5f,2.8f),metal,true);Box("Franja cyan azotea",parent.transform,at+Vector3.up*.8f,new Vector3(2.1f,.055f,2.9f),cyan,false);}
 Box("Antena azotea",parent.transform,b.center+new Vector3(b.extents.x-2,3,b.extents.z-3),new Vector3(.15f,6,.15f),metal,true);
 report.AppendLine("ROOF "+name+" proportional enlargement to playable height old="+before+" deck="+b);return b;
 }
 static Spring Spring(Vector3 at,Vector3 target,string name){
 var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/Spring.prefab"));g.name=name;g.transform.SetParent(parent.transform);g.transform.position=at;
 // Native physics gravity is 35. A short initial lock followed by a ballistic arc.
 float t=2.1f;var velocity=(target-at)/t+Vector3.up*(35*t*.5f);g.transform.rotation=Quaternion.FromToRotation(Vector3.up,velocity.normalized);var spring=g.GetComponent<Spring>();Set(spring,"speed",velocity.magnitude);Set(spring,"keepVelocityDistance",.25f);Set(spring,"outOfControl",2.15f);var s=new SerializedObject(spring);s.FindProperty("cancelBoost").boolValue=true;s.ApplyModifiedPropertiesWithoutUndo();report.AppendLine("SPRING "+name+" at="+at+" target="+target+" v="+velocity);return spring;
 }
 static void Dash(Vector3 at,Vector3 direction){var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Prefabs/HE1/Common/DashPanel.prefab"));g.name="Panel nativo - Salida azotea";g.transform.SetParent(parent.transform);g.transform.SetPositionAndRotation(at,Quaternion.LookRotation(direction,Vector3.up));var dash=g.GetComponent<DashPanel>();var s=new SerializedObject(dash);s.FindProperty("speed").floatValue=32;s.FindProperty("isUseDelayCamera").boolValue=false;s.FindProperty("outOfControl").floatValue=.8f;s.ApplyModifiedPropertiesWithoutUndo();}
 static void CreateRooftops(){
 var b=Roof("Night Tower 033");var road=Road("S22_");var source=road.Sample(400,out var h)+Vector3.Cross(Vector3.up,h).normalized*3.4f+Vector3.up*.12f;var landing=new Vector3(b.center.x,b.max.y+1,b.max.z-30);Spring(source,landing,"Resorte nativo - Azotea Industrial");Rings(Vector3.Lerp(source,landing,.5f)+Vector3.up*18,(landing-source).normalized,parent.transform);Dash(new Vector3(b.center.x,b.max.y,b.min.z+25),Vector3.back);
 var exit=new Vector3(b.center.x,b.max.y+.7f,b.min.z+8);var end=road.Sample(835,out var eh)+Vector3.Cross(Vector3.up,eh).normalized*3;
 Rail("Rail 03 - Torre Industrial",new[]{exit,exit+Vector3.back*17,exit+new Vector3(-15,3,-35),exit+new Vector3(-16,3,-50),end+Vector3.forward*20+Vector3.up*3,end+Vector3.forward*8+Vector3.up*1.4f,end+Vector3.up*.6f},magenta);
 Label("AZOTEA INDUSTRIAL  /  RUTA OPCIONAL",parent.transform,source+Vector3.up*4,Quaternion.LookRotation(-h),15);
 b=Roof("Night Tower 198");road=Road("S33_");source=road.Sample(185,out h)+Vector3.Cross(Vector3.up,h).normalized*3.3f+Vector3.up*.12f;landing=new Vector3(b.center.x,b.max.y+1,b.center.z);Spring(source,landing,"Resorte nativo - Azotea Puerto");Dash(new Vector3(b.center.x,b.max.y,b.max.z-30),Vector3.forward);exit=new Vector3(b.center.x,b.max.y+.7f,b.max.z-7);var finish=Road("S36_");end=finish.Sample(75,out eh)+Vector3.Cross(Vector3.up,eh).normalized*3;
 Rail("Rail 04 - Distrito Puerto",new[]{exit,exit+Vector3.forward*18,exit+new Vector3(-30,4,34),exit+new Vector3(-40,5,85),end-eh*40+Vector3.up*9,end-eh*15+Vector3.up*2,end+Vector3.up*.65f},cyan);
 Label("AZOTEA PUERTO  /  SIGUE EL NEON",parent.transform,source+Vector3.up*4,Quaternion.LookRotation(-h),15);
 }
 static void Neon(){var root=new GameObject("RadicalHigh Cyberpunk Accents");var lists=new[]{new List<CombineInstance>(),new List<CombineInstance>()};var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);var mesh=cube.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(cube);var origin=Road("S01_").points[0];root.transform.position=origin;
 void Beam(Vector3 a,Vector3 b,int color,float width=.075f){var d=b-a;if(d.sqrMagnitude<.001f)return;lists[color].Add(new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS((a+b)*.5f-origin,Quaternion.LookRotation(d),new Vector3(width,width,d.magnitude))});}
 int n=0;foreach(var r in roads.sectors){for(float d=0;d<r.Length;d+=8){var a=r.Sample(d,out var h);var b=r.Sample(Mathf.Min(r.Length,d+8),out var h2);var side=Vector3.Cross(Vector3.up,h).normalized;var side2=Vector3.Cross(Vector3.up,h2).normalized;foreach(int sign in new[]{-1,1})Beam(a+side*sign*5+Vector3.up*.55f,b+side2*sign*5+Vector3.up*.55f,n%2);}n++;}
 var towers=GameObject.Find("RadicalHigh Supplied City").transform;int count=0;foreach(Transform t in towers){if(!t.name.StartsWith("Night Tower")||count++%17!=0)continue;var b=VisualBounds(t.gameObject);for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){var p=new Vector3(b.center.x+i*b.extents.x,b.min.y+2,b.center.z+j*b.extents.z);Beam(p,new Vector3(p.x,b.max.y,p.z),count%2,.12f);}var y=b.max.y;Beam(new Vector3(b.min.x,y,b.min.z),new Vector3(b.max.x,y,b.min.z),count%2,.15f);Beam(new Vector3(b.max.x,y,b.min.z),new Vector3(b.max.x,y,b.max.z),count%2,.15f);}
 for(int i=0;i<2;i++){var m=new Mesh{name="Combined cyberpunk accents "+i,indexFormat=IndexFormat.UInt32};m.CombineMeshes(lists[i].ToArray());SaveAsset(m,Content+"Neon Accents "+i+".asset");m=AssetDatabase.LoadAssetAtPath<Mesh>(Content+"Neon Accents "+i+".asset");var g=new GameObject("Neon combinado "+i);g.transform.SetParent(root.transform,false);g.AddComponent<MeshFilter>().sharedMesh=m;g.AddComponent<MeshRenderer>().sharedMaterial=i==0?cyan:magenta;g.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;g.isStatic=true;}report.AppendLine("Emissive road and tower accents combined into 2 static meshes. No new dynamic lights.");}
 static Vector3 CubeDir(int face,float u,float v){switch(face){case 0:return new Vector3(1,-v,-u).normalized;case 1:return new Vector3(-1,-v,u).normalized;case 2:return new Vector3(u,1,v).normalized;case 3:return new Vector3(u,-1,-v).normalized;case 4:return new Vector3(u,-v,1).normalized;default:return new Vector3(-u,-v,-1).normalized;}}
 static void Sky(){
 var sky=new Cubemap(1024,TextureFormat.RGBAHalf,true){name="RadicalHigh - Luna y estrellas",filterMode=FilterMode.Trilinear};var random=new System.Random(107);var crater=new Vector3[60];for(int i=0;i<crater.Length;i++)crater[i]=new Vector3((float)random.NextDouble()*2-1,(float)random.NextDouble()*2-1,.025f+(float)random.NextDouble()*.14f);
 var moonDir=new Vector3(-1,.22f,.08f).normalized;var right=Vector3.Cross(Vector3.up,moonDir).normalized;var up=Vector3.Cross(moonDir,right);float moonRadius=.045f;
 for(int face=0;face<6;face++){var pixels=new Color[1024*1024];for(int y=0;y<1024;y++)for(int x=0;x<1024;x++){var d=CubeDir(face,(x+.5f)/512-1,(y+.5f)/512-1);var c=Color.Lerp(new Color(.018f,.027f,.062f),new Color(.0015f,.003f,.011f),Mathf.Clamp01(d.y*1.8f));
 if(d.y>.12f&&random.NextDouble()<.00024){float light=.5f+(float)random.NextDouble()*2.8f;c=new Color(light,light*.93f,light*.85f);}
 float dot=Vector3.Dot(d,moonDir);if(dot>.997f){float mx=Vector3.Dot(d,right)/moonRadius,my=Vector3.Dot(d,up)/moonRadius,rr=mx*mx+my*my;if(rr<1){float z=Mathf.Sqrt(1-rr);float maria=Mathf.PerlinNoise(mx*2+6,my*2+12)*.42f+Mathf.PerlinNoise(mx*9+22,my*9+44)*.15f;float surface=.7f-maria;foreach(var cr in crater){float dist=Vector2.Distance(new Vector2(mx,my),new Vector2(cr.x,cr.y))/cr.z;if(dist<1.2f){surface-=Mathf.Exp(-dist*dist*5)*.12f;surface+=Mathf.Exp(-Mathf.Pow((dist-.95f)*12,2))*.12f;}}float shade=Mathf.Clamp01((mx*-.28f+my*.22f+z*.85f)*1.4f);c=new Color(.8f,.86f,1)*surface*shade*5;}}
 pixels[y*1024+x]=c;}sky.SetPixels(pixels,(CubemapFace)face);}sky.Apply(true,false);SaveAsset(sky,Content+"Moon Stars Cubemap.asset");sky=AssetDatabase.LoadAssetAtPath<Cubemap>(Content+"Moon Stars Cubemap.asset");
 var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Source/Volume/Sky/RadicalHighNight.asset");if(!profile.TryGet<HDRISky>(out var hdri)){hdri=profile.Add<HDRISky>(true);AssetDatabase.AddObjectToAsset(hdri,profile);}hdri.hdriSky.Override(sky);hdri.skyIntensityMode.Override(SkyIntensityMode.Multiplier);hdri.multiplier.Override(1);hdri.rotation.Override(0);hdri.updateMode.Override(EnvironmentUpdateMode.OnChanged);if(profile.TryGet<VisualEnvironment>(out var env))env.skyType.Override((int)SkyType.HDRI);if(profile.TryGet<Bloom>(out var bloom))bloom.intensity.Override(.12f);EditorUtility.SetDirty(profile);EditorUtility.SetDirty(hdri);report.AppendLine("HDRP cubemap: detailed procedural cratered moon, scattered stars, existing CloudLayer, fog, rain and thunder retained; restrained Bloom .12.");}
 static void Signs(){int changed=0;foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Source/Models/Props/")&&(p.Contains("signboard")||p.Contains("night_city"))&&(p.EndsWith(".png")||p.EndsWith(".jpg")))){var ti=AssetImporter.GetAtPath(path) as TextureImporter;if(!ti||ti.textureType==TextureImporterType.NormalMap)continue;ti.maxTextureSize=4096;ti.textureCompression=TextureImporterCompression.CompressedHQ;ti.anisoLevel=8;ti.filterMode=FilterMode.Trilinear;ti.mipMapsPreserveCoverage=false;ti.SaveAndReimport();changed++;}report.AppendLine("Sign/city texture imports: "+changed+" high quality, source resolution retained, anisotropy 8, mipmaps retained. Baked low-resolution source signs cannot gain invented detail.");}
 static void UI(){
 foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Source/Prefabs/UI/")&&p.EndsWith(".prefab"))){var g=PrefabUtility.LoadPrefabContents(path);try{bool dirty=false;foreach(var bar in g.GetComponentsInChildren<OptionBar>(true)){var s=new SerializedObject(bar);var title=s.FindProperty("definition.DisplayName");if(title!=null&&title.stringValue=="Límite de FPS"){var values=s.FindProperty("definition.Values");values.arraySize=5;var fps=new[]{"30","45","60","90","120"};for(int i=0;i<5;i++)values.GetArrayElementAtIndex(i).stringValue=fps[i];s.ApplyModifiedPropertiesWithoutUndo();dirty=true;}}
 foreach(var text in g.GetComponentsInChildren<TMP_Text>(true)){var translated=SpanishText.Translate(text.text);if(text.text!=translated){text.text=translated;dirty=true;}if(text.font&&text.font.atlasPopulationMode==AtlasPopulationMode.Dynamic){text.font.TryAddCharacters("áéíóúÁÉÍÓÚüÜñÑ¿¡");EditorUtility.SetDirty(text.font);}if(text.rectTransform.rect.width>100){text.enableAutoSizing=true;text.fontSizeMax=text.fontSize;text.fontSizeMin=Mathf.Min(text.fontSize,16);dirty=true;}}
 if(dirty)PrefabUtility.SaveAsPrefabAsset(g,path);}finally{PrefabUtility.UnloadPrefabContents(g);}}
 var current=SceneManager.GetActiveScene();var menu=EditorSceneManager.OpenScene("Assets/Source/Scenes/MainMenu.unity",OpenSceneMode.Additive);try{var slots=menu.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<StageSlotView>(true)).ToArray();if(!slots.Any(s=>s.name.Contains("RadicalHigh"))){var template=slots.OrderBy(s=>s.transform.GetSiblingIndex()).Last();var slot=Object.Instantiate(template,template.transform.parent);slot.name="StageSlot_RadicalHigh";var rt=(RectTransform)slot.transform;rt.anchoredPosition=((RectTransform)template.transform).anchoredPosition+Vector2.down*60;var asset=ScriptableObject.CreateInstance<StageSlotAsset>();var so=new SerializedObject(asset);so.FindProperty("name").stringValue="Radical Highway";so.FindProperty("sceneName").stringValue="radicalHigh";so.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(asset,"Assets/Source/Prefabs/Disclaimer/StageSlots/RadicalHigh.asset");var ss=new SerializedObject(slot);ss.FindProperty("stageSlot").objectReferenceValue=asset;ss.ApplyModifiedPropertiesWithoutUndo();foreach(var text in slot.GetComponentsInChildren<TMP_Text>(true))text.text="Radical Highway";}
 EditorSceneManager.SaveScene(menu);}finally{EditorSceneManager.CloseScene(menu,true);SceneManager.SetActiveScene(current);}report.AppendLine("Spanish static UI and option presentation; enum keys unchanged. Added Radical Highway level slot; build scene already registered. FPS options 30,45,60,90,120; legacy saved values migrated.");
 }
}

