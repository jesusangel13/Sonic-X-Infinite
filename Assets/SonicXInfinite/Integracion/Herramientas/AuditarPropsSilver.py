import bpy,json
from pathlib import Path
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Boss_Battle/Objetos_Animados/bsl_nl6_obj_presscars_00.blend')
d={'objects':[{'name':o.name,'type':o.type,'dimensions':list(o.dimensions),'parent':o.parent.name if o.parent else None,'materials':[m.name for m in o.data.materials] if o.type=='MESH' else []} for o in bpy.context.scene.objects],'bones':[b.name for o in bpy.context.scene.objects if o.type=='ARMATURE' for b in o.data.bones], 'actions':[a.name for a in bpy.data.actions]}
Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/props_silver.json').write_text(json.dumps(d,indent=2))

