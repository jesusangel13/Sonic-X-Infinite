import math, json
from mathutils import Vector
from Utilidades import *
from Materiales_PBR import M
ROUTE=[];SECTORS=[];ALT_ROUTE=[]
def frame(p,t,s=None):
    t=Vector(t).normalized();s=Vector(s).normalized() if s else Vector((-t.y,t.x,0)).normalized()
    s=(s-t*s.dot(t)).normalized()
    return (Vector(p),t,s,t.cross(s).normalized())
def line(a,b,n=60):
    a,b=Vector(a),Vector(b);out=[]
    for i in range(n+1):
        u=i/n;v=u*u*(3-2*u);p=a.lerp(b,u);p.z=a.z+(b.z-a.z)*v
        t=b-a;t.z=(b.z-a.z)*6*u*(1-u);out.append(frame(p,t))
    return out
def arc(cx,cy,r,a,b,z,n=90,bank=0):
    out=[];sgn=1 if b>a else -1
    for i in range(n+1):
        u=i/n;q=a+(b-a)*u;t=Vector((-math.sin(q)*sgn,math.cos(q)*sgn,0));s=Vector((-t.y,t.x,0));angle=bank*math.sin(math.pi*u)**2
        s=s*math.cos(angle)+Vector((0,0,math.sin(angle)))
        out.append(frame((cx+r*math.cos(q),cy+r*math.sin(q),z),t,s))
    return out
def loop(p,r,heading,advance=22,n=240):
    p=Vector(p);h=Vector(heading);s=Vector((-h.y,h.x,0));out=[]
    # Lateral drift keeps the entrance and exit separate, with zero lateral slope at seams.
    for i in range(n+1):
        u=i/n;a=u*math.tau;drift=advance*u*u*(3-2*u)
        t=h*(r*math.cos(a))+s*(advance*6*u*(1-u)/math.tau)+Vector((0,0,r*math.sin(a)))
        out.append(frame(p+h*r*math.sin(a)+s*drift+Vector((0,0,r*(1-math.cos(a)))),t,s))
    return out
def expressway(a,b,wave=35,height=12,n=240):
    a,b=Vector(a),Vector(b);h=Vector((b.x-a.x,b.y-a.y,0)).normalized();s=Vector((-h.y,h.x,0));out=[]
    for i in range(n+1):
        u=i/n;f=math.sin(math.tau*u)**2;g=math.sin(math.pi*u)**2
        p=a.lerp(b,u)+s*wave*f;p.z=a.z+(b.z-a.z)*(u*u*(3-2*u))+height*g
        t=b-a+s*(wave*math.tau*math.sin(2*math.tau*u));t.z=(b.z-a.z)*6*u*(1-u)+height*math.pi*math.sin(math.tau*u)
        out.append(frame(p,t))
    return out
def strip(name,path,width,offset,height,thickness,mat,c):
    vs=[];uv=[];fs=[];length=0
    for i,(p,t,s,n) in enumerate(path):
        if i:length+=(p-path[i-1][0]).length
        for x,z in [(-width/2,height),(width/2,height),(-width/2,height-thickness),(width/2,height-thickness)]:
            vs.append(p+s*(offset+x)+n*z);uv.append(((x/width+.5),length/10))
    for i in range(len(path)-1):
        a=i*4;b=a+4
        fs.extend([(a,a+1,b+1,b),(a+2,b+2,b+3,a+3),(a,b,a+2+4,a+2),(a+1,a+3,b+3,b+1)])
    fs.extend([(0,2,3,1),((len(path)-1)*4,(len(path)-1)*4+1,(len(path)-1)*4+3,(len(path)-1)*4+2)])
    return mesh(name,vs,fs,c,mat,uv)
def road(name,path,c,width=12,details=True):
    o=strip(name+'_Asfalto',path,width,0,0,.65,M['Asfalto'],c)
    o['width_m']=width;o['collision_role']='drive_surface';o['LOD']='LOD0'
    for offset in [-width/2,width/2]:
        strip(name+'_Borde',path,.55,offset,.1,1.1,M['Rojo_Acero'],c)
        strip(name+'_Baranda',path,.28,offset,1.4,.65,M['Rojo_Acero'],c)
        strip(name+'_Linea_Blanca',path,.14,offset*.91,.026,.015,M['Blanco_Flechas'],c)
    distance=0;last=-100;lamp=-100;ring=-100;support=-100;arrow=-100
    for i,f in enumerate(path):
        p,t,s,n=f
        if i:distance+=(p-path[i-1][0]).length
        if distance-last>6:
            # Small road strips share the same moving frame as the drivable surface.
            j=min(i+2,len(path)-1)
            if j>i:
                strip(name+'_Carril_Amarillo',path[i:j+1],.13,0,.025,.012,M['Amarillo'],c)
                for off in [-3,3]:strip(name+'_Carril_Blanco',path[i:j+1],.1,off,.025,.012,M['Blanco_Flechas'],c)
            last=distance
        if distance-arrow>7:
            for side in [-1,1]:
                center=p+s*(side*width/2)+n*1.39
                # White physical chevrons on the top of each red guardrail.
                coords=[(-1.1,-.16),(.1,-.16),(.9,0),(.1,.16),(-1.1,.16),(-.3,0)]
                mesh(name+'_Flecha', [center+t*x+s*y for x,y in coords],[(0,1,2,3,4,5)],'07_SENALES',M['Blanco_Flechas'])
                center=p+s*(side*(width/2-.15))+n*1.05
                coords=[(-1,-.24),(-.3,-.24),(.65,0),(-.3,.24),(-1,.24),(-.05,0)]
                mesh(name+'_Flecha_Lateral',[center+t*x+n*y for x,y in coords],[(0,1,2,3,4,5)],'07_SENALES',M['Blanco_Flechas'])
            arrow=distance
        if n.z>.87 and distance-support>28:
            for side in [-1,1]:
                q=p+s*(side*(width/2-.4));beam(name+'_Pilar',(q.x,q.y,0),q-n*.8,.8,M['Rojo_Acero'],'10_DECORACIONES')
                cube(name+'_Base_Pilar',(q.x,q.y,.7),(2.6,2.6,1.4),M['Concreto'],'10_DECORACIONES')
            support=distance
        if details and n.z>.92 and distance-lamp>26:
            side=1 if int(distance/26)%2 else -1;q=p+s*(side*(width/2-.7))
            beam(name+'_Farola_Poste',q,q+n*6,.16,M['Acero'],'10_DECORACIONES');end=q+n*6-s*side*2
            beam(name+'_Farola_Brazo',q+n*6,end,.15,M['Acero'],'10_DECORACIONES')
            cube(name+'_Farola_LED',end,(1.1,.5,.12),M['Luz_Farola'],'10_DECORACIONES');light(name+'_Luz_Farola',end-n*.3,(.36,.64,1),350,size=1.3);lamp=distance
    return o
def build():
    clear(['01_CARRETERA_PRINCIPAL','02_RUTAS_ALTERNATIVAS','03_LOOPS','07_SENALES','08_ANILLOS','10_DECORACIONES','14_COLLISIONES'])
    ROUTE.clear();SECTORS.clear();ALT_ROUTE.clear()
    for o in list(col('11_LUCES').objects):
        if o.name.startswith(('S0','S1','S2','S3','ALT01')):bpy.data.objects.remove(o,do_unlink=True)
    parts=[('S01_Puente_Entrada',line((-200,-100,45),(0,-100,45))),('S02_Loop_Atlas',loop((0,-100,45),28,(1,0,0))),('S03_Recta',line((0,-78,45),(80,-78,45),40)),('S04_Curva_Peraltada',arc(80,-18,60,-math.pi/2,0,45,bank=.23)),('S05_Ascenso',line((140,-18,45),(140,65,70))),('S06_Loop_Orion',loop((140,65,70),35,(0,1,0))),('S07_Recta_Alta',line((118,65,70),(118,102,70),25)),('S08_Curva_Norte',arc(58,102,60,0,math.pi/2,70,bank=.18)),('S09_Puente_Skyline',line((58,162,70),(-100,162,50),90)),('S10_Curva_Oeste',arc(-100,102,60,math.pi/2,math.pi,50,bank=.26)),('S11_Descenso',line((-160,102,50),(-160,20,38))),('S12_Loop_Nova',loop((-160,20,38),22,(0,-1,0))),('S12b_Salida_Nova',line((-138,20,38),(-138,-2,38),15)),('S13_Curva_Sur',arc(-78,-2,60,math.pi,math.pi*1.5,38,bank=.16)),('S14_Meta',line((-78,-62,38),(-40,-62,38),20))]
    parts.extend([
        ('S15_Paso_Inferior',line((-40,-62,38),(60,-62,22),50)),
        ('S16_Distrito_Este',line((60,-62,22),(320,-62,22),130)),
        ('S17_Curva_Marina',arc(320,-182,120,math.pi/2,0,22,120,bank=.3)),
        ('S18_Rampa_Puerto',line((440,-182,22),(440,-500,55),160)),
        ('S19_Curva_Darsena',arc(320,-500,120,0,-math.pi/2,55,120,bank=-.28)),
        ('S20_Expreso_Sur',expressway((320,-620,55),(-400,-620,55),45,15,300)),
        ('S21_Curva_Occidental',arc(-400,-500,120,-math.pi/2,-math.pi,55,120,bank=-.25)),
        ('S22_Ascenso_Industrial',expressway((-520,-500,55),(-520,350,95),28,12,340)),
        ('S23_Curva_Mirador',arc(-400,350,120,math.pi,math.pi/2,95,120,bank=-.25)),
        ('S24_Expreso_Norte',expressway((-400,470,95),(450,470,95),48,24,340)),
        ('S25_Curva_Corporativa',arc(450,350,120,math.pi/2,0,95,120,bank=.26)),
        ('S26_Descenso_Vertigo',line((570,350,95),(570,0,120),180)),
        ('S27_Curva_Alta',arc(450,0,120,0,-math.pi/2,120,120,bank=-.25)),
        ('S28_Recta_Terrazas',line((450,-120,120),(300,-120,120),75)),
        ('S29_Curva_Terminal',arc(300,-240,120,math.pi/2,math.pi,120,120,bank=.3)),
        ('S30_Meta_Puerto',line((180,-240,120),(180,-400,90),80))])
    for name,path in parts:
        c='03_LOOPS' if 'Loop' in name else '01_CARRETERA_PRINCIPAL';road(name,path,c)
        SECTORS.append((name,path));ROUTE.extend(path if not ROUTE else path[1:])
        if 'Loop' in name:
            for side in [-1,1]:strip(name+'_Costilla_Exterior',path,1,side*7,-.8,2.5,M['Rojo_Acero'],'03_LOOPS')
            for i in range(0,len(path),20):
                p,t,s,n=path[i];beam(name+'_Travesano',p-s*7-n*2,p+s*7-n*2,.48,M['Acero'],'03_LOOPS')
                for side in [-1,1]:torus(name+'_Baliza',p+s*side*7+n*1.2,.16,.08,n,M['Rojo_Luz'],'03_LOOPS')
    # Smooth bypass around Atlas, with exact endpoints and aligned horizontal tangents.
    alt=[]
    for i in range(121):
        u=i/120;x=-50+120*u;y=-100+22*u*u*(3-2*u)-55*math.sin(math.pi*u)**2;z=45+12*math.sin(math.pi*u)**2
        alt.append(frame((x,y,z),(120,22*6*u*(1-u)-55*math.pi*math.sin(math.tau*u),12*math.pi*math.sin(math.tau*u))))
    road('ALT01_Bypass_Atlas',alt,'02_RUTAS_ALTERNATIVAS',8)
    ALT_ROUTE.extend(alt)
    # Road-only collision proxies share the exact surface topology; invisible in renders.
    for o in list(col('01_CARRETERA_PRINCIPAL').objects)+list(col('03_LOOPS').objects)+list(col('02_RUTAS_ALTERNATIVAS').objects):
        if o.name.endswith('_Asfalto'):
            co=obj('COL_'+o.name,o.data,'14_COLLISIONES');co.hide_render=True;co.hide_set(True);co['unity_collider']='MeshCollider non-convex static'
    for name,p in [('START',ROUTE[0][0]),('FINISH',ROUTE[-1][0])]:
        o=obj(name,None,'01_CARRETERA_PRINCIPAL');o.location=p;o.empty_display_type='ARROWS';o.empty_display_size=3
    (ROOT/'10_Informes/recorrido.json').write_text(json.dumps([{'position':list(p),'tangent':list(t),'normal':list(n)} for p,t,s,n in ROUTE]),encoding='utf8')
    return ROUTE
