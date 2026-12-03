# Lanzadores de la segunda fase de Wyvern

Se modificó únicamente la escena Blender `01_SegundaFase_bo2140` de `Production/WyvernCinematics/Wyvern_SegundaFase_y_Remate.blend`.

El usuario aclaró que faltaban cañones y lanzamisiles. Se inspeccionaron la geometría, pesos, visibilidad, huesos y el evento original bo2140. El modelo `ev_boss_dragon01_cylinder` del evento contiene 16 lanzadores, distribuidos en las primeras secciones Tail2–Tail5. El evento tiene una sola instancia de ese modelo. Sus 16 piezas están presentes y se conservaron.

Se identificaron además los anclajes nativos `Eff_Muzzle5_L/R` hasta `Eff_Muzzle10_L/R`, en Tail6–Tail11, sin geometría de lanzador asociada en esta reconstrucción. Se completaron con 12 instancias compartidas de una pieza original del conjunto existente: 518 vértices y 960 polígonos, conservando dos capas UV y los materiales. El total de piezas visibles tras el despliegue es 28 (16 anteriores y 12 añadidas).

**Distinción:** la geometría reutilizada y los nombres/posiciones de los anclajes proceden de recursos originales. La colocación adicional y su despliegue son una adaptación de esta reconstrucción; no se presentan como 12 instancias recuperadas del evento original. No se añadieron armas indiscriminadamente a segmentos sin anclajes identificados.

Las piezas adicionales salen mediante traslación rígida entre los fotogramas 171 y 227 y luego permanecen asociadas al cuerpo. No se estiran ni se escalan para simular la extensión. Su orientación sigue la rotación de la sección correspondiente de la cola. Se agregaron bocas de salida como puntos de referencia; no se programó disparo jugable nuevo.

Se comprobaron 631 fotogramas, valores finitos y coincidencia de las posiciones desplegadas con los anclajes. Se revisaron renders 240 y 260 mostrando los lanzadores traseros. Se conservaron las curvas de los actores anteriores, la animación original de Infinite, Sally y el remate. No se ejecutó Unity Play Mode: este trabajo corresponde a la cinemática Blender. Registros y medidas en `Production/WyvernCinematics/Wyvern_Lanzadores_Traseros_Validacion.json`.

Todo guardado en D, sin respaldos, sin cambios en Steam ni otras escenas jugables.

Se revisó también la orientación final en el render 240. Los cambios de rotación mayores coinciden con los cortes nativos 136, 181, 271 y 481, acompañando las recolocaciones del cuerpo; no proceden de un giro independiente del lanzador. Registro adicional: Lanzadores_Cambios_Rotacion.json.
