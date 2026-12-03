# Sir Lancelot Shadow — combate en Radical Highway

El encuentro está integrado en la **plaza final existente S39**, antes de la meta. No se añade carretera. La escena de gameplay sigue siendo `Assets/Source/Scenes/Stages/radicalHigh.unity`; el visor `SirLancelot_AnimationTest` se conserva.

## Cómo jugar

Llega a la plaza final. La entrada muestra a Shadow, guarda la espada en su espalda y presenta su vida. Esquiva las líneas doradas y los impulsos; durante «¡AHORA!» salta y usa el Homing Attack habitual de Surge. Boost, pisotón y barrido también cuentan cuando existe una ventana de vulnerabilidad. Los ataques durante la protección del jefe no reducen vida. La vida inicial es 12 y hay invulnerabilidad temporal entre impactos.

Para probar sin recorrer el nivel entero: **Sir Lancelot → Combate → Jugar directamente el encuentro**. Es una herramienta de Editor: coloca al Sonic original al comienzo de la plaza y entrega 30 anillos solo para esa prueba. El juego normal no recibe esos anillos extra.

La segunda fase aparece a media vida. Activa las alas del rig existente y alterna la pose de vuelo con Doom Spears y una embestida aérea con el clip `homing attack`. Hay recuperaciones entre ataques.

## Animaciones y espada

El controlador de combate es una copia organizada del Animator existente. Conserva los once clips originales y sus submáquinas. El visor y sus recursos originales permanecen sin cambios. El código selecciona estados y sincroniza las acciones; no anima manualmente los huesos.

Se utilizan `boost`, `shadow patinaje`, `golpes coonsecutivos espada`, `doom spear`, `shadow alas`, `Pose Vuelo con las alas`, `homing attack` y `pose victoria`. No se encontró un clip independiente de desenfundado, Idle o derrota. La pausa y la derrota sencilla usan una pose de referencia del clip original `caminata`, detenida mediante un parámetro del Animator, sin crear un clip de relleno. Los demás clips siguen disponibles en el controlador.

Existe una sola espada. El anclaje de espalda depende de `mixamorig:Spine2`; el de mano reutiliza `mixamorig:RightHand` y su orientación original. El cambio a mano sucede al 12 % del combo. Los impactos se activan al 30 %, 52 % y 74 %. Al finalizar, vuelve a la espalda. Es una sincronización por tiempo normalizado equivalente a eventos, con reproducción a velocidad 1 en combate.

El Boost posee su estado durante el impulso y la desaceleración. El clip original tiene Loop Time; no sale automáticamente hacia caminata. No se cambia el rig ni se habilita Root Motion.

## Doom Spears

Se reutiliza el FBX 3D creado en Blender: una malla, cinco materiales HDRP y 36 huesos. Se conservan la punta, los fragmentos negros, las espirales y la animación geométrica. El pulso de emisión se reconstruye en Unity mediante propiedades por material; el shader y compositor de Blender no se transfieren automáticamente.

Hay ocho proyectiles reutilizables y cuatro impactos reutilizables. La preparación muestra una línea hacia la posición real de Sonic; fija la dirección durante los últimos 0,3 segundos y vuela en línea recta. Las superficies interceptan el proyectil. El daño utiliza **CharacterLife.TakeDamage**, los anillos y la invulnerabilidad originales de Sonic.

## Finales, audio y reintento

Si Sonic muere, se detienen los ataques y la reaparición automática queda suspendida para ese encuentro. Se reproduce `pose victoria`, se lanza la única espada mediante una trayectoria breve y aparece **FIN DEL JUEGO**. El fondo es la ciudad real, vista desde una cámara independiente añadida para la secuencia. Las cámaras existentes no se reconfiguran. La interfaz habitual se oculta temporalmente durante la secuencia y vuelve al reintentar.

Reintentar restablece vida, rig, posición, alas, espada, controles, música y proyectiles. El combate vuelve a su entrada. Hay doce anillos del prefab original en los laterales de la plaza; se restablecen al reintentar, sin añadir otro sistema de salud. Volver al menú y Salir del nivel descargan el nivel mediante el SceneLoader original y llevan al menú principal; no cierran Unity ni la aplicación.

Si gana Sonic, se deshabilitan los ataques de Shadow y se activa la **meta original y su pantalla de resultados**, con su animación y puntuación existentes. La meta permanece bloqueada mientras el jefe no ha sido vencido.

La música original se conserva y se desvanece al finalizar. Los siete sonidos breves del jefe son síntesis original de energía/espada; se reutiliza el impacto existente del nivel. No se sustituye el tema de Radical Highway.

## Ajustes

Selecciona el objeto **Sir Lancelot Shadow — Jefe de Radical Highway** dentro de **Sir Lancelot — combate integrado**. El Inspector expone vida, daño por impacto, invulnerabilidad, recuperación, velocidad de patinaje, velocidad/duración de Boost, alcance de espada y referencias de efectos/audio. El prefab y los recursos nuevos están en `Assets/Source/Characters/SirLancelotShadow/Boss`.

El límite superior se mantiene en 120 FPS. La medición real del Editor de esta sesión fue aproximadamente **27,9 FPS durante 24 segundos** en la plaza, incluyendo el coste del Editor y del escenario completo. No se afirma que el juego alcance 120 FPS estables; hace falta perfilar una compilación para esa meta.

## Respaldo y comprobaciones

El respaldo previo está en `Backups/LancelotBoss_20261020_before_combat`: escena original, carpeta original del personaje, auditoría, capturas y pruebas. La comparación de la escena conserva sus 14.405 bloques anteriores; únicamente se amplía la lista de raíces con el grupo del jefe. Los recursos originales del personaje se comparan sin cambios.

`combat-tests.txt` registra pruebas reales en Play Mode del rig, espada única, Boost completo, apuntado/fijación, pérdida de anillos, alas, Homing físico, IA autónoma, cambio de fase, derrota de Sonic, lanzamiento, reintento y resultados de Sonic. `menu-tests.txt` registra las pruebas de los botones y de la transición real al menú. Los scripts de validación son herramientas de Editor y no ejecutan pruebas en una compilación del juego.

