import bpy,json,re,hashlib
from pathlib import Path
root=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion');textures=root/'Personajes/Silver/Objetos/Animados/Texturas';textures.mkdir(parents=True,exist_ok=True);report=[]
for name in ['bsl_nl6_obj_presscars_00','Bsl_obj_meteo_signs','Bsl_obj_meteorsmash']:
 bpy.ops.wm.open_mainfile(filepath='D:/Shadow_Blender_Study/03_Blender/Silver_Boss_Battle/Objetos_Animados/'+name+'.blend');paths={};errors=[]
 for image in bpy.data.images:
  try:
   if image.source not in {'FILE','GENERATED'}:continue
   if len(image.pixels):image.pixels[0]
   if not image.size[0]:continue
   temporary=textures/'generated_image.png';image.filepath_raw=str(temporary);image.file_format='PNG';image.save();digest=hashlib.sha256(temporary.read_bytes()).hexdigest()[:24];target=textures/(digest+'.png')
   if target.exists():temporary.unlink()
   else:temporary.rename(target)
   paths[image.name]=str(target.relative_to(root)).replace('\\','/')
  except Exception as e:errors.append(str(e))
 mats=[]
 for m in bpy.data.materials:
  images=[n.image for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.name in paths] if m.use_nodes else []
  mats.append({'name':m.name,'baseColor':paths.get(images[0].name) if images else None})
 report.append({'name':name,'materials':mats,'errors':errors})
(root/'Informes/Objetos_animados_materiales.json').write_text(json.dumps({'objects':report},indent=2))
