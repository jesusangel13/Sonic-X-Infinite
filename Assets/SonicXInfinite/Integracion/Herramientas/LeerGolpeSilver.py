import bpy,json
from pathlib import Path
bpy.context.preferences.filepaths.save_version=0
root=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/GolpeSilverReferencia');root.mkdir(parents=True,exist_ok=True)
s=bpy.context.scene;s.sequence_editor_create()
strip=s.sequence_editor.sequences.new_movie('Reference','C:/Users/jesus/Videos/Grabaciones de pantalla/Grabación de pantalla 2026-11-12 095946.mp4',1,1)
fps=strip.fps;s.render.fps=round(fps);s.render.resolution_x=960;s.render.resolution_y=540;s.render.resolution_percentage=100;s.render.image_settings.file_format='PNG';s.render.use_sequencer=True
info={'fps':fps,'frames':strip.frame_final_duration,'seconds':strip.frame_final_duration/fps};(root/'metadata.json').write_text(json.dumps(info));print(info)
for t in [30.5,31,31.5,32,32.5,33,34,35]:
 s.frame_set(1+round(t*fps));s.render.filepath=str(root/('ms_%05d.png'%round(t*1000)));bpy.ops.render.render(write_still=True)



