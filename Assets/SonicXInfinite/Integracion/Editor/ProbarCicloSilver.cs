using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.System;

[InitializeOnLoad]
public static class ProbarCicloSilver
{
 const string Root="Assets/SonicXInfinite/Integracion/Informes/";static bool active;static int hits;static double next;
 static ProbarCicloSilver(){EditorApplication.update+=Tick;}
 static void Tick(){
  if(!EditorApplication.isPlaying){active=false;return;}
  if(File.Exists("Temp/SilverIntegrationRequests/preparar_homing_silver.request")){
   var setupBoss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var setupPlayer=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();
   if(setupBoss&&setupPlayer){File.Delete("Temp/SilverIntegrationRequests/preparar_homing_silver.request");var change=typeof(SilverChaseBattle).GetMethod("Change",BindingFlags.NonPublic|BindingFlags.Instance);change.Invoke(setupBoss,new object[]{SilverChaseBattle.BattleState.Platforms});change.Invoke(setupBoss,new object[]{SilverChaseBattle.BattleState.Vulnerable});setupBoss.vulnerabilitySeconds=30;File.WriteAllText(Root+"Silver_homing_preparacion.txt","Play-only arranged vulnerability, 30 seconds; original player controls unchanged.\n");}
  }
  if(File.Exists("Temp/SilverIntegrationRequests/probar_ciclo_silver.request")){File.Delete("Temp/SilverIntegrationRequests/probar_ciclo_silver.request");active=true;hits=0;next=EditorApplication.timeSinceStartup+1;File.WriteAllText(Root+"Silver_ciclo_test.txt","PLAY MODE integration test: vulnerability arranged through reflection; TakeDamage uses actual CharacterBase. This is NOT manual homing/traversal validation. No ring/boost writes.\n");}
  if(!active||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.5;
  var boss=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();var player=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();if(!boss||!player)return;
  try{
   if(hits<3&&boss.State!=SilverChaseBattle.BattleState.Hit){
    int before=boss.RemainingHits;
    boss.TakeDamage(player);if(boss.RemainingHits!=before)throw new Exception("Shield damage gate failed");
    typeof(SilverChaseBattle).GetMethod("Change",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(boss,new object[]{SilverChaseBattle.BattleState.Vulnerable});
    boss.TakeDamage(player);boss.TakeDamage(player);
    if(boss.RemainingHits!=before-1)throw new Exception("Duplicate hit protection failed");hits++;File.AppendAllText(Root+"Silver_ciclo_test.txt","Hit "+hits+": damage gate and duplicate rejection PASS; HP="+boss.RemainingHits+"\n");
   }
   if(boss.State==SilverChaseBattle.BattleState.Defeated){
    bool goal=boss.victoryGoal&&boss.victoryGoal.activeSelf;File.AppendAllText(Root+"Silver_ciclo_test.txt","Defeated reached; goal active="+goal+"; projectiles="+UnityEngine.Object.FindObjectsByType<SilverTelekineticProjectile>(FindObjectsSortMode.None).Length+"\n");
    if(!goal)throw new Exception("Original victory goal not enabled");boss.ResetEncounter();File.AppendAllText(Root+"Silver_ciclo_test.txt","Reset HP="+boss.RemainingHits+"; goal inactive="+!boss.victoryGoal.activeSelf+". Goal collision/results screen and real homing still need interactive validation.\n");active=false;
   }
  }catch(Exception e){File.AppendAllText(Root+"Silver_ciclo_test.txt",e.ToString());active=false;Debug.LogException(e);}
 }
}

