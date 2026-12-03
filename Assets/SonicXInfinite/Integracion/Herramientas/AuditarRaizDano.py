import bpy,json
from pathlib import Path
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Animations/Silver_Animations.blend')
rig=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE');data={'root_bones':[{'name':b.name,'head':list(b.head_local),'tail':list(b.tail_local)} for b in rig.data.bones if not b.parent],'actions':[]}
for name in ['sv_damage_clash','sv_damage_warp']:
 action=bpy.data.actions[name];rig.animation_data.action=action;samples=[]
 for second in [0,.2,.5,1,2,4,5]:
  bpy.context.scene.frame_set(round(action.frame_range[0]+second*60));samples.append({'time':second,'roots':[{'name':p.name,'position':list(p.matrix.translation),'local_location':list(p.location)} for p in rig.pose.bones if not p.parent]})
 data['actions'].append({'name':name,'range':list(action.frame_range),'samples':samples})
Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/damage_root_motion.json').write_text(json.dumps(data,indent=2))
