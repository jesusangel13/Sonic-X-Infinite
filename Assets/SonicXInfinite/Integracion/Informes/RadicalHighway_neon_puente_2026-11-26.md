# Neón del acceso y túnel — 26/11/2026

Escena principal: `Assets/Source/Scenes/Stages/radicalHigh.unity`. Esta escena es la versión vigente; no se volvió a copiar encima la escena de integración anterior.

Se localizaron el túnel `RH1_00389_w06a10_s15_tunnel01`, los paneles y la estructura de acceso `RH1_00350_w06a10_s15_course01`, las balizas y sus materiales. Se aprovecharon las texturas emisivas originales ya importadas de túnel, flechas violetas, peaje y lámparas. Se clonaron los materiales para asignarlos únicamente a esta zona: 13 slots luminosos, sin modificar los materiales compartidos de otras escenas.

Se agregaron nueve luces locales HDRP: tres cálidas dentro del túnel, dos azules en su entrada, un foco descendente sobre el acceso, una luz violeta junto a sus paneles y dos balizas del peaje. Se derivaron sus posiciones de las mallas y lámparas existentes. Sombras dinámicas desactivadas en estas luces; no se modificaron colliders, muelles, cámaras de gameplay, música ni controlador del personaje. No se activó niebla volumétrica adicional ni se certificó rendimiento a 120 FPS.

Se comprobó visualmente en Scene View que el ventilador, techo, señales, paredes y carretera reciben iluminación; se mantuvo contraste con el ambiente nocturno. Se inició además Play Mode sobre la escena principal. Evidencia de configuración: `Logs/RadicalBridgeNeon_20261126/applied.json`, inventario `audit.json`. No se recorrió el nivel completo para esta mejora visual localizada.

En Play Mode se observó a Sonic en el riel y después en la carretera frente a los cuatro paneles violetas encendidos. Al salir de Play Mode apareció MissingReferenceException en CameraStateMachine.RememberRelativeData, invocado por ChangeVolumeCamera.OnDisable al desmontar una cámara. No se modificó ese sistema compartido durante esta tarea de iluminación. El aviso queda pendiente; no se presenta la ejecución como libre de errores. Registro y detalle: play_check.json y Editor.log.

