import sys
import UnityPy

path = sys.argv[1]
env = UnityPy.load(path)

objs = {o.path_id: o for o in env.objects}

def rd(o):
    try:
        return o.read()
    except Exception:
        return None

gos = {}
trs = {}
for o in env.objects:
    if o.type.name == 'GameObject':
        d = rd(o)
        if d is not None:
            gos[o.path_id] = d
    elif o.type.name in ('Transform', 'RectTransform'):
        d = rd(o)
        if d is not None:
            trs[o.path_id] = d

print(f'gos={len(gos)} trs={len(trs)}')

# map transform -> gameobject name and components
def comp_names(go):
    names = []
    for c in getattr(go, 'm_Component', []):
        try:
            comp = c.component if hasattr(c, 'component') else c.m_Ptr
            o = objs.get(comp.path_id)
            if o is None:
                continue
            nm = o.type.name
            if nm == 'MonoBehaviour':
                try:
                    mb = o.read()
                    ms = mb.m_Script.read()
                    nm = 'MB:' + (ms.m_ClassName or '?')
                except Exception:
                    nm = 'MB:?'
            names.append(nm)
        except Exception:
            pass
    return names

roots = []
children = {}
for pid, t in trs.items():
    f = getattr(t, 'm_Father', None)
    fid = f.path_id if f else 0
    if fid == 0 or fid not in trs:
        roots.append(pid)
    else:
        children.setdefault(fid, []).append(pid)

print('roots:', len(roots))

def name_of(tpid):
    t = trs[tpid]
    g = t.m_GameObject
    go = gos.get(g.path_id) if g else None
    return getattr(go, 'm_Name', '?') if go else '?'

def walk(tpid, depth, maxdepth):
    if depth > maxdepth:
        return
    t = trs[tpid]
    g = t.m_GameObject
    go = gos.get(g.path_id) if g else None
    nm = getattr(go, 'm_Name', '?') if go else '?'
    comps = comp_names(go) if go else []
    pos = getattr(t, 'm_LocalPosition', None)
    print('  ' * depth + f'- {nm}' + (f'  [{", ".join(comps)}]' if comps else ''))
    for c in children.get(tpid, []):
        walk(c, depth + 1, maxdepth)

maxd = int(sys.argv[2]) if len(sys.argv) > 2 else 4
for r in sorted(roots):
    walk(r, 0, maxd)
