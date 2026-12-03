import json,shutil,zipfile
from pathlib import Path
ROOT=Path(r'D:\Radical_Highway_Blender_4.2')
OUT=Path(r'C:\Users\jesus\Documents\Codex\2026-10-14\files-mentioned-by-the-user-pront\outputs')
v=json.loads((ROOT/'10_Informes/embellecimiento_final.json').read_text())
a=json.loads((ROOT/'10_Informes/verificacion_archivos.json').read_text())
assert a['fbx_collision_objects']==43 and len(a['renders'])==12
readme=f'''# Radical Highway — bajadas, decoración y zona final

Abrir Radical_Highway_Master.blend con Blender 4.2.
Proyecto principal: D:\\Radical_Highway_Blender_4.2.

Esta versión conserva el escenario anterior y añade nueve sectores. El recorrido mide {v['main_route_length_m']/1000:.2f} km.
Incluye bajadas de 55, 60 y 35 m, curvas descendentes con peralte, una horquilla, tramos ondulados y neón lateral.
La decoración combina columnas de obra negras y amarillas, paneles de acero con cruces, avisos DANGER, pórticos y publicidad luminosa.
Hay 406 edificios; se reubicaron cuatro que invadían el nuevo corredor.

## Zona final preparada para tu anillo gigante
La llegada tiene cabinas de peaje numeradas 2 y 3, marquesina, cartel CHAOS SODA, línea de meta y plataforma iluminada.
Selecciona el objeto vacío FINAL_SOCKET_GIANT_RING en 01_CARRETERA_PRINCIPAL.
Posición Blender: X=160, Y=-724, Z=25.5 metros. Diámetro sugerido: 10 metros, con el plano del anillo perpendicular al eje Y.
Es un punto de colocación. El anillo gigante no está modelado ni añadido; puedes colocar tu propio modelo.
No hay anillos pequeños, aros de impulso ni enemigos.

## Entrega
- Maestro .blend con ocho imágenes de referencia empaquetadas.
- Scripts de generación y modificación incremental.
- Biblioteca de materiales y recursos procedurales.
- 12 cámaras y 12 renders actualizados en 07_Renders.
- FBX actualizado en 08_Exportaciones_Unity.
- Informes de uniones y verificación de archivos en 10_Informes.
- Respaldos históricos en 09_Backups. Las versiones antiguas pueden contener anillos.

## Reconstrucción
Para reconstruir desde cero, ejecutar con Blender en este orden:
1. Generador_Mapa.py (escenario base de 6.77 km).
2. Embellecer_Final.py (nueve sectores y decoración final).
3. Corregir_Final.py (despejar edificios y mejorar iluminación de llegada).
4. Actualizar_Renders.py (actualizar todas las vistas).
5. Verificar_Archivos.py (reabrir maestro y reimportar el FBX).
Guardar una copia antes de regenerar. La modificación incremental conserva los objetos previos y sustituye sus propias incorporaciones marcadas rh_embellecer.
Abrir el maestro basta para editarlo; no es necesario ejecutar los scripts.

## Verificación y Unity
Se comprobó continuidad de los nuevos sectores, coordenadas y caras válidas de la geometría añadida.
Se reabrió el .blend y se importó el FBX con {a['fbx_objects']} objetos y 43 proxies de carretera.
Unidad de escala: un metro. La vía principal mide 12 m de ancho y la plaza final 28 m.
En Unity configurar materiales, colisiones estáticas, iluminación y controlador de movimiento.
No se ha probado la jugabilidad, adhesión a loops ni física de saltos en Unity.
'''
(ROOT/'10_Informes/LEEME.md').write_text(readme,encoding='utf8')
OUT.mkdir(exist_ok=True)
shutil.copy2(ROOT/'10_Informes/LEEME.md',OUT/'LEEME.md')
shutil.copy2(ROOT/'Radical_Highway_Master.blend',OUT/'Radical_Highway_Master.blend')
for p in (ROOT/'07_Renders').glob('*.png'):shutil.copy2(p,OUT/p.name)
with zipfile.ZipFile(OUT/'Radical_Highway_Final_Decorado.zip','w',zipfile.ZIP_DEFLATED,compresslevel=5) as z:
    for p in ROOT.rglob('*'):
        if p.is_file() and '09_Backups' not in p.parts and p.suffix not in ['.blend1','.blend2']:z.write(p,'Radical_Highway_Blender_4.2/'+str(p.relative_to(ROOT)))
print('DELIVERED',v['main_route_length_m'],a['fbx_collision_objects'])
