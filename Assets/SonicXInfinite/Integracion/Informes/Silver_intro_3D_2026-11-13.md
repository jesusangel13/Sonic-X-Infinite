# Silver ev430: introducción 3D en jefe — 13 de noviembre de 2026

## Proyecto y alcance

Trabajo realizado en `D:\SurgeEngine-main\SurgeEngine-main`, escena existente `Assets/Source/Scenes/Stages/jefe.unity`, con la batalla SilverChaseBattle ya implementada. Unity 6000.4.8f1, HDRP y Timeline 1.8.12. No se utilizó `D:\Inifnite Unity\Proyecto`. Cinemachine no figura entre las dependencias; se reutilizó el PlayableDirector y la cámara de gameplay existentes.

Solo jefe cambió entre las escenas comparadas con los hashes tomados antes del trabajo. No se editaron Radical Highway, Shadow, Steam ni otras escenas. Se guardaron únicamente una copia previa de jefe y dos scripts afectados en `Logs/SilverIntro3D_20261113/Before3D`, sin ZIP ni copia masiva. Los originales FBX, Blender, PNG y WAV permanecen en sus carpetas fuente de D. No se regeneraron los GUID de recursos existentes.

## Integración guardada

- `Cinematicas/ev430/Modelo/ev430.fbx`: copia del FBX suministrado, Generic, esqueletos y pesos conservados, cámaras importadas y compresión de animación desactivada. 1455 renderers y 131 materiales utilizados. Las siete trayectorias de coches son animaciones rígidas originales.
- `Cinematicas/ev430/Modelo/Texturas`: 158 PNG originales. Los materiales usados tienen sus texturas; el único material sin imagen de color es el marcador EffectRootMat del FBX.
- `Cinematicas/ev430/Datos`: informes fuente, montaje compacto derivado del JSON, curvas originales importadas, máscara de brazos y perfil visual exclusivo de esta introducción.
- `Cinematicas/ev430/ev430_3D.playable`: Timeline de 16 segundos a 30 FPS, pista Control para las curvas y pista Audio para `5532_ev430_Efectos.wav`.
- `Scripts/SilverIntro3D`, `Ev430CurveRig` y `Ev430CurveSet`: reproducción y montaje 3D. No generan nuevas animaciones de los personajes.
- SilverEncounterPresentation conserva su función de bloquear temporalmente entrada y daño; ahora intercambia los renderers de gameplay por las representaciones cinematográficas y restaura sus estados al terminar o cancelar. No hay controladores, daño ni colliders añadidos a los personajes cinematográficos.
- SilverChaseBattle solo incorpora una salida temprana en LateUpdate mientras está activa la presentación, para que su ajuste visual de gameplay no compita con la introducción. Sus ataques, vida, telequinesis, vulnerabilidad, recuperación, meta y resultados se conservaron.

SilverIntroVideo quedó deshabilitado en jefe y desligado de la presentación. Los VideoPlayer de esta escena se desactivaron y no tienen reproducción automática. No se borraron el MP4 ni otros recursos compartidos. La presentación nueva no crea RawImage ni RenderTexture: usa una cámara HDRP y márgenes de relación 16:9.

## Tiempo, cámaras y visibilidad

Se aplican los ocho cortes del JSON en los fotogramas 1, 71, 91, 211, 261, 406, 421 y 451. También se reproducen sus claves de visibilidad de Sonic, Silver y los siete coches. Las curvas de focal de las cámaras permanecen animadas; no se reemplazaron por un FOV fijo.

El clip importado tiene claves entre 0 y 15,96667 segundos. El fotograma fuente se calcula como `1 + segundos * 30`; la última pose se mantiene hasta los 16 segundos. Se comprobó el taxi en Unity a 14,5 s contra la muestra de Blender del fotograma 436: error medio de vértices de aproximadamente 0,003 mm. Unity ya absorbió el desfase observado al reimportar en Blender: el desplazamiento adicional utilizado es **cero**. Esta medición es de esa muestra, no una garantía de cada vértice de toda la escena.

Durante la preparación, `AnimationClip.SampleAnimation` sobre el clip multirrig completo provocó un cierre nativo de Unity. La escena previa estaba guardada y se recuperó. Para evitar ese muestreador, la pista Control de Timeline evalúa las AnimationCurve originales del FBX y las aplica a sus transformaciones/cámaras, manteniendo sus mallas, pesos y jerarquías. Los Animator de esta representación cinematográfica están deshabilitados; los de gameplay no fueron sustituidos. No volver a usar SampleAnimation sobre el clip completo para previsualizarlo; usar la presentación integrada.

## Acabado visual

Materiales HDRP Lit/Unlit con color, normales disponibles, metalicidad cero en los personajes, recortes de pelo y transparencias de fuego/humo. Se corrigieron los fondos rectangulares negros del fuego mediante mezcla aditiva. Iluminación cálida y relleno suave exclusivos de la representación cinematográfica, cielo fuente y bloom moderado. La lava usa LavaSurfaceMotion sobre sus renderers para mover UV y modular suavemente la emisión, sin alterar el material compartido de gameplay.

En el plano 02, Silver intercambia temporalmente su malla por una copia que conserva pesos y bind poses pero solo dibuja 4698 triángulos de brazos/manos. No se muestra cabeza o torso. El pulso celeste se sitúa en Hand_L, la mano que aparece en ese plano, entre los fotogramas 73 y 90, con textura radial, transparencia y desaparición suave. Estos ajustes de materiales, luces, máscara y efectos son reconstrucciones de presentación en Unity a partir de la referencia Blender; no se presentan como shaders originales de Hedgehog Engine.

La escena cinematográfica se coloca respecto al Sonic de gameplay y al suelo detectado, alineando su pose final. En los últimos 0,55 s se interpola la cámara hacia la cámara existente; al terminar se oculta todo el contenido de la introducción y se recupera la cámara normal sin sobrescribir sus ajustes.

## Sonido y control

Se copió únicamente el WAV de efectos suministrado a `Audio/Silver/Intro3D`. Reproducción 2D mediante Timeline y el mezclador de efectos existente, sin bucle y detenida al finalizar/cancelar. No se añadió otra música. SilverBattleMusic y su pista Vs_Silver_ReferenciaUsuario permanecen; el registro muestra un solo inicio por intento, sin reinicios en cada corte o animación.

La entrada nativa del jugador queda desactivada, el Rigidbody congelado y el daño protegido con la bandera Invincible existente durante la introducción. Se oculta el HUD y se evita pausar accidentalmente la presentación. Al terminar se restauran los estados previos de renderers, cámara, HUD, pausa, restricciones e input; Boost queda lleno mediante FBoost. Después su consumo y recuperación siguen siendo los del motor.

## Pruebas ejecutadas realmente

Se entró en Play Mode en jefe, se reprodujo la introducción completa y se observaron capturas de sus ocho planos, coches, primer plano de mano, Sonic corriendo hacia el fondo, Silver y transición al combate. Se repitieron pasadas después de corregir materiales y efectos.

La validación del ciclo completo se guardó en `Logs/SilverIntro3D_20261113/Validacion_Final`:

- Primera introducción terminada a t=16,0027 s; segunda a t=38,20487 s después de invocar **Life.DieFromFall**, pasando por la muerte y carga nativas. No fue solamente una llamada a ResetEncounter.
- 64 muestras durante las dos introducciones cubren los ocho planos; en ninguna se filtró input, se reprodujo video o se dibujaron los renderers nativos de Sonic/Silver encima de sus representaciones cinematográficas.
- Cámara de gameplay desactivada y cámara cinematográfica activa durante la introducción; al terminar se invierten correctamente. HUD y renderers nativos reaparecen y el estado progresa a Pursuit.
- Tres golpes de resistencia al iniciar cada intento y contenido cinematográfico desactivado después; no reapareció la introducción durante los estados normales de batalla. Un nuevo intento sí la reproduce, como corresponde.
- Boost 75/75 al entregar el control. Se inyectó temporalmente una pulsación de teclado al sistema Input System original, sin cambiar sus bindings guardados: la energía bajó a 71,11, 68,32 y 66,47; después aumentó con los anillos nativos. El teclado de prueba se retiró y no se añadió ningún controlador alternativo.
- Audio de efectos con señal de salida no nula durante la secuencia; una sola fuente musical y Starts=1 por intento. Los efectos dejan de reproducirse al entregar el control.
- Registro de errores/excepciones de ese ciclo: 0 bytes. Las advertencias de APIs obsoletas y Extenject preexistentes no se corrigieron modificando el motor. Un aviso de AudioSource.time introducido por la primera sonda de prueba se eliminó de la sonda antes de la validación final.
- Se comprobó visualmente el destello celeste ya renderizado, la máscara sin cabeza/torso y la ausencia de los rectángulos opacos del fuego en la pasada visual posterior.

## Límites pendientes

No se afirma una reproducción idéntica de los shaders, compositor o iluminación originales de Generations. La geometría/texturas y ciertas trayectorias conservan las limitaciones del recurso y los ajustes de interpretación de Blender. El montaje respeta sus claves originales; no se inventaron animaciones para rellenar espacios.

No se realizó en esta tarea una partida completa hasta victoria, resultados y todos los patrones de ataque; sus sistemas se conservaron y se observó el combate posterior a la introducción, pero eso no certifica todas las combinaciones posibles. No se midieron 120 FPS estables ni una build distribuible. La señal digital de audio se verificó; no se certifica la escucha por altavoces físicos. No se publicaron estos recursos propietarios ni se preparó una distribución pública.

Auditoría final de la escena guardada: dirty=false, 16 s/30 FPS, 0 shaders inválidos, 0 colliders o rigidbodies cinematográficos, 0 VideoPlayer o presentaciones de video habilitados, 8 cámaras fuente desactivadas y audio asignado a Efectos. La comparación de los documentos de jefe conserva los 42346 bloques originales: ninguno eliminado y solo seis modificados (conexiones de la presentación y jerarquías nuevas); el resto son adiciones. Ver final_audit.json en los registros de esta tarea.
