import bpy
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parents[1]
bpy.ops.wm.open_mainfile(filepath=str(ROOT/'Radical_Highway_Master.blend'))
scene=bpy.context.scene;c=bpy.data.objects['03_Puente'];c.location=(-235,-130,170);c.rotation_euler=(Vector((-105,-100,60))-c.location).to_track_quat('-Z','Y').to_euler();c.data.lens=36
scene.eevee.taa_render_samples=64
for name in ['01_Aerea','03_Puente','06_Panorama']:
    scene.camera=bpy.data.objects[name];scene.render.filepath=str(ROOT/'07_Renders'/f'{name}.png');bpy.ops.render.render(write_still=True)
scene.camera=bpy.data.objects['02_Loops'];bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Radical_Highway_Master.blend'))
