"""
VisionCards XR — Procedural Blender Builder for Module 4: Solar System (VC-004)
Creates a lightweight, visually crisp, schematic-scale Solar System model where every
celestial body and ring system is an individually selectable mesh:
  - Solar_Sun
  - Solar_Mercury
  - Solar_Venus
  - Solar_Earth
  - Solar_Mars
  - Solar_AsteroidBelt (lightweight merged ring of rocky polyhedra)
  - Solar_Jupiter
  - Solar_Saturn + Solar_SaturnRings
  - Solar_Uranus + Solar_UranusRings
  - Solar_Neptune

Note: Sizes and orbital distances are strictly SCHEMATIC for tabletop/XR viewing.
"""

import json
import math
import os
import random
import bmesh
import bpy
from mathutils import Vector

BASE = r"D:\VisionCards-XR"
WORK_BLEND = os.path.join(BASE, r"BlenderAssets\WorkingFiles\SolarSystem.blend")
EXPORT_FBX = os.path.join(BASE, r"BlenderAssets\Exports\SolarSystem.fbx")
REPORT_JSON = os.path.join(BASE, r"BlenderAssets\Scripts\solar_system_processing_report.json")
PREVIEW_PNG = os.path.join(BASE, r"Tests\solar_system_blender_preview.png")

for d in (os.path.dirname(WORK_BLEND), os.path.dirname(EXPORT_FBX), os.path.dirname(REPORT_JSON), os.path.dirname(PREVIEW_PNG)):
    os.makedirs(d, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name, color, roughness=0.65, metallic=0.0, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.new(name=name)
    if hasattr(mat, "use_nodes"):
        mat.use_nodes = True
    bsdf = next((n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*color, 1.0)
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
        if emission and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat


def make_sphere(name, radius, loc_xy, mat, segs=24, rings=16):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=radius)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = Vector((loc_xy[0], loc_xy[1], 0.0))
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def make_flat_ring(name, inner_r, outer_r, loc_xy, mat, segs=48, tilt_deg=0.0):
    bm = bmesh.new()
    verts_in = []
    verts_out = []
    for i in range(segs):
        a = 2.0 * math.pi * i / segs
        verts_in.append(bm.verts.new(Vector((inner_r * math.cos(a), inner_r * math.sin(a), 0.0005))))
        verts_out.append(bm.verts.new(Vector((outer_r * math.cos(a), outer_r * math.sin(a), 0.0005))))
        verts_in.append(bm.verts.new(Vector((inner_r * math.cos(a), inner_r * math.sin(a), -0.0005))))
        verts_out.append(bm.verts.new(Vector((outer_r * math.cos(a), outer_r * math.sin(a), -0.0005))))
    for i in range(segs):
        ni = (i + 1) % segs
        # top & bottom faces
        bm.faces.new((verts_in[2 * i], verts_out[2 * i], verts_out[2 * ni], verts_in[2 * ni]))
        bm.faces.new((verts_in[2 * ni + 1], verts_out[2 * ni + 1], verts_out[2 * i + 1], verts_in[2 * i + 1]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = Vector((loc_xy[0], loc_xy[1], 0.0))
    obj.rotation_euler = (math.radians(tilt_deg), 0.0, 0.0)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def make_asteroid_belt(name, r_min, r_max, count, mat):
    rng = random.Random(42)
    bm = bmesh.new()
    for _ in range(count):
        ang = rng.uniform(0.0, 2.0 * math.pi)
        rad = rng.uniform(r_min, r_max)
        z = rng.uniform(-0.0035, 0.0035)
        sz = rng.uniform(0.0014, 0.0032)
        res = bmesh.ops.create_icosphere(bm, subdivisions=1, radius=sz)
        offset = Vector((rad * math.cos(ang), rad * math.sin(ang), z))
        bmesh.ops.translate(bm, vec=offset, verts=res["verts"])
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def tri_count(obj):
    return sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)


def render_preview(out_png):
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.render.use_freestyle = False
    scene.render.resolution_x = 800
    scene.render.resolution_y = 540
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = out_png
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "MATERIAL"
    scene.world = bpy.data.worlds.new("Space")
    scene.world.color = (0.025, 0.04, 0.08)

    cd = bpy.data.cameras.new("Cam")
    cd.lens = 45
    cam = bpy.data.objects.new("Cam", cd)
    scene.collection.objects.link(cam)
    scene.camera = cam
    cam.location = Vector((0.0, -0.46, 0.28))
    cam.rotation_euler = (Vector((0.0, 0.0, 0.0)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    bpy.ops.render.render(write_still=True)


def main():
    clear_scene()

    # Schematic tabletop layout (total diameter ~ 0.44 m)
    specs = [
        ("Solar_Sun", 0.036, (0.0, 0.0), (1.0, 0.78, 0.24), (1.0, 0.68, 0.14), 1.4),
        ("Solar_Mercury", 0.006, (0.056, 0.012), (0.64, 0.62, 0.58), None, 0.0),
        ("Solar_Venus", 0.009, (-0.072, 0.036), (0.88, 0.70, 0.44), None, 0.0),
        ("Solar_Earth", 0.010, (0.084, -0.052), (0.20, 0.52, 0.86), None, 0.0),
        ("Solar_Mars", 0.008, (-0.098, -0.058), (0.80, 0.34, 0.22), None, 0.0),
        ("Solar_Jupiter", 0.024, (0.145, 0.035), (0.82, 0.66, 0.48), None, 0.0),
        ("Solar_Saturn", 0.020, (-0.172, -0.028), (0.88, 0.78, 0.56), None, 0.0),
        ("Solar_Uranus", 0.013, (0.188, -0.085), (0.48, 0.82, 0.88), None, 0.0),
        ("Solar_Neptune", 0.0125, (-0.195, 0.095), (0.22, 0.42, 0.88), None, 0.0),
    ]

    objs = []
    for name, r, xy, col, em, ems in specs:
        m = make_mat(f"Mat_{name}", col, roughness=0.55 if not em else 0.3, emission=em, emission_strength=ems)
        objs.append(make_sphere(name, r, xy, m, segs=28 if r > 0.015 else 20, rings=18 if r > 0.015 else 14))

    mat_saturn_ring = make_mat("Mat_SaturnRings", (0.86, 0.78, 0.62), roughness=0.65)
    objs.append(make_flat_ring("Solar_SaturnRings", 0.026, 0.044, (-0.172, -0.028), mat_saturn_ring, segs=48, tilt_deg=26.7))

    mat_uranus_ring = make_mat("Mat_UranusRings", (0.62, 0.86, 0.90), roughness=0.6)
    objs.append(make_flat_ring("Solar_UranusRings", 0.018, 0.024, (0.188, -0.085), mat_uranus_ring, segs=36, tilt_deg=82.0))

    mat_belt = make_mat("Mat_AsteroidBelt", (0.56, 0.52, 0.48), roughness=0.88)
    objs.append(make_asteroid_belt("Solar_AsteroidBelt", 0.118, 0.130, 64, mat_belt))

    bpy.ops.wm.save_as_mainfile(filepath=WORK_BLEND)
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(
        filepath=EXPORT_FBX,
        use_selection=True,
        object_types={"MESH"},
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        bake_anim=False,
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        embed_textures=False,
    )

    render_preview(PREVIEW_PNG)
    rep = {
        "model": "SolarSystem",
        "cardId": "VC-004",
        "moduleId": "solar-system",
        "blender_version": bpy.app.version_string,
        "source": "Procedural educational model authored in Blender Python (CC0 / team-authored)",
        "schematicScaleNote": "Planet diameters, orbital radii, and speeds are strictly schematic for tabletop XR visibility (not to scale).",
        "object_count": len(objs),
        "material_count": len(bpy.data.materials),
        "total_tris": sum(tri_count(o) for o in objs),
        "fbx_bytes": os.path.getsize(EXPORT_FBX),
        "objects": [{"name": o.name, "tris": tri_count(o)} for o in objs],
    }
    with open(REPORT_JSON, "w", encoding="utf-8") as f:
        json.dump(rep, f, indent=2)
    print(f"[SOLAR] DONE: {len(objs)} meshes | {rep['total_tris']} tris | FBX {rep['fbx_bytes']/1024:.1f} KB")


if __name__ == "__main__":
    main()
