using UnityEngine;
namespace SirLancelotShadow.Boss {
 // One existing sword, with its authored hand transform preserved. No second weapon mesh.
 public sealed class LancelotSwordSocket : MonoBehaviour {
  public Transform sword,hand,back;
  public Vector3 handPosition,handEuler,handScale=Vector3.one;
  public Vector3 backPosition,backEuler=new Vector3(15,0,-35);
  public bool InHand {get;private set;}
  public bool Tossing {get;private set;}
  Vector3 tossStart,tossEnd,tossScale;Quaternion tossRotation;float tossTime;bool settled;
  public void SetHand(bool equipped){
   Tossing=false;settled=false;InHand=equipped;if(!sword)return;
   sword.gameObject.SetActive(true);sword.SetParent(equipped?hand:back,false);
   sword.localPosition=equipped?handPosition:backPosition;
   sword.localRotation=Quaternion.Euler(equipped?handEuler:backEuler);
   sword.localScale=handScale;
  }
  public void Toss(){
   if(!sword||Tossing)return;
   SetHand(true);tossStart=sword.position;tossEnd=transform.position+transform.forward*1.8f+Vector3.up*.35f;
   tossRotation=sword.rotation;sword.SetParent(transform,true);tossScale=sword.localScale;tossTime=0;Tossing=true;InHand=false;
  }
  void LateUpdate(){
   if(!sword)return;
   if(!Tossing){if(!settled){sword.localPosition=InHand?handPosition:backPosition;sword.localRotation=Quaternion.Euler(InHand?handEuler:backEuler);sword.localScale=handScale;}else{sword.position=tossEnd;sword.rotation=tossRotation;sword.localScale=tossScale;}return;}
   tossTime+=Time.deltaTime;float t=Mathf.Clamp01(tossTime/1.65f);
   sword.position=Vector3.Lerp(tossStart,tossEnd,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*2.2f);
   sword.rotation=Quaternion.AngleAxis(t*720,transform.right)*tossRotation;
   sword.localScale=tossScale;
   if(t>=1){var renderer=sword.GetComponent<Renderer>();if(renderer){sword.position+=Vector3.up*(transform.position.y+.035f-renderer.bounds.min.y);tossEnd=sword.position;}Tossing=false;settled=true;}
  }
 }
}
