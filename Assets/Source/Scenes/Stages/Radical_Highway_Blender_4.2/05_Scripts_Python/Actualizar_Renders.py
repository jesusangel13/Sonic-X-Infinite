import bpy
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parents[1]
bpy.ops.wm.open_mainfile(filepath=str(ROOT/'Radical_Highway_Master.blend'))
scene=bpy.context.scene
for name,p,target in [('01_Aerea',(1200,-1550,1450),(50,-230,45)),('06_Panorama',(1400,-1800,1200),(60,-250,45))]:
    cam=bpy.data.objects[name];cam.location=p;cam.rotation_euler=(Vector(target)-cam.location).to_track_quat('-Z','Y').to_euler()
for cam in sorted((o for o in bpy.data.collections['13_CAMARAS'].objects if o.type=='CAMERA'),key=lambda o:o.name):
    scene.camera=cam;scene.render.filepath=str(ROOT/'07_Renders'/f'{cam.name}.png');print('RENDER',cam.name,flush=True);bpy.ops.render.render(write_still=True)
scene.camera=bpy.data.objects['11_Final_Peaje'];bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Radical_Highway_Master.blend'))
