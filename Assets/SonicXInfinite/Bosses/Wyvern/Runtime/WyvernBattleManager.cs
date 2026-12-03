using System.Collections;
using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    [DefaultExecutionOrder(-50)]public sealed class WyvernBattleManager : MonoBehaviour
    {
        public WyvernBattleConfig config;public WyvernArenaInput input;public SuperSonicFlightController player;public SuperSonicVisuals visuals;public SuperSonicCombatController combat;
        public WyvernBossController boss;public WyvernMissilePool missiles;public WyvernEnergyPool projectiles;public WyvernArenaCamera cameraRig;public new WyvernAudioController audio;public WyvernBattleMusicController music;
        public ParticleSystem[] effects;public WyvernRecoveredEffects recoveredEffects;public ArenaState State {get;private set;}public float Rings {get;private set;}public bool Paused {get;private set;}public bool FinalReady {get;private set;}
        public bool IsActive=>State==ArenaState.Combat||State==ArenaState.QTE;public bool IsSimulating=>State==ArenaState.Combat&&!Paused;public bool CanControl=>IsSimulating&&!transforming&&!finishing;
        public int Restarts {get;private set;}public int QTEStep {get;private set;}public float QTERemaining=>Mathf.Max(0,qteTime);
        public float AverageFPS=>frames/Mathf.Max(.01f,measureSeconds);public float WorstFrameMs {get;private set;}public double ManagedMemoryMB=>System.GC.GetTotalMemory(false)/(1024.0*1024.0);
        float stateTime,qteTime,hurtUntil;int effectNext,oldCap,frames;float measureSeconds;bool transforming,oldBackground,finishing;public string Message {get;private set;}
        void Start(){oldCap=Application.targetFrameRate;oldBackground=Application.runInBackground;Application.runInBackground=true;Application.targetFrameRate=120;Restart();}
        void Update()
        {
            frames++;measureSeconds+=Time.unscaledDeltaTime;WorstFrameMs=Mathf.Max(WorstFrameMs,Time.unscaledDeltaTime*1000);
            if(input.Pause)SetPaused(!Paused);if(Paused)return;
            if(State==ArenaState.Introduction){stateTime+=Time.deltaTime;if(stateTime>2){State=ArenaState.Combat;music.Begin();Message="Desvía un misil con Parry para aturdir a Wyvern.";}}
            if(IsSimulating){if(!config.InfiniteRings)Rings=Mathf.Max(0,Rings-config.ringDrainPerSecond*Time.deltaTime);if(Rings<=0&&config.endBattleAtZeroRings)Lose();}
            if(State==ArenaState.QTE){qteTime-=Time.unscaledDeltaTime;if(input.QTEPress(QTEStep)){QTEStep++;audio.Play("ui",player.Position);qteTime=2.4f;if(QTEStep>=3)ResolveQTE(true);}else if(qteTime<=0)ResolveQTE(false);}
        }
        public void Restart(){StopAllCoroutines();Restarts++;SetPaused(false);State=ArenaState.Introduction;stateTime=0;FinalReady=false;transforming=false;finishing=false;QTEStep=0;hurtUntil=0;Rings=config.initialRings;combat.ResetCombat();missiles.Clear();projectiles.Clear();audio.StopAll();music.ResetTrack();boss.ResetBoss();visuals.SetForm(SuperForm.SuperSonic);player.ResetFlight(new Vector3(0,65,-35));cameraRig.Snap();foreach(var e in effects)e.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);FreezeActors(false);Message="SUPER SONIC vs WYVERN — Arena de pruebas";}
        public void HurtPlayer(int rings){if(!IsSimulating||finishing||combat.CounterActive||Time.time<hurtUntil||Time.time<player.DodgeUntil)return;hurtUntil=Time.time+.8f;if(!config.SuperSonicInvulnerable)Rings=Mathf.Max(0,Rings-rings);if(!combat.Busy)visuals.Play("brake_neutral",false,.35f);Effect(player.Position,Color.red);audio.Play("playerHit",player.Position);if(Rings<=0&&config.endBattleAtZeroRings)Lose();}
        public void RestoreRings(){Rings=config.initialRings;}
        public void OfferFinal(){FinalReady=true;Message="Wyvern debilitado. R / Cruceta arriba: remate con QTE.";}
        public void BeginFinalQTE(bool debug=false){if(!IsSimulating||(!FinalReady&&!debug))return;combat.ResetCombat();State=ArenaState.QTE;QTEStep=0;qteTime=3;FreezeActors(true);visuals.PauseAnimation(false);visuals.Play("Event_dragon01_finish_qte01_start",false,3);boss.Play("finish_qte01_start");boss.animator.speed=1;Message="REMATE — completa las tres indicaciones";}
        public void ResolveQTE(bool success){if(State!=ArenaState.QTE)return;FreezeActors(false);State=ArenaState.Combat;if(success)StartCoroutine(Finale());else{HurtPlayer(60);visuals.Play("Event_dragon01_finish_qte01_miss",false,.8f);boss.Play("finish_qte01_miss");Message="Remate fallido. Puedes volver a intentarlo.";}}
        IEnumerator Finale(){finishing=true;combat.ResetCombat();player.MotionOwned=true;visuals.Play("Event_dragon01_finish_qte01_success",false,1.5f);boss.Play("finish_qte01_success");audio.Play("attack",player.Position);float t=0;while(t<1.2f&&IsSimulating){t+=Time.deltaTime;var target=boss.TargetPoint;var radial=(player.Position-target).normalized;var contact=target+radial*(boss.HurtRadius+.8f);player.SetPosition(Vector3.MoveTowards(player.Position,contact,Mathf.Max(160,config.boostSpeed)*Time.deltaTime));Effect(player.Position,Color.cyan);yield return null;}if(IsSimulating)boss.Damage(config.bossHealth,true);player.MotionOwned=false;}
        public void Win(){if(State==ArenaState.Victory||State==ArenaState.Defeat)return;State=ArenaState.Victory;EndAudio();Message="VICTORIA — Wyvern derrotado. Reinicia desde F10.";visuals.Burst();}
        public void Lose(){if(State==ArenaState.Defeat||State==ArenaState.Victory)return;State=ArenaState.Defeat;visuals.Play("dead_finish_01",false,4);EndAudio();Message="SIN RINGS — Reinicia desde F10.";}
        void EndAudio(){combat.ResetCombat();missiles.Clear();projectiles.Clear();audio.StopAll();music.Finish();FreezeActors(false);if(visuals.boostTrail)visuals.boostTrail.Stop();transforming=false;finishing=false;}
        public void TransformTo(SuperForm form){if(CanControl&&!combat.Busy&&visuals.Form!=form)StartCoroutine(TransformRoutine(form));}
        IEnumerator TransformRoutine(SuperForm form){transforming=true;visuals.Play("justparry_start",false,1);visuals.Burst();audio.Play("transform",player.Position);float t=0;while(t<.5f){if(IsSimulating)t+=Time.deltaTime;yield return null;}visuals.SetForm(form);visuals.Play("parry_fly",false,.5f);t=0;while(t<.5f){if(IsSimulating)t+=Time.deltaTime;yield return null;}transforming=false;finishing=false;}
        public void SetPaused(bool paused){Paused=paused;FreezeActors(paused||State==ArenaState.QTE);if(music){if(paused)music.Pause();else music.Resume();}}
        void FreezeActors(bool freeze){if(visuals)visuals.PauseAnimation(freeze);if(boss&&boss.animator)boss.animator.speed=freeze?0:1;}
        public void Effect(Vector3 at,Color color){if(effects==null||effects.Length==0)return;var e=effects[effectNext++%effects.Length];e.transform.position=at;var main=e.main;main.startColor=color;if(recoveredEffects)recoveredEffects.Impact(e,color);e.Play();}
        void OnDisable(){if(music)music.ResetTrack();if(audio)audio.StopAll();FreezeActors(false);Application.targetFrameRate=oldCap;Application.runInBackground=oldBackground;}
    }
}


