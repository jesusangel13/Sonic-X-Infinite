import bpy,json
from pathlib import Path
bpy.context.preferences.filepaths.save_version=0
r=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/IntroBlender');r.mkdir(parents=True,exist_ok=True)
s=bpy.context.scene;s.sequence_editor_create();v=s.sequence_editor.sequences.new_movie('Intro','C:/Users/jesus/Downloads/ev430_Acabado_Generations_Lava_Animada.mp4',1,1)
fps=v.fps;s.render.fps=round(fps);s.render.resolution_x=960;s.render.resolution_y=540;s.render.resolution_percentage=100;s.render.image_settings.file_format='PNG';s.render.use_sequencer=True
info={'fps':fps,'frames':v.frame_final_duration,'seconds':v.frame_final_duration/fps};(r/'metadata.json').write_text(json.dumps(info));print(info)
for t in [1,info['seconds']/2,info['seconds']-1]:
 s.frame_set(1+round(t*fps));s.render.filepath=str(r/('t_%04d.png'%round(t)));bpy.ops.render.render(write_still=True)
