# Radical Highway: cámaras, trampolines, ambiente y edificios — 24/11/2026

## Escena y alcance

Proyecto D:/SurgeEngine-main/SurgeEngine-main, Unity 6000.4.8f1, HDRP. Se actualizó únicamente la escena existente de integración `Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity`. La escena de selección todavía no se ha cambiado para cargar esta versión. No se modificó radicalHigh.unity, jefe.unity, Shadow Sir Lancelot ni otros niveles. No se cambió el controlador, modelo, HUD o controles de Sonic.

## Cámaras integradas

Se recuperaron los parámetros de GEDIT mediante la plantilla `shadow.json` publicada en Blendhog Level Creator. Incluyen referencias, volumen, prioridad, estado inicial, FOV, distancia, orientación y tiempos de transición. Se decodificaron 985 objetos seleccionados del inventario, sin errores del lector.

Se integraron **115 zonas activas**: 92 CameraFollow, 8 CameraPan y 15 CameraRailForwardView. Follow/Pan reutilizan los componentes de Surge y su pila de prioridades. Los encuadres sobre rutas utilizan un adaptador local registrado como estado de la misma cámara de Surge. No hay nuevas cámaras de renderizado en la escena guardada: la cámara de gameplay se instancia como antes.

Se leyeron 38 curvas de los tres archivos `.path`, comprobando posiciones finitas y distancias ordenadas. También se recuperaron las listas de nodos de los Path de GEDIT y se reconstruyeron las rectas PathLine. Los puntos se convierten de coordenadas de origen a Unity. Las rutas por nodos y el encuadre son adaptaciones compatibles, no una reproducción completa del algoritmo propietario.

Las transiciones respetan las prioridades y tiempos nativos, con un mínimo de 0,25 segundos para evitar cortes. Se conserva orientación vertical estable, se comprueban obstáculos y se libera la cámara al salir/deshabilitar la zona o perder el personaje. Las zonas sobre curvas tienen además un límite espacial alrededor de su colocación, evitando activar en el inicio una cámara perteneciente a otra sección que reutiliza un nombre de ruta.

**Pendiente de cámaras:** 104 zonas están inicialmente apagadas en los datos originales y requieren sus eventos de activación. No se encendieron indiscriminadamente. Tres volúmenes necesitan curvas procedurales que todavía no se reconstruyeron. Otras tres referencias no están adaptadas: dos CameraStandard y una referencia no localizada. No se declara que todas las cámaras ni todas las transiciones 2.5D estén completas. Las nuevas cámaras no restringen ni conducen el movimiento de Sonic.

## Trampolines

Se colocaron **81 instancias** en las posiciones y orientaciones de GEDIT: 75 Spring y 6 WideSpring. Se reutilizan los prefabs originales de Surge, su sonido FMOD `event:/CommonObjects/Spring`, partículas y estado de impulso. Se copian velocidad, distancia de mantenimiento e intervalo sin control desde los datos nativos. Los prefabs fuente no se modificaron.

**71 activos**, incluidos los seis anchos. Otros diez muelles requieren un evento nativo y permanecen apagados. No hay instancias duplicadas al repetir la herramienta: se reutiliza el GUID de cada colocación.

El primer intento comprobó que el labio sólido del peaje alcanzaba a Sonic antes que el trigger. En los seis anchos se añade una zona corta de aproximación antes del borde, utilizando la distancia de mantenimiento nativa para el desplazamiento y una consulta al suelo para su altura. El modelo conserva su posición original. El impulso ancho mantiene la dirección vertical de WideSpring de Surge, independientemente de la inclinación visual; el intento diagonal hacía perder altura y chocar con la estructura. No se cambió la gravedad ni la física global.

Una protección de 0,12 segundos evita que dos colliders de Sonic dupliquen el evento del mismo contacto. Los muelles individuales mantienen su dirección nativa convertida y el comportamiento original.

**Pendiente:** las seis JumpBoard y tres JumpBoardW6 utilizan trayectorias/estructuras distintas; todavía no se incorporaron como JumpPanel equivalentes. Falta recorrer y verificar físicamente cada muelle, incluidos los de rutas alternativas y fases posteriores.

## Ambiente

Se creó un perfil propio `Escenarios/RadicalHighway/Lighting/RadicalHighway_Act1_Atmosfera.asset`, copiando sus componentes sin editar el perfil compartido del nivel anterior. Contiene cielo HDRP adaptado azul oscuro/violeta, capa de nubes existente con distorsión procedural y viento global de 22 km/h, bruma de distancia con recorrido medio libre de 1800 m y Bloom moderado de 0,15. Se evita activar niebla volumétrica adicional. La capa de nubes está configurada para animación nativa de HDRP; no se midió su desplazamiento visual en todos los encuadres.

Es una reconstrucción del ambiente para HDRP, no el shader/cielo original del motor. Se conservan la ciudad, materiales, dirigibles, focos y los 23 clips ya integrados. No se añadió otra música.

## Edificios superiores e inferiores

Se comprobó la cobertura de **1115 piezas estáticas de edificios** identificadas por las mallas del escenario: ninguna quedó fuera de los objetivos del componente. Incluyen fachadas, bloques, carteles asociados y sus piezas de sombra; no representan 1115 edificios únicos.

El recorrido ambiental de 8 metros resultaba poco visible en edificios grandes. Ahora se usa la curva original normalizada de 20 segundos y su amplitud original de 95,865 m como límite superior; cada pieza recibe una amplitud del 8 % de la altura del edificio, limitada entre 8 m y ese máximo. Los carteles usan el tamaño y dirección de su fachada cercana. Se mantienen las direcciones opuestas arriba/abajo y se evita marcado estático en esos objetos. Esta es una adaptación ambiental; no se presenta como un clip original diferente para cada inmueble.

La prueba AllCityPlay de 22 segundos registró movimiento en las 1115 piezas: 278 superiores y 837 inferiores. Las 15 mallas de colisión de carretera tuvieron desplazamiento máximo 0. Los grafos de animación original siguieron activos. No hubo errores registrados en esa prueba.

## Pruebas de juego ejecutadas

Se efectuaron pruebas con entradas de teclado normales a través de Input System y el controlador existente. Solo el ensayo carga una vez el Boost mediante su API; la configuración de producción no se cambió. No se forzó posición, velocidad ni estados para pasar el obstáculo.

- El primer intento no alcanzó el trigger y detectó el choque lateral en el peaje.
- Tras ajustar la zona, la prueba diagonal activó el muelle y aterrizó, pero perdía velocidad/altura antes del descenso; no se consideró superada.
- Con la dirección vertical original de Surge y soltando/volviendo a pulsar Boost en la secuencia de entrada, la prueba final pasó el peaje, aterrizó y llegó al descenso.
- Se repitió desde el inicio con los mismos cambios: un solo contacto de WideSpring, altura máxima 66,375 m y cinco cambios de zona de cámara. La última muestra terminó en suelo, estado FStateIdle, posición aproximadamente (0, -39, 324,75), con controles activos.
- El registro del ensayo y la porción nueva de Editor.log hasta después de salir de Play Mode no contienen firmas de errores o excepciones. Hubo excepciones de cierre al recompilar durante un Play Mode anterior del Editor; no se reprodujeron en la salida normal de la prueba final.
- No se completó la travesía hasta la meta, no se probaron todas las cámaras/muelles y no se certifica 120 FPS. La mediana de CPU del Editor de la última prueba fue aproximadamente 9,03 ms; GPU y memoria no se perfilaron.

## Evidencia y limitaciones

`Logs/RadicalReplacement_20261124/native_gameplay_integration.json`, `native_gameplay_parameters.json`, `native_paths.json`, `buildings_coverage.json`, `atmosphere_integration.json`, `AllCityPlay/summary.json`, `NativePlay/summary.json`, `NativePlay/contacts.jsonl`, `NativePlay/samples.jsonl`, `NativePlay/editor_new_errors.json` y capturas `NativePlay/preview_0.png` a `preview_2.png`.

La comparación SHA256 volvió a encontrar modificada únicamente la escena RadicalHighway_Act1_Sonic. Todo se guardó en D, sin respaldos masivos ni ZIP. No se alteraron fuentes Blender/FBX ni Steam. Los datos JSON de formatos se consultaron sin instalar ejecutables nuevos.

Siguen pendientes eventos originales, JumpBoard, parte de las curvas procedurales y de los shaders, rieles/otros objetos de gameplay y el recorrido completo. El nivel todavía no está terminado en su totalidad.

## Referencias de formato

- https://github.com/CleverChaoFrontiers/Blendhog-Level-Creator-Blender-Addon — plantilla Shadow Generations, Other/shadow.json.
- https://github.com/HE2-SDK/universal-cslib — recursos Path v200.
- https://github.com/Radfordhound/HedgeLib — estructura GEDIT.

## Actualización: inicio del puente y 90 puntos de impulso

La integración del cable inicial y los nueve JumpBoard ya está guardada y probada. Los 81 muelles están activos, incluidos los diez que antes se mantenían pendientes de eventos. Por tanto, las cifras anteriores de 71 activos y nueve tableros pendientes quedan sustituidas por **90 puntos activos con contacto e impulso comprobados en Play Mode**. La prueba aislada no verifica todos los destinos de aterrizaje. El descenso real desde el cable, el muelle de salida y el trampolín ancho posterior se probaron con el controlador existente y se repitieron tras salir y volver a entrar en Play Mode.

Detalle, evidencia y límites actuales: `RadicalHighway_inicio_puente_2026-11-24.md`, en esta misma carpeta. No se cambió la selección de nivel del menú ni se completó todavía el recorrido entero hasta la meta.
