# Radical Highway: agarraderas, anillos y looping — 30 de noviembre de 2026

## Alcance y recursos

Proyecto: `D:/SurgeEngine-main/SurgeEngine-main`. Escena principal: `Assets/Source/Scenes/Stages/radicalHigh.unity`, conservando su GUID y la entrada del menú. No se sustituyó nuevamente por la escena histórica de integración.

Se retiraron los ocho Dash Rings naranjas creados en la revisión anterior (Enlace Homing 0–3 y Gancho del pilar 0–3). Se conservaron cajas, GUN Hunter, flechas luminosas, música, trampolines y corrección del pisotón.

Referencias examinadas: imágenes adjuntas y fotogramas de ambos clips `20261130-1529-29.0608801.mp4` y `20261130-1530-03.5385666.mp4`. Hojas de referencia en `Logs/RadicalCorreccion_20261130/video1` y `video2`. No se usó una ciudad genérica ni se cambió Sonic por Shadow.

### Encontrado e importado

- Cinco colocaciones originales `UpReelRadi` de w06a10, con longitud, velocidad inicial, velocidad máxima y orientación recuperadas de GEDIT.
- Modelos originales `w06_obj_ds_upreel_body`, `handle` y `wire` de `stage/w06_common`, convertidos mediante HEIO y Blender. El cuerpo queda en el anclaje superior; se mueve la agarradera.
- Dos albedos originales recuperados del paquete de texturas transmitidas `w06_stage.ntsp`: `w06_ds_obj_upreel01_kk1_abd` y `w06_ds_obj_upreel_inswire_kk1_abd`. Se generaron materiales HDRP/Lit; son materiales adaptados, no shaders de Hedgehog Engine.
- 2126 anillos originales estáticos de visibilidad inicial 0, con posiciones y rotaciones GEDIT. Usan el prefab recogible de Surge Engine.
- 143 colocaciones originales de Dash Panel, usando el prefab funcional existente de Surge. Se aplican sus velocidades recuperadas; el bloqueo de control se limita a 0,15 s para esta adaptación.

La agarradera del pilar es `UpReelRadi5`: anclaje Unity `(-3.41417, 30.2582, 511.045)`, recorrido vertical 32 m, velocidad inicial 16 y máxima 20. Sus cinco anillos verticales proceden de las colocaciones originales.

Se leyeron las fuentes autorizadas sin sobrescribir Steam. El lector de texturas exigió acceso de escritura al contenedor; se utilizó una copia temporal en D, se extrajeron únicamente las dos texturas requeridas y se eliminó esa copia temporal de 402 MB. No se crearon respaldos ni ZIP.

### Integración y recreaciones

- `RadicalUpReel` adapta el movimiento a `FStateHoming`, `FStateUpreel` y `FStateAir` existentes. Emplea las animaciones de agarradera vertical de Sonic y el evento FMOD existente `event:/CommonObjects/UpReel`, deteniendo el sonido al soltarse o desactivarse.
- El cable se dibuja con LineRenderer y la textura recuperada. El FBX del cable no contiene por sí solo el estiramiento del motor original; no se presenta esta reconstrucción como un clip original.
- El reinicio de agarraderas implementa `IPointMarkerLoader.Load` y restaura posición, objetivo y sonido.
- Se reutiliza el sistema `RadicalLoopCamera` existente para los dos carriles del primer looping del puente mostrado en el video. Se contrastaron también encuadres contra las mallas visuales del looping mediante consultas temporales de Editor, eliminadas antes de guardar. Las vistas exteriores mantienen orientación vertical estable y se registran en la única cámara de gameplay. No se sustituyó el controlador de Sonic.
- Se añadieron opciones de salida al componente de cámara con valores predeterminados que conservan su comportamiento anterior. La configuración de este looping permite salir sin exigir el desplazamiento lateral del mapa antiguo.
- Se añadió una luz de relleno azul suave, sin sombras y de alcance local, que sigue a Sonic solo mientras está activa la cámara de ese looping. Permite distinguirlo contra el asfalto oscuro sin alterar la iluminación general.
- `CameraStateMachine` evita acceder a una cámara ya destruida durante la desactivación de volúmenes al salir de Play Mode.

Los eventos de aparición originales de tres UpReel no están reproducidos: las cinco agarraderas están disponibles desde el inicio en esta adaptación. No se afirma haber recuperado la lógica ejecutable del juego original.

## Verificación

Resultados ejecutados y límites definitivos: consultar `Logs/RadicalCorreccion_20261130/play_results.json` y `play_errors.txt` y `verified_reels.json`. Las pruebas se ejecutan en Play Mode, colocando inicialmente a Sonic en cada punto de ensayo; no constituyen una partida completa desde el inicio del nivel.

Evidencia de las cinco agarraderas: `Logs/RadicalCorreccion_20261130/verified_reels.json`. Evidencia de la última prueba de cámaras: `play_results.json`.

Se verificaron las cinco subidas y liberaciones con Homing Attack nativo, recuperación de físicas, recogida de anillos del pilar y restauración mediante el método de checkpoint. Se comprobó `FStateUpreel` reproduciendo `sonic_pulleyU`. Un Dash Panel del acceso al looping aplica 40 de velocidad en su dirección.

La prueba del looping recorre físicamente la carretera con Sonic: entrada, ascenso, parte superior, descenso y salida. Se registran muestras de encuadre y retorno de cámara. Se ensayó el carril derecho con carrera normal y el izquierdo con Boost: ambos alcanzaron la parte superior y salieron sobre el asfalto en `FStateGround`, con una entrada y una salida de cámara cada uno. Las pruebas aíslan temporalmente a los enemigos para observar a Sonic sin el parpadeo de invulnerabilidad; esto no desactiva los GUN Hunter en la escena guardada.

Última comprobación: ambas salidas dejaron el componente de entrada habilitado, cero luces de apoyo activas y rotación lateral de cámara de 0 grados. `play_errors.txt` quedó vacío y no se reprodujo la excepción de cámara destruida al detener esa prueba. Los cuadros de inspección de las mallas del looping se eliminaron antes de guardar. `final_validation.json` reúne las comprobaciones de agarraderas y cámaras; las capturas `agarradera_play.png`, `looping_play.png` y `looping_boost_play.png` documentan la apariencia.

## Límites pendientes

- No se recorrió todo el mapa hasta la meta ni se ensayaron individualmente los 143 aceleradores o los 2126 anillos.
- Esta revisión configura el looping del puente de los clips; no certifica todas las curvas o loopings de otras zonas.
- No se midieron CPU/GPU, memoria ni FPS con Unity Profiler. No se afirma alcanzar 120 FPS.
- No se reconstruyeron los shaders originales completos, las normales ni las máscaras PBR de UpReel.
- La comprobación de `Load` de las agarraderas no sustituye una prueba completa de muerte, checkpoint y menú de reinicio.
- Las animaciones, modelos y escenas de Silver y Shadow no se modificaron.



