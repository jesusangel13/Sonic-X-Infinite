import bpy,bmesh,json,re
from pathlib import Path
root=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion');out=root/'Personajes/Silver/Objetos';out.mkdir(parents=True,exist_ok=True);tex=out/'Texturas';tex.mkdir(exist_ok=True)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Boss_Battle/Objetos_Animados/bsl_nl6_obj_presscars_00.blend')
source=next(o for o in bpy.context.scene.objects if o.type=='MESH');rig=source.parent
if rig.animation_data:rig.animation_data.action=None
for b in rig.pose.bones:b.matrix_basis.identity()
bpy.context.view_layer.update();evaluated=source.evaluated_get(bpy.context.evaluated_depsgraph_get());base=bpy.data.meshes.new_from_object(evaluated,preserve_all_data_layers=True,depsgraph=bpy.context.evaluated_depsgraph_get())
images={};materials=[]
for image in bpy.data.images:
 try:
  if len(image.pixels):image.pixels[0]
  if not image.size[0]:continue
  name=re.sub(r'[^a-zA-Z0-9_.-]','_',image.name)+'.png';image.filepath_raw=str(tex/name);image.file_format='PNG';image.save();images[image.name]=str((tex/name).relative_to(root)).replace('\\','/')
 except:pass
for m in source.data.materials:
 im=[n.image for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image] if m.use_nodes else []
 materials.append({'name':m.name,'baseColor':images.get(im[0].name) if im else None})
weights={v.index:max(v.groups,key=lambda g:g.weight).group if v.groups else -1 for v in source.data.vertices}
objects=[];parts=[]
for group in source.vertex_groups:
 indices={i for i,g in weights.items() if g==group.index}
 if len(indices)<30:continue
 mesh=base.copy();bm=bmesh.new();bm.from_mesh(mesh);bm.verts.ensure_lookup_table();bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.index not in indices],context='VERTS');bm.to_mesh(mesh);bm.free()
 if not mesh.polygons:continue
 obj=bpy.data.objects.new(group.name,mesh);bpy.context.collection.objects.link(obj);obj.matrix_world=source.matrix_world.copy()
 points=[obj.matrix_world@v.co for v in mesh.vertices];low=[min(p[i] for p in points) for i in range(3)];high=[max(p[i] for p in points) for i in range(3)]
 from mathutils import Vector
 center=Vector([(a+b)/2 for a,b in zip(low,high)])
 for v in mesh.vertices:v.co=obj.matrix_world@v.co-center
 obj.matrix_world.identity();objects.append(obj);parts.append({'name':obj.name,'vertices':len(mesh.vertices),'size':[b-a for a,b in zip(low,high)]})
bpy.ops.object.select_all(action='DESELECT')
for o in objects:o.select_set(True)
bpy.context.view_layer.objects.active=objects[0]
bpy.ops.export_scene.fbx(filepath=str(out/'Silver_Objetos_Rigidos.fbx'),use_selection=True,object_types={'MESH'},bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='RELATIVE')
(root/'Informes/Silver_objetos_exportacion.json').write_text(json.dumps({'parts':parts,'materials':materials,'note':'Rigid parts extracted by dominant original bone weight; original animated library unchanged. Timing and full original formation not reproduced.'},indent=2))
