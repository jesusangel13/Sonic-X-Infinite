using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.CameraSystem;
using SurgeEngine.Source.Code.Core.Character.CameraSystem.Pans;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    // Scoped adapter for native path cameras. It drives Surge's existing camera state,
    // never creates a Camera and never moves Sonic or changes his movement mode.
    public sealed class RadicalNativePathCamera : ObjCameraBase
    {
        public Vector3[] points=System.Array.Empty<Vector3>();
        public string nativePath;
        public float distance=10,fieldOfView=45,pathOffset,elevation=10,azimuth,height=.5f;
        public float smoothing=.12f;
        public bool reverse;
        public override void SetPan(CharacterBase ctx,CameraEaseData? easeOverride=null)
        {
            var machine=ctx.Camera.StateMachine;
            if(!machine.GetState<RadicalNativePathPan>(out var state)){state=new RadicalNativePathPan(ctx);machine.AddState(state);}
            state.Source=this;machine.EaseData=easeOverride??new CameraEaseData(.4f,.4f);
            machine.IsExiting=false;machine.Blending.Reset();machine.SetState<RadicalNativePathPan>(true);
        }
        public override void RemovePan(CharacterBase ctx)=>ctx.Camera.StateMachine.SetState<NewModernState>();
        public void Frame(CharacterBase player,out Vector3 eye,out Vector3 focus)
        {
            focus=player.transform.position+Vector3.up*height;
            Vector3 heading=player.transform.forward;float nearest=float.PositiveInfinity;int segment=0;float fraction=0;
            for(int i=0;i<points.Length-1;i++)
            {
                var line=points[i+1]-points[i];float t=line.sqrMagnitude>.0001f?Mathf.Clamp01(Vector3.Dot(player.transform.position-points[i],line)/line.sqrMagnitude):0;
                float d=(player.transform.position-(points[i]+line*t)).sqrMagnitude;
                if(d<nearest){nearest=d;segment=i;fraction=t;}
            }
            if(points.Length>1)
            {
                int next=Mathf.Min(segment+1,points.Length-2);
                heading=Vector3.Slerp((points[segment+1]-points[segment]).normalized,(points[next+1]-points[next]).normalized,fraction);
                // Offset affects the direction along the actual path, rather than moving the player.
                if(Mathf.Abs(pathOffset)>.01f)
                {
                    int ahead=Mathf.Clamp(segment+(pathOffset>0?1:-1),0,points.Length-2);
                    heading=Vector3.Slerp(heading,(points[ahead+1]-points[ahead]).normalized,Mathf.Clamp01(Mathf.Abs(pathOffset)/Mathf.Max(1,Vector3.Distance(points[segment],points[segment+1]))));
                }
            }
            heading=Vector3.ProjectOnPlane(heading,Vector3.up);
            if(heading.sqrMagnitude<.001f)heading=Vector3.ProjectOnPlane(player.transform.forward,Vector3.up);
            if(heading.sqrMagnitude<.001f)heading=Vector3.forward;
            heading=Quaternion.AngleAxis(-azimuth,Vector3.up)*heading.normalized*(reverse?-1:1);
            float pitch=Mathf.Clamp(elevation,-70,80)*Mathf.Deg2Rad;
            eye=focus-heading*(Mathf.Cos(pitch)*distance)+Vector3.up*(Mathf.Sin(pitch)*distance);
            Vector3 delta=eye-focus;
            if(Physics.SphereCast(focus,.3f,delta.normalized,out var hit,delta.magnitude,1,QueryTriggerInteraction.Ignore)&&hit.distance>1.5f)eye=focus+delta.normalized*Mathf.Max(1.5f,hit.distance-.3f);
        }
    }
    public sealed class RadicalNativePathPan : CameraState
    {
        public RadicalNativePathCamera Source;
        public RadicalNativePathPan(CharacterBase owner):base(owner){}
        public override void OnEnter(){base.OnEnter();Source.Frame(Character,out var eye,out var focus);StatePosition=eye;StateRotation=Quaternion.LookRotation(focus-eye,Vector3.up);StateFOV=Source.fieldOfView;}
        public override void OnTick(float dt)
        {
            base.OnTick(dt);if(!Source)return;
            Source.Frame(Character,out var eye,out var focus);float t=1-Mathf.Exp(-dt/Mathf.Max(.02f,Source.smoothing));
            StatePosition=Vector3.Lerp(StatePosition,eye,t);var look=focus-StatePosition;
            if(look.sqrMagnitude>.001f)StateRotation=Quaternion.Slerp(StateRotation,Quaternion.LookRotation(look,Vector3.up),t);
            StateFOV=Source.fieldOfView;
        }
        public override void OnExit(){base.OnExit();if(_stateMachine.Transform)_stateMachine.SetDirection(_stateMachine.Transform.forward);}
    }
}
