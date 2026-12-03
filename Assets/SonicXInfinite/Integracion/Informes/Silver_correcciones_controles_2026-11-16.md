# Silver: taxi, controles laterales y rejilla

Proyecto: D:\SurgeEngine-main\SurgeEngine-main. Única escena editada: Assets/Source/Scenes/Stages/jefe.unity.

## Cambios

- Se oculta la representación cinematográfica de Sonic únicamente en el corte de cámara 07, fotogramas 421–450 del montaje ev430. Se mantiene la visibilidad original en los otros cortes. No se borró el personaje ni su rig. La representación de gameplay continúa oculta durante la introducción.
- Primer ataque jugable: un taxi del prefab existente bsl_nl6_obj_presscars_08, una elevación y un lanzamiento. Los patrones posteriores conservan sus formaciones. La dirección del proyectil parte de la posición real del vehículo elevado.
- Baño verde-cian transparente en la carrocería de los coches afectados, junto con el contorno ya existente. Material HDRP propio y capa de malla sin collider; los materiales base se conservan. Se aplica selectivamente a coches controlados y en los intervalos correspondientes de la cinemática. Es una reconstrucción Unity, no el shader original recuperado.
- Q/E siguen utilizando FStateQuickstep y los bindings originales. La guía de esta batalla reconoce ese estado, mantiene la velocidad longitudinal y conserva el desplazamiento lateral al terminar, en lugar de devolver a Sonic al centro. El límite lateral depende del ancho de la carretera. A/D ajustan el carril a 3,5 m/s, más suavemente que la esquiva rápida.
- Se suavizan los datos de guía, sin mover la carretera. En la rejilla inicial se fijaron 39 puntos sobre su eje real Z=-0,99. El pequeño desnivel del collider auxiliar propio se aplanó a Y=-0,025; se conservan su ancho y los colliders originales ya desactivados por la reparación anterior. No se añadieron paredes invisibles.
- La grabación 20261117-0227-38.0805465.mp4 se pudo decodificar y revisar: muestra una vista lateral durante la formación de vehículos y el color de telequinesis sobre toda la carrocería. Se añade una cámara de render temporal para las fases Platforms/Vulnerable, con transición de 0,5 s, encuadre según personajes/vehículos cercanos y comprobación de obstáculos. Si los personajes se separan más de 34 m vuelve la vista normal; puede regresar a la lateral al acercarse a menos de 26 m, evitando un encuadre excesivamente lejano. La cámara nativa sigue actualizando las direcciones de entrada, por lo que Q/E no se invierten por la vista lateral. Solo una cámara de gameplay renderiza a la vez. No se reemplazó el controlador general ni se forzó un modo físico 2D.

## Pruebas ejecutadas

Evidencia nueva en Logs/SilverCorrecciones_20261116. Copia dirigida anterior en Antes, sin ZIP ni respaldo masivo.

- Introducción completa en Play Mode: plano del taxi sin el Sonic pequeño; se conserva el plano siguiente de Sonic corriendo. Capturas taxi_sin_sonic.png y sonic_plano_correcto.png.
- Pruebas automatizadas de entradas del Input System original: Q, E, D y A a velocidad normal y con Boost. Se observaron estados FStateQuickstep, unos 2,7–2,9 m de desplazamiento y mantenimiento del carril después de la esquiva. No se escribieron posiciones ni velocidades desde la prueba.
- Cruce de rejilla normal, con Boost y sin entrada lateral: sin muerte ni caída. Prueba recta: 29 muestras, Z entre -0,9913 y -0,9860; todas en FStateGround. Y del centro de Sonic entre 0,975 y 1,0125. Las otras dos pruebas incluyeron cambios laterales, sin abandonar la superficie.
- Las pruebas de guía aíslan el recorrido desactivando solamente durante Play los colliders de autos decorativos y la IA del jefe después de la introducción; no se guardaron esas condiciones. Se conserva una prueba de combate independiente con tráfico, daño y estados originales.

## Verificación final

- Combate final automatizado en Play Mode: tráfico y daño activos, salto nativo y objetivos elegidos por HomingTargetDetector original. Vida de Silver 3→2→1→0, caída/recuperación, Stage Goal y pantalla RESULTADOS en español con rango A. Último golpe a 88,29 s. No se invocó daño directamente ni se forzó la vulnerabilidad. Música iniciada una sola vez, apagada al terminar; cero proyectiles y partículas al cierre. Evidencia conservada en CombateFinal.
- Cámara: 124 muestras con transición lateral completa, registradas después de LateUpdate: Sonic y Silver dentro del encuadre en todas ellas; cero muestras con cámara lateral y cámara nativa renderizando simultáneamente. No es una garantía de todos los ángulos o entradas posibles.
- Vuelta completa del circuito con la guía corregida: índice máximo 1634 y regreso a 0, dead=False. 319 muestras de gameplay, todas FStateGround; 141 con Boost activo. Prueba de recorrido aislada como se describe arriba; archivos en Logs/SilverCurves_20261116. No se movieron mallas de carretera.
- Sin errores o excepciones registrados en las pruebas finales de combate, controles y vuelta. Permanecen avisos de obsolescencia del importador existente al recompilar; no se modificó ese sistema ajeno a la petición.
- Reinicio real mediante CharacterLife.DieFromFall a 22,17 s, durante la fase de vehículos: cámara normal recuperada durante la muerte, segunda introducción completa a 40,91 s, control activo y salida al encuentro con tres puntos de resistencia. Boost comienza en 75, baja al usar la entrada Shift original y recupera según el sistema existente. Cero VideoPlayers reproduciendo. Se verificaron los dos pases de la introducción y la conservación del plano correcto de Sonic.
- Unity quedó fuera de Play Mode, escena guardada sin cambios pendientes y consola final con cero errores, cero advertencias y cero mensajes visibles. Los avisos de compilación anteriores se describen arriba; no se presentan como reparaciones de este trabajo.

## Alcance

No se cambiaron el mapa de controles, la configuración global de Sonic, el HUD, la música, los modelos originales ni otras escenas. Todos los recursos de producción y evidencias nuevas están en D. No se modificó Steam. No se certifican 120 FPS estables ni se presenta la prueba automatizada como una partida manual.
