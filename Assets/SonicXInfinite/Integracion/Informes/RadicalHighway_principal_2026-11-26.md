# Radical Highway principal — 26/11/2026

Por petición expresa del usuario, se reemplazó el contenido de `Assets/Source/Scenes/Stages/radicalHigh.unity` con la versión nueva guardada en `Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity`.

Se conservó el GUID de la escena principal (`cc91c7f92ba2d9b418eabf2f919c1576`), su nombre y su entrada habilitada en Build Settings. El slot existente `Assets/Source/Prefabs/Disclaimer/StageSlots/RadicalHigh.asset` carga `radicalHigh`, por lo que ahora apunta al contenido nuevo sin cambiar otros niveles ni el diseño del menú. No se crearon respaldos ni se eliminaron recursos compartidos. La escena de integración existente se conserva como fuente del trabajo, no se creó otra copia de la biblioteca.

Prueba real de seis segundos en Play Mode sobre la escena principal: comienzo del descenso por el riel confirmado, música activa, 2857 renderers habilitados y cero errores registrados durante el ensayo. No se recorrió nuevamente el nivel completo ni se accionó el botón del menú durante esta prueba. Los pendientes de recorrido completo y optimización descritos en los informes anteriores continúan vigentes.

Evidencia: `Logs/RadicalPromotion_20261126/promotion.json`, `play.json`, `errors.txt`. Los avisos anteriores de que el menú todavía cargaba la versión vieja quedan sustituidos por esta actualización.
