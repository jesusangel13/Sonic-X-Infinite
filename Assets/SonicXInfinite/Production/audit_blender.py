import bpy,json
bpy.ops.wm.open_mainfile(filepath='D:/Radical_Highway_Blender_4.2/Radical_Highway_Master.blend')
report={'objects':[{'name':o.name,'type':o.type,'dimensions':list(o.dimensions),'location':list(o.location)} for o in bpy.data.objects]}
with open('D:/SurgeEngine-main/SurgeEngine-main/Backups/SonicXInfiniteMenu_20261031/city-audit.json','w') as f:json.dump(report,f,indent=2)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath='D:/infinite/PC _ Computer - Sonic Forces - Enemies & Bosses - Infinite/Animaciones/-pose iconica/pose iconica.fbx')
with open('D:/SurgeEngine-main/SurgeEngine-main/Backups/SonicXInfiniteMenu_20261031/infinite-audit.json','w') as f:json.dump({'objects':[{'name':o.name,'type':o.type,'dimensions':list(o.dimensions),'location':list(o.location),'materials':[m.name for m in o.data.materials] if o.type=='MESH' else []} for o in bpy.data.objects],'actions':[{'name':a.name,'range':list(a.frame_range)} for a in bpy.data.actions]},f,indent=2)
