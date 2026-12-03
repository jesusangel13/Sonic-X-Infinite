# Mejora de Silver en jefe — avance parcial, 12-11-2026

## Guardado

Escena existente: Assets/Source/Scenes/Stages/jefe.unity. No se creó otra batalla. Se conservaron los 87 vehículos existentes, las 44 acciones de Silver, el sistema de daño/homing, la música y el HUD. No se crearon respaldos.

- Boost: inicialización mediante FBoost.BoostEnergy = MaxBoostEnergy del sistema original, al comenzar el encuentro y al terminar/restaurar la presentación. No se cambiaron BoostConfig ni el HUD. La prueba registró 75/75. Consumo real y recarga durante recorrido completo pendientes.
- Anillos: 308 instancias del prefab Ring original, agrupadas en filas cortas y comprobadas mediante raycasts sobre carretera. 218 candidatos rechazados. Se evita colocar filas sobre vehículos cercanos. Distribución inspirada en la referencia, no coordenadas exactas del video. Se ven anillos en Game; recogida completa pendiente.
- Vehículos: permanecen 87 decorativos, con ajuste de altura sobre suelo. No se añadieron otros 87. Se añadió una preparación ascendente de tres objetos de ataque durante el aviso, reutilizados al lanzar; necesita revisión de todas sus colisiones y trayectorias.
- Cielo: perfil HDRP independiente CrisisCity_Atmosfera.asset, gradiente rosa/gris/naranja y niebla cálida. No modifica el perfil compartido de otras escenas. Nubes detalladas y ajuste artístico final pendientes.
- Lava: material de jefe derivado del AnimatedLava Shader Graph existente. Se configuraron sus propiedades reales _Offset y _ColorMultiply; el componente anterior solo alteraba propiedades de otros shaders. No se modificó el Shader Graph compartido. Falta comparación visual cercana de dos instantes.
- Ambiente: 71 emisores procedurales de fuego, humo y vapor, sin luces dinámicas adicionales. Son efectos originales de visualización. No están certificados como una reconstrucción fiel; necesitan revisión artística, de colocación y rendimiento. Se reutilizó la ciudad existente.
- Introducción: Timeline Silver_Introduccion.playable de 8,5 s con tres planos, usando sv_warp_appear, sv_talk_boast y sv_blast_charge_s disponibles. No es la cinemática original recuperada. El componente coordina cámara, entradas, restricciones físicas, invulnerabilidad temporal y restauración. Su funcionamiento completo NO está certificado aún.
- Audio: ocho WAV sintetizados originales en Audio/Silver/Originales, con carga, suspensión, lanzamiento, plataformas, impacto, recuperación, meteorito y final. SilverPowerAudio los conecta a estados del jefe con una fuente de eventos y otra de suspensión. No son sonidos extraídos del juego o del video. La música existente se conservó. Escucha y sincronización completa pendientes.

## Evidencia y problemas de pruebas

Mejora_configuracion.txt registra cantidades y configuración. Se compiló y guardó jefe. Mejora_PlayMode.txt contiene observaciones automáticas, sin teletransportar al jugador ni forzar daño. Las capturas Mejora_Game_* muestran el escenario, HUD, anillos y Boost lleno, pero no prueban completar la pelea.

La primera ejecución fue afectada por una recarga de scripts durante Play Mode, que dejó referencias de componentes inyectados del motor sin inicializar y produjo NullReferenceException. Se detuvo y se añadió comprobación de preparación del contexto/cámara al encuentro y acceso seguro mediante TryResolve. Los errores del motor de esa ejecución no se consideran resueltos globalmente. No recompilar durante las próximas pruebas.

Hay una discrepancia entre el registro automático de presentación y la vista Game: el registro mantiene Introduction/intro=True durante su muestra, mientras otra auditoría posterior registra la cámara cinematográfica desactivada y la cámara de gameplay activa. No tomar ese registro como prueba de restauración correcta. Se necesita una ejecución limpia desde el inicio con marcas de tiempo de Timeline, estado de pausa, referencias de cámara y finalización.

No se completó una prueba del recorrido hasta la meta. No se certifican esquivas, consumo de Boost, recogida de todos los anillos, impactos y recuperación durante una partida completa, reinicio musical, pantalla de resultados ni rendimiento.

## Videos

El navegador integrado sí permitió abrir Sonic Generations: Silver the Hedgehog [1080 HD], https://www.youtube.com/watch?v=RXU0TnZP6AI. Se inspeccionaron muestras visuales: aproximadamente 0:09 Sonic en la introducción, 0:19 primer plano de Silver, 0:39 vehículos suspendidos con aura cian, 1:09 plataformas de coches, 1:39 carretera/edificios en llamas y 2:09 anillos sobre el recorrido. No se afirma revisión continua de todos los fotogramas ni análisis del audio completo.

La grabación local se intentó leer mediante VideoPlayer: metadatos de 125,5 segundos, 30 FPS y 1918x1078. El muestreador no consiguió fotogramas válidos: capturó negro y/o tiempo 0, con timeout. No se utilizó ese resultado como referencia visual. Los PNG negros generados se retiran para evitar confundirlos con evidencia válida. El archivo original permanece intacto en C.

Se intentó descargar una herramienta FFmpeg en D desde un proveedor enlazado por ffmpeg.org. La descarga quedó incompleta, no se ejecutó y se retiró. No se considera herramienta instalada o verificada.

El control de computadora terminó automáticamente al no poder determinar con seguridad la URL de una ventana de Chrome. No se intentó eludir ese bloqueo ni continuar por otra vía de control de ventanas.

## Pendientes antes de declarar terminado

1. Validar introducción Timeline completa, planos, cuerpo de Silver y restauración de entradas/cámara/Boost.
2. Examinar correctamente la grabación local y revisar de forma continua la referencia con audio.
3. Recorrer la pista con el Sonic real, recoger anillos y usar Boost.
4. Revisar los 87 vehículos y las plataformas móviles en todas las zonas.
5. Ajustar efectos, nubes, edificios incendiados y vapor para que no parezcan manchas o esferas luminosas.
6. Comparar la lava visualmente en una vista cercana durante Play Mode.
7. Comprobar todos los sonidos, interrupciones y reinicios sin duplicación.
8. Completar la pelea hasta resultados y revisar consola, muerte/reinicio y rendimiento.

Los cambios son un avance de configuración e implementación. La batalla sigue siendo parcial; no está certificada como terminada ni idéntica a la referencia.
