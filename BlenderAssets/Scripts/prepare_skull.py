"""
AnatoCards AI-XR — Reusable Blender Anatomy Inspection & Skull Processing Pipeline
Compatible with Blender 4.x / 5.x (headless --background execution).

Usage examples:
  Inspect an entire .blend anatomy atlas:
    blender --background path/to/Startup.blend --python prepare_skull.py -- --mode inspect --output-dir "D:/AnatoCards-AI-XR/BlenderAssets/Scripts"

  Extract, optimize, and export HumanSkull.blend + HumanSkull.fbx:
    blender --background path/to/Startup.blend --python prepare_skull.py -- --mode process --working-blend "D:/AnatoCards-AI-XR/BlenderAssets/WorkingFiles/HumanSkull.blend" --optimized-blend "D:/AnatoCards-AI-XR/BlenderAssets/OptimizedModels/HumanSkull_Optimized.blend" --export-fbx "D:/AnatoCards-AI-XR/BlenderAssets/Exports/HumanSkull.fbx" --report-json "D:/AnatoCards-AI-XR/BlenderAssets/Scripts/skull_processing_report.json" --max-total-tris 120000
"""

import argparse
import json
import math
import os
import re
import sys
from collections import defaultdict

import bpy
from mathutils import Vector

# Target 14 anatomical skull structures (regex patterns, case-insensitive)
TARGET_STRUCTURES = {
    "frontal": r"\bfrontal bone\b|\bfrontal\b(?!.*(lobe|gyrus|sinus|artery|vein|nerve|muscle|belly|branch|sulcus|pole|cortex))",
    "parietal": r"\bparietal bone\b",
    "temporal": r"\btemporal bone\b",
    "occipital": r"\boccipital bone\b",
    "sphenoid": r"\bsphenoid bone\b|\bsphenoid\b(?!.*(sinus|artery|vein|nerve|muscle|ligament|ganglion))",
    "ethmoid": r"\bethmoid bone\b|\bethmoid\b(?!.*(sinus|air|artery|vein|nerve|cell))",
    "nasal": r"\bnasal bone\b",
    "zygomatic": r"\bzygomatic bone\b",
    "maxilla": r"\bmaxilla\b(?!.*(sinus|artery|vein|nerve|muscle|branch|process|lymph))",
    "mandible": r"\bmandible\b(?!.*(artery|vein|nerve|muscle|branch|duct|fossa|gland|lymph))",
    "lacrimal": r"\blacrimal bone\b",
    "palatine": r"\bpalatine bone\b",
    "vomer": r"\bvomer\b(?!.*(artery|vein|nerve))",
    "inferior_nasal_concha": r"\binferior nasal concha\b",
}

EXCLUDE_NAME_KEYWORDS = (
    "label", "text", "line", "point", "arrow", "region", "joint", "suture",
    "ligament", "muscle", "artery", "vein", "nerve", "gland", "duct", "lymph",
    "fascia", "cartilage", "mucosa", "meninge", "dura", "arachnoid", "pia",
    "sinus", "skin", "fat", "membrane", "capsule", "bursa", "tendon", "cross",
    "plane", "camera", "cube", "sphere", "empty", "origin", "marker",
    "fossa", "canal", "foramen", "meatus", "notch", "groov", "sulcus",
    "process", "crest", "spine", "line", "arch", "wing", "body of", "plate",
    "ramus", "head of", "neck of", "condyle", "tubercle", "tuberosity",
    "protuberance", "eminence", "margin", "border", "surface", "angle",
    "alveol", "pterygoid", "mastoid", "styloid", "zygomatic arch",
    "periodont", "pulp", "gingiv", "cement", "enamel", "dentin",
)

# High-level inventory categories across the full Z-Anatomy atlas
INVENTORY_KEYWORDS = {
    "skull_bones": [
        "frontal bone", "parietal bone", "temporal bone", "occipital bone",
        "sphenoid bone", "ethmoid bone", "nasal bone", "zygomatic bone",
        "maxilla", "mandible", "lacrimal bone", "palatine bone", "vomer",
        "inferior nasal concha", "hyoid bone", "malleus", "incus", "stapes",
        "tooth", "incisor", "canine", "premolar", "molar",
    ],
    "heart": ["heart", "ventricle", "atrium", "pericardium", "myocardium", "aorta"],
    "brain": ["brain", "cerebrum", "cerebellum", "brainstem", "frontal lobe", "parietal lobe", "temporal lobe", "occipital lobe", "hippocampus", "thalamus", "pons", "medulla oblongata"],
    "lungs": ["lung", "trachea", "bronchus", "pleura", "lobe of right lung", "lobe of left lung"],
    "skeleton": ["bone", "vertebra", "rib", "sternum", "clavicle", "scapula", "humerus", "radius", "ulna", "femur", "tibia", "fibula", "patella", "sacrum", "coccyx", "ilium", "ischium", "pubis", "carpal", "metacarpal", "phalang", "tarsal", "metatarsal"],
}


def parse_args():
    argv = sys.argv
    if "--" in argv:
        argv = argv[argv.index("--") + 1:]
    else:
        argv = []

    p = argparse.ArgumentParser(description="AnatoCards AI-XR Blender skull pipeline")
    p.add_argument("--mode", choices=["inspect", "process"], default="inspect")
    p.add_argument("--output-dir", default="D:/AnatoCards-AI-XR/BlenderAssets/Scripts")
    p.add_argument("--working-blend", default="D:/AnatoCards-AI-XR/BlenderAssets/WorkingFiles/HumanSkull.blend")
    p.add_argument("--optimized-blend", default="D:/AnatoCards-AI-XR/BlenderAssets/OptimizedModels/HumanSkull_Optimized.blend")
    p.add_argument("--export-fbx", default="D:/AnatoCards-AI-XR/BlenderAssets/Exports/HumanSkull.fbx")
    p.add_argument("--report-json", default="D:/AnatoCards-AI-XR/BlenderAssets/Scripts/skull_processing_report.json")
    p.add_argument("--max-total-tris", type=int, default=120000)
    p.add_argument("--include-teeth", action="store_true", default=True)
    p.add_argument("--include-hyoid", action="store_true", default=False)
    p.add_argument("--include-ossicles", action="store_true", default=False)
    return p.parse_args(argv)


def get_collection_path(obj):
    paths = []
    for col in obj.users_collection:
        paths.append(col.name)
    return paths


def is_in_bone_collection(obj):
    cols_lower = " ".join(c.lower() for c in get_collection_path(obj))
    if any(k in cols_lower for k in ("label", "text", "region", "joint", "vessel", "nerve", "musc", "viscer", "organ", "cardio", "lymph", "integument", "skin")):
        return False
    return True


def normalize_name(name):
    # Strip trailing Blender .001 suffixes and language tags like "_eng"
    cleaned = re.sub(r"\.\d+$", "", name.strip())
    return cleaned


def mesh_tri_count(obj):
    if obj.type != "MESH" or obj.data is None:
        return 0
    return sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)


def world_bbox(objs):
    mins = Vector((float("inf"), float("inf"), float("inf")))
    maxs = Vector((float("-inf"), float("-inf"), float("-inf")))
    found = False
    for obj in objs:
        if obj.type != "MESH" or not obj.data.vertices:
            continue
        found = True
        for corner in obj.bound_box:
            wc = obj.matrix_world @ Vector(corner)
            mins.x = min(mins.x, wc.x)
            mins.y = min(mins.y, wc.y)
            mins.z = min(mins.z, wc.z)
            maxs.x = max(maxs.x, wc.x)
            maxs.y = max(maxs.y, wc.y)
            maxs.z = max(maxs.z, wc.z)
    if not found:
        return Vector((0, 0, 0)), Vector((0, 0, 0))
    return mins, maxs


def run_inspect(args):
    os.makedirs(args.output_dir, exist_ok=True)
    collections = [c.name for c in bpy.data.collections]
    mesh_objs = [o for o in bpy.data.objects if o.type == "MESH"]

    # Group mesh names by collection
    col_counts = defaultdict(int)
    col_tris = defaultdict(int)
    category_matches = defaultdict(list)

    skull_candidates = []
    for o in mesh_objs:
        tris = mesh_tri_count(o)
        cols = get_collection_path(o)
        primary_col = cols[0] if cols else "Scene Collection"
        col_counts[primary_col] += 1
        col_tris[primary_col] += tris

        name_l = normalize_name(o.name).lower()

        # Check high-level inventory
        for cat, kws in INVENTORY_KEYWORDS.items():
            if any(kw in name_l for kw in kws):
                # Keep sample bounded for JSON cleanliness
                if len(category_matches[cat]) < 250:
                    category_matches[cat].append({
                        "name": o.name,
                        "collections": cols,
                        "verts": len(o.data.vertices),
                        "tris": tris,
                    })

        # Specific skull bone check
        for key, pat in TARGET_STRUCTURES.items():
            if re.search(pat, name_l):
                if not any(ex in name_l for ex in ("label", "line", "point", "region", "muscle", "artery", "vein", "nerve", "ligament", "sinus", "gland", "duct", "lobe", "gyrus", "sulcus")):
                    skull_candidates.append({
                        "category": key,
                        "name": o.name,
                        "collections": cols,
                        "verts": len(o.data.vertices),
                        "tris": tris,
                        "hidden": o.hide_viewport,
                        "dim_m": [round(float(d), 4) for d in o.dimensions],
                    })
                    break

    report = {
        "blender_version": bpy.app.version_string,
        "source_file": bpy.data.filepath,
        "total_objects": len(bpy.data.objects),
        "total_meshes": len(mesh_objs),
        "total_materials": len(bpy.data.materials),
        "total_collections": len(collections),
        "collections_summary": sorted(
            [{"collection": k, "mesh_count": col_counts[k], "tris": col_tris[k]} for k in col_counts],
            key=lambda x: -x["mesh_count"]
        )[:120],
        "inventory_counts": {k: len(v) for k, v in category_matches.items()},
        "inventory_samples": dict(category_matches),
        "skull_candidates_count": len(skull_candidates),
        "skull_candidates": sorted(skull_candidates, key=lambda x: (x["category"], x["name"])),
    }

    out_path = os.path.join(args.output_dir, "z_anatomy_inventory.json")
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(report, f, indent=2)
    print(f"[INFO] Wrote inventory report to: {out_path}")
    print(f"[INFO] Objects: {report['total_objects']} | Meshes: {report['total_meshes']} | Collections: {report['total_collections']}")
    print(f"[INFO] Skull candidates matched: {len(skull_candidates)}")
    for k, v in report["inventory_counts"].items():
        print(f"  - {k}: {v} sample matches")


def is_tooth_name(name_l):
    return any(k in name_l for k in ("incisor", "canine tooth", "premolar", "molar tooth", "wisdom tooth", "maxillary canine", "mandibular canine", "maxillary first", "maxillary second", "maxillary third", "mandibular first", "mandibular second", "mandibular third"))


# Exact canonical Z-Anatomy skull bone names (all 22 adult human skull bones = 14 anatomical bone types)
EXACT_SKULL_BONES = {
    "Frontal bone": "frontal",
    "Parietal bone.l": "parietal",
    "Parietal bone.r": "parietal",
    "Temporal bone.l": "temporal",
    "Temporal bone.r": "temporal",
    "Occipital bone": "occipital",
    "Sphenoid bone": "sphenoid",
    "Ethmoid bone": "ethmoid",
    "Nasal bone.l": "nasal",
    "Nasal bone.r": "nasal",
    "Zygomatic bone.l": "zygomatic",
    "Zygomatic bone.r": "zygomatic",
    "Maxilla.l": "maxilla",
    "Maxilla.r": "maxilla",
    "Mandible": "mandible",
    "Lacrimal bone.l": "lacrimal",
    "Lacrimal bone.r": "lacrimal",
    "Palatine bone.l": "palatine",
    "Palatine bone.r": "palatine",
    "Vomer": "vomer",
    "Inferior nasal concha bone.l": "inferior_nasal_concha",
    "Inferior nasal concha bone.r": "inferior_nasal_concha",
}


def is_skull_bone_mesh(obj, include_teeth=True, include_hyoid=False, include_ossicles=False):
    if obj.type != "MESH" or obj.data is None or len(obj.data.vertices) < 10:
        return None

    name_clean = obj.name.strip()
    # Hard exclude Z-Anatomy annotation/label/landmark objects (.j, .i, .g, etc.)
    if name_clean.endswith((".j", ".i", ".g", ".t")):
        return None
    if mesh_tri_count(obj) < 20:
        return None

    # Exact match for the 22 canonical skull bones
    if name_clean in EXACT_SKULL_BONES:
        return EXACT_SKULL_BONES[name_clean]

    name_l = normalize_name(name_clean).lower()
    cols_joined = " | ".join(c.lower() for c in get_collection_path(obj))
    if any(bad in cols_joined for bad in ("label", "text", "region", "joint", "ligament", "muscle", "artery", "arteries", "vein", "veins", "nerve", "nerves", "lymph", "viscer", "organ", "skin", "fascia", "surface", "cross")):
        return None

    if include_teeth and ("cranium" in cols_joined or "head" in cols_joined or "teeth" in cols_joined or "dente" in cols_joined):
        if any(k in name_l for k in ("incisor", "canine", "premolar", "molar", "wisdom tooth")):
            if not any(b in name_l for b in ("arch", "socket", "alveol", "nerve", "artery", "vein", "ligament", "pulp", "gingiv", "papilla", "root", "crown", "neck", "margin", "surface", "border", "canal", "foramen", "fossa", "muscle", "gland", "duct", "lymph", "bone", "suture", "joint", "eminence")):
                if "teeth" in cols_joined or "mandible" in cols_joined or "maxilla" in cols_joined:
                    return "teeth"

    if include_hyoid and name_clean == "Hyoid bone":
        return "hyoid"

    if include_ossicles and name_clean in ("Malleus.l", "Malleus.r", "Incus.l", "Incus.r", "Stapes.l", "Stapes.r"):
        return "ossicles"

    return None


def make_ivory_material(name="Mat_SkullBone", base_color=(0.86, 0.82, 0.72, 1.0), roughness=0.58):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    bsdf = None
    for n in nodes:
        if n.type == "BSDF_PRINCIPLED":
            bsdf = n
            break
    if bsdf is None:
        bsdf = nodes.new("ShaderNodeBsdfPrincipled")
    bsdf.inputs["Base Color"].default_value = base_color
    if "Roughness" in bsdf.inputs:
        bsdf.inputs["Roughness"].default_value = roughness
    if "Metallic" in bsdf.inputs:
        bsdf.inputs["Metallic"].default_value = 0.0
    if "Specular IOR Level" in bsdf.inputs:
        bsdf.inputs["Specular IOR Level"].default_value = 0.35
    return mat


def get_or_create_collection(name, parent=None):
    col = bpy.data.collections.get(name)
    if col is None:
        col = bpy.data.collections.new(name)
        if parent is None:
            bpy.context.scene.collection.children.link(col)
        else:
            parent.children.link(col)
    return col


def run_process(args):
    # Ensure directories exist
    for p in (args.working_blend, args.optimized_blend, args.export_fbx, args.report_json):
        os.makedirs(os.path.dirname(os.path.abspath(p)), exist_ok=True)

    # First pass: locate skull meshes using strict matching
    selected = []
    category_map = defaultdict(list)
    skipped_log = []

    for obj in list(bpy.data.objects):
        if obj.type != "MESH":
            continue
        cat = is_skull_bone_mesh(
            obj,
            include_teeth=args.include_teeth,
            include_hyoid=args.include_hyoid,
            include_ossicles=args.include_ossicles,
        )
        if cat is not None:
            selected.append((obj, cat))
            category_map[cat].append(obj.name)

    if not selected:
        raise RuntimeError("No skull bone meshes matched! Inspect z_anatomy_inventory.json first.")

    # Verify duplicate object names or unexpected giant/tiny meshes
    print(f"[INFO] Selected {len(selected)} skull-related mesh objects:")
    for cat in sorted(category_map):
        print(f"  - {cat}: {len(category_map[cat])} -> {category_map[cat][:6]}")

    # Record missing target structures
    missing_structures = [k for k in TARGET_STRUCTURES if k not in category_map]

    # Duplicate mesh data safely into a clean working scene/collection
    selected_set = {o for o, _ in selected}
    orig_tris = sum(mesh_tri_count(o) for o in selected_set)

    # Make sure all selected objects are visible & selectable before duplicating/applying
    bpy.ops.object.select_all(action="DESELECT")

    # Unhide view layers for safe processing
    for col in bpy.data.collections:
        col.hide_viewport = False
        col.hide_select = False

    # Create clean collection hierarchy and link only selected skull bones
    root_col = bpy.data.collections.new("HumanSkull")
    bpy.context.scene.collection.children.link(root_col)
    sub_cols = {
        "Neurocranium": bpy.data.collections.new("Neurocranium"),
        "Viscerocranium": bpy.data.collections.new("Viscerocranium"),
        "Teeth": bpy.data.collections.new("Teeth"),
        "Other": bpy.data.collections.new("Other"),
    }
    for sc in sub_cols.values():
        root_col.children.link(sc)

    NEURO_CATS = {"frontal", "parietal", "temporal", "occipital", "sphenoid", "ethmoid"}
    VISCERO_CATS = {"nasal", "zygomatic", "maxilla", "mandible", "lacrimal", "palatine", "vomer", "inferior_nasal_concha"}

    # Remove all non-selected objects in ONE fast batch call (avoids O(N^2) depsgraph rebuilds)
    to_remove = [o for o in bpy.data.objects if o not in selected_set]
    print(f"[INFO] Batch-removing {len(to_remove)} non-skull objects...", flush=True)
    if to_remove:
        bpy.data.batch_remove(to_remove)

    # Remove old collections in one batch call after relinking bone objects
    keep_cols = {root_col, *sub_cols.values(), bpy.context.scene.collection}
    old_cols = [c for c in bpy.data.collections if c not in keep_cols]

    bone_objs = []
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
        if cat in NEURO_CATS:
            sub_cols["Neurocranium"].objects.link(obj)
        elif cat in VISCERO_CATS:
            sub_cols["Viscerocranium"].objects.link(obj)
        elif cat == "teeth":
            sub_cols["Teeth"].objects.link(obj)
        else:
            sub_cols["Other"].objects.link(obj)
        obj["anatocards_category"] = cat
        bone_objs.append(obj)

    print(f"[INFO] Batch-removing {len(old_cols)} unused collections...", flush=True)
    if old_cols:
        bpy.data.batch_remove(old_cols)

    # Center skull horizontally & base at Z=0 (in Blender Z-up) while preserving relative bone positions
    bpy.context.view_layer.update()
    bmin, bmax = world_bbox(bone_objs)
    center = (bmin + bmax) * 0.5
    size = bmax - bmin
    offset = Vector((-center.x, -center.y, -center.z))

    # Normalize scale if skull height is unrealistic (e.g. millimeters vs meters)
    # Typical human adult skull height ~ 0.20 - 0.25 m
    scale_factor = 1.0
    max_dim = max(size.x, size.y, size.z)
    if max_dim > 2.0:
        scale_factor = 0.22 / max_dim
    elif max_dim < 0.05 and max_dim > 0.0:
        scale_factor = 0.22 / max_dim

    for obj in bone_objs:
        mw = obj.matrix_world.copy()
        # Translate to center then scale around origin
        mw.translation = (mw.translation + offset) * scale_factor
        if abs(scale_factor - 1.0) > 1e-6:
            obj.matrix_world = mw
            obj.scale = obj.scale * scale_factor
        else:
            obj.matrix_world = mw

    bpy.context.view_layer.update()

    # Apply transforms cleanly (location kept via origin-to-geometry for exploded view & individual pivots!)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in bone_objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = bone_objs[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

    # Set each bone's origin to its geometry center (preserves exact world vertices & makes exploded view/pivots natural!)
    bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")

    # Inspect topology & recalculate outward normals
    topo_stats = {}
    for obj in bone_objs:
        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.mesh.normals_make_consistent(inside=False)
        bpy.ops.object.mode_set(mode="OBJECT")
        # Smooth shading for organic bone surfaces
        for poly in obj.data.polygons:
            poly.use_smooth = True
        topo_stats[obj.name] = {
            "category": obj.get("anatocards_category", "unknown"),
            "orig_tris": mesh_tri_count(obj),
            "verts": len(obj.data.vertices),
        }

    # Assign clean reusable materials (ivory bone + slightly whiter enamel for teeth)
    mat_bone = make_ivory_material("Mat_SkullBone", (0.85, 0.80, 0.69, 1.0), 0.56)
    mat_teeth = make_ivory_material("Mat_SkullTeeth", (0.93, 0.91, 0.84, 1.0), 0.34)
    for obj in bone_objs:
        obj.data.materials.clear()
        if obj.get("anatocards_category") == "teeth":
            obj.data.materials.append(mat_teeth)
        else:
            obj.data.materials.append(mat_bone)

    # Remove fake users on unused data so WorkingFiles/OptimizedModels stay compact and clean
    used_meshes = {o.data for o in bone_objs if o.data is not None}
    used_mats = {mat_bone, mat_teeth}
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
    try:
        bpy.ops.outliner.orphans_purge(do_local_ids=True, do_linked_ids=True, do_recursive=True)
    except Exception:
        pass

    # Save WorkingFiles/HumanSkull.blend (un-decimated source-clean copy)
    bpy.ops.wm.save_as_mainfile(filepath=args.working_blend)
    print(f"[INFO] Saved working file: {args.working_blend}")

    # Optimize polygon count only if exceeding target budget
    total_before = sum(mesh_tri_count(o) for o in bone_objs)
    decimate_ratio = 1.0
    if total_before > args.max_total_tris and total_before > 0:
        # Mild safety floor so thin fragile bones (lacrimal/vomer/ethmoid) remain anatomically accurate
        target_ratio = max(0.18, args.max_total_tris / float(total_before))
        decimate_ratio = target_ratio
        print(f"[INFO] Total tris {total_before} > {args.max_total_tris}. Applying proportional decimation ratio={target_ratio:.3f}")
        for obj in bone_objs:
            tris = mesh_tri_count(obj)
            # Keep small/thin bones mostly intact (below 1200 tris don't aggressively decimate)
            if tris < 1200:
                continue
            ratio = max(0.25, target_ratio) if obj.get("anatocards_category") in ("ethmoid", "lacrimal", "palatine", "vomer", "inferior_nasal_concha", "nasal") else target_ratio
            mod = obj.modifiers.new(name="QuestDecimate", type="DECIMATE")
            mod.decimate_type = "COLLAPSE"
            mod.ratio = ratio
            mod.use_collapse_triangulate = False
            bpy.ops.object.select_all(action="DESELECT")
            obj.select_set(True)
            bpy.context.view_layer.objects.active = obj
            bpy.ops.object.modifier_apply(modifier=mod.name)

    total_after = sum(mesh_tri_count(o) for o in bone_objs)
    for obj in bone_objs:
        topo_stats[obj.name]["final_tris"] = mesh_tri_count(obj)
        topo_stats[obj.name]["final_verts"] = len(obj.data.vertices)
        topo_stats[obj.name]["world_center_blender"] = [round(float(v), 5) for v in obj.location]
        topo_stats[obj.name]["dimensions_m"] = [round(float(v), 5) for v in obj.dimensions]

    # Save OptimizedModels/HumanSkull_Optimized.blend
    bpy.ops.wm.save_as_mainfile(filepath=args.optimized_blend)
    print(f"[INFO] Saved optimized file: {args.optimized_blend}")

    # Export Unity-compatible FBX (preserve individual bone objects and hierarchy!)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in bone_objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = bone_objs[0]

    bpy.ops.export_scene.fbx(
        filepath=args.export_fbx,
        use_selection=True,
        object_types={"MESH"},
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        bake_anim=False,
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        path_mode="AUTO",
        embed_textures=False,
    )
    print(f"[INFO] Exported Unity FBX: {args.export_fbx}")

    final_bmin, final_bmax = world_bbox(bone_objs)
    fbx_size = os.path.getsize(args.export_fbx) if os.path.exists(args.export_fbx) else 0
    work_size = os.path.getsize(args.working_blend) if os.path.exists(args.working_blend) else 0
    opt_size = os.path.getsize(args.optimized_blend) if os.path.exists(args.optimized_blend) else 0

    report = {
        "blender_version": bpy.app.version_string,
        "source_file": bpy.data.filepath,
        "working_blend": args.working_blend,
        "working_blend_bytes": work_size,
        "optimized_blend": args.optimized_blend,
        "optimized_blend_bytes": opt_size,
        "export_fbx": args.export_fbx,
        "export_fbx_bytes": fbx_size,
        "object_count": len(bone_objs),
        "mesh_count": len([o for o in bone_objs if o.type == "MESH"]),
        "material_count": len(bpy.data.materials),
        "original_total_tris": orig_tris,
        "working_total_tris": total_before,
        "final_total_tris": total_after,
        "decimate_ratio_applied": round(decimate_ratio, 4),
        "scale_factor_applied": round(scale_factor, 6),
        "raw_dimensions_m": [round(float(v), 5) for v in size],
        "final_bbox_min_blender": [round(float(v), 5) for v in final_bmin],
        "final_bbox_max_blender": [round(float(v), 5) for v in final_bmax],
        "categories_present": {k: sorted(v) for k, v in sorted(category_map.items())},
        "missing_target_structures": missing_structures,
        "bones": [
            {"name": k, **v} for k, v in sorted(topo_stats.items(), key=lambda x: (x[1]["category"], x[0]))
        ],
    }

    with open(args.report_json, "w", encoding="utf-8") as f:
        json.dump(report, f, indent=2)
    print(f"[INFO] Wrote processing report: {args.report_json}")
    print(f"[INFO] Final: {len(bone_objs)} bones | {total_before} -> {total_after} tris | FBX {fbx_size/1024/1024:.2f} MB")
    if missing_structures:
        print(f"[WARN] Missing target structures: {missing_structures}")


def main():
    args = parse_args()
    if args.mode == "inspect":
        run_inspect(args)
    else:
        run_process(args)


if __name__ == "__main__":
    main()
