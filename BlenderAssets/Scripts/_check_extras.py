import bpy, json
def tc(o): return sum(max(0, len(p.vertices)-2) for p in o.data.polygons) if o.type=='MESH' and o.data else 0
gv = []
for o in bpy.data.objects:
    if o.type!='MESH' or o.name.endswith(('.j','.i','.g','.t')): continue
    t = tc(o)
    if t < 20: continue
    nl = o.name.lower()
    cols = [c.name.lower() for c in o.users_collection]
    if any(k in nl for k in ('ascending aorta', 'arch of aorta', 'aortic arch', 'superior vena cava', 'inferior vena cava', 'anterior leaflet', 'pulmonary vein', 'anterior mitral', 'anterior tricuspid', 'interventricular', 'coronary sinus', 'right auricle', 'left auricle')):
        if 'heart' in ' '.join(cols) or 'cardio' in ' '.join(cols) or 'aort' in nl or 'vena cava' in nl or 'pulmonary' in nl or 'leaflet' in nl:
            gv.append((o.name, t, [round(float(x),4) for x in o.dimensions]))
print('=== HEART GREAT VESSELS / EXTRA ===')
for x in sorted(gv): print(' ', x)

b_extra = []
for o in bpy.data.objects:
    if o.type!='MESH' or o.name.endswith(('.j','.i','.g','.t')): continue
    t = tc(o)
    if t < 20: continue
    nl = o.name.lower()
    cols = [c.name.lower() for c in o.users_collection]
    if 'brain' in ' '.join(cols) or 'cerebr' in ' '.join(cols) or 'lobe' in ' '.join(cols) or 'thalamus' in nl or 'amygdala' in nl or 'putamen' in nl or 'cerebell' in nl or 'hypophysis' in nl or 'pituitary' in nl:
        if any(k in nl for k in ('frontal lobe', 'parietal lobe', 'temporal lobe', 'occipital lobe', 'thalamus', 'amygdala', 'putamen', 'pineal', 'hypophysis', 'pituitary', 'insula', 'cingulate', 'precentral', 'postcentral', 'gyrus')):
            if not any(b in nl for b in ('artery','vein','sinus','nerve','tract','sulcus')):
                b_extra.append((o.name, t, [round(float(x),4) for x in o.dimensions]))
print(f'=== BRAIN LOBES / GYRI / THALAMUS ({len(b_extra)}) ===')
for x in sorted(b_extra)[:40]: print(' ', x)
