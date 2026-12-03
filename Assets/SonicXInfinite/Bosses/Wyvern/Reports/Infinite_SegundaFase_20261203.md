# Infinite sobre Wyvern en la segunda fase

Archivo modificado: `Production/WyvernCinematics/Wyvern_SegundaFase_y_Remate.blend`. Escena: `01_SegundaFase_bo2140`, 631 fotogramas a 30 FPS. Se reutilizaron el modelo, rig y materiales de Infinite ya preparados.

Se revisó la grabación `20261203-1401-05.2872165.mp4` (5,97 segundos) con muestras durante toda su duración. Muestra a Infinite flotando y recogiendo el cuerpo durante una carga roja. Se compararon poses de cuatro clips existentes y se utilizó `inf2_tackle_sv_start__9fea76fbcfa9`, precedido por `inf2_idle_loop__d9e1b9f95638`.

Montaje adaptado: levitación 1–50; recogida de brazos y piernas 51–121 usando la primera mitad del clip de preparación; pose de carga mantenida 122–631 con flotación sutil. La temporización está adaptada al montaje de Wyvern, no reproduce un evento original completo del juego. El halo de arcos rojos emisivos es una recreación propia, no una extracción del efecto del video.

Infinite sigue la cabeza animada de Wyvern con separación vertical aproximada de 32 unidades y escala visual 18, acorde con la convención ya usada en los planos generales. Los planos originales de detalle del cuerpo pueden dejarlo fuera del encuadre. Se ajustaron copias de cámaras mediante retroceso cuando la cabeza está en plano; se conservaron las curvas originales y los ángulos/lentes.

Se corrigió además el nodo Render Layers del compositor de la segunda fase: estaba apuntando a la escena del remate y ahora referencia su propia escena. El compositor del remate no se modificó.

Se comprobaron las matrices de los huesos y la separación sobre Wyvern en los 631 fotogramas. Se revisaron renders de presentación y carga, incluidos 20, 100 y 115. Los valores finales y capturas están registrados en `Production/WyvernCinematics/Infinite_SegundaFase_Validacion.json`. No se ejecutó una prueba de Unity Play Mode ni se afirma coincidencia exacta con todos los efectos del video.

El remate con Super Sally y la desaparición de Infinite en el archivo del ataque psíquico permanecen conservados. Todo guardado en D, sin respaldos ni cambios en Steam o niveles de Unity.

## Corrección: liberación del poder
La pose de carga sostenida fue rechazada por el usuario. Se sustituyó por una secuencia completa: carga hasta 100, apertura animada del cuerpo y brazos de 101 a 138, onda esférica roja transparente que se expande entre 106 y 130 y desaparece desde 131, seguida de la animación nativa de levitación desde 138. La liberación es una adaptación original de poses y rotaciones, no un clip oficial adicional extraído. Los arcos previos se contraen y desaparecen al liberar el poder.
Se comprobaron matrices finitas durante los 631 fotogramas y una separación vertical mínima de 30,80001 unidades. La distancia entre manos pasa de 9,58531 a 11,59203 unidades durante el gesto. Se revisaron renders 113 y 120 mostrando la expansión, además de generar 100 y 145. Registro actualizado en Infinite_SegundaFase_Validacion.json. No se ejecutó Unity Play Mode para este cambio de Blender. Esta corrección sustituye la descripción anterior de una pose sostenida hasta 631.

## Sustitución por el evento original de Sonic Forces
La liberación corporal recreada fue sustituida por inf3_ev01.anm.hkx, identificado en las copias de estudio de Infinite y en su inventario de extracción del paquete Infinite.pac. No se modificó la instalación original de Steam. Se reutilizó el clip preparado D:/SonicForces_Blender_Study/03_Blender/Infinite_Animations/Clips/chr_infinite/inf3_ev01__d9e199222a7e.blend, que no estaba entre las 19 acciones de la biblioteca resumida inspeccionada inicialmente.
Se compararon poses del evento original en siete momentos y medidas densas entre 260 y 377. La recogida llega aproximadamente a 318; las manos y piernas se abren entre 318 y 334, coincidiendo con el gesto de la nueva referencia. Se conservaron exactamente las curvas de huesos originales, comprobadas mediante firma antes y después de preparar la acción. Se retiraron la capa IK de apertura y el uso de tackle como sustituto del evento.
Se utiliza el fragmento original 123–377 para omitir parte de los gestos de diálogo iniciales. Los fotogramas de estudio a 60 FPS se reproducen en 1–128 a 30 FPS con escala temporal 0,5, sin alterar las curvas corporales. La descarga corresponde aproximadamente a 99–107 de la cinemática. Después vuelve la levitación nativa. El efecto expansivo sigue siendo una recreación y se sincronizó con esa descarga; no se presenta como efecto original extraído.
Se evaluaron 631 fotogramas y la conservación de curvas de otros actores/cámaras. En 97 y 107 la separación de manos pasa de 7,81717 a 12,22388 unidades; también se comprueba la apertura de las piernas. El registro incluye SHA-256 del HKX original de estudio y de las curvas de pose. Capturas revisadas: carga 97 y descarga 107. Estos cambios sustituyen los apartados anteriores que describían una apertura corporal creada manualmente.
