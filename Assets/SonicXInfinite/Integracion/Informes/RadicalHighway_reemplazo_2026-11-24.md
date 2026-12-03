# Radical Highway: importación e integración inicial

## Restricción de almacenamiento

El usuario indicó expresamente que no se creen respaldos. En esta revisión no se crearon ZIP, copias de escenas ni copias del proyecto. Se reutilizaron el FBX y las 281 texturas existentes. Los registros pequeños están en `Logs/RadicalReplacement_20261124`, dentro del proyecto en D. Las entradas temporales de colisión se retiraron tras convertirlas. No se modificó Steam.

## Encontrado y comprobado

- Proyecto abierto: `D:/SurgeEngine-main/SurgeEngine-main`, Unity 6000.4.8f1, HDRP.
- La escena de la captura es `Assets/Source/Scenes/Stages/radicalHigh.unity`. Se inspeccionó su jerarquía real en Unity.
- Se conservaron sus objetos, 261 componentes Ring, 43 DashPanel, cuatro Rail y tres Spring; estas cantidades proceden de la inspección de componentes e incluyen objetos inactivos. No son pruebas funcionales.
- La escena ya existente `Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity` contenía 2.432 renderizadores del FBX preparado y ninguna colisión bajo su geometría. En esta continuación se reutilizó esa escena y se añadieron las colisiones convertidas. No se creó una copia de respaldo.
- Se abrió el Blender preparado sin guardarlo: 2.432 instancias de malla y cero Actions. Este archivo no contiene las animaciones ambientales como acciones integradas.
- Se encontraron en las copias de estudio de w06a10 recursos `.anm.pxd`, `.skl.pxd`, `.uv-anim`, `.mat-anim`, `.path`, `.btmesh` y datos `.gedit`. Su presencia no implica integración en Unity.
- La comparación de cajas envolventes Blender/Unity detectó 25 diferencias superiores a 0,05 unidades, incluidas naves con discrepancias grandes. Son mediciones de cajas envolventes; requieren revisión de la geometría evaluada antes del reemplazo.

## Importado nuevo

Se convirtieron 15 archivos originales de colisión de carretera/señales de w06a10 mediante la biblioteca HEIO existente, sin errores en la pasada final. El resultado está en `Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Colliders/w06a10_colisiones.fbx` y ocupa aproximadamente 3 MB. Se excluyeron expresamente las colisiones de muerte y paredes invisibles para no tratarlas como suelo. No se crearon MeshCollider sobre todos los edificios.

La biblioteca abre sus entradas con permisos de escritura; por eso se usaron entradas temporales de procesamiento dentro del proyecto, eliminadas tras la conversión. Los archivos de estudio originales permanecieron protegidos. Las primeras pruebas fallidas no se cuentan como conversiones correctas.

## Integrado en Unity

- **INTEGRADO:** FBX existente, 15 MeshCollider originales, 103 materiales HDRP compartidos reutilizados con sus GUID; se configuraron normales y mapas emisivos disponibles. No se afirma equivalencia con los shaders propietarios.
- **INTEGRADO:** perfil nocturno ya existente `Assets/Source/Volume/Sky/RadicalHighNight.asset`, sin modificar dicho recurso compartido.
- **INTEGRADO:** punto de inicio `(0, 40.650, -30.043)` obtenido del puente real `bridgeroad_b_ins` y una consulta contra la colisión importada; normal del asfalto `(0, 1, 0)`.
- **CORREGIDO:** la primera prueba falló porque el terreno estaba en la capa llamada `Collision`, que el Ground Check original de Surge no consulta. Se corrigió exclusivamente la capa de los nuevos colliders a `Default`, incluida en la máscara original. No se modificó PhysicsConfig ni el controlador.
- **CORREGIDO:** se ocultaron ocho mallas `_occluder`, datos internos del motor que aparecían como planos blancos. Permanecen en la jerarquía; no son decoración visible.
- **PENDIENTE:** seis naves con discrepancias grandes del transporte permanecen temporalmente ocultas mediante sus renderizadores. No se borraron sus mallas ni se declara reparada su animación.

## Probado y límites

**PROBADO:** Play Mode sobre la escena de integración, con el controlador, HUD y cámara existentes. Se verificaron carrera sobre el puente, salto `FStateJump`, aterrizaje, aceleración y consumo de Boost. El último ensayo duró 12 segundos y su registro de errores quedó vacío. Las entradas se enviaron mediante un teclado de prueba; no se sobreescribieron posiciones, velocidades ni estados del controlador. Para probar Boost se proporcionó una carga inicial mediante la API existente de FBoost, únicamente en el ensayo; no se alteró su configuración de producción.

Evidencia: `Logs/RadicalReplacement_20261124/Play/samples.jsonl`, `conditions.txt`, `errors.txt` y `preview_0.png` a `preview_2.png`. La cámara y Sonic se revisaron en las capturas. Se registró tiempo de CPU del Editor con ProfilerRecorder; no se midió GPU ni se certifican 120 FPS.

El ensayo recto llega al peaje y se detiene contra sus obstáculos; todavía no está implementada su lógica interactiva. No se considera una prueba de recorrido completo ni de meta, rieles, checkpoints, vías alternativas o reinicio desde el menú.

La comparación SHA256 al finalizar esta integración encontró **una sola escena modificada**, `RadicalHighway_Act1_Sonic.unity`. `radicalHigh.unity`, `jefe.unity`, Shadow y las otras escenas permanecen sin cambios. Todavía no se sustituyó el nivel que carga la selección de Radical Highway: la integración queda abierta en Unity para continuar su adaptación antes de realizar ese reemplazo.

**ACTUALIZACIÓN — edificios:** se integraron posteriormente 11 clips originales de edificios y bloques cúbicos, en 187 instancias, y se probaron en Play Mode. Detalle en `RadicalHighway_edificios_animados_2026-11-24.md`. El FBX estático inicial se conserva; los modelos animados se comparten y sustituyen visualmente solo sus instancias correspondientes.

Tras la aclaración de que también debían moverse los edificios superiores e inferiores de la captura, se añadió movimiento ambiental adaptado a otras 1.115 piezas estáticas de ciudad. Se probó durante 22 segundos, con movimiento en todas las piezas seleccionadas y sin desplazamiento de las carreteras. Esta parte es una adaptación de una curva original, no clips originales individuales de los inmuebles estáticos; véase la ampliación del informe de edificios.

**PENDIENTE:** reparar naves, revisar materiales especiales/transparencias, leer colocaciones/rutas originales, meta, adaptar elementos interactivos y mecánicas personalizadas, otras animaciones ambientales, pruebas del recorrido completo y perfilado CPU/GPU/memoria. No se declara terminado el nivel.

## Limpieza autorizada de C

Se midieron 17,282 GiB en la carpeta temporal de C, 2,815 GiB en la carpeta local de Unity y 2,553 GiB en `.cache`; estas cifras son una inspección, no cantidades eliminadas. Se identificaron autoguardados de Blender y temporales de instaladores de Visual Studio. No se atribuyen todos ellos a esta tarea.

Se eliminaron **654.082.066 bytes (aproximadamente 624 MiB)** de `EV410_Revision_Visual_13172_autosave.blend`, después de comprobar la existencia de su original más reciente en D. C pasó de unos 19,07 a 19,67 GiB libres. Registro: `Logs/RadicalReplacement_20261124/C_cleanup_result.json`.

La revisión automática rechazó eliminar los tres autoguardados de Amy/Tails descritos en `C_autosaves_verified_additional.json`, porque no se demostró que pertenecieran a esta tarea y podrían contener trabajo diferente. **No se eliminaron.** Se solicitó autorización específica al usuario; queda pendiente su respuesta. Se conservaron también los autoguardados más recientes que sus originales, `quit.blend`, los instaladores, los documentos personales y las instalaciones de programas.

## Referencia técnica consultada

Se consultó el repositorio del autor [HedgeLib](https://github.com/Radfordhound/HedgeLib) y sus [versiones publicadas](https://github.com/Radfordhound/HedgeLib/releases) para investigar compatibilidad de herramientas. No se descargaron ni instalaron herramientas nuevas.


## Actualización: animación del entorno completo
Se añadieron 12 clips originales a 107 instancias de objetos, incluidos los seis dirigibles antes ocultos; sus versiones estáticas siguen desactivadas. Junto con los edificios hay 23 clips originales y 294 instancias. Dos pruebas de Play Mode de 26 s sin errores registrados. Se recuperaron también colocaciones GEDIT y curvas UV/material, pendientes de integración selectiva. Detalle y límites reales en RadicalHighway_entorno_animado_2026-11-24.md.


## Cámaras, trampolines y ambiente: ampliación
Se integraron 115 zonas de cámara y 81 muelles (71 activos, diez pendientes de eventos), un perfil HDRP propio de ambiente y una amplitud ambiental adaptada a la escala de las 1115 piezas estáticas de edificios. La prueba final de inicio y su repetición pasan el peaje y el primer descenso, sin errores nuevos registrados. No es una prueba de recorrido completo. Detalle: RadicalHighway_camaras_trampolines_ambiente_2026-11-24.md.

## Actualización: inicio del puente y 90 puntos de impulso

La integración del cable inicial y los nueve JumpBoard ya está guardada y probada. Los 81 muelles están activos, incluidos los diez que antes se mantenían pendientes de eventos. Por tanto, las cifras anteriores de 71 activos y nueve tableros pendientes quedan sustituidas por **90 puntos activos con contacto e impulso comprobados en Play Mode**. La prueba aislada no verifica todos los destinos de aterrizaje. El descenso real desde el cable, el muelle de salida y el trampolín ancho posterior se probaron con el controlador existente y se repitieron tras salir y volver a entrar en Play Mode.

Detalle, evidencia y límites actuales: `RadicalHighway_inicio_puente_2026-11-24.md`, en esta misma carpeta. No se cambió la selección de nivel del menú ni se completó todavía el recorrido entero hasta la meta.
