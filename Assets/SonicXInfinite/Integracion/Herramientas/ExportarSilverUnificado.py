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
aliases={'Silver_Mouth':'Sonic_Mouth','Silver_Mouth_L':'Sonic_Mouth_L'}
for action in actions:
 for curve in action.fcurves:
  for original,target in aliases.items():
   curve.data_path=curve.data_path.replace('pose.bones["'+original+'"]','pose.bones["'+target+'"]')
if rig.animation_data:rig.animation_data.action=None
for bone in rig.pose.bones:bone.matrix_basis.identity()
bpy.ops.object.select_all(action='DESELECT')
for obj in [rig]+meshes:obj.hide_set(False);obj.select_set(True)
bpy.context.view_layer.objects.active=rig
path=root/'Personajes/Silver/Modelo/Silver_Unificado.fbx'
bpy.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,axis_forward='-Z',axis_up='Y',path_mode='RELATIVE')
(root/'Informes/Silver_exportacion_unificada.json').write_text(json.dumps({'file':str(path),'bones':len(rig.data.bones),'meshes':len(meshes),'actions':[a.name for a in actions],'derived_mouth_aliases':aliases,'note':'One common rest pose, bind pose and axis conversion. Mouth alias parents verified; small rest matrix residual remains, facial and full Unity playback validation pending. Original libraries unchanged.'},indent=2),encoding='utf8')
