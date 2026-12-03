# Sir Lancelot Shadow — inventario verificado

Unity 6000.4.8f1 · HDRP · personaje independiente de Sonic.

## Archivos completos

231 archivos originales, 25 FBX, 12 .blend, 12 .blend1, 24 DAE, 24 OBJ, 24 MTL, 108 PNG y 2 Readme. La carpeta completa y su estructura están en `SourceAssets/SirLancelotShadow/shadow`. En Unity también está `SourceArchive/shadow-completo.zip`, verificado archivo por archivo. Los 207 recursos que Unity puede importar directamente están en `OriginalResources/shadow`. No se modificó Descargas.

## Animaciones

Los 21 FBX de ANIMACIONES contienen 11 archivos distintos por SHA-256; los otros 10 son duplicados exactos. Se conservan todos. El take de Unity se llama originalmente `Scene` y Blender lo presenta como `Armature|Scene`, más una pista del segundo rig para alas o una pista del objeto espada. Los estados y copias .anim usan los nombres reales de los archivos para poder distinguirlos.

| Archivo real | Estado/uso | Fotogramas de la importación | FPS | Duración |
|---|---|---:|---:|---:|
| Pose Vuelo con las alas.fbx | Doom Wings / pose de vuelo | 1–49 | 30 | 1.6000 s |
| boost.fbx | Locomotion / Boost | 1–85 | 24 | 3.5000 s |
| caminata.fbx | Locomotion / caminata | 1–49 | 24 | 2.0000 s |
| doom spear.fbx | Doom Spears / ataque visual | 1–49 | 24 | 2.0000 s |
| golpes coonsecutivos espada.fbx | Sword Combat / ataques originales | 1–73 | 24 | 3.0000 s |
| homing attack.fbx | Sword Combat / Homing visual | 1–81 | 24 | 3.3333 s |
| pisoton.fbx | Other / pisotón | 1–27 | 24 | 1.0833 s |
| pose patinando rieles.fbx | Grind / pose animada | 1–49 | 24 | 2.0000 s |
| pose victoria.fbx | Other / victoria | 1–121 | 24 | 5.0000 s |
| shadow alas.fbx | Doom Wings / animación de alas | 1–81 | 30 | 2.6667 s |
| shadow patinaje.fbx | Locomotion / patinaje | 1–65 | 24 | 2.6667 s |

No se encontraron FBX separados de Idle, Run, Jump, Fall, Land, desenfundado o guardado de espada. No se crearon clips de relleno. `caminata` es el estado inicial del visor; no se presenta como Idle. `shadow alas` conserva sus movimientos reales y no se afirma que sea un despliegue completo sin un clip independiente que lo identifique. Doom Spears y Homing son animaciones visuales: no se añadió combate ni IA.

## Referencias y compatibilidad

Los dos FBX de pose T comparten exactamente la jerarquía y posiciones de referencia de 150 huesos corporales. El modelo con alas añade un rig de 63 huesos. El FBX raíz `shadow.fbx` tiene otro rig de 41 huesos; se conserva para referencia, no se mezcla con los clips del rig de 150. El modelo original de Doom Wings tiene 67 huesos y tampoco se fuerza sobre el rig de 63 preparado por el animador. Los DAE no contienen bloques `library_animations`.

La preparación usa un Avatar Generic compartido con 213 huesos, conservando los controles y huesos especiales. Se conserva la geometría, UV, pesos y bind matrices de las alas. Se convirtió su segundo rig a la jerarquía común, vinculado al pecho. Se quitó el desfase constante de referencia de los clips con alas (11.0034809 unidades de origen). Root Motion está desactivado; se conservan los movimientos internos originales de los clips. La espada original se vinculó a `mixamorig:RightHand`, corrigiendo su condición de objeto animado en coordenadas globales.

## Limitación de los .blend

Se intentó abrir los 12 .blend con Blender 4.2.23 instalado: los 12 fueron rechazados como formato no legible. Al descomprimir copias con Zstandard se comprobó la cabecera `BLENDER17-01v0502`. Los originales, sus .blend1 y las copias descomprimidas se preservan. No se puede asegurar que estos proyectos contengan únicamente las acciones exportadas a FBX: para revisar posibles acciones adicionales hace falta una versión de Blender que lea esa cabecera. La integración comprobada usa todos los 11 clips distintos suministrados en FBX.

## Organización y pruebas

Un prefab base y tres variantes de apariencia comparten el mismo modelo, Avatar, materiales y Animator. Sólo hay un cuerpo y un Animator activos. Alas y espada se pueden activar por separado; no se duplica el personaje. Las copias de clips independientes en `Animation/Clips` evitan que el controlador dependa de mallas duplicadas de los FBX de animación. Los materiales son HDRP/Lit con texturas originales; las texturas corporales se copiaron sin modificación.

La comparación de geometría preparada frente al FBX original cubrió los 11 clips, con inicio, mitad y final (33 poses): máximo error corporal 0.000258 unidades de origen y máximo error de alas 0.000042, antes de aplicar la escala de Unity. La espada se comprobó como accesorio de mano, no contra su antigua trayectoria global.

Los 11 estados se reprodujeron en Play Mode, con transiciones de 0.18 s, movimiento de huesos, mallas finitas, origen estable, cuatro apariencias y vinculación de espada. Las pruebas finales registran cero errores de ejecución. Evidencia detallada y capturas en `Backups/SirLancelotShadow_20261020_before_import`.

## Cómo probar

En Unity: **Sir Lancelot → Abrir escena de pruebas**, después Play. Elegir un clip, activar Alas Doom/Espada, pausar, repetir o ajustar velocidad. Los botones Frente/Perfil/Espalda sólo mueven la cámara de esta escena de pruebas. **Sir Lancelot → Seleccionar Animator Controller** abre el controlador compartido. No se ha conectado este personaje al controlador jugable de Surge Engine.

## Protección del proyecto

Se respaldaron Scenes, Packages y ProjectSettings antes de importar, además del estado sin guardar de la escena activa. `radicalHigh.unity` tenía cambios sin guardar al comenzar: se guardó exactamente ese estado previo a crear la prueba; coincide byte a byte con `ActiveScene_before_test.unity`. No se editó su contenido para integrar Shadow. Ningún script, prefab, modelo o Animator de Sonic cambió. La caché dinámica de la fuente española se serializó al guardar Assets; se registra en la auditoría. Windmill Isle, cámaras, carreteras, música y recursos originales restantes permanecen sin cambios.

Los Readme originales acreditan el rip a josh98 / The Models Resource y mencionan ItsEasyActually y Random Talking Bush. Se preservan íntegros.