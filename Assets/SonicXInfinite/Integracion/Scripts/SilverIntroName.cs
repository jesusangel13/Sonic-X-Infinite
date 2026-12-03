using UnityEngine;
namespace SonicXInfinite.Integracion {
 public sealed class SilverIntroName:MonoBehaviour {
  public SilverIntro3D sequence;public CanvasGroup group;public RectTransform label;
  void LateUpdate(){float t=sequence&&sequence.IsRunning&&!sequence.IsBlack?sequence.TimeSeconds:-1;float fade=Mathf.Clamp01((t-10.7f)/.16f)*Mathf.Clamp01((13.45f-t)/.18f);group.alpha=fade;label.anchoredPosition=new Vector2(Mathf.Lerp(-65,0,1-Mathf.Pow(1-fade,3)),0);}
  void OnDisable(){if(group)group.alpha=0;}
 }
}
