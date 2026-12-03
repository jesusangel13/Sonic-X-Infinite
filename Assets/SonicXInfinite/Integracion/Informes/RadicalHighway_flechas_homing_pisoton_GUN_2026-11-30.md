# Flechas, Homing, pisotón, cajas y GUN — 30/11/2026

Escena vigente: `Assets/Source/Scenes/Stages/radicalHigh.unity`, dentro de `D:/SurgeEngine-main/SurgeEngine-main`. No se copió encima la escena de integración antigua. Se conservaron Sonic moderno, su HUD, las cámaras, la música y los sistemas existentes de movimiento. Fuentes de estudio y Steam permanecen sin modificar; recursos y registros se guardaron en D, sin ZIP ni respaldos masivos.

## Referencias y recursos encontrados

Se revisó el video local `20261130-1443-09.7759791.mp4` mediante muestras de toda su duración, guardadas en `Logs/RadicalGameplay_20261130/video_sheet.png`. El usuario confirmó que «ganchos» significa puntos flotantes para Homing Attack. La zona de la segunda captura se identificó junto al pilar, entre `w06a10_s15_course14` y `w06a10_s15_course15`; además se añadió una cadena en las plataformas iniciales.

Se recuperó de los datos ya disponibles `m06_ds_arrow_a_sy1.uv-anim`: 30 FPS, ciclo de 60 fotogramas, claves U 0/0, 20/0,17, 40/0,34 y 60/0,34. `RadicalArrowUvAnimation` aplica esa curva a la emisión HDRP de 46 renderers que usan el material de flechas, sin crear materiales por fotograma. Se aumentó el brillo de las variantes locales de neón. Es una adaptación del montaje de textura original a HDRP, no un clip esquelético ni el shader original de Hedgehog Engine.

## Homing y cajas

Se integraron ocho puntos: cuatro para subir desde la carretera inicial al piso superior y cuatro junto al pilar señalado. Reutilizan el DashRing, sonido, partículas, impulso y estados de Surge. Son rutas adaptadas a Sonic, calculadas sobre plataformas reales, no colocaciones originales de ocho ganchos recuperados. Los enlaces evitan atravesar la cara inferior del asfalto, respetan el alcance de 20 m y la exclusión de objetivos casi verticales del detector existente. No se ampliaron globalmente los controles ni el alcance de Homing.

Los puntos consumidos dejan temporalmente de ser objetivos mientras Sonic está cerca, evitando fijar otra vez el punto que acaba de usar. La salida orienta al personaje al siguiente enlace. El último impulso se reduce a 8 m/s hacia abajo para aterrizar sobre el piso, conservando el estado DashRing original.

Hay cinco cajas destructibles del prefab existente WoodBox: tres en el acceso inicial y dos sobre la plataforma del pilar. Se consultaron sus superficies y límites de collider; una tercera posición propuesta en el pilar no tenía suelo válido y se omitió.

## Pisotón

La primera prueba reprodujo el desplazamiento al vacío. `FStateStomp` incluía triggers de cámara y gameplay al resolver penetraciones contra objetos Default. Se corrigió su consulta para ignorar triggers, manteniendo la respuesta contra obstáculos sólidos. Esta es una corrección de una línea en el estado compartido, no un controlador nuevo ni un cambio de velocidad/gravedad.

Se añadió `RadicalStompGroundSweep` solamente a esta escena. Consulta las 15 colisiones existentes de carretera antes del paso de impacto rápido y entrega el aterrizaje al estado original StompLand; evita atravesar superficies entre pasos físicos. No añade pisos invisibles ni rescata un pisotón hecho sobre un hueco sin suelo.

## GUN Hunter

Se encontraron 16 colocaciones GunHunter. Se incorporaron las siete que no dependen de eventos originales pendientes. El modelo y los clips `idle_loop` y `shot_l` proceden de las copias de estudio de `enemy/gunhunter`, no de una modificación de Steam. Se exportaron en Blender y se reimportó el FBX para comprobar malla y armadura. El modelo tiene 51 nodos/huesos; los tres auxiliares sin canal en el esqueleto de animación conservan su pose de referencia. Los clips se mantienen a 60 FPS y se importan como Generic.

Se convirtieron las texturas de cuerpo y marca y se asignaron materiales HDRP/Lit. La textura emisiva BC6H no se convirtió con FFmpeg; no se presenta como un shader original integrado. La IA, daño, explosión y proyectiles reutilizan AeroCannon de Surge con el aspecto y animaciones GUN. No es el código original de inteligencia artificial de GunHunter. El punto de disparo usa el hueso Muzzle. Se ajustó el centro de interacción sin mover la malla respecto de su colocación original.

También se corrigió la consulta de visión compartida de AeroCannon para ignorar triggers; los volúmenes de cámara no deben bloquear la vista de un enemigo. Las paredes y demás colliders sólidos siguen bloqueándola.

## Validación y límites

Se ejecutaron pruebas reales en Play Mode usando los estados originales, con colocación controlada del jugador para aislar impactos y objetivos, y con invulnerabilidad temporal solo durante el ensayo. Se comprobaron aterrizajes de pisotón en ambas alturas, contactos de Homing, daño a cajas, disparo del enemigo y reproducción del clip `shot_l` con Animator activo. Ambas cadenas completas usaron el detector normal para adquirir los objetivos: terminaron en Idle sobre las plataformas, aproximadamente en (0; 61; 169,23) y (−8,81; −7,80; 503,04). No se teletransporta al jugador entre enlaces durante esas cadenas.

La evidencia final y sus condiciones están en `Logs/RadicalGameplay_20261130/Play/results.json`, `errors.txt` y `editor_check.json`. Los intentos iniciales fallidos no se consideran pruebas superadas. Resultado final: siete de siete ensayos de pisotón aterrizaron y permanecieron sobre la superficie, incluidos dos sondeos junto al pilar; las dos cadenas de cuatro objetivos llegaron a sus plataformas. El enemigo entró en disparo y el Animator reprodujo shot_l. Las cinco cajas respondieron al daño. El registro de errores durante el ensayo quedó vacío. Al salir de Play Mode se repitió el MissingReferenceException de cámara destruida descrito en informes anteriores; queda pendiente y no se presenta el cierre como libre de errores.

Otros registros: `setup.json`, `pillar_route.json`, `native_material_animations.json` del inventario anterior, `gunhunter_export.json`, `bones.json` y `visual_assets.json`. No se completó todo el nivel ni se midieron 120 FPS. Los nueve enemigos ligados a eventos y las restantes mecánicas no incorporadas del nivel siguen pendientes. El aviso de cámara al salir de Play Mode descrito en informes anteriores no se modificó en esta tarea y se reprodujo al cierre de la última ejecución.


