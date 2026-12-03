using System.Collections.Generic;
using FMODUnity;
using SirLancelotShadow.Boss;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEngine;

namespace SonicXInfinite.Audio
{
    /// <summary>Owns only the music handoff for this encounter, never its gameplay.</summary>
    [DisallowMultipleComponent]
    public sealed class LancelotEncounterMusic : MonoBehaviour
    {
        public LancelotBossEncounter encounter;
        public AudioSource battleSource;
        public RadicalHighStageMusic[] stageMusic;
        public StudioEventEmitter stageEmitter;
        [Range(0, 1)] public float battleVolume = .55f;
        [Min(.05f)] public float stageFadeSeconds = .8f;
        [Min(.05f)] public float battleFadeSeconds = .3f;

        public bool HasTrack => battleSource && battleSource.clip;
        public bool Requested { get; private set; }
        public bool Playing => battleSource && battleSource.isPlaying;
        public int Starts { get; private set; }

        struct StageSource
        {
            public AudioSource source;
            public float volume;
            public bool wasPlaying;
        }

        readonly List<StageSource> capturedSources = new List<StageSource>();
        FMOD.Studio.EventInstance capturedEvent;
        bool captured, muted, eventWasPlaying, eventWasPaused, fadingStage;
        float eventVolume = 1, elapsed;

        void Awake()
        {
            if (!battleSource) return;
            battleSource.playOnAwake = false;
            battleSource.loop = true;
            battleSource.spatialBlend = 0;
            // The existing QTE pauses physics and SFX; music keeps its own timeline.
            battleSource.ignoreListenerPause = true;
            battleSource.Stop();
            battleSource.volume = 0;
        }

        public void BeginEncounter()
        {
            if (Requested || !isActiveAndEnabled || !HasTrack) return;
            CaptureStage();
            Requested = true;
            elapsed = 0;
            fadingStage = !muted;
            if (!fadingStage) StartTrack();
        }

        public void RestartEncounter()
        {
            EndEncounter();
            BeginEncounter();
        }

        void CaptureStage()
        {
            if (captured) return;
            captured = true;
            capturedSources.Clear();
            if (stageMusic != null)
                foreach (var music in stageMusic)
                    if (music && music.TryGetComponent(out AudioSource source) && source != battleSource)
                        capturedSources.Add(new StageSource
                        { source = source, volume = source.volume, wasPlaying = source.isPlaying });

            if (!stageEmitter && Stage.Instance) stageEmitter = Stage.Instance.BackgroundMusicEmitter;
            if (stageEmitter)
            {
                capturedEvent = stageEmitter.EventInstance;
                if (capturedEvent.isValid())
                {
                    capturedEvent.getPlaybackState(out var state);
                    eventWasPlaying = state != FMOD.Studio.PLAYBACK_STATE.STOPPED;
                    capturedEvent.getPaused(out eventWasPaused);
                    capturedEvent.getVolume(out eventVolume);
                }
            }
        }

        void Update()
        {
            if (!Requested) return;
            if (!encounter || !encounter.isActiveAndEnabled)
            {
                CancelEncounter();
                return;
            }
            var state = encounter.State;
            if (state == LancelotBossState.Dormant)
            {
                CancelEncounter();
                return;
            }
            if (state == LancelotBossState.Victory || state == LancelotBossState.GameOver ||
                state == LancelotBossState.Defeated || state == LancelotBossState.Complete ||
                (Stage.Instance && Stage.Instance.Data.State == StageState.Goal))
            {
                EndEncounter();
                return;
            }

            elapsed += Time.unscaledDeltaTime;
            if (fadingStage)
            {
                float gain = 1 - Mathf.Clamp01(elapsed / stageFadeSeconds);
                foreach (var item in capturedSources)
                    if (item.source && item.wasPlaying) item.source.volume = item.volume * gain;
                if (eventWasPlaying && capturedEvent.isValid()) capturedEvent.setVolume(eventVolume * gain);
                if (elapsed < stageFadeSeconds) return;
                SilenceStage();
                fadingStage = false;
                elapsed = 0;
                StartTrack();
            }
            else battleSource.volume = battleVolume * Mathf.Clamp01(elapsed / battleFadeSeconds);
        }

        void StartTrack()
        {
            // Only encounter entry/retry calls Play. Abilities and natural loops never do.
            battleSource.loop = true;
            battleSource.volume = 0;
            battleSource.Play();
            Starts++;
        }

        void SilenceStage()
        {
            if (!captured) return;
            foreach (var item in capturedSources)
                if (item.source && item.wasPlaying)
                {
                    item.source.Pause();
                    item.source.volume = item.volume;
                }
            if (eventWasPlaying && capturedEvent.isValid())
            {
                capturedEvent.setPaused(true);
                capturedEvent.setVolume(eventVolume);
            }
            muted = true;
        }

        public void EndEncounter()
        {
            if (Requested) SilenceStage();
            Requested = false;
            fadingStage = false;
            elapsed = 0;
            if (battleSource) { battleSource.Stop(); battleSource.volume = 0; }
        }

        public void CancelEncounter()
        {
            EndEncounter();
            foreach (var item in capturedSources)
                if (item.source)
                {
                    item.source.volume = item.volume;
                    if (item.wasPlaying) item.source.UnPause();
                }
            if (eventWasPlaying && capturedEvent.isValid())
            {
                capturedEvent.setVolume(eventVolume);
                capturedEvent.setPaused(eventWasPaused);
            }
            capturedSources.Clear();
            captured = muted = eventWasPlaying = false;
        }

        public void StopForSceneExit() => EndEncounter();
        void OnDisable() => EndEncounter();
        void OnDestroy() => EndEncounter();
    }
}
