import bpy,json
from pathlib import Path
root=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion')
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Animations/Silver_Animations.blend')
rigs=[o for o in bpy.context.scene.objects if o.type=='ARMATURE']
rig=next((o for o in rigs if len(o.data.bones)==120),None)
if rig is None:raise RuntimeError('Expected original 120-bone Silver rig')
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH' and any(m.type=='ARMATURE' and m.object==rig for m in o.modifiers)]
if not meshes:raise RuntimeError('Library has no meshes bound to original Silver rig; inspect before export')
actions=[a for a in bpy.data.actions if not a.name.startswith('Armature|')]
if len(actions)!=44:raise RuntimeError('Expected 44 source actions, found '+str(len(actions)))
if rig.animation_data:rig.animation_data.action=None
for bone in rig.pose.bones:bone.matrix_basis.identity()
bpy.ops.object.select_all(action='DESELECT')
for obj in [rig]+meshes:obj.hide_set(False);obj.select_set(True)
bpy.context.view_layer.objects.active=rig

print('RIGS',[(o.name,len(o.data.bones)) for o in rigs])
for a in actions:
 names={f.data_path.split(chr(34))[1] for f in a.fcurves if f.data_path.startswith('pose.bones[')}
 print('ACTION',a.name,'bones',len(names),'matched',len(names.intersection(set(rig.data.bones.keys()))),'unknown',list(names-set(rig.data.bones.keys()))[:4])

print('MOUTH',[(b.name,b.parent.name if b.parent else None,list(b.head_local),list(b.tail_local)) for b in rig.data.bones if 'mouth' in b.name.lower()])

before=set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath='D:/Shadow_Blender_Study/04_FBX/Silver/Animations/sv_beat_e__d5dc43b2.fbx')
source=next(o for o in bpy.data.objects if o not in before and o.type=='ARMATURE')
for alias,target in [('Silver_Mouth','Sonic_Mouth'),('Silver_Mouth_L','Sonic_Mouth_L')]:
 a=source.data.bones.get(alias);b=rig.data.bones.get(target)
 print('MOUTH_COMPARE',alias,target,'parents',a.parent.name,b.parent.name,'matrix_error',max(abs(a.matrix_local[i][j]-b.matrix_local[i][j]) for i in range(4) for j in range(4)))

