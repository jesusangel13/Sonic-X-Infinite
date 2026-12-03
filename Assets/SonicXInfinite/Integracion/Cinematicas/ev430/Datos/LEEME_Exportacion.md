# Exportación FBX de ev430 con texturas

FBX: D:\Shadow_Blender_Study\04_FBX\Silver\Cinematica_ev430\Exportacion_Final_Texturas\ev430_Escena_Animada_Texturizada.fbx
Tamaño: 147881436 bytes.
Texturas: 158 archivos PNG en Texturas, también incrustados en el FBX. Se convirtieron 276 referencias de imagen a 158 archivos únicos, incluidos personajes, edificios, carretera, cielo, lava y mapas normales disponibles.

Secuencia: 480 fotogramas a 30 FPS, aproximadamente 16 segundos. Se utiliza la última escena corregida: D:\Shadow_Blender_Study\03_Blender\Silver_Boss_Battle\Cinematica_Original_ev430\ev430_Entradas_Coches_Camara_Ajustada_ESTUDIO.blend

## Comprobación real

El FBX se reimportó en una escena vacía: 1455 mallas, 10 esqueletos y 9 cámaras, incluida la cámara general que ya existía. Texturas utilizadas sin archivo disponible: 0.

Se compararon aproximadamente 100 vértices por muestra de Sonic, Silver y el taxi en los fotogramas 1, 81, 236, 436 y 466. Diferencia máxima medida: 0.051448 mm. Es una medición de esas muestras, no una garantía sobre todos los vértices y fotogramas.

Los siete coches se hornearon como mallas rígidas con animación de objeto en sus intervalos visibles y bordes. Se conservan sus trayectorias y giros; no requieren el enlace de huesos que causaba desplazamientos al reimportar. La desviación máxima del horneado respecto a las geometrías fuente fue inferior a 0,008 mm. Sonic y Silver conservan los esqueletos y pesos.

## Límites del formato

- Los materiales son versiones Principled portables con sus imágenes, no los shaders originales de Hedgehog Engine ni todos los nodos de Blender.
- El compositor, la lava animada por shader, el pulso celeste y otros efectos especiales necesitan reconstrucción en el destino.
- Los cambios automáticos de cámara y la visibilidad por plano no se trasladan como el montaje completo. Sus datos están en Datos_Cinematica_y_Validacion.json.
- La máscara animada que deja visible solo el brazo de Silver no está incorporada como cambio de topología del FBX. La malla de Silver se conserva completa.
- FBX no incluye el audio. Los efectos originales siguen en D:\Shadow_Blender_Study\02_Recursos_Trabajo_Autorizados\Generations_Estudio\Cinematica_Silver_Intro\Audio_Evento\5532_ev430_Efectos.wav.

Reimportación en Blender: se detectó un desfase de inicio de un fotograma (rango de claves que comienza en 2); las comparaciones se alinearon con ese desfase. En otra aplicación hay que mantener 30 FPS y comprobar el inicio del clip.

Reimportacion_FBX_Resultados.json contiene las mediciones. El archivo Blender original no se sobrescribió. Steam y Unity no se modificaron. No se creó ZIP ni respaldo masivo.
