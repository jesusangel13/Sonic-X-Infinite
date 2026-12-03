using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using Object=UnityEngine.Object;
[InitializeOnLoad]
public static class RadicalHighPlazaRepair
{
 static string Folder=>RadicalHighSafetySetup.Folder;static CharacterBase player;static BoxCollider[] joins;static int trial=-1;static float start,maxZ;
 static RadicalHighPlazaRepair(){EditorApplication.delayCall+=Setup;if(File.Exists(Folder+"/plaza-test.request"))EditorApplication.update+=Tick;}
 static Vector3 End(MeshFilter f,bool last){var m=f.sharedMesh;float key=last?m.uv.Max(u=>u.y):m.uv.Min(u=>u.y);var p=m.vertices.Where((v,i)=>Mathf.Abs(m.uv[i].y-key)<.0001f).Select(v=>f.transform.TransformPoint(v)).Distinct().ToArray();return p.Aggregate(Vector3.zero,(a,b)=>a+b)/p.Length;}
 static void Setup()
 {
  if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/plaza.request"))return;File.Delete(Folder+"/plaza.request");var root=GameObject.Find("Radical_Highway_Master");var filters=root.GetComponentsInChildren<MeshFilter>();
  var owner=new GameObject("Reparacion Barandas Union Plaza");owner.transform.SetParent(GameObject.Find("RadicalHigh Encounters").transform,false);
  foreach(string suffix in new[]{"",".001"})
  {
   var a=filters.First(f=>f.name=="S38_Acceso_Peaje_Baranda"+suffix);var b=filters.First(f=>f.name=="S39_Plaza_Final_Baranda"+suffix);var first=End(a,true);var second=End(b,false);var direction=(second-first).normalized;var piece=GameObject.CreatePrimitive(PrimitiveType.Cube);piece.name="Union Visible Baranda Plaza"+suffix;piece.transform.SetParent(owner.transform);piece.transform.SetPositionAndRotation((first+second)*.5f,Quaternion.LookRotation(Vector3.Cross(direction,Vector3.up),Vector3.up));piece.transform.localScale=new Vector3(Vector3.Distance(first,second)+.06f,.65f,.28f);piece.GetComponent<Renderer>().sharedMaterial=b.GetComponent<Renderer>().sharedMaterial;GameObjectUtility.SetStaticEditorFlags(piece,StaticEditorFlags.BatchingStatic);File.AppendAllText(Folder+"/integration.txt","\nPLAZA visible connector from="+first+" to="+second+"; 12m main entrance remains open; BoxCollider, no Rigidbody.");
  }
  EditorSceneManager.MarkSceneDirty(owner.scene);EditorSceneManager.SaveScene(owner.scene);
 }
 static void Begin()
 {
  var point=joins[trial].transform.TransformPoint(new Vector3(.25f,0,0));point.y-=.08f;point.z-=4;player.Flags.Clear();player.Life.Load();player.Kinematics.Normal=Vector3.up;player.StateMachine.GetState(out FBoost boost);boost.Active=false;player.transform.SetPositionAndRotation(point,Quaternion.identity);player.Rigidbody.position=point;player.Rigidbody.rotation=Quaternion.identity;player.StateMachine.SetState<FStateGround>(true);player.Kinematics.SetInputDir(Vector3.forward);player.Flags.AddFlag(FlagType.Autorun);player.Rigidbody.linearVelocity=Vector3.forward*90;boost.BoostEnergy=70;boost.Active=true;Physics.SyncTransforms();start=Time.time;maxZ=point.z;
 }
 static void Tick()
 {
  if(!EditorApplication.isPlaying)return;if(EditorApplication.isPaused)return;
  if(trial<0){if(!File.Exists(Folder+"/plaza-test.request"))return;player=Object.FindAnyObjectByType<CharacterBase>();if(!player||player.StateMachine==null)return;File.Delete(Folder+"/plaza-test.request");var d=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();d.enabled=false;foreach(var c in d.Traffic)c.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;joins=GameObject.Find("Reparacion Barandas Union Plaza").GetComponentsInChildren<BoxCollider>();trial=0;Begin();return;}
  maxZ=Mathf.Max(maxZ,player.Rigidbody.position.z);if(Time.time-start<1)return;
  File.AppendAllText(Folder+"/plaza-tests.txt",$"{joins[trial].name} injectedSpeed=90 maxZ={maxZ:F3} barrierZ={joins[trial].bounds.center.z:F3} blocked={maxZ<joins[trial].bounds.center.z&&maxZ>joins[trial].bounds.center.z-2} alive={!player.Life.IsDead}\n");if(++trial<joins.Length){Begin();return;}EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
 }
}

