import bpy, math
from mathutils import Vector
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
COLS=['00_REFERENCIAS','01_CARRETERA_PRINCIPAL','02_RUTAS_ALTERNATIVAS','03_LOOPS','04_PUENTES','05_RASCACIELOS','06_EDIFICIOS_FONDO','07_SENALES','08_ANILLOS','09_OBSTACULOS','10_DECORACIONES','11_LUCES','12_ATMOSFERA','13_CAMARAS','14_COLLISIONES']
def col(name):
    c=bpy.data.collections.get(name)
    if not c:
        c=bpy.data.collections.new(name); bpy.data.collections['RADICAL_HIGHWAY'].children.link(c)
    return c
def clear(names):
    for name in names:
        c=bpy.data.collections.get(name)
        if c:
            for o in list(c.objects): bpy.data.objects.remove(o,do_unlink=True)
def obj(name,data,collection,mat=None):
    o=bpy.data.objects.new(name,data); col(collection).objects.link(o)
    if mat and hasattr(data,'materials'): data.materials.append(mat)
    o['sector']=collection; return o
def mesh(name,verts,faces,collection,mat,uv=None):
    m=bpy.data.meshes.new(name+'_Malla'); m.from_pydata(verts,[],faces); m.update()
    o=obj(name,m,collection,mat)
    if uv:
        layer=m.uv_layers.new(name='UV_Ruta')
        for p in m.polygons:
            for li in p.loop_indices: layer.data[li].uv=uv[m.loops[li].vertex_index]
    return o
_cubes={}
def cube(name,loc,size,mat,collection,bevel=0):
    key=mat.name
    if key not in _cubes or _cubes[key].name not in bpy.data.meshes:
        m=bpy.data.meshes.new('Modulo_Caja_'+key)
        m.from_pydata([(x*.5,y*.5,z*.5) for z in [-1,1] for y in [-1,1] for x in [-1,1]],[],[(0,2,3,1),(4,5,7,6),(0,1,5,4),(2,6,7,3),(0,4,6,2),(1,3,7,5)])
        m.materials.append(mat); _cubes[key]=m
    o=obj(name,_cubes[key],collection);o.location=loc;o.scale=size
    if bevel:
        # Applied scale matters for a consistent bevel width.
        o.data=o.data.copy()
        for v in o.data.vertices: v.co=Vector((v.co.x*size[0],v.co.y*size[1],v.co.z*size[2]))
        o.scale=(1,1,1); mod=o.modifiers.new('Bordes_mecanizados','BEVEL');mod.width=bevel;mod.segments=2
    return o
def beam(name,a,b,width,mat,c):
    a,b=Vector(a),Vector(b);o=cube(name,(a+b)/2,(width,width,(b-a).length),mat,c)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler();return o
def tube(name,points,radius,mat,c):
    cu=bpy.data.curves.new(name,'CURVE');cu.dimensions='3D';cu.resolution_u=1;cu.bevel_depth=radius;cu.bevel_resolution=2
    s=cu.splines.new('POLY');s.points.add(len(points)-1)
    for v,p in zip(s.points,points):v.co=(*p,1)
    return obj(name,cu,c,mat)
_tori={}
def torus(name,p,r,minor,axis,mat,c):
    key=(r,minor,mat.name)
    if key not in _tori:
        vs=[];fs=[];n=40;k=8
        for i in range(n):
            a=i*math.tau/n
            for j in range(k):
                b=j*math.tau/k;vs.append(((r+minor*math.cos(b))*math.cos(a),(r+minor*math.cos(b))*math.sin(a),minor*math.sin(b)))
        for i in range(n):
            for j in range(k):fs.append((i*k+j,((i+1)%n)*k+j,((i+1)%n)*k+(j+1)%k,i*k+(j+1)%k))
        m=bpy.data.meshes.new('Modulo_Aro_'+mat.name);m.from_pydata(vs,[],fs);m.materials.append(mat)
        for f in m.polygons:f.use_smooth=True
        _tori[key]=m
    o=obj(name,_tori[key],c);o.location=p;o.rotation_euler=Vector(axis).to_track_quat('Z','Y').to_euler();return o
def text(name,body,p,size,mat,c,rotation=(math.pi/2,0,0)):
    d=bpy.data.curves.new(name,'FONT');d.body=body;d.align_x='CENTER';d.size=size;d.extrude=.015;d.bevel_depth=.006
    o=obj(name,d,c,mat);o.location=p;o.rotation_euler=rotation;return o
def light(name,p,color,energy,c='11_LUCES',kind='POINT',size=1):
    d=bpy.data.lights.new(name,kind);d.color=color;d.energy=energy
    if kind=='POINT':d.shadow_soft_size=size
    if kind=='AREA':d.shape='DISK';d.size=size
    o=obj(name,d,c);o.location=p;return o
def save(name='Radical_Highway_Master.blend'):
    bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/name))
