# Sonic X Infinite — menú principal

Escena: Assets/SonicXInfinite/Scenes/MainMenu/SonicXInfinite_MainMenu.unity.
El acceso existente por MainMenu redirige a esta escena. Los niveles siguen utilizando su selector y SceneLoader originales. El menú utiliza un escenario 3D pequeño; no carga Radical Highway.

## Controles y contenido
- Jugar: transición dimensional y selector original de niveles.
- Continuar: desactivado; el proyecto no contiene un sistema de partidas de campaña compatible.
- Opciones: las cinco categorías originales de Surge Engine, en español.
- Créditos: atribuciones generales confirmadas y espacio para completar colaboradores.
- Salir: termina Play Mode en el Editor; Application.Quit en la compilación.
- Ratón, teclado y navegación original del Input System. Tecla de retorno: TAB dentro del Editor (comportamiento original del motor); ESC en la compilación. Mando: A/B o Cruz/Círculo según el dispositivo.

## Música
En Canvas / Sonic X Infinite — Main, componente InfiniteMainMenu, asignar la canción a Menu Song. Music Mixer está conectado al grupo Music de RadicalHighMix y respeta los ajustes de volumen. No se incluyó una canción nueva. El emisor musical anterior está desactivado únicamente en esta escena. La fuente local se destruye al cargar un nivel; no persiste ni se duplica. La música baja al abrir el selector y se recupera al volver al menú.

## Wallpaper y recursos
- Producción editable: D:/SonicXInfinite_Menu_Production/Blender/SonicXInfinite_Menu.blend.
- 480 fotogramas a 24 fps: 20 segundos; Sonic conserva su carrera original, muestreada en shape keys en Blender. En Unity se reproduce el clip original sonic_run sobre el rig original mediante Playables.
- Infinite: geometría original de pose iconica.fbx. El FBX phantom rubi también se inspeccionó: contiene el personaje completo y una toma de animación, no un cristal independiente. El cristal flotante del menú se modeló separadamente.
- Ocho grupos de torres seleccionados del archivo original de Radical Highway; carretera de presentación propia del menú. No se cambió ninguna carretera del gameplay.
- Vídeo alternativo: Wallpapers/Videos/Menu_Wallpaper_1080p.mp4. H.264, 1920x1080, 24 fps, 20 segundos, sin botones ni pista de audio. El menú usa la versión 3D en tiempo real; el vídeo queda disponible como alternativa.
- Logo original transparente reutilizado del proyecto web en D. La imagen de referencia completa no se utilizó como fondo.
- Las texturas del .blend están empaquetadas. Los materiales de Unity se reconstruyeron como HDRP; los nodos y Glare de Blender no se transfieren automáticamente.

## Verificación y respaldo
Backups/SonicXInfiniteMenu_20261031 contiene las escenas originales, configuración de compilación, informes, capturas por resolución, auditorías de Blender y una captura binaria del Profiler. Se probaron menú, opciones, créditos, retorno, selector, teclado y mando simulado mediante el Input System, además de 1920x1080, 2560x1440, 3840x2160, 1366x768 y 2560x1080. La prueba de mando simulado no sustituye la prueba de un mando físico. Las escenas originales de gameplay conservan su hash inicial. No se realizó una compilación standalone ni se garantiza 120 FPS estables en otros equipos.

Para restaurar la entrada anterior: recuperar MainMenu.before.unity en su ruta original y EditorBuildSettings.before.asset en ProjectSettings. Los archivos nuevos están separados en Assets/SonicXInfinite; no se movieron los recursos originales del motor.

También se verificó la carga real de Radical Highway desde su botón original, con cero errores de ejecución. El menú no conserva objetos ni fuentes de audio locales dentro del nivel. El límite de 120 FPS del menú conserva las opciones inferiores (por ejemplo, 60 FPS) y no reescribe la configuración guardada.
