import bpy,json,math
from Utilidades import ROOT
from Generador_Carreteras import SECTORS,ROUTE
def validate():
    seams=[]
    for (a,pa),(b,pb) in zip(SECTORS,SECTORS[1:]):
        seams.append({'from':a,'to':b,'gap_m':(pa[-1][0]-pb[0][0]).length,'tangent_dot':pa[-1][1].dot(pb[0][1]),'normal_dot':pa[-1][3].dot(pb[0][3])})
    if any(s['gap_m']>1e-5 or s['tangent_dot']<.999 for s in seams):raise RuntimeError('Discontinuous road seam')
    # Screen for non-adjacent centerline crossings within the 12 m main-road width.
    cumulative=[0.0]
    for a,b in zip(ROUTE,ROUTE[1:]):cumulative.append(cumulative[-1]+(b[0]-a[0]).length)
    proximity=[]
    for i in range(0,len(ROUTE),3):
        for j in range(i+3,len(ROUTE),3):
            if cumulative[j]-cumulative[i]<35:continue
            distance=(ROUTE[i][0]-ROUTE[j][0]).length
            if distance<12:proximity.append({'a':i,'b':j,'distance_m':distance})
    if proximity:raise RuntimeError('Main-road non-adjacent proximity: '+json.dumps(proximity[:8]))
    invalid=[];degen=0;tri=0
    for o in bpy.data.objects:
        if o.type=='MESH':
            if not all(math.isfinite(v) for vert in o.data.vertices for v in vert.co):invalid.append(o.name)
            degen+=sum(p.area<1e-9 for p in o.data.polygons)
            tri+=sum(max(0,len(p.vertices)-2) for p in o.data.polygons)
    report={'blender':bpy.app.version_string,'objects':len(bpy.data.objects),'meshes':sum(o.type=='MESH' for o in bpy.data.objects),'triangles_including_collision':tri,'materials':len(bpy.data.materials),'cameras':sum(o.type=='CAMERA' for o in bpy.data.objects),'route_length_m':sum((b[0]-a[0]).length for a,b in zip(ROUTE,ROUTE[1:])),'seams':seams,'nonadjacent_centerline_pairs_within_12m':proximity,'invalid_coordinates':invalid,'degenerate_faces':degen,'status':'geometric checks only; Unity gameplay not tested','units':'meters','limitations':['Original interpretation based on images; not exact extraction of a game level','No playable character, loop adhesion or gravity controller','FBX does not retain procedural shaders, atmosphere, or Blender lights','Optional side lane has an intentional jump gap; controller required in Unity','LOD tags and sectors exist; automatic LOD switching and streaming need Unity setup']}
    (ROOT/'10_Informes/validacion.json').write_text(json.dumps(report,indent=2),encoding='utf8')
    if invalid or degen:raise RuntimeError(f'Invalid geometry: {invalid}, degenerate faces: {degen}')
    print('VALIDATION',json.dumps({k:v for k,v in report.items() if k!='seams'}));return report
