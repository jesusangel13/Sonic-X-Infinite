# Infinite acompañando a Wyvern — experimento reversible

Archivo editado: `Production/WyvernCinematics/Wyvern_Ataque_Psiquico_QTE.blend`.
Escena: `03_Ataque_Psiquico_QTE`. Todo el añadido está en **INFINITE_Experimento**.

Se añadió un único modelo con rig de Infinite procedente de la biblioteca existente:
`D:/SonicForces_Blender_Study/03_Blender/Infinite_Animations/Bibliotecas_por_Rig/chr_infinite.blend`.

Clips reutilizados:

- `inf3_idle_loop`: levitación inicial.
- `inf3_move_fast_start`: transición hacia vuelo rápido.
- `inf3_move_fast_loop`: ascenso.
- `inf_w6ev_fly_loop`: vuelo de la picada.

Se conservaron los canales corporales de las acciones copiadas. Los canales de transformación del objeto se separaron para que una trayectoria externa controle el desplazamiento. No se sobrescribió la biblioteca fuente ni se crearon animaciones oficiales nuevas.

## Movimiento añadido

- Fotogramas 1–62: Infinite levita junto a Wyvern.
- 63–75: vuelta rápida de 180 grados (0,4 segundos a 30 FPS).
- 76–84: se orienta cabeza arriba y entra en el ascenso.
- 85–116: vuelo vertical junto al ascenso del titán.
- 117–142: giro progresivo desde la subida hacia la orientación de vuelo de Wyvern; el inicio de la orientación descendente real está en 137.
- 143–415: acompaña la dirección e inclinación de la cabeza de Wyvern, incluida la picada.
- Desde 416: se oculta, conservando el resto del forcejeo y contraataque anterior.

Infinite sigue la posición de Head con una separación mundial fija (25, -10, 5) y escala uniforme de 18. Se eliminó la rotación de ese desplazamiento con la cabeza: ya no describe una órbita lateral cuando Wyvern gira. Su posición no depende de la cámara. Antes de subir ejecuta una vuelta explícita de 180 grados, después orienta el cuerpo verticalmente y finalmente se alinea con la dirección entre Head y Eff_Mouth para la picada. Se distinguió el corte de coordenadas del fotograma 117 de la inclinación descendente real en 137. Es una adaptación personalizada, no una trayectoria original de Infinite ni una IA de vuelo. Cuando la cámara muestra a Sonic o aleja al titán, Infinite puede salir del plano junto con Wyvern; no se fuerza su posición en pantalla.

Los materiales Principled de Infinite se adaptaron con las texturas PNG ya preparadas en D. Se copiaron únicamente las utilizadas a `Production/WyvernCinematics/Infinite_Textures/`. No se modificaron materiales de Sonic ni Wyvern.

## Verificación

- Evaluación de los 923 fotogramas: matrices finitas en los 179 huesos de Infinite.
- Un rig de Infinite; cuatro tramos de animación; escala uniforme.
- Comprobación de visibilidad inicial y ocultación desde el fotograma 416.
- Renders de comprobación de los fotogramas 63, 75, 85, 150 y 180. El plano de giro se ajustó para evitar que Infinite quedara oculto detrás de Wyvern. La visibilidad posterior depende del encuadre nativo.
- Verificación numérica de los 415 fotogramas de acompañamiento: separación mundial constante respecto a Head, vuelta de 180 grados, continuidad de cuaterniones y matrices finitas. Registro: `Infinite_Sincronia_Validacion.json`.
- Firma de los objetos originales, sus parentescos, materiales asignados y curvas de animación conservada antes/después: sin cambios en las pistas originales de Sonic, Wyvern ni las cámaras.
- Registro detallado: `Production/WyvernCinematics/Infinite_Validacion.json` y `Infinite_Acompanamiento.json`.
- Archivo actualizado abierto en una ventana nueva de Blender para revisión del usuario. No se declara una reproducción interactiva completa aprobada ni integración Play Mode de este añadido.

## Reversión

Ocultar **INFINITE_Experimento** tanto en viewport como en render, o retirar únicamente esa colección, devuelve la presentación sin Infinite. Los objetos y pistas anteriores permanecen en el mismo archivo. No se crearon ZIP ni respaldos masivos; se desactivó la generación de `.blend1`.

No se modificaron otras cinemáticas, escenas Unity, Steam ni los archivos fuente de Infinite.


## Aumento de tamano solicitado

Se aumento la escala uniforme de Infinite de 1,35 a 18 (13,33 veces). Se uso la altura proyectada de Sonic como referencia y se redujo la primera estimacion para evitar recortes en el giro cercano. Se bajo el desplazamiento vertical de 30 a 5 para encuadrarlo completo. Se conservaron el giro rapido, ascenso, picada y sus tiempos. Se revisaron renders de los fotogramas 20 y 75; la perspectiva hace variar el tamano relativo durante la toma. No se cambiaron Sonic, Wyvern ni sus camaras.


## Pose inicial y aura roja

Se compararon mediante renders seis variantes de reposo disponibles en la biblioteca chr_infinite. Se eligio inf2_idle_loop__d9e1b9f95638: manos abiertas, brazos separados y piernas juntas, similar a la imagen del usuario. Sustituye solamente el primer tramo (1-63); se conservan el giro rapido, ascenso, picada y escala 18.

ENCONTRADO: ef_bo_inf_aura01.cemt, ec_bo_inf_aura01.cemt y ec_bo_inf_aura_pointlight01.cemt en BossInfinite1st. El componente ec_bo_inf_aura01 referencia ef_y01_com_desert_smoke01. Se localizo su DDS BC7 en Phantom_Ruby/EffectCommon.

IMPORTADO: textura original convertida sin modificar el DDS, mediante la DLL texconv del complemento DDS existente y FFmpeg; PNG local en Infinite_Textures. No se reinstalaron herramientas.

ADAPTADO: ocho tarjetas de humo con atlas 8x8 animado, tinte rojo-magenta y luz roja. El anclaje sigue Head/Hips del rig de Infinite durante su movimiento. Es una adaptacion Blender basada en la textura identificada; no ejecuta el emisor CEMT nativo ni pretende reproducir sus parametros originales completos. Tarjetas y luz se desactivan desde el fotograma 416 junto con el personaje.

REVISADO: renders del inicio (fotogramas 1 y 20), pose abierta y aura visibles. Pendiente aprobacion visual del usuario al reproducir toda la secuencia. La integracion Unity de este añadido permanece fuera de esta revision Blender.

## Seguimiento lateral de la caida — revision posterior

Esta revision sustituye la ocultacion en 416 descrita anteriormente. Infinite y su aura permanecen activos hasta el fotograma 923; se ocultan en 924. El bucle original inf_w6ev_fly_loop continua desde 137 hasta 924, sin reiniciarse en los cambios de camara.

Se conserva la pose inicial inf2_idle_loop, escala 18, giro rapido y ascenso. Entre 117 y 137 se interpola hacia una separacion de 34 unidades al costado y 6 hacia delante de Head. El eje lateral se calcula proyectando el eje X mundial perpendicularmente a Head-Eff_Mouth para evitar cambios arbitrarios de lado. Despues Infinite sigue la posicion y orientacion del titan durante el descenso y planos siguientes.

Se extendio el anclaje Head/Hips del aura a los 923 fotogramas y se orientaron sus tarjetas hacia la camara activa en cada tramo. No se alteraron pistas de Sonic, Wyvern ni camaras originales.

PRUEBAS: evaluacion de 923 fotogramas, huesos finitos, seguimiento lateral comprobado numericamente, continuidad de visibilidad y cuatro tramos NLA. Renders de 260, 415, 450, 650 y 850. En planos generales los personajes quedan pequenos, y en primeros planos Infinite puede quedar tapado parcialmente por Sonic, Wyvern o el borde del encuadre; se conservan las camaras nativas. Esta revision no constituye aprobacion de reproduccion interactiva completa ni integracion Unity.

Registros actuales: Infinite_Caida_Validacion.json, Infinite_Validacion.json e Infinite_Sincronia_Validacion.json. La coleccion INFINITE_Experimento sigue permitiendo retirar todo el añadido.
