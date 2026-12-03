using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Profiling;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Gameplay.UI;
using Object=UnityEngine.Object;
using Stage=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;

[InitializeOnLoad]
public static class LancelotDuelValidation
{
    const string Folder=LancelotDuelSetup.Folder;
    static string mode;static bool armed,photo,attacking,keyQueued;static double keyTime;static Key homingKey;static bool thresholdReported,exhaustionPhoto;static int phase,failures,errors,hitsBefore,teleportsBefore,attempts;
    static double began,wall,attackTime;static StringBuilder report;
    static LancelotBossEncounter boss;static LancelotRaceController race;static CharacterBase player;
    static Vector3 previousBoss;static float travel,previousWalk;static ProfilerRecorder cpu,gc;static double cpuTotal,gcTotal;static int frames;
    static LancelotDuelValidation(){EditorApplication.update+=Tick;}
    static void Check(bool ok,string message){report.AppendLine((ok?"PASS ":"FAIL ")+message);if(!ok)failures++;File.WriteAllText(Folder+"/progress.txt",report.ToString());}
    static void Next(int step){phase=step;began=EditorApplication.timeSinceStartup;photo=false;}
    static void Log(string message,string stack,LogType type){if(type!=LogType.Error&&type!=LogType.Exception&&type!=LogType.Assert)return;errors++;File.AppendAllText(Folder+"/console.txt",message+"\n"+stack+"\n");}
    static void Photo(string name){ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder+"/"+name+".png"));}
    static void Place(float distance,bool hold){
        var position=race.route.Sample(distance,out var rotation)+rotation*new Vector3(-2.7f,1,0);
        player.Flags.AddFlag(new Flag(FlagType.Invincible,4));player.enabled=!hold;
        player.Rigidbody.isKinematic=hold;player.transform.SetPositionAndRotation(position,rotation);player.Rigidbody.position=position;player.Rigidbody.rotation=rotation;
        if(!hold)player.Rigidbody.linearVelocity=Vector3.zero;Physics.SyncTransforms();
    }
    static void Follow(){Place(Mathf.Max(race.startDistance,race.Progress-9),true);}
    static bool OnRoad(){return race.TryRoadPoint(race.Progress,Vector3.Dot(boss.transform.position-race.route.Sample(race.Progress,out var r),r*Vector3.right),out var p,out _)&&Vector3.Distance(p,boss.transform.position)<.3f;}
    static void Homing(){
        player.Flags.AddFlag(new Flag(FlagType.Invincible,4));player.enabled=true;player.Rigidbody.isKinematic=false;
        var target=boss.homingTarget.transform.position;
        var position=target-boss.transform.forward*5+boss.transform.up*1.8f;
        player.transform.SetPositionAndRotation(position,boss.transform.rotation);player.Rigidbody.position=position;player.Rigidbody.linearVelocity=Vector3.zero;
        player.Flags.RemoveFlag(FlagType.OutOfControl);player.Input.PlayerInput.enabled=true;
        player.StateMachine.SetState<FStateIdle>();player.StateMachine.SetState<FStateAir>();
        Physics.SyncTransforms();keyQueued=true;keyTime=EditorApplication.timeSinceStartup;
        hitsBefore=boss.AcceptedHits;attackTime=EditorApplication.timeSinceStartup;attacking=true;attempts++;
    }
    static void Finish(){
        if(Keyboard.current!=null)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
        Application.logMessageReceived-=Log;
        if(cpu.Valid){report.AppendLine($"PROFILER_MAIN_THREAD_AVERAGE_MS {cpuTotal/Math.Max(1,frames)/1000000:F2}; SAMPLES {frames}; GC_AVERAGE_BYTES {gcTotal/Math.Max(1,frames):F0}");cpu.Dispose();}
        if(gc.Valid)gc.Dispose();
        report.AppendLine($"ASSERTION_FAILURES {failures}; CONSOLE_ERRORS {errors}");File.WriteAllText(Folder+(mode=="visual"?"/visual-tests.txt":"/duel-tests.txt"),report.ToString());
        armed=false;EditorApplication.isPlaying=false;
    }
    static void Tick(){try{
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(!Application.isPlaying){
            if(armed){Check(false,"Play Mode interrupted");Finish();return;}
            if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/play.request"))return;
            EditorSceneManager.OpenScene(LancelotDuelSetup.Scene);EditorApplication.isPlaying=true;return;
        }
        if(!armed){
            if(!File.Exists(Folder+"/play.request")||Time.timeSinceLevelLoad<3)return;
            boss=Object.FindAnyObjectByType<LancelotBossEncounter>();if(!boss||!boss.Player)return;
            mode=File.ReadAllText(Folder+"/play.request").Trim();File.Delete(Folder+"/play.request");armed=true;phase=0;failures=errors=attempts=frames=0;thresholdReported=exhaustionPhoto=keyQueued=false;cpuTotal=gcTotal=0;attacking=false;report=new StringBuilder("Real Radical Highway Play Mode. Scripted positioning isolates encounter; every accepted offensive hit uses keyboard actions, native target detection and FStateHoming physics, not health edits. Not a manual whole-level run.\n");
            Application.logMessageReceived+=Log;wall=EditorApplication.timeSinceStartup;race=boss.race;player=boss.Player;
            homingKey=Object.FindAnyObjectByType<Zenject.SceneContext>().Container.Resolve<SurgeEngine.Source.Code.Infrastructure.Tools.Managers.UserInput>().GetData().homingOnX.Value?Key.LeftShift:Key.Space;
            cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",128);gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",128);
            Check(!race.qte.enabled&&!race.qte.Active&&!race.qte.panel.activeSelf,"legacy QTE component and interface disabled before event");
            Check(boss.duel.Opacity==0,"Shadow initially hidden before materialization");
            Check(!boss.encounterMusic.Playing,"normal level entry does not play battle song");
            player.Load();player.Life.Load();Place(race.startDistance,false);Stage.Instance.Data.RingCount=80;boss.BeginEncounter();Next(0);return;
        }
        if(EditorApplication.timeSinceStartup-wall>180)throw new Exception("Duelo: timeout de pruebas");
        double age=EditorApplication.timeSinceStartup-began;
        if(cpu.Valid&&cpu.Count>0&&boss.Fighting){cpuTotal+=cpu.LastValue;gcTotal+=gc.Valid?gc.LastValue:0;frames++;}
        if(keyQueued&&EditorApplication.timeSinceStartup-keyTime>.18){
            Check(player.GetComponent<HomingTargetDetector>().Target==boss.homingTarget,"native detector selects Shadow before keyboard homing");
            InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(homingKey));keyQueued=false;
        }
        else if(!keyQueued&&Keyboard.current!=null&&EditorApplication.timeSinceStartup-keyTime>.3&&EditorApplication.timeSinceStartup-keyTime<.5)InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
        if(Time.timeScale!=1||race.qte.Active||race.qte.Frozen||race.qte.panel.activeSelf)throw new Exception("Unexpected QTE or time freeze");
        switch(phase){
            case 0:
                if(age>.6&&!photo){Check(boss.State==LancelotBossState.Introduction&&boss.duel.Opacity>0&&boss.duel.Opacity<1,"introduction materializes the actual model progressively");Check(boss.duel.arrival.IsAlive(true),"arrival particles play in introduction");photo=true;}
                if(age>2&&age<2.15){
                    var camera=boss.cinematicCamera;var sonic=camera.WorldToViewportPoint(player.transform.position);var shadow=camera.WorldToViewportPoint(boss.transform.position+boss.transform.up*.7f);
                    Check(sonic.z>0&&sonic.x>.05f&&sonic.x<.95f&&shadow.z>0&&shadow.x>.05f&&shadow.x<.95f&&shadow.y>.32f,"both actors fit introduction frame above title band");Photo("01-materialization");
                }
                if(age<4.1||boss.State==LancelotBossState.Introduction)return;
                Check(boss.Fighting&&Mathf.Approximately(boss.duel.Opacity,1),"introduction releases player and keeps model visible");
                Check(!boss.cinematicCamera.enabled,"normal camera restored after smooth introduction");
                Check(boss.encounterMusic.Playing&&boss.encounterMusic.Starts==1,"authorized music starts once at real encounter entry");
                Check(race.isolation.Active&&!boss.hud.healthGroup.gameObject.activeSelf,"exclusive duel and hidden health HUD retained");
                Follow();Next(12);break;
            case 12:
                Follow();if(age<2.5)return;Check(boss.AnimationState=="Base Layer.Race.Presentation","stationary Shadow holds a stance instead of skating in place");
                teleportsBefore=race.Teleports;race.StartAction(LancelotRaceAction.ChaosControl);Next(1);break;
            case 1:
                Follow();if(age>.3&&!photo){Photo("02-teleport-fade");photo=true;}
                if(age<1.6)return;
                Check(race.Teleports==teleportsBefore+1&&OnRoad(),"teleport changes real position onto validated road surface");
                Check(Mathf.Approximately(boss.duel.Opacity,1)&&race.Action==LancelotRaceAction.Skating,"teleport restores geometry and original skating");
                Check(boss.encounterMusic.Starts==1,"teleport never restarts battle track");
                race.StartAction(LancelotRaceAction.Boost);previousBoss=boss.transform.position;travel=0;Next(2);break;
            case 2:
                Follow();travel+=Vector3.Distance(previousBoss,boss.transform.position);previousBoss=boss.transform.position;
                if(age<3.2)return;
                Check(travel>30&&race.Action!=LancelotRaceAction.QTE,"original Boost displaces Shadow on original road");
                race.StartAction(LancelotRaceAction.Spears);Next(3);break;
            case 3:
                Follow();if(age<3)return;
                Check(boss.SpearsLaunched>=3,"existing pooled energy attacks remain integrated");
                race.StartAction(LancelotRaceAction.Skating);Place(race.Progress-2,false);player.StateMachine.SetState<FStateIdle>();
                int before=boss.Health;boss.TakeDamage(player);Check(boss.Health==before,"nonattack collision cannot deal damage");
                boss.TakeDamage(boss);Check(boss.Health==before,"unrelated sender cannot deal damage");
                Homing();Next(4);break;
            case 4:
                if(boss.AcceptedHits>hitsBefore){
                    Check(boss.Health==boss.maxHealth-boss.damagePerHit&&!boss.FinalHomingConnected&&boss.Fighting,"premature native Homing Attack deals one hit without ending duel");
                    before=boss.Health;boss.TakeDamage(player);boss.TakeDamage(player);Check(boss.Health==before,"duplicate callbacks rejected during immunity");
                    Follow();Next(5);
                }else if(age>3)throw new Exception("Native first homing failed to connect. state="+player.StateMachine.CurrentState+" distance="+Vector3.Distance(player.transform.position,boss.homingTarget.transform.position));break;
            case 5:
                Follow();if(age<1.5)return;
                player.Flags.Clear();player.Life.Load();player.Rigidbody.isKinematic=false;player.enabled=true;Stage.Instance.Data.RingCount=0;
                player.Life.TakeDamage(true);Next(6);break;
            case 6:
                if(age>1.8&&!photo){Check(player.Animation.StateAnimator.Animator.GetCurrentAnimatorStateInfo(0).IsName("NearDamage"),"Sonic uses original NearDamage defeat animation");Photo("03-sonic-defeat");previousBoss=boss.transform.position;previousWalk=boss.duel.WalkDistance;photo=true;}
                if(age<6.6)return;
                Check(boss.duel.WalkDistance>.2f&&boss.duel.WalkDistance<5,"victory walk advances finite distance on actual road: "+boss.duel.WalkDistance);
                Check(Vector3.Distance(previousBoss,boss.transform.position)>.1f,"victory camera follows real Shadow displacement");
                Check(boss.State==LancelotBossState.GameOver&&!boss.encounterMusic.Playing,"Shadow victory reaches Game Over with battle song stopped");
                Check(boss.AnimationState=="Base Layer.Race.Presentation","victory walk ends in held original pose");Photo("04-gameover");Next(10);break;
            case 10:if(age<.5)return;boss.Retry();Next(7);break;
            case 7:
                if(age<4.1||boss.State==LancelotBossState.Introduction)return;
                Check(boss.Health==boss.maxHealth&&!boss.FinalPhase&&!boss.FinalHomingConnected&&player.Animation.StateAnimator.Animator.speed>0,"retry restores resistance, finisher gates and Sonic animation");
                Check(boss.encounterMusic.Playing&&boss.encounterMusic.Starts==2,"retry restarts one battle song without duplication");
                if(mode=="visual"){Finish();return;}
                attempts=0;attacking=false;Next(8);break;
            case 8:
                if(boss.State==LancelotBossState.Defeated||boss.State==LancelotBossState.Complete){Check(boss.FinalHomingConnected&&boss.Health==0,"complete duel ends only after a real final Homing impact");Next(9);break;}
                if(attacking){
                    if(boss.AcceptedHits>hitsBefore){
                        Check(boss.AcceptedHits==hitsBefore+1,"native homing hit "+boss.AcceptedHits+" counted once");
                        if(boss.FinalPhase&&!thresholdReported){Check(boss.Health==boss.finalPhaseHealth,"damage threshold reserves final hit instead of auto-victory");thresholdReported=true;}
                        attacking=false;attackTime=EditorApplication.timeSinceStartup;Follow();
                    }else if(EditorApplication.timeSinceStartup-attackTime>2.5){attacking=false;attackTime=EditorApplication.timeSinceStartup;Follow();}
                    return;
                }
                Follow();if(attempts>25)throw new Exception("Unable to finish duel with native homing");
                if(EditorApplication.timeSinceStartup-attackTime<1.5)return;
                if(boss.Vulnerable){
                    if(boss.FinalPhase){Check(boss.State==LancelotBossState.Vulnerable&&race.Action==LancelotRaceAction.Exhausted,"exhaustion opens final opportunity without QTE");if(!exhaustionPhoto){Photo("05-exhausted");exhaustionPhoto=true;attackTime=EditorApplication.timeSinceStartup;return;}}
                    Homing();
                }
                break;
            case 9:
                if(age<18)return;
                Check(boss.State==LancelotBossState.Complete&&Object.FindAnyObjectByType<GoalRingScreen>(),"final Homing automatically reaches original Sonic victory/results");
                Check(!boss.encounterMusic.Playing&&boss.encounterMusic.Starts==2,"both final results leave special song stopped");
                Check(race.isolation.Active&&!race.qte.Active&&!race.qte.panel.activeSelf,"results preserve police exclusion and never show QTE");
                Check(Application.targetFrameRate>0&&Application.targetFrameRate<=120,"120 FPS limit retained (not a stable FPS claim)");Photo("06-sonic-results");Finish();break;
        }
    }catch(Exception e){if(report==null)report=new StringBuilder();failures++;report.AppendLine("EXCEPTION "+e);if(race&&race.qte)race.qte.Hide();Finish();}}
}


