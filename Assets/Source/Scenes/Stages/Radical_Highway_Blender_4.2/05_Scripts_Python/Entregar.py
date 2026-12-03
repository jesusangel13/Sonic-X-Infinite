from pathlib import Path
import json,shutil,zipfile
ROOT=Path(r'D:\Radical_Highway_Blender_4.2')
OUT=Path(r'C:\Users\jesus\Documents\Codex\2026-10-14\files-mentioned-by-the-user-pront\outputs')
v=json.loads((ROOT/'10_Informes/validacion.json').read_text(encoding='utf8'))
a=json.loads((ROOT/'10_Informes/verificacion_archivos.json').read_text(encoding='utf8'))
assert v['cameras']==9 and a['fbx_collision_objects']==34
readme=f'''# Radical Highway — versión ampliada sin anillos

Abrir `Radical_Highway_Master.blend` con Blender 4.2. El proyecto principal está en `D:\\Radical_Highway_Blender_4.2`.
El archivo contiene geometría real editable, materiales y las seis referencias empaquetadas.

## Contenido construido
- Recorrido principal continuo de {v['route_length_m']/1000:.2f} km, ampliado desde 1.62 km.
- 31 sectores principales, tres loops de radios 22, 28 y 35 m y tres puentes rojos.
- Bypass conectado y carril opcional de salto con rampa y recepción.
- Autopistas onduladas sur y norte, distrito este, ascenso industrial y terminal elevado.
- Galería cubierta, pórticos, grúas portuarias, bahías de mantenimiento y rieles laterales.
- 358 edificios, fachadas con ventanas independientes, publicidad, antenas y dirigible.
- Asfalto procedural con relieve, marcas físicas, flechas grandes, barandas y soportes.
- Farolas, balizas, luz nocturna azul/violeta y bruma.
- Nueve cámaras y nueve renders Eevee a 1280 × 720.
- Cero anillos dorados, cero aros de impulso y cero enemigos en la versión actual.

## Archivos
`05_Scripts_Python`: módulos de generación, materiales, optimización y verificación.
`04_Materiales/Materiales_Radical.blend`: biblioteca de materiales editables.
`07_Renders`: vistas completas y de sectores nuevos.
`08_Exportaciones_Unity/Radical_Highway_Unity.fbx`: geometría exportada y reimportada en Blender para verificar integridad.
`09_Backups`: versiones anteriores; pueden contener los anillos eliminados del maestro actual.
`10_Informes`: ejecución, continuidad del recorrido y verificación de archivos.

## Uso en Blender
Numpad 0 muestra la cámara activa. Seleccionar una cámara en `13_CAMARAS` y Ctrl + Numpad 0 la activa.
Los proxies de colisión y las referencias están ocultos. Activarlos en sus colecciones cuando se necesiten.
Una unidad equivale a un metro. La carretera principal mide 12 m de ancho.
El punto START está en (-200, -100, 45); FINISH en (180, -400, 90).

## Reconstrucción
Ejecutar `Generador_Mapa.py` con Blender 4.2. La carpeta del proyecto se deduce del script.
Ejemplo en PowerShell:
`& 'C:\\Program Files\\Blender Foundation\\Blender 4.2\\blender.exe' --background --factory-startup --python 'D:\\Radical_Highway_Blender_4.2\\05_Scripts_Python\\Generador_Mapa.py'`
Guarda un avance de geometría y después el maestro, FBX y renders. Los errores se registran en `10_Informes/error.log`.
El generador reemplaza los objetos de su colección RADICAL_HIGHWAY; conservar cambios manuales en otra colección y guardar una copia antes de reconstruir.
Las funciones de cada módulo también permiten generar componentes individuales desde la consola Python, después de inicializar los materiales y colecciones.

## Unity y trabajo pendiente
Importar el FBX en el proyecto de Unity y reconstruir los shaders según el motor de render elegido.
Los materiales procedurales, la bruma, el compositor y las luces de Blender no se transfieren idénticamente por FBX.
Hay 34 superficies de colisión identificadas con prefijo COL_; configurar MeshCollider estático no convexo.
Los anillos y enemigos no están incluidos. No se desarrolló un controlador jugable, gravedad de loops ni lógica de salto.
El recorrido principal es geométricamente continuo; el carril lateral de salto tiene un hueco deliberado.
LOD automático, streaming por sectores y rendimiento en Unity requieren integración y pruebas en el juego.

## Verificación realizada
Blender {v['blender']}: {v['objects']} objetos; {v['triangles_including_collision']:,} triángulos incluyendo proxies.
Uniones de los sectores coincidentes, tangentes continuas, coordenadas finitas y cero caras degeneradas.
Comprobación de proximidad de puntos centrales no adyacentes del camino principal: ningún par dentro de 12 m en el muestreo.
Esto no sustituye una simulación de recorrido ni una prueba exhaustiva de colisiones.
El maestro se abrió en otra sesión y el FBX se importó correctamente con {a['fbx_objects']} objetos.

El mapa es una interpretación original de las referencias, no una extracción exacta del videojuego ni una producción AAA terminada.
'''
(ROOT/'10_Informes/LEEME.md').write_text(readme,encoding='utf8')
analysis='''REFERENCIAS VISUALES
1. Doble loop monumental, armazón rojo, ciudad densa, barandas y curvas entre torres. Base para tres loops con salida desplazada lateralmente.
2. Bifurcación y dos loops: inspiración para bypass y señalización de obra; se excluyeron los aros de gameplay por la última petición.
3. Comparativa de versiones: se conservaron pórticos, cables y cruces diagonales del puente, combinados con carretera urbana moderna.
4. Vista del mapa aislado: recorrido largo organizado por sectores a distintas alturas. Las conexiones no visibles son originales.
5. Versión más moderna: curvas con peralte, ciudad abundante, ventanas cálidas, fachadas de vidrio y dirigible.
6. Curva estrecha con flechas: barandas rojas, señalización blanca repetida y luz violeta.

VIDEOS CONSULTADOS EN EL NAVEGADOR
https://www.youtube.com/watch?v=YFValtddS-c&t=55s — Sonic Unleashed Recompiled 4K Radical Highway. Fragmentos de juego con superficies industriales y cruces de vigas.
https://www.youtube.com/watch?v=hheowYW-WhY — Shadow Generations: Radical Highway Act 1. Fragmentos de ciudad y estructuras a distintas alturas; no se replicó la deformación fantástica de edificios ni gameplay.
https://www.youtube.com/watch?v=Vx4VFquXYkc — Radical Highway Unreal Engine 5 Fan Remake. Fragmentos con carretera suspendida, estructuras de servicio y flechas grandes en el asfalto.
La consulta fue de fragmentos, no un levantamiento de medidas ni una reconstrucción exacta de los videos.
Última petición aplicada: ampliar la carretera y añadir detalles de escenario sin anillos ni enemigos.
'''
(ROOT/'10_Informes/Referencias_y_Diseno.txt').write_text(analysis,encoding='utf8')
OUT.mkdir(exist_ok=True)
for name in ['01_Aerea','02_Loops','07_Expreso_Sur','08_Galeria_Este','09_Industrial']:
    shutil.copy2(ROOT/'07_Renders'/f'{name}.png',OUT/f'{name}.png')
shutil.copy2(ROOT/'10_Informes/LEEME.md',OUT/'LEEME.md')
shutil.copy2(ROOT/'Radical_Highway_Master.blend',OUT/'Radical_Highway_Master.blend')
with zipfile.ZipFile(OUT/'Radical_Highway_Ampliado.zip','w',zipfile.ZIP_DEFLATED,compresslevel=5) as z:
    for p in ROOT.rglob('*'):
        if p.is_file() and '09_Backups' not in p.parts and p.suffix not in ['.blend1','.blend2']:
            z.write(p,'Radical_Highway_Blender_4.2/'+str(p.relative_to(ROOT)))
print('DELIVERY',[(p.name,p.stat().st_size) for p in OUT.iterdir()])
