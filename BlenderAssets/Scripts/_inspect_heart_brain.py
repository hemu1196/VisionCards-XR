import bpy, json
from collections import defaultdict

def tri_count(o):
    if o.type != 'MESH' or not o.data: return 0
    return sum(max(0, len(p.vertices) - 2) for p in o.data.polygons)

heart_objs = []
brain_objs = []
for o in bpy.data.objects:
    if o.type != 'MESH' or not o.data: continue
    n = o.name.strip()
    if n.endswith(('.j', '.i', '.g', '.t')): continue
    t = tri_count(o)
    if t < 20: continue
    cols = [c.name for c in o.users_collection]
    cl = ' | '.join(cols).lower()
    nl = n.lower()
    # Heart / cardiac structures (exclude brain ventricles!)
    if ('heart' in cl or 'cardiac' in cl or 'pericard' in cl or
        any(k in nl for k in ('atrium', 'right ventricle', 'left ventricle', 'interventricular', 'interatrial', 'coronary', 'myocard', 'aortic arch', 'ascending aorta', 'pulmonary trunk', 'superior vena cava', 'inferior vena cava', 'valve', 'auricle', 'papillary muscle', 'heart'))):
        if not any(b in nl for b in ('lateral ventricle', 'third ventricle', 'fourth ventricle', 'cerebr', 'brain', 'lymph', 'nerve', 'plexus', 'vein of', 'artery of')) and 'brain' not in cl:
            heart_objs.append({'name': n, 'tris': t, 'cols': cols, 'dim': [round(float(x),4) for x in o.dimensions]})
    # Brain / encephalon structures
    if ('brain' in cl or 'encephal' in cl or 'cerebr' in cl or 'cerebell' in cl or 'telencephal' in cl or 'diencephal' in cl or 'brainstem' in cl or 'mesencephal' in cl or
        any(k in nl for k in ('frontal lobe', 'parietal lobe', 'temporal lobe', 'occipital lobe', 'insula', 'limbic', 'cerebell', 'pons', 'medulla oblongata', 'midbrain', 'thalamus', 'hypothalamus', 'hippocampus', 'amygdala', 'corpus callosum', 'fornix', 'caudate', 'putamen', 'globus pallidus', 'basal', 'pineal', 'pituitary', 'hypophysis', 'optic chiasm', 'brainstem'))):
        if not any(b in nl for b in ('artery', 'vein', 'sinus', 'nerve', 'meninge', 'dura', 'arachnoid', 'pia', 'fossa', 'margin', 'sulcus', 'pole', 'notch', 'bone', 'skull', 'process', 'crani', 'tentorium', 'falx', 'lymph', 'muscle', 'tract')):
            brain_objs.append({'name': n, 'tris': t, 'cols': cols, 'dim': [round(float(x),4) for x in o.dimensions]})

out = {
    'heart_count': len(heart_objs),
    'heart_total_tris': sum(x['tris'] for x in heart_objs),
    'heart': sorted(heart_objs, key=lambda x: (-x['tris'], x['name'])),
    'brain_count': len(brain_objs),
    'brain_total_tris': sum(x['tris'] for x in brain_objs),
    'brain': sorted(brain_objs, key=lambda x: (-x['tris'], x['name'])),
}
out_path = r'D:\AnatoCards-AI-XR\BlenderAssets\Scripts\heart_brain_inventory.json'
with open(out_path, 'w', encoding='utf-8') as f:
    json.dump(out, f, indent=2)
print(f"Heart: {out['heart_count']} meshes, {out['heart_total_tris']} tris")
print(f"Brain: {out['brain_count']} meshes, {out['brain_total_tris']} tris")
