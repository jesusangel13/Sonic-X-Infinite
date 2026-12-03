using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SonicXInfinite.Integracion
{
    /// <summary>Plays the environment clips recovered from w06a10; never moves gameplay objects.</summary>
    public sealed class RadicalBuildingAnimation : MonoBehaviour
    {
        [Serializable] public struct Building { public Animator animator; public AnimationClip clip; }
        public Building[] buildings=Array.Empty<Building>();
        PlayableGraph graph;
        public bool IsPlaying => graph.IsValid()&&graph.IsPlaying();
        void OnEnable()
        {
            if(!Application.isPlaying)return;
            graph=PlayableGraph.Create("Radical Highway — original environment motions");
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            foreach(var building in buildings)
            {
                if(!building.animator||!building.clip)continue;
                building.animator.applyRootMotion=false;
                var playable=AnimationClipPlayable.Create(graph,building.clip);
                playable.SetApplyFootIK(false);playable.SetApplyPlayableIK(false);
                AnimationPlayableOutput.Create(graph,building.animator.name,building.animator).SetSourcePlayable(playable);
            }
            graph.Play();
        }
        void OnDisable(){if(graph.IsValid())graph.Destroy();}
    }
}
