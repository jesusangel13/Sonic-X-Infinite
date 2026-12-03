using UnityEngine;
namespace SonicXInfinite.Integracion {
 public sealed class SilverIntroEnergy:MonoBehaviour {
  public SilverIntro3D sequence;public SkinnedMeshRenderer runner;public Transform follow;public ParticleSystem speed;
  void LateUpdate(){if(!speed||!sequence||!runner||!follow)return;bool visible=sequence.IsRunning&&!sequence.IsBlack&&runner.enabled;speed.transform.position=follow.position;var emission=speed.emission;emission.enabled=visible;if(visible&&!speed.isPlaying)speed.Play();if(!visible&&speed.isPlaying)speed.Stop(false,ParticleSystemStopBehavior.StopEmitting);}
 }
}
