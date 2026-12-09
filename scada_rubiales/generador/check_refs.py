import sys, json, zipfile, pandas as pd, collections
z = zipfile.ZipFile(sys.argv[1]); D = sys.argv[2]
sc = pd.read_csv(f"{D}/_schema.csv"); me = pd.read_csv(f"{D}/_measures.csv")
cols = set(zip(sc.iloc[:, 0], sc.iloc[:, 1])); meas = set(zip(me.TableName, me.Name))
try:
    cc = pd.read_csv(f"{D}/_calccols.csv"); cols |= set(zip(cc.iloc[:, 0], cc.iloc[:, 1]))
except Exception: pass
bad = collections.Counter()
def walk(o, page):
    if isinstance(o, dict):
        for k in ("Measure", "Column"):
            if k in o and isinstance(o[k], dict) and "Property" in o[k]:
                e = o[k]["Expression"].get("SourceRef", {}).get("Entity")
                if e and (e, o[k]["Property"]) not in (meas if k == "Measure" else cols):
                    bad[(page, k, e, o[k]["Property"])] += 1
        for v in o.values(): walk(v, page)
    elif isinstance(o, list):
        for v in o: walk(v, page)
for n in z.namelist():
    if n.endswith("visual.json") and any(p in n for p in sys.argv[3:] or [""]):
        walk(json.loads(z.read(n)), n.split("/")[3])
for k, v in sorted(bad.items()): print(v, k)
print("refs malas:", len(bad))
