import sys, os, re
import UnityPy

TARGETS = [t.lower() for t in sys.argv[1].split(',')] if len(sys.argv) > 1 else ['rocketbase']
ROOTS = sys.argv[2:] if len(sys.argv) > 2 else [r'd:\game\steam\steamapps\common\Subnautica\Subnautica_Data\resources.assets']

def scan(path):
    hits = []
    try:
        env = UnityPy.load(path)
    except Exception as e:
        print(f'[ERR] {path}: {e}')
        return hits
    for obj in env.objects:
        if obj.type.name != 'GameObject':
            continue
        try:
            tt = obj.read_typetree()
        except Exception:
            continue
        name = tt.get('m_Name', '')
        low = name.lower()
        if any(t in low for t in TARGETS):
            hits.append((obj.path_id, name, path))
    return hits

allhits = []
for root in ROOTS:
    if os.path.isdir(root):
        for dp, _, fs in os.walk(root):
            for f in fs:
                if f.lower().endswith(('.assets', '.bundle', '.unity3d', '')) and not f.endswith('.resS'):
                    p = os.path.join(dp, f)
                    h = scan(p)
                    allhits += h
                    for pid, name, pp in h:
                        print(f'{name}\t{pid}\t{pp}')
    else:
        h = scan(root)
        allhits += h
        for pid, name, pp in h:
            print(f'{name}\t{pid}\t{pp}')

print(f'--- total {len(allhits)} ---')
