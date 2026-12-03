# Batalla Silver en jefe — estado actual

> Actualización 23/11/2026 — se conserva el conjunto de 44 acciones únicas (0 nuevas encontradas/importadas tras revisar 1.024 paquetes); las 44 se comprobaron técnicamente en Unity y siete pares FBX se reimportaron en Blender 4.2.23. Teletransporte jugable con sv_move_b_warp/sv_warp_appear, daño con avance, rodadura y recuperación de sv_damage_warp, cadena de corte psíquico sv_cutter y cámara temporal cercana. Prueba final de combate: tres Homing válidos, meta, RESULTADOS, música iniciada una sola vez y apagada al terminar. Detalles, conteos, comparativas y límites en `Silver_animaciones_camara_y_dano_2026-11-23.md`. No todas las 44 acciones se utilizan en los patrones del encuentro y no se afirma fidelidad total al motor original.

> Última corrección 16/11/2026: taxi sin Sonic superpuesto en el corte correspondiente; primer ataque con un solo taxi; baño cian selectivo; Q/E nativos conservan el carril, A/D más suaves; guía recta y apoyo estable en la rejilla; vista lateral temporal de formaciones con regreso a cámara normal. Pruebas reales automatizadas en Play Mode: controles normal/Boost, cruce recto, vuelta completa, combate hasta RESULTADOS y muerte/reinicio con dos introducciones. Cero errores de ejecución registrados. Detalles, evidencia y límites en `Silver_correcciones_controles_2026-11-16.md`. No se certifican 120 FPS estables.

> Actualización 16/11/2026 — telequinesis: se investigaron los .gte/.gtm originales, se integraron motas en las manos y nueve sonidos del banco sin cifrado, contornos selectivos, lanzamientos sincronizados y plataformas con HomingTarget nativo. Se validaron 87 apoyos de autos. Prueba automatizada final: detector/Homing originales, tres golpes, caída/recuperación, meta y RESULTADOS en español, sin errores de ejecución registrados. Perfil de Editor ~10,54 ms de Main Thread mediano; no se certifican 120 FPS estables. Detalles y limitaciones en `Silver_telequinesis_2026-11-16.md`.

## Estado vigente: recursos y verificación de telequinesis

- **Originales identificados:** 13 efectos .gte y cinco materiales .gtm de Silver; emisores Quad con curvas y materiales compartidos. Banco 52BOS_BSL con nueve sonidos HCA sin cifrado; 42OBJ_BSL/42AMB_BSL identificados para estudio. `bxx_cmn/ui_bossname.xncp` referencia un atlas, no una fuente editable recuperada.
- **Incorporados:** cinco texturas PNG derivadas de DDS (las motas usan bubble1; emisión/radiación se identifican separadamente), nueve WAV originales más un sustain derivado de su loop. Se reutilizan las 44 acciones disponibles de Silver, nueve prefabs de coches y los objetos animados ya importados.
- **Reconstrucciones Unity:** motas locales en Hand_L/Hand_R, contorno cian selectivo en nueve modelos de gameplay y siete autos de la introducción, sin sustituir sus materiales originales, tiempos de liberación vinculados al clip y sonido, formación móvil con techos y HomingTarget nativos, avisos propios en español. No se recuperó el shader/compositor exacto ni el mapa nativo de eventos .gte.
- **Vehículos:** 87 estacionados con apoyo verificado individualmente; mayormente ya estaban a 0,035 m del asfalto. Suspensión y objetivos de Homing se limitan a los tres vehículos de cada fase activa; no se alteraron indiscriminadamente los 87 autos.
- **Prueba final automatizada en Play Mode:** salto nativo, objetivos del HomingTargetDetector original, tres daños 3→2→1→0, caída y recuperación, meta y pantalla RESULTADOS en español. Cero errores de ejecución registrados, cero proyectiles/partículas al finalizar y música detenida tras su fade. No es una partida manual.
- **Reinicio:** muerte nativa durante el primer ataque, segunda introducción completa y regreso al combate con control/cámara recuperados; Boost comienza en 75 y consume normalmente. Cero VideoPlayers reproduciendo y sin duplicados de los personajes.
- **Rendimiento pendiente:** Unity ProfilerRecorder en Editor: Main Thread mediano 10,54 ms, p95 12,31 ms. No se certifican 120 FPS estables ni rendimiento GPU de una build.

Inventario, mapeo de sonidos, secuencias, evidencia y limitaciones: `Silver_telequinesis_2026-11-16.md`. Todos los archivos nuevos están en D; Steam sólo se leyó. No se modificaron Radical Highway, Shadow, el HUD de Sonic ni la música actual de Silver.

## Historial de integraciones anteriores

> Actualización 16/11/2026: seguimiento del circuito curvo completo, giro durante Boost y título SILVER THE HEDGEHOG en la introducción. Ver `Silver_curvas_y_nombre_2026-11-16.md` para evidencia y límites de la prueba.

> Ajuste posterior 13/11/2026: fuego de ev430 desactivado, negro de 0,15 s antes del combate, salida a 50 m/s y reparación de rejilla con paredes laterales generadas desactivadas. Ver `Silver_ajustes_carrera_y_transicion_2026-11-13.md` para pruebas y alcance.

> Actualización 13/11/2026: jefe utiliza ahora una introducción 3D ev430 de 16 segundos mediante Timeline. La presentación de video anterior está deshabilitada en esta escena, conservando sus archivos. Consultar `Silver_intro_3D_2026-11-13.md` para cambios, pruebas de introducción/Boost/reinicio y limitaciones. Los apartados anteriores sobre el video se mantienen como historial y ya no describen la presentación activa.

Escena modificada por petición expresa posterior del usuario: Assets/Source/Scenes/Stages/jefe.unity. No se sustituyó el escenario ni el Sonic existente. Radical Highway y sus copias no se modificaron en esta fase.

## CONFIGURADO

SilverChaseBattle: introducción animada breve con la acción disponible de aparición, persecución, preparación, lanzamientos de coches, caída vertical de objetos, plataformas de vehículos, ventana de vulnerabilidad con HomingTarget original, tres golpes, reacción, derrota y reinicio. La derrota activa el GoalRing original. No se escribió en los datos de rings, Boost, puntuación o tiempo; no se reemplazó HUD, controlador ni cámara base.

La fase de último golpe utiliza Bsl_obj_meteorsmash, con su rig y clip propios, materiales HDRP y movimiento dirigido hacia el punto anunciado. Su colisión es una aproximación esférica continua y permite esquivar; no reproduce exactamente la formación ni trayectoria originales. Coches y señales originales también tienen prefabs animados independientes, disponibles pero no utilizados todos en cada patrón. No se aplicaron sus acciones al cuerpo de Silver.

LavaSurfaceMotion anima UV y modula la emisión existente mediante propiedades por renderer; no modifica los materiales compartidos. Se añadió al renderer de lava encontrado. No se ha creado una simulación física de lava.

SilverBattleMusic: pista solicitada Vs. Silver the Hedgehog - Sonic Generations [OST].mp3, conservada en la carpeta de escritorio y copiada al proyecto como Audio/Silver/Vs_Silver_ReferenciaUsuario.mp3. Streaming, estéreo, 44.100 Hz, 301,244 segundos, una fuente 2D en bucle, grupo de mezclador Music existente. Comienza al iniciar el encuentro, atenúa al terminar y reinicia con un nuevo intento. Si hay un evento FMOD de fondo de Stage, se pausa durante este encuentro y se restaura al deshabilitar el componente. En la prueba Stage no tenía tal evento. No se modificó la música de otros niveles o del menú.

## IMPORTADO Y REVISADO

- Silver: 44 acciones, rig reparado de 120 huesos, sin repetir el modelo de Sonic.
- Nueve prefabs de objetos rígidos derivados de los grupos originales del conjunto de coches.
- bsl_nl6_obj_presscars_00: clip independiente de 2,1667 s.
- Bsl_obj_meteo_signs: clip independiente de 2,9667 s.
- Bsl_obj_meteorsmash: clip independiente de 3 s.
- Los objetos tienen FPS de trabajo Blender 25 e importados Unity 30; se conservan sus duraciones en segundos. No se infiere FPS nativo.
- Cinco muestras de malla por acción de objetos: vértices finitos. 28 imágenes PNG únicas compartidas por contenido para sus materiales. Esto no certifica fidelidad completa.

## PROBADO EN PLAY MODE

- Aparición de Sonic sobre su carretera con interfaz original.
- Seguimiento y animación de Silver; creación de objetos.
- Un impacto con cero rings activó la muerte y la reaparición originales; el encuentro se reinició.
- Registro de UV de lava variable con el tiempo, por ejemplo (0,05;0,03), (0,11;0,05), (0,16;0,08). Validación visual cercana completa pendiente.
- Prueba de integración preparada: daño fuera de vulnerabilidad rechazado; un doble contacto restó un solo golpe; tres golpes llevaron a derrota; meta activada; proyectiles limpiados; reinicio restauró tres golpes y ocultó la meta. La vulnerabilidad se preparó mediante reflexión: no equivale a completar la batalla manualmente.
- Se observó reducción de vida en una prueba interactiva con vulnerabilidad preparada. Homing y recorrido completo todavía requieren validación continuada.
- Masa original de escombros instanciada y visible en Game, animándose con materiales, una formación activa y vértices finitos en la muestra. Ver Silver_meteoro_PlayMode.txt.
- Música: cursor 1,984 -> 4,992 -> 8 segundos, Starts=1, activeCopies=1; señal de salida RMS 0,102104 y 0,059328. La escucha por altavoces físicos no está disponible. Ver Silver_musica_PlayMode.txt. No se midió un bucle completo de cinco minutos.

## PENDIENTE

La batalla NO es todavía idéntica al video. Faltan la cinemática original inicial, sus encuadres y rótulos exactos, sincronización precisa de ataques y objetos, todas las variantes de ruta y la secuencia completa de la formación masiva. No se encontró un clip de introducción independiente en las bibliotecas de estudio consultadas. No se insertó la grabación como sustituto del combate interactivo.

Faltan recorrido manual completo, esquivas de todos los patrones, uso real de todas las plataformas, homing continuado, contacto con la meta/pantalla de resultados, pruebas con Boost, ajuste fino de colisiones y rendimiento medido. El aviso de impacto circular adaptado a la superficie requiere otra comprobación visual después del último ajuste.

Al salir de Play Mode se observó la advertencia de SceneContextRegistry de Extenject; también existen advertencias de capacidad DOTween y código antiguo. No se afirma una consola global sin advertencias. Un fallo transitorio de lectura del archivo de solicitud de configuración musical se corrigió manejando el acceso concurrente y utilizando solicitudes temporales fuera de Assets.

No se crearon respaldos masivos, ZIP o blend1, ni se modificó Steam. Las fuentes Blender no se guardaron. Recursos de esta fase bajo Assets/SonicXInfinite/Integracion; solicitudes de editor bajo Temp/SilverIntegrationRequests.

Última salida de Play Mode: también se observaron NullReferenceException en OnDisable de CharacterSound (línea 30), CharacterAnimation (32), CharacterEffects (48) y WallJumpDetector (24). Son callbacks del código existente; no se determinó aún su causa ni se modificó el controlador para ocultarlos. La consola no queda certificada sin errores. La música y formación se probaron antes de estas excepciones de salida.

## Corrección solicitada: aros, derribo y vehículos (12-11-2026)

CONFIGURADO Y GUARDADO en jefe:
- Retirados los aros orbitales verdes generados alrededor de Silver. Se conserva solamente el aviso de impacto sobre el suelo para los ataques.
- El golpe válido ejecuta sv_damage_clash, caída balística hasta una superficie real y sv_damage_warp antes de recuperarse. Se conserva la pose del esqueleto y se cancela su desplazamiento extraído para no separar la malla del jefe. La medición de malla compensa la escala del renderer (BakeMesh con useScale=true); las mediciones anteriores que aplicaban escala dos veces no son válidas.
- El personaje del encuentro se obtiene del contexto de gameplay existente, sin crear otro Sonic ni sustituir su controlador.
- 87 vehículos decorativos con materiales existentes: 82 aceptados de las colocaciones bsl y cinco en el tramo inicial. No se usaron los puntos sin apoyo suficiente, demasiado próximos o fuera de la carretera. Se orientaron los nueve prefabs propios por sus ejes geométricos y se reajustaron los 87 colliders simples. Los cinco coches iniciales miden aproximadamente 1,6–2,0 m de ancho, 1,4–1,6 m de alto y 4,4–4,8 m de largo. Culling por distancia de 200 m.

PROBADO EN PLAY MODE:
- Prueba preparada con el FStateHoming original y HomingTarget real: en t=0 el estado era Vulnerable, HP=3 y Sonic FStateHoming; en t=0,204 el encuentro pasó a Hit, HP=2. La prueba no llamó TakeDamage directamente en este modo.
- Contacto de caída registrado cerca de t=0,8: raíz y vértice inferior a 0,0097 m, sin aros. Captura Game revisada: Silver visible con pose de daño/pies elevados, Sonic conserva su interfaz; coches visibles apoyados y orientados en la carretera.
- Recuperación comprobada: Pursuit desde t=5,743 hasta terminar la prueba a t=7,176, HP=2. No se restaron impactos adicionales.
- Para revisar la pose se preparó la vulnerabilidad, se colocó a Sonic temporalmente en el aire y se mantuvieron sus restricciones físicas después del impacto. Se restauraron al terminar; son condiciones de prueba, no cambios del controlador o escena guardada. Esto valida el enlace real de homing, pero no sustituye completar la batalla manualmente desde el inicio.
- Evidencia: Silver_derribo_PlayMode.txt, Silver_derribado_Game.png, Vehiculos_orientacion.txt, DecoracionSilver_extension.txt.

PENDIENTE: recorrido completo para revisar cada obstáculo y colisión, comparación artística de toda la decoración contra el vídeo, sincronización exacta de todos los ataques, cinemáticas y rendimiento medido. La batalla sigue siendo una recreación parcial, no una réplica idéntica del vídeo. Las advertencias y errores antiguos de salida de Play Mode descritos arriba no están certificados como resueltos.


## Mejora posterior — 12-11-2026, estado parcial

Se guardaron 308 anillos originales, ajuste de los 87 vehículos, atmósfera HDRP independiente, propiedades del Shader Graph de lava, VFX originales, ocho sonidos sintetizados y una introducción Timeline de 8,5 s. Boost observado a 75/75. No se completó el recorrido ni se certificó la restauración de la introducción: hay discrepancias de registros y una prueba afectada por recarga de scripts. El control de computadora se detuvo por verificación de URL del navegador. Consultar Mejora_Silver_2026-11-12.md antes de continuar; no declarar la batalla terminada.

## Introducción Blender integrada — 13-11-2026

Fuente suministrada: C:/Users/jesus/Downloads/ev430_Acabado_Generations_Lava_Animada.mp4. Original intacto. Video de 16 s, 960x540, 30 FPS, integrado en Videos/Silver_Intro_Blender.mp4 y asignado a la presentación existente de jefe. Se preparó una codificación H.264 compatible para la copia del proyecto; no se creó otra cinemática ni otra escena.

SilverIntroVideo prepara el contenido antes de reproducir, muestra RenderTexture mediante RawImage sobre el HUD y libera los recursos al terminar. Usa reloj GameTime, velocidad explícita 1 y no descarta fotogramas. Las pruebas anteriores con otro reloj quedaban detenidas en el primer fotograma; la prueba final confirma avance continuo. Se conserva la presentación Timeline anterior como alternativa ante error de carga. El audio interno del video se desactiva: la música solicitada de Silver se reproduce desde la única fuente musical existente, comienza al prepararse/reproducirse el video y continúa al entrar al combate sin reiniciar.

PROBADO EN PLAY MODE: video visible en la vista Game; fotogramas 178, 238, 298, 358 en segundos 5,93, 7,93, 9,93 y 11,93. A los 16,03 s Completed=1, controles activos e introducción terminada. A los 18–24 s estado Pursuit; música sigue con Starts=1 y cursor 18–24 s. Sin duplicar fuente musical. Captura visual: Silver_intro_video_Game.png. Registro: Intro_video_PlayMode.txt. Escena jefe guardada. No se modificaron HUD, contador, rings, Boost ni controlador en esta fase.

Unity mantiene un aviso de metadatos de color de WindowsMediaFoundation; la imagen sí se muestra. La prueba no certifica FPS ni todas las advertencias antiguas del proyecto.

## Ajuste de proporción y volumen del video — 13-11-2026

Solicitud posterior: corregir imagen estirada y aumentar audio del video. RawImage ahora usa AspectRatioFitter FitInParent a 16:9, con fondo negro para las franjas sin recortar ni deformar. El archivo de proyecto conserva el video compatible y reincorpora el audio original suministrado, con ganancia de +6 dB y limitador a 0,95. Fuente original en Descargas intacta. SilverIntroVideo usa una fuente 2D temporal, volumen 1, dirigida al mezclador existente; se detiene y elimina al terminar el video. La música de batalla continúa en su fuente única.

PROBADO EN PLAY MODE: aspecto de imagen 1,7778; captura Game revisada con márgenes laterales, sin ensanchamiento. Audio del video isPlaying=True y volumen=1 durante la introducción; música Starts=1. Al segundo 16 termina el video y vuelve el control; música continúa. Esta actualización sustituye la decisión anterior de silenciar el audio interno del video. No se comprobó escucha por altavoces físicos.



