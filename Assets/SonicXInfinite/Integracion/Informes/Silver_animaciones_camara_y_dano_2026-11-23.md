# Silver: animaciones, teletransporte, rodadura y cámara — 23/11/2026

Proyecto comprobado: D:\SurgeEngine-main\SurgeEngine-main, Unity 6000.4.8f1, HDRP, escena jefe. Se continúa la batalla existente. No se reemplazan el controlador, el rig, el HUD ni la música de Sonic. Copia dirigida anterior en Logs/SilverRevision_20261123/Antes; sin ZIP ni respaldos masivos.

## Investigación y validación

- Se revisaron 1.024 archivos de paquetes de la rama generations/raw, incluyendo sus partes .ar y los paquetes bsl, evSilver y silver. La búsqueda abarca nombres/referencias ASCII recuperables; no es una afirmación de haber decodificado todos los eventos propietarios.
- El inventario sigue conteniendo **44 acciones únicas por contenido**. No se hallaron nuevas acciones únicas compatibles del jefe. sv_move_b_loop es idéntica por SHA-256 a sv_move_b_big_loop. Las coincidencias parciales sv_ dentro de nombres sn_idle04_sv y blb_grip_sv pertenecen a Sonic/objetos, y no se importaron como Silver.
- Formato del cuerpo: Havok .anm.hkx con chr_Silver_HD.skl.hkx. No se trató como PXD. Se conservaron las conversiones existentes y sus tiempos en segundos. Los 60 FPS de estudio no certifican por sí solos el FPS original de cada HKX.
- **44 clips comprobados en Unity**, tres poses por clip, curvas presentes y vértices finitos; ninguno requiere Humanoid. Esto es una validación técnica, no una revisión artística completa de cada fotograma de las 44 acciones.
- **7 acciones principales revisadas visualmente en Blender 4.2.23**: damage_clash, damage_warp, move_b_warp, warp_appear, cutter_e, meteo_e y blast_e, con ocho muestras cada una.
- **14 FBX reimportados de nuevo en Blender**: las siete conversiones y sus siete archivos de retorno existentes. Todos conservaron 120 huesos, geometría finita y duración con error máximo inferior a 0,000001 s respecto al inventario. No se generaron nuevas exportaciones, modelos duplicados ni .blend1. Animaciones nuevas importadas esta revisión: **0**.
- Los datos de la cinemática ev430 y las animaciones de objetos se conservan separados del conjunto de 44 acciones del cuerpo. No se aplicaron clips de coches o escombros al rig de Silver.

Evidencia: inventario_archivos_actual.json, unity_clip_audit.json, clips_blender.json y validacion_fbx.json dentro de Logs/SilverRevision_20261123.

## Referencias comprobadas

Los tres MP4 locales se pudieron decodificar completos: 21,10 s, 7,70 s y 9,00 s, a 30 FPS. Se revisaron series que cubren su duración y tres secuencias importantes con 30 fotogramas consecutivos cada una. Contienen pausas y búsquedas del reproductor, por lo que no se usan como reloj exacto del motor original.

El video 1 muestra el recorrido, la formación y el Homing; el 2 permite ver a Silver cerca de los objetos y sus gestos, pero no toda la rodadura; el 3 muestra el corte bajo de energía por la carretera. También se abrió el video de SonicJGB en YouTube y se comprobó su tramo de impacto/caída aproximadamente entre 1:33 y 1:36, avanzando fotogramas con el reproductor pausado. Silver se desplaza hacia delante y Sonic recupera su carrera. No se descargó ese video ni se incorporó como gameplay.

## Implementación

**Animación:** se conserva el Animator Generic existente y la máquina de estados del encuentro. Un mezclador de Playables hace transiciones de 0,1 s entre clips, evitando recrear el grafo completo en cada gesto. No se añadió un segundo controlador de animación. Introduction, Pursuit, Telegraph, Throw, AttackRecovery, Platforms, Vulnerable, Hit, TeleportStart, TeleportEnd y Defeated son estados exclusivos.

**Teletransporte:** sv_move_b_warp (0,833 s) prepara la salida; se ocultan las mallas durante el intervalo central y el traslado real ocurre mientras están ocultas. sv_warp_appear (0,5 s) controla la llegada. Se recalcula el destino justo antes de trasladarse: guía de carretera, suelo real, normal, altura, cápsula libre y punto delante de Sonic. Si no existe destino válido se cancela el traslado y se recupera la visibilidad. La aparición acompaña el avance de Sonic. Intervalo normal editable de 18 s; también se usa al finalizar una recuperación o recolocar una fase. No se utiliza durante Hit.

**Daño:** Homing nativo válido y estado Vulnerable son requisitos. Al primer contacto pasa inmediatamente a Hit, rechazando contactos repetidos. sv_damage_clash inicia el golpe; sv_damage_warp ya contiene la voltereta y la recuperación, y se conserva completa. Subfases: Knockback, Tumble y GroundRecovery. La raíz avanza por la ruta real y pierde velocidad; rayos y comprobación de paredes evitan atravesar el asfalto. Valores editables ajustados en prueba: impulso 22 m/s, desaceleración 7 m/s² y caída de 0,65 s. Son ajustes de esta recreación, no parámetros recuperados del juego original. No es un ragdoll. Al terminar se recupera mediante teletransporte o entra en derrota.

**Poder de corte:** se incorporó la cadena sv_cutter_charge_s → sv_cutter_charge_loop → sv_cutter_e, antes disponible pero sin utilizar en el patrón. Sigue alternando con los coches y la formación final existente. Se recuperaron las definiciones pcutter/pcutter_tail y el material bo_sil_yh2_cutter: textura ef_bo_sil_yh2_cutter, mezcla Add y dirección Clamp. La textura se convirtió a PNG conservando el alfa; el quad, el núcleo luminoso, el movimiento y la colisión saltables son una reconstrucción Unity. No se presenta como el sistema completo de partículas de Hedgehog Engine. El gesto libera el ataque al 30 % del clip, ajustable; no se afirma haber recuperado el mapa original de eventos .tbbin. Se conserva la preparación visible para esquivar y la limpieza al terminar.

**Cámara:** se elimina el encuadre panorámico basado en abarcar todos los coches. La vista temporal sigue a Sonic con distancia, altura, retroceso, anticipación, FOV, transición y suavizado editables. Valores finales de encuadre lateral: 4,75 m de offset lateral, 3 m de retroceso, 2,4 m de altura, FOV 55 y transición de 0,65 s. Se conserva el espacio de aproximación que ya funcionaba: Silver a 20 m y tres coches a 4/9/14 m. Se descartó el ensayo de formación más corta porque reducía el espacio disponible para encadenar el Homing. Las mallas de la carretera no se mueven. Los obstáculos pueden acercar la cámara; no se eleva decenas de metros para encuadrar toda la ciudad. Durante el impacto se orienta más hacia el avance de Silver y luego vuelve al seguimiento normal. La cámara nativa sigue actualizando los ejes de control; solo se cambia la cámara que renderiza, sin sustituir las físicas por un controlador 2D.

**Audio:** se reutilizan los AudioSources existentes. 07_5532_psi_warp acompaña la salida; 03_5532_psi_cutter02, el corte; 05_5532_damage01 y 06_5532_damage02, el impacto y contacto con el suelo. La música Vs. Silver sigue siendo una sola fuente continua y no se reinicia al cambiar de estado.

## Pruebas

Las pruebas son ejecuciones automatizadas reales de Play Mode, no una partida manual. El combate usa salto y HomingTargetDetector/FStateHoming originales, sin daño directo, vulnerabilidad forzada, invulnerabilidad de prueba ni eliminación del tráfico.

- Dos ejecuciones completas previas a los últimos ajustes de encuadre llegaron a 3→2→1→0, recuperación, meta y RESULTADOS en español. Música Starts=1 y apagada al terminar; cero proyectiles al cierre. Se conserva evidencia en CombateVerificado.
- Prueba de teclado real: Q/E durante la cámara lateral, A/D, Space, Homing y Shift. Se observaron ocho muestras de Quickstep lateral, 18 con Boost lateral y estados de Homing nativo. No se sustituyeron bindings ni se asignaron posición o velocidad desde esta prueba.
- Muerte nativa mientras Silver estaba oculto, segunda introducción completa, control recuperado, tres puntos de resistencia y Boost lleno al comenzar. Evidencia en Inputs; sin errores registrados.
- Prueba final del combate con encuadre cercano y separación original de plataformas: 3→2→1→0; golpe definitivo a 111,28 s; meta y RESULTADOS. Al cierre: cero proyectiles y partículas, música detenida, Starts=1. Se usó el intervalo del HomingConfig nativo más 0,03 s de margen para las entradas del piloto automatizado; no se cambió ese config ni se aplicó daño directamente.
- Cámara final: 131 muestras con transición completa, altura proyectada mediana de Sonic del 16,9 % y distancia máxima observada de 6,81 m. Cero muestras con su centro fuera del viewport y cero muestras con las dos cámaras de gameplay renderizando simultáneamente. Esto comprueba encuadre; no certifica ausencia de toda oclusión breve por los coches durante un Homing.
- Cuatro teletransportes; 18 muestras ocultas con cero mallas del cuerpo visibles. Se observaron las tres subfases de daño, contacto con suelo y desplazamiento máximo de rodadura de 48,53 m sobre la ruta.
- Prueba final de teclado y reinicio completada de nuevo después del ajuste visual del corte: Q/E, A/D, salto, Homing y Boost; muerte solicitada durante el intervalo oculto del teletransporte a 47,83 s; dos introducciones y control recuperado con tres puntos de resistencia. El segundo pase entregó control activo y carrera a 50 m/s antes de un impacto posterior de gameplay. No se presenta un estado de reacción nativa al daño como una pérdida de control permanente. El arco de corte se capturó activo en Inputs/cutter_lanzado.png, con su textura original y sin rectángulo opaco.
- No se registraron errores de ejecución en las pruebas finales. Se corrigió un aviso transitorio de la herramienta de Editor al leer una solicitud bloqueada; ahora reintenta la lectura. Los avisos de obsolescencia del importador existente no se modificaron.

Comparativa local: Logs/SilverRevision_20261123/Comparativa_camara.png, referencia a la izquierda y Unity a la derecha, conservando las proporciones de ambas capturas. La versión de Unity se tomó con la cámara lateral activa y transición completa; no se usó una captura de la cámara nativa para representar esa fase.

Verificación por SHA-256 de las 28 escenas presentes: solo jefe.unity difiere de la copia inicial de esta revisión. Resumen de evidencia: Logs/SilverRevision_20261123/verificacion_final.json. No hubo nuevas importaciones de animación ni cambios guardados en otras escenas.

## Límites

No todas las acciones del inventario se usan durante esta pelea: diálogos, poses y variantes ajenas a los patrones probados permanecen disponibles. No se recuperó toda la lógica de eventos ni todos los emisores y shaders propietarios. Las formaciones masivas originales y todas sus variantes de obstáculos no se consideran reproducidas al 100 %. La comparación visual muestra una aproximación, no identidad exacta con Sonic Generations. No se certifican 120 FPS estables ni rendimiento de una build; se conserva el límite existente.

Todos los recursos y evidencias nuevos están en D. Steam y las bibliotecas originales se leyeron sin modificarlas. No se modifican Radical Highway, Windmill Isle ni Shadow. Estos recursos de estudio no se prepararon para una distribución pública.
