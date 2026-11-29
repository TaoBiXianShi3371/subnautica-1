import sys
import UnityPy

path = sys.argv[1]
maxd = int(sys.argv[2]) if len(sys.argv) > 2 else 7
env = UnityPy.load(path)
objs = {o.path_id: o for o in env.objects}

def rd(o):
    try:
        return o.read()
    except Exception:
        return None

script_name = {}
for o in env.objects:
    if o.type.name == 'MonoScript':
        d = rd(o)
        if d is not None:
            script_name[o.path_id] = getattr(d, 'm_ClassName', None) or '?'

def mb_script_pid(o):
    try:
        raw = o.get_raw_data()
        # PPtr m_GameObject (12) + bool m_Enabled (1) + align to 4 + PPtr m_Script
        pid = int.from_bytes(raw[20:28], 'little')
        return pid
    except Exception:
        return 0

mb_cache = {}
def mono_name(o):
    if o.path_id in mb_cache:
        return mb_cache[o.path_id]
    pid = mb_script_pid(o)
    nm = 'MB:' + script_name.get(pid, f'?{pid}')
    mb_cache[o.path_id] = nm
    return nm

gos, trs = {}, {}
for o in env.objects:
    if o.type.name == 'GameObject':
        d = rd(o)
        if d is not None:
            gos[o.path_id] = d
    elif o.type.name in ('Transform', 'RectTransform'):
        d = rd(o)
        if d is not None:
            trs[o.path_id] = d

def comp_names(go):
    out = []
    for c in getattr(go, 'm_Component', []):
        p = getattr(c, 'component', None)
        if p is None:
            continue
        o = objs.get(p.path_id)
        if o is None:
            continue
        out.append(mono_name(o) if o.type.name == 'MonoBehaviour' else o.type.name)
    return out

children, roots = {}, []
for pid, t in trs.items():
    f = getattr(t, 'm_Father', None)
    fid = f.path_id if f else 0
    if fid and fid in trs:
        children.setdefault(fid, []).append(pid)
    else:
        roots.append(pid)

lines = []
def walk(tpid, depth):
    if depth > maxd:
        return
    t = trs[tpid]
    g = t.m_GameObject
    go = gos.get(g.path_id) if g else None
    nm = getattr(go, 'm_Name', '?') if go else '?'
    comps = comp_names(go) if go else []
    p = getattr(t, 'm_LocalPosition', None)
    lines.append('  ' * depth + '- ' + nm + ('  [' + ', '.join(comps) + ']' if comps else ''))
    for c in children.get(tpid, []):
        walk(c, depth + 1)

for r in sorted(roots):
    walk(r, 0)

print('\n'.join(lines))
