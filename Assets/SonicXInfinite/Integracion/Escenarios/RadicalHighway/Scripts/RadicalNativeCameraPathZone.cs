using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    public sealed class RadicalNativeCameraPathZone : MonoBehaviour
    {
        public ChangeVolumeCamera volume;
        public Vector3[] points=System.Array.Empty<Vector3>();
        public float width=10,height=20,placementRadius=100;
        CharacterBase player;
        bool registered;
        float nextFind;
        void LateUpdate()
        {
            if(!player)
            {
                Clear();
                if(Time.unscaledTime<nextFind)return;
                nextFind=Time.unscaledTime+1;
                player=FindAnyObjectByType<CharacterBase>();
            }
            if(!player||!player.Camera||!volume)return;
            if(Vector3.Distance(player.transform.position,transform.position)>placementRadius){Clear();return;}
            bool inside=false;
            if(!player.Life.IsDead)
            {
                var p=player.transform.position;
                for(int i=0;i<points.Length-1;i++)
                {
                    var a=points[i];var delta=points[i+1]-a;
                    var horizontal=new Vector3(delta.x,0,delta.z);
                    float t=horizontal.sqrMagnitude>.001f?Mathf.Clamp01(Vector3.Dot(new Vector3(p.x-a.x,0,p.z-a.z),horizontal)/horizontal.sqrMagnitude):0;
                    var difference=p-(a+delta*t);
                    if(new Vector2(difference.x,difference.z).sqrMagnitude<=width*width*.25f&&Mathf.Abs(difference.y)<=height*.5f){inside=true;break;}
                }
            }
            if(inside&&!registered){player.Camera.StateMachine.RegisterVolume(volume);registered=true;}
            else if(!inside&&registered)Clear();
        }
        void Clear(){if(registered&&player&&player.Camera&&player.Camera.StateMachine!=null)player.Camera.StateMachine.UnregisterVolume(volume);registered=false;}
        void OnDisable()=>Clear();
    }
}
