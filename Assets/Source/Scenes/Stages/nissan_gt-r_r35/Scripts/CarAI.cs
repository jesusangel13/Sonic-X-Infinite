    using UnityEngine;

public class CarAI : MonoBehaviour
{
    [Header("Movimiento")]
    public Transform[] waypoints;
    public float speed = 12f;
    public float turnSpeed = 4f;

    private int currentWaypoint = 0;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip arranque;
    public AudioClip aceleracion;

    [Header("Ruedas")]
    public Transform WheelFL_tyres;
    public Transform WheelFR_tyres;
    public Transform WheelBL_tyres;
    public Transform WheelBR_tyres;

    public float wheelRotationSpeed = 900f;

    void Start()
    {
        if (audioSource != null && arranque != null)
        {
            audioSource.clip = arranque;
            audioSource.loop = false;
            audioSource.Play();

            Invoke(nameof(ComenzarMotor), arranque.length);
        }
    }

    void ComenzarMotor()
    {
        if (audioSource != null && aceleracion != null)
        {
            audioSource.clip = aceleracion;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        if (waypoints.Length == 0)
            return;

        Transform target = waypoints[currentWaypoint];

        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        transform.position += transform.forward * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 2f)
        {
            currentWaypoint++;

            if (currentWaypoint >= waypoints.Length)
                currentWaypoint = 0;
        }

        // Cambiar el tono del motor
        if (audioSource != null && audioSource.clip == aceleracion)
        {
            audioSource.pitch = Mathf.Lerp(0.8f, 1.5f, speed / 40f);
        }

        // Girar las ruedas
        float rotation = wheelRotationSpeed * Time.deltaTime;

        if (WheelFL_tyres != null)
            WheelFL_tyres.Rotate(Vector3.right, rotation, Space.Self);

        if (WheelFR_tyres != null)
            WheelFR_tyres.Rotate(Vector3.right, rotation, Space.Self);

        if (WheelBL_tyres != null)
            WheelBL_tyres.Rotate(Vector3.right, rotation, Space.Self);

        if (WheelBR_tyres != null)
            WheelBR_tyres.Rotate(Vector3.right, rotation, Space.Self);
    }
}