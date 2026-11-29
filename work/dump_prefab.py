import sys
sys.path.insert(0, 'work/pylibs')
import UnityPy

def load(path):
    env = UnityPy.load(path)
    by_id = {}
    for o in env.objects:
        by_id[o.path_id] = o
    return env, by_id

def gname(o):
    try:
        return o.read().m_Name
    except Exception:
        return '?'

def comp_types(o):
    g = o.read()
    out = []
    for c in g.m_Component:
        try:
            out.append((c.component.object_reader.type.name, c.component))
        except Exception:
            pass
    return out

def dump(env, path_id, depth=0, maxdepth=6):
    o = env.objects[path_id] if False else None
