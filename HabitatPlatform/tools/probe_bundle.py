import sys, collections
import UnityPy

path = sys.argv[1]
env = UnityPy.load(path)
objs = list(env.objects)
print('objects:', len(objs))
c = collections.Counter(o.type.name for o in objs)
print(c.most_common(20))
gos = [o for o in objs if o.type.name == 'GameObject']
print('gameobjects:', len(gos))
if gos:
    print('has_typetree:', gos[0].has_typetree())
    try:
        tt = gos[0].read_typetree()
        print('sample name:', tt.get('m_Name'))
    except Exception as e:
        print('tt err:', type(e).__name__, e)
