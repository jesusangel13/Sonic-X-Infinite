import bpy,json
from pathlib import Path
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Animations/Silver_Animations.blend')
data={'materials':[],'meshes':[]}
for m in bpy.data.materials:
 images=[n.image.name for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image] if m.use_nodes else []
 data['materials'].append({'name':m.name,'images':images})
for o in bpy.context.scene.objects:
 if o.type=='MESH':data['meshes'].append({'name':o.name,'uvs':[u.name for u in o.data.uv_layers],'active':o.data.uv_layers.active_index})
Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/Silver_materiales_fuente.json').write_text(json.dumps(data,indent=2))
