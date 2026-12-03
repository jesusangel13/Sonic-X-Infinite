ESTADO: SUSTITUIDO. El usuario rechazo la toma aparte y el golpe a la cara. Consultar Choque_Punos_En_Plano_20261202.md para el resultado actual.

# Sally junto a Sonic — intercambio con Infinite

Archivo modificado: `Production/WyvernCinematics/Wyvern_Ataque_Psiquico_QTE.blend`, escena original `03_Ataque_Psiquico_QTE`. No se sustituyo Sonic. Se anadio la coleccion SUPER_SALLY con el personaje, su pintura y sus espadas, procedentes de la variante ya preparada.

## Montaje

- Sally acompana a Sonic antes y despues del intercambio.
- Fotogramas 480–598: plano propio durante el tramo de forcejeo; Sally e Infinite se enfrentan, con Sonic visible al costado cuando lo permite el encuadre.
- 480–525: preparacion con el puno derecho recogido y guardia; energia roja para Infinite y cian para Sally.
- 526–542: Sally avanza y extiende el brazo.
- 542: contacto del puno con un punto en la superficie frontal de la mascara; destello breve sin textura.
- 543–588: reaccion de Infinite con `inf3_damage_01` y desplazamiento de retroceso; Sally recoge el brazo.
- Desde 599: vuelve el montaje nativo y el acompanamiento junto a Sonic/Wyvern.

Se inspecciono `chr_supersonic@combo_punch01.fbx` y se preparo una prueba retargetada. El resultado final usa las poses de vuelo ya aceptadas y rotaciones de brazo calculadas con las posiciones reales de hombro, codo y muneca, horneadas en acciones nuevas. Esto evita que las longitudes de visualizacion de los huesos GLTF de Sally se interpreten como longitudes anatomicas. Es una coreografia personalizada, no una secuencia oficial recuperada. Se conservaron los clips de prueba editables.

En el plano cercano Infinite usa una escala fisica de 0,85, en lugar de la convencion 18 de sus planos lejanos. Los cambios ocurren en los cortes 480 y 599 para mantener un tamano aparente compatible con Sally y permitir un contacto fisico entre sus manos/cabeza. No modifica ninguna escala de gameplay.

La hoja derecha de Sally se retrae entre 480 y 598 y se despliega de nuevo hasta 605. La hoja izquierda sigue visible. Se hace para que el golpe sea con el puno y no una estocada; el modelo para Unity y su version separada conservan ambas espadas.

## Efectos y camaras

Se desactivaron las tarjetas texturizadas de humo de Infinite y la coleccion SUPERSONIC_VFX_Adaptados, que producian manchas oscuras o ruido. Se conservaron como datos editables. El intercambio usa arcos y destellos de geometria emisiva sin texturas ni planos transparentes. No se afirma que reproduzcan el sistema CEMT original.

Se sustituyeron solamente los marcadores de las camaras repetidas del tramo 480–598 por una camara nueva de duelo. Sus nombres y tiempos anteriores se registraron en Sally_Infinite_Duelo_Validacion.json. Las curvas y objetos de las camaras nativas, Sonic y Wyvern permanecen sin cambios; se comprobo su firma.

## Comprobaciones

- Evaluacion numerica de los 923 fotogramas de Sonic, Wyvern, Sally e Infinite: matrices de huesos finitas.
- Contacto evaluado con la muneca y un desplazamiento de nudillos sobre el punto frontal de la mascara; error detallado en el JSON de validacion.
- Renders revisados de 20, 490, 542 y 560: acompanamiento, carga, impacto y retroceso. Se corrigieron una prueba con brazos demasiado abiertos y una superposicion excesiva de cabezas.
- No hay tarjetas de humo problematicas activas en la version final.
- Se guardo en D y se abrio Blender antes del intercambio para revision.

Pendiente de aprobacion visual del usuario y ajuste fino de contactos/espadas en toda la reproduccion interactiva. Esta revision es de Blender: no incorpora el nuevo duelo a Unity, no implementa dano jugable ni agrega audio. No modifica niveles ni la version separada SuperSally_Wyvern_Revision.blend. No se crearon ZIP ni respaldos masivos.

