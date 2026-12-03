import math
from Utilidades import *
from Materiales_PBR import M
from Generador_Carreteras import SECTORS,strip
def build():
    paths=dict(SECTORS);c='10_DECORACIONES';bc='04_PUENTES'
    # Large industrial bridge follows the exact undulating southern road.
    path=paths['S20_Expreso_Sur']
    for idx in [70,230]:
        p,t,s,n=path[idx]
        for side in [-1,1]:
            q=p+s*side*9;beam('Puente_Puerto_Torre',(q.x,q.y,0),q+Vector((0,0,65)),2.7,M['Rojo_Acero'],bc)
            cube('Puente_Puerto_Base',(q.x,q.y,2),(6,6,4),M['Concreto'],bc,.2)
            cube('Puente_Puerto_Baliza',q+Vector((0,0,66)),(.7,.7,.5),M['Rojo_Luz'],bc)
        for h in [12,35,60]:beam('Puente_Puerto_Portal',p-s*9+Vector((0,0,h)),p+s*9+Vector((0,0,h)),1.25,M['Rojo_Acero'],bc)
        for h in [12,35]:
            for side in [-1,1]:beam('Puente_Puerto_Diagonal',p+s*side*9+Vector((0,0,h)),p-s*side*9+Vector((0,0,h+23)),.6,M['Acero'],bc)
    for side in [-1,1]:
        points=[]
        for i,(p,t,s,n) in enumerate(path):
            if i<70:h=9+56*(i/70)**2
            elif i>230:h=9+56*((300-i)/70)**2
            else:h=18+47*((i-150)/80)**2
            q=p+s*side*9;top=q+Vector((0,0,h));points.append(top)
            if i%8==0:beam('Puente_Puerto_Suspensor',q,top,.16,M['Rojo_Acero'],bc)
        tube('Puente_Puerto_Cable',points,.32,M['Rojo_Acero'],bc)
    # Covered road gallery: roof, open-sided concrete piers, strip lighting.
    path=paths['S16_Distrito_Este'][38:96]
    strip('Galeria_Este_Techo',path,15,0,8,1,M['Concreto'],c)
    for side in [-1,1]:strip('Galeria_Este_Viga',path,.7,side*7,8,1.8,M['Rojo_Acero'],c)
    for i in range(0,len(path),7):
        p,t,s,n=path[i]
        for side in [-1,1]:beam('Galeria_Este_Pilar',p+s*side*7,p+s*side*7+n*8,.8,M['Concreto'],c)
        beam('Galeria_Este_Portal',p-s*7+n*7.7,p+s*7+n*7.7,.6,M['Acero'],c)
        lamp=cube('Galeria_Este_LED',p+n*7.3,(3,.25,.1),M['Luz_Farola'],c);light('Galeria_Luz',p+n*7,(.4,.7,1),500,size=2)
    # Large asphalt chevrons from the remake reference, separate from side markings.
    for name,path in SECTORS:
        if int(name[1:3])<15:continue
        distance=0;last=-30
        for i,(p,t,s,n) in enumerate(path):
            if i:distance+=(p-path[i-1][0]).length
            if distance-last<28:continue
            vs=[p+t*x+s*y+n*.035 for x,y in [(-2,-2.4),(-1,-2.4),(1.3,0),(-1,2.4),(-2,2.4),(.3,0)]]
            mesh(name+'_Chevron_Suelo',vs,[(0,1,2,3,4,5)],'07_SENALES',M['Blanco_Flechas']);last=distance
        # Parallel maintenance rails and framed road gantries.
        if name in ['S18_Rampa_Puerto','S22_Ascenso_Industrial','S24_Expreso_Norte']:
            for side in [-1,1]:tube(name+'_Riel_Servicio',[p+s*side*7+n*1 for p,t,s,n in path],.11,M['Acero'],c)
        if name in ['S18_Rampa_Puerto','S22_Ascenso_Industrial','S26_Descenso_Vertigo']:
            for i in range(20,len(path)-20,35):
                p,t,s,n=path[i]
                for side in [-1,1]:beam(name+'_Pilar_Portico',p+s*side*8,p+s*side*8+n*11,.6,M['Rojo_Acero'],c)
                beam(name+'_Portico',p-s*8+n*11,p+s*8+n*11,.7,M['Rojo_Acero'],c)
                for side in [-1,1]:beam(name+'_Riostra',p+s*side*8+n*8,p+s*side*5+n*11,.35,M['Acero'],c)
    # Maintenance bays are attached to the main road by a steel access deck.
    for name,idx in [('S18_Rampa_Puerto',70),('S22_Ascenso_Industrial',180),('S24_Expreso_Norte',210)]:
        p,t,s,n=paths[name][idx];q=p+s*12
        deck=cube('Bahia_Mantenimiento',q,(14,13,1),M['Rojo_Acero'],c,.15);deck.rotation_euler.z=math.atan2(t.y,t.x);deck.location.z-=.6
        hut=cube('Caseta_Mantenimiento',q+n*2,(5,4,4),M['Concreto'],c,.12);hut.rotation_euler.z=deck.rotation_euler.z
        cube('Caseta_Ventana',q-t*2.6+n*2.2,(.12,2.5,1.4),M['Ventana_Fria'],c)
        beam('Bahia_Soporte',(q.x,q.y,0),q,1.3,M['Acero'],c)
        for j in [-4,0,4]:
            vent=cube('Ventilacion_Industrial',q+t*j+s*3+n*.8,(2,2,1.6),M['Acero'],c,.1)
            for k in [-.5,0,.5]:cube('Ventilacion_Rejilla',q+t*(j+k)+s*3+n*1.65,(.12,1.7,.08),M['Negro'],c)
    # Harbour crane setpieces beside the road, with real steel bracing.
    for x,y in [(80,-665),(-160,-665)]:
        for dx in [-4,4]:
            beam('Grua_Puerto_Pata',(x+dx,y,0),(x+dx,y,92),1.2,M['Amarillo'],c)
        for z in range(10,90,12):
            beam('Grua_Puerto_Cruz',(x-4,y,z),(x+4,y,z+12),.45,M['Acero'],c)
            beam('Grua_Puerto_Cruz',(x+4,y,z),(x-4,y,z+12),.45,M['Acero'],c)
        beam('Grua_Puerto_Brazo',(x-30,y,92),(x+35,y,92),1.5,M['Amarillo'],c)
        beam('Grua_Puerto_Cable',(x+25,y,92),(x+25,y,60),.1,M['Acero'],c)
        cube('Grua_Puerto_Cabina',(x,y-2,90),(5,5,4),M['Cristal'],c,.2)
