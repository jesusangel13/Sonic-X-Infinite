# Animaciones originales de edificios de Radical Highway

Se aplicaron a la escena importada existente `Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity`. No se modificó la escena antigua `radicalHigh.unity`, Silver, Shadow ni otros niveles. Esta tarea se limitó a las animaciones de edificios solicitadas.

## Recursos e integración

- **ENCONTRADO:** 11 pares `.anm.pxd` / `.skl.pxd` de w06a10: `Mot_w06_ds_bldg_a_ins`, `b`, `c`, `d`, `e`, `f`, `g`, `i`, y `Mot_w06_ds_bldg_cube_ba_ins`, `bb`, `bc` (los nombres abreviados conservan el prefijo/sufijo de los anteriores).
- **IMPORTADO Y VALIDADO:** los 11 clips originales mediante las herramientas PXD ya instaladas, con sus esqueletos compatibles. No se generaron movimientos arbitrarios ni se utilizó Humanoid.
- **INTEGRADO:** 187 instancias correspondientes a esos modelos; cada instancia conserva la matriz original de colocación. Sus renderizadores estáticos anteriores quedan desactivados para evitar superposición, conservando sus objetos. Las demás mallas estáticas del nivel permanecen iguales.
- Ocho clips de edificios articulados duran 20 segundos y tres de bloques cúbicos duran 24 segundos, a 30 FPS. Unity conserva estas duraciones con diferencia inferior a 0,000002 segundos. Se configuró reproducción continua en bucle; no se reconstruyó el controlador de eventos del motor original.
- Los 11 FBX suman aproximadamente 6,33 MiB y se comparten entre las 187 instancias. Se reutilizaron las texturas y materiales existentes. No se guardaron nuevos `.blend`, `.blend1`, ZIP ni respaldos. Todos los archivos nuevos están en D.

Los clips se reproducen mediante un único PlayableGraph, con animación Generic, sin Root Motion del controlador y con actualización de transformaciones según visibilidad. No hay búsquedas ni creación de objetos en cada fotograma. El sistema destruye el grafo al desactivarse y lo reconstruye al reiniciar Play Mode.

## Validaciones ejecutadas

Los 11 FBX se reimportaron en una escena Blender vacía y se comprobaron en inicio, mitad y final. Se conservaron los esqueletos, las mallas y los vértices finitos. El mayor error de cajas envolventes de estas muestras fue 0,0001831055 unidades. Esta cifra no es una comparación de todos los vértices del juego original.

La reimportación Blender desplaza el primer fotograma a 1. Se compararon los tiempos equivalentes; **no se aplicó un segundo desplazamiento** a los clips de Unity. La pequeña diferencia entre las matrices de inicio y final ya está presente en las curvas convertidas de origen (máximo aproximado 0,008 en componentes de matriz); no se alteraron las curvas para imponer una costura perfecta.

**PROBADO en Unity Play Mode durante 26 segundos:** 187 entradas activas y cambios de pose en los 11 clips, matrices finitas, reproducción en bucle y registro de errores vacío. Para verificar también los clips fuera del encuadre, el ensayo fuerza temporalmente AlwaysAnimate; la configuración guardada conserva CullUpdateTransforms. Se realizó después una segunda entrada a Play Mode y se observó un edificio cercano desde Scene View con su configuración normal.

Se verificó por SHA256 que la única escena modificada respecto al registro previo sigue siendo la escena de integración. No se midió GPU ni se certifican 120 FPS en esta tarea.

## Evidencia y ubicaciones

- FBX: `Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Animations/Buildings/`.
- Reproductor: `Assets/SonicXInfinite/Integracion/Escenarios/RadicalHighway/Scripts/RadicalBuildingAnimation.cs`.
- Inventario de instancias y matrices: `Logs/RadicalReplacement_20261124/building_instances.json`.
- Conversión: `building_animation_exports.json`; reimportación: `building_fbx_validation.json`.
- Unity: `building_unity_integration.json`; ensayo: `BuildingPlay/summary.json`, `samples.jsonl`, `errors.txt` y capturas.

No se aplicaron animaciones de naves, ventiladores, rieles ni otros mecanismos. La adaptación completa del recorrido sigue siendo una tarea independiente.

## Ampliación solicitada: edificios superiores e inferiores

El usuario aclaró que también quería movimiento en toda la ciudad estática de su captura, no solo en los 187 modelos con clips originales. Se identificaron **1.115 piezas estáticas** de edificios bajo el FBX (incluidas fachadas, bloques, carteles y sus piezas auxiliares); esta cantidad no representa 1.115 edificios únicos.

Estas piezas no tienen un clip esquelético individual recuperado. Se añadió **una adaptación ambiental**, no una supuesta animación original de cada inmueble: se extrajo la trayectoria vertical del hueso `w06_ds_bldgA_ins_top` del clip original `Mot_w06_ds_bldg_a_ins`, con 601 muestras a 30 FPS y 20 segundos. Se normalizó su trayectoria para aplicar un desplazamiento vertical configurable de hasta 8 metros. La ciudad superior y la inferior se desplazan en sentidos opuestos; los carteles siguen el sentido de su fachada más cercana. Los 187 modelos anteriores conservan sus clips originales y no reciben este desplazamiento adicional.

El componente `RadicalCityBuildingMotion.cs` conserva las posiciones de reposo, actualiza únicamente los Transform de esas piezas y las restaura al desactivarse. No duplica mallas ni materiales, no crea objetos cada fotograma y utiliza el tiempo normal del juego. No cambia el controlador, las carreteras ni los colliders. Se guardó en la misma escena de integración.

**PROBADO en Play Mode durante 22 segundos:** se movieron las 1.115 piezas seleccionadas, 278 clasificadas como superiores y 837 como inferiores; posiciones finitas; desplazamiento máximo muestreado de 7,8833 metros; desplazamiento de las 15 colisiones de carretera igual a 0; grafo de clips originales activo; registro de errores vacío. Se revisaron las capturas válidas `AllCityPlay/city_1.png` y `city_2.png`. La captura inicial `city_0.png` del ensayo quedó negra durante el arranque y no se usa como evidencia visual.

Registros: `Logs/RadicalReplacement_20261124/all_city_buildings.json`, `AllCityPlay/summary.json`, `samples.jsonl`, `errors.txt`. Curva adaptada: `Animations/Buildings/CityAmbientMotion.json`. La única escena modificada sigue siendo `RadicalHighway_Act1_Sonic.unity`. Todo se guardó en D, sin nuevos respaldos. No se afirma reproducción exacta de los shaders o eventos ambientales del motor original ni se certifica rendimiento de 120 FPS.
