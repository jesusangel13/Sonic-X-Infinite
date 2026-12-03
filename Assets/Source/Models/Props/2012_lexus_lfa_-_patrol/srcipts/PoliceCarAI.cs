using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;

[RequireComponent(typeof(Rigidbody))]
public class PoliceCarAI : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform sonic;

    [Header("Movimiento")]
    public float speed = 20f;
    public float turnSpeed = 5f;
    public float stopDistance = 2f;

    [Header("Sonidos")]
    public AudioSource motorSource;
    public AudioSource sirenSource;

    [Header("Audio")]
    public float sirenMaxDistance = 80f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // Evita que se vuelque
        rb.constraints =
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {
        CharacterBase player = FindFirstObjectByType<CharacterBase>();

        if (player != null)
        {
            sonic = player.transform;
            Debug.Log("Sonic encontrado.");
        }

        if (motorSource != null)
        {
            motorSource.loop = true;

            if (!motorSource.isPlaying)
                motorSource.Play();
        }

        if (sirenSource != null)
        {
            sirenSource.loop = true;
            sirenSource.spatialBlend = 1f;
            sirenSource.rolloffMode = AudioRolloffMode.Logarithmic;
            sirenSource.minDistance = 10f;
            sirenSource.maxDistance = sirenMaxDistance;

            if (!sirenSource.isPlaying)
                sirenSource.Play();
        }
    }

    void FixedUpdate()
    {
        if (sonic == null)
            return;

        Vector3 target = sonic.position;
        target.y = transform.position.y;

        Vector3 dir = (target - transform.position);

        if (dir.sqrMagnitude < 0.01f)
            return;

        dir.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(dir);

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                turnSpeed * Time.fixedDeltaTime
            )
        );

        float distance = Vector3.Distance(transform.position, target);

        if (distance > stopDistance)
        {
            rb.MovePosition(
                rb.position +
                transform.forward * speed * Time.fixedDeltaTime
            );
        }

        if (motorSource != null)
        {
            motorSource.pitch = Mathf.Lerp(0.9f, 1.4f, speed / 40f);
        }

        if (sirenSource != null)
        {
            float volume = Mathf.Clamp01(1f - (distance / sirenMaxDistance));
            sirenSource.volume = volume;
        }
    }
}