# Wyvern: segunda fase y remate — revisión en Blender

Fecha: 2 de diciembre de 2026. Proyecto: `D:/SurgeEngine-main/SurgeEngine-main`.

## Archivo para revisar

`Production/WyvernCinematics/Wyvern_SegundaFase_y_Remate.blend`

Contiene dos escenas editables de geometría y esqueletos, no una reproducción de video:

| Escena Blender | Tiempo | Montaje |
|---|---:|---|
| `01_SegundaFase_bo2140` | 21 s | 9 cámaras originales; Wyvern y cañones animados |
| `02_Remate_Exito` | 21,83 s | 4 tramos de la rama de éxito: QTE01 inicio/éxito y QTE02 inicio/éxito; Sonic, Wyvern, misiles y expansión |

30 FPS. Marcadores enlazados a las cámaras. El remate omite las esperas interactivas y las ramas de fallo: es un montaje para inspección. El último clip de cámara conserva más fotogramas que el evento; la escena de revisión termina en el límite del DVScene, sin esa cola sobrante.

## Encontrado y convertido

- Paquete original `bo2xxx.pac`, evento `bo2140`: transición real de segunda fase de Wyvern. Se trabajó sobre una copia en D. No se confundió con el ataque especial `zev_dragon_sp_01`.
- Evento de remate `zev_dragon_finish_01`, con animaciones corporales, grupo de misiles, expansión, cámaras y DVScene.
- Cañones: modelo de 75 huesos; grupo de misiles: 92; expansión: 51. Los grupos con pesos encontrados en las tres conversiones tienen correspondencia en los esqueletos fuente.
- Texturas recuperadas de cañones: color, emisión, normal y parámetros. La biblioteca de textura original se leyó mediante una copia temporal; la instalación de Steam se conservó.
- Árbol DVScene leído: 171 nodos de segunda fase y 418 del remate. Se conservaron nombres de efectos, ventanas temporales, anclajes, matrices de rutas y eventos de ocultación. No equivale a ejecutar todo el motor original.
- Cámaras exportadas a FBX y datos editables JSON bajo `Assets/SonicXInfinite/Bosses/Wyvern/Cinematics/`.

## Adaptado e integrado en el archivo Blender

- Se conservaron los modelos existentes de Sonic y Wyvern. No se reemplazaron personajes, rigs ni niveles.
- Se detectaron diferencias de pose base entre FBX de modelo y FBX de animación. Se horneó el movimiento en espacio mundial sobre el rig de deformación del modelo; reutilizar directamente sus canales locales producía encuadres y poses incorrectos.
- Las tomas corregidas se exportaron por separado en `Cinematics/AnimationsMatched/`, con su duración individual. Los FBX de gameplay anteriores no fueron sobrescritos.
- Se aplicó una sola compensación temporal: la importación FBX empieza en el fotograma 1. Los cortes de cámara y las pistas usan esa misma base; no se añadió otro desplazamiento.
- Los actores conservan una escala común y un origen local de inspección. No se colocó una arena ni se alteró el nivel existente.
- Materiales Principled reconstruidos con las texturas existentes; iluminación de revisión. Son adaptaciones para Blender, no los shaders originales de Hedgehog Engine ni los materiales HDRP del juego.
- Se incorporaron los eventos DrawOff originales a la rama de éxito: Sonic se oculta en el fotograma de montaje 393, misiles en 403, Wyvern en 525; expansión visible de 278 a 464. Las ramas omitidas fueron descontadas del montaje.
- Hay guías editables de algunos efectos, construidas a partir de emisores y tiempos originales. Se dejan en colecciones `GUIAS_VFX_RECREADAS`, **ocultas por defecto**: el aspecto de los anillos, aura y explosiones es provisional y no debe confundirse con los efectos originales.

## Pruebas ejecutadas

- **FUNCIONAL para datos numéricos:** evaluación de cada fotograma y de las matrices de todos los huesos: 631 fotogramas de segunda fase y 656 del remate; no se encontraron valores no finitos. Registro: `Production/WyvernCinematics/Revision_Integral_Fotogramas.json`. Esta comprobación no certifica ausencia de defectos visuales.
- **EJECUTADO:** renders de revisión de las dos escenas y muestreo de proyección desde las cámaras recuperadas. Se revisaron las poses y el tamaño de Sonic en momentos distintos, incluidas tomas amplias y primeros planos.
- **PARCIAL:** exportación de FBX adaptados e importación de recursos en Unity. La herramienta de Editor de comprobación usa la toma de segunda fase adaptada al rig del modelo.
- La revisión de reproducción en la ventana de Blender se registra separadamente en `Production/WyvernCinematics/Revision_Reproduccion_Blender.json` cuando termina cada vuelta. No se considera aprobada si el registro indica que no completó la vuelta.
- **FUNCIONAL para reproducción de una vuelta:** segunda fase, 21,06 s de tiempo de prueba; se observó el final y el retorno al principio.
- **FUNCIONAL para reproducción de una vuelta / PARCIAL para fluidez:** el remate completó la vuelta en el segundo intento, después de cerrar las ventanas de revisión duplicadas. Se observó el fotograma 654/656 antes de volver al inicio. La prueba tardó 127,25 s para un montaje de 21,83 s: no certifica reproducción en tiempo real ni rendimiento del juego. El primer intento había alcanzado 552/656 antes del límite de 50 s; el nuevo registro conserva el resultado del reintento completo.

## Pendiente

- Acabado de explosión, humo persistente, láseres, aura y posprocesado. Los formatos CEMT fueron identificados, pero su sistema de emisores y shaders no se ejecuta directamente en Blender. Los últimos planos pueden quedar sin contenido suficiente donde deberían verse efectos persistentes.
- Sonido cinematográfico sincronizado. No se añadió una pista inventada ni se sustituyó la música actual del combate.
- Ajustes visuales finos de determinados primeros planos y materiales mecánicos, mediante la revisión del usuario en Blender.
- El DVScene del remate también referencia variantes de cañón `ev_boss_dragon01_cylinderA/B/C/D` anexadas a la cola. Se identificaron esas referencias; no se presentan como cuatro objetos ya integrados en este montaje.
- En Unity, el importador de cámaras físicas puede alterar el FOV al usar un sensor con una relación de aspecto distinta. El futuro director deberá aplicar los valores verticales del JSON original y validar el encuadre; la vista de Blender usa la relación 16:9 de la secuencia.
- Integrar un director de reproducción en tiempo real dentro de la arena Unity, con bloqueo y restauración de controles, cámaras, QTE, reinicio y continuidad de música.
- **PENDIENTE en esta entrega:** pruebas Play Mode de las nuevas secuencias completas. No se afirma que ya se activen dentro del combate ni que la integración cinematográfica esté terminada.

No se modificaron Radical Highway, Silver, Sir Lancelot ni las demás escenas. No se crearon ZIP ni respaldos masivos. Los archivos de producción y los temporales utilizados están en D.

## Referencias técnicas de lectura

- [DiEventLibCPP: estructuras de DVScene](https://github.com/Ashrindy/DiEventLibCPP).
- [Rangers SDK: nodos y elementos del evento](https://github.com/HE2-SDK/rangers-sdk).
- [KwasTools: formato cam-anim](https://github.com/ThisKwasior/KwasTools).

Estas referencias se usaron para leer datos y reconstruir el montaje; no se instaló ni se ejecutó software descargado de esos repositorios.
