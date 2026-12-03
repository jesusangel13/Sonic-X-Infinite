using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    public sealed class RadicalHighBlimp:MonoBehaviour
    {
        [SerializeField] public float radius=80,speed=.025f;
        private Vector3 origin;
        private void Awake()=>origin=transform.position;
        private void Update()
        {
            float angle=Time.time*speed;transform.position=origin+new Vector3(Mathf.Sin(angle)*radius,Mathf.Sin(angle*.7f)*2,(Mathf.Cos(angle)-1)*radius);
            transform.rotation=Quaternion.LookRotation(new Vector3(Mathf.Cos(angle),0,-Mathf.Sin(angle)));
        }
    }
}
