using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    [RequireComponent(typeof(Camera))]public sealed class WyvernArenaCamera : MonoBehaviour
    {
        public WyvernBattleManager battle;public float distance=10,height=3.5f,smoothing=8,normalFOV=62,boostFOV=74,chaseDistance=15,attackDistance=8,parryDistance=9,qteDistance=11;public bool Cyloop;
        public string Mode {get;private set;}="Vuelo";
        Camera cam;float yaw,pitch=12,pulse;Vector3 positionVelocity,lastPlayer;bool tracking;
        void Awake(){cam=GetComponent<Camera>();}
        public void Pulse(float duration){pulse=duration;}
        void LateUpdate(){if(!battle||!battle.player)return;float dt=Time.unscaledDeltaTime;var p=battle.player.transform.position;if(tracking)transform.position+=p-lastPlayer;lastPlayer=p;tracking=true;Vector3 focus=p+Vector3.up*.8f;Vector3 forward;
            if(battle.player.LockOn){forward=(battle.boss.TargetPoint-p).normalized;focus+=forward*Mathf.Min(5,Vector3.Distance(battle.boss.TargetPoint,p)*.12f);}
            else{yaw+=battle.input.Look.x;pitch=Mathf.Clamp(pitch-battle.input.Look.y,-65,65);forward=Quaternion.Euler(pitch,yaw,0)*Vector3.forward;}
            bool qte=battle.State==ArenaState.QTE;bool counter=battle.combat.CounterActive;bool attack=battle.combat.Busy;Mode=qte?"QTE":counter?"Parry":Cyloop?"Cyloop":attack?"Ataque":battle.player.Boosting?"Persecución":"Vuelo";
            float d=qte?qteDistance:counter?parryDistance:Cyloop?18:attack?attackDistance:battle.player.Boosting?chaseDistance:distance;if(pulse>0){pulse-=dt;d*=.9f;}var wanted=p-forward*d+Vector3.up*height;wanted.y=Mathf.Max(3,wanted.y);
            var head=battle.boss.TargetPoint;var outside=p-head;float clearance=battle.boss.cameraClearanceRadius;if(outside.magnitude<clearance*2){var radial=outside.sqrMagnitude>.01f?outside.normalized:-battle.player.transform.forward;wanted=head+radial*Mathf.Max(clearance+1,outside.magnitude+d)+Vector3.up*.7f;}
            // Keep near geometry between player and desired camera from swallowing the view.
            if(Physics.SphereCast(focus,.35f,(wanted-focus).normalized,out var obstacle,Vector3.Distance(focus,wanted),Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))wanted=obstacle.point+obstacle.normal*.5f;
            transform.position=Vector3.SmoothDamp(transform.position,wanted,ref positionVelocity,1/Mathf.Max(1,smoothing),float.PositiveInfinity,dt);
            var delta=transform.position-head;if(delta.magnitude<clearance)transform.position=head+(delta.sqrMagnitude>.01f?delta.normalized:Vector3.back)*clearance;
            var look=focus-transform.position;if(look.sqrMagnitude>.01f){var aimed=Quaternion.LookRotation(look,Vector3.up);transform.rotation=attack||counter||qte||Cyloop?aimed:Quaternion.Slerp(transform.rotation,aimed,1-Mathf.Exp(-smoothing*dt));}
            cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,qte||counter?58:attack?60:battle.player.Boosting?boostFOV:normalFOV,1-Mathf.Exp(-4*dt));
        }
        public void Snap(){positionVelocity=Vector3.zero;var p=battle.player.Position;lastPlayer=p;tracking=true;transform.position=p+new Vector3(0,4,-10);transform.LookAt(p+Vector3.forward*8);}
    }
}
