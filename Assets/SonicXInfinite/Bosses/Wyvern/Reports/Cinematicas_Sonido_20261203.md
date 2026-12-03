# Sonido de las tres cinemáticas — sin música

Se integraron efectos en las escenas Blender existentes: `01_SegundaFase_bo2140`, `02_Remate_Exito` y `03_Ataque_Psiquico_QTE`. Los archivos guardados son `Production/WyvernCinematics/Wyvern_SegundaFase_y_Remate.blend` y `Wyvern_Ataque_Psiquico_QTE.blend`.

## Fuentes y alcance

Se utilizó una copia de trabajo del banco original de Frontiers `se_rangers_giant02.acb`, con 136 ondas identificadas. Se decodificaron los efectos dedicados de bo2140, las entradas y éxito del remate y las secuencias psíquicas. También se localizaron los bancos de Sonic Forces `se_wars_obj_w6b.acb` y `se_wars_obj_w7b.acb` dentro de sus contenedores locales, recuperando efectos de vuelo, impulso, brillo y teletransporte de Infinite. Se procesaron tablas y audio compatibles mediante las herramientas ya instaladas; Steam permanece sin cambios.

Los efectos puntuales de Sally reutilizan sonidos de impulso, desplazamiento y energía ya disponibles en el proyecto. Su colocación es una adaptación para el personaje añadido, no audio original de Sally. Los lanzadores traseros añadidos comparten el ambiente mecánico del evento; no se apilaron doce copias del mismo golpe para evitar saturación.

No se cargó ningún banco BGM ni el MP3 musical. No se cambió la música de la arena jugable ni de otros niveles. Este trabajo añade sonido a las revisiones Blender, sin instalar todavía un director cinematográfico nuevo en Unity.

## Montaje

| Escena | Pistas de efectos | Comportamiento |
| --- | ---: | --- |
| Segunda fase | 6 | Evento original, energía y descarga de Infinite, levitación con transiciones |
| Remate | 10 | Entrada, recepción/parry y vuelo de misil, segundo tramo y remate, efectos de Sally |
| Ataque psíquico | 13 | Preparación, forcejeo, contraataque, vuelo de Infinite y Sally y salida por teletransporte |

Las pistas están en el secuenciador de cada escena, con rutas relativas dentro de D, volumen y fundidos. La salida de Infinite tiene su sonido sincronizado a 651 y su vuelo se corta al desaparecer. Las colas se recortan o desvanecen antes de terminar cada escena. Se activó sincronización con audio para reproducirlas en Blender.

La temporización de los añadidos y de los tramos de QTE adaptados se configuró para el montaje actual. No se afirma haber recuperado toda la automatización por capas y aleatoriedad del motor original.

## Comprobaciones ejecutadas

Se exportó una mezcla WAV completa de cada escena usando el mezclador de Blender. Las tres contienen muestras no silenciosas, no presentan recorte PCM y no contienen pistas de música seleccionadas. Picos medidos: segunda fase −3,87 dBFS; remate −4,74 dBFS; ataque psíquico −3,88 dBFS. Se comprobaron archivos, límites de pistas y conservación de las curvas de actores y cámaras.

Las mezclas de comprobación están en `Production/WyvernCinematics/Audio/Preview_Mixes/`; el registro detallado de pistas, procedencia, duración y medidas está en `Audio/Cinematicas_Solo_Efectos_Validacion.json`. Estos análisis no equivalen a una audición humana de cada sonido ni a una prueba de gameplay de Unity.

Todos los recursos y registros se guardaron en D. No se crearon respaldos masivos ni archivos ZIP.

Se ejecutó además Play y Stop reales en la primera ventana de Blender: salida WASAPI, seis pistas disponibles, archivos existentes y avance de 1 a 151 en cinco segundos con AUDIO_SYNC. Se dejó pausada al inicio. Evidencia: Audio/Reproduccion_Blender_Verificada.json. Se abren las otras dos escenas sin reproducirlas simultáneamente.
