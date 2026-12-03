import bpy,json
from pathlib import Path
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Radical_Highway_Act1/w06a10_colocaciones_estudio.blend')
rows=[]
for obj in bpy.context.scene.objects:
 rows.append({'name':obj.name,'position':list(obj.matrix_world.translation),'properties':{k:str(obj[k]) for k in obj.keys()}})
Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/w06a10_colocaciones.json').write_text(json.dumps(rows,indent=2),encoding='utf8')
print('Markers:',len(rows))
