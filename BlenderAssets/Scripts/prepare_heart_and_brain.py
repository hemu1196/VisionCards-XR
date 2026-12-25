"""
AnatoCards AI-XR — Reusable Blender Heart & Brain Extraction Pipeline
Extracts verified cardiac and neural meshes from Z-Anatomy Startup.blend,
preserves individual selectable structures, normalizes scale/origin/normals,
applies gentle Quest-friendly decimation, exports Unity-ready FBXs, and renders
clean Workbench preview images (Freestyle disabled).
"""

import json
import os
import sys
import bpy
from mathutils import Vector

RAW_BLEND = r"D:\AnatoCards-AI-XR\BlenderAssets\RawModels\Z-Anatomy\Z-Anatomy\Startup.blend"
BASE = r"D:\AnatoCards-AI-XR"

EXACT_HEART_OBJECTS = {
    "Right atrium": "right_atrium",
    "Left atrium": "left_atrium",
    "Right ventricle": "right_ventricle",
    "Left ventricle": "left_ventricle",
    "Pulmonary trunk": "pulmonary_trunk",
    "Inferior leaflet of right atrioventricular valve": "tricuspid_valve",
    "Septal leaflet of right atrioventricular valve": "tricuspid_valve",
    "Posterior leaflet of left atrioventricular valve": "mitral_valve",
    "Right semilunar leaflet of pulmonary valve": "pulmonary_valve",
    "Anterior semilunar leaflet of pulmonary valve": "pulmonary_valve",
    "Left semilunar leaflet of pulmonary valve": "pulmonary_valve",
    "Right coronary leaflet": "aortic_valve",
    "Left coronary leaflet": "aortic_valve",
    "Non-coronary leaflet": "aortic_valve",
    "Inferior papillary muscle of left ventricle": "papillary_muscle_left",
    "Anterior papillary muscle of right ventricle": "papillary_muscle_right",
    "Inferior papillary muscle of right ventricle": "papillary_muscle_right",
    "Septal papillary muscle of right ventricle": "papillary_muscle_right",
}

HEART_COLORS = {
    "right_atrium": ("Mat_Heart_Right", (0.58, 0.24, 0.30, 1.0), 0.45),
    "right_ventricle": ("Mat_Heart_Right", (0.58, 0.24, 0.30, 1.0), 0.45),
    "left_atrium": ("Mat_Heart_Left", (0.72, 0.18, 0.20, 1.0), 0.42),
    "left_ventricle": ("Mat_Heart_Left", (0.72, 0.18, 0.20, 1.0), 0.42),
    "pulmonary_trunk": ("Mat_Heart_Vessel", (0.34, 0.44, 0.68, 1.0), 0.40),
    "tricuspid_valve": ("Mat_Heart_Valve", (0.88, 0.80, 0.72, 1.0), 0.36),
    "mitral_valve": ("Mat_Heart_Valve", (0.88, 0.80, 0.72, 1.0), 0.36),
    "pulmonary_valve": ("Mat_Heart_Valve", (0.88, 0.80, 0.72, 1.0), 0.36),
    "aortic_valve": ("Mat_Heart_Valve", (0.88, 0.80, 0.72, 1.0), 0.36),
    "papillary_muscle_left": ("Mat_Heart_Muscle", (0.52, 0.16, 0.18, 1.0), 0.50),
    "papillary_muscle_right": ("Mat_Heart_Muscle", (0.52, 0.16, 0.18, 1.0), 0.50),
}

def tri_count(obj):
    if obj.type != "MESH" or obj.data is None:
        return 0
    return sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)

def world_bbox(objs):
    mins = Vector((float("inf"), float("inf"), float("inf")))
    maxs = Vector((float("-inf"), float("-inf"), float("-inf")))
    for obj in objs:
        if obj.type != "MESH" or not obj.data.vertices:
            continue
        for corner in obj.bound_box:
            wc = obj.matrix_world @ Vector(corner)
            mins.x = min(mins.x, wc.x); mins.y = min(mins.y, wc.y); mins.z = min(mins.z, wc.z)
            maxs.x = max(maxs.x, wc.x); maxs.y = max(maxs.y, wc.y); maxs.z = max(maxs.z, wc.z)
    return mins, maxs

def get_or_create_mat(name, color, roughness):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
    if hasattr(mat, "use_nodes"):
        mat.use_nodes = True
    bsdf = next((n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
    if bsdf is None:
        bsdf = mat.node_tree.nodes.new("ShaderNodeBsdfPrincipled")
    bsdf.inputs["Base Color"].default_value = color
    if "Roughness" in bsdf.inputs:
        bsdf.inputs["Roughness"].default_value = roughness
    if "Metallic" in bsdf.inputs:
        bsdf.inputs["Metallic"].default_value = 0.0
    return mat

def classify_brain_obj(obj):
    if obj.type != "MESH" or obj.data is None:
        return None
    name = obj.name.strip()
    if name.endswith((".j", ".i", ".g", ".t")):
        return None
    t = tri_count(obj)
    if t < 40:
        return None
    # Skip known 0.4758m Z-Anatomy source outlier (Hypothalamus includes dangling tract)
    if name == "Hypothalamus" and max(obj.dimensions) > 0.20:
        return None
    # Skip ultra-dense inner white matter shells (270k tris) so cortex/nuclei remain readable & Quest-friendly
    if "White matter of telencephalon" in name:
        return None

    nl = name.lower()
    cols_joined = " | ".join(c.name.lower() for c in obj.users_collection)
    if not any(k in cols_joined for k in ("brain", "cerebellum", "cerebral", "cerebal", "frontal lobe", "brainstem")):
        return None
    if any(b in nl for b in ("artery", "vein", "sinus", "nerve", "meninge", "dura", "arachnoid", "pia", "bone", "skull", "fossa", "tentorium", "falx", "lymph", "muscle")):
        return None

    if "frontal" in nl or "precentral" in nl:
        return "frontal_lobe"
    if "parietal" in nl or "postcentral" in nl or "angular gyrus" in nl or "supramarginal" in nl:
        return "parietal_lobe"
    if "temporal" in nl:
        return "temporal_lobe"
    if "occipital" in nl or "lingual gyrus" in nl:
        return "occipital_lobe"
    if "cerebell" in cols_joined or any(k in nl for k in ("biventral", "quadrangular", "flocculus", "tonsil of cerebellum", "culmen", "central lobule", "pyramis", "uvula", "nodule", "declive", "folium", "tuber", "semilunar", "gracile")):
        return "cerebellum"
    if any(k in nl for k in ("pons", "midbrain", "medulla oblongata", "base of peduncle", "pyramid of medulla")):
        return "brainstem"
    if "corpus callosum" in nl or "hippocamp" in nl or "septum pellucidum" in nl or "cingulate" in nl or "insula" in nl:
        return "limbic_commissure"
    if any(k in nl for k in ("caudate", "putamen", "globus pallidus", "thalamus")):
        return "deep_nuclei"
    if "ventricle" in nl:
        return "ventricles"
    if "hypophysis" in nl or "pituitary" in nl:
        return "pituitary"
    return None

def render_preview(out_png, cam_loc, target=Vector((0, 0, 0)), lens=50):
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.render.use_freestyle = False
    scene.render.resolution_x = 512
    scene.render.resolution_y = 512
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = out_png
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "MATERIAL"
    scene.display.shading.show_cavity = True
    if scene.world is None:
        scene.world = bpy.data.worlds.new("PreviewWorld")
    scene.world.color = (0.045, 0.072, 0.128)

    cam_data = bpy.data.cameras.new("PreviewCam")
    cam_data.lens = lens
    cam = bpy.data.objects.new("PreviewCam", cam_data)
    scene.collection.objects.link(cam)
    scene.camera = cam
    cam.location = cam_loc
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
    bpy.ops.render.render(write_still=True)

def process_model(model_key, matcher_fn, color_fn, target_size_m, max_tris, cam_loc):
    print(f"\n=== PROCESSING {model_key.upper()} ===", flush=True)
    bpy.ops.wm.open_mainfile(filepath=RAW_BLEND)

    selected = []
    skipped_outliers = []
    for o in list(bpy.data.objects):
        if model_key == "brain" and o.name.strip() == "Hypothalamus" and max(o.dimensions) > 0.20:
            skipped_outliers.append(f"{o.name} (dim={[round(float(v),4) for v in o.dimensions]})")
            continue
        cat = matcher_fn(o)
        if cat is not None:
            selected.append((o, cat))

    if not selected:
        raise RuntimeError(f"No meshes selected for {model_key}!")

    sel_set = {o for o, _ in selected}
    to_remove = [o for o in bpy.data.objects if o not in sel_set]
    print(f"[{model_key}] Selected {len(selected)} meshes; batch-removing {len(to_remove)} others...", flush=True)
    if to_remove:
        bpy.data.batch_remove(to_remove)

    root_col = bpy.data.collections.new(f"Human{model_key.capitalize()}")
    bpy.context.scene.collection.children.link(root_col)
    old_cols = [c for c in bpy.data.collections if c not in {root_col, bpy.context.scene.collection}]

    kept_objs = []
    categories = {}
    for obj, cat in selected:
        obj.hide_viewport = False
        obj.hide_render = False
        obj.hide_select = False
        if obj.data.users > 1:
            obj.data = obj.data.copy()
        if obj.parent is not None:
            mw = obj.matrix_world.copy()
            obj.parent = None
            obj.matrix_world = mw
        for c in list(obj.users_collection):
            c.objects.unlink(obj)
        root_col.objects.link(obj)
        obj["anatocards_category"] = cat
        kept_objs.append(obj)
        categories.setdefault(cat, []).append(obj.name)

    if old_cols:
        bpy.data.batch_remove(old_cols)

    bpy.context.view_layer.update()
    bmin, bmax = world_bbox(kept_objs)
    center = (bmin + bmax) * 0.5
    raw_size = bmax - bmin
    max_dim = max(raw_size.x, raw_size.y, raw_size.z)
    scale_factor = (target_size_m / max_dim) if max_dim > 1e-5 else 1.0

    for obj in kept_objs:
        mw = obj.matrix_world.copy()
        mw.translation = (mw.translation - center) * scale_factor
        obj.matrix_world = mw
        obj.scale = obj.scale * scale_factor

    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action="DESELECT")
    for obj in kept_objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = kept_objs[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")

    used_mats = set()
    for obj in kept_objs:
        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.mesh.normals_make_consistent(inside=False)
        bpy.ops.object.mode_set(mode="OBJECT")
        for poly in obj.data.polygons:
            poly.use_smooth = True
        mat_name, col, rough = color_fn(obj["anatocards_category"])
        mat = get_or_create_mat(mat_name, col, rough)
        obj.data.materials.clear()
        obj.data.materials.append(mat)
        used_mats.add(mat)

    # Purge unused fake-user datablocks
    used_meshes = {o.data for o in kept_objs}
    for block_col, keep_set in (
        (bpy.data.materials, used_mats),
        (bpy.data.meshes, used_meshes),
        (bpy.data.images, set()),
        (bpy.data.node_groups, set()),
        (bpy.data.curves, set()),
        (bpy.data.texts, set()),
    ):
        dead = []
        for item in list(block_col):
            if item not in keep_set:
                item.use_fake_user = False
                if item.users == 0:
                    dead.append(item)
        if dead:
            try:
                bpy.data.batch_remove(dead)
            except Exception:
                pass

    work_blend = os.path.join(BASE, "BlenderAssets", "WorkingFiles", f"Human{model_key.capitalize()}.blend")
    opt_blend = os.path.join(BASE, "BlenderAssets", "OptimizedModels", f"Human{model_key.capitalize()}_Optimized.blend")
    export_fbx = os.path.join(BASE, "BlenderAssets", "Exports", f"Human{model_key.capitalize()}.fbx")
    report_json = os.path.join(BASE, "BlenderAssets", "Scripts", f"{model_key}_processing_report.json")
    preview_png = os.path.join(BASE, "Tests", f"{model_key}_blender_preview.png")

    orig_tris = sum(tri_count(o) for o in kept_objs)
    bpy.ops.wm.save_as_mainfile(filepath=work_blend)

    ratio = 1.0
    if orig_tris > max_tris and orig_tris > 0:
        ratio = max(0.28, max_tris / float(orig_tris))
        print(f"[{model_key}] Decimating {orig_tris} -> ~{max_tris} tris (ratio={ratio:.3f})", flush=True)
        for obj in kept_objs:
            t = tri_count(obj)
            if t < 600:
                continue
            mod = obj.modifiers.new("QuestDecimate", "DECIMATE")
            mod.decimate_type = "COLLAPSE"
            mod.ratio = ratio
            bpy.ops.object.select_all(action="DESELECT")
            obj.select_set(True)
            bpy.context.view_layer.objects.active = obj
            bpy.ops.object.modifier_apply(modifier=mod.name)

    final_tris = sum(tri_count(o) for o in kept_objs)
    bpy.ops.wm.save_as_mainfile(filepath=opt_blend)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in kept_objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = kept_objs[0]
    bpy.ops.export_scene.fbx(
        filepath=export_fbx,
        use_selection=True,
        object_types={"MESH"},
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        bake_anim=False,
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        embed_textures=False,
    )

    render_preview(preview_png, cam_loc)

    final_bmin, final_bmax = world_bbox(kept_objs)
    rep = {
        "model": f"Human{model_key.capitalize()}",
        "blender_version": bpy.app.version_string,
        "object_count": len(kept_objs),
        "material_count": len(used_mats),
        "original_total_tris": orig_tris,
        "final_total_tris": final_tris,
        "decimate_ratio": round(ratio, 4),
        "scale_factor_applied": round(scale_factor, 5),
        "raw_dimensions_m": [round(float(v), 4) for v in raw_size],
        "final_bbox_min": [round(float(v), 4) for v in final_bmin],
        "final_bbox_max": [round(float(v), 4) for v in final_bmax],
        "fbx_bytes": os.path.getsize(export_fbx),
        "skipped_outliers": skipped_outliers,
        "categories": {k: sorted(v) for k, v in sorted(categories.items())},
    }
    with open(report_json, "w", encoding="utf-8") as f:
        json.dump(rep, f, indent=2)
    print(f"[{model_key}] DONE: {len(kept_objs)} meshes | {orig_tris} -> {final_tris} tris | FBX {rep['fbx_bytes']/1024/1024:.2f} MB", flush=True)

def brain_color(cat):
    palette = {
        "frontal_lobe": ("Mat_Brain_Frontal", (0.86, 0.64, 0.62, 1.0), 0.48),
        "parietal_lobe": ("Mat_Brain_Parietal", (0.82, 0.72, 0.62, 1.0), 0.48),
        "temporal_lobe": ("Mat_Brain_Temporal", (0.76, 0.66, 0.68, 1.0), 0.48),
        "occipital_lobe": ("Mat_Brain_Occipital", (0.78, 0.62, 0.66, 1.0), 0.48),
        "cerebellum": ("Mat_Brain_Cerebellum", (0.72, 0.56, 0.52, 1.0), 0.52),
        "brainstem": ("Mat_Brain_Brainstem", (0.86, 0.80, 0.72, 1.0), 0.45),
        "limbic_commissure": ("Mat_Brain_Limbic", (0.88, 0.76, 0.68, 1.0), 0.44),
        "deep_nuclei": ("Mat_Brain_Nuclei", (0.68, 0.58, 0.72, 1.0), 0.44),
        "ventricles": ("Mat_Brain_Ventricles", (0.48, 0.76, 0.88, 1.0), 0.35),
        "pituitary": ("Mat_Brain_Pituitary", (0.84, 0.48, 0.48, 1.0), 0.42),
    }
    return palette.get(cat, ("Mat_Brain_Default", (0.84, 0.68, 0.66, 1.0), 0.48))

def main():
    process_model(
        "heart",
        lambda o: EXACT_HEART_OBJECTS.get(o.name.strip()) if o.type == "MESH" else None,
        lambda cat: HEART_COLORS.get(cat, ("Mat_Heart_Default", (0.68, 0.22, 0.24, 1.0), 0.45)),
        target_size_m=0.19,
        max_tris=65000,
        cam_loc=Vector((0.24, -0.34, 0.08)),
    )
    process_model(
        "brain",
        classify_brain_obj,
        brain_color,
        target_size_m=0.20,
        max_tris=95000,
        cam_loc=Vector((0.28, -0.32, 0.12)),
    )
    # Also render clean (no Freestyle) skull preview for the model library card
    skull_opt = os.path.join(BASE, "BlenderAssets", "OptimizedModels", "HumanSkull_Optimized.blend")
    if os.path.exists(skull_opt):
        bpy.ops.wm.open_mainfile(filepath=skull_opt)
        render_preview(os.path.join(BASE, "Tests", "skull_preview_clean.png"), Vector((0.26, -0.38, 0.08)))

if __name__ == "__main__":
    main()
