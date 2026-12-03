using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
namespace SonicXInfinite.Integracion {
 public sealed class SilverPsychicWave:MonoBehaviour {
  CharacterBase player;Vector3 direction;float speed,remaining=2.5f;LineRenderer line;Mesh glowMesh;
  public void Initialize(CharacterBase target,Material material,Vector3 forward,float velocity,Material glowMaterial=null){player=target;direction=forward.normalized;speed=velocity;line=gameObject.AddComponent<LineRenderer>();line.sharedMaterial=material;line.useWorldSpace=false;line.widthMultiplier=.07f;line.positionCount=33;line.startColor=new Color(.3f,1,.8f);line.endColor=new Color(.1f,1,.7f);for(int i=0;i<33;i++){float a=Mathf.Lerp(-Mathf.PI*.5f,Mathf.PI*.5f,i/32f);line.SetPosition(i,new Vector3(Mathf.Sin(a)*2.6f,Mathf.Cos(a)*.65f,0));}if(glowMaterial){glowMesh=new Mesh{name="Silver cutter quad"};glowMesh.vertices=new[]{new Vector3(-2.8f,0,0),new Vector3(2.8f,0,0),new Vector3(2.8f,.9f,0),new Vector3(-2.8f,.9f,0)};glowMesh.uv=new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};glowMesh.colors=new[]{new Color(.2f,1,.8f),new Color(.2f,1,.8f),new Color(.2f,1,.8f),new Color(.2f,1,.8f)};glowMesh.triangles=new[]{0,1,2,0,2,3,0,2,1,0,3,2};glowMesh.normals=new[]{Vector3.forward,Vector3.forward,Vector3.forward,Vector3.forward};gameObject.AddComponent<MeshFilter>().sharedMesh=glowMesh;var renderer=gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=glowMaterial;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}}
  void FixedUpdate(){if(!player){Destroy(gameObject);return;}float dt=Time.fixedDeltaTime;var start=transform.position;var next=start+direction*speed*dt;if(Physics.Raycast(next+Vector3.up*3,Vector3.down,out var hit,7,player.Config.castLayer,QueryTriggerInteraction.Ignore)&&Mathf.Abs(hit.point.y-next.y)<1.5f)next.y=hit.point.y+.18f;else{Destroy(gameObject);return;}
   var center=player.transform.position-Vector3.up*.65f;var step=next-start;float t=Mathf.Clamp01(Vector3.Dot(center-start,step)/Mathf.Max(.001f,step.sqrMagnitude));var delta=center-(start+step*t);var side=Vector3.Cross(Vector3.up,direction);if(Mathf.Abs(delta.y)<.5f&&Mathf.Abs(Vector3.Dot(delta,side))<2.8f&&Mathf.Abs(Vector3.Dot(delta,direction))<.8f){player.Life.TakeDamage(this);Destroy(gameObject);return;}
   transform.position=next;remaining-=dt;if(remaining<=0)Destroy(gameObject);
  }
  void OnDestroy(){if(glowMesh)Destroy(glowMesh);}
 }
}
