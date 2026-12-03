import random, math
from Utilidades import *
from Materiales_PBR import M
from Generador_Carreteras import ROUTE,ALT_ROUTE
def tower(name,x,y,w,d,h,style,background=False):
    c='06_EDIFICIOS_FONDO' if background else '05_RASCACIELOS'
    cube(name+'_Podio',(x,y,3),(w+4,d+4,6),M['Concreto'],c,.4)
    cube(name+'_Fachada',(x,y,h/2),(w,d,h),M['Cristal'],c,.35)
    cube(name+'_Cornisa',(x,y,h),(w+1,d+1,1.5),M['Acero'],c,.2)
    if style%3==0:
        cube(name+'_Coronacion',(x,y,h+4),(w*.68,d*.68,8),M['Cristal'],c,.3)
        for side in [-1,1]:cube(name+'_Aleta',(x+side*w*.44,y,h/2),(1.1,d+1,h+3),M['Concreto'],c)
    elif style%3==1:
        for level in [h*.3,h*.6,h*.9]:cube(name+'_Banda',(x,y,level),(w+.5,d+.5,.6),M['Acero'],c)
    else:
        for side in [-1,1]:cube(name+'_Neon_Vertical',(x+side*w*.45,y-d/2-.04,h/2),(.17,.12,h),M['Violeta' if style%2 else 'Azul_Impulso'],c)
    beam(name+'_Antena',(x,y,h+1),(x,y,h+random.uniform(7,18)),.18,M['Acero'],c)
    cube(name+'_Aviacion',(x,y,h+12),(.35,.35,.35),M['Rojo_Luz'],c)
    vs=[];fs=[];mi=[]
    spacing=5 if background else 3.5
    for axis,span in [(0,w),(1,d)]:
        columns=max(2,int(span/3));rows=int((h-8)/spacing)
        for side in [-1,1]:
            for row in range(rows):
                for j in range(columns):
                    a=-span/2+(j+.5)*span/columns;ww=span/columns*.64;z=8+row*spacing;hh=spacing*.62
                    if axis==0:points=[(x+a-ww/2,y+side*(d/2+.025),z),(x+a+ww/2,y+side*(d/2+.025),z),(x+a+ww/2,y+side*(d/2+.025),z+hh),(x+a-ww/2,y+side*(d/2+.025),z+hh)]
                    else:points=[(x+side*(w/2+.025),y+a-ww/2,z),(x+side*(w/2+.025),y+a+ww/2,z),(x+side*(w/2+.025),y+a+ww/2,z+hh),(x+side*(w/2+.025),y+a-ww/2,z+hh)]
                    k=len(vs);vs.extend(points);fs.append((k,k+1,k+2,k+3));v=random.random();mi.append(0 if v<.38 else 1 if v<.53 else 2)
    o=mesh(name+'_Ventanas_Modulares',vs,fs,c,M['Ventana_Calida']);o.data.materials.append(M['Ventana_Fria']);o.data.materials.append(M['Ventana_Apagada'])
    for f,i in zip(o.data.polygons,mi):f.material_index=i
    # Structural ribs create visible facade relief instead of a plain cuboid city.
    for side in [-1,1]:
        for i in range(1,int(w/5)):
            xx=x-w/2+i*5;cube(name+'_Montante',(xx,y+side*d/2,h/2),(.15,.18,h),M['Acero'],c)
        for i in range(1,int(d/5)):
            yy=y-d/2+i*5;cube(name+'_Montante',(x+side*w/2,yy,h/2),(.18,.15,h),M['Acero'],c)
    return h
def build():
    clear(['05_RASCACIELOS','06_EDIFICIOS_FONDO']);random.seed(42)
    centers=[];idx=0
    for x in range(-285,286,46):
        for y in range(-235,281,46):
            xx=x+random.uniform(-7,7);yy=y+random.uniform(-7,7);w=random.uniform(17,29);d=random.uniform(17,28)
            # Keep a real horizontal corridor around every road and its supports.
            if min(math.hypot(xx-p.x,yy-p.y) for p,_,_,_ in ROUTE+ALT_ROUTE)<max(w,d)*.71+17:continue
            # Hero camera sightline and foreground stay open.
            if yy<-135 and -70<xx<125:continue
            background=abs(xx)>230 or yy>230
            h=random.uniform(65,145) if background else random.uniform(42,116)
            if yy<-130:h=min(h,75)
            tower(f'Torre_{idx:03d}',xx,yy,w,d,h,idx,background);centers.append((xx,yy,w,d,h));idx+=1
    # Background skyline extends the scale without obstructing the course.
    for i in range(30):
        x=-510+i*34;y=370+random.uniform(-18,18);tower(f'Horizonte_{i:02d}',x,y,random.uniform(18,27),22,random.uniform(80,180),i,True)
    expanded=0
    for x in range(-630,652,70):
        for y in range(-700,632,70):
            if -310<x<310 and -245<y<310:continue
            xx=x+random.uniform(-9,9);yy=y+random.uniform(-9,9);w=random.uniform(22,38);d=random.uniform(22,35)
            if min(math.hypot(xx-p.x,yy-p.y) for p,_,_,_ in ROUTE+ALT_ROUTE)<max(w,d)*.71+21:continue
            h=random.uniform(50,145);tower(f'Expansion_Torre_{expanded:03d}',xx,yy,w,d,h,expanded,True);expanded+=1
    for i,(x,y,w,d,h) in enumerate(centers):
        if i%13:continue
        cube('Publicidad_Pantalla',(x,y-d/2-.3,h*.7),(w*.9,.5,8),M['Pantalla_Azul'],'07_SENALES',.15)
        text('Publicidad_Rotulo',['SONIC TEAM','RADICAL','NIGHT RUN','CITY EXPRESS'][i%4],(x,y-d/2-.61,h*.7-1.5),1.8,M['Blanco_Flechas'],'07_SENALES')
    return len(centers)+30+expanded
