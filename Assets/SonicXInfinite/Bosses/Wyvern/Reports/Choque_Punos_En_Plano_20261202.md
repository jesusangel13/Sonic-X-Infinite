# Correccion: choque de punos dentro del plano original

Esta revision sustituye el montaje descrito en Duelo_Sally_Infinite_20261202.md. Se elimino el plano independiente de 480–598, el golpe a la cara y la reaccion de dano/retroceso de Infinite. La camara Camara_Sally_Infinite ya no existe en la escena.

Archivo actual: `Production/WyvernCinematics/Wyvern_Ataque_Psiquico_QTE.blend`, escena `03_Ataque_Psiquico_QTE`.

## Resultado

Sonic sigue enfrentandose a Wyvern en su montaje original. Sally lo acompana al costado. En el mismo plano de Wyvern de la referencia del usuario, Sally e Infinite preparan y extienden los brazos; sus punos se encuentran en 650, permanecen enfrentados brevemente y luego se separan. No hay golpe a la mascara, lanzamiento del personaje ni animacion de derrota de Infinite.

La preparacion/choque ocupa 620–690. Infinite se coloca junto a Sally y cerca del enfrentamiento con Wyvern desde el corte nativo 599. Se conserva su vuelo anterior. La coreografia de brazos es una adaptacion con rotaciones horneadas, no una animacion oficial atribuida al juego original.

La hoja derecha de Sally se retrae durante el intercambio y vuelve a desplegarse en 692; la izquierda permanece visible.

## Encuadre y efectos

Se restauraron los marcadores de las camaras nativas del forcejeo. Se crearon versiones de encuadre de esas camaras que conservan exactamente sus angulos y lentes. Solo se desplazan lateralmente o hacia atras en primeros planos que cortaban a Sally. En el contacto de 650 no fue necesario corregir la posicion: el angulo y el plano de Wyvern son los originales. No se inserta una toma aislada de los dos personajes.

Se mantienen desactivadas las tarjetas texturizadas que provocaban manchas. Hay un destello breve de geometria en el punto de choque, sin planos transparentes. El material de la esfera recreada de energia de Wyvern se paso a BLENDED para reducir el tramado de transparencia en vista previa.

## Verificacion

- Distancia entre los dos puntos de nudillos en el contacto: 0,000008844 unidades aproximadamente.
- 923 fotogramas evaluados con matrices finitas de Sonic, Wyvern, Sally e Infinite.
- Firma de curvas de actores y camaras originales conservada.
- Diferencia angular maxima entre las camaras de encuadre y sus fuentes: 0.
- En 731 fotogramas donde Sonic esta centrado, el centro de la cabeza de Sally permanece dentro de camara. En las tomas que muestran otro elemento puede no aparecer ninguno de los protagonistas.
- Renders revisados de 450, 620 y 650: Sally visible junto a Sonic y choque dentro del encuadre de Wyvern. No constituye una aprobacion visual de cada fotograma ni una prueba Unity Play Mode.

Registro: `Production/WyvernCinematics/Choque_Punos_En_Plano.json`. El informe/JSON del duelo anterior se marcaron como sustituidos. Todo en D; sin cambios en niveles, modelos fuente ni prefab jugable de Sally.

## Pose de picada de Infinite durante el choque

Se retiro la sobreescritura de reposo/carga erguida que se habia aplicado en 599-700. El cuerpo vuelve a usar inf_w6ev_fly_loop durante toda la fase. Se alinea su eje cabeza-cadera con la direccion descendente de Sally/Sonic, manteniendo el pecho orientado hacia el oponente cuando la geometria lo permite. Solo el brazo derecho y sus dedos se ajustan para conectar el choque; el brazo izquierdo y las piernas mantienen la animacion original de vuelo.

Se conservaron el punto del hombro, las camaras, el montaje y el contacto. Se evaluaron 325 fotogramas de alineacion: producto escalar minimo 0,999999856. Distancia de contacto resultante aproximada 0,01283 unidades. Renders revisados en 620 y 650: Infinite queda en vuelo cabeza adelante, sin la postura vertical anterior. Datos en infinite_flight_revision de Choque_Punos_En_Plano.json.


## Correccion de inclinacion segun las dos capturas

La orientacion paralela a Sally de la revision anterior fue rechazada por verse horizontal. Se sustituyo por una picada pronunciada cabeza abajo en el plano nativo: cuerpo/pies arriba y hacia la derecha, cabeza hacia Sally. Se conserva inf_w6ev_fly_loop para el cuerpo. Sally dirige el puno hacia arriba e Infinite hacia abajo; el contacto sigue siendo entre los dos punos y no contra la cara. Camaras, Sonic y Wyvern no se modificaron en esta correccion.

Se evaluaron 325 fotogramas de direccion: alineacion minima 0,999999829 con la referencia de picada. Contacto de nudillos en 650: error aproximado 0,00001696 unidades. Renders revisados de 620 y 650, preparados tambien para 680. Esta revision sustituye la orientacion descrita en el apartado anterior; datos actuales en steep_dive_reference de Choque_Punos_En_Plano.json.

# Corrección de máscara — 3 de diciembre de 2026

Se añadió una capa de rotación de Head entre los fotogramas 599 y 923 para orientar la máscara de Infinite hacia abajo e izquierda, con la oreja circular a la derecha del encuadre, siguiendo la segunda referencia del usuario. La corrección anterior de picada no debe interpretarse como una solicitud de invertir la cara.

Se conservan la trayectoria de vuelo, el cuerpo, el choque de puños, Sally y las cámaras originales. La posición de la cabeza no cambió en los 325 fotogramas comprobados. Separación del contacto calculado de los puños en el fotograma 650: 0.00001696 unidades. Se revisaron renders de los fotogramas 620 y 650. No se ejecutó una prueba de Unity Play Mode para este ajuste de Blender.


## Sustituido: Infinite flotando sin choque (3 de diciembre de 2026)
Por nueva indicación del usuario se retiraron las dos capas de brazos/dedos del choque, se desactivó su destello y se restauró la espada derecha de Sally. Infinite conserva la pose de vuelo y la corrección de máscara, y acompaña la cabeza de Wyvern desde un lateral, separado de Sally. Se comprobaron matrices finitas en 923 fotogramas y la firma de curvas originales de Sonic, Wyvern y cámaras permanece intacta. Se generaron renders en 620, 650 y 750; se revisó el encuadre de 650. Registro actual: Production/WyvernCinematics/Infinite_Flotando_Sin_Choque.json. La descripción de choque anterior queda sustituida. No se ejecutó Unity Play Mode para este cambio de Blender.
