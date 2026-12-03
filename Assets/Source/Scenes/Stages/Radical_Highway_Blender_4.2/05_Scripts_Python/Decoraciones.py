import math
from Utilidades import *
from Materiales_PBR import M
from Generador_Carreteras import ROUTE
def build():
    clear(['09_OBSTACULOS'])
    for idx in [35,530,1000]:
        p,t,s,n=ROUTE[min(idx,len(ROUTE)-1)]
        if n.z<.8:continue
        p=p+s*3.6+n*1.1
        ob=cube('Barrera_Obra',p,(1.7,.8,2.2),M['Negro'],'09_OBSTACULOS',.1);ob.rotation_euler.z=math.atan2(t.y,t.x)
        for j in [-.7,0,.7]:
            q=p+t*j;stripe=cube('Barrera_Franja',q+s*.42,(.22,.05,2.1),M['Amarillo'],'09_OBSTACULOS');stripe.rotation_euler=ob.rotation_euler
        ob['gameplay']='obstacle';ob['clear_lane_m']=6
    for idx,label in [(12,'RADICAL HIGHWAY'),(480,'LOOP DISTRICT'),(860,'SKYLINE BRIDGE'),(len(ROUTE)-8,'FINISH')]:
        p,t,s,n=ROUTE[idx]
        if n.z<.9:continue
        for side in [-1,1]:beam('Portal_Senal',p+s*side*7,p+s*side*7+n*9,.25,M['Acero'],'07_SENALES')
        beam('Portal_Travesano',p-s*7+n*9,p+s*7+n*9,.3,M['Acero'],'07_SENALES')
        panel=cube('Senal_Autopista',p+n*8,(10,.3,2.5),M['Pantalla_Azul'],'07_SENALES');panel.rotation_euler.z=math.atan2(t.y,t.x)+math.pi/2
        rot=(math.pi/2,0,math.atan2(t.y,t.x)-math.pi/2)
        text('Senal_Texto',label,p+n*7.6-t*.2,.65,M['Blanco_Flechas'],'07_SENALES',rot)
    # Recognizable original blimp modeled with mesh, gondola and fins.
    bpy.ops.mesh.primitive_uv_sphere_add(segments=40,ring_count=20,location=(-40,35,154))
    o=bpy.context.object;o.name='Dirigible_Radical';o.scale=(20,7,7);o.data.materials.append(M['Rojo_Acero'])
    for c in list(o.users_collection):c.objects.unlink(o)
    col('10_DECORACIONES').objects.link(o)
    for f in o.data.polygons:f.use_smooth=True
    cube('Dirigible_Gondola',(-40,35,146),(7,3,2),M['Acero'],'10_DECORACIONES',.3)
    cube('Dirigible_Aleta',(-57,35,156),(6,.3,8),M['Amarillo'],'10_DECORACIONES')
    text('Dirigible_Logo','NIGHT EXPRESS',(-40,27.8,153),2.2,M['Blanco_Flechas'],'10_DECORACIONES')
    # Optional jump lane leaves and rejoins the continuous Atlas bypass.
    from Generador_Carreteras import ALT_ROUTE,frame,road
    base=ALT_ROUTE[35:91];positions=[]
    for i,(p,t,s,n) in enumerate(base):
        u=i/(len(base)-1);positions.append(p-s*(12*math.sin(math.pi*u)**2)+n*(4*math.sin(math.pi*u)**2))
    path=[]
    for i,p in enumerate(positions):
        tangent=positions[min(i+1,len(positions)-1)]-positions[max(0,i-1)]
        if i in [0,len(positions)-1]:tangent=base[i][1]
        path.append(frame(p,tangent))
    launch=road('ALT02_Rampa_Salto',path[:27],'02_RUTAS_ALTERNATIVAS',4,False)
    landing=road('ALT02_Plataforma_Recepcion',path[32:],'02_RUTAS_ALTERNATIVAS',4,False)
    for o in [launch,landing]:
        o['gameplay']='optional_jump_lane';co=obj('COL_'+o.name,o.data,'14_COLLISIONES');co.hide_render=True;co.hide_set(True)
    for name,f in [('JUMP_LAUNCH',path[26]),('JUMP_LANDING',path[32])]:
        o=obj(name,None,'02_RUTAS_ALTERNATIVAS');o.location=f[0];o.empty_display_type='ARROWS';o.empty_display_size=2
