# Inicio en el cable del puente y trampolines — 24/11/2026

## Escena y alcance

Escena guardada: `Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity`, proyecto `D:/SurgeEngine-main/SurgeEngine-main`, Unity 6000.4.8f1, HDRP. Se conserva Sonic moderno, su controlador, estados, HUD y recursos originales de Surge. No se sustituyó la escena del menú `Assets/Source/Scenes/Stages/radicalHigh.unity` por esta integración.

Se revisó la captura del puente y el video local `20261124-2100-32.6276505.mp4` completo mediante una hoja de muestras de sus 4,77 segundos. La referencia muestra el descenso por el cable rojo, el impulso hacia el centro y el trampolín ancho posterior. No se importó Shadow como personaje jugable.

## Integrado

- Inicio sobre el cable existente, usando los 19 puntos originales de GEDIT Path UID 120, convertidos a coordenadas Unity. No se duplicó la malla visual del cable.
- `RadicalBridgeRailStart` entra una sola vez en el estado original `FStateGrind`. La velocidad inicial procede de `BoostConfig.StartSpeed` de Sonic: 50 en esta configuración. El descenso utiliza las físicas, controles y salida de riel de Surge, sin teletransportar al jugador durante el recorrido.
- El radio de apoyo del riel se ajustó a 0,4 para esta pose y geometría. El intento con 1,2 separaba visualmente a Sonic y omitía el muelle del extremo; se descartó. La cámara inicial definitiva utiliza distancia 7, FOV 55, azimut −70, elevación 35 y suavizado 0,045, a través del sistema de cámara existente. Se libera al abandonar el riel. Las capturas finales muestran a Sonic sobre el cable.
- El muelle original del extremo, en (10,347; 43,154; 77,630), impulsa al jugador hacia la carretera. El trampolín ancho posterior conserva su modelo, sonido, efectos y estado de lanzamiento de Surge; su pequeña zona de aproximación evita alcanzar primero el labio sólido.
- Los 81 muelles nativos están activos: 75 individuales y seis anchos. Esto incluye diez que antes permanecían pendientes de eventos de activación.
- Se integraron nueve tableros adicionales: seis JumpBoard y tres JumpBoardW6. Reutilizan el prefab y el estado JumpPanel de Surge, con parámetros recuperados de los objetos nativos. Los seis regulares calculan la elevación balística con su velocidad, distancia, altura y gravedad real del personaje; los tres especiales conservan sus alternativas de impulso. Son adaptaciones de gameplay para Unity, no ejecución del código original de Hedgehog Engine.
- Se corrigió la referencia obligatoria al collider de los tableros y se protege el mismo contacto frente a repetición por varios colliders del jugador.

## Pruebas ejecutadas

1. Prueba aislada en Play Mode de los **90 puntos de impulso**: 90 activos, 90 contactos, 90 entradas en el estado de lanzamiento y 90 velocidades finitas. Distribución: 75 individuales, seis anchos y nueve tableros. Registro de errores: cero bytes. Esta prueba coloca al jugador en cada trigger y desactiva el renderizado; comprueba contacto e impulso, no todos los aterrizajes ni la travesía completa.
2. Pruebas de descenso con el controlador real y entradas de teclado. La repetición final duró 14 segundos: inicio confirmado en grind, dos contactos distintos (muelle del extremo y trampolín ancho), aterrizaje y continuación hasta aproximadamente (1,379; −39; 325,145). Última muestra: vivo, controles habilitados, estado Idle después de soltar W. No se forzaron posiciones, velocidades ni estados para superar los obstáculos durante este ensayo. Solo el ensayo aporta una carga inicial de Boost mediante la API existente; la configuración de producción no se altera.
3. Se salió y volvió a entrar en Play Mode para repetir el inicio. No se probó el botón de reinicio del menú ni una muerte con checkpoint en esta escena de integración.
4. Las capturas finales `preview_0` a `preview_4` permiten revisar descenso, salida del cable y salto posterior. Las sondas temporales y el ocultamiento de geometría usados en el diagnóstico se retiraron del ensayo final y no se guardaron en producción.

Evidencia: `Logs/RadicalReplacement_20261124/BridgeStart/AllLaunchers/results.json`, `AllLaunchers/summary.json`, `Play/summary.json`, `Play/contacts.jsonl`, `Play/samples.jsonl`, `Play/errors.txt` y capturas `Play/preview_*.png`. El número de muestras de grind depende de la frecuencia del Editor y no representa fotogramas del clip original.

## Límites y pendientes

No se recorrió el nivel entero hasta la meta ni se verificó cada destino de los 90 lanzamientos. Tampoco se certifican 120 FPS: se registraron tiempos de CPU del Editor, pero no una medición completa de GPU y memoria. El arranque mantiene zonas oscuras por la iluminación nocturna existente. Las animaciones de ciudad y los pendientes generales del informe de reemplazo permanecen como estaban.

La comparación SHA256 con el inventario previo encuentra modificada únicamente la escena de integración indicada. Silver, jefe, Shadow, otras escenas, fuentes Blender/FBX y Steam no se modificaron. Recursos y registros de este trabajo se guardaron en D, sin respaldos masivos ni ZIP.

Revisión final del tramo nuevo de Editor.log, desde antes de la última compilación hasta después de salir de Play Mode: sin firmas de error de compilación ni excepciones. Evidencia: BridgeStart/editor_new_errors_final.json.
