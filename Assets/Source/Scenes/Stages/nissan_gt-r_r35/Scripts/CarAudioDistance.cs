using UnityEngine;

public class CarAudioDistance : MonoBehaviour
{
    public Transform player;          // Sonic
    public AudioSource audioSource;   // Audio del carro

    [Header("Distancias")]
    public float maxDistance = 50f;

    [Header("Volumen")]
    public float maxVolume = 1f;
    public float minVolume = 0f;

    void Update()
    {
        if (player == null || audioSource == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        float t = Mathf.Clamp01(distance / maxDistance);

        audioSource.volume = Mathf.Lerp(maxVolume, minVolume, t);
    }
}