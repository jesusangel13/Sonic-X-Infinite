import bpy,math
from Utilidades import *
from Materiales_PBR import M
def camera(name,p,target,lens=40):
    d=bpy.data.cameras.new(name);d.lens=lens;d.clip_end=2500;d.clip_start=.1
    o=obj(name,d,'13_CAMARAS');o.location=p;o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler();return o
def build():
    clear(['12_ATMOSFERA','13_CAMARAS'])
    scene=bpy.context.scene;scene.render.engine='BLENDER_EEVEE_NEXT';scene.eevee.taa_render_samples=32
    scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG';scene.render.film_transparent=False
    scene.view_settings.view_transform='AgX';scene.view_settings.look='AgX - Medium High Contrast';scene.view_settings.exposure=1
    world=bpy.data.worlds.new('Cielo_Noche_Azul');world.use_nodes=True;scene.world=world
    nt=world.node_tree;bs=nt.nodes.get('Background');bs.inputs['Color'].default_value=(.009,.018,.055,1);bs.inputs['Strength'].default_value=.32
    noise=nt.nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=3;noise.inputs['Detail'].default_value=3
    tc=nt.nodes.new('ShaderNodeTexCoord');nt.links.new(tc.outputs['Normal'],noise.inputs['Vector'])
    ramp=nt.nodes.new('ShaderNodeValToRGB');ramp.color_ramp.elements[0].color=(.003,.005,.018,1);ramp.color_ramp.elements[1].color=(.025,.075,.23,1);nt.links.new(noise.outputs['Fac'],ramp.inputs[0]);nt.links.new(ramp.outputs[0],bs.inputs['Color'])
    sun=light('Luna_Azul',(0,0,300),(.36,.56,1),2.0,kind='SUN');sun.rotation_euler=(math.radians(25),math.radians(-25),math.radians(-35));sun.data.angle=.2
    for name,p,color,energy,target in [('Relleno_Ciudad',(0,-100,240),(.32,.56,1),350000,(0,0,0)),('Contraluz_Violeta',(0,260,170),(.48,.13,1),250000,(0,0,40)),('Rojo_Reflejo',(-140,-220,95),(1,.14,.04),140000,(0,-80,60))]:
        o=light(name,p,color,energy,kind='AREA',size=200);o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
    cube('Base_Ciudad',(0,-40,-2),(1800,1800,4),M['Negro'],'12_ATMOSFERA')
    # Subtle large-scale ground street grid.
    for v in range(-800,801,70):
        cube('Avenida_Urbana',(v,-40,.03),(8,1680,.03),M['Asfalto'],'12_ATMOSFERA')
        cube('Avenida_Urbana',(0,v,.04),(1680,8,.03),M['Asfalto'],'12_ATMOSFERA')
    fog=bpy.data.materials.new('Bruma_Urbana');fog.use_nodes=True;fog.node_tree.nodes.clear();out=fog.node_tree.nodes.new('ShaderNodeOutputMaterial');v=fog.node_tree.nodes.new('ShaderNodeVolumePrincipled');v.inputs['Density'].default_value=.00035;v.inputs['Color'].default_value=(.2,.3,.5,1);fog.node_tree.links.new(v.outputs['Volume'],out.inputs['Volume'])
    o=cube('Bruma_Atmosferica',(0,-40,120),(1780,1780,245),fog,'12_ATMOSFERA');o.display_type='WIRE'
    cams=[camera('01_Aerea',(1000,-1250,1250),(0,-70,35),36),camera('02_Loops',(95,-205,115),(12,-100,77),34),camera('03_Puente',(-235,-130,170),(-105,-100,60),36),camera('04_Carretera',(-190,-100,49),(-70,-100,54),27),camera('05_Ciudad',(220,-245,135),(30,55,70),36),camera('06_Panorama',(1250,-1600,1050),(0,-70,50),35),camera('07_Expreso_Sur',(100,-790,220),(-80,-620,72),33),camera('08_Galeria_Este',(100,-62,26),(250,-62,26),28),camera('09_Industrial',(-630,-410,180),(-510,-130,105),34)]
    for cam in cams:cam.data.clip_end=5000
    scene.camera=cams[1]
    scene.use_nodes=True;nt=scene.node_tree;nt.nodes.clear();r=nt.nodes.new('CompositorNodeRLayers');g=nt.nodes.new('CompositorNodeGlare');g.glare_type='FOG_GLOW';g.quality='MEDIUM';g.threshold=1.4;g.size=7;out=nt.nodes.new('CompositorNodeComposite');nt.links.new(r.outputs['Image'],g.inputs['Image']);nt.links.new(g.outputs['Image'],out.inputs[0])
    for screen in bpy.data.screens:
        for a in screen.areas:
            if a.type=='VIEW_3D':
                a.spaces.active.region_3d.view_perspective='CAMERA';a.spaces.active.clip_end=2500
                a.spaces.active.shading.type='MATERIAL';a.spaces.active.shading.use_scene_world=True;a.spaces.active.shading.use_scene_lights=True
    return cams
