import bpy
from Utilidades import mesh,col
def merge(group,name,collection):
    if len(group)<2:return
    verts=[];faces=[];uv=[]
    mat=group[0].data.materials[0]
    for o in group:
        offset=len(verts);verts.extend(o.matrix_world@v.co for v in o.data.vertices)
        faces.extend(tuple(offset+i for i in p.vertices) for p in o.data.polygons)
        for v in o.data.vertices:uv.append((v.co.x*.1,v.co.y*.1))
    out=mesh(name,verts,faces,collection,mat,uv);out['batch']='static sector detail'
    for o in group:bpy.data.objects.remove(o,do_unlink=True)
def build():
    bpy.context.view_layer.update()
    for c in ['01_CARRETERA_PRINCIPAL','02_RUTAS_ALTERNATIVAS','03_LOOPS','07_SENALES']:
        groups={}
        for o in list(col(c).objects):
            if o.type!='MESH':continue
            for token in ['_Carril_Amarillo','_Carril_Blanco','_Flecha_Lateral','_Flecha','_Chevron_Suelo']:
                if token in o.name:
                    prefix=o.name.split(token)[0];groups.setdefault((prefix,token),[]).append(o);break
        for (prefix,token),group in groups.items():merge(group,prefix+token+'_Batch',c)
    for c in ['05_RASCACIELOS','06_EDIFICIOS_FONDO']:
        groups={}
        for o in list(col(c).objects):
            if o.type=='MESH' and '_Montante' in o.name:groups.setdefault(o.name.split('_Montante')[0],[]).append(o)
        for prefix,group in groups.items():merge(group,prefix+'_Montantes_Batch',c)
