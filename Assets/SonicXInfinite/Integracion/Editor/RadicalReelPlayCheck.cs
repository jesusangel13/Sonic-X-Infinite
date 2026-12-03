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
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Collectables;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using Stage=SurgeEngine.Source.Code.Gameplay.CommonObjects.System.Stage;

[InitializeOnLoad]
public static class RadicalReelPlayCheck
{
    const string Log="Logs/RadicalCorreccion_20261130/";
    static bool active,ready,hookShot,loopShot;static int phase,index,ringCount;static double until,start;static CharacterBase player;static RadicalUpReel[] reels;static List<object> results=new();static float maxY;static double nextSample;static RadicalLoopCamera loop;
    static RadicalReelPlayCheck(){EditorApplication.update+=Tick;Application.logMessageReceived+=(m,s,t)=>{if(active&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Log+"play_errors.txt",m+"\n"+s+"\n");};}
    static void Move(Vector3 position,Quaternion rotation){player.StateMachine.SetState<FStateAir>(true);player.Rigidbody.position=position;player.Rigidbody.rotation=rotation;player.Rigidbody.linearVelocity=Vector3.zero;player.Kinematics.Normal=Vector3.up;Physics.SyncTransforms();}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&File.Exists(Log+"play.request"))
            {
                string request=File.ReadAllText(Log+"play.request").Trim();File.Delete(Log+"play.request");if(SceneManager.GetActiveScene().path!="Assets/Source/Scenes/Stages/radicalHigh.unity")return;
                results.Clear();hookShot=false;loopShot=false;active=true;ready=false;phase=request=="loops"?1:0;index=-1;player=null;start=EditorApplication.timeSinceStartup;File.WriteAllText(Log+"play_errors.txt","");EditorApplication.isPlaying=true;
            }
            if(!active)return;if(EditorApplication.timeSinceStartup-start>65){Finish("timeout");return;}
            if(!EditorApplication.isPlaying)return;if(!player)player=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();if(!player||Time.timeSinceLevelLoad<2)return;
            if(!ready){ready=true;reels=UnityEngine.Object.FindObjectsByType<RadicalUpReel>().OrderBy(r=>r.name).ToArray();foreach(var e in UnityEngine.Object.FindObjectsByType<SurgeEngine.Source.Code.Gameplay.Enemy.AeroCannon.AeroCannon>())e.gameObject.SetActive(false);until=0;}
            if(phase==0&&index>=0&&!hookShot&&reels[index].name=="UpReelRadi5"&&reels[index].Attachments>0&&reels[index].Completed==0&&reels[index].carriage.position.y>reels[index].transform.position.y-reels[index].length+15)
            {
                hookShot=true;ScreenCapture.CaptureScreenshot(Log+"agarradera_play.png");
                results.Add(new{test="hangingAnimation",state=player.StateMachine.CurrentState.GetType().Name,clips=player.GetComponentsInChildren<Animator>().Where(a=>a.isInitialized&&a.runtimeAnimatorController).SelectMany(a=>a.GetCurrentAnimatorClipInfo(0)).Select(c=>c.clip.name).ToArray()});
            }
            if(phase==0&&EditorApplication.timeSinceStartup>=until)
            {
                if(index>=0){var r=reels[index];results.Add(new{test="nativeHomingToReel",r.name,r.Attachments,r.Completed,kinematic=player.Rigidbody.isKinematic,state=player.StateMachine.CurrentState.GetType().Name,collected=Stage.Instance.Data.RingCount-ringCount});}
                index++;if(index>=reels.Length){phase=1;until=0;return;}
                var reel=reels[index];ringCount=Stage.Instance.Data.RingCount;
                Move(reel.target.transform.position+Vector3.back*6,Quaternion.identity);player.StateMachine.SetState<FStateHoming>(true).SetTarget(reel.target);until=EditorApplication.timeSinceStartup+4.2;
            }
            else if(phase==1)
            {
                foreach(var r in reels){r.Load();results.Add(new{test="checkpointReset",r.name,targetRestored=r.target.gameObject.activeSelf,resetPosition=Vector3.Distance(r.carriage.position,r.transform.position-Vector3.up*r.length)<.01f});}
                var panel=UnityEngine.Object.FindObjectsByType<DashPanel>().Where(p=>p.transform.position.z>360&&p.transform.position.z<363&&p.transform.position.x>0).First();
                Move(panel.transform.position+Vector3.up,Quaternion.identity);panel.OnEnter(player.Model.Collision,player);
                results.Add(new{test="dashPanel",speed=player.Kinematics.Speed,directionDot=Vector3.Dot(player.Rigidbody.linearVelocity.normalized,panel.transform.forward),position=panel.transform.position.ToString()});
                loop=UnityEngine.Object.FindObjectsByType<RadicalLoopCamera>().Single(c=>c.transform.parent.name=="Cámara exterior — looping del puente");
                StartLoop(false);
            }
            else if(phase==2||phase==3)
            {
                maxY=Mathf.Max(maxY,player.transform.position.y);if(!loopShot&&player.Rigidbody.position.y>-6){loopShot=true;File.WriteAllText(Log+(phase==3?"model_boost.json":"model_normal.json"),JsonConvert.SerializeObject(player.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r=>new{r.name,r.enabled,active=r.gameObject.activeInHierarchy,position=r.transform.position.ToString(),center=r.bounds.center.ToString(),size=r.bounds.size.ToString(),view=player.Camera.GetCamera().WorldToViewportPoint(r.bounds.center).ToString(),r.isVisible}),Formatting.Indented));ScreenCapture.CaptureScreenshot(Log+(phase==3?"looping_boost_play.png":"looping_play.png"));}
                if(EditorApplication.timeSinceStartup>=nextSample){nextSample=EditorApplication.timeSinceStartup+.2;var view=player.Camera.GetCamera().WorldToViewportPoint(player.transform.position);results.Add(new{test="loopSample",variant=phase==3?"boost":"normal",position=player.Rigidbody.position.ToString(),speed=player.Kinematics.Speed,view=view.ToString(),active=loop.Active,roll=player.Camera.GetCamera().transform.eulerAngles.z});}
                if(EditorApplication.timeSinceStartup<until&&player.Rigidbody.position.z<436)return;
                var cam=player.Camera.GetCamera();var viewport=cam.WorldToViewportPoint(player.transform.position);
                results.Add(new{test="loopPhysicalRun",activeLoopLights=UnityEngine.Object.FindObjectsByType<RadicalLoopVisibilityLight>().Count(l=>l.fixture&&l.fixture.enabled),inputEnabled=player.Input.PlayerInput.enabled,variant=phase==3?"boost":"normal",loop.Entries,loop.Releases,maxY,position=player.transform.position.ToString(),state=player.StateMachine.CurrentState.GetType().Name,viewport=viewport.ToString(),roll=cam.transform.eulerAngles.z});
                if(phase==2){StartLoop(true);return;}Finish("completed");
            }
        }catch(Exception e){results.Add(new{error=e.ToString()});Finish("exception");}
    }
    static void StartLoop(bool boostRun)
    {
        loop=UnityEngine.Object.FindObjectsByType<RadicalLoopCamera>().Single(c=>c.transform.parent.name==(boostRun?"Cámara exterior — looping izquierdo":"Cámara exterior — looping del puente"));
        Move(new Vector3(boostRun?-7.5f:7.5f,-39,347),Quaternion.identity);player.StateMachine.SetState<FStateGround>(true);player.Rigidbody.linearVelocity=Vector3.forward*(boostRun?50:45);player.Flags.AddFlag(new Flag(FlagType.OutOfControl,8));
        if(player.StateMachine.GetState(out FBoost boost)){boost.BoostEnergy=boost.MaxBoostEnergy;boost.Active=boostRun;}
        maxY=-39;nextSample=0;loopShot=false;until=EditorApplication.timeSinceStartup+6;phase=boostRun?3:2;
    }
    static void Finish(string reason){File.WriteAllText(Log+"play_results.json",JsonConvert.SerializeObject(new{reason,results},Formatting.Indented));active=false;EditorApplication.isPlaying=false;}
}











