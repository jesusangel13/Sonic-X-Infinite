# Música de Radical Highway — 24/11/2026

Escena: `Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity`.

Se copió el MP3 aportado por el usuario desde Descargas a `Escenarios/RadicalHighway/Audio/RadicalHighway_Rydeen_User.mp3`, dentro de esta integración en D. Los SHA256 de origen y copia coinciden; el original no se modificó. Duración importada 166,008 segundos, estéreo, 44100 Hz. Importación en streaming, salida al grupo de música del mezclador existente, volumen 0,55, sonido 2D y bucle activo.

`RadicalAct1Music` inicia una sola reproducción al entrar en la escena, detiene el emisor de fondo de Stage si está presente, detiene la pista al llegar a Goal y al desactivarse o salir de la escena. No se modificaron el controlador de Sonic, cámaras, trampolines, música de otros niveles ni los sistemas de Silver y Shadow. El menú sigue apuntando al nivel anterior, como antes de esta modificación.

Prueba real en Play Mode: una fuente para esta pista, un inicio de reproducción, señal de audio medida (pico 0,527), reproducción activa y bucle confirmado. Para comprobar el límite del bucle se avanzó únicamente durante el ensayo a los últimos 0,4 segundos; se observó el regreso al inicio manteniendo la reproducción y sin otra llamada a Play. Al cambiar el estado de Stage a Goal durante la prueba, la pista se detuvo. No se escuchó manualmente toda la canción. Registro de errores de la prueba vacío y sin firmas de error nuevas en el segmento posterior de Editor.log. Hubo un error de compilación inicial por un nombre ambiguo en la herramienta de Editor; quedó corregido antes de esta prueba y del guardado final.

Evidencia: `Logs/RadicalReplacement_20261124/Music/setup.json`, `playback.json`, `end.json`, `errors.txt`, `editor_new_errors.json` y `source_hashes.json`.
