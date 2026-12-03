# Silver: curvas y nombre de presentación — 16/11/2026

Proyecto: D:\SurgeEngine-main\SurgeEngine-main. Escena: Assets/Source/Scenes/Stages/jefe.unity. Guardado en D, sin tocar otros niveles ni recursos originales de personajes.

## Corrección de curvas

La guía anterior contenía puntos sobre una recta de X=100 a X=-4000: no representaba las curvas de la carretera. Se sustituyó por 1636 puntos y anchos extraídos mediante consultas a las superficies reales de asfalto, carretera y rejilla. El recorrido principal es cerrado y mide aproximadamente 4974,3 m. Se excluyen lava y edificios. El trazado no reconstruye ni mueve la carretera.

SilverChaseRun ahora busca el segmento cercano en tres dimensiones y mantiene una ventana de progreso para distinguir tramos que se cruzan a distinta altura. El punto de anticipación recorre las siguientes secciones del trazado, en vez de prolongar indefinidamente la tangente recta. Se usa el ancho disponible para la entrada lateral. La transición entre el último segmento y el primero permite continuar otra vuelta.

Se corrigió además FixedUpdate durante Boost: antes regresaba sin aplicar el giro de la guía. Ahora orienta gradualmente la velocidad sobre el suelo también mientras Boost está activo, conservando su magnitud y la componente normal. Mantiene las máquinas de estado originales, la energía, el salto, los controles y los valores globales de Sonic. No teletransporta al jugador ni fuerza su posición.

La herramienta anterior de ajustes de rejilla conserva ahora una ruta ya configurada, para evitar que una ejecución posterior vuelva a sustituirla por la recta. El generador nuevo rechaza trazados incompletos antes de guardar.

## Nombre de Silver

Nuevo componente SilverIntroName en el Canvas existente de la introducción. Muestra **SILVER THE HEDGEHOG** entre 10,7 y 13,45 s, durante su primer plano. Usa Involve Bold del proyecto, blanco y material propio con borde negro; entrada breve con desplazamiento y desaparición suave. Se oculta antes del negro de transición y del gameplay, no intercepta controles y no cambia la fuente compartida de otros menús.

Se conserva el negro de 0,15 s, los efectos, las animaciones, las cámaras originales, la música y la entrega de control ya configurados.

## Pruebas ejecutadas

Evidencia en Logs/SilverCurves_20261116:

- Prueba real en Play Mode desde la introducción hasta completar una vuelta del circuito. Final: complete=True, índice máximo 1634, retorno a índice 0, posición (36,94; 0,97; -1,71), dead=False. Tiempo de juego aproximado al terminar: 97,6 s.
- 319 muestras de gameplay: todas en FStateGround. 144 muestras con Boost activo; las restantes utilizaron velocidad normal. Se observaron los giros y el regreso sobre la carretera, con la cámara nativa siguiendo a Sonic.
- El Boost se activó mediante una entrada del Input System original, sin modificar bindings guardados ni asignar energía infinita. Su energía se consumió y recuperó con los anillos nativos.
- Para aislar el seguimiento del trazado, durante esta prueba se desactivaron temporalmente los colliders de coches decorativos y se protegió al jugador del daño fuera de la introducción. Estas condiciones solo existieron en Play Mode y no se guardaron en jefe. No se certifica una batalla completa con todos los obstáculos, daño y resultados mediante esta vuelta.
- Captura silver_title.png: nombre visible, completo y legible sobre el primer plano de Silver. Las muestras registran alfa 1 durante la presentación y alfa 0 en gameplay. No se superpone al HUD del combate.
- errors.txt vacío: sin errores o excepciones registrados en esa prueba.

No se midieron 120 FPS estables. Las rutas secundarias no forman parte de esta guía de carrera; se conserva su geometría. No se cambiaron colliders de la carretera, configuraciones globales, otras escenas ni Steam. Copia dirigida de jefe y SilverChaseRun anterior en Logs/SilverCurves_20261116/Before, sin ZIP ni respaldo masivo.
