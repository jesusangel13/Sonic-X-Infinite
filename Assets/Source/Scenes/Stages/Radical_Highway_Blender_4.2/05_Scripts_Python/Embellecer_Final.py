import bpy,sys,math,json,traceback
from pathlib import Path
from mathutils import Vector,Matrix
sys.path.insert(0,str(Path(__file__).resolve().parent))
from Utilidades import *
from Materiales_PBR import M,material
from Generador_Carreteras import frame,line,arc,expressway,road,strip
from Generador_Edificios import tower
from Iluminacion import camera

def local_box(name,p,t,s,n,size,mat,c='10_DECORACIONES',bevel=0):
    o=cube(name,p,size,mat,c,bevel);o.rotation_euler=Matrix((t,s,n)).transposed().to_euler();return o
def label(name,body,p,t,s,n,size,mat):
    o=text(name,body,p,size,mat,'07_SENALES');o.rotation_euler=Matrix((-s,n,-t)).transposed().to_euler();return o
def descent_arc(cx,cy,r,a,b,z0,z1,n=120,bank=.24):
    out=[];sgn=1 if b>a else -1
    for i in range(n+1):
        u=i/n;q=a+(b-a)*u;z=z0+(z1-z0)*u*u*(3-2*u)
        t=Vector((-r*math.sin(q)*(b-a),r*math.cos(q)*(b-a),(z1-z0)*6*u*(1-u))).normalized()
        s=Vector((-t.y,t.x,0)).normalized();angle=bank*math.sin(math.pi*u)**2;s=s*math.cos(angle)+Vector((0,0,math.sin(angle)))
        out.append(frame((cx+r*math.cos(q),cy+r*math.sin(q),z),t,s))
    return out
def warning(p,t,s,n,name,height=7):
    local_box(name,p+n*height/2,t,s,n,(1.5,2.3,height),M['Negro'],bevel=.08)
    # Physical diagonal paint strips on the approach-facing side.
    for z in range(0,int(height),2):
        pts=[p-t*.77+s*y+n*(zz+z) for y,zz in [(-1.15,0),(1.15,.9),(1.15,1.75),(-1.15,.85)]]
        mesh(name+'_Banda',pts,[(0,1,2,3)],'07_SENALES',M['Amarillo'])
    local_box(name+'_Base',p,t,s,n,(2.5,3,.6),M['Naranja_Obra'],bevel=.14)
    local_box(name+'_Baliza',p+n*(height+.2),t,s,n,(.3,.5,.35),M['Rojo_Luz'])
def build():
    bpy.ops.wm.open_mainfile(filepath=str(ROOT/'Radical_Highway_Master.blend'))
    bpy.data.batch_remove(ids=[o for o in bpy.data.objects if o.get('rh_embellecer')])
    before=set(bpy.data.objects)
    M.update({m.name:m for m in bpy.data.materials})
    material('Naranja_Obra',(.95,.16,.006),.25,.38)
    material('Cian_Panel',(.008,.55,.8),.35,.27,3)
    material('Magenta_Panel',(.7,.009,.23),.3,.3,3)
    baseline=ROOT/'10_Informes/recorrido_base_6774.json'
    if not baseline.exists():baseline.write_bytes((ROOT/'10_Informes/recorrido.json').read_bytes())
    old=json.loads(baseline.read_text());base=[]
    for f in old:
        p,t,n=Vector(f['position']),Vector(f['tangent']),Vector(f['normal']);base.append(frame(p,t,n.cross(t)))
    parts=[('S31_Bajada_Canyon',line((180,-400,90),(180,-550,35),100)),
      ('S32_Curva_Descendente',descent_arc(300,-550,120,math.pi,math.pi*1.5,35,25,140,-.28)),
      ('S33_Onda_Neon',expressway((300,-670,25),(560,-670,95),25,20,160)),
      ('S34_Bajada_En_Curva',descent_arc(560,-790,120,math.pi/2,0,95,35,160,.32)),
      ('S35_Horquilla_Obra',descent_arc(560,-790,120,0,-math.pi/2,35,35,140,-.3)),
      ('S36_Bulevar_Luminoso',expressway((560,-910,35),(240,-910,55),32,16,180)),
      ('S37_Descenso_Final',descent_arc(240,-830,80,-math.pi/2,-math.pi,55,20,140,-.24)),
      ('S38_Acceso_Peaje',line((160,-830,20),(160,-760,20),50)),
      ('S39_Plaza_Final',line((160,-760,20),(160,-710,20),40))]
    route=list(base);seams=[];last=base[-1]
    for name,path in parts:
        gap=(last[0]-path[0][0]).length;dot=last[1].dot(path[0][1]);assert gap<1e-4 and dot>.999,(name,gap,dot)
        seams.append({'sector':name,'gap_m':gap,'tangent_dot':dot})
        width=28 if name=='S39_Plaza_Final' else 12
        surface=road(name,path,'01_CARRETERA_PRINCIPAL',width)
        proxy=obj('COL_'+surface.name,surface.data,'14_COLLISIONES');proxy.hide_render=True;proxy.hide_set(True)
        route.extend(path[1:]);last=path[-1]
    # Widen the arrival approach smoothly rather than leave a sudden deck edge.
    join=parts[-2][1];strip('Final_Transicion_Ensanche',join,28,0,-.08,.65,M['Rojo_Acero'],'10_DECORACIONES')
    # Dramatic construction elements frame the existing curves without obstructing lanes.
    for idx in [260,390,650,1220,1600,2350,3100]:
        p,t,s,n=base[min(idx,len(base)-1)]
        if n.z<.75:continue
        for side in [-1,1]:warning(p+s*side*9.5,t,s,n,'Obra_Columna_'+str(idx)+'_'+str(side))
        for side in [-1,1]:
            q=p+s*side*10+t*7
            local_box('Obra_Panel_Acero',q+n*4,t,s,n,(.5,7,8),M['Rojo_Acero'])
            beam('Obra_Panel_Cruz',q-s*3+n*.5,q+s*3+n*7.5,.35,M['Acero'],'10_DECORACIONES')
            beam('Obra_Panel_Cruz',q+s*3+n*.5,q-s*3+n*7.5,.35,M['Acero'],'10_DECORACIONES')
            label('Obra_Aviso','DANGER\nCONSTRUCTION',q-t*.3+n*3.6,t,s,n,.8,M['Amarillo'])
    # Colourful advertising and bridge-like gantries along the new descents.
    for k,(name,path) in enumerate(parts[:7]):
        for i in range(18,len(path)-15,38):
            p,t,s,n=path[i]
            for side in [-1,1]:warning(p+s*side*9,t,s,n,name+'_Baliza_Obra',5)
            beam(name+'_Portico',p-s*10+n*10,p+s*10+n*10,.6,M['Rojo_Acero'],'10_DECORACIONES')
            for side in [-1,1]:beam(name+'_Portico_Poste',p+s*side*10,p+s*side*10+n*10,.5,M['Rojo_Acero'],'10_DECORACIONES')
            q=p+n*10.5
            local_box(name+'_Pantalla',q,t,s,n,(.45,16,2.2),M['Pantalla_Azul'])
            label(name+'_Titulo',['NIGHT EXPRESS','RADICAL HIGHWAY','HARBOR DISTRICT'][k%3],q-t*.3-n*.45,t,s,n,1.1,M['Blanco_Flechas'])
        for side in [-1,1]:
            tube(name+'_Neon_Lateral',[p+s*side*6.2+n*.28 for p,t,s,n in path],.07,M['Cian_Panel' if k%2 else 'Magenta_Panel'],'10_DECORACIONES')
    # Toll plaza inspired by reference 2; centre lane stays completely open.
    t=Vector((0,1,0));s=Vector((-1,0,0));n=Vector((0,0,1));z=20
    for side in [-1,1]:
        x=160+side*9
        cube('Final_Cabina_Peaje',(x,-751,z+3),(3.4,8,6),M['Rojo_Acero'],'10_DECORACIONES',.15)
        cube('Final_Ventana_Cabina',(x-side*1.75,-751,z+3.5),(.12,4,2),M['Cristal'],'10_DECORACIONES')
        for yy in [-754,-750,-747]:
            cube('Final_Rejilla',(x,-756.08,z+2+(yy+754)*.4),(2.7,.1,.22),M['Negro'],'10_DECORACIONES')
        warning(Vector((x,-757,z)),t,s,n,'Final_Proteccion_Cabina',4)
        label('Final_Numero_Carril','2' if side<0 else '3',Vector((x,-756.25,z+8.4)),t,s,n,1.6,M['Blanco_Flechas'])
    cube('Final_Marquesina',(160,-751,z+9.8),(28,12,1.1),M['Acero'],'10_DECORACIONES',.12)
    for x in range(148,173,4):beam('Final_Viga_Techo',(x,-757,z+9),(x,-745,z+9),.28,M['Rojo_Acero'],'10_DECORACIONES')
    # Centrepiece socket is an empty marker only, ready for the user's giant ring.
    socket=obj('FINAL_SOCKET_GIANT_RING',None,'01_CARRETERA_PRINCIPAL');socket.location=(160,-724,25.5);socket.empty_display_type='CIRCLE';socket.empty_display_size=5
    socket['purpose']='Place your giant finish ring here';socket['suggested_diameter_m']=10;socket['plane_normal_blender']='+Y'
    cube('Final_Pedestal',(160,-724,z+.22),(11,6,.44),M['Acero'],'10_DECORACIONES',.12)
    for x in [152,168]:
        cube('Final_Luz_Escenica',(x,-724,z+4),(.7,.7,8),M['Cian_Panel'],'10_DECORACIONES')
        light('Final_Acento',(x,-728,z+6),(.02,.6,1),1300,size=2)
    cube('Final_Cartel',(160,-719,z+10),(18,.6,4),M['Pantalla_Azul'],'07_SENALES',.2)
    label('Final_Cartel_Titulo','CHAOS SODA',Vector((160,-719.4,z+9.4)),t,s,n,1.65,M['Blanco_Flechas'])
    # Checkerboard finish line and advertising blocks, all original geometry.
    for x in range(147,173):
        for j in range(2):cube('Final_Meta_Cuadro',(x+.5,-740+j,z+.045),(1,1,.05),M['Blanco_Flechas' if (x+j)%2 else 'Negro'],'07_SENALES')
    for name,path in parts:
        for i in range(10,len(path)-5,22):
            p,t,s,n=path[i];coords=[(-2,-2),(-1,-2),(1,0),(-1,2),(-2,2),(0,0)]
            mesh(name+'_Chevron_Suelo',[p+t*x+s*y+n*.045 for x,y in coords],[(0,1,2,3,4,5)],'07_SENALES',M['Blanco_Flechas'])
    # Extend the ground and add a skyline around the finale, leaving the route corridor open.
    bpy.data.objects['Base_Ciudad'].scale.y=2300
    import random;random.seed(77);new_buildings=0
    for x in range(80,821,65):
        for y in range(-1040,-700,65):
            if min(math.hypot(x-p.x,y-p.y) for p,t,s,n in route)<50:continue
            tower('Final_Distrito_Torre_'+str(new_buildings),x,y,random.uniform(22,31),25,random.uniform(45,100),new_buildings,True);new_buildings+=1
    bpy.data.objects['FINISH'].location=(160,-710,20)
    cams=[camera('10_Bajadas_Neon',(795,-1060,270),(470,-785,48),34),camera('11_Final_Peaje',(160,-788,28),(160,-724,26),32),camera('12_Final_Aerea',(280,-885,120),(160,-742,23),36)]
    for cam in cams:cam.data.clip_end=5000
    for i in [7,8]:
        im=bpy.data.images.load(str(ROOT/'01_Referencias/Imagenes_Originales'/f'Referencia_{i:02d}.png'));im.pack()
        o=obj('Referencia_Nueva_'+str(i),None,'00_REFERENCIAS');o.empty_display_type='IMAGE';o.data=im;o.hide_render=True;o.hide_set(True)
    # Mark only the new objects for safe, repeatable incremental updates.
    for o in set(bpy.data.objects)-before:o['rh_embellecer']=True
    bpy.context.view_layer.update()
    # Join just the new road markings, retaining independent scenery objects.
    from Optimizar import merge
    groups={}
    for o in list(bpy.data.objects):
        if not o.get('rh_embellecer') or o.type!='MESH':continue
        for token in ['_Carril_Amarillo','_Carril_Blanco','_Flecha_Lateral','_Flecha','_Chevron_Suelo']:
            if token in o.name:groups.setdefault((o.name.split(token)[0],token,o.users_collection[0].name),[]).append(o);break
    for (prefix,token,c),group in groups.items():
        merge(group,prefix+token+'_Batch',c)
        for o in col(c).objects:
            if o.name==prefix+token+'_Batch':o['rh_embellecer']=True
    # Check existing/new connections and nearby non-adjacent centreline points.
    cumulative=[0.0]
    for a,b in zip(route,route[1:]):cumulative.append(cumulative[-1]+(b[0]-a[0]).length)
    close=[]
    for i in range(0,len(base)-1,4):
        for j in range(len(base),len(route),4):
            if cumulative[j]-cumulative[i]>35 and (route[i][0]-route[j][0]).length<12:close.append((i,j))
    assert not close,close[:10]
    assert not list(col('08_ANILLOS').objects)
    report={'main_route_length_m':cumulative[-1],'new_sectors':9,'new_buildings':new_buildings,'seams':seams,'new_descent_drops_m':[55,10,60,35],'giant_ring_created':False,'socket_position':[160,-724,25.5],'no_enemies':True,'main_surface_count':43,'old_new_proximity_within_12m':close}
    (ROOT/'10_Informes/embellecimiento_final.json').write_text(json.dumps(report,indent=2),encoding='utf8')
    (ROOT/'10_Informes/recorrido.json').write_text(json.dumps([{'position':list(p),'tangent':list(t),'normal':list(n)} for p,t,s,n in route]),encoding='utf8')
    scene=bpy.context.scene;scene.camera=cams[1];save()
    bpy.ops.object.select_all(action='DESELECT')
    for o in bpy.data.collections['RADICAL_HIGHWAY'].all_objects:
        if o.type in ['MESH','CURVE','FONT','EMPTY'] and not any(c.name in ['00_REFERENCIAS','12_ATMOSFERA'] for c in o.users_collection):o.hide_set(False);o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(ROOT/'08_Exportaciones_Unity/Radical_Highway_Unity.fbx'),use_selection=True,object_types={'MESH','OTHER','EMPTY'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,use_mesh_modifiers=True,add_leaf_bones=False)
    for o in col('14_COLLISIONES').objects:o.hide_set(True)
    bpy.ops.object.select_all(action='DESELECT');save()
    for cam in cams:
        scene.camera=cam;scene.render.filepath=str(ROOT/'07_Renders'/f'{cam.name}.png');bpy.ops.render.render(write_still=True)
    scene.camera=cams[1];save();print('FINAL_REPORT',json.dumps(report),flush=True)
if __name__=='__main__':
    try:build()
    except Exception:
        (ROOT/'10_Informes/error_embellecimiento.log').write_text(traceback.format_exc(),encoding='utf8');raise
