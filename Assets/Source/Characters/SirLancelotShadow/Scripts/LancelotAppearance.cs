using UnityEngine;
namespace SirLancelotShadow {
 // Appearance switches only geometry. There is always one body and one Animator.
 public sealed class LancelotAppearance : MonoBehaviour {
  public Animator animator;
  public Renderer[] wingRenderers=System.Array.Empty<Renderer>();
  public GameObject sword;
  [SerializeField] bool hasWings,hasSword;
  public bool HasWings=>hasWings;
  public bool HasSword=>hasSword;
  void OnEnable(){SetAppearance(hasWings,hasSword);}
  public void SetAppearance(bool wings,bool weapon){
   hasWings=wings;hasSword=weapon;
   foreach(var r in wingRenderers)if(r)r.enabled=wings;
   if(sword)sword.SetActive(weapon);
   if(animator&&animator.runtimeAnimatorController){animator.SetBool("HasWings",wings);animator.SetBool("HasSword",weapon);}
  }
 }
}
