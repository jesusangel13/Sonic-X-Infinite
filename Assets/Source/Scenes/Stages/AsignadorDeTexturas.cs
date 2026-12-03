using UnityEngine;

namespace SurgeEngine
{
    public class AsignadorDeTexturas : MonoBehaviour
    {
        [Header("1. Arrastra aquí TODOS los materiales grises")]
        public Material[] misMateriales;

        [Header("2. Arrastra aquí TODAS las imágenes PNG")]
        public Texture2D[] misImagenes;

        [ContextMenu("¡Pintar Mapa Automáticamente!")]
        public void PintarMapa()
        {
            if (misMateriales == null || misImagenes == null)
            {
                Debug.LogError("Por favor, asegúrate de haber arrastrado los materiales y las imágenes.");
                return;
            }

            int cantidad = Mathf.Min(misMateriales.Length, misImagenes.Length);
            
            for (int i = 0; i < cantidad; i++)
            {
                if (misMateriales[i] != null && misImagenes[i] != null)
                {
                    // Asigna la textura tanto para el pipeline clásico, URP y el HDRP de Unity 6
                    misMateriales[i].SetTexture("_BaseMap", misImagenes[i]);
                    misMateriales[i].SetTexture("_MainTex", misImagenes[i]);
                    
                    // Nueva línea obligatoria para materiales en HDRP de alta definición
                    misMateriales[i].SetTexture("_BaseColorMap", misImagenes[i]);
                }
            }
            Debug.Log("¡Proceso terminado con éxito! Todo el mapa se ha pintado automáticamente.");
        }
    }
}