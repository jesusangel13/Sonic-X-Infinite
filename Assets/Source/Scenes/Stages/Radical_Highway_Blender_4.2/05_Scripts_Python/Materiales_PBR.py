import bpy
from Utilidades import ROOT
M={}
def material(name,color,metal=0,rough=.4,emission=0):
    m=bpy.data.materials.get(name) or bpy.data.materials.new(name);m.use_nodes=True
    nt=m.node_tree;nt.nodes.clear();out=nt.nodes.new('ShaderNodeOutputMaterial');bs=nt.nodes.new('ShaderNodeBsdfPrincipled');nt.links.new(bs.outputs['BSDF'],out.inputs['Surface'])
    bs.inputs['Base Color'].default_value=(*color,1);bs.inputs['Metallic'].default_value=metal;bs.inputs['Roughness'].default_value=rough
    bs.inputs['Emission Color'].default_value=(*color,1);bs.inputs['Emission Strength'].default_value=emission
    m.diffuse_color=(*color,1);M[name]=m;return m,bs
def build():
    specs=[('Rojo_Acero',(.48,.012,.008),.65,.31,0),('Rojo_Luz',(1,.018,.004),.2,.3,5),('Acero',(.09,.15,.19),.8,.32,0),('Concreto',(.12,.19,.22),.1,.74,0),('Cristal',(.013,.047,.069),.65,.2,0),('Blanco_Flechas',(.75,.89,1),.1,.38,1.4),('Amarillo',(.95,.58,.015),.35,.4,0),('Oro_Anillos',(.95,.48,.012),.8,.23,.15),('Azul_Impulso',(.008,.24,1),.45,.2,7),('Negro',(.009,.012,.018),.3,.42,0),('Ventana_Calida',(.9,.59,.19),.15,.32,1.8),('Ventana_Fria',(.19,.56,.77),.2,.24,1.4),('Ventana_Apagada',(.02,.045,.065),.55,.2,0),('Violeta',(.35,.015,.7),.15,.3,4),('Pantalla_Azul',(.01,.07,.5),.2,.3,2.2),('Luz_Farola',(.55,.83,1),.1,.25,8)]
    for spec in specs:material(*spec)
    m,bs=material('Asfalto',(.06,.075,.09),.08,.87)
    nt=m.node_tree;n=nt.nodes.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=5;n.inputs['Detail'].default_value=3
    tc=nt.nodes.new('ShaderNodeTexCoord');nt.links.new(tc.outputs['Object'],n.inputs['Vector'])
    ramp=nt.nodes.new('ShaderNodeValToRGB');ramp.color_ramp.elements[0].color=(.035,.043,.053,1);ramp.color_ramp.elements[1].color=(.15,.18,.2,1)
    nt.links.new(n.outputs['Fac'],ramp.inputs[0]);nt.links.new(ramp.outputs[0],bs.inputs['Base Color'])
    bump=nt.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.25;bump.inputs['Distance'].default_value=.07;nt.links.new(n.outputs['Fac'],bump.inputs['Height']);nt.links.new(bump.outputs['Normal'],bs.inputs['Normal'])
    # Native procedural resources remain editable and do not need external texture files.
    for m in M.values():m.use_fake_user=True
    bpy.data.libraries.write(str(ROOT/'04_Materiales/Materiales_Radical.blend'),set(M.values()))
    (ROOT/'03_Texturas/LEEME.txt').write_text('Materiales procedurales originales contenidos en el maestro y biblioteca de materiales. Asfalto: Noise + ColorRamp + Bump. Las ventanas y marcas son geometria independiente. No hay texturas descargadas. En Unity reconstruir shaders; FBX no conserva los nodos de Blender.',encoding='utf8')
    return M
