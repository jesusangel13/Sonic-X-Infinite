import bpy,json,sys,math
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
master=ROOT/'Radical_Highway_Master.blend'
bpy.ops.wm.open_mainfile(filepath=str(master))
root=bpy.data.collections['RADICAL_HIGHWAY']
assert len(root.children)==15
assert len([o for o in root.all_objects if o.type=='CAMERA'])==12
assert len([o for o in root.all_objects if o.type=='MESH' and '_Asfalto' in o.name and not o.name.startswith('COL_')])==43
assert not list(bpy.data.collections['08_ANILLOS'].objects)
assert not any(o.get('gameplay') in ['collectible','boost_gate','enemy'] for o in root.all_objects)
assert all(i.packed_file for i in bpy.data.images if i.name.startswith('Referencia_'))
for o in root.all_objects:
    if o.type=='MESH':assert o.data.materials, o.name
    if o.type=='MESH' and o.get('rh_embellecer'):
        assert all(math.isfinite(c) for v in o.data.vertices for c in v.co),o.name
        assert all(p.area>1e-9 for p in o.data.polygons),o.name
assert bpy.data.objects['FINAL_SOCKET_GIANT_RING'].type=='EMPTY'
data={'master_reopened':True,'master_bytes':master.stat().st_size,'collections':len(root.children),'scene_objects':len(root.all_objects),'packed_reference_images':sum(i.packed_file is not None for i in bpy.data.images),'renders':{p.name:p.stat().st_size for p in (ROOT/'07_Renders').glob('*.png')}}
data['giant_ring_socket']=list(bpy.data.objects['FINAL_SOCKET_GIANT_RING'].location)
assert len(data['renders'])==12
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(ROOT/'08_Exportaciones_Unity/Radical_Highway_Unity.fbx'))
data['fbx_imported']=True;data['fbx_objects']=len(bpy.data.objects);data['fbx_materials']=len(bpy.data.materials);data['fbx_collision_objects']=sum(o.name.startswith('COL_') for o in bpy.data.objects)
assert data['fbx_objects']>1000 and data['fbx_collision_objects']==43
assert not any('Anillo' in o.name or 'Aro_Impulso' in o.name for o in bpy.data.objects)
(ROOT/'10_Informes/verificacion_archivos.json').write_text(json.dumps(data,indent=2),encoding='utf8')
print('FILE_VERIFICATION',json.dumps(data))
