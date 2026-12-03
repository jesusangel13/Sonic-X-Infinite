import bpy, math, random, json, os, shutil
from mathutils import Vector,Matrix
random.seed(17)
ROOT='D:/SurgeEngine-main/SurgeEngine-main/'
OUT=ROOT+'Assets/SonicXInfinite/Wallpapers/'
os.makedirs(OUT+'Textures',exist_ok=True)
# Append only eight tower groups from the original scene.
bpy.ops.wm.read_factory_settings(use_empty=True)
with bpy.data.libraries.load('D:/Radical_Highway_Blender_4.2/Radical_Highway_Master.blend',link=False) as (src,dst):
 dst.objects=[n for n in src.objects if any(n.startswith('Expansion_Torre_%03d_'%i) for i in range(8)) and any(s in n for s in ['Fachada','Ventanas_Modulares','Cornisa','Coronacion','Antena'])]
towers=[]
for o in dst.objects:
 if o and o.type=='MESH':towers.append((o.name,o.data,o.matrix_world.copy(),o.name.split('_')[2]))
scene=bpy.context.scene
scene.render.engine='CYCLES' if False else 'BLENDER_EEVEE_NEXT'
scene.render.resolution_x=1920;scene.render.resolution_y=1080;scene.render.resolution_percentage=100
scene.render.fps=24;scene.frame_start=1;scene.frame_end=480
scene.world=bpy.data.worlds.new('Medianoche');scene.world.use_nodes=True
scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.004,.008,.025,1)
scene.world.node_tree.nodes['Background'].inputs[1].default_value=.3
scene.view_settings.view_transform='AgX'

def mat(name,col,em=0,metal=0):
 m=bpy.data.materials.new(name);m.diffuse_color=(*col,1);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*col,1);p.inputs['Metallic'].default_value=metal;p.inputs['Roughness'].default_value=.32
 if em:p.inputs['Emission Color'].default_value=(*col,1);p.inputs['Emission Strength'].default_value=em
 return m
navy=mat('Midnight road',(.012,.018,.04),metal=.55)
red=mat('Scarlet steel',(.14,.008,.018),metal=.65)
cyan=mat('Electric cyan',(.015,.35,1),6)
magenta=mat('Ruby magenta',(.65,.015,.24),5)
scarlet=mat('Phantom red',(.8,.008,.035),5)
white=mat('Moonlight',(.5,.65,1),3)

def mesh(name,verts,faces,material):
 me=bpy.data.meshes.new(name);me.from_pydata(verts,[],faces);me.update();ob=bpy.data.objects.new(name,me);scene.collection.objects.link(ob)
 if material:ob.data.materials.append(material)
 return ob

def box(name,loc,scale,material):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc);o=bpy.context.object;o.name=name;o.scale=scale;o.data.materials.append(material);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return o

def line(name,points,material,width=.025):
 cu=bpy.data.curves.new(name,'CURVE');cu.dimensions='3D';cu.bevel_depth=width;cu.bevel_resolution=2;sp=cu.splines.new('POLY');sp.points.add(len(points)-1)
 for p,v in zip(sp.points,points):p.co=(*v,1)
 ob=bpy.data.objects.new(name,cu);scene.collection.objects.link(ob);ob.data.materials.append(material);return ob
# Assemble eight complete tower silhouettes with their original luminous windows.
for idx in range(8):
 group=[v for v in towers if v[3]=='%03d'%idx]
 if not group:continue
 facade=next(v for v in group if 'Fachada' in v[0]);origin=facade[2].translation.copy();origin.z=0
 target=Vector(((-1 if idx%2==0 else 1)*(9+idx*.7),18+idx*6,0))
 for name,data,matrix,key in group:
  ob=bpy.data.objects.new('City_'+name,data);scene.collection.objects.link(ob);ob.matrix_world=Matrix.Translation(target)@Matrix.Scale(.23,4)@Matrix.Translation(-origin)@matrix
# Batched luminous window insets on the reused tower facades.
windowmats=[mat('Menu windows cool',(.08,.36,.8),3),mat('Menu windows warm',(.8,.35,.09),2)]
wv=[[],[]];wf=[[],[]]
for ob in [o for o in scene.objects if 'Fachada' in o.name]:
 pts=[ob.matrix_world@Vector(c) for c in ob.bound_box];lo=Vector(tuple(min(v[i] for v in pts) for i in range(3)));hi=Vector(tuple(max(v[i] for v in pts) for i in range(3)))
 for z in [lo.z+.65+i*.65 for i in range(int((hi.z-lo.z-.8)/.65))]:
  for x in [lo.x+.35+i*.42 for i in range(int((hi.x-lo.x-.5)/.42))]:
   if random.random()<.34:continue
   g=random.randrange(2);k=len(wv[g]);y=lo.y-.016;wv[g].extend([(x,y,z),(x+.16,y,z),(x+.16,y,z+.25),(x,y,z+.25)]);wf[g].append((k,k+1,k+2,k+3))
for i in range(2):mesh('City illuminated windows '+str(i),wv[i],wf[i],windowmats[i])
# The miniature menu road is separate from gameplay.
box('Menu elevated road',(0,18,-.2),(18,95,.4),navy)
for side in [-1,1]:
 box('Crimson guardrail',(side*8.5,18,.35),(.18,95,.7),red)
 line('Neon shoulder',[(side*8.35,-25,.12),(side*8.35,65,.12)],cyan if side<0 else scarlet,.045)
 for y in [12,29,46]:
  box('Bridge pillar',(side*8.6,y,5),(.35,.35,10),red)
 for y in [12,29,46]:line('Suspension cables',[(side*8.6,y-9,1),(side*8.6,y,10),(side*8.6,y+9,1)],red,.07)
for y in range(-25,70,6):
 for x in [-4,0,4]:box('Lane light',(x,y,.025),(.035,2.5,.018),white)
# Original Infinite iconic pose. Bake its evaluated mesh, keeping the original shape.
before=set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath='D:/infinite/PC _ Computer - Sonic Forces - Enemies & Bosses - Infinite/Animaciones/-pose iconica/pose iconica.fbx')
imported=set(bpy.data.objects)-before
scene.frame_set(42)
source=next(o for o in imported if o.type=='MESH' and o.name.startswith('Ctrl_Tail'))
deps=bpy.context.evaluated_depsgraph_get();baked=bpy.data.meshes.new_from_object(source.evaluated_get(deps));inf=bpy.data.objects.new('Infinite — original iconic pose',baked);scene.collection.objects.link(inf)
coords=[source.matrix_world@v.co for v in baked.vertices];mn=Vector((min(v.x for v in coords),min(v.y for v in coords),min(v.z for v in coords)));mx=Vector((max(v.x for v in coords),max(v.y for v in coords),max(v.z for v in coords)));center=(mn+mx)*.5
for v,co in zip(baked.vertices,coords):v.co=(co-Vector((center.x,center.y,mn.z)))*(6/(mx.z-mn.z))

for poly in baked.polygons:poly.use_smooth=True
inf.location=(3.1,14,2);inf.rotation_euler.z=math.radians(-8)
texturemap={'Body':'body','NonMetal':'body','Metal':'metal','EyeL':'eye','Light':'light','Ear':'body','RubyOut':'rubyout','Ruby':'ruby','Hair':'hair','Glass':'glass'}
for m in baked.materials:
 if not m:continue
 m.use_nodes=True;nodes=m.node_tree.nodes;nodes.clear();out=nodes.new('ShaderNodeOutputMaterial');p=nodes.new('ShaderNodeBsdfPrincipled');m.node_tree.links.new(p.outputs[0],out.inputs[0]);p.inputs['Roughness'].default_value=.4
 key=next((v for k,v in sorted(texturemap.items(),key=lambda kv:-len(kv[0])) if m.name.startswith(k)),None)
 if key:
  path='D:/infinite/PC _ Computer - Sonic Forces - Enemies & Bosses - Infinite/images/chr_infinite_'+key+'_abd.png'
  if os.path.exists(path):
   tex=nodes.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(path,check_existing=True);m.node_tree.links.new(tex.outputs['Color'],p.inputs['Base Color'])
   if key in ['ruby','light','eye']:m.node_tree.links.new(tex.outputs['Color'],p.inputs['Emission Color']);p.inputs['Emission Strength'].default_value=.8
for o in imported:bpy.data.objects.remove(o,do_unlink=True)
# Original Sonic mesh deformation sampled from his real run animation in Unity.
with open(ROOT+'Backups/SonicXInfiniteMenu_20261031/sonic-mesh-animation.json') as f:sonic=json.load(f)
sonicroot=bpy.data.objects.new('Sonic_Running',None);scene.collection.objects.link(sonicroot);sonicroot.location=(3.3,.5,.05);sonicroot.rotation_euler.z=math.radians(-13);sonicroot.scale=(4.3,)*3
conv=lambda v:(v['x'],-v['z'],v['y'])
for part in sonic['parts']:
 sm=mat('Sonic_'+part['name'],(part['color']['r'],part['color']['g'],part['color']['b']))
 if part['texture']:
  path=ROOT+part['texture'];p=sm.node_tree.nodes.get('Principled BSDF');t=sm.node_tree.nodes.new('ShaderNodeTexImage');t.image=bpy.data.images.load(path,check_existing=True);sm.node_tree.links.new(t.outputs['Color'],p.inputs['Base Color'])
 tris=part['triangles'];ob=mesh(part['name'],[conv(v) for v in part['frames'][0]['vertices']],[(tris[i],tris[i+2],tris[i+1]) for i in range(0,len(tris),3)],sm);ob.parent=sonicroot
 for poly in ob.data.polygons:poly.use_smooth=True
 uv=ob.data.uv_layers.new()
 for poly in ob.data.polygons:
  for li in poly.loop_indices:
   v=part['uv'][ob.data.loops[li].vertex_index];uv.data[li].uv=(v['x'],v['y'])
 ob.shape_key_add(name='Basis')
 for frame,verts in enumerate(part['frames'][1:],1):
  k=ob.shape_key_add(name='Run_%02d'%frame)
  for v,co in zip(k.data,verts['vertices']):v.co=conv(co)
  at=1+frame*sonic['duration']*24/sonic['frames']
  for f,val in [(1,0),(max(1,at-sonic['duration']*24/sonic['frames']),0),(at,1),(at+sonic['duration']*24/sonic['frames'],0),(1+sonic['duration']*24,0)]:k.value=val;k.keyframe_insert('value',frame=f)
 for fc in ob.data.shape_keys.animation_data.action.fcurves:
  for k in fc.keyframe_points:k.interpolation='LINEAR'
  fc.modifiers.new('CYCLES')
# Crystalline Phantom Ruby, dimensional orbit and restrained cubes.
ruby=mesh('Phantom_Ruby',[(0,0,2.1),(0,0,-2.1),(-1,0,0),(0,-.7,0),(1,0,0),(0,.7,0)],[(0,2,3),(0,3,4),(0,4,5),(0,5,2),(1,3,2),(1,4,3),(1,5,4),(1,2,5)],magenta);ruby.location=(6.8,12,8)
for f,a in [(1,0),(481,math.tau)]:ruby.rotation_euler.z=a;ruby.keyframe_insert('rotation_euler',frame=f)
for f,z in [(1,8),(121,8.4),(241,8),(361,7.6),(481,8)]:ruby.location.z=z;ruby.keyframe_insert('location',frame=f)
for j in range(2):line('Ruby orbital ring',[(6.8+2.8*math.cos(a),12+1.5*math.sin(a),8+.6*math.sin(a+j)) for a in [i*math.tau/64 for i in range(65)]],magenta,.025)
for i in range(18):
 x=random.uniform(-1,10);y=random.uniform(10,24);z=random.uniform(4,14);s=random.uniform(.12,.42)
 ob=box('Phantom_Cube_%02d'%i,(x,y,z),(s,s,s),scarlet)
 wire=ob.modifiers.new('Luminous edges','WIREFRAME');wire.thickness=.025;wire.use_replace=True
 bpy.context.view_layer.objects.active=ob;bpy.ops.object.modifier_apply(modifier=wire.name)
 for f in [1,121,241,361,481]:
  a=(f-1)/480*math.tau;ob.location.z=z+.25*math.sin(a+i);ob.rotation_euler=(a+i,a*.5+i,a);ob.keyframe_insert('location',frame=f);ob.keyframe_insert('rotation_euler',frame=f)
# Blue speed ribbons, following behind Sonic instead of crossing the interface.
for i in range(14):
 x=3.3+random.uniform(-1.3,1.3);z=random.uniform(.25,2.7)
 line('Sonic energy ribbon',[(x,-.0,z),(x+random.uniform(-.7,.7),4,z+.2),(x+random.uniform(-1,1),10,z+.1)],cyan,random.uniform(.008,.03))
# Looping luminous motes. Reused as real-time objects by Unity.
for i in range(50):
 x=random.uniform(-7,10);y=random.uniform(-5,35);z=random.uniform(.1,9)
 ob=box('Speed_Mote_%02d'%i,(x,y,z),(.015,random.uniform(.1,.7),.015),cyan if i%3 else scarlet)
# Moon with subtle shaded surface and stars.
bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=2.7,location=(13,57,18));bpy.context.object.name='Moon';bpy.context.object.data.materials.append(white)
for i in range(100):
 bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=random.uniform(.015,.05),location=(random.uniform(-40,40),70,random.uniform(8,40)));bpy.context.object.name='Star';bpy.context.object.data.materials.append(white)
# Cinematic lighting: no global gameplay lighting changes.
def area(name,loc,col,power,size,target):
 d=bpy.data.lights.new(name,'AREA');d.energy=power;d.color=col;d.shape='DISK';d.size=size;o=bpy.data.objects.new(name,d);scene.collection.objects.link(o);o.location=loc;o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
area('Sonic blue rim',(0,-1,5),(.03,.2,1),1700,5,(3,0,1.7))
area('Soft moon key',(4,-6,9),(.6,.75,1),2000,7,(3,1,2))
area('Infinite red rim',(4,18,12),(1,.01,.04),2600,6,(3,14,6))
area('Infinite face fill',(0,5,11),(.5,.15,.25),2300,8,(3,14,7))
camdata=bpy.data.cameras.new('Wallpaper camera 16x9');cam=bpy.data.objects.new('Wallpaper camera 16x9',camdata);scene.collection.objects.link(cam);cam.location=(0,-13,3.1);cam.rotation_euler=(Vector((0,9,3.6))-cam.location).to_track_quat('-Z','Y').to_euler();camdata.lens=32;scene.camera=cam
scene.use_nodes=True;tree=scene.node_tree;tree.nodes.clear();rl=tree.nodes.new('CompositorNodeRLayers');gl=tree.nodes.new('CompositorNodeGlare');gl.glare_type='FOG_GLOW';gl.threshold=1.8;gl.quality='HIGH';gl.mix=-.82;co=tree.nodes.new('CompositorNodeComposite');tree.links.new(rl.outputs['Image'],gl.inputs['Image']);tree.links.new(gl.outputs['Image'],co.inputs['Image'])
# Export the lightweight environment and posed Infinite. Sonic remains his original rig in Unity.
scene.frame_set(1)
for o in scene.objects:o.select_set(o.type=='MESH' and o.parent!=sonicroot or o.type=='CURVE')
# Convert curves for FBX and preserve the editable source by saving first.
for im in bpy.data.images:
 if im.source=='FILE':
  try:im.pack()
  except:pass
bpy.ops.wm.save_as_mainfile(filepath=ROOT+'Backups/SonicXInfiniteMenu_20261031/SonicXInfinite_Menu.blend')
# Manifest includes original textures and explicit shader reconstruction information.
materials=[]
for m in bpy.data.materials:
 if not m.use_nodes:continue
 p=next((n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'),None);entry={'name':m.name,'color':list(m.diffuse_color),'emission':[0,0,0,1],'strength':0,'texture':''}
 if p:
  entry['color']=list(p.inputs['Base Color'].default_value);entry['emission']=list(p.inputs['Emission Color'].default_value);entry['strength']=p.inputs['Emission Strength'].default_value
  links=p.inputs['Base Color'].links
  if links and links[0].from_node.type=='TEX_IMAGE':
   im=links[0].from_node.image;dest=OUT+'Textures/'+os.path.basename(im.filepath);im.filepath_raw=dest;im.file_format='PNG';im.save();entry['texture']='Assets/SonicXInfinite/Wallpapers/Textures/'+os.path.basename(dest)
 materials.append(entry)
with open(OUT+'materials.json','w') as f:json.dump({'materials':materials},f)
bpy.ops.export_scene.fbx(filepath=OUT+'Menu_City_Infinite.fbx',use_selection=True,object_types={'MESH','OTHER'},bake_anim=False,add_leaf_bones=False,path_mode='STRIP')
scene.render.filepath=ROOT+'Backups/SonicXInfiniteMenu_20261031/Wallpaper_Blender.png';scene.render.resolution_percentage=70
bpy.ops.render.render(write_still=True)
print('MENU_PRODUCTION_COMPLETE')







