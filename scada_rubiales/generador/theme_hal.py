"""Paleta corporativa Halliburton (fondo claro, estilo HYSYS) aplicada a las plantillas SVG.
Rojo Halliburton #CC0000 (rgb 204,0,0), negro #231F20, grises #6D6E71 / #A7A9AC / #D1D3D4."""
import re

MAP = {
    # fondos y paneles
    "rgb(20,25,32)": "rgb(246,246,246)", "rgb(26,31,40)": "rgb(255,255,255)", "rgb(28,34,43)": "rgb(255,255,255)",
    "rgb(52,62,76)": "rgb(209,211,212)", "rgb(36,44,56)": "rgb(236,237,238)", "rgb(26,32,41)": "rgb(255,255,255)",
    "rgb(24,30,38)": "rgb(250,250,250)", "rgb(40,48,60)": "rgb(230,231,232)", "rgb(40,44,52)": "rgb(236,237,238)",
    "rgb(18,24,40)": "rgb(230,231,232)",
    # texto
    "rgb(222,228,236)": "rgb(35,31,32)", "rgb(138,150,166)": "rgb(109,110,113)",
    # equipos (gris con contorno oscuro, como HYSYS)
    "rgb(120,134,152)": "rgb(88,89,91)", "rgb(150,160,172)": "rgb(167,169,172)", "rgb(110,120,140)": "rgb(120,122,125)",
    "rgb(120,124,132)": "rgb(120,122,125)",
    # agua aceitosa
    "rgb(150,165,180)": "rgb(140,150,160)",
    # estados
    "rgb(242,182,46)": "rgb(242,169,0)", "rgb(230,60,56)": "rgb(204,0,0)", "rgb(96,106,120)": "rgb(167,169,172)",
    "rgb(98,206,140)": "rgb(30,120,60)", "rgb(250,200,80)": "rgb(176,120,0)", "rgb(255,110,100)": "rgb(204,0,0)",
    "rgb(46,164,94)": "rgb(46,133,64)",
    # acento corporativo
    "rgb(164,38,44)": "rgb(204,0,0)",
}


def apply(tpl):
    out = re.sub(r"rgb\(\d+,\d+,\d+\)", lambda m: MAP.get(m.group(0), m.group(0)), tpl)
    # el trazo de flujo blanco se ve mejor un poco más marcado sobre fondo claro
    out = out.replace("stroke-opacity:.45;stroke-width:2", "stroke-opacity:.8;stroke-width:2")
    return out
