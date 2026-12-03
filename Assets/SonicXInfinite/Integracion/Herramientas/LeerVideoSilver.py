import bpy,json
from pathlib import Path
bpy.context.preferences.filepaths.save_version=0
root=Path('D:/SurgeEngine-main/SurgeEngine-main/Assets/SonicXInfinite/Integracion/Informes/ReferenciaSilver');root.mkdir(parents=True,exist_ok=True)
s=bpy.context.scene;s.sequence_editor_create()
strip=s.sequence_editor.sequences.new_movie('Reference','C:/Users/jesus/AppData/Local/Packages/Microsoft.ScreenSketch_8wekyb3d8bbwe/TempState/Recordings/20261112-1457-37.4322516.mp4',1,1)
fps=strip.fps;s.render.fps=round(fps);s.render.resolution_x=960;s.render.resolution_y=540;s.render.resolution_percentage=100;s.render.image_settings.file_format='PNG';s.render.use_sequencer=True
info={'fps':fps,'frames':strip.frame_final_duration,'seconds':strip.frame_final_duration/fps};(root/'metadata.json').write_text(json.dumps(info));print(info)
for t in [2,4,6,8,12,14,16,18,24,26,28,32,44,46,48,52,54,56,84,86,88,92,104,106,108,112,114,116,118,122,124]:
 s.frame_set(1+round(t*fps));s.render.filepath=str(root/('t_%04d.png'%t));bpy.ops.render.render(write_still=True)

