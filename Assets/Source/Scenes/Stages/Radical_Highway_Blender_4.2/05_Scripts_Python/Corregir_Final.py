import bpy,sys,json,math
from pathlib import Path
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
from Utilidades import ROOT,light,save
bpy.ops.wm.open_mainfile(filepath=str(ROOT/'Radical_Highway_Master.blend'))
route=json.loads((ROOT/'10_Informes/recorrido.json').read_text());new=route[ len(json.loads((ROOT/'10_Informes/recorrido_base_6774.json').read_text()))-1: ]
bpy.context.view_layer.update();moved=[]
for o in list(bpy.data.objects):
    if not o.name.endswith('_Fachada'):continue
    corners=[o.matrix_world@Vector(p) for p in o.bound_box];xmin=min(p.x for p in corners);xmax=max(p.x for p in corners);ymin=min(p.y for p in corners);ymax=max(p.y for p in corners);zmax=max(p.z for p in corners)
    collision=any(xmin-17<p['position'][0]<xmax+17 and ymin-17<p['position'][1]<ymax+17 and p['position'][2]<zmax+5 for p in new)
    if not collision:continue
    prefix=o.name[:-len('_Fachada')];target=Vector((60+len(moved)*52,-1105,0));delta=target-Vector((o.location.x,o.location.y,0))
    for part in bpy.data.objects:
        if part.name.startswith(prefix+'_'):part.location+=delta
    moved.append(prefix)
cam=bpy.data.objects['11_Final_Peaje'];cam.location=(160,-788,24);cam.rotation_euler=(Vector((160,-724,25))-cam.location).to_track_quat('-Z','Y').to_euler()
cam=bpy.data.objects['12_Final_Aerea'];cam.location=(160,-785,80);cam.rotation_euler=(Vector((160,-739,20))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.lens=34
o=light('Final_Iluminacion_Cabinas',(160,-754,42),(1,.58,.28),18000,kind='AREA',size=24);o['rh_embellecer']=True
o=light('Final_Iluminacion_Fondo',(160,-722,38),(.2,.7,1),10000,kind='AREA',size=18);o['rh_embellecer']=True
scene=bpy.context.scene
for name in ['11_Final_Peaje','12_Final_Aerea']:
    scene.camera=bpy.data.objects[name];scene.render.filepath=str(ROOT/'07_Renders'/f'{name}.png');bpy.ops.render.render(write_still=True)
scene.camera=bpy.data.objects['11_Final_Peaje'];save()
bpy.ops.object.select_all(action='DESELECT')
for o in bpy.data.collections['RADICAL_HIGHWAY'].all_objects:
    if o.type in ['MESH','CURVE','FONT','EMPTY'] and not any(c.name in ['00_REFERENCIAS','12_ATMOSFERA'] for c in o.users_collection):o.hide_set(False);o.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(ROOT/'08_Exportaciones_Unity/Radical_Highway_Unity.fbx'),use_selection=True,object_types={'MESH','OTHER','EMPTY'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,use_mesh_modifiers=True,add_leaf_bones=False)
for o in bpy.data.collections['14_COLLISIONES'].objects:o.hide_set(True)
bpy.ops.object.select_all(action='DESELECT');save()
(ROOT/'10_Informes/edificios_reubicados.json').write_text(json.dumps({'relocated_to_clear_new_road':moved},indent=2),encoding='utf8')
print('RELOCATED',moved)
