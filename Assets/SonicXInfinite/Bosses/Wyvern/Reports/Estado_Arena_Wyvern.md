# Super Sonic vs Wyvern — arena de pruebas en Surge

## Alcance y escena

Proyecto: `D:/SurgeEngine-main/SurgeEngine-main/`. Unity 6000.4.8f1, HDRP; Input System existente. No se instaló URP ni Cinemachine ni se creó otro proyecto.

Escena: `Assets/SonicXInfinite/Tests/SuperSonic_Wyvern_Arena.unity`. Se copió la plantilla pequeña GameplayScene dentro del mismo proyecto y se vació solamente la copia. Los niveles definitivos no se guardaron ni se reemplazaron. No se generaron ZIP ni respaldos masivos. Los recursos fuente de Blender y Steam se conservaron.

Arena plana de 800 × 800 metros, líneas de referencia, cielo HDRP y luz direccional. Límites de vuelo editables en `WyvernArenaConfig.asset`: semiancho 380 m, altura 8–230 m. Wyvern se normaliza a aproximadamente 140 m en su dimensión mayor; Sonic, a 1,8 m de altura de referencia.

## Recursos encontrados, importados e integrados

- Super Sonic: 219 clips preparados encontrados y copiados, repartidos en 170 del rig principal, 6 del rig Spin y 43 de secuencias. Los 170 del rig principal están disponibles como estados del controlador de esta arena. No se afirma haber probado individualmente los 219 clips.
- Wyvern: modelo completo y 89 clips preparados encontrados, importados y enlazados a su controlador. La prueba recorrió las acciones utilizadas por la IA y el daño; las demás siguen disponibles, sin validación visual individual.
- Super Sonic 2 y Cyber Super Sonic: modelos separados, materiales y esqueletos propios. Se conserva un único modelo de jugador activo. Se reutilizan las curvas compatibles del rig principal, normalizando el nombre de su contenedor, sin convertir a Humanoid.
- Los FBX tenían dos contenedores con el nombre del rig; los clips tenían un nivel menos en sus rutas. Se colocó el Animator en el contenedor correspondiente y se construyeron avatares Generic de arena. La prueba confirmó cambios reales de huesos, registrados abajo.
- Misil: se convirtió `boss_dragon01_missile.model` desde la copia de estudio con HEIO ya instalado. Sus materiales reutilizan los mapas originales identificados de belt01, belt03 y luces. Se corrigió el eje longitudinal Y del FBX para que siga Z en vuelo.
- Texturas: se reutilizaron los PNG preparados. Albedo y normales se distinguen al importar; las normales se importan como mapas normales. Los materiales HDRP son reconstrucciones, no shaders originales de Hedgehog Engine. Metallic y smoothness son aproximaciones editables; no se presenta el empaquetado PRM original como un mask map HDRP validado. Algunas piezas luminosas usan su emisión como base porque faltaba el albedo indicado en Blender.
- Las 43 secuencias y 6 acciones Spin se importaron, pero no se asignaron indiscriminadamente al rig principal. Su montaje cinematográfico original completo queda pendiente.

## Mecánicas integradas

Control aéreo exclusivo de esta escena: movimiento con aceleración/frenado, altura, Boost, esquiva con ventana de invulnerabilidad y fijación del objetivo. No reemplaza el controlador terrestre compartido de Surge ni su HUD.

Catorce habilidades configuradas con clip, daño, alcance, recuperación, enfriamiento y ventana de impacto: Homing Attack, combo, Sonic Boom, Homing Shot, Cyclone Kick, Cross Slash, Loop Kick, Spin Slash, Wild Rush, Stomp, Grand Slam, Phantom Rush, Quick Cyloop y Recovery Smash. Hay desplazamiento de ataque, órbitas, descenso de Stomp, proyectiles guiados y golpes múltiples según la habilidad. Las ventanas de contacto se comprueban durante su intervalo, no mediante una única colisión instantánea. Son adaptaciones jugables de prueba, no una reproducción exacta del sistema de Frontiers.

Quick Cyloop consume su medidor y recorre físicamente una órbita con trazo dorado antes de aplicar el efecto. Phantom Rush usa su medidor y un aumento temporal de daño. Las formas modifican modelo, presentación y potencia configurable. La transformación es una secuencia adaptada con poses compatibles, cambio de modelo y VFX; no se afirma disponer de la secuencia original completa de The Final Horizon.

Wyvern tiene patrulla, persecución, salvas, embestida, ataque corporal, aturdimiento, recuperación, fase 2 y derrota. El impacto de misiles devueltos lo aturde. Los proyectiles se reutilizan desde un pool de 48; los ataques de energía, desde otro de 36. Los impactos visuales también se reutilizan. No se generan objetos continuamente para cada ataque.

Parry cambia la dirección del mismo misil; Perfect Parry usa una ventana más breve. El misil regresa, impacta y aplica daño al jefe. Se utilizan regiones de contacto esféricas y comprobaciones del segmento recorrido para reducir pérdidas de impacto a alta velocidad. La arena no pretende aportar colisiones detalladas para cada placa del cuerpo del titán.

Rings: 400 iniciales, consumo base de 1 por segundo de tiempo de combate, penalizaciones configurables, aviso visual de cantidad baja y derrota a cero. Pausa y QTE detienen la simulación pertinente. El QTE permite fallo y reintento; su éxito inicia el remate y la victoria. La música continúa durante el QTE.

La cámara mantiene seguimiento, fijación, FOV de Boost y variaciones para Parry/Cyloop. Tras detectar que se quedaba atrás en desplazamientos rápidos, se añadió la traslación del jugador antes del suavizado del encuadre. El perfil HDRP de la arena usa una capa de volúmenes aislada para conservar exposición y cielo sin depender de ajustes de otros niveles.

## Música y audio

MP3 original proporcionado: `To Wake The Beast Inside Sonic Frontiers Wyvern's Theme.mp3`, 8.209.273 bytes. Copia byte a byte dentro de `Bosses/Wyvern/Audio/Music`; SHA-256 original y copia: `b225f4d138a19c3852bf64cf84b9760bcf940026a9ed32371c264058ec6e876e`.

FFmpeg detectó aproximadamente 341,98 s; Unity importa 342,0473 s, incluyendo diferencias de relleno/decodificación del MP3. Se detectó silencio final de aproximadamente 0,33 s. Se conserva el archivo intacto. El bucle nativo está habilitado; no se presenta como un empalme musical perfectamente continuo o una edición de compases.

Una sola fuente musical 2D, Streaming, inicio al entrar al combate, fade de entrada/salida, pausa, continuación y reinicio único. Las fases y ataques no vuelven a llamar al inicio. La prueba del bucle busca el final del clip y observa su vuelta al principio; no equivale a escuchar manualmente los 342 segundos completos.

AudioMixer independiente de la arena con Music, Voices, SFX, Ambience y UI, controles de volumen y reducción breve de música durante avisos. Ambience queda disponible sin añadir otra música ni inventar un ambiente original.

Se procesaron copias permitidas de bancos locales de Frontiers con vgmstream ya disponible. Se identificaron sonidos de Boost, ataques, Parry, esquiva, transformación, interfaz y daño de Sonic; lanzamiento, propulsión, explosión, aviso, impacto y rugido mecánico de Wyvern. Se importó una vocalización de la voz española (`sa1001`, stream 1). Las otras voces del banco no se presentan como diálogos de combate ya clasificados. No se atribuyen diálogos a Wyvern.

## Controles

| Acción | Teclado y ratón | Mando |
|---|---|---|
| Vuelo | WASD | Stick izquierdo |
| Subir / bajar | Espacio / Ctrl | Botón inferior / derecho |
| Boost | Shift | Pulsar stick izquierdo |
| Cámara libre / fijación | Ratón / Tab | Stick derecho / pulsarlo |
| Combo | Clic izquierdo | Botón izquierdo |
| Parry | Clic derecho | Gatillo izquierdo |
| Esquiva | Alt | Bumper derecho |
| Habilidad seleccionada | E | Botón superior |
| Cambiar habilidad | Coma / punto; 1–0 para las primeras diez | Cruceta izquierda / derecha |
| Quick Cyloop | Q | Gatillo derecho |
| Formas | F1 / F2 / F3 | Cruceta abajo |
| Remate disponible | R | Cruceta arriba |
| Pausa | Esc | Start |
| Panel de pruebas | F10 | Acceso con ratón/teclado |

QTE: Espacio, J y K, o botones inferior, izquierdo y superior del mando. Las indicaciones distinguen dispositivos DualShock compatibles del esquema Xbox. El panel F10 permite reiniciar, restaurar Rings/vida, probar fases y misiles, cargar medidores, seleccionar habilidades, cambiar de forma, probar el QTE y ajustar música/volúmenes.

## Pruebas ejecutadas

Pruebas reales en Unity Play Mode mediante dispositivos virtuales de Input System y llamadas a los mismos componentes usados por el gameplay. No se presenta como una sesión con un mando físico. Se incluye un combate desde 6500 de vida hasta el umbral final, aplicando impactos de habilidades, y se comprueban después remate, derrota y reinicio. Las cifras exactas se conservan en `Logs/WyvernArena_20261130`.

```text
FUNCIONAL | Escena y combate | 
FUNCIONAL | MP3 streaming y duración | 342,0473
FUNCIONAL | Señal PCM musical | pico 0,1847541
FUNCIONAL | Señal PCM efectos y voz | pico 0,4754593
FUNCIONAL | Un Sonic y un Wyvern | 
FUNCIONAL | AudioMixer 5 grupos | 
FUNCIONAL | Rig Sonic animado | huesos cambiados 32
FUNCIONAL | Rig Wyvern animado | huesos cambiados 223
FUNCIONAL | Vuelo por input WASD | desplazamiento 11,48208
FUNCIONAL | Boost por input | 
FUNCIONAL | Ascenso | 
FUNCIONAL | Descenso | 
FUNCIONAL | Vuelo mediante mando virtual | 
FUNCIONAL | Fase 2 sin reinicio musical | 
FUNCIONAL | Parry cambia el mismo misil | 
FUNCIONAL | Misil devuelto golpea Wyvern | 
FUNCIONAL | Perfect Parry | 
FUNCIONAL | Habilidad Homing Attack | impactos 1
FUNCIONAL | Habilidad Combo básico | impactos 1
FUNCIONAL | Habilidad Sonic Boom | impactos 1
FUNCIONAL | Habilidad Homing Shot | impactos 3
FUNCIONAL | Habilidad Cyclone Kick | impactos 1
FUNCIONAL | Habilidad Cross Slash | impactos 4
FUNCIONAL | Habilidad Loop Kick | impactos 1
FUNCIONAL | Habilidad Spin Slash | impactos 1
FUNCIONAL | Habilidad Wild Rush | impactos 1
FUNCIONAL | Habilidad Stomp | impactos 1
FUNCIONAL | Habilidad Grand Slam | impactos 1
FUNCIONAL | Habilidad Phantom Rush | impactos 4
FUNCIONAL | Habilidad Quick Cyloop | impactos 1
FUNCIONAL | Habilidad Recovery Smash | impactos 1
FUNCIONAL | Forma SuperSonic | 
FUNCIONAL | Forma SuperSonic2 | 
FUNCIONAL | Forma CyberSonic | 
FUNCIONAL | Combate desde vida completa hasta fase final | ataques 46 vida 635 rings 313,0233
FUNCIONAL | QTE mantiene música y pausa IA | 
FUNCIONAL | QTE fallido permite continuar | 
FUNCIONAL | Bucle real de la pista | 
FUNCIONAL | Pausa musical | 
FUNCIONAL | Resume musical | 
FUNCIONAL | Remate QTE y victoria | estado Victory paso 3
FUNCIONAL | Fade musical victoria | 
FUNCIONAL | Reinicio limpio | 
FUNCIONAL | Derrota y fin musical | 
FUNCIONAL | Cámara mantiene a Sonic en encuadre | mayor intervalo fuera 0,1503409 s
FUNCIONAL | Consola de prueba | errores 0
FUNCIONAL | Rendimiento medido en Editor | media 119,2829 FPS; peor 361,4234 ms; memoria administrada 841,84375 MB; Game View 920x412; no equivale a build

```

## Límites y trabajo pendiente

- Ajuste artístico fino de materiales, aura, cortes de cámara y VFX respecto al juego original. Los proyectiles y efectos de esta arena son recreaciones simplificadas.
- Balance de las catorce habilidades y de la IA con usuarios, distancias, restricciones y contraataques propios de Frontiers. La prueba automática de fin de combate no sustituye ese balance.
- Remates cinematográficos originales completos, sincronización de las 43 secuencias y asignación semántica/audición individual de todas las voces.
- Validación visual individual de los clips no utilizados y pruebas con mandos físicos.
- Perfil de CPU/GPU y memoria en un ejecutable independiente. El FPS registrado corresponde al Editor y no garantiza 120 FPS sostenidos ni representa una medida de GPU. Los picos de carga se incluyen en la peor duración de fotograma.
- Los recursos del juego y la canción se utilizaron para esta prueba local autorizada; no se preparó una distribución pública.

La arena no modifica Radical Highway, Silver, Sir Lancelot, las escenas definitivas, los controles globales de Sonic ni los archivos de Steam. Los archivos de producción y de prueba de esta tarea están en D.

## Verificación del audio y del entorno de pruebas

La primera lectura de `AudioSource.GetOutputData` debe preparar su búfer: no constituye por sí sola una comprobación de silencio. La prueba final espera antes de volver a leer y obtuvo señal musical y señal de efectos/voz. Referencia: [documentación de Unity](https://docs.unity3d.com/ScriptReference/AudioSource.GetOutputData.html).

Se reconstruyó el mezclador de la arena con la API nativa del Editor instalado, conservando su GUID. La herramienta solo afecta a este mezclador y reconstruye las referencias de la escena de pruebas. El intento intermedio de crear su vista produjo una excepción de Editor que se corrigió antes del pase final; los diagnósticos históricos se conservan en Logs. No se interpreta ese diagnóstico histórico como un fallo actual del runtime.

La automatización utiliza una copia temporal de InputSettings para permitir el teclado virtual aunque Unity pierda el foco. Al terminar, devuelve los ajustes originales y elimina los dispositivos virtuales. El primer pase que dependía del foco no se consideró una validación suficiente del remate; el pase final de arriba completó las tres pulsaciones y alcanzó Victory.

## Estado de los 30 requisitos de prueba

| Nº | Comprobación | Estado |
|---|---|---|
| 1 | Escena abre y comienza el combate | FUNCIONAL |
| 2 | Super Sonic con modelo y texturas | FUNCIONAL |
| 3 | Wyvern completo en escena | FUNCIONAL |
| 4 | Rigs y animación real de ambos | FUNCIONAL |
| 5 | Vuelo | FUNCIONAL |
| 6 | Boost | FUNCIONAL |
| 7 | Homing Attack | FUNCIONAL |
| 8 | Combos | FUNCIONAL |
| 9 | Quick Cyloop | FUNCIONAL |
| 10 | Parry | FUNCIONAL |
| 11 | Perfect Parry | FUNCIONAL |
| 12 | Vuelo de Wyvern | FUNCIONAL |
| 13 | Ataques de Wyvern | PARCIAL: IA básica activa; balance y evaluación individual de todos los ataques pendientes |
| 14 | Lanzamiento de misiles | FUNCIONAL |
| 15 | Seguimiento del misil | FUNCIONAL |
| 16 | Devolución del mismo misil | FUNCIONAL |
| 17 | Explosión e impacto | FUNCIONAL |
| 18 | Daño al jefe | FUNCIONAL |
| 19 | Cambio de fase | FUNCIONAL |
| 20 | Super Sonic 2 | PARCIAL: modelo y potencia jugables; transformación adaptada |
| 21 | Cyber Sonic | PARCIAL: variante y secuencia de prueba; shader/glitch y remate original no reconstruidos fielmente |
| 22 | QTE y remate | FUNCIONAL |
| 23 | Voces y sonidos | PARCIAL: recursos seleccionados activos; catálogo completo de voces sin clasificar |
| 24 | MP3 exacto y señal de reproducción | FUNCIONAL |
| 25 | Música sin reinicio por ataque | FUNCIONAL |
| 26 | Continuidad entre fases | FUNCIONAL |
| 27 | Bucle musical | FUNCIONAL: comprobado buscando el final del clip |
| 28 | Fade al finalizar | FUNCIONAL |
| 29 | Reinicio | FUNCIONAL |
| 30 | Errores críticos nuevos durante el pase | FUNCIONAL: cero errores registrados |

No se marcó como RESTRINGIDO un recurso que pudo procesarse desde las copias permitidas. Las acciones Spin requieren su rig correspondiente; su asignación al rig principal no se considera compatible sin adaptación. Los montajes originales completos de las secuencias siguen PENDIENTES.

El pase final midió aproximadamente 119,28 FPS de promedio en Editor, Game View de 920×412, con un peor fotograma de 361,42 ms y unos 841,84 MB de memoria administrada. Esta última cifra incluye el entorno de Editor; no representa memoria total del ejecutable ni memoria de GPU. No se certifican 120 FPS sostenidos a 1080p.

### Diagnóstico de salida mezclada

```text
Listener pause=False volume=1 listeners=1
Editor mute=False focused=False rate=48000
Source playing=True mute=False volume=0,52 pitch=1 clip=To Wake The Beast Inside Sonic Frontiers Wyvern's Theme (UnityEngine.AudioClip) load=Loaded time=118,912
Master dB=-3
Music dB=0
Voices dB=0
SFX dB=0
Ambience dB=0
UI dB=0
DSP avance=0,298666666667032 música PCM=0,4767777
SOURCE To Wake The Beast Inside Sonic Frontiers Wyvern's Theme PCM=0,4767777
SOURCE voice PCM=0,001035801
SOURCE explosion PCM=0,366277
SOURCE explosion PCM=0,42904
SOURCE explosion PCM=0,496433
SOURCE boost PCM=0,1702469
PCM sin mixer=0,4580603
PCM reconectado=0,3656342
SALIDA FINAL PCM=0,2898632

```


## Revisión solicitada: HUD nativo, puñetazos y agarre del misil

Esta revisión sustituye el HUD de cajas del prototipo por una copia de `Assets/Source/Prefabs/UI/StageHUD/HUD.prefab`. Conserva sus gráficos, tipografías y colocación para Tiempo, Puntuación, Anillos y Energía de Boost. Se conectaron a la arena mediante `WyvernSurgeHUD`; se retiraron únicamente de la copia los controladores que requieren inyección del personaje terrestre. No se modificó el prefab compartido. El HUD genérico de depuración queda detrás de F10, y el jefe conserva un indicador pequeño.

El Boost dispone ahora de energía real en esta arena: comienza lleno, consume 18 unidades/s y recupera 12/s, configurables en el controlador de vuelo. La barra nativa representa ese valor. No cambia el Boost de los otros niveles.

Los golpes normales alternan `combo_punch01` y `combo_punch02`, reinician el clip cuando corresponde, orientan y acercan a Sonic al objetivo y confirman el daño dentro de la ventana de contacto de la mano. Ya no basta estar a la distancia amplia del prototipo para un puñetazo.

El Parry ahora tiene agarre y lanzamiento: el mismo misil pasa al estado Held, sigue el hueso Hand_R durante la pose, deja de propulsarse mientras está sujeto y se libera con un gesto de ataque. Vuelve hacia Wyvern con su trayectoria real. El jugador está protegido durante esa breve secuencia; reiniciar la cancela y limpia el misil. Es una adaptación con clips compatibles existentes; no se afirma haber reconstruido exactamente la cinemática de Frontiers.

Wyvern continúa desplazándose durante las reacciones, la recuperación y la preparación de misiles. Los golpes pesados normales ya no renuevan un aturdimiento de cinco segundos con cada impacto. El aturdimiento de contraataques tiene duración limitada y un intervalo antes de repetirse.

Se revisaron muestras temporales de los cuatro videos, de aproximadamente 10,13 / 21,40 / 39,87 / 55,60 segundos, incluidos sus tramos finales. Los fotogramas de referencia se conservaron en Logs/WyvernRevision_20261201. No se incorporaron como video al juego ni se reemplazó la arena por el escenario del video.

### Pruebas ejecutadas en Unity Play Mode para esta revisión

```text
FUNCIONAL | HUD original presente y conectado | 
FUNCIONAL | Wyvern sigue desplazándose al reaccionar | 
FUNCIONAL | Recupera vuelo sin atasco de aturdimiento | 
FUNCIONAL | Puñetazo animado aplica daño | 
FUNCIONAL | Segundo puñetazo reinicia y alterna clip | 
FUNCIONAL | Parry agarra el misil | 
FUNCIONAL | Agarre protegido de daño | 
FUNCIONAL | Misil acompaña la mano | 
FUNCIONAL | Lanza el mismo misil | 
FUNCIONAL | Misil lanzado impacta Wyvern | 
FUNCIONAL | Barra de Boost refleja consumo | 
FUNCIONAL | Reinicio restituye HUD y control | 
FUNCIONAL | Música conservada | 
FUNCIONAL | Sin errores nuevos | errores=0

```

Estas son 14 comprobaciones específicas de la revisión. El pase completo anterior de 47 comprobaciones corresponde a la versión previa; no se presenta como una nueva certificación completa posterior a estos cambios. Se conservan pendientes el acabado artístico, las cinemáticas originales completas y el balance global de la batalla.


## Revisión 2026-12-01: ojos, combo continuo, efectos recuperados y QTE de PC

Escena modificada: `Assets/SonicXInfinite/Tests/SuperSonic_Wyvern_Arena.unity`, GUID conservado `b6ace5747fd8cc249b0d2cc5aad770eb`. Cambios limitados al módulo de pruebas Wyvern/Super Sonic. No se editaron los niveles definitivos, Steam ni los Blender originales. Archivos de producción, copias de estudio, conversiones y registros guardados en D; sin respaldos masivos.

### Ojos y controles

Las UV de los materiales eyeL/eyeR salen de 0–1. El muestreo Repeat repetía el iris: se cambió a Clamp en sus texturas. Se corrigió además la selección de material de los ojos Cyber, que antes podía elegir una textura corporal por contener «cyb» en el nombre. Super Sonic usa su iris rojo y las variantes SS2/Cyber el cian, con una sola representación visible por forma. Se comprobó mediante capturas frontales reales de las tres formas.

Mantener clic izquierdo (o botón oeste del mando) encadena puño izquierdo/derecho, golpe doble y patada con clips existentes. La cadena utiliza aceleración de reproducción 1,55, búfer de entrada y ventanas de contacto de manos; soltar termina la cadena. El último pase registró siete impactos durante 2,8 segundos. No se cambió el controlador terrestre de Surge ni su HUD compartido.

Los QTE de PC utilizan X → clic izquierdo → X. Space/J/K ya no los resuelven. Se reconstruyó un aviso circular de tiempo en Unity; no es una extracción de la interfaz original. Se vincularon tres derivados de los clips originales `dragon01_finish_qte01_start`, `miss` y `success`, eliminando desplazamiento cinematográfico raíz de Sonic para que la arena controle su posición. Wyvern utiliza sus estados correspondientes. El montaje completo original con sus cámaras y desplazamientos de evento sigue pendiente; estos clips no equivalen a importar toda la cinemática.

### Recursos encontrados, importados e integrados

- **ENCONTRADO:** inventario de 905 archivos de definición CEMT en las bibliotecas locales preparadas de Super Sonic, SS2, Cyber y dragon01. Esto no significa 905 efectos únicos ni 905 efectos reproducibles en Unity. Sus referencias están en `OriginalEffects/EmitterReferences.json` y agrupadas por familias en `OriginalEffects/SkillReferences.json`.
- **IMPORTADO:** 95 texturas 2D PNG convertidas desde referencias DDS recuperables, incluidas aura, golpes, luces, líneas, ondas, estelas y patrones. De 98 referencias DDS localizadas, tres son texturas volumétricas pendientes. Se estudió una copia de EffectCommon.pac sin modificar la instalación.
- **INTEGRADO:** materiales HDRP/Unlit aditivos con esas texturas para aura, Boost, puños, impactos, Parry, Cyloop y poderes. Las 14 habilidades cuentan con selección de material de impacto; Sonic Boom tiene una malla creciente reconstruida, Homing Shot un destello y Cross Slash dos cortes. Se reutilizan pools y componentes existentes.
- **RECREACIÓN:** emisores Particle System, malla creciente, hitboxes, seguimiento de proyectiles y aviso QTE son adaptaciones Unity. No se ejecutan nativamente CEMT/EFFDB ni los shaders de Hedgehog Engine. Las texturas normales, máscaras y campos vectoriales requieren su interpretación; no se han aplicado indiscriminadamente como sprites.
- **ANIMACIONES:** se conserva la biblioteca previa de 219 clips de Sonic (170 primarios, 6 de Spin y 43 de escenas), sin afirmar que los 219 estén activos en gameplay. Los tres estados de remate derivados se añadieron al controlador existente. Se conservan los 89 clips previamente importados de Wyvern.
- **AUDIO CONSERVADO:** MP3 suministrado, mezcla, voz y efectos ya integrados. Ningún cambio de ataque reinicia la música; continuó durante el QTE. No se añadieron nuevas voces sin clasificar.

Durante la revisión se detectó un Homing Shot sin impacto en una prueba móvil. Se mejoró el giro cerca del objetivo para evitar órbitas de radio excesivo y se volvió a ejecutar la batería: registró tres impactos. Los proyectiles conservan trayectorias y detección de contacto reales.

### Pruebas ejecutadas en Play Mode

Último pase específico: 46 comprobaciones; 0 pendientes. Pruebas automatizadas con teclado y ratón virtuales del Input System sobre la escena real, más inspección visual de las capturas. No sustituyen una evaluación manual completa con mando ni certifican equilibrio o rendimiento de una compilación.

```text
FUNCIONAL | 95 texturas originales recuperadas | 
FUNCIONAL | Emisores recuperados conectados | 
FUNCIONAL | Ojos sin repetición SuperSonic | 
FUNCIONAL | Ojos sin repetición SuperSonic2 | 
FUNCIONAL | Ojos sin repetición CyberSonic | 
FUNCIONAL | Combo continuo manteniendo clic | impactos=7
FUNCIONAL | Soltar clic detiene la cadena | 
FUNCIONAL | Activación y recuperación HomingAttack | 
FUNCIONAL | Impacto válido HomingAttack | impactos=1
FUNCIONAL | Activación y recuperación Combo | 
FUNCIONAL | Impacto válido Combo | impactos=1
FUNCIONAL | Activación y recuperación SonicBoom | 
FUNCIONAL | Impacto válido SonicBoom | impactos=1
FUNCIONAL | Activación y recuperación HomingShot | 
FUNCIONAL | Impacto válido HomingShot | impactos=3
FUNCIONAL | Activación y recuperación CycloneKick | 
FUNCIONAL | Impacto válido CycloneKick | impactos=1
FUNCIONAL | Activación y recuperación CrossSlash | 
FUNCIONAL | Impacto válido CrossSlash | impactos=4
FUNCIONAL | Activación y recuperación LoopKick | 
FUNCIONAL | Impacto válido LoopKick | impactos=1
FUNCIONAL | Activación y recuperación SpinSlash | 
FUNCIONAL | Impacto válido SpinSlash | impactos=1
FUNCIONAL | Activación y recuperación WildRush | 
FUNCIONAL | Impacto válido WildRush | impactos=1
FUNCIONAL | Activación y recuperación Stomp | 
FUNCIONAL | Impacto válido Stomp | impactos=1
FUNCIONAL | Activación y recuperación GrandSlam | 
FUNCIONAL | Impacto válido GrandSlam | impactos=1
FUNCIONAL | Activación y recuperación PhantomRush | 
FUNCIONAL | Impacto válido PhantomRush | impactos=2
FUNCIONAL | Activación y recuperación QuickCyloop | 
FUNCIONAL | Impacto válido QuickCyloop | impactos=1
FUNCIONAL | Activación y recuperación RecoverySmash | 
FUNCIONAL | Impacto válido RecoverySmash | impactos=1
FUNCIONAL | Wyvern continúa moviéndose | 
FUNCIONAL | Parry conserva agarre del misil | 
FUNCIONAL | Parry devuelve misil contra Wyvern | 
FUNCIONAL | QTE ignora Space J K | 
FUNCIONAL | QTE X | 
FUNCIONAL | QTE clic | 
FUNCIONAL | Pose original de evento disponible | 
FUNCIONAL | Música continúa en QTE | 
FUNCIONAL | X clic X completa remate | 
FUNCIONAL | Reinicio devuelve control | 
FUNCIONAL | Sin errores nuevos | errores=0
```

Evidencias: `Logs/WyvernAbilities_20261201/Ojos_SuperSonic.png`, `Ojos_SuperSonic2.png`, `Ojos_CyberSonic.png`, `QTE_X_clic.png`, `checks.txt` y `done.txt`. Los tres videos adjuntos se revisaron mediante muestras temporales de toda su duración, incluido el tramo final del tercero (53,33 s). No se afirma inspección de cada fotograma individual.

### Pendientes y límites

La fidelidad completa de todos los efectos, deformaciones especiales, shaders, distorsiones, cámaras y secuencias del juego original permanece parcial. Importar texturas no recupera automáticamente su lógica de motor. No se declaran integrados todos los efectos originales ni todas las variantes de QTE. Los archivos CEMT restantes y tres texturas 3D están inventariados para futuras adaptaciones. Los modelos especiales de puños, patadas y aura se identificaron, pero todavía no se convierten ni se presentan como integrados.

No se midieron de nuevo CPU/GPU o FPS en esta revisión; el límite de 120 se conserva y no implica alcanzarlo. Se preservan HUD nativo, música, Parry con agarre/lanzamiento, misiles, transformaciones y movimiento de Wyvern. No se incorporan estos recursos a una distribución pública.

## Arena ampliada y HUD dorado — 2026-12-01

Ver Revision_Arena_HUD_20261201.md: HUD RGBA animado, reglas de prueba, escenario 4000 × 4000, vuelo del jefe, revisión Blender y 36 comprobaciones en Play Mode. Incluye limitaciones y procedencia real del PNG recibido.


## Cinemáticas originales de Wyvern — 2 de diciembre de 2026

Se preparó y abrió en Blender `Production/WyvernCinematics/Wyvern_SegundaFase_y_Remate.blend`, con la segunda fase bo2140 y la rama de éxito del remate. Ambas completaron una vuelta de revisión; el remate se reprodujo lentamente. Hay 1.287 fotogramas evaluados sin matrices óseas no finitas. El acabado de efectos y sonido, y el director de reproducción dentro de Unity, permanecen pendientes. La arena no activa automáticamente estos montajes. Ver `Cinematicas_Wyvern_20261202.md` para las pruebas y limitaciones reales.
