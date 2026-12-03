using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
namespace SirLancelotShadow.Boss {
 public sealed class LancelotDoomSpear : MonoBehaviour {
  public Animator animator;
  public LineRenderer warning;
  public Renderer[] emissive;
  public float speed=22,warningSeconds=.9f,maxLifetime=4;
  public MaterialPropertyBlock properties;
  public bool Flying {get;private set;}
  public Vector3 LockedDirection {get;private set;}
  public bool Live=>gameObject.activeSelf;
  LancelotBossEncounter owner;CharacterBase player;float elapsed,flight;bool locked;Vector3 ownerOffset;
  readonly RaycastHit[] hits=new RaycastHit[20];
  Color[][] glow;
  void Awake(){
   emissive=GetComponentsInChildren<SkinnedMeshRenderer>();
   glow=new Color[emissive.Length][];
   for(int r=0;r<emissive.Length;r++){var mats=emissive[r].sharedMaterials;glow[r]=new Color[mats.Length];for(int i=0;i<mats.Length;i++)glow[r][i]=mats[i].HasProperty("_EmissiveColor")?mats[i].GetColor("_EmissiveColor"):Color.black;}
  }
  public void Prepare(LancelotBossEncounter encounter,Vector3 origin,CharacterBase target,float delay){
   owner=encounter;player=target;elapsed=flight=0;locked=Flying=false;warningSeconds=delay;
   ownerOffset=owner.transform.InverseTransformPoint(origin);speed=owner.race?76:22;
   transform.position=origin;gameObject.SetActive(true);if(animator){animator.Rebind();animator.Update(0);}
   if(warning)warning.enabled=true;
  }
  void Update(){
   if(!owner||!player||!owner.Fighting){Retire();return;}
   elapsed+=Time.deltaTime;
   if(!Flying){
    if(owner.race)transform.position=owner.transform.TransformPoint(ownerOffset);
    // Track visibly during preparation, then lock for the last .3 seconds. No homing in flight.
    if(!locked){var delta=player.transform.position+Vector3.up*.15f-transform.position;LockedDirection=delta.normalized;transform.rotation=Quaternion.LookRotation(LockedDirection);}
    if(elapsed>=warningSeconds-.3f)locked=true;
    if(warning){warning.SetPosition(0,transform.position);warning.SetPosition(1,transform.position+LockedDirection*35);}
    if(elapsed<warningSeconds)return;
    Flying=true;if(warning)warning.enabled=false;owner.PlayCue(owner.spearRelease);
   }
   float step=speed*Time.deltaTime;Vector3 next=transform.position+LockedDirection*step;
   int count=Physics.SphereCastNonAlloc(transform.position,.22f,LockedDirection,hits,step,~0,QueryTriggerInteraction.Ignore);
   float nearest=float.PositiveInfinity;Collider chosen=null;Vector3 impact=next;
   for(int i=0;i<count;i++){
    var h=hits[i];if(!h.collider||h.collider.transform.IsChildOf(owner.transform)||h.collider.transform.IsChildOf(transform))continue;
    if(h.distance<nearest){nearest=h.distance;chosen=h.collider;impact=h.point;}
   }
   if(chosen){
    if(chosen.GetComponentInParent<CharacterBase>()==player&&!player.Life.IsDead)player.Life.TakeDamage(this);
    owner.Burst(impact);Retire();return;
   }
   // Character collider can be a trigger during homing; test its swept segment independently.
   Vector3 segment=next-transform.position;float t=segment.sqrMagnitude>0?Mathf.Clamp01(Vector3.Dot(player.transform.position-transform.position,segment)/segment.sqrMagnitude):0;
   if(Vector3.Distance(transform.position+segment*t,player.transform.position)<.8f&&!player.Life.IsDead){player.Life.TakeDamage(this);owner.Burst(next);Retire();return;}
   transform.position=next;flight+=Time.deltaTime;if(flight>maxLifetime)Retire();
   if(emissive!=null&&glow!=null){properties??=new MaterialPropertyBlock();float pulse=1+Mathf.Sin(elapsed*Mathf.PI*4/2.5f)*.1f;properties.SetFloat("_EmissiveExposureWeight",0);for(int r=0;r<emissive.Length;r++)for(int i=0;i<glow[r].Length;i++){properties.SetColor("_EmissiveColor",glow[r][i]*pulse);emissive[r].SetPropertyBlock(properties,i);}}
  }
  public void Retire(){Flying=false;if(warning)warning.enabled=false;gameObject.SetActive(false);}
 }
}
