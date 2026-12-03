using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;

namespace SonicXInfinite.Integracion
{
 public sealed class SilverAnimatedFormation:MonoBehaviour
 {
  public Animator animator;public AnimationClip action;PlayableGraph graph;
  void Start(){if(!animator||!action)return;animator.applyRootMotion=false;graph=PlayableGraph.Create("Silver independent prop rig");var playable=AnimationClipPlayable.Create(graph,action);playable.SetApplyFootIK(false);var output=AnimationPlayableOutput.Create(graph,"Original prop action",animator);output.SetSourcePlayable(playable);graph.Play();}
  void OnDisable(){if(graph.IsValid())graph.Destroy();}
 }
}
