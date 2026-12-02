"""Valida visual.json / page.json de un .pbix (PBIR) contra los esquemas oficiales (copia local)."""
import json, os, sys, zipfile
from jsonschema import Draft7Validator
from referencing import Registry, Resource
ROOT = sys.argv[1]
BASE = "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/"
def load(uri):
    rel = uri.replace(BASE, "")
    return Resource.from_contents(json.load(open(os.path.join(ROOT, rel))), default_specification=__import__("referencing.jsonschema").jsonschema.DRAFT7)
reg = Registry(retrieve=load)
def validator(kind, ver):
    s = json.load(open(os.path.join(ROOT, kind, ver, "schema.json")))
    return Draft7Validator(s, registry=reg, _resolver=None) if False else Draft7Validator(s, registry=reg)
V = {"visual": validator("visualContainer", "2.13.0"), "page": validator("page", "2.1.0"), "pages": validator("pagesMetadata", "1.1.0")}
z = zipfile.ZipFile(sys.argv[2]); only = sys.argv[3] if len(sys.argv) > 3 else ""
bad = 0; n = 0
for name in z.namelist():
    if only and only not in name: continue
    kind = "visual" if name.endswith("visual.json") else "page" if name.endswith("page.json") else "pages" if name.endswith("pages.json") else None
    if not kind: continue
    j = json.loads(z.read(name).decode("utf-8-sig")); n += 1
    if kind == "visual": j["$schema"] = BASE + "visualContainer/2.13.0/schema.json"
    errs = list(V[kind].iter_errors(j))
    if errs:
        bad += 1
        print("✗", name, "|", "; ".join(f"{'/'.join(map(str,e.absolute_path))}: {e.message[:140]}" for e in errs[:3]))
print(f"{n} archivos validados, {bad} con errores")
