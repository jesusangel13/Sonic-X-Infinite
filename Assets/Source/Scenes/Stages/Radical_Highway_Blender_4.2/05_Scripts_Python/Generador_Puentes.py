import math
from Utilidades import *
from Materiales_PBR import M
def bridge(name,x0,x1,y,z):
    c='04_PUENTES';towers=[x0+(x1-x0)*.2,x0+(x1-x0)*.8];height=58
    for k,x in enumerate(towers):
        for side in [-1,1]:
            yy=y+side*9
            cube(name+f'_Torre_{k}_{side}',(x,yy,(z+height)/2),(3.2,3.2,z+height),M['Rojo_Acero'],c,.15)
            cube(name+'_Fundacion',(x,yy,2),(6,6,4),M['Concreto'],c,.2)
            light(name+'_Baliza',(x,yy,z+height+.5),(1,.02,.005),120,size=.6)
            cube(name+'_Luz_Torre',(x,yy,z+height+.6),(.65,.65,.45),M['Rojo_Luz'],c)
        for zz in [z+10,z+28,z+46,z+55]:
            beam(name+'_Travesano',(x,y-9,zz),(x,y+9,zz),1.3,M['Rojo_Acero'],c)
        for zz in [z+10,z+28]:
            beam(name+'_Diagonal',(x,y-9,zz),(x,y+9,zz+18),.65,M['Acero'],c)
            beam(name+'_Diagonal',(x,y+9,zz),(x,y-9,zz+18),.65,M['Acero'],c)
        for zz in [z+10,z+28,z+46]:
            for yy in [y-8,y+8]:
                for dx in [-.55,.55]:
                    torus(name+'_Remache',(x+1.67,yy+dx,zz),.12,.045,(1,0,0),M['Acero'],c)
    for side in [-1,1]:
        points=[]
        for a,b in zip([x0]+towers,towers+[x1]):
            for i in range(33):
                u=i/32;x=a+(b-a)*u
                if a==x0:h=10+(height-10)*u*u
                elif b==x1:h=10+(height-10)*(1-u)**2
                else:h=18+(height-18)*(2*u-1)**2
                points.append((x,y+side*9,z+h))
                if i%3==0:beam(name+'_Tirante',(x,y+side*9,z),(x,y+side*9,z+h),.12,M['Rojo_Acero'],c)
        tube(name+'_Cable_Principal',points,.3,M['Rojo_Acero'],c)
        beam(name+'_Viga_Longitudinal',(x0,y+side*7,z-2),(x1,y+side*7,z-2),.85,M['Rojo_Acero'],c)
    for x in range(int(x0),int(x1),10):beam(name+'_Viga_Tablero',(x,y-9,z-1),(x,y+9,z-1),.5,M['Acero'],c)
def build():
    clear(['04_PUENTES'])
    bridge('Puente_Gateway',-200,0,-100,45)
    # Second bridge follows the smooth descending road exactly.
    from Generador_Carreteras import SECTORS
    path=next(p for name,p in SECTORS if name=='S09_Puente_Skyline')
    c='04_PUENTES'
    for idx in [18,72]:
        p,t,s,n=path[idx]
        for side in [-1,1]:
            q=p+s*side*9;beam('Skyline_Torre',(q.x,q.y,0),q+Vector((0,0,51)),2.5,M['Rojo_Acero'],c)
            cube('Skyline_Baliza',q+Vector((0,0,52)),(.7,.7,.5),M['Rojo_Luz'],c)
        for h in [12,30,48]:
            beam('Skyline_Portal',p-s*9+Vector((0,0,h)),p+s*9+Vector((0,0,h)),1.1,M['Rojo_Acero'],c)
        for h in [12,30]:
            beam('Skyline_Cruz',p-s*9+Vector((0,0,h)),p+s*9+Vector((0,0,h+18)),.55,M['Acero'],c)
            beam('Skyline_Cruz',p+s*9+Vector((0,0,h)),p-s*9+Vector((0,0,h+18)),.55,M['Acero'],c)
    for side in [-1,1]:
        points=[]
        for i,(p,t,s,n) in enumerate(path):
            if i<18:h=8+43*(i/18)**2
            elif i>72:h=8+43*((90-i)/18)**2
            else:h=15+36*((i-45)/27)**2
            q=p+s*side*9;top=q+Vector((0,0,h));points.append(top)
            if i%4==0:beam('Skyline_Suspensor',q,top,.13,M['Rojo_Acero'],c)
        tube('Skyline_Cable',points,.27,M['Rojo_Acero'],c)
