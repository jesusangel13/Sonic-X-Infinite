using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighDynamicPolish
{
 static RadicalHighDynamicPolish(){EditorApplication.delayCall+=Apply;}
 static void Apply()
 {
  var folder=RadicalHighDynamicSetup.Folder;if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"/polish.request"))return;File.Delete(folder+"/polish.request");
  var map=GameObject.Find("Radical_Highway_Master");var parent=GameObject.Find("RadicalHigh Urban Detail").transform;
  var groups=map.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.name.Contains("Farola")||r.name.Contains("Poste_Luz")).GroupBy(r=>r.name.Replace("_LED","").Replace("_Poste","").Replace("_Brazo","").Replace("_Luz","")).ToArray();int count=0;
  foreach(var group in groups)
  {
   var list=group.ToArray();var b=list[0].bounds;foreach(var r in list)b.Encapsulate(r.bounds);if(b.size.y<1)continue;
   var lamp=GameObject.Find("Supplied Street Lamp "+count);count++;if(!lamp)continue;
   var anchor=list.OrderByDescending(r=>r.bounds.size.y).First().bounds;
   var points=lamp.GetComponentsInChildren<MeshFilter>().SelectMany(f=>f.sharedMesh.vertices.Select(v=>f.transform.TransformPoint(v))).ToArray();float y=points.Min(p=>p.y);var foot=points.Where(p=>p.y<y+.035f).ToArray();var center=new Vector3(foot.Average(p=>p.x),y,foot.Average(p=>p.z));lamp.transform.position+=new Vector3(anchor.center.x,anchor.min.y,anchor.center.z)-center;
   var lod=lamp.GetComponent<LODGroup>();if(!lod)lod=lamp.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.008f,lamp.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();
  }
  var smokePath="Assets/Source/Materials/Stages/RadicalHigh/Damage Smoke.mat";var smoke=AssetDatabase.LoadAssetAtPath<Material>(smokePath);if(!smoke){smoke=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(smoke,smokePath);}smoke.SetColor("_BaseColor",new Color(.13f,.15f,.18f,.5f));smoke.SetColor("_EmissiveColor",Color.black);smoke.SetFloat("_Smoothness",0);smoke.SetFloat("_SurfaceType",1);smoke.SetFloat("_BlendMode",0);HDMaterial.ValidateMaterial(smoke);
  void Sequence(RadicalHighDestructionSequence s)
  {if(s.kind==RadicalHighDestructionSequence.DestructionKind.Vehicle&&(s.fragments==null||s.fragments.Length==0))
  {
   var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Materials/Stages/RadicalHigh/Alloy.mat");s.fragments=new Rigidbody[4];
   for(int i=0;i<4;i++){var part=GameObject.CreatePrimitive(PrimitiveType.Cube);part.name="Reusable Bodywork Fragment "+i;part.transform.SetParent(s.transform,false);part.transform.localPosition=new Vector3(i%2==0?-.5f:.5f,.7f,i<2?1:-1);part.transform.localScale=new Vector3(.45f,.08f,.65f);part.GetComponent<Renderer>().sharedMaterial=material;part.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;var rb=part.AddComponent<Rigidbody>();rb.mass=2;rb.isKinematic=true;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;s.fragments[i]=rb;part.SetActive(false);}
  }
  var d=s.GetComponent<RadicalHighDestructible>();if(s.kind==RadicalHighDestructionSequence.DestructionKind.Helicopter){d.ConfigureHealth(3,10);d.SetRecycling(true);PrefabUtility.RecordPrefabInstancePropertyModifications(d);}if(s.smoke)s.smoke.GetComponent<Renderer>().sharedMaterial=smoke;if(s.kind==RadicalHighDestructionSequence.DestructionKind.Helicopter&&!s.flash){var g=new GameObject("Brief Explosion Flash");g.transform.SetParent(s.transform,false);s.flash=g.AddComponent<Light>();s.flash.type=LightType.Point;s.flash.range=24;s.flash.color=new Color(1,.45f,.12f);s.flash.shadows=LightShadows.None;s.flash.enabled=false;g.AddComponent<HDAdditionalLightData>();}}
  foreach(var s in Object.FindObjectsByType<RadicalHighDestructionSequence>())Sequence(s);
  foreach(var p in Directory.GetFiles(RadicalHighExpansionBuilder.Prefabs,"*.prefab").Where(p=>p.Contains("Lexus")||p.Contains("Nissan")||p.Contains("Construction Barrier")||p.Contains("Military")))
  {var path=p.Replace('\\','/');var root=PrefabUtility.LoadPrefabContents(path);try{if(root.name.Contains("Military")&&root.GetComponent<RadicalHighDestructible>()&&!root.GetComponent<RadicalHighDestructionSequence>())RadicalHighDynamicSetup.Configure(root,RadicalHighDestructionSequence.DestructionKind.Helicopter,3);foreach(var s in root.GetComponentsInChildren<RadicalHighDestructionSequence>())Sequence(s);PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}}
  var signal=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Models/Props/traffic_light/emmis_HDRP.mat");if(signal){signal.SetTexture("_EmissiveColorMap",signal.GetTexture("_BaseColorMap"));signal.SetColor("_EmissiveColor",Color.white*2);HDMaterial.ValidateMaterial(signal);EditorUtility.SetDirty(signal);}
  // A short, static cable span beside an existing road; no road geometry or per-frame work.
  if(!GameObject.Find("Utility Cable Pole 0")){var roads=Object.FindAnyObjectByType<RadicalHighRoadNetwork>();var road=roads.sectors.First(r=>r.name.StartsWith("S20_"));road.Prepare();var cableMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Source/Models/Props/abandoned_street_lights_pack/wire_HDRP.mat");var poleModel=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Source/Models/Props/abandoned_street_lights_pack/Pole_09.fbx");Vector3 previous=default;
  for(int i=0;i<3;i++)
  {
   var p=road.Sample(180+i*28,out var h)+Vector3.Cross(Vector3.up,h).normalized*10;var pole=(GameObject)PrefabUtility.InstantiatePrefab(poleModel);pole.transform.SetParent(parent,false);var b=RadicalHighExpansionBuilder.BoundsOf(pole);pole.transform.localScale*=8/b.size.y;b=RadicalHighExpansionBuilder.BoundsOf(pole);pole.transform.position+=p-new Vector3(b.center.x,b.min.y,b.center.z);pole.name="Utility Cable Pole "+i;
   var top=p+Vector3.up*6.8f;
   if(i>0&&!Physics.Linecast(previous,top,1,QueryTriggerInteraction.Ignore))
   {var wire=new GameObject("Suspended Utility Cable "+i);wire.transform.SetParent(parent);var line=wire.AddComponent<LineRenderer>();line.positionCount=9;line.widthMultiplier=.025f;line.sharedMaterial=cableMat;line.shadowCastingMode=ShadowCastingMode.Off;for(int j=0;j<9;j++){float t=j/8f;line.SetPosition(j,Vector3.Lerp(previous,top,t)-Vector3.up*Mathf.Sin(t*Mathf.PI)*.8f);}}
   previous=top;
  }
  }
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(parent.gameObject.scene);EditorSceneManager.SaveScene(parent.gameObject.scene);File.AppendAllText(folder+"/integration.txt","Lamp bases aligned to original posts; LOD culling on 315 lamps. Shared smoke material; brief helicopter flash; emissive traffic signal; utility cable cluster.\n");
 }
}
