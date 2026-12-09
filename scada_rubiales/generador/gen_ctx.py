import sys, json, os
import pandas as pd
from core import fill_py, build_dax
import screens, screens2, screens3, screens4, theme_hal

D = os.environ.get("RUB_DATA", os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "data"))
L = lambda n: pd.read_csv(f"{D}/{n}.csv")
T = {k: L(k) for k in ["Historico_PPM", "Historico_PPM_Agua", "Reboses", "Calidad_Crudo", "Calidad_Agua", "Produccion_Agua",
                        "Produccion_Crudo", "Retrolavados", "Registro_Diario", "Dim_Puntos",
                        "Registro_Diario_Agua", "Dim_Puntos_Agua", "Bodega_Diaria", "Bodega_Diaria_Agua",
                        "tInterfasesTanques", "tInterfasesSkim", "tPerfilCrudo", "Calidad_Crudo"]}
rd_sist = T["Dim_Puntos"].loc[T["Dim_Puntos"]["Producto"].str.startswith("Rompedor"), "Punto"].tolist()

def ctx(d0, d1):
    f = lambda df: df[(df["Fecha"] >= d0) & (df["Fecha"] <= d1)]
    return dict(hp=f(T["Historico_PPM"]), hpa=f(T["Historico_PPM_Agua"]), reb=f(T["Reboses"]), cc=f(T["Calidad_Crudo"]),
                ca=f(T["Calidad_Agua"]), pa=f(T["Produccion_Agua"]), pc=f(T["Produccion_Crudo"]), rt=f(T["Retrolavados"]),
                rd=T["Registro_Diario"][T["Registro_Diario"]["Fecha"] <= d1], dimp=T["Dim_Puntos"], rd_sist=rd_sist,
                rda=T["Registro_Diario_Agua"][T["Registro_Diario_Agua"]["Fecha"] <= d1], dimpa=T["Dim_Puntos_Agua"],
                bod=T["Bodega_Diaria"][T["Bodega_Diaria"]["Fecha"] <= d1], boda=T["Bodega_Diaria_Agua"][T["Bodega_Diaria_Agua"]["Fecha"] <= d1],
                itq=f(T["tInterfasesTanques"]), isk=f(T["tInterfasesSkim"]), pcr=f(T["tPerfilCrudo"]))

