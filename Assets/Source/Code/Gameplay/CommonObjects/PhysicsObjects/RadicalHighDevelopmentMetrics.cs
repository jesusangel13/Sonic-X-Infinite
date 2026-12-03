using UnityEngine;
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using Unity.Profiling;
using SurgeEngine.Source.Code.Core.Character.System;
#endif
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    // Development player telemetry only; no HUD, camera or gameplay changes.
    public sealed class RadicalHighDevelopmentMetrics:MonoBehaviour
    {
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
        private ProfilerRecorder draws;
        private float elapsed,nextReport=5;
        private int frames;
        private void OnEnable()
        {
            draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            Debug.Log("RadicalHigh hardware GPU="+SystemInfo.graphicsDeviceName+" resolution="+Screen.width+"x"+Screen.height);
        }
        private void Update()
        {
            elapsed+=Time.unscaledDeltaTime;frames++;
            if(elapsed<nextReport)return;
            var player=FindAnyObjectByType<CharacterBase>();
            Debug.Log($"RadicalHigh performance fps={frames/elapsed:F1} drawCalls={(draws.Valid?draws.LastValue:0)} playerAlive={player&&!player.Life.IsDead}");
            nextReport+=5;
            if(nextReport>35)enabled=false;
        }
        private void OnDisable(){draws.Dispose();}
#endif
    }
}
