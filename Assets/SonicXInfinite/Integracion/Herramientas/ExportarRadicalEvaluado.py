import bpy, json, re, hashlib
from pathlib import Path
root=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion')
out=root/'Escenarios/RadicalHighwayAct1';out.mkdir(parents=True,exist_ok=True)
textures=out/'Texturas';textures.mkdir(exist_ok=True)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Radical_Highway_Act1/Radical_Highway_Act1.blend')
dg=bpy.context.evaluated_depsgraph_get()
instances=[]
for instance in dg.object_instances:
 if instance.object.type=='MESH':
  evaluated=instance.object
  mesh=bpy.data.meshes.new_from_object(evaluated,preserve_all_data_layers=True,depsgraph=dg)
  instances.append((evaluated.name,mesh,instance.matrix_world.copy()))
manifest={'source':'w06a10 / Shadow Generations Act 1','instances_source':len(instances),'materials':[],'images':[],'errors':[]}
image_paths={}
for image in list(bpy.data.images):
 if image.source not in {'FILE','GENERATED'}:continue
 try:
  if len(image.pixels):image.pixels[0]
  if not image.size[0]:raise RuntimeError('Image has no readable pixels')
  safe=re.sub(r'[^a-zA-Z0-9_.-]','_',image.name)
  target=textures/(safe+'.png')
  image.filepath_raw=str(target);image.file_format='PNG';image.save()
  image_paths[image.name]=str(target.relative_to(root)).replace('\\','/')
  manifest['images'].append({'name':image.name,'path':image_paths[image.name],'size':list(image.size)})
 except Exception as e:manifest['errors'].append({'image':image.name,'error':str(e)})
materials={}
for material in list(bpy.data.materials):
 nodes=list(material.node_tree.nodes) if material.use_nodes else []
 images=[n.image for n in nodes if n.type=='TEX_IMAGE' and n.image and n.image.name in image_paths]
 base=next((im for im in images if any(tag in im.name.lower() for tag in ['_abd','_dif','basecolor','albedo'])),images[0] if images else None)
 normal=next((im for im in images if any(tag in im.name.lower() for tag in ['_nrm','normal'])),None)
 compatible=bpy.data.materials.new('Unity_'+material.name);compatible.use_nodes=True
 shader=compatible.node_tree.nodes.get('Principled BSDF');shader.inputs['Base Color'].default_value=material.diffuse_color;shader.inputs['Roughness'].default_value=.65
 if base:
  tex=compatible.node_tree.nodes.new('ShaderNodeTexImage');tex.image=base;compatible.node_tree.links.new(tex.outputs['Color'],shader.inputs['Base Color'])
 materials[material.name]=compatible
 manifest['materials'].append({'name':compatible.name,'source':material.name,'baseColor':image_paths.get(base.name) if base else None,'normal':image_paths.get(normal.name) if normal else None,'approximation':'HDRP reconstruction required; proprietary masks not reproduced'})
scene=bpy.data.scenes.new('RadicalHighwayAct1_Export')
for index,(source_name,mesh,matrix) in enumerate(instances):
 obj=bpy.data.objects.new(f'RH1_{index:05d}_{source_name}',mesh);scene.collection.objects.link(obj);obj.matrix_world=matrix
 for slot in obj.material_slots:
  if slot.material:slot.material=materials.get(slot.material.name,slot.material)
bpy.context.window.scene=scene
path=out/'RadicalHighwayAct1_Evaluado.fbx'
bpy.ops.export_scene.fbx(filepath=str(path),use_selection=False,object_types={'MESH'},bake_anim=False,use_mesh_modifiers=False,path_mode='RELATIVE',axis_forward='-Z',axis_up='Y')
manifest['exported']=str(path);manifest['instances_export_scene']=len(scene.objects)
bpy.ops.wm.read_factory_settings(use_empty=True);bpy.ops.import_scene.fbx(filepath=str(path))
manifest['instances_reimported']=sum(o.type=='MESH' for o in bpy.context.scene.objects)
manifest['instance_count_equal']=manifest['instances_reimported']==manifest['instances_source']
manifest['status']='TRANSPORT EXPORTED; UNITY MATERIALS AND GAMEPLAY PENDING'
(root/'Informes/RadicalHighway_exportacion.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in manifest.items() if k not in {'images','materials'}},indent=2))
