import sys
import UnityPy

path = sys.argv[1]
names = sys.argv[2].split(',')

env = UnityPy.load(path)
objs = {o.path_id: o for o in env.objects}

def rd(o):
    try:
        return o.read()
    except Exception:
        return None

# build transform -> gameobject name map
trs, gos = {}, {}
for o in env.objects:
    if o.type.name == 'GameObject':
        d = rd(o)
        if d is not None:
            gos[o.path_id] = d
    elif o.type.name in ('Transform', 'RectTransform'):
        d = rd(o)
        if d is not None:
            trs[o.path_id] = d

def go_of(t):
    g = getattr(t, 'm_GameObject', None)
    return gos.get(g.path_id) if g else None

def path_of(t):
    parts = []
    cur = t
    for _ in range(12):
        go = go_of(cur)
        if go is None:
            break
        parts.append(getattr(go, 'm_Name', '?'))
        f = getattr(cur, 'm_Father', None)
        if not f:
            break
        cur = trs.get(f.path_id)
        if cur is None:
            break
    return '/'.join(reversed(parts))

net = {}
for pid, t in trs.items():
    go = go_of(t)
    if go is None:
        continue
    nm = getattr(go, 'm_Name', '')
    if nm in names:
        p = path_of(t)
        pos = getattr(t, 'm_LocalPosition', None)
        scl = getattr(t, 'm_LocalScale', None)
        net[p] = (pos, scl, go)

for p, (pos, scl, go) in net.items():
    print(f'{p}')
    print(f'   localPos={pos} localScale={scl}')
    for c in getattr(go, 'm_Component', []):
        cp = getattr(c, 'component', None)
        if cp is None:
            continue
        o = objs.get(cp.path_id)
        if o is not None and o.type.name == 'MeshFilter':
            try:
                mf = o.read()
                mesh = mf.m_Mesh.read()
                print(f'   mesh bounds center={mesh.m_LocalBounds_Center if hasattr(mesh,"m_LocalBounds_Center") else "?"}')
            except Exception as e:
                pass
