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
public static class RadicalPreviewPlayTest
{
    const string Dir="Logs/RadicalReplacement_20261124/Play/";
    const string Scene="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    static bool active;static double start,next;static Keyboard keyboard;static CharacterBase player;static int shot;static ProfilerRecorder cpu;
    static RadicalPreviewPlayTest()
    {
        EditorApplication.update+=Tick;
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
                active=true;player=null;keyboard=null;shot=0;next=0;start=EditorApplication.timeSinceStartup;
                File.WriteAllText(Dir+"samples.jsonl","");File.WriteAllText(Dir+"errors.txt","");
                cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);EditorApplication.isPlaying=true;
            }
            if(!active)return;
            if(EditorApplication.timeSinceStartup-start>45){End();return;}
            if(!EditorApplication.isPlaying)return;
            if(!player)player=UnityEngine.Object.FindObjectsByType<CharacterBase>(FindObjectsSortMode.None).FirstOrDefault(p=>p.Input&&p.Input.PlayerInput);
            if(!player)return;
            if(keyboard==null){keyboard=InputSystem.AddDevice<Keyboard>("RadicalHighwayPreviewProbe");player.Input.PlayerInput.actions.devices=new InputDevice[]{keyboard};player.StateMachine.GetState(out FBoost initialBoost);if(initialBoost!=null)initialBoost.BoostEnergy=initialBoost.MaxBoostEnergy;File.WriteAllText(Dir+"conditions.txt","Test supplies one full Boost charge through the existing FBoost API. Production controller and initial Boost settings unchanged. Keyboard inputs only; no position, velocity or state override.\n");start=EditorApplication.timeSinceStartup;}
            double elapsed=EditorApplication.timeSinceStartup-start;
            var keys=elapsed>4&&elapsed<7 ? (elapsed>=6&&elapsed<6.6 ? new KeyboardState(Key.W,Key.Space) : new KeyboardState(Key.W)) : elapsed>=7&&elapsed<8 ? new KeyboardState(Key.W,Key.LeftShift) : new KeyboardState();
            InputSystem.QueueStateEvent(keyboard,keys);
            if(EditorApplication.timeSinceStartup>next)
            {
                next=EditorApplication.timeSinceStartup+.25;
                player.StateMachine.GetState(out FBoost boost);
                File.AppendAllText(Dir+"samples.jsonl",JsonConvert.SerializeObject(new {elapsed,t=Time.time,position=player.transform.position.ToString("F3"),velocity=player.Rigidbody.linearVelocity.ToString("F3"),speed=player.Rigidbody.linearVelocity.magnitude,state=player.StateMachine.CurrentState?.GetType().Name,dead=player.Life.IsDead,input=player.Input.enabled,boostEnergy=boost?.BoostEnergy,cpuMs=cpu.Valid?cpu.LastValue/1000000.0:-1})+"\n");
            }
            if((shot==0&&elapsed>4)||(shot==1&&elapsed>8.5)||(shot==2&&elapsed>11)){ScreenCapture.CaptureScreenshot(Dir+"preview_"+shot+".png");shot++;}
            if(elapsed>12)End();
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");End();}
    }
    static void End()
    {
        if(keyboard!=null){if(player&&player.Input&&player.Input.PlayerInput)player.Input.PlayerInput.actions.devices=null;InputSystem.RemoveDevice(keyboard);keyboard=null;}
        cpu.Dispose();active=false;EditorApplication.isPlaying=false;
    }
}
