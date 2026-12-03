# RevisiÃ³n de arena Wyvern y HUD dorado â€” 2026-12-01

Proyecto verificado: D:/SurgeEngine-main/SurgeEngine-main; Unity 6000.4.8f1, HDRP. Escena existente: Assets/SonicXInfinite/Tests/SuperSonic_Wyvern_Arena.unity. Se conserva su GUID b6ace5747fd8cc249b0d2cc5aad770eb. No se modificaron niveles definitivos, Steam ni archivos Blender originales. Todo el trabajo producido se guarda en D, sin ZIP ni respaldos masivos.

## HUD y procedencia

Se recibiÃ³ un PNG de 640 Ã— 360. El GIF Â«Gemini_Generated_Gif_c2s4qcc2s4qcc2s4 (1).gifÂ» no se localizÃ³ en los sitios revisados. Por tanto, no se afirma haber leÃ­do su nÃºmero de fotogramas ni extraÃ­do cuadros de ese GIF. Se preservÃ³ el PNG recibido en Logs/WyvernExpansion_20261201/HUD_referencia_recibida.png.

Se retirÃ³ el fondo blanco mediante mÃ¡scara conectada al borde y limpieza de blancos perifÃ©ricos, preservando las letras internas. Los PNG finales contienen alfa real. Se recortÃ³ el lienzo Ãºtil a 600 Ã— 147. Se prepararon cabeza, parte visible del anillo, regiÃ³n del contador y marco de barra desde el grÃ¡fico; su separaciÃ³n son particiones del montaje plano, no reconstrucciÃ³n de las superficies ocultas. Hay ademÃ¡s una variante completa del anillo reconstruida. El montaje visible conserva las partes originales del anillo para mantener su aspecto. El relleno, los reflejos, los destellos y los detalles cian tienen capas originales adicionales.

Se crearon 24 cuadros nuevos numerados SuperSonicHUD_0001.png a SuperSonicHUD_0024.png para un ciclo de 24 FPS. Son destellos, pulso y barrido creados para esta integraciÃ³n. Se importaron como Sprites RGBA sin compresiÃ³n ni mipmaps, con un AnimationClip y Animator reales. No es un VideoPlayer. El relleno de Boost es una Image Filled independiente y el nÃºmero de anillos utiliza TMP. La interfaz usa CanvasScaler de referencia 1920 Ã— 1080. Se comprobÃ³ visualmente en Game View libre y Full HD; la captura final tiene 1920 Ã— 1080 pÃ­xeles. No se afirma una baterÃ­a de todas las resoluciones o dispositivos.

La copia del HUD anterior conserva Tiempo y PuntuaciÃ³n. Se ocultan exclusivamente sus secciones antiguas de anillos/Boost dentro de esta arena. No se modificÃ³ el prefab compartido de Surge.

## Reglas y escenario

- InfiniteBoost=true. EnergÃ­a fija en 100, barra llena, sin agotamiento ni penalizaciÃ³n en anillos. Se conserva la modalidad finita con drenaje/recuperaciÃ³n configurables.
- SuperSonicInvulnerable=true. Los impactos pueden generar efectos y reacciÃ³n, pero no descuentan anillos; tampoco interrumpen una animaciÃ³n de ataque en curso. No hay un nuevo sistema de HP de Sonic.
- 300 anillos; 0,05 por segundo de combate, equivalente a uno cada 20 segundos. InfiniteRings=false. Penalizaciones de misil/cuerpo=0. endBattleAtZeroRings=false en pruebas, con opciÃ³n de finalizar al llegar a cero.
- Suelo plano de 4000 Ã— 4000; altura mÃ¡xima de vuelo 1500; lÃ­mites duros de seguridad mÃ¡s zona de frenado de 140 unidades. No se aÃ±adieron obstÃ¡culos.
- Vuelo normal 90, Boost 240, aceleraciÃ³n 180 y frenado 120, configurables. Son ajustes de esta arena y no de Sonic terrestre.
- Wyvern: velocidad base 80, recorridos suaves de radio configurable 600 y variaciÃ³n de altura entre lÃ­mites 70â€“1300. Trayectoria relativa de frecuencias distintas, cambios amplios, aceleraciÃ³n amortiguada, preparaciÃ³n de misiles, embestidas y recuperaciÃ³n. Se conserva la animaciÃ³n esquelÃ©tica original del cuerpo; no se reemplaza por un modelo rÃ­gido.
- Los golpes se aproximan a velocidad compatible con el nuevo vuelo, conservan detecciÃ³n de contacto y la limitaciÃ³n para iniciar una aproximaciÃ³n cercana. Se corrigiÃ³ la pÃ©rdida del combo cuando el jefe aceleraba durante la embestida.
- La cÃ¡mara fÃ­sica tiene modos dinÃ¡micos de vuelo, persecuciÃ³n, ataque, Parry, Cyloop y QTE, con distancia/FOV suavizados. Incluye comprobaciÃ³n esfÃ©rica de obstÃ¡culos entre foco y posiciÃ³n deseada. No se crearon cÃ¡maras activas compitiendo.

El panel F10 permite cambiar Boost infinito, invulnerabilidad, anillos infinitos, consumo, finalizaciÃ³n al quedar sin anillos, velocidad del jefe y reposiciÃ³n, ademÃ¡s de las opciones de misiles, habilidades, formas, QTE, mÃºsica y reinicio existentes.

## Video, modelos y animaciones

El video local dura 3:59,23. Se revisaron muestras de toda su duraciÃ³n a un fotograma por segundo y un tramo adicional de QTE a cuatro por segundo (163â€“170 s). Las referencias estÃ¡n organizadas en Logs/WyvernExpansion_20261201/Referencias. No se afirma inspecciÃ³n individual de todos los cuadros ni se usa el video como cinemÃ¡tica de Unity. Se observaron persecuciones, acercamientos de cÃ¡mara, energÃ­a circular, Parry y QTE; la arena plana sigue siendo una adaptaciÃ³n y no reproduce el paisaje original del video.

Blender 4.2.23 inspeccionÃ³ los FBX existentes: Sonic tiene 182 huesos, 18.879 vÃ©rtices y 128 grupos; Wyvern 340 huesos, 126.892 vÃ©rtices y 237 grupos. No se encontraron vÃ©rtices sin grupo ni valores no finitos en los modelos comprobados. Sonic dispone de huesos faciales y no de Shape Keys en este FBX. Se conservÃ³ el Clamp de ojos ya corregido. Se muestrearon inicio, medio y final de combo_punch01, justparry, move01_loop y attack_counter01. Las escalas de Wyvern permanecen prÃ³ximas a uno y no se encontraron matrices de pose no finitas; Sonic contiene variaciones de escala originales, que no se eliminaron indiscriminadamente.

Se verificaron 170 FBX primarios, 6 Spin y 43 de escenas de Sonic (219 total), mÃ¡s 89 de Wyvern. Se conectaron variantes disponibles de vuelo lateral/atrÃ¡s y Boost lateral. No se crearon clips de acciÃ³n vacÃ­os ni se reexportaron los rigs sin necesidad. Los informes Blender estÃ¡n en blender_audit.json y blender_motion_check.json. Estos muestreos no certifican todos los fotogramas de los 308 clips.

## Audio

Se conservÃ³ el MP3 proporcionado, su reproducciÃ³n continua, mezcla, bucle y fades. Se aÃ±adieron nueve WAV decodificados de la biblioteca ACB accesible del original sobre archivos de destino en D: homing, homingCharge, energyThrow, kickImpact, rapidCombo, cyclone, stompLand, perfectParry y catch. El manifiesto audio_added.json identifica los streams 188, 152, 157, 170, 173, 174, 211, 4 y 10 y el banco de procedencia. Algunos streams corresponden a varias etiquetas del banco; su asignaciÃ³n a habilidades de Unity es una adaptaciÃ³n. Los proyectiles emiten el sonido al liberarse. Se conserva el pool de AudioSources y la voz ya integrada; no se afirma haber incorporado todas las voces del juego.

## Play Mode: Ãºltimo pase

36 comprobaciones especÃ­ficas, 0 pendientes en ese pase. Teclado/ratÃ³n virtuales del Input System, ejecutados sobre la escena real. Se repitieron las comprobaciones tras corregir la duplicaciÃ³n visual del HUD y el seguimiento del combo. El teclado de prueba mantiene explÃ­citamente el estado durante los seis segundos para que un cambio de foco del escritorio no simule soltar Boost. La prueba de mÃºsica compara continuidad desde el mismo reinicio.

```text
FUNCIONAL | HUD dorado Ãºnico | 
FUNCIONAL | HUD TMP y relleno independiente | 
FUNCIONAL | Brillos animados 24 FPS | 
FUNCIONAL | Anillos y Boost anteriores ocultos | 
FUNCIONAL | Tiempo y puntuaciÃ³n conservados | 
FUNCIONAL | Valores iniciales solicitados | 
FUNCIONAL | Arena 4000 y altura 1500 | 
FUNCIONAL | Boost infinito sostenido | activo=True mÃ­nimo=100 HUD=1
FUNCIONAL | Vuelo rÃ¡pido libre | distancia=1278,804
FUNCIONAL | DesaceleraciÃ³n suave | 
FUNCIONAL | Consumo real de un anillo cada 20 s | consumo=1,008331
FUNCIONAL | Wyvern recorre distancias amplias | trayecto=1523,082
FUNCIONAL | Invulnerable sin pÃ©rdida por golpes | 
FUNCIONAL | Misil sin pÃ©rdida de anillos | 
FUNCIONAL | Anillos infinitos no consumen | 
FUNCIONAL | Boost finito sigue configurable | 
FUNCIONAL | Restaurar Boost infinito | 
FUNCIONAL | Misil corrige direcciÃ³n hacia Sonic | 
FUNCIONAL | Parry agarra misil | 
FUNCIONAL | Parry devuelve e impacta Wyvern | 
FUNCIONAL | CÃ¡mara fuera de la cabeza durante combo | distancia mÃ­nima=33,99999
FUNCIONAL | Combo continuo contra Wyvern mÃ³vil | impactos=8
FUNCIONAL | TransformaciÃ³n SuperSonic | 
FUNCIONAL | Ojos Clamp SuperSonic | 
FUNCIONAL | TransformaciÃ³n SuperSonic2 | 
FUNCIONAL | Ojos Clamp SuperSonic2 | 
FUNCIONAL | TransformaciÃ³n CyberSonic | 
FUNCIONAL | Ojos Clamp CyberSonic | 
FUNCIONAL | MÃºsica continua | 
FUNCIONAL | Sonidos de acciones disponibles | 
FUNCIONAL | QTE X clic X y victoria | 
FUNCIONAL | Puede continuar sin anillos en pruebas | 
FUNCIONAL | FinalizaciÃ³n por anillos configurable | 
FUNCIONAL | Reinicio conserva reglas y HUD | 
FUNCIONAL | CÃ¡mara mantiene a Sonic | fuera=0,09132411
FUNCIONAL | Sin errores crÃ­ticos | errores=0
```

Capturas: HUD_Arena_ampliada.png y HUD_1920x1080.png. Las mediciones de rendimiento corresponden al pase automatizado en Editor, con la resolución que indica el registro:

Editor FPS medio=118,9835; peor cuadro ms=214,9774; memoria administrada MB=836,83203125; pantalla=920x412

La media cercana a 120 no garantiza 120 estables. El peor cuadro incluye transiciones/calentamiento; no se obtuvo un perfil separado de CPU/GPU ni rendimiento de una compilaciÃ³n Full HD. No se presenta esa media como resultado medido a 1920 Ã— 1080.

## Estado y lÃ­mites

FUNCIONAL: HUD animado y contador, reglas infinitas/configurables, consumo lento real, invulnerabilidad, vuelo/Boost/frenado, movimiento amplio del jefe, misiles y devoluciÃ³n, combo, formas, QTE, mÃºsica y reinicio comprobados en el pase indicado.

PARCIAL: fidelidad cinematogrÃ¡fica completa, expresiones de todos los clips, todos los ataques especiales originales y sus montajes de cÃ¡mara. Se conservan las limitaciones de los efectos CEMT/EFFDB y shaders especÃ­ficos ya documentadas; no se declara portado todo el motor original. Las colisiones de la demostraciÃ³n no equivalen a reproducir cada hitbox nativa de todas las piezas de Wyvern.

PENDIENTE: GIF original ausente; importaciÃ³n nativa de efectos todavÃ­a incompatibles; todas las secuencias cinematogrÃ¡ficas originales, clasificaciÃ³n de las voces restantes, evaluaciÃ³n manual prolongada y perfil CPU/GPU en build. No se incorporan recursos propietarios a una distribuciÃ³n pÃºblica.

Controles: WASD, Espacio subir, Ctrl bajar, Shift Boost, Tab lock-on; clic combo continuo; clic derecho Parry; E habilidad seleccionada, Q Cyloop, R remate; F1/F2/F3 transformaciones; F10 depuraciÃ³n. Con lock-on y sin direcciÃ³n, Boost persigue al objetivo en 3D. Tab permite vuelo libre sin orientaciÃ³n al jefe.


## Corrección adicional de cámara cercana y materiales

Una captura de combate descubrió que comprobar solamente el punto del controlador dentro del viewport no detectaba que el modelo de Wyvern tapaba a Sonic. Se corrigió antes de terminar: el radio anterior de contacto de 5 no correspondía a la geometría real. Blender midió 18.319 vértices de la familia Head: percentil 95 a 18,109 unidades y máximo a 31,938, a la escala de 140 unidades de esta arena. Se configuró contacto a 20 y protección de cámara a 34. El vuelo normal mantiene separación de la cabeza; combo y remate terminan en la superficie. Cyloop se ajusta al nuevo radio. La cámara se coloca en el hemisferio exterior y mantiene el encuadre de Sonic durante ataques, Parry y QTE. La distancia se comprueba al terminar el frame, después de LateUpdate. Se desactivó Motion Blur y se usó SMAA en esta cámara para evitar estelas de reproyección durante los acercamientos.

Se volvió a ejecutar la batería: 36 comprobaciones funcionales, incluidos el margen de cámara y ocho impactos de combo. La captura Combate_cercano_corregido.png muestra al personaje delante del jefe. No se afirma que esta envolvente reproduzca todas las colisiones nativas o evite cada posible solapamiento con cola/alas en vuelo libre.

También se corrigió la interpretación de las texturas de partículas: varias referencias recuperadas contienen mapas empaquetados y no son sprites de color directos. Para no dibujar sus canales como cuadrados, los emisores de esta adaptación utilizan el glow monocromo recuperado ef_c01_com_glow_alpha01. Los materiales por habilidad, colores, formas geométricas y temporizaciones se conservan, pero las demás texturas inventariadas requieren reconstruir sus shaders. No se presenta la colección de 95 imágenes como 95 efectos completos ya integrados.
