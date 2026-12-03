# jefe — ajustes de cinemática, salida y rejilla (13/11/2026)

Trabajo guardado en el proyecto `D:\SurgeEngine-main\SurgeEngine-main`, escena existente `jefe`. Esta actualización sustituye el comportamiento anterior de transición inmediata y fuego visible descrito en el informe de integración 3D. Todo lo generado por esta tarea está en D.

## Cambios

- Desactivados 210 renderers de fuego/humo del montaje ev430. No se borraron los recursos fuente ni se alteró la lava del mapa.
- Añadida una estela de energía celeste breve y limitada a 48 partículas que acompaña al Sonic cinematográfico. Se conserva el destello de telequinesis de Silver. Los efectos se detienen con la introducción.
- Al terminar los 16 segundos se muestra negro completo durante 0,15 s usando tiempo no escalado. El jugador sigue bloqueado y protegido durante ese intervalo. Después se recuperan cámara, HUD y control, y empieza la carrera. Se retiró el movimiento de cámara de los últimos 0,55 s hacia gameplay, sustituido por este corte breve solicitado.
- Salida centrada en el asfalto: SpawnPoint (15,09; -0,025; -0,99), orientación a lo largo de la recta (-X), sin el ángulo lateral previo. Se conserva el sector de salida existente; no se copió una posición de cámara de la captura como si fuese un punto del jugador.
- Sonic recibe velocidad de salida de 50 m/s, igual al topSpeed normal existente de PhysicsConfig. La carrera automática mantiene esa velocidad y respeta el Boost nativo, el salto, el daño y las demás máquinas de estado. No se modificaron los valores globales de física ni BoostConfig.
- Desactivado el grupo de 7873 segmentos Silver Invisible Road Boundaries. Ya no participan en las colisiones. Se retiró de SilverChaseRun el guiado y frenado que dependían de esos colliders.
- El guiado se realiza con puntos del eje de esta recta, modificando la dirección de entrada nativa. No teletransporta al Rigidbody ni mueve el escenario. El ancho disponible se reduce suavemente antes de la rejilla y vuelve a ampliarse al salir.
- Reparada la colisión del tramo de rejilla indicado, entre X=-249 y X=-332, ancho de 9,15 m centrado en Z=-0,99. Un soporte horizontal continuo sigue las alturas del suelo existente y sustituye 15 colliders pequeños de piezas metálicas. No tiene renderer, paredes laterales ni superficie sobre la lava fuera de la pasarela. Está en la capa Default, como el asfalto y dentro de la máscara original de detección de suelo.
- Apartado al lateral un coche decorativo que bloqueaba el eje justo antes de la rejilla. Conserva su modelo y comportamiento; no se eliminó el tráfico del resto de la escena.

## Pruebas reales y evidencia

Registros y capturas: `Logs/SilverRoute_20261113/`. Copia dirigida de jefe y tres scripts previos en `Before`; no se hizo copia masiva ni ZIP.

Se ejecutó Play Mode con la cinemática completa, entrega de control, cruce de rejilla y reinicio nativo mediante Life.DieFromFall. En `Centro_validado` se conserva el ciclo con recorrido centrado: la primera pasada cruzó la rejilla con velocidad constante de 50 m/s; las 13 muestras del tramo registraron FStateGround y altura del centro de Sonic entre 0,935 y 1,012 m. La segunda pasada utilizó la entrada nativa de Boost antes de la rejilla y también llegó al asfalto posterior sin caer. El teclado virtual de prueba no modifica los bindings guardados y se retira al finalizar.

Negros medidos en ese ciclo: 0,15345 y 0,15429 segundos. La captura `black_1.png` muestra negro completo, sin HUD superpuesto. Los registros durante la cinemática muestran input bloqueado, paredes activas=0 y fuego visible=0. Al salir se registró velocidad=50 y control recuperado.

La primera prueba detectó que el soporte había quedado en la capa Collision, excluida por la máscara de suelo del motor; Sonic cayó en ese intento. Se corrigió a Default y se repitieron los recorridos anteriores satisfactoriamente. Ese intento fallido se conserva en `Primer_intento`, separado de la evidencia validada. No se presenta como una prueba superada.

Último ciclo de giro lateral ejecutado después de afinar el margen de la guía: entrada D mantenida durante la pasada normal y A + Boost durante la segunda. Ambas atravesaron la rejilla y llegaron al asfalto posterior. Las 13 muestras normales permanecieron en FStateGround a 50 m/s, Y entre 0,935 y 1,012 m; las 9 muestras con Boost permanecieron en FStateGround a 74,24–75,18 m/s, Y entre 0,935 y 1,011 m. El Boost conserva los límites y comportamiento preexistentes, sin modificar su configuración global. Negro medido en este último ciclo: 0,15138 y 0,15168 s. Errores/excepciones registrados: ninguno. La guía reduce su semiancho a 2,5 m antes de la rejilla para dejar margen al girar a alta velocidad; el suelo físico conserva los 9,15 m del ancho de la pasarela. En Lateral_previo se conserva la pasada anterior que motivó ampliar ese margen.

## Alcance

No se editaron otras escenas, Radical Highway, Shadow, música o controles globales. Se mantuvieron los GUID existentes. Las pruebas cubren este inicio y la sección de rejilla señalada; no certifican una partida completa hasta resultados ni todos los saltos y rutas del mapa. No se certifica rendimiento de 120 FPS.


