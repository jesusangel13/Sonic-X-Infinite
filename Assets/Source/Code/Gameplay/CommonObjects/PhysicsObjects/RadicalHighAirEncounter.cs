using System.Linq;
using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
 public sealed class RadicalHighAirEncounter:MonoBehaviour
 {
  public RadicalHighEncounterDirector director;public bool jet;public Transform mainRotor,tailRotor;public float safeAltitude=240;public AudioSource engine;
  public float flank=-1;public RadicalHighBuildingEvent buildingEvent;public Transform[] buildingTargets;public TrailRenderer trail;
  public ParticleSystem muzzleFlash;public AudioSource attackAudio;
  [Range(2,4)] public int burstSize=3; public float burstInterval=.24f;
  private int pendingShots; private float nextBurstShot;private float passDuration=6.375f,releaseAt=2.4f;private Vector3 cinematicImpact;
  private void OnEnable(){pendingShots=0;nextAttack=Time.time+8;}
  public int ShotsFired{get;private set;}
  private Rigidbody body;private Renderer[] authored;private Vector3 home,passStart,passEnd;private float nextAttack=14,nextPass=8,passAge;private bool visible,dropped;private int lastTarget=-1;
  public bool FlyoverVisible=>!jet||visible; public bool InPass=>visible; public float PassSpeed=>160;
  private RadicalHighDestructionSequence damageSequence;
  private void Awake(){body=GetComponent<Rigidbody>();damageSequence=GetComponent<RadicalHighDestructionSequence>();home=transform.position;authored=GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();if(jet)SetVisible(false);}
  private void SetVisible(bool value){visible=value;foreach(var r in authored)if(r)r.enabled=value;if(trail){trail.emitting=value;if(!value)trail.Clear();}if(engine){if(value)engine.Play();else engine.Stop();}}
  public bool BeginPass()
  {
   if(!jet||visible||!director||!director.Player||buildingTargets==null||buildingTargets.Length==0)return false;
   var p=director.Player.transform.position;float lead=director.Player.Kinematics.Speed>12?Mathf.Clamp((director.Player.Kinematics.Speed+18)*3.2f,0,200):0;int best=-1;float bestScore=float.PositiveInfinity;
   var heading=Vector3.ProjectOnPlane(director.Player.transform.forward,Vector3.up).normalized;if(heading.sqrMagnitude<.5f)heading=Vector3.forward;
   var camera=director.Player.Camera.GetCamera();if(camera){var viewForward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;if(viewForward.sqrMagnitude>.5f)heading=viewForward;}
   for(int i=0;i<buildingTargets.Length;i++)
   {
    if(i==lastTarget||!buildingTargets[i])continue;var box=buildingTargets[i].GetComponentInParent<BoxCollider>();if(!box||box.bounds.max.y<p.y+15)continue;
    var b=box.bounds;float height=Mathf.Clamp(p.y+22,b.min.y+8,b.max.y-3);
    var viewer=camera?camera.transform.position:p;var point=box.ClosestPoint(new Vector3(viewer.x,height,viewer.z));var delta=point-p;float flat=Vector3.ProjectOnPlane(delta,Vector3.up).magnitude;
    if(flat<85+lead||flat>230+lead||Vector3.Dot(Vector3.ProjectOnPlane(delta,Vector3.up).normalized,heading)<.35f)continue;
    if(Mathf.Abs(Vector3.Dot(delta,Vector3.Cross(Vector3.up,heading)))<32)continue;var outward=Vector3.ProjectOnPlane(viewer-b.center,Vector3.up).normalized;point+=outward*.8f;
    float score=flat+Random.Range(0,25);if(camera){var uv=camera.WorldToViewportPoint(point);if(uv.z<=0||uv.x<.08f||uv.x>.92f||uv.y<.2f||uv.y>.88f)continue;}
    if(score<bestScore){best=i;bestScore=score;cinematicImpact=point;}
   }
   if(best<0)return false;lastTarget=best;
   // Approach from the player's forward horizon; retain the safe altitude above all structures.
   var cross=(-heading-Vector3.Cross(Vector3.up,heading)*.4f).normalized;var center=p+heading*380;center.y=Mathf.Max(safeAltitude,p.y+65);
      passStart=center-cross*420;passEnd=center+cross*600;passDuration=6.375f;releaseAt=2.4f;
   // Prefer a short, visible flyover through an unobstructed corridor above the existing road.
   bool corridor=false;var side=Vector3.Cross(Vector3.up,heading);
   foreach(float lift in new[]{35f,55f,75f,95f})
   {
    foreach(float offset in new[]{0f,30f,-30f})
    {
     var a=p+heading*300+side*offset+Vector3.up*lift;var b=p-heading*180+side*offset+Vector3.up*lift;var v=b-a;
     if(Physics.SphereCast(a,8,v.normalized,out _,v.magnitude,1,QueryTriggerInteraction.Ignore))continue;
     if(camera){var uv=camera.WorldToViewportPoint(a);if(uv.z<=0||uv.x<.1f||uv.x>.9f||uv.y<.25f||uv.y>.9f||Physics.Linecast(camera.transform.position,a,1,QueryTriggerInteraction.Ignore))continue;}
     passStart=a;passEnd=b;cross=v.normalized;passDuration=3;releaseAt=1;corridor=true;break;
    }
    if(corridor)break;
   }
   passAge=0;   dropped=false;transform.SetPositionAndRotation(passStart,Quaternion.LookRotation(cross));if(body){body.position=passStart;body.rotation=transform.rotation;}
   nextPass=Time.time+Random.Range(30,45);if(trail)trail.Clear();SetVisible(true);return true;
  }
  private void Update()
  {
   if(mainRotor)mainRotor.Rotate(Vector3.up,1900*Time.deltaTime,Space.Self);if(tailRotor)tailRotor.Rotate(Vector3.right,2300*Time.deltaTime,Space.Self);
   if(!director||!director.Player)return;
   if(jet)
   {
    if(!visible){if(Time.time>nextPass&&director.Player.Kinematics.Speed>12){if(BeginPass())nextPass=Time.time+Random.Range(30,45);else nextPass=Time.time+3;}return;}
    passAge+=Time.deltaTime;if(!body)transform.position=Vector3.Lerp(passStart,passEnd,Mathf.Clamp01(passAge/passDuration));
    if(passAge>releaseAt&&!dropped&&buildingEvent&&!buildingEvent.gameObject.activeSelf){dropped=true;if(Vector3.Distance(director.Player.transform.position,cinematicImpact)>45)buildingEvent.Launch(transform.position,cinematicImpact);}
    if(passAge>passDuration+.025f){SetVisible(false);if(buildingEvent)buildingEvent.enabled=true;}return;
   }
   // Each escort reserves one global attack slot, then emits a short, dodgeable burst.
   bool maneuver=director.Player.StateMachine.CurrentState is SurgeEngine.Source.Code.Core.Character.States.FStateGrind
      or SurgeEngine.Source.Code.Core.Character.States.FStateAirObject
      or SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.FStateHoming
      ||director.Player.Kinematics.InAir||director.Player.Kinematics.Angle>25||director.Player.Life.IsDead;
   bool damaged=damageSequence&&damageSequence.DamageFraction>0;
   if(maneuver||damaged){pendingShots=0;nextAttack=Mathf.Max(nextAttack,Time.time+3);}
   bool slot=((int)(Time.time/10)%2==0)==(flank<0);
   if(!maneuver&&!damaged&&pendingShots==0&&Time.time>nextAttack&&slot
      &&Vector3.Distance(transform.position,director.Player.transform.position)<85&&director.TryAttack(transform.position,false))
   {nextAttack=Time.time+18;pendingShots=Mathf.Clamp(burstSize,2,4)-1;nextBurstShot=Time.time+burstInterval;ShotFeedback();}
   if(pendingShots>0&&Time.time>=nextBurstShot)
   {if(director.TryAttack(transform.position,false,true))ShotFeedback();pendingShots--;nextBurstShot=Time.time+burstInterval;}
   if(engine){engine.volume=.55f;engine.pitch=1-(damageSequence?damageSequence.DamageFraction*.22f:0);} // 3D distance attenuation.
  }
  private void ShotFeedback(){ShotsFired++;if(muzzleFlash)muzzleFlash.Play();if(attackAudio)attackAudio.Play();}
  private void FixedUpdate()
  {
   if(!director||!director.Player)return;var p=director.Player.transform;
   if(jet){if(visible){var next=Vector3.Lerp(passStart,passEnd,Mathf.Clamp01(passAge/passDuration));if(body)body.MovePosition(next);}return;}
   // Do not make a locked-on enemy flee faster than the native Homing Attack.
   if(director.Player.StateMachine.CurrentState is SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.FStateHoming homing
      && homing.CurrentTarget&&homing.CurrentTarget.transform.IsChildOf(transform))return;
   int section=director.roads.Nearest(p.position,out float along,out float error);if(section<0)return;
   var road=director.roads.sectors[section];var point=road.Sample(along+13,out var heading);var side=Vector3.Cross(Vector3.up,heading).normalized;
   var desired=point+side*(flank*12)+Vector3.up*8;
   float damage=damageSequence?damageSequence.DamageFraction:0;
   desired+=Vector3.up*(-damage*1.5f)+side*(Mathf.Sin(Time.time*4)*damage*.45f);
   float lateralError=Vector3.ProjectOnPlane(p.position-road.Sample(along,out _),Vector3.up).magnitude;
   if(lateralError>10||director.Player.Kinematics.Angle>45)desired=p.position+side*flank*24+Vector3.up*30;
   float step=72*Time.fixedDeltaTime;var delta=desired-transform.position;
   if(Physics.SphereCast(transform.position,3,delta.normalized,out _,Mathf.Min(delta.magnitude,step+9),1,QueryTriggerInteraction.Ignore))
   {
    var escape=Vector3.up+side*flank;
    if(Physics.SphereCast(transform.position,3,escape.normalized,out _,step+5,1,QueryTriggerInteraction.Ignore))return;
    desired=transform.position+escape.normalized*step;
   }
   var nextPosition=Vector3.MoveTowards(transform.position,desired,step);var look=heading;look.y=0;
   var rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look)*Quaternion.Euler(0,0,Mathf.Sin(Time.time*7)*damage*8),Time.fixedDeltaTime*3);
   if(body){body.MovePosition(nextPosition);body.MoveRotation(rotation);}else transform.SetPositionAndRotation(nextPosition,rotation);
  }
 }
}







