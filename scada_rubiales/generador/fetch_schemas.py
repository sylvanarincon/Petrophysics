import json, os, re, sys, urllib.request
ROOT = sys.argv[1]
RAW = "https://raw.githubusercontent.com/microsoft/json-schemas/main/fabric/item/report/definition/"
todo = ["visualContainer/2.13.0/schema.json", "page/2.1.0/schema.json", "pagesMetadata/1.1.0/schema.json"]
done = set()
while todo:
    rel = todo.pop()
    if rel in done: continue
    done.add(rel)
    data = urllib.request.urlopen(RAW + rel, timeout=30).read()
    p = os.path.join(ROOT, rel); os.makedirs(os.path.dirname(p), exist_ok=True); open(p, "wb").write(data)
    for ref in re.findall(r'"\$ref"\s*:\s*"([^"#]+)', data.decode()):
        nxt = os.path.normpath(os.path.join(os.path.dirname(rel), ref)).replace("\\", "/")
        todo.append(nxt)
print(sorted(done))
