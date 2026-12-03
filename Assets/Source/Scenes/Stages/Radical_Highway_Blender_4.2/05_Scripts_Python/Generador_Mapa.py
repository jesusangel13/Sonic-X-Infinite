import sys,traceback,time,json,bpy
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from Utilidades import *
import Materiales_PBR,Generador_Carreteras,Generador_Puentes,Generador_Edificios,Decoraciones,Iluminacion,Validacion_Mapa,Optimizar,Infraestructura_Ampliada
def main():
    start=time.time();scene=bpy.context.scene
    # Dedicated factory session; no existing user session or project is changed.
    previous=bpy.data.collections.get('RADICAL_HIGHWAY')
    if previous:
        for o in list(previous.all_objects):bpy.data.objects.remove(o,do_unlink=True)
        for c in list(previous.children):bpy.data.collections.remove(c)
        bpy.data.collections.remove(previous)
    elif not bpy.data.filepath and set(bpy.data.objects.keys())=={'Cube','Camera','Light'}:
        for o in list(bpy.data.objects):bpy.data.objects.remove(o,do_unlink=True)
    root=bpy.data.collections.new('RADICAL_HIGHWAY');scene.collection.children.link(root)
    for c in COLS:col(c)
    scene.unit_settings.system='METRIC';scene.unit_settings.scale_length=1;scene.unit_settings.length_unit='METERS'
    Materiales_PBR.build();Generador_Carreteras.build();Generador_Puentes.build();save('09_Backups/01_Geometria.blend');print('GEOMETRY SAVED',flush=True)
    count=Generador_Edificios.build();Decoraciones.build();Infraestructura_Ampliada.build();cams=Iluminacion.build();print('CITY',count,flush=True)
    # Pack each visual reference; hidden image empties can be enabled for editing.
    for i,p in enumerate(sorted((ROOT/'01_Referencias/Imagenes_Originales').glob('*.png'))):
        im=bpy.data.images.load(str(p));im.pack();o=obj('Referencia_'+str(i+1),None,'00_REFERENCIAS');o.empty_display_type='IMAGE';o.data=im;o.empty_display_size=30;o.hide_render=True;o.hide_set(True)
    Optimizar.build();report=Validacion_Mapa.validate();save();print('MASTER SAVED',flush=True)
    bpy.ops.object.select_all(action='DESELECT')
    for o in root.all_objects:
        if o.type in ['MESH','CURVE','FONT','EMPTY'] and not any(c.name in ['00_REFERENCIAS','12_ATMOSFERA'] for c in o.users_collection):
            o.hide_set(False);o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(ROOT/'08_Exportaciones_Unity/Radical_Highway_Unity.fbx'),use_selection=True,object_types={'MESH','OTHER','EMPTY'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=False,use_mesh_modifiers=True,add_leaf_bones=False,path_mode='AUTO')
    # Re-hide collider proxies and reference helpers for the delivered master.
    for o in col('14_COLLISIONES').objects:o.hide_set(True)
    bpy.ops.object.select_all(action='DESELECT');save()
    for cam in cams:
        scene.camera=cam;scene.render.filepath=str(ROOT/'07_Renders'/f'{cam.name}.png');print('RENDER',cam.name,flush=True);bpy.ops.render.render(write_still=True)
    scene.camera=cams[1];save()
    (ROOT/'10_Informes/ejecucion.json').write_text(json.dumps({'completed':True,'elapsed_seconds':time.time()-start,'buildings':count,'renders':[c.name+'.png' for c in cams]},indent=2),encoding='utf8')
if __name__=='__main__':
    try:main()
    except Exception:
        (ROOT/'10_Informes/error.log').write_text(traceback.format_exc(),encoding='utf8');traceback.print_exc();raise
