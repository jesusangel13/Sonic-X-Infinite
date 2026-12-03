# Radical Highway: animación del entorno — 24 de noviembre de 2026

## Alcance real
Proyecto D:/SurgeEngine-main/SurgeEngine-main, Unity 6000.4.8f1, HDRP. Única escena modificada: Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity. Sonic moderno, controlador, HUD y cámara de gameplay conservados. No se añadió Shadow. radicalHigh.unity y jefe.unity permanecen sin modificaciones. La selección del nivel todavía carga el escenario anterior; no se declara sustituido el nivel publicado.

## Originales integrados
A los 11 clips de edificios ya integrados en 187 instancias se añadieron 12 clips originales del conjunto w06a10, en 107 instancias. Total: 23 clips y 294 instancias. Se conservaron las colocaciones originales del Blender de estudio, convirtiendo sus matrices a Unity. Los renderizadores estáticos correspondientes están desactivados, sin borrar la geometría fuente ni duplicar la ciudad.

| Clip original | Instancias | Duración en segundos |
|---|---:|---:|
| Mot_w06_ds_airship_a_ins | 4 | 9.966666 |
| Mot_w06_ds_airship_b_ins | 2 | 9.966666 |
| Mot_w06_ds_distobj_a_ins | 2 | 20.000000 |
| Mot_w06_ds_distobj_b_ins | 10 | 20.000000 |
| Mot_w06_ds_distobj_c_ins | 9 | 20.000000 |
| Mot_w06_ds_fan_a_ins | 3 | 2.966667 |
| Mot_w06_ds_kaleidoscope_ac_ins | 12 | 12.000000 |
| Mot_w06_ds_kaleidoscope_ae_02_ins | 8 | 12.000000 |
| Mot_w06_ds_kaleidoscope_ae_ins | 16 | 12.000000 |
| Mot_w06_ds_kaleidoscope_ca_02_ins | 6 | 12.000000 |
| Mot_w06_ds_kaleidoscope_ca_ins | 12 | 12.000000 |
| Mot_w06_ds_steelframe_a_ins | 23 | 24.000000 |

Los nuevos archivos están en Escenarios/RadicalHighway/Animations/Objects. Exportación Generic, 30 FPS; no Humanoid. La duración se comprobó contra Unity con tolerancia de 0,04 s. Se reutilizan los materiales existentes y un grafo de animación por grupo, sin crear objetos cada fotograma.

Las seis naves con deformación en el FBX estático se sustituyeron visualmente por modelos esqueléticos reexportados. Sus versiones estáticas siguen desactivadas. Los conos de los focos usan Searchlight_HDRP_Adaptado.mat: aproximación transparente HDRP, no el shader procedural SearchLight del motor original. Este material se asigna solo a seis ranuras del grupo nuevo.

## Validación ejecutada
- Reimportación de los 12 FBX en Blender, tres poses por clip. Todos finitos; error máximo de límites de aproximadamente 0,002255 unidades. Se tuvo en cuenta el desplazamiento de un fotograma al comparar, sin corregir dos veces el tiempo de Unity.
- Dos ejecuciones de Play Mode de aproximadamente 26 segundos, la segunda después del ajuste de focos. Los 12 clips mostraron movimiento y todos están configurados en bucle; 107 animadores enlazados. Archivo de errores vacío en ambas ejecuciones. La medición de matrices usa una instancia representativa por clip; no equivale a revisar visualmente cada instancia.
- Revisión visual en Unity de las naves, su geometría, materiales y focos.
- Comprobación SHA256 de las escenas: únicamente cambió RadicalHighway_Act1_Sonic.unity.
- No se ejecutó en esta fase una travesía completa hasta la meta ni perfilado GPU. No se certifican 120 FPS.

Evidencia: Logs/RadicalReplacement_20261124/object_animation_exports.json, object_fbx_validation.json, object_unity_integration.json, object_material_adaptation.json, ObjectPlay/summary.json, ObjectPlay/samples.jsonl y ObjectPlay/errors.txt.

## Animación ambiental adaptada existente
Se conservan las otras 1115 piezas estáticas de ciudad con movimiento ambiental superior/inferior. Es una adaptación de una curva original; no son 1115 clips originales diferentes. Las carreteras y colliders no se animan con este componente. Ver informe de edificios.

## Datos originales encontrados, todavía no integrados
- 16 archivos GEDIT, 4316 objetos: se recuperaron tipos, identificadores, jerarquías y transformaciones. Incluyen anillos, paneles, muelles, plataformas, señales, cámaras y rutas. Los parámetros específicos y condiciones de fase todavía requieren interpretación. No se activaron ciegamente todos los objetos ni cámaras.
- Nueve archivos uv-anim v3 y cuatro mat-anim v2. Sus canales, claves, FPS e interpolación se recuperaron y verificaron en native_material_animations.json. Incluyen flechas, semáforos y superficies vanish.
- Las curvas UV apuntan a ranuras concretas; por ejemplo, -0002 en el semáforo corresponde a transparencia. Animar sin más el color base produciría un resultado incorrecto. Su reconstrucción en HDRP queda pendiente; no se aplicaron a una textura equivocada.

## Referencia y límites de fidelidad
Se abrió la referencia del usuario https://www.youtube.com/watch?v=sS3hzi1asC4&t=13s. Se observaron muestras del arranque alrededor de 0:10 y 0:15, un tramo de azotea alrededor de 0:47 y un tramo de rieles alrededor de 2:12. Estas muestras muestran portales, loopings, ciudad, plataformas y efectos psíquicos; no se afirma haber visto el video completo ni todos sus eventos. No se descargó el video como recurso.

Pendiente: reproducción equivalente de shaders especiales y efectos de material, lógica de eventos de las plataformas/obstáculos, importación selectiva de objetos GEDIT faltantes y adaptación de sus condiciones, pruebas visuales de todas las secciones, recorrido completo y rendimiento. La petición de animar absolutamente todo el entorno aún no está completada. Se distinguen los movimientos originales recuperados de adaptaciones ambientales.

## Fuentes técnicas
- https://github.com/Radfordhound/HedgeLib — estructura GEDIT v3 y transformaciones.
- https://github.com/ThisKwasior/KwasTools — estructuras UV/material, claves e interpolación. Solo se consultaron documentos de código; no se instalaron programas nuevos.

Todo lo generado se guardó en D. No se crearon respaldos masivos ni ZIP. No se modificaron Blender fuente, Steam, Silver, Shadow Sir Lancelot ni los demás niveles.
