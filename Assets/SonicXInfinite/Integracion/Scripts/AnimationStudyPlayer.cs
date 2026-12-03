using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SonicXInfinite.Integracion
{
 public sealed class AnimationStudyPlayer:MonoBehaviour
 {
  public Animator target;
  public AnimationClip[] clips;
  PlayableGraph graph;AnimationClipPlayable playable;int selected;bool paused;
  void Start(){Play(0);}
  public void Play(int index)
  {
   if(!target||clips==null||clips.Length==0)return;
   selected=(index+clips.Length)%clips.Length;
   if(graph.IsValid())graph.Destroy();
   target.applyRootMotion=false;graph=PlayableGraph.Create("Silver animation study");graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
   playable=AnimationClipPlayable.Create(graph,clips[selected]);playable.SetApplyFootIK(false);
   var output=AnimationPlayableOutput.Create(graph,"Original Silver rig",target);output.SetSourcePlayable(playable);graph.Play();paused=false;
  }
  void Update(){if(graph.IsValid()&&!paused&&playable.GetTime()>clips[selected].length)playable.SetTime(0);}
  public void Sample(float seconds){if(!graph.IsValid())return;paused=true;playable.SetSpeed(0);playable.SetTime(seconds);graph.Evaluate(0);}
  void OnGUI()
  {
   GUILayout.BeginArea(new Rect(10,Mathf.Max(10,Screen.height-130),Mathf.Min(620,Screen.width-20),120),GUI.skin.box);
   GUILayout.Label("BIBLIOTECA SILVER · Estudio de animaciones · Sin validación completa");
   if(clips!=null&&clips.Length>0){GUILayout.Label($"{selected+1}/{clips.Length} · {clips[selected].name}");GUILayout.Label($"Duración: {clips[selected].length:F3} segundos · FPS de trabajo: {clips[selected].frameRate}");
   GUILayout.BeginHorizontal();if(GUILayout.Button("Anterior"))Play(selected-1);if(GUILayout.Button(paused?"Reproducir":"Pausar")){paused=!paused;playable.SetSpeed(paused?0:1);}if(GUILayout.Button("Siguiente"))Play(selected+1);GUILayout.EndHorizontal();
   float time=GUILayout.HorizontalSlider((float)playable.GetTime(),0,clips[selected].length);if(Mathf.Abs(time-(float)playable.GetTime())>.05f){playable.SetTime(time);graph.Evaluate(0);}}
   GUILayout.EndArea();
  }
  void OnDestroy(){if(graph.IsValid())graph.Destroy();}
 }
}
