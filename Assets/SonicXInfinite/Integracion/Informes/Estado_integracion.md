# Integración local — estado comprobado

Proyecto: D:/SurgeEngine-main/SurgeEngine-main. Unity 6000.4.8f1, HDRP existente. No se modificó el otro proyecto Unity.

## CONFIGURADO

- Scenes/RadicalHighway_Sonic_Trabajo.unity: copia byte a byte del Radical Highway del usuario. Conserva sus referencias. No se afirma que se haya recorrido en Play Mode.
- Scenes/RadicalHighway_Act1_Sonic.unity: escenario independiente w06a10 de Shadow Generations, con 2.432 instancias y 417 materiales HDRP iniciales. NO es todavía una adaptación jugable validada.
- Scenes/SilverBoss_Sonic.unity: arena bsl independiente, con 1.234 instancias y 92 materiales HDRP iniciales. NO contiene todavía un combate terminado. Conserva el contexto de Surge Engine de la escena usada como plantilla; spawn y sistemas necesitan ajuste y pruebas.
- Scenes/Animaciones_Demostracion.unity: demostración parcial de Silver, 44 acciones del FBX unificado, controles anterior/siguiente, pausa y tiempo. Cámara e iluminación exclusivas de estudio; no se modificaron cámaras de gameplay.

## ENCONTRADO

Catálogo: Catalogo/acciones.csv y acciones.json, 1.081 registros. Shadow base 769, Doom Wings 134 (incluye el excluido NaN), Doom Surf 22, Doom Morph 36, Shadow Spin 7, accesorio compartido Sonic Spin 8, Silver 44, Infinite 61. Las categorías Spear/Blast no se presentan como rigs adicionales sin comprobación. Shadow/Doom/Infinite están catalogados, no integrados ni validados en Unity por esta fase.

## IMPORTADO

Radical Highway: exportación evaluada 2.432 -> 2.432 instancias, 281 imágenes extraídas, sin errores de extracción registrados. Silver bsl: 1.234 -> 1.234 instancias, materiales y texturas reconstruidos inicialmente. Ver RadicalHighway_exportacion.json y SilverBoss_exportacion.json. Las pruebas de conteo no certifican fidelidad visual ni selección de LOD/rotura.

Silver: modelo unificado de 120 huesos, una malla y 44 acciones. Modelo y animaciones exportados desde el mismo rig y pose de descanso; Generic con avatar propio, sin compresión y sin root motion aplicado por el reproductor de estudio. Sus 17 slots de material tienen asignación de textura comprobada contra los nodos fuente de Blender. No hay certificación de reproducción exacta del shader original.

## Corrección de Silver deformado

El remapeo anterior por nombre final de hueso no comprobaba la pose de descanso ni la transformación de las curvas. Se retiró de la demostración y su herramienta quedó solo como auditoría. Los antiguos assets derivados Personajes/Silver/Clips NO se consideran válidos ni se asignan al reproductor actual.

28 acciones usan Silver_Mouth / Silver_Mouth_L, mientras el rig canónico usa Sonic_Mouth / Sonic_Mouth_L. Se comprobaron padres y matrices; se aplicaron dos alias solo en la copia de exportación para impedir que FBX descartase esas acciones. Persiste una pequeña diferencia de matriz de descanso facial: revisión fina pendiente. Las bibliotecas originales no se guardaron ni modificaron.

## PROBADO EN PLAY MODE

Demostración Silver: reproducción visual de acciones y cambio de selección. El personaje mantiene su estructura frente al fallo extremo de la captura. Muestreo automático de las 44 acciones, cinco tiempos por acción: cero acciones con vértices NaN/Infinity. Magnitud máxima de límites locales entre aproximadamente 1,77 y 2,07 unidades. Ver Silver_muestreo_PlayMode.txt. Esta prueba parcial NO certifica fidelidad completa, todos los fotogramas, combate, root motion correcto o sincronización de objetos.

## EXCLUIDO

chr_shadow_dwing@ga0140.anm.pxd: NaN conocido, no habilitado. Antiguos clips Silver remapeados: no asignados, reproducción no válida.

## PENDIENTE

- Hacer jugables y recorrer las escenas nuevas con Sonic: escala, colisiones, aparición, checkpoints, muerte/reaparición, rieles y meta. No se han agregado colliders indiscriminadamente. Auditoría inicial de arena en SilverBoss_Sonic_superficies.csv.
- Crear el combate Silver, fases, telequinesis, objetos propios a 25 FPS coordinados en segundos con acciones de cuerpo a 60 FPS de trabajo, daño/homing, cámaras y reinicio. La escena creada es preparación de arena, no batalla finalizada.
- Analizar visualmente el video RXU0TnZP6AI. La consulta previa falló: no se inventaron observaciones ni marcas de tiempo.
- Comparar el Infinite existente con la biblioteca de 179 huesos, integrar 61 acciones sin duplicarlo.
- Importar y validar Shadow/Doom por rig, completar controladores y ampliar la demostración común.
- Completar root motion/aditivas/semántica de cada acción y medir rendimiento. No se afirma alcanzar 120 FPS.
- Revisión final de consola y pruebas completas de los niveles y combate.

## Integridad

integridad_actual.json: Radical Highway original, jefe y la copia de trabajo coinciden con los hashes iniciales. Todos los recursos nuevos de esta fase permanecen en D, bajo Integracion. No se crearon ZIP, respaldos masivos ni blend1. No se modificó Steam, Sir Lancelot ni las bibliotecas de estudio.

Actualización posterior autorizada: jefe ahora contiene la batalla parcial de Silver y la música solicitada. El estado anterior de jefe intacto corresponde a la fase previa. Consultar Jefe_batalla_actual.md para cambios, pruebas y pendientes actuales.

