using UnityEngine;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    public sealed class RadicalHighHelicopterMotion : MonoBehaviour
    {
        [SerializeField] private Transform mainRotor;
        [SerializeField] private Transform tailRotor;
        [SerializeField] private float patrolRadius = 4;
        [SerializeField] private float patrolSpeed = 0.25f;
        private Vector3 origin;
        private Rigidbody body;
        public void Configure(Transform main, Transform tail, float radius)
        { mainRotor = main; tailRotor = tail; patrolRadius = radius; }
        private void Awake() { origin = transform.position; body = GetComponent<Rigidbody>(); }
        private Vector3 FlightPosition(float time) => origin + new Vector3(
            Mathf.Sin(time * patrolSpeed) * patrolRadius,
            Mathf.Sin(time * 0.8f) * 0.4f,
            (Mathf.Cos(time * patrolSpeed) - 1) * patrolRadius * 0.5f);
        private void Update()
        {
            if (mainRotor) mainRotor.Rotate(Vector3.up, 1800 * Time.deltaTime, Space.Self);
            if (tailRotor) tailRotor.Rotate(Vector3.right, 2200 * Time.deltaTime, Space.Self);
            if (!body) transform.position = FlightPosition(Time.time);
        }
        private void FixedUpdate() { if (body) body.MovePosition(FlightPosition(Time.fixedTime)); }
    }
}
