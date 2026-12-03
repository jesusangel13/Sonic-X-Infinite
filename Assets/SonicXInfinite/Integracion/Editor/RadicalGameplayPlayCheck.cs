using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Interfaces;
using SurgeEngine.Source.Code.Gameplay.Enemy.AeroCannon;
using SurgeEngine.Source.Code.Gameplay.Enemy.AeroCannon.States;
using SurgeEngine.Source.Code.Infrastructure.Custom;

[InitializeOnLoad]
public static class RadicalGameplayPlayCheck
{
    const string Dir="Logs/RadicalGameplay_20261130/Play/";
    static bool pillarRoute;static bool active,ready,landed,shot;static double shotAt;static int beforeContact;static int[] chainCounts;static bool chainStarted;static int phase,index;static double began,until;static float floorY,minY,firstOffset;static CharacterBase player;static RadicalStompGroundSweep sweep;static RadicalHomingDashRing[] rings;static AeroCannon enemy;static List<object> results=new List<object>();
    static readonly Vector3[] probes={new Vector3(0,46,110),new Vector3(6,46,110),new Vector3(-6,46,110),new Vector3(0,49,151),new Vector3(0,68,148),new Vector3(-4,-17,495),new Vector3(-13,-2,500)};
    static RadicalGameplayPlayCheck()
    {
        EditorApplication.update+=Tick;
        Application.logMessageReceived+=(m,s,t)=>{if(active&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");};
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&File.Exists(Dir+"play.request"))
            {
                File.Delete(Dir+"play.request");if(SceneManager.GetActiveScene().path!="Assets/Source/Scenes/Stages/radicalHigh.unity")throw new Exception("Wrong scene");
                active=true;ready=false;phase=0;index=-1;results.Clear();player=null;began=EditorApplication.timeSinceStartup;File.WriteAllText(Dir+"errors.txt","");EditorApplication.isPlaying=true;
            }
            if(!active)return;if(EditorApplication.timeSinceStartup-began>65){Finish("timeout");return;}
            if(!EditorApplication.isPlaying)return;
            if(!player)player=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();if(!player||Time.timeSinceLevelLoad<2)return;
            if(!ready)
            {
                ready=true;sweep=UnityEngine.Object.FindAnyObjectByType<RadicalStompGroundSweep>();sweep.enabled=true;rings=UnityEngine.Object.FindObjectsByType<RadicalHomingDashRing>().Where(r=>r.name.StartsWith("Enlace Homing ")).OrderBy(r=>r.name).ToArray();
                player.Flags.AddFlag(new Flag(FlagType.Invincible,60));player.StateMachine.OnStateAssign+=Assigned;firstOffset=UnityEngine.Object.FindAnyObjectByType<RadicalArrowUvAnimation>().Offset;until=0;
            }
            if(phase==0)
            {
                if(index>=0)minY=Mathf.Min(minY,player.Rigidbody.position.y);
                if(EditorApplication.timeSinceStartup<until)return;
                if(index>=0)results.Add(new{test="stomp",index,landed,floorY,minY,stayedAboveSurface=minY>=floorY-.1f,state=player.StateMachine.CurrentState.GetType().Name});
                index++;if(index>=probes.Length){phase=1;index=-1;until=0;return;}
                RaycastHit best=default;bool found=false;
                foreach(var road in sweep.roads)if(road.Raycast(new Ray(probes[index],Vector3.down),out var hit,20)&&hit.normal.y>.3f&&(!found||hit.distance<best.distance)){best=hit;found=true;}
                if(!found)throw new Exception("Missing test road "+index);
                floorY=best.point.y;landed=false;player.StateMachine.SetState<FStateAir>(true);player.Rigidbody.position=best.point+Vector3.up*5;player.Rigidbody.linearVelocity=Vector3.zero;player.Rigidbody.rotation=Quaternion.identity;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateStomp>(true);minY=player.Rigidbody.position.y;until=EditorApplication.timeSinceStartup+1;
            }
            else if(phase==1)
            {
                if(EditorApplication.timeSinceStartup<until)return;
                if(index>=0)results.Add(new{test="homing",index,activations=rings[index].Activations,contacts=rings[index].GetComponent<RadicalNativeDashRing>().Contacts,newContact=rings[index].GetComponent<RadicalNativeDashRing>().Contacts>beforeContact,state=player.StateMachine.CurrentState.GetType().Name});
                index++;if(index>=rings.Length){phase=2;until=0;return;}
                var ring=rings[index];beforeContact=ring.GetComponent<RadicalNativeDashRing>().Contacts;ring.target.gameObject.SetActive(true);player.StateMachine.SetState<FStateAir>(true);player.Rigidbody.position=ring.target.transform.position-ring.transform.right*5;player.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();player.StateMachine.SetState<FStateHoming>(true).SetTarget(ring.target);until=EditorApplication.timeSinceStartup+.7;
            }
            else if(phase==2)
            {
                enemy=UnityEngine.Object.FindObjectsByType<AeroCannon>().Where(e=>e.name.StartsWith("GUN Hunter")).OrderBy(e=>e.transform.position.z).FirstOrDefault();if(!enemy)throw new Exception("No GunHunter");
                player.StateMachine.SetState<FStateAir>(true);player.Rigidbody.position=enemy.transform.position+enemy.transform.forward*4+Vector3.up;player.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();shot=false;shotAt=0;phase=3;until=EditorApplication.timeSinceStartup+5;
            }
            else if(phase==3)
            {
                shot|=enemy.StateMachine.CurrentState is ACStateShoot;
                if(!shot&&EditorApplication.timeSinceStartup<until)return;
                if(shotAt==0)shotAt=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-shotAt<.4)return;
                results.Add(new{test="enemyShoot",shot,animator=enemy.GetComponentsInChildren<Animator>().Where(a=>a.enabled).Select(a=>new{name=a.name,initialized=a.isInitialized,active=a.isActiveAndEnabled,avatar=a.avatar?a.avatar.name:"none",controller=a.runtimeAnimatorController?a.runtimeAnimatorController.name:"none",state=a.GetCurrentAnimatorStateInfo(0).shortNameHash,currentClip=a.GetCurrentAnimatorClipInfo(0).Select(c=>c.clip.name).ToArray()}).ToArray()});
                enemy.TakeDamage(player);results.Add(new{test="enemyDamage",disabled=!enemy.gameObject.activeSelf});
                foreach(var box in SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>()).Where(t=>(t.name.StartsWith("Caja del acceso ")||t.name.StartsWith("Caja del pilar "))).ToArray())
                {
                    var damage=box.GetComponent<IDamageable>();if(damage!=null){damage.TakeDamage(player);results.Add(new{test="boxDamage",name=box.name,accepted=true});}
                }
                var arrows=UnityEngine.Object.FindAnyObjectByType<RadicalArrowUvAnimation>();results.Add(new{test="arrowAnimation",firstOffset,lastOffset=arrows.Offset,targets=arrows.targets.Length,sweepLandings=sweep.Landings});
                foreach(var ring in rings){ring.StopAllCoroutines();ring.target.gameObject.SetActive(true);}
                pillarRoute=false;chainCounts=rings.Select(r=>r.GetComponent<RadicalNativeDashRing>().Contacts).ToArray();index=0;chainStarted=false;
                player.StateMachine.SetState<FStateAir>(true);player.Rigidbody.position=new Vector3(0,43,170);player.Rigidbody.linearVelocity=Vector3.zero;player.Rigidbody.rotation=Quaternion.identity;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateJump>(true);phase=4;until=EditorApplication.timeSinceStartup+10;
            }
            else if(phase==4)
            {
                while(index<rings.Length&&rings[index].GetComponent<RadicalNativeDashRing>().Contacts>chainCounts[index]){index++;chainStarted=false;}
                if(index>=rings.Length){phase=5;until=EditorApplication.timeSinceStartup+1.5;return;}
                if(EditorApplication.timeSinceStartup>until){results.Add(new{test="completeHomingRoute",route=pillarRoute?"pillar":"initial",passed=false,reached=index,position=player.transform.position.ToString()});Finish("chain-timeout");return;}
                var detector=player.GetComponentInChildren<HomingTargetDetector>();
                if(!chainStarted && player.StateMachine.CurrentState is FStateAir && !player.Flags.HasFlag(FlagType.OutOfControl) && detector&&detector.Target==rings[index].target)
                {
                    results.Add(new{test="routeTargetAcquired",index,distance=Vector3.Distance(player.transform.position,detector.Target.transform.position)});
                    player.StateMachine.SetState<FStateHoming>(true).SetTarget(detector.Target);chainStarted=true;
                }
            }
            else if(phase==5 && EditorApplication.timeSinceStartup>until)
            {
                results.Add(new{test="completeHomingRoute",route=pillarRoute?"pillar":"initial",passed=true,reached=index,position=player.transform.position.ToString(),state=player.StateMachine.CurrentState.GetType().Name});
                if(!pillarRoute)
                {
                    pillarRoute=true;rings=UnityEngine.Object.FindObjectsByType<RadicalHomingDashRing>().Where(r=>r.name.StartsWith("Gancho del pilar ")).OrderBy(r=>r.name).ToArray();
                    if(rings.Length==0)throw new Exception("Pillar route missing");
                    foreach(var ring in rings){ring.StopAllCoroutines();ring.target.gameObject.SetActive(true);}
                    chainCounts=rings.Select(r=>r.GetComponent<RadicalNativeDashRing>().Contacts).ToArray();index=0;chainStarted=false;
                    string origin=(string)Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Logs/RadicalGameplay_20261130/pillar_route.json"))["takeoff"];
                    var xyz=origin.Trim('(',')').Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                    player.StateMachine.SetState<FStateAir>(true);player.Rigidbody.position=new Vector3(xyz[0],xyz[1],xyz[2]);player.Rigidbody.linearVelocity=Vector3.zero;player.Rigidbody.rotation=Quaternion.identity;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();player.StateMachine.SetState<FStateJump>(true);phase=4;until=EditorApplication.timeSinceStartup+12;
                }
                else Finish("completed");
            }
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");if(active)Finish("exception");}
    }
    static void Assigned(SurgeEngine.Source.Code.Core.StateMachine.Base.FState state){if(state is FStateStompLand)landed=true;}
    static void Finish(string reason)
    {
        if(player&&player.StateMachine!=null)player.StateMachine.OnStateAssign-=Assigned;
        File.WriteAllText(Dir+"results.json",JsonConvert.SerializeObject(new{reason,results,conditions="Isolated runtime checks: player positioned above real roads and near targets; native stomp/homing states exercised. Temporary invincibility only during test. Not a full traversal."},Formatting.Indented));active=false;EditorApplication.isPlaying=false;
    }
}









