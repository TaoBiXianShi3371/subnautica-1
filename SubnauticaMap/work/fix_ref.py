import re, pathlib

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/SubnauticaMap/src/SubnauticaMap")
files = list(root.rglob("*.cs"))

# ((T)(ref v)) -> v
pat_ref = re.compile(r"\(\((\w+)\)\(ref (\w+)\)\)")

changed = {}
for p in files:
    s = p.read_text(encoding="utf-8")
    orig = s
    s = pat_ref.sub(r"\2", s)
    if s != orig:
        p.write_text(s, encoding="utf-8")
        changed[str(p.relative_to(root))] = orig.count("((\u002a") and 0 or len(pat_ref.findall(orig))

print("files changed:", len(changed))
for k, v in changed.items():
    print(f"  {v:3d}  {k}")
