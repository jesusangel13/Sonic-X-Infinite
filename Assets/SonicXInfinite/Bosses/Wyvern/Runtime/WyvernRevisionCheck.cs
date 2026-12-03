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
    public sealed class WyvernRevisionCheck:MonoBehaviour
    {
        public WyvernBattleManager battle;const string Log="Logs/WyvernRevision_20261201/";List<string> results=new List<string>();int errors;Keyboard keyboard;InputSettings original,temporary;
        void Check(string name,bool ok,string info=""){results.Add((ok?"FUNCIONAL":"PENDIENTE")+" | "+name+" | "+info);File.WriteAllLines(Log+"checks.txt",results);}
        void Error(string m,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(Log+"runtime_errors.txt",m+"\n"+stack);}}
        IEnumerator Start(){var b=battle;Application.logMessageReceived+=Error;original=InputSystem.settings;temporary=Instantiate(original);temporary.hideFlags=HideFlags.DontSave;temporary.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;temporary.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings=temporary;keyboard=InputSystem.AddDevice<Keyboard>();b.input.testing=true;b.input.testKeyboard=keyboard;b.Restart();yield return new WaitForSecondsRealtime(2.5f);
            var hud=FindFirstObjectByType<WyvernSurgeHUD>();Check("HUD original presente y conectado",hud&&hud.timeText&&hud.scoreText&&hud.ringText&&hud.boostFill);ScreenCapture.CaptureScreenshot(Log+"HUD_original.png");
            var position=b.boss.transform.position;b.boss.Damage(1,true);yield return new WaitForSecondsRealtime(1);Check("Wyvern sigue desplazándose al reaccionar",Vector3.Distance(position,b.boss.transform.position)>2);yield return new WaitForSecondsRealtime(1.5f);Check("Recupera vuelo sin atasco de aturdimiento",b.boss.State!=WyvernState.Stun);
            b.player.SetPosition(b.boss.TargetPoint+Vector3.back*6);int animations=b.visuals.AnimationChanges,hits=b.combat.ValidHits;float hp=b.boss.Health;b.combat.Activate(SuperSkill.Combo);yield return new WaitForSecondsRealtime(1.05f);Check("Puñetazo animado aplica daño",b.boss.Health<hp&&b.visuals.AnimationChanges>animations&&b.combat.ValidHits>hits);
            animations=b.visuals.AnimationChanges;hp=b.boss.Health;b.combat.Activate(SuperSkill.Combo);yield return new WaitForSecondsRealtime(1.05f);Check("Segundo puñetazo reinicia y alterna clip",b.boss.Health<hp&&b.visuals.AnimationChanges>animations);
            b.missiles.Clear();b.player.SetPosition(b.boss.TargetPoint+Vector3.back*30);int returned=b.missiles.ReturnedHits;b.combat.BeginParry();var missile=b.missiles.Launch(b.player.Position+Vector3.forward*2,Vector3.back);int id=missile.GetInstanceID();yield return new WaitForSecondsRealtime(.12f);Check("Parry agarra el misil",missile.Held&&!missile.Returned&&b.combat.CounterActive);float rings=b.Rings;b.HurtPlayer(100);Check("Agarre protegido de daño",b.Rings==rings);yield return new WaitForSecondsRealtime(.25f);Check("Misil acompaña la mano",missile.Held&&Vector3.Distance(missile.transform.position,b.visuals.HandPoint())<1.5f);ScreenCapture.CaptureScreenshot(Log+"Parry_agarre.png");yield return new WaitForSecondsRealtime(.55f);Check("Lanza el mismo misil",missile.GetInstanceID()==id&&missile.Returned&&!missile.Held);yield return new WaitForSecondsRealtime(2);Check("Misil lanzado impacta Wyvern",b.missiles.ReturnedHits>returned);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftShift));yield return new WaitForSecondsRealtime(.6f);InputSystem.QueueStateEvent(keyboard,new KeyboardState());Check("Barra de Boost refleja consumo",b.player.BoostEnergy<99&&b.player.BoostEnergy>0);
            b.Restart();yield return new WaitForSecondsRealtime(2.5f);Check("Reinicio restituye HUD y control",b.player.BoostEnergy==100&&b.State==ArenaState.Combat&&!b.combat.CounterActive&&b.missiles.ActiveCount==0);Check("Música conservada",b.music.Source.isPlaying);Check("Sin errores nuevos",errors==0,"errores="+errors);ScreenCapture.CaptureScreenshot(Log+"Arena_revisada.png");File.WriteAllText(Log+"done.txt",DateTime.Now.ToString("O"));Destroy(this);
        }
        void OnDisable(){Application.logMessageReceived-=Error;if(battle){battle.input.testing=false;battle.input.testKeyboard=null;}if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);if(original)InputSystem.settings=original;if(temporary)Destroy(temporary);}
    }
}
#endif
