using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
 [RequireComponent(typeof(Rigidbody))]
 public sealed class RadicalHighTrafficAgent:MonoBehaviour
 {
  public enum DrivingState{Patrol,Detection,Pursuit,Interception,Fleeing,Yielding,LostControl,Retirement,AmbushApproach,AmbushBraking,AmbushHold}
  public bool police; public Transform visual; public Light redLight,blueLight; public ParticleSystem tireSmoke; public AudioSource siren,engine,skidAudio; public Transform[] wheels;
  public float maximumSpeed=62,acceleration=17;
  public DrivingState State{get;private set;} public bool Drifting{get;private set;} public float Speed=>speed; public float Age=>age; public int Sector=>sector; public bool Crashed=>crashed; public float Along=>distance; public bool Fleeing{get;private set;}
  public RadicalHighTrafficAgent ChaseTarget{get;set;}
  public AudioSource collisionAudio;
  public float CollisionSoundCooldown=.65f;
  public int CollisionSoundsPlayed{get;private set;}
  private float nextCollisionSound;
  public bool IsAmbush{get;private set;}
  private float ambushStop,ambushAngle,ambushHold;
  private Vector3 roadUp=Vector3.up;
  private Quaternion[] wheelRest;
  private float wheelAngle;
  public bool GroundContact{get;private set;}
  public float GroundClearance{get;private set;}
  public void StopDrivingAudio(){if(siren)siren.Stop();if(engine)engine.Stop();if(skidAudio)skidAudio.Stop();}
  public void SuspendForDestruction(){crashed=true;State=DrivingState.LostControl;StopDrivingAudio();enabled=false;}
  private void AnimateWheels(float dt,float steer)
  {
   if(wheels==null)return;
   if(wheelRest==null||wheelRest.Length!=wheels.Length){wheelRest=new Quaternion[wheels.Length];for(int i=0;i<wheels.Length;i++)if(wheels[i])wheelRest[i]=wheels[i].localRotation;}
   wheelAngle=Mathf.Repeat(wheelAngle+speed*dt/.34f*Mathf.Rad2Deg,360);
   for(int i=0;i<wheels.Length;i++)if(wheels[i])wheels[i].localRotation=Quaternion.AngleAxis(wheels[i].localPosition.z>0?Mathf.Clamp(steer,-28,28):0,Vector3.up)*wheelRest[i]*Quaternion.AngleAxis(wheelAngle,Vector3.right);
  }
  public void ConfigureAmbush(float stopAlong,bool broadside)
  {
   IsAmbush=true;ambushStop=stopAlong;ambushAngle=broadside?52:25;ambushHold=0;
   State=DrivingState.AmbushApproach;ChaseTarget=null;
  }
  public void PlayCollisionSound(float severity)
  {
   if(!collisionAudio||!collisionAudio.clip||severity<2||Time.time<nextCollisionSound)return;
   nextCollisionSound=Time.time+CollisionSoundCooldown;collisionAudio.pitch=Mathf.Lerp(1.15f,.7f,Mathf.Clamp01(severity/40));
   collisionAudio.PlayOneShot(collisionAudio.clip,Mathf.Lerp(.12f,.8f,Mathf.Clamp01(severity/35)));CollisionSoundsPlayed++;
  }
  private Rigidbody body; private RadicalHighRoadNetwork network; private CharacterBase player; private RadicalHighEncounterDirector director;
  private int sector; private float distance,lane,targetLane,speed,age,crashTimer,nextThink,desired,bend; private bool crashed,stagedAccident; private Vector3 crashSide;
  public void Activate(RadicalHighRoadNetwork roads,CharacterBase sonic,int section,float start,float side,bool accident=false)
  {
   network=roads;player=sonic;sector=section;distance=start;lane=targetLane=side;speed=age=crashTimer=0;crashed=false;stagedAccident=accident;nextThink=0;ChaseTarget=null;IsAmbush=false;
   State=police?DrivingState.Detection:DrivingState.Patrol;if(!body)body=GetComponent<Rigidbody>();if(!director)director=FindAnyObjectByType<RadicalHighEncounterDirector>();
   body.isKinematic=false;body.useGravity=true;body.mass=950;body.constraints=RigidbodyConstraints.None;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;body.linearDamping=.05f;body.angularDamping=3;roadUp=Vector3.up;
   var point=roads.sectors[sector].Sample(start,out var heading);var position=point+Vector3.Cross(Vector3.up,heading).normalized*lane+Vector3.up*.2f;var rotation=Quaternion.LookRotation(heading);
   // Inactive pooled rigidbodies need their transform placed before reactivation.
   transform.SetPositionAndRotation(position,rotation);body.position=position;body.rotation=rotation;body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero;
   gameObject.SetActive(true);enabled=true;if(siren&&police)siren.Play();if(engine)engine.Play();
  }
  public void SetFleeing(bool value){Fleeing=value;if(!police)State=value?DrivingState.Fleeing:DrivingState.Patrol;}
  private bool LaneFree(float candidate,Vector3 heading)
  {
   var center=body.position+Vector3.Cross(Vector3.up,heading).normalized*(candidate-lane)+heading*4+Vector3.up;
   if(director)foreach(var other in director.Traffic)if(other&&other!=this&&other.gameObject.activeSelf&&Vector3.Distance(other.transform.position,center)<7)return false;
   return !Physics.CheckBox(center,new Vector3(1,.6f,3),Quaternion.LookRotation(heading),1|(1<<LayerMask.NameToLayer("Rail")),QueryTriggerInteraction.Ignore);
  }
  private void Think(Vector3 heading)
  {
   if(IsAmbush){desired=38;State=ambushStop-distance>12?DrivingState.AmbushApproach:DrivingState.AmbushBraking;return;}
   bool secondary=ChaseTarget&&ChaseTarget.gameObject.activeSelf;var goal=secondary?ChaseTarget.transform.position:player.transform.position;float range=Vector3.Distance(goal,body.position);
   State=police?(range>190?DrivingState.Retirement:range>28?DrivingState.Pursuit:DrivingState.Interception):Fleeing?DrivingState.Fleeing:DrivingState.Patrol;
   desired=police?Mathf.Clamp((secondary?ChaseTarget.Speed:player.Kinematics.Speed)+(range>25?18:4),Mathf.Min(25,maximumSpeed),maximumSpeed):Fleeing?43:23;
   if(State==DrivingState.Retirement)desired=20;
   var side=Vector3.Cross(Vector3.up,heading).normalized;
   if(police&&State==DrivingState.Interception){network.sectors[sector].Nearest(goal,out float along);float goalLane=Mathf.Clamp(Vector3.Dot(goal-network.sectors[sector].Sample(along,out _),side),-4.5f,4.5f);if(!secondary&&Mathf.Abs(goalLane)<2.5f)goalLane=lane<0?-3:3;if(LaneFree(goalLane,heading))targetLane=goalLane;}
   bool blocked=false;
   if(director)foreach(var other in director.Traffic)
   {
    if(!other||other==this||!other.gameObject.activeSelf||other.Crashed)continue;var delta=other.transform.position-body.position;float ahead=Vector3.Dot(delta,heading);
    if(ahead>0&&ahead<Mathf.Max(9,speed*.5f)&&Mathf.Abs(Vector3.Dot(delta,side))<2)blocked=true;
    if(!police&&!Fleeing&&other.police&&delta.sqrMagnitude<1600){State=DrivingState.Yielding;float outside=lane<0?-5:5;if(LaneFree(outside,heading))targetLane=outside;desired=18;}
   }
   if(blocked){float alternate=lane<=0?3.6f:-3.6f;if(LaneFree(alternate,heading))targetLane=alternate;else desired=Mathf.Min(desired,8);}
  }
  private void FixedUpdate()
  {
   if(!network||!player)return;float dt=Time.fixedDeltaTime;age+=dt;
   if(crashed){if(crashTimer==0){body.constraints=RigidbodyConstraints.None;body.useGravity=true;body.linearVelocity=transform.forward*speed*.6f+Vector3.up*5+crashSide*7;body.angularVelocity=transform.forward*9;}crashTimer+=dt;AnimateWheels(dt,0);if(crashTimer>5)gameObject.SetActive(false);return;}
   GroundContact=Physics.Raycast(body.position+Vector3.up*2,-Vector3.up,out var ground,5,1,QueryTriggerInteraction.Ignore)&&Vector3.Dot(ground.normal,Vector3.up)>.45f;
   if(GroundContact){roadUp=Vector3.Slerp(roadUp,ground.normal,dt*10);GroundClearance=Vector3.Dot(body.position-ground.point,roadUp);}
   var road=network.sectors[sector];road.Nearest(body.position,out distance);int next=network.Connected(sector,true);
   if(IsAmbush)
   {
    road.Nearest(player.transform.position,out float playerAlong);
    if(ambushHold>4||playerAlong>ambushStop+18){IsAmbush=false;ambushHold=0;nextThink=0;}
    else if(ambushStop-distance<6)
    {
     State=DrivingState.AmbushBraking;speed=Mathf.MoveTowards(speed,0,dt*38);
     road.Sample(distance,out var h);var targetRotation=Quaternion.LookRotation(h)*Quaternion.Euler(0,Mathf.Sign(lane)*ambushAngle,0);
     float turn=Vector3.SignedAngle(transform.forward,targetRotation*Vector3.forward,Vector3.up)*Mathf.Deg2Rad;
     body.angularVelocity=new Vector3(0,Mathf.Clamp(turn*5,-2.8f,2.8f),0);var v=h*speed;v.y=body.linearVelocity.y;body.linearVelocity=Vector3.MoveTowards(body.linearVelocity,v,dt*48);
     if(tireSmoke){var emission=tireSmoke.emission;emission.enabled=speed>2;}if(skidAudio&&speed>3&&!skidAudio.isPlaying)skidAudio.Play();
     if(skidAudio&&speed<1)skidAudio.Stop();AnimateWheels(dt,ambushAngle);
     if(speed<.5f){State=DrivingState.AmbushHold;ambushHold+=dt;}
     return;
    }
   }
   if(next>=0&&distance>road.Length-1.5f){sector=next;road=network.sectors[sector];road.Nearest(body.position,out distance);}
   float look=Mathf.Clamp(speed*.4f,5,15);var aim=road.Sample(distance+look,out var heading);next=network.Connected(sector,true);
   if(distance+look>road.Length&&next>=0)aim=network.sectors[next].Sample(distance+look-road.Length,out heading);
   if(Time.time>=nextThink){nextThink=Time.time+.18f+(GetInstanceID()&3)*.015f;Think(heading);}
   bend=Vector3.Angle(transform.forward,heading);float wanted=desired*Mathf.Lerp(1,.52f,Mathf.Clamp01(bend/65));
   if(IsAmbush)wanted=Mathf.Min(wanted,Mathf.Sqrt(56*Mathf.Max(0,ambushStop-distance)));
   if(next<0)wanted=Mathf.Min(wanted,Mathf.Sqrt(48*Mathf.Max(0,road.Length-distance-6)));
   speed=Mathf.MoveTowards(speed,wanted,(wanted<speed?28:acceleration)*dt);lane=Mathf.MoveTowards(lane,targetLane,dt*2.2f);aim+=Vector3.Cross(Vector3.up,heading).normalized*lane;
   var steering=Vector3.ProjectOnPlane(aim-body.position,roadUp).normalized;
   if(steering.sqrMagnitude>.1f){float turn=Vector3.SignedAngle(transform.forward,steering,roadUp)*Mathf.Deg2Rad;var targetRotation=Quaternion.LookRotation(steering,roadUp);body.MoveRotation(Quaternion.RotateTowards(body.rotation,targetRotation,dt*125));body.angularVelocity=Vector3.zero;var velocity=steering*speed+roadUp*Vector3.Dot(body.linearVelocity,roadUp);if(GroundContact)velocity-=roadUp*2;body.linearVelocity=Vector3.MoveTowards(body.linearVelocity,velocity,dt*55);}
   Drifting=police&&bend>7&&speed>19;if(visual)visual.localRotation=Quaternion.Euler(0,Drifting?Mathf.Clamp(Vector3.SignedAngle(transform.forward,heading,Vector3.up),-18,18):0,0);
   if(tireSmoke){var emission=tireSmoke.emission;emission.enabled=Drifting;}if(skidAudio){if(Drifting&&!skidAudio.isPlaying)skidAudio.Play();else if(!Drifting&&skidAudio.isPlaying)skidAudio.Stop();}if(engine)engine.pitch=.8f+speed/65;
   AnimateWheels(dt,Vector3.SignedAngle(transform.forward,steering,roadUp));
   road.Sample(distance+22,out var ahead);if(stagedAccident&&age>3&&speed>31&&Vector3.Angle(heading,ahead)>15)Crash(Vector3.Cross(Vector3.up,heading));
   if(Vector3.Distance(body.position,player.transform.position)>240||body.position.y<road.Sample(distance,out _).y-12)gameObject.SetActive(false);
  }
  private void Update(){bool red=Mathf.Repeat(Time.time*3,1)<.5f;if(redLight)redLight.enabled=red;if(blueLight)blueLight.enabled=!red;}
  public void Crash(Vector3 side){if(crashed)return;PlayCollisionSound(Mathf.Max(5,speed*.5f));crashed=true;crashSide=side;State=DrivingState.LostControl;StopDrivingAudio();if(GetComponent<RadicalHighDestructionSequence>())GetComponent<RadicalHighDestructible>().BeginAccident();}
  private bool BoostContact(Collision collision)
  {
   var sonic=collision.collider.GetComponentInParent<CharacterBase>();
   if(!sonic||sonic.StateMachine==null||!sonic.StateMachine.GetState(out FBoost boost)||!boost.Active)return false;
   GetComponent<RadicalHighDestructible>().TakeDamage(sonic);return true;
  }
  private void OnCollisionEnter(Collision collision){var contact=collision.GetContact(0);if(Mathf.Abs(contact.normal.y)<.75f)PlayCollisionSound(Mathf.Abs(Vector3.Dot(collision.relativeVelocity,contact.normal)));if(BoostContact(collision)||!network||crashed||age<1)return;if(collision.relativeVelocity.magnitude>22&&contact.normal.y<.5f)Crash(contact.normal);}
  private void OnCollisionStay(Collision collision){BoostContact(collision);}
  private void OnDisable(){if(siren)siren.Stop();if(engine)engine.Stop();if(skidAudio)skidAudio.Stop();if(collisionAudio)collisionAudio.Stop();if(tireSmoke)tireSmoke.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
 }
}

