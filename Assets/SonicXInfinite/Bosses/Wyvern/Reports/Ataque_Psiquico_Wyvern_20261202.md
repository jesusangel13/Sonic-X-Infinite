# Secuencia adicional: embestida psíquica y QTE de Wyvern

Referencia revisada: `20261202-1522-24.8377954.mp4`, duración medida 28,83 s. Se extrajeron muestras de todo el clip a 1 FPS para identificar la secuencia y comparar preparación, choque de energía, forcejeo y contraataque. No se afirma haber inspeccionado todos sus fotogramas individualmente.

## Archivo preparado

`D:/SurgeEngine-main/SurgeEngine-main/Production/WyvernCinematics/Wyvern_Ataque_Psiquico_QTE.blend`

Escena: **03_Ataque_Psiquico_QTE**. 30 FPS, 923 fotogramas inclusivos, intervalo de montaje de 30,73 s. Se conserva como archivo adicional; las escenas anteriores no fueron reconstruidas ni sustituidas.

## Recursos encontrados y utilizados

- Evento original `zev_dragon_sp_psycho` de la biblioteca local preparada.
- Animaciones originales de Wyvern `attack_sp02_qte01_start`, `attack_sp02_qte01_success` y `attack_sp02_qte02_success`.
- Animaciones originales de Sonic `dragon01_damage_sp02_qte01_start`, `dragon01_damage_sp02_qte01_success` y `dragon01_damage_sp02_qte02_success`.
- Cámaras originales de esos tres tramos y cámara `qte02_judge02_loop` durante el forcejeo.
- Cuatro modelos originales `ev_boss_dragon01_cylinderA/B/C/D`, convertidos a FBX, con 19 huesos cada uno. Se anexaron a los nodos de cola indicados por el evento. Materiales reconstruidos con las texturas de cañón ya recuperadas.
- Seis tomas esqueléticas adaptadas a los rigs reales de los modelos mediante horneado en espacio mundial. Exportaciones separadas en `Assets/SonicXInfinite/Bosses/Wyvern/Cinematics/AnimationsMatched/Psiquico/`.
- Árbol de evento, nombres de efectos, matrices y ventanas de QTE conservados en `Cinematics/Data/zev_dragon_sp_psycho_DvScene.json`; las seis cámaras disponibles, incluidas ramas de fallo, tienen datos JSON. El montaje visible utiliza la rama de éxito.

## Montaje de revisión

| Tramo | Fotogramas del montaje |
|---|---|
| Preparación y embestida | 1–416 |
| Primera respuesta de éxito | 416–480 |
| Forcejeo QTE | 480–599 |
| Contraataque de éxito | 599–923 |

La espera de QTE usa una duración fija de revisión: 119 fotogramas, conservando la última pose corporal y repitiendo la cámara original de 29 fotogramas. La duración interactiva real depende del jugador; este montaje no reproduce input. Los marcadores X/clic son guías y no un QTE jugable dentro de Blender.

Se trabaja en el espacio local de las tomas. Las ubicaciones de ramas alternativas del DVScene se conservaron como datos y no se usaron para dispersar los actores de la revisión por posiciones distintas.

## Recreaciones y límites

- La envoltura de energía magenta es una **recreación editable** de geometría y material transparente/emisivo, activada en las ventanas de `psychocrusher` del evento. No es la ejecución del sistema CEMT original.
- Materiales Principled e iluminación de revisión adaptados a Blender. El aspecto metálico, la energía, las partículas, expresiones faciales y el encuadre fino de las piezas anexadas requieren revisión comparativa adicional; no se presentan como idénticos al juego.
- Sonido cinematográfico sincronizado y director de reproducción/QTE dentro de Unity: **PENDIENTES**. No se alteró la música actual ni se activó automáticamente esta secuencia en el combate.

## Verificación ejecutada

- **EJECUTADO:** evaluación de las matrices de huesos de Sonic y Wyvern en los 923 fotogramas; sin valores no finitos. Registro `Production/WyvernCinematics/Ataque_Psiquico_Validacion.json`.
- **EJECUTADO:** siete renders en fotogramas 20, 155, 320, 440, 530, 660 y 810; revisión visual de varios planos de Sonic y del forcejeo. No equivale a certificar ausencia de clipping en cada fotograma.
- **EJECUTADO:** corrección de las referencias de textura de materiales `boss_cmncylinder_body_divide` y suavizado de la malla de energía.
- **PENDIENTE:** reproducción interactiva completa aprobada y pruebas Play Mode de esta nueva secuencia.

Todo se guardó en D. No se modificaron Steam, los archivos fuente Blender, otras escenas de Unity ni las dos cinemáticas de revisión anteriores. No se crearon ZIP ni respaldos masivos.
