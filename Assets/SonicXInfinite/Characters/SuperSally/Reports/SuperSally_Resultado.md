# Super Sally — rig, pintura y animaciones adaptadas

Produccion Blender: `D:/SurgeEngine-main/SurgeEngine-main/Production/SuperSally/SuperSally_Wyvern_Revision.blend`.

Pestanas creadas: **01_SuperSally_Modelo**, para revisar el personaje y su vuelo en reposo; **02_SuperSally_Wyvern**, para la variante de la cinematica con Sally. La cinematica original con Super Sonic no fue sobrescrita. El archivo fuente de Sally tampoco se modifico.

## Modelo y apariencia

Se reutilizaron las diez mallas y 11.748 vertices de `Sally_Avatar_Expresiones_V6.blend`, sin las espadas ni objetos auxiliares. Se conservaron UV, dedos, controles faciales, pelo y cola. Se prepararon albedos nuevos en D: pelo blanco con matiz cian, pelaje rosado y cola blanca-cian. Se conservaron ojos cian, ropa azul y detalles blancos de botas y guantes. La geometria del modelo existente se conserva; no es una reconstruccion exacta de la ilustracion.

## Esqueleto y animaciones

El rig contiene los 182 nombres y relaciones canonicas del esqueleto de Super Sonic. Se adaptaron 49 articulaciones corporales a las proporciones de Sally y se conservaron sus articulaciones adicionales de rostro/pelo/cola: 224 huesos en total. Las articulaciones agregadas sin pesos no deforman la malla.

Las rotaciones acumuladas de la cinematica se adaptaron al reposo de Sally y se hornearon. Se mantiene la longitud de sus extremidades. No se deben asignar directamente clips crudos de Super Sonic a este reposo distinto; usar los clips SuperSally exportados. Las expresiones faciales particulares de Sonic no se convierten automaticamente en expresiones equivalentes de Sally.

Clips para Unity:

- `SuperSally_Idle_Vuelo`: 62 fotogramas, en el sitio, bucle.
- `SuperSally_Wyvern_Entrada`: 415 fotogramas.
- `SuperSally_Wyvern_Respuesta`: 64 fotogramas.
- `SuperSally_Wyvern_Contraataque`: 325 fotogramas.

La variante Blender reproduce el montaje completo de 923 fotogramas. El personaje cinematografico usa un factor de proporcion para igualar el tamano de Super Sonic. El modelo para juego conserva la escala nativa de Sally.

## Unity

Modelo y cuatro FBX animados importados como **Generic**, sin forzar Humanoid. Se crearon materiales compatibles con el pipeline, un Animator Controller con cuatro estados independientes y `Prefabs/SuperSally_Visual.prefab`. El estado inicial usa el vuelo en reposo y no activa Root Motion.

Unity 6000.4.8f1 termino la importacion por lotes con codigo 0. Avatar valido; diez SkinnedMeshRenderers; cuatro clips diferenciados. Se muestrearon las animaciones en el Editor y se comprobaron las mallas con BakeMesh. No se sustituyo al jugador ni se agrego Sally a niveles existentes. La conexion a controles, habilidades y seleccion de personaje sigue pendiente; no se realizo Play Mode.

## Validaciones y limites

Los cuatro FBX se reimportaron en Blender: 224 huesos, pesos validos para los 11.748 vertices y curvas de animacion presentes. Se evaluaron principio, mitad y final de cada clip con matrices finitas. Esto no garantiza ausencia de penetraciones en cada pose; se requiere revision visual del usuario.

Se revisaron renders del modelo frontal y de la cinematica en 20 y 450. Registros detallados: `SuperSally_Validacion.json`, `SuperSally_FBX_Reimportacion.json`, `SuperSally_Movimiento_923.json` en la carpeta de produccion, y `Unity_Importacion.txt` en esta carpeta.

Los materiales y movimientos son adaptaciones para esta superforma; no se presentan como recursos oficiales de Super Sally. Se conserva la atribucion de la base indicada en `D:/Sally_Acorn_Blender/11_Informes/Sally_Acorn_Resultado.md` (modelo suministrado, mikomagallona, CC BY 4.0). La validacion de distribucion del personaje y animaciones propietarias queda fuera de esta preparacion local.

Todo lo nuevo se guardo en D. No se crearon ZIP, respaldos masivos ni `.blend1`.

Comprobacion posterior: se evaluaron los 923 fotogramas de la variante Blender con 224 huesos y matrices finitas. Se generaron renders adicionales de 75, 350, 650 y 923. La prueba de reimportacion FBX y la importacion Unity finalizaron; el Editor confirmo los cuatro nombres de clips independientes. La ventana Blender quedo abierta con ambas pestanas.


## Espadas restauradas

Se recupero la malla original Espadas originales de Sally (dos hojas, 120 vertices) del archivo fuente V6. Se conservaron sus pesos, adaptando los nombres de articulaciones al rig actual. Las espadas estan presentes en el modelo de revision y en la variante cinematografica; material cian con emision suave. Se actualizo el mismo FBX y prefab, conservando sus GUID. El modelo actual tiene 11 mallas y 11.868 vertices con pesos validos. La reimportacion Blender y el muestreo Unity de los cuatro clips finalizaron; Avatar valido. No se modificaron los clips, el modelo fuente ni la cinematica original.

