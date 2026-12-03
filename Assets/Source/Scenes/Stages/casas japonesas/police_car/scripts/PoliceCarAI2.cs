using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;

public class PoliceCarAI2 : MonoBehaviour
{
    [Header("========== SONIC ==========")]
    [Tooltip("Sonic. Si lo dejas vacío, el script lo buscará automáticamente.")]
    public Transform sonic;


    [Header("========== MOVIMIENTO ==========")]
    public float speed = 12f;

    public float rotationSpeed = 5f;

    public float stoppingDistance = 5f;


    [Header("========== RUEDAS ==========")]
    [Tooltip("Rueda delantera izquierda")]
    public Transform wheelFL;

    [Tooltip("Rueda delantera derecha")]
    public Transform wheelFR;

    [Tooltip("Rueda trasera izquierda")]
    public Transform wheelBL;

    [Tooltip("Rueda trasera derecha")]
    public Transform wheelBR;

    [Tooltip("Velocidad de giro visual de las ruedas")]
    public float wheelSpeed = 100f;


    [Header("========== EJE DE LAS RUEDAS ==========")]
    [Tooltip("Eje sobre el que giran las ruedas.")]
    public Vector3 wheelRotationAxis = Vector3.right;


    [Header("========== LUCES DE POLICÍA ==========")]
    [Tooltip("Objetos completos de las luces rojas.")]
    public GameObject[] redLights;

    [Tooltip("Objetos completos de las luces azules.")]
    public GameObject[] blueLights;

    [Tooltip("Velocidad del parpadeo.")]
    public float flashSpeed = 8f;


    [Header("========== SIRENA ==========")]
    [Tooltip("AudioSource que reproduce la sirena.")]
    public AudioSource siren;


    [Header("========== VOCES DE POLICÍAS ==========")]
    [Tooltip("AudioSource utilizado para las voces.")]
    public AudioSource policeRadio;

    [Tooltip("Aquí puedes colocar tus MP3 de policías.")]
    public AudioClip[] policeVoices;

    [Tooltip("Tiempo mínimo entre conversaciones.")]
    public float voiceMinDelay = 8f;

    [Tooltip("Tiempo máximo entre conversaciones.")]
    public float voiceMaxDelay = 20f;


    [Header("========== AUDIO 3D ==========")]
    public float audioMinDistance = 5f;

    public float audioMaxDistance = 100f;


    private float nextVoiceTime;


    // ============================================================
    // INICIO
    // ============================================================

    private void Start()
    {
        BuscarSonic();

        ConfigurarSirena();

        ConfigurarRadio();

        nextVoiceTime =
            Time.time +
            Random.Range(
                voiceMinDelay,
                voiceMaxDelay
            );
    }


    // ============================================================
    // UPDATE
    // ============================================================

    private void Update()
    {
        // Si todavía no encontramos a Sonic,
        // intentamos buscarlo nuevamente.
        if (sonic == null)
        {
            BuscarSonic();

            return;
        }


        // Perseguir a Sonic.
        PerseguirSonic();


        // Girar las ruedas.
        GirarRuedas();


        // Encender y apagar las luces.
        ControlarLuces();


        // Controlar las voces de los policías.
        ControlarRadio();
    }


    // ============================================================
    // BUSCAR SONIC
    // ============================================================

    private void BuscarSonic()
    {
        CharacterBase sonicCharacter =
            FindFirstObjectByType<CharacterBase>();


        if (sonicCharacter != null)
        {
            sonic =
                sonicCharacter.transform;

            Debug.Log(
                "[PoliceCarAI2] Sonic encontrado: "
                + sonic.name
            );
        }
    }


    // ============================================================
    // PERSEGUIR A SONIC
    // ============================================================

    private void PerseguirSonic()
    {
        if (sonic == null)
        {
            return;
        }


        Vector3 direccion =
            sonic.position -
            transform.position;


        // El coche solamente gira en el suelo.
        direccion.y = 0f;


        float distancia =
            direccion.magnitude;


        // Si ya está suficientemente cerca,
        // no avanza más.
        if (distancia <= stoppingDistance)
        {
            return;
        }


        if (direccion.sqrMagnitude <= 0.01f)
        {
            return;
        }


        direccion.Normalize();


        // Mirar hacia Sonic.
        Quaternion rotacionObjetivo =
            Quaternion.LookRotation(
                direccion,
                Vector3.up
            );


        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                rotacionObjetivo,
                rotationSpeed *
                Time.deltaTime
            );


        // Avanzar hacia adelante.
        transform.position +=
            transform.forward *
            speed *
            Time.deltaTime;
    }


    // ============================================================
    // GIRAR LAS 4 RUEDAS
    // ============================================================

    private void GirarRuedas()
    {
        float giro =
            speed *
            wheelSpeed *
            Time.deltaTime;


        if (wheelFL != null)
        {
            wheelFL.Rotate(
                wheelRotationAxis,
                giro,
                Space.Self
            );
        }


        if (wheelFR != null)
        {
            wheelFR.Rotate(
                wheelRotationAxis,
                giro,
                Space.Self
            );
        }


        if (wheelBL != null)
        {
            wheelBL.Rotate(
                wheelRotationAxis,
                giro,
                Space.Self
            );
        }


        if (wheelBR != null)
        {
            wheelBR.Rotate(
                wheelRotationAxis,
                giro,
                Space.Self
            );
        }
    }


    // ============================================================
    // CONFIGURAR SIRENA
    // ============================================================

    private void ConfigurarSirena()
    {
        if (siren == null)
        {
            return;
        }


        siren.loop = true;


        // Sonido 3D.
        siren.spatialBlend = 1f;


        siren.rolloffMode =
            AudioRolloffMode.Logarithmic;


        siren.minDistance =
            audioMinDistance;


        siren.maxDistance =
            audioMaxDistance;


        // Si tiene un MP3 asignado,
        // comienza automáticamente.
        if (siren.clip != null)
        {
            siren.Play();
        }
    }


    // ============================================================
    // LUCES ROJAS Y AZULES
    // ============================================================

    private void ControlarLuces()
    {
        // Alterna entre rojo y azul.
        bool rojoEncendido =
            Mathf.Sin(
                Time.time *
                flashSpeed
            ) > 0f;


        bool azulEncendido =
            !rojoEncendido;


        // -------------------------
        // ROJAS
        // -------------------------

        if (redLights != null)
        {
            for (
                int i = 0;
                i < redLights.Length;
                i++
            )
            {
                if (redLights[i] != null)
                {
                    redLights[i].SetActive(
                        rojoEncendido
                    );
                }
            }
        }


        // -------------------------
        // AZULES
        // -------------------------

        if (blueLights != null)
        {
            for (
                int i = 0;
                i < blueLights.Length;
                i++
            )
            {
                if (blueLights[i] != null)
                {
                    blueLights[i].SetActive(
                        azulEncendido
                    );
                }
            }
        }
    }


    // ============================================================
    // CONFIGURAR RADIO
    // ============================================================

    private void ConfigurarRadio()
    {
        if (policeRadio == null)
        {
            return;
        }


        policeRadio.spatialBlend = 1f;


        policeRadio.rolloffMode =
            AudioRolloffMode.Logarithmic;


        policeRadio.minDistance =
            audioMinDistance;


        policeRadio.maxDistance =
            audioMaxDistance;
    }


    // ============================================================
    // VOCES DE LOS POLICÍAS
    // ============================================================

    private void ControlarRadio()
    {
        if (policeRadio == null)
        {
            return;
        }


        if (policeVoices == null)
        {
            return;
        }


        if (policeVoices.Length == 0)
        {
            return;
        }


        // Esperar hasta el siguiente diálogo.
        if (Time.time < nextVoiceTime)
        {
            return;
        }


        // No empezar otra voz mientras una está sonando.
        if (policeRadio.isPlaying)
        {
            return;
        }


        // Elegir una voz aleatoria.
        int indice =
            Random.Range(
                0,
                policeVoices.Length
            );


        policeRadio.clip =
            policeVoices[indice];


        policeRadio.Play();


        // Programar la siguiente conversación.
        nextVoiceTime =
            Time.time +
            Random.Range(
                voiceMinDelay,
                voiceMaxDelay
            );
    }
}