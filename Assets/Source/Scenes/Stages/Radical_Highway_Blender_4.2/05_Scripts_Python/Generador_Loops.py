"""Loop frame and surface implementation is shared with roads to guarantee matching seams."""
from Generador_Carreteras import loop, road
def construir_loop(nombre,posicion,radio,direccion):
    return road(nombre,loop(posicion,radio,direccion),'03_LOOPS')
