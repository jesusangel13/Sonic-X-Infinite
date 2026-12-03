# Carrera 1 contra 1 en Radical Highway

La salida sigue en **Expreso Norte, S24**. Abre `radicalHigh` y usa **Sir Lancelot → Carrera → Jugar desde la salida** para probarla directamente. En una partida normal el encuentro se activa al llegar a ese tramo.

Shadow espera inmóvil, con la espada en la espalda, y aparece una banda con su nombre. La presentación utiliza una pose fija derivada de las piernas y cadera de su referencia T y de los brazos de su caminata original. No se reemplazaron las animaciones de gameplay. Al terminar pasa al patinaje original.

No hay barra de vida. Los golpes válidos provocan una reacción e inmunidad temporal, pero la victoria se decide en el QTE final. Desde la presentación hasta los resultados o el Game Over quedan retirados los policías, helicópteros y sus peligros; sus sistemas y recursos originales se conservan. Reintentar mantiene el encuentro exclusivo, sin duplicarlos.

Shadow lee la configuración real de Sonic: velocidad normal objetivo 50, aceleración 14 y Boost terrestre objetivo **75 unidades/segundo** (50 × 1,5, la misma fórmula que `BoostGroundHandle`). Aceleración de Boost 25, inicio 50 y desaceleración 26. El campo `MaxBoostSpeed=70` no limita el Boost terrestre en el controlador original. No se modificó el controlador de Sonic. Shadow reproduce los eventos FMOD originales de Sonic **BoostImpulse** y **BoostLoop**, con efectos visuales rojos y negros propios.

Durante el recorrido se conservan el patinaje, Spin Dash, Doom/Chaos Spears, Homing Attack, Chaos Control corto, alas Doom, impactos y propulsores. La espada permanece en la espalda durante patinaje y Boost; se equipa únicamente en los estados que lo requieren.

El QTE comienza cerca del final, después de una preparación breve con Boost. El encuadre utiliza la cámara cinematográfica propia del encuentro; las cámaras originales de gameplay no se editan. La escena queda **realmente pausada** durante las entradas: Sonic, Shadow, físicas, animaciones y partículas. La interfaz y su temporizador usan tiempo no escalado. Cada botón dispone de 1,6 segundos, con una vista previa de 1,2 segundos. Un error resta tiempo y muestra una señal clara.

Se reutilizan los tipos de secuencia, botones, asignaciones e iconos de QTE de Surge; el adaptador existente se encarga de la pausa y de enlazar las acciones actuales de PlayerInput. Con el teclado configurado actualmente: **E, E, Mayús izquierda, Mayús izquierda, Z**. Los mandos muestran sus iconos originales según el dispositivo. No se ha probado un mando físico.

El éxito reactiva la acción y usa el Homing Attack original de Sonic antes de abrir los resultados existentes en español. El fallo reproduce la victoria de Shadow, su lanzamiento de espada y **FIN DEL JUEGO**, con **Reintentar** y **Volver al menú**. La música se detiene en los desenlaces. La salida del QTE, su interrupción y el reintento liberan la pausa, el audio, las físicas y sus suscripciones de entrada.

El Spin Dash sigue siendo exclusivo de Shadow. La entrega original contiene `spindash.fbx`, `spindash.blend` y `spindash.blend1`; no contiene un `.cs` del animador. El adaptador local conserva los métodos `SwitchToSphere`, `SwitchToCharacter` y `ResetMeshes`. La esfera utiliza la geometría entregada y un Animation Event en el fotograma 32. Los originales permanecen intactos.

Respaldo de esta revisión: **Backups/Lancelot1v1_20261021/Before/**. Los videos se inspeccionaron antes de modificar los recursos del proyecto. En la misma carpeta de respaldo se guardan capturas, informes de pruebas y mediciones del Unity Profiler. Las pruebas largas usan un acompañante automático sobre el asfalto existente; no equivalen a una partida manual completa. El límite de 120 FPS se conserva, pero no se afirma esa tasa estable en el Editor.

Verificación final del 21/10/2026: 48 comprobaciones correctas en el recorrido completo, sin errores nuevos registrados. Dos sesiones posteriores comprobaron las cinco pulsaciones del QTE mediante las acciones reales de Input System, también sin errores. Se hicieron clics reales en Reintentar y Volver al menú: ambos funcionaron y la música estaba detenida en Game Over. El Profiler registró aproximadamente 26,6 FPS y 38,3 ms medios de hilo principal durante la prueba automática en el Editor; no se afirma 120 FPS estables. La comparación de escena no encontró eliminaciones, cambios de componentes de cámara ni cambios en las transformaciones originales.

Los informes finales son `race-tests.txt`, `keyboard-tests.txt`, `menu-tests.txt`, `preservation.json` y `RESULTADO_FINAL.json`, en `Backups/Lancelot1v1_20261021/`. Los archivos que indican pasadas anteriores conservan el historial de correcciones.
