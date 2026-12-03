using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;

// Opt-in smoke test using the existing controller and ordinary keyboard actions.
[InitializeOnLoad]
public static class RadicalNativeGameplayPlayTest
{
    const string Dir="Logs/RadicalReplacement_20261124/NativePlay/";
    const string Scene="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    static int springContacts; static float maxHeight; static string lastCamera; static int cameraChanges;
    static bool active;static double start,next;static Keyboard keyboard;static CharacterBase player;static int shot;static ProfilerRecorder cpu;
    static RadicalNativeGameplayPlayTest()
    {
        EditorApplication.update+=Tick;
        SurgeEngine.Source.Code.Gameplay.CommonObjects.ObjectEvents.OnObjectTriggered+=obj=>{if(active&&obj is SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Spring){springContacts++;File.AppendAllText(Dir+"contacts.jsonl",JsonConvert.SerializeObject(new{type=obj.GetType().Name,name=obj.name,time=Time.time,position=obj.transform.position.ToString("F3")})+"\n");}};
        Application.logMessageReceived+=(m,s,t)=>{if(active&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");};
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(File.Exists(Dir+"play.request"))
            {
                File.Delete(Dir+"play.request");
                if(SceneManager.GetActiveScene().path!=Scene)throw new Exception("Preview scene must be active.");
                springContacts=0;maxHeight=0;cameraChanges=0;lastCamera=null;File.WriteAllText(Dir+"contacts.jsonl","");active=true;player=null;keyboard=null;shot=0;next=0;start=EditorApplication.timeSinceStartup;
                File.WriteAllText(Dir+"samples.jsonl","");File.WriteAllText(Dir+"errors.txt","");
                cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);EditorApplication.isPlaying=true;
            }
            if(!active)return;
            if(EditorApplication.timeSinceStartup-start>45){End();return;}
            if(!EditorApplication.isPlaying)return;
            if(!player)player=UnityEngine.Object.FindObjectsByType<CharacterBase>(FindObjectsSortMode.None).FirstOrDefault(p=>p.Input&&p.Input.PlayerInput);
            if(!player)return;
            if(keyboard==null){keyboard=InputSystem.AddDevice<Keyboard>("RadicalHighwayNativeProbe");player.Input.PlayerInput.actions.devices=new InputDevice[]{keyboard};player.StateMachine.GetState(out FBoost initialBoost);if(initialBoost!=null)initialBoost.BoostEnergy=initialBoost.MaxBoostEnergy;File.WriteAllText(Dir+"conditions.txt","Test supplies one full Boost charge through the existing FBoost API. Production controller and initial Boost settings unchanged. Keyboard inputs only; no position, velocity or state override.\n");start=EditorApplication.timeSinceStartup;}
            double elapsed=EditorApplication.timeSinceStartup-start;
            var keys=elapsed>3&&elapsed<9 ? (elapsed>5.4&&elapsed<6.8?new KeyboardState(Key.W):new KeyboardState(Key.W,Key.LeftShift)) : new KeyboardState();
            maxHeight=Mathf.Max(maxHeight,player.transform.position.y);
            string cameraName=player.Camera.StateMachine.Top?player.Camera.StateMachine.Top.name:"normal";
            if(lastCamera!=cameraName){cameraChanges++;lastCamera=cameraName;}
            InputSystem.QueueStateEvent(keyboard,keys);
            if(EditorApplication.timeSinceStartup>next)
            {
                next=EditorApplication.timeSinceStartup+.25;
                player.StateMachine.GetState(out FBoost boost);
                File.AppendAllText(Dir+"samples.jsonl",JsonConvert.SerializeObject(new {elapsed,t=Time.time,position=player.transform.position.ToString("F3"),velocity=player.Rigidbody.linearVelocity.ToString("F3"),speed=player.Rigidbody.linearVelocity.magnitude,state=player.StateMachine.CurrentState?.GetType().Name,dead=player.Life.IsDead,camera=cameraName,cameraState=player.Camera.StateMachine.CurrentState?.GetType().Name,cameraPosition=player.Camera.GetCameraTransform().position.ToString("F3"),cameraFov=player.Camera.GetCamera().fieldOfView,input=player.Input.enabled,boostEnergy=boost?.BoostEnergy,cpuMs=cpu.Valid?cpu.LastValue/1000000.0:-1})+"\n");
            }
            if((shot==0&&elapsed>4)||(shot==1&&elapsed>8.5)||(shot==2&&elapsed>11)){ScreenCapture.CaptureScreenshot(Dir+"preview_"+shot+".png");shot++;}
            if(elapsed>14)End();
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");End();}
    }
    static void End()
    {
        if(keyboard!=null){if(player&&player.Input&&player.Input.PlayerInput)player.Input.PlayerInput.actions.devices=null;InputSystem.RemoveDevice(keyboard);keyboard=null;}
        File.WriteAllText(Dir+"summary.json",JsonConvert.SerializeObject(new{springContacts,maxHeight,cameraChanges,lastCamera,seconds=EditorApplication.timeSinceStartup-start},Formatting.Indented));
        cpu.Dispose();active=false;EditorApplication.isPlaying=false;
    }
}
