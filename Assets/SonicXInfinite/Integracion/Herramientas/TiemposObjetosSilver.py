import bpy,json
from pathlib import Path
r=[]
for name in ['bsl_nl6_obj_presscars_00','Bsl_obj_meteo_signs','Bsl_obj_meteorsmash']:
 bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Boss_Battle/Objetos_Animados/'+name+'.blend')
 s=bpy.context.scene
 r.append({'name':name,'fps':s.render.fps,'range':[s.frame_start,s.frame_end],'actions':[{'name':a.name,'frames':list(a.frame_range)} for a in bpy.data.actions],'materials':[m.name for m in bpy.data.materials], 'meshes':[{'name':o.name,'dimensions':list(o.dimensions)} for o in s.objects if o.type=='MESH']})
Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/objetos_animados_tiempos.json').write_text(json.dumps(r,indent=2))

