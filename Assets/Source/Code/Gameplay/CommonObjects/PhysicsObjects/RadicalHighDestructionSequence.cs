using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
 [DisallowMultipleComponent]
 public sealed class RadicalHighDestructionSequence:MonoBehaviour
 {
  public enum DestructionKind{Vehicle,Helicopter,Barricade}
  public DestructionKind kind;
  [Min(.3f)] public float reactionDuration=2.4f;
  [Min(1)] public float cleanupDuration=5.5f;
  public ParticleSystem smoke,sparks;public AudioSource impactAudio;
  public Light flash;
  [Range(-1,2)] public int accidentStyle=-1;
  private static int nextVariant;
  public Transform[] buildingTargets;public Rigidbody[] fragments;
  public bool Running{get;private set;}public bool Exploded{get;private set;}
  public float DamageFraction{get;private set;}public Vector3 ImpactPoint{get;private set;}
  public bool HasBuildingTarget{get;private set;}public int AccidentVariant{get;private set;}
  private Rigidbody body;private RadicalHighTrafficAgent traffic;private RadicalHighAirEncounter air;
  private RadicalHighDestructible damage;private RadicalHighImpactPool pool;
  private Vector3 scale,start;private Quaternion initialRotation;private float age,wheelSpeed;
  private Vector3[] fragmentPositions,fragmentScales;private Quaternion[] fragmentRotations;
  private Collider[] ownColliders,playerColliders;private bool collisionIgnored;
  private void Awake()
  {
   body=GetComponent<Rigidbody>();traffic=GetComponent<RadicalHighTrafficAgent>();air=GetComponent<RadicalHighAirEncounter>();damage=GetComponent<RadicalHighDestructible>();scale=transform.localScale;
   ownColliders=GetComponentsInChildren<Collider>(true);
   if(fragments!=null){fragmentPositions=new Vector3[fragments.Length];fragmentScales=new Vector3[fragments.Length];fragmentRotations=new Quaternion[fragments.Length];for(int i=0;i<fragments.Length;i++){fragmentPositions[i]=fragments[i].transform.localPosition;fragmentScales[i]=fragments[i].transform.localScale;fragmentRotations[i]=fragments[i].transform.localRotation;}}
  }
  private void OnEnable()
  {
   Running=Exploded=HasBuildingTarget=false;DamageFraction=age=0;transform.localScale=scale;
   if(flash)flash.enabled=false;
   if(air)air.enabled=true;if(traffic)traffic.enabled=true;
   if(smoke)smoke.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(sparks)sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
   if(fragments!=null&&fragmentPositions!=null)for(int i=0;i<fragments.Length;i++){var f=fragments[i];f.isKinematic=true;f.transform.localPosition=fragmentPositions[i];f.transform.localRotation=fragmentRotations[i];f.transform.localScale=fragmentScales[i];f.gameObject.SetActive(false);}
   IgnorePlayer(false);
  }
  private void IgnorePlayer(bool value)
  {
   if(value&&!collisionIgnored){var p=FindAnyObjectByType<CharacterBase>();if(p)playerColliders=p.GetComponentsInChildren<Collider>(true);}
   if(playerColliders!=null&&ownColliders!=null)foreach(var a in ownColliders)foreach(var b in playerColliders)if(a&&b&&a!=b)Physics.IgnoreCollision(a,b,value);
   collisionIgnored=value;
  }
  public void Damaged(float fraction)
  {
   if(Running)return;DamageFraction=fraction;if(impactAudio)impactAudio.Play();if(sparks)sparks.Play();
   if(smoke){var emission=smoke.emission;emission.rateOverTime=3+fraction*10;smoke.Play();}
  }
  public void Begin(Component sender,RadicalHighImpactPool effects)
  {
   if(Running)return;Running=true;age=0;pool=effects;start=transform.position;initialRotation=transform.rotation;
   DamagedBeforeFall();IgnorePlayer(true);
   if(traffic){wheelSpeed=traffic.Speed;traffic.SuspendForDestruction();}
   if(air){air.enabled=false;if(air.attackAudio)air.attackAudio.Stop();}
   if(kind==DestructionKind.Helicopter){ChooseBuilding();if(body){body.isKinematic=true;body.useGravity=false;}reactionDuration=Mathf.Max(2.8f,reactionDuration);}
   else if(kind==DestructionKind.Vehicle&&body)
   {
    AccidentVariant=accidentStyle<0?nextVariant++%3:accidentStyle;body.isKinematic=false;body.useGravity=true;body.constraints=RigidbodyConstraints.None;body.angularDamping=.65f;
    var side=transform.right*((GetInstanceID()&1)==0?1:-1);
    body.linearVelocity=transform.forward*Mathf.Clamp(wheelSpeed*.65f+9,9,34)+side*5+Vector3.up*(AccidentVariant==2?5:1.5f);
    body.angularVelocity=AccidentVariant==0?Vector3.up*5:AccidentVariant==1?Vector3.up*9:transform.forward*8+Vector3.up*2;
   }
   else if(kind==DestructionKind.Barricade)
   {
    foreach(var renderer in GetComponentsInChildren<MeshRenderer>())if(!renderer.GetComponentInParent<Rigidbody>()||renderer.GetComponentInParent<Rigidbody>()==body)renderer.enabled=false;
    foreach(var c in GetComponents<Collider>())c.enabled=false;
    if(fragments!=null)foreach(var f in fragments){f.gameObject.SetActive(true);f.isKinematic=false;f.linearVelocity=transform.forward*4+Vector3.up*3+Random.insideUnitSphere*2;f.angularVelocity=Random.insideUnitSphere*7;}
    IgnorePlayer(true);
   }
  }
  private void DamagedBeforeFall(){DamageFraction=1;if(impactAudio)impactAudio.Play();if(sparks)sparks.Play();if(smoke)smoke.Play();}
  private void ChooseBuilding()
  {
   float best=float.PositiveInfinity;ImpactPoint=start+Vector3.down*24+transform.right*22;
   var player=FindAnyObjectByType<CharacterBase>();
   if(buildingTargets==null)return;
   foreach(var marker in buildingTargets)
   {
    if(!marker)continue;var box=marker.GetComponentInParent<BoxCollider>();if(!box)continue;var b=box.bounds;
    var candidate=box.ClosestPoint(start);candidate.y=Mathf.Clamp(start.y-14,b.min.y+3,Mathf.Max(b.min.y+3,b.max.y-2));
    var outward=Vector3.ProjectOnPlane(start-candidate,Vector3.up).normalized;candidate+=outward*.7f;
    float distance=Vector3.Distance(start,candidate);
    if(candidate.y>start.y-3||distance<12||distance>180||(player&&Vector3.Distance(player.transform.position,candidate)<24))continue;
    if(Physics.Linecast(start,candidate,out var hit,1,QueryTriggerInteraction.Ignore)&&hit.collider!=box)continue;
    if(distance<best){best=distance;ImpactPoint=candidate;HasBuildingTarget=true;}
   }
  }
  private void FixedUpdate()
  {
   if(!Running)return;age+=Time.fixedDeltaTime;
   if(flash){flash.enabled=Exploded&&age<reactionDuration+.18f;flash.intensity=flash.enabled?800*(1-(age-reactionDuration)/.18f):0;}
   if(kind==DestructionKind.Helicopter&&!Exploded)
   {
    float t=Mathf.Clamp01(age/reactionDuration);var position=Vector3.Lerp(start,ImpactPoint,t*t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*2);
    var rotation=initialRotation*Quaternion.Euler(t*50,t*420,t*75);
    if(body){body.MovePosition(position);body.MoveRotation(rotation);}else transform.SetPositionAndRotation(position,rotation);
    if(air){if(air.mainRotor)air.mainRotor.Rotate(Vector3.up,1400*(1-t*.6f)*Time.fixedDeltaTime);if(air.tailRotor)air.tailRotor.Rotate(Vector3.right,1800*Time.fixedDeltaTime);if(air.engine){air.engine.pitch=1-t*.55f;air.engine.volume=.55f*(1-t*.6f);}}
   }
   if(traffic&&traffic.wheels!=null&&age<reactionDuration)foreach(var wheel in traffic.wheels)if(wheel)wheel.Rotate(Vector3.right,wheelSpeed*(1-age/reactionDuration)*Time.fixedDeltaTime/.34f*Mathf.Rad2Deg,Space.Self);
   if(!Exploded&&age>=reactionDuration)
   {
    Exploded=true;if(pool&&kind!=DestructionKind.Barricade)pool.Play(kind==DestructionKind.Helicopter?ImpactPoint:transform.position+Vector3.up,kind==DestructionKind.Helicopter?4:1.4f);
    if(kind==DestructionKind.Vehicle&&fragments!=null){foreach(var f in fragments){f.gameObject.SetActive(true);f.isKinematic=false;f.linearVelocity=Vector3.up*4+Random.insideUnitSphere*5;f.angularVelocity=Random.insideUnitSphere*8;}IgnorePlayer(true);}
    if(air&&air.engine)air.engine.Stop();if(smoke)smoke.Stop(true,ParticleSystemStopBehavior.StopEmitting);
   }
   float fade=Mathf.Clamp01((cleanupDuration-age)/1.1f);
   if(fragments!=null)for(int i=0;i<fragments.Length;i++)fragments[i].transform.localScale=fragmentScales[i]*fade;
   if(kind!=DestructionKind.Barricade)transform.localScale=scale*fade;
   if(age>=cleanupDuration){Running=false;damage.Retire();}
  }
  private void OnCollisionEnter(Collision c)
  {
   if(kind!=DestructionKind.Barricade||Running)return;var sonic=c.collider.GetComponentInParent<CharacterBase>();if(sonic&&sonic.StateMachine.GetState(out FBoost boost)&&boost.Active)damage.TakeDamage(sonic);
  }
 }
}
