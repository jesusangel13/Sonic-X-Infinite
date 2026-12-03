# Super Sally y salida de Infinite — 3 de diciembre de 2026

Cambios realizados en las cinemáticas Blender existentes, guardados en D, sin respaldos ni cambios en Steam o escenas jugables de Unity.

## Infinite

En `Production/WyvernCinematics/Wyvern_Ataque_Psiquico_QTE.blend`, escena `03_Ataque_Psiquico_QTE`, Infinite conserva la pose aprobada hasta el fotograma 650. Sale mediante arcos emisivos rojos y una contracción breve entre 651 y 664 (30 FPS). Desde 665 hasta 923 su malla y luz permanecen ocultas en vista y render. El efecto se mantiene dentro del encuadre durante su salida. Es una recreación visual propia; no se añadió audio ni una extracción nueva del juego. No hay choque de puños.

## Super Sally

Se conserva su acompañamiento completo en el ataque psíquico. Se añadió al archivo `Production/WyvernCinematics/Wyvern_SegundaFase_y_Remate.blend`, escena `02_Remate_Exito`, junto a Super Sonic durante los fotogramas 1–656. Se adaptaron 49 huesos corporales de las animaciones existentes a su rig, conservando proporciones, materiales y espadas. Es una adaptación personalizada, no una secuencia original del juego.

La escena `01_SegundaFase_bo2140` no contiene un actor Super Sonic y no recibió personajes adicionales.

## Cámaras y comprobaciones

Las curvas originales de Sonic, Wyvern y las cámaras se conservaron. En el remate se utilizaron copias de cámaras con el mismo ángulo y lente, ajustando traslación y retroceso para incluir a Sally. Se evaluaron matrices finitas en los 656 fotogramas del remate y se verificó que su cabeza no queda fuera del encuadre cuando la de Sonic está centrada. Algunos planos originales muestran personajes muy pequeños o fuera de cámara: Sally acompaña ese montaje y no se forzó un primer plano en esos tramos.

Se verificó la ausencia de Infinite en los 259 fotogramas restantes desde 665. Se revisaron renders de su salida y del remate en 30, 160 y 300. No se ejecutó una prueba de gameplay en Unity ni se afirma una revisión visual manual de cada fotograma. Registros detallados en `Production/WyvernCinematics/Infinite_Salida_Teletransporte.json`, `SuperSally_Remate_Validacion.json` y `Sally_Infinite_Actualizacion_Final.json`.

Los informes antiguos del choque y de Infinite flotando hasta el final quedan sustituidos por esta revisión.
