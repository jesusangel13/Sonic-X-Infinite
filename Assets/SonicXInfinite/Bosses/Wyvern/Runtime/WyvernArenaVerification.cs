#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace SonicXInfinite.Wyvern
{
    // Explicit opt-in Play Mode integration checks. Never runs in a player build.
    [DefaultExecutionOrder(500)]public sealed class WyvernArenaVerification : MonoBehaviour
    {
        public WyvernBattleManager b;readonly List<string> results=new List<string>();Keyboard keyboard;Mouse mouse;InputSettings originalSettings,testSettings;string folder="Logs/WyvernArena_20261130/";int errors;
        void Check(string name,bool success,string data=""){results.Add((success?"FUNCIONAL":"PENDIENTE")+" | "+name+" | "+data);File.WriteAllLines(folder+"play_checks.txt",results);}
        void Error(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(folder+"play_errors.txt",message+"\n"+trace+"\n");}}
        float offscreen,maxOffscreen;
        void LateUpdate(){if(!b||!b.IsSimulating)return;var v=Camera.main.WorldToViewportPoint(b.player.transform.position+Vector3.up*.6f);if(v.z>0&&v.x>.01f&&v.x<.99f&&v.y>.01f&&v.y<.99f)offscreen=0;else offscreen+=Time.unscaledDeltaTime;maxOffscreen=Mathf.Max(maxOffscreen,offscreen);}
        void Press(params Key[] keys){if(!keyboard.enabled)InputSystem.EnableDevice(keyboard);keyboard.MakeCurrent();InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
        IEnumerator Wait(float seconds){float t=0;while(t<seconds){t+=Time.unscaledDeltaTime;yield return null;}}
        IEnumerator Start()
        {
            Application.logMessageReceived+=Error;originalSettings=InputSystem.settings;testSettings=Instantiate(originalSettings);testSettings.hideFlags=HideFlags.DontSave;testSettings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;testSettings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings=testSettings;keyboard=InputSystem.AddDevice<Keyboard>("WyvernVerificationKeyboard");b.input.testing=true;b.input.testKeyboard=keyboard;
            yield return Wait(3);Check("Escena y combate",b.State==ArenaState.Combat);Check("MP3 streaming y duración",b.music.track&&b.music.Source.isPlaying&&b.music.track.length>340,b.music.track?b.music.track.length.ToString():"sin clip");
            var samples=new float[512];b.music.Source.GetOutputData(samples,0);yield return Wait(.15f);b.music.Source.GetOutputData(samples,0);float peak=0;foreach(var value in samples)peak=Mathf.Max(peak,Mathf.Abs(value));Check("Señal PCM musical",peak>.00001f,"pico "+peak);
            b.audio.Play("attack",b.player.Position);b.audio.Voice();foreach(var source in b.GetComponents<AudioSource>())if(source!=b.music.Source&&source.isPlaying)source.GetOutputData(samples,0);yield return Wait(.1f);peak=0;foreach(var source in b.GetComponents<AudioSource>())if(source!=b.music.Source&&source.isPlaying){source.GetOutputData(samples,0);foreach(var value in samples)peak=Mathf.Max(peak,Mathf.Abs(value));}Check("Señal PCM efectos y voz",peak>.00001f,"pico "+peak);
            Check("Un Sonic y un Wyvern",Array.FindAll(b.visuals.forms,f=>f.activeSelf).Length==1&&b.boss.animator);Check("AudioMixer 5 grupos",b.audio.mixer&&b.audio.mixer.FindMatchingGroups("").Length>=6);
            var bone=b.visuals.Animator.GetComponentsInChildren<Transform>();var poses=Array.ConvertAll(bone,t=>t.localRotation);yield return Wait(.5f);int moved=0;for(int i=0;i<bone.Length;i++)if(Quaternion.Angle(poses[i],bone[i].localRotation)>.1f)moved++;Check("Rig Sonic animado",moved>4,"huesos cambiados "+moved);
            bone=b.boss.animator.GetComponentsInChildren<Transform>();poses=Array.ConvertAll(bone,t=>t.localRotation);yield return Wait(.5f);moved=0;for(int i=0;i<bone.Length;i++)if(Quaternion.Angle(poses[i],bone[i].localRotation)>.1f)moved++;Check("Rig Wyvern animado",moved>4,"huesos cambiados "+moved);
            b.boss.Damage(1,true);var start=b.player.Position;Press(Key.W);yield return Wait(.6f);Press();var flight=Vector3.Distance(start,b.player.Position);Check("Vuelo por input WASD",flight>5,"desplazamiento "+flight);
            start=b.player.Position;Press(Key.W,Key.LeftShift);yield return Wait(.6f);Press();Check("Boost por input",Vector3.Distance(start,b.player.Position)>flight*1.15f);
            start=b.player.Position;Press(Key.Space);yield return Wait(.5f);Press();Check("Ascenso",b.player.Position.y>start.y+3);Press(Key.LeftCtrl);yield return Wait(.5f);Press();Check("Descenso",b.player.Velocity.y<0);
            var pad=InputSystem.AddDevice<Gamepad>("WyvernVerificationPad");b.input.testGamepad=pad;start=b.player.Position;InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=new Vector2(1,0)});yield return Wait(.5f);Check("Vuelo mediante mando virtual",b.input.UsingGamepad&&Vector3.Distance(start,b.player.Position)>3);InputSystem.QueueStateEvent(pad,new GamepadState());yield return Wait(.1f);InputSystem.RemoveDevice(pad);b.input.testGamepad=null;Press(Key.W);yield return Wait(.1f);Press();
            int starts=b.music.Starts;float musicTime=b.music.Source.time;b.boss.ForcePhase2();yield return Wait(.3f);Check("Fase 2 sin reinicio musical",b.boss.Phase2&&b.music.Starts==starts&&b.music.Source.time>musicTime);
            b.player.SetPosition(b.boss.TargetPoint+Vector3.back*32);int returned=b.missiles.ReturnedHits;int parries=b.combat.Parries;b.combat.BeginParry();yield return Wait(.16f);var missile=b.missiles.Launch(b.player.Position+Vector3.forward*3,Vector3.back);yield return Wait(.15f);Check("Parry sujeta el mismo misil",missile&&missile.Held&&b.combat.Parries==parries+1);yield return Wait(.8f);Check("Parry lanza el mismo misil",missile&&missile.Returned);yield return Wait(2);Check("Misil devuelto golpea Wyvern",b.missiles.ReturnedHits>returned);
            b.missiles.Clear();int perfect=b.combat.PerfectParries;b.combat.BeginParry();b.missiles.Launch(b.player.Position+Vector3.forward*2,Vector3.back);yield return Wait(.15f);Check("Perfect Parry",b.combat.PerfectParries>perfect);yield return Wait(1);
            foreach(var skill in b.config.skills)
            {
                b.boss.Damage(.01f,true);b.player.SetPosition(b.boss.TargetPoint+Vector3.back*(b.boss.HurtRadius+2));b.combat.ChargeMeters();int hits=b.combat.ValidHits;bool started=b.combat.Activate(skill.skill);yield return Wait(skill.windup+skill.window+skill.recovery+1.2f);Check("Habilidad "+skill.title,started&&b.combat.ValidHits>hits,"impactos "+(b.combat.ValidHits-hits));
            }
            foreach(SuperForm form in Enum.GetValues(typeof(SuperForm))){b.TransformTo(form);yield return Wait(1.3f);Check("Forma "+form,b.visuals.Form==form&&Array.FindAll(b.visuals.forms,f=>f.activeSelf).Length==1);ScreenCapture.CaptureScreenshot(folder+"Play_"+form+".png");yield return Wait(.2f);}
            // A fresh battle from full health, completed through the real skill impact path.
            b.Restart();yield return Wait(2.5f);b.TransformTo(SuperForm.CyberSonic);yield return Wait(1.2f);int fightHits=b.combat.ValidHits;int attempts=0;
            while(b.boss.Health>b.config.bossHealth*b.config.finalThreshold&&b.State==ArenaState.Combat&&attempts<65)
            {
                b.player.SetPosition(b.boss.TargetPoint+Vector3.back*(b.boss.HurtRadius+2));b.combat.Activate(SuperSkill.GrandSlam);attempts++;yield return Wait(1.85f);File.WriteAllText(folder+"full_battle_progress.txt","Ataques "+attempts+" / vida "+b.boss.Health+" / rings "+b.Rings);
            }
            Check("Combate desde vida completa hasta fase final",b.FinalReady&&b.combat.ValidHits>fightHits,"ataques "+attempts+" vida "+b.boss.Health+" rings "+b.Rings);starts=b.music.Starts;
            b.BeginFinalQTE();var bossPos=b.boss.transform.position;musicTime=b.music.Source.time;yield return Wait(.5f);Check("QTE mantiene música y pausa IA",b.State==ArenaState.QTE&&Vector3.Distance(bossPos,b.boss.transform.position)<.01f&&b.music.Source.time>musicTime);
            b.ResolveQTE(false);Check("QTE fallido permite continuar",b.State==ArenaState.Combat);
            b.music.Source.time=b.music.track.length-.2f;yield return Wait(.7f);Check("Bucle real de la pista",b.music.Source.isPlaying&&b.music.Source.time<2&&b.music.Starts==starts);
            b.SetPaused(true);musicTime=b.music.Source.time;yield return Wait(.35f);Check("Pausa musical",Mathf.Abs(b.music.Source.time-musicTime)<.1f);b.SetPaused(false);yield return Wait(.35f);Check("Resume musical",b.music.Source.time>musicTime);
            mouse=InputSystem.AddDevice<Mouse>();b.input.testMouse=mouse;b.BeginFinalQTE();Press(Key.X);yield return Wait(.15f);Press();yield return Wait(.15f);InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return Wait(.15f);InputSystem.QueueStateEvent(mouse,new MouseState());yield return Wait(.15f);Press(Key.X);yield return Wait(.15f);Press();yield return Wait(2);Check("Remate QTE y victoria",b.State==ArenaState.Victory,"estado "+b.State+" paso "+b.QTEStep);yield return Wait(1.4f);Check("Fade musical victoria",!b.music.Source.isPlaying);
            b.Restart();yield return Wait(2.5f);Check("Reinicio limpio",b.State==ArenaState.Combat&&b.missiles.ActiveCount==0&&b.music.Source.isPlaying&&!b.combat.Busy);yield return Wait(1);b.HurtPlayer(b.config.initialRings+100);yield return Wait(1.5f);Check("Derrota y fin musical",b.State==ArenaState.Defeat&&!b.music.Source.isPlaying);
            Check("Cámara mantiene a Sonic en encuadre",maxOffscreen<.3f,"mayor intervalo fuera "+maxOffscreen+" s");Check("Consola de prueba",errors==0,"errores "+errors);Check("Rendimiento medido en Editor",b.AverageFPS>0,"media "+b.AverageFPS+" FPS; peor "+b.WorstFrameMs+" ms; memoria administrada "+b.ManagedMemoryMB+" MB; Game View "+Screen.width+"x"+Screen.height+"; no equivale a build");
            b.Restart();Press();InputSystem.RemoveDevice(keyboard);keyboard=null;Application.logMessageReceived-=Error;File.WriteAllText(folder+"play_done.txt",DateTime.Now.ToString("O"));Destroy(this);
        }
        void OnDisable(){Application.logMessageReceived-=Error;if(b){b.input.testing=false;b.input.testKeyboard=null;b.input.testMouse=null;b.input.testGamepad=null;}if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null&&mouse.added)InputSystem.RemoveDevice(mouse);if(originalSettings)InputSystem.settings=originalSettings;if(testSettings)Destroy(testSettings);}
    }
}
#endif

