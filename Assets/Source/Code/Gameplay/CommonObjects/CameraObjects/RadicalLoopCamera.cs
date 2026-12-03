using SurgeEngine.Source.Code.Core.Character.CameraSystem;
using SurgeEngine.Source.Code.Core.Character.CameraSystem.Pans;
using SurgeEngine.Source.Code.Core.Character.CameraSystem.Pans.Data;
using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;
using Unity.Profiling;
using SurgeEngine.Source.Code.Core.StateMachine.Base;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects
{
    // Extends Windmill Isle's CameraPan; the existing state machine owns the only camera.
    public sealed class RadicalLoopCamera : ObjCameraBase<RadicalLoopPan, PanData>
    {
        [Header("Existing loop references")]
        public Transform entrance;
        public Transform exit;
        public Transform cameraAnchor;
        public Transform focusOverride;
        public BoxCollider traversalZone;
        public ChangeVolumeCamera volume;
        [Header("Framing (world up, independent of Sonic's surface normal)")]
        [Min(1)] public float radius=28;
        [Min(1)] public float followDistance=65;
        public Vector3 viewDirection=Vector3.back;
        public float cameraHeight=18;
        [Min(0)] public float insideViewOffset;
        [Range(0,1)] public float verticalFollow=.12f;
        public Vector3 focusOffset=Vector3.up;
        [Min(.01f)] public float smoothing=.065f;
        [Header("Entry, exit and recovery")]
        public float approachDistance=48;
        public float exitDistance=32;
        [Min(0)] public float exitHeightAllowance;
        public bool exitIgnoresLateralShift;
        public float corridorWidth=12;
        public float lateralShift=22;
        [Range(0,1)] public float validDirectionDot=.35f;
        public LayerMask obstructionMask=1;
        [Min(.05f)] public float cameraClearance=.4f;

        public CharacterBase Player { get; private set; }
        public bool Active => Player;
        public bool Returning => !Player&&blendOutPlayer&&Time.time<blendOutUntil;
        public Vector3 Heading => entrance.forward;
        public Vector3 Lateral => Vector3.Cross(Heading,Vector3.up).normalized;
        public Vector3 Entry => entrance.position;
        public float FieldOfView => data.fov;
        public Vector3 Focus(CharacterBase p) => focusOverride?focusOverride.position+focusOffset:
            p.transform.position+p.Kinematics.Normal*focusOffset.y+new Vector3(focusOffset.x,0,focusOffset.z);
        Vector3 lastPlayerPosition;
        bool climbed;
        float reenterAfter;
        CharacterBase waitForFreshApproach;
        CharacterBase blendOutPlayer;
        float blendOutUntil;
        readonly Collider[] eyeObstacles=new Collider[16];
        public int Entries { get; private set; }
        public int Releases { get; private set; }

        public void Consider(CharacterBase p)
        {
            if(!entrance||!traversalZone||!volume)return;
            if(Player||waitForFreshApproach==p||Time.time<reenterAfter||!isActiveAndEnabled||!p.Camera||p.Camera.StateMachine==null||p.Life.IsDead)return;
            Vector3 relative=p.transform.position-Entry;
            float along=Vector3.Dot(relative,Heading), lateral=Vector3.Dot(relative,Lateral);
            var velocity=p.Kinematics.Velocity;
            if(along>1||along < -approachDistance||Mathf.Abs(relative.y)>9||Mathf.Abs(lateral)>corridorWidth)return;
            if(Vector3.Dot(velocity,Heading)<2||Vector3.Dot(velocity.normalized,Heading)<validDirectionDot)return;
            var machine=p.Camera.StateMachine;
            if(!machine.GetState<RadicalLoopPan>(out _))machine.AddState(new RadicalLoopPan(p));
            Player=p;climbed=false;lastPlayerPosition=p.transform.position;
            p.Life.OnDied+=OnDied;
            machine.OnStateAssign+=OnCameraStateChanged;
            machine.RegisterVolume(volume);Entries++;
        }
        public override void SetPan(CharacterBase ctx,CameraEaseData? easeOverride=null)
        {
            if(!ctx.Camera.StateMachine.GetState<RadicalLoopPan>(out var state))
            {state=new RadicalLoopPan(ctx);ctx.Camera.StateMachine.AddState(state);}
            state.Source=this;
            data.position=DesiredPosition(ctx);
            base.SetPan(ctx,easeOverride);
        }
        public Vector3 DesiredPosition(CharacterBase p)
        {
            Vector3 anchor=(cameraAnchor?cameraAnchor.position:Entry+Lateral*(lateralShift*.5f))+viewDirection.normalized*followDistance+Vector3.up*cameraHeight;
            return anchor+Vector3.up*((p.transform.position.y-Entry.y)*verticalFollow)
                +Vector3.ProjectOnPlane(p.Kinematics.Normal,viewDirection).normalized*insideViewOffset;
        }
        void Update()
        {
            if(!entrance||!traversalZone||!volume){Release();return;}
            if(waitForFreshApproach&&(!traversalZone.bounds.Contains(waitForFreshApproach.transform.position)||waitForFreshApproach.Life.IsDead))waitForFreshApproach=null;
            if(!Player)return;
            var position=Player.transform.position;var rel=position-Entry;
            float along=Vector3.Dot(rel,Heading), lateral=Vector3.Dot(rel,Lateral);
            climbed|=rel.y>radius*.65f;
            bool leftZone=!traversalZone||!traversalZone.bounds.Contains(position);
            bool escaped=(rel.y < -6 || Mathf.Abs(lateral-lateralShift*.5f)>lateralShift*.5f+corridorWidth+7);
            bool beyondExit=exit?Vector3.Dot(position-exit.position,Heading)>0:along>exitDistance;
            bool done=climbed&&rel.y<9+exitHeightAllowance&&beyondExit&&(exitIgnoresLateralShift||lateral>lateralShift*.55f);
            bool restarted=(position-lastPlayerPosition).sqrMagnitude>10000||Player.Camera.StateMachine.Top!=volume||!(Player.Camera.StateMachine.CurrentState is RadicalLoopPan);
            if(Player.Life.IsDead||leftZone||escaped||done||restarted){var actor=Player;Release();if(restarted){reenterAfter=Time.time+.5f;waitForFreshApproach=actor;}return;}
            lastPlayerPosition=position;
        }
        void OnDied(CharacterBase p){Release();}
        void OnCameraStateChanged(FState state)
        {
            if(!Player||state is RadicalLoopPan)return;
            var actor=Player;Release();waitForFreshApproach=actor;reenterAfter=Time.time+.5f;
        }
        public Vector3 ClearEye(Vector3 focus,Vector3 eye)
        {
            Vector3 ray=eye-focus;float length=ray.magnitude;
            if(length>1&&Physics.SphereCast(focus,cameraClearance,ray/length,out var hit,length,obstructionMask,QueryTriggerInteraction.Ignore))
                eye=focus+ray.normalized*Mathf.Max(.5f,hit.distance-cameraClearance);
            // Large, thin mesh ribs can overlap the eye even when a one-sided sweep misses them.
            for(int attempt=0;attempt<8;attempt++)
            {
                int count=Physics.OverlapSphereNonAlloc(eye,cameraClearance,eyeObstacles,obstructionMask,QueryTriggerInteraction.Ignore);
                for(int i=0;i<count;i++)
                {
                    var obstacle=eyeObstacles[i];
                    bool supportsClosest=obstacle is BoxCollider||obstacle is SphereCollider||obstacle is CapsuleCollider||(obstacle is MeshCollider mesh&&mesh.convex);
                    if(!supportsClosest){eye=Vector3.MoveTowards(eye,focus,cameraClearance+.1f);continue;}
                    var closest=obstacle.ClosestPoint(eye);var delta=eye-closest;
                    if(delta.sqrMagnitude>.00001f)eye+=delta.normalized*Mathf.Max(.05f,cameraClearance-delta.magnitude+.05f);
                    else eye=Vector3.MoveTowards(eye,focus,cameraClearance+.1f);
                }
                bool blocked=Physics.Linecast(eye,focus,out var obstruction,obstructionMask,QueryTriggerInteraction.Ignore)&&Vector3.Distance(obstruction.point,focus)>2;
                if(blocked)eye=Vector3.MoveTowards(eye,focus,Mathf.Max(.5f,Vector3.Distance(eye,obstruction.point)+cameraClearance));
                if(count==0&&!blocked)break;
            }
            return eye;
        }
        void LateUpdate()
        {
            // Collision filter on the native blended result, including entry/exit arcs.
            // It never drives the player or introduces a second Camera component.
            var actor=Player?Player:(Returning?blendOutPlayer:null);
            if(!actor||!actor.Camera||!actor.Camera.GetCamera()||actor.Life.IsDead)return;
            if(Player&&actor.Camera.StateMachine.Top!=volume)return;
            if(!Player&&actor.Camera.StateMachine.Top!=null)return;
            var tr=actor.Camera.GetCameraTransform();var focus=Focus(actor);
            var safe=ClearEye(focus,tr.position);
            if((safe-tr.position).sqrMagnitude<.0001f)return;
            tr.position=safe;tr.rotation=Quaternion.LookRotation(focus-safe,Vector3.up);
        }
        public void Release()
        {
            var p=Player;if(!p)return;
            Player=null;if(p.Life)p.Life.OnDied-=OnDied;
            if(!p.Camera)return;
            var machine=p.Camera.StateMachine;if(machine==null)return;
            machine.OnStateAssign-=OnCameraStateChanged;
            if(!p.Camera.GetCamera()||!machine.Transform)return;
            bool owning=machine.Top==volume;
            machine.UnregisterVolume(volume);
            if(owning&&machine.Top==null)
            {
                blendOutPlayer=p;blendOutUntil=Time.time+volume.EaseTimeLeave+.15f;
                var forward=Vector3.ProjectOnPlane(p.Kinematics.Velocity,Vector3.up);
                if(forward.sqrMagnitude<4)forward=Heading;
                machine.SetDirection(forward.normalized,true);
            }
            Releases++;
        }
        void OnDisable(){Release();waitForFreshApproach=null;reenterAfter=0;blendOutPlayer=null;blendOutUntil=0;}
        public override void RemovePan(CharacterBase ctx){Release();}
    }

    public sealed class RadicalLoopPan : CameraPan
    {
        static readonly ProfilerMarker Profile=new ProfilerMarker("RadicalHigh.LoopCamera.Pan");
        public RadicalLoopCamera Source;
        Quaternion previousRotation;
        Vector3 previousPosition;
        public RadicalLoopPan(CharacterBase owner):base(owner){}
        public override void OnExit()
        {
            if(_stateMachine.Transform)_stateMachine.SetDirection(_stateMachine.Transform.forward);
        }
        public override void OnEnter()
        {
            base.OnEnter();previousPosition=Source.DesiredPosition(Character);
            previousRotation=Quaternion.LookRotation(Source.Focus(Character)-previousPosition,Vector3.up);
        }
        public override void OnTick(float dt)
        {
            using var sample=Profile.Auto();
            // Reuse the native pan's data, FOV and transition path, adding only scoped framing.
            base.OnTick(dt);if(!Source)return;
            float t=1-Mathf.Exp(-dt/Source.smoothing);
            Vector3 desired=Source.DesiredPosition(Character),focus=Source.Focus(Character);
            // A sphere sweep keeps the eye outside solid geometry; triggers and the actor are excluded.
            desired=Source.ClearEye(focus,desired);
            previousPosition=Source.ClearEye(focus,Vector3.Lerp(previousPosition,desired,t));
            StatePosition=previousPosition;
            var direction=focus-StatePosition;
            if(direction.sqrMagnitude>.01f)previousRotation=Quaternion.Slerp(previousRotation,Quaternion.LookRotation(direction,Vector3.up),t);
            // Rebuild with world up after smoothing so a changing pitch cannot accumulate roll.
            StateRotation=Quaternion.LookRotation(previousRotation*Vector3.forward,Vector3.up);
        }
    }
}
