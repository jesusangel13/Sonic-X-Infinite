using System;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using UnityEngine;
namespace SonicXInfinite.Integracion
{
    public sealed class RadicalNativeJumpBoard : JumpPanelBase
    {
        [Serializable] public struct LaunchInfo {public float threshold,speed,elevation,outOfControl;}
        public LaunchInfo[] launches=Array.Empty<LaunchInfo>();
        public float targetDistance,targetHeight;
        CharacterBase last;float next;
        public override void OnEnter(Collider other,CharacterBase player)
        {
            if(last==player&&Time.time<next)return;last=player;next=Time.time+.12f;
            base.OnEnter(other,player);
            if(launches.Length==0)return;
            var info=launches[0];foreach(var candidate in launches)if(player.Kinematics.Speed>=candidate.threshold)info=candidate;
            float pitch=info.elevation;
            if(targetDistance>0)
            {
                float speed2=info.speed*info.speed,g=player.Kinematics.Gravity;
                float discriminant=speed2*speed2-g*(g*targetDistance*targetDistance+2*targetHeight*speed2);
                if(discriminant>=0)pitch=Mathf.Atan((speed2-Mathf.Sqrt(discriminant))/(g*targetDistance))*Mathf.Rad2Deg;
            }
            impulseOnNormal=impulseOnBoost=info.speed;outOfControl=info.outOfControl;
            Launch(player,pitch);
        }
    }
}
