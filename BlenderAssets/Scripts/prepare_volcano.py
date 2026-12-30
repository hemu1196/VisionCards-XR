"""
VisionCards XR — Procedural Blender Builder for Module 5: Volcano (VC-005)
Creates an educational half-cutaway stratovolcano with clean, non-overlapping components:
  - Volcano_Cone          (exterior volcanic mountain shell, half cutaway facing -Y)
  - Volcano_Strata        (alternating internal rock/ash deposit band along cut face)
  - Volcano_Base          (bedrock cross-section slab)
  - Volcano_MagmaChamber  (bulbous underground magma reservoir embedded inside base)
  - Volcano_Conduit       (main vertical magma pipe rising to crater)
  - Volcano_SideVent      (branching secondary lateral vent exiting left flank)
  - Volcano_Crater        (half-cutaway rimmed summit crater bowl)
  - Volcano_LavaFlow      (sculpted lava stream hugging right exterior slope)
"""

import json
import math
import os
import bmesh
import bpy
from mathutils import Vector

BASE = r"D:\VisionCards-XR"
WORK_BLEND = os.path.join(BASE, r"BlenderAssets\WorkingFiles\Volcano.blend")
EXPORT_FBX = os.path.join(BASE, r"BlenderAssets\Exports\Volcano.fbx")
REPORT_JSON = os.path.join(BASE, r"BlenderAssets\Scripts\volcano_processing_report.json")
PREVIEW_PNG = os.path.join(BASE, r"Tests\volcano_blender_preview.png")

for d in (os.path.dirname(WORK_BLEND), os.path.dirname(EXPORT_FBX), os.path.dirname(REPORT_JSON), os.path.dirname(PREVIEW_PNG)):
    os.makedirs(d, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name, color, roughness=0.72, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.new(name=name)
    bsdf = next((n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (*color, 1.0)
        bsdf.inputs["Roughness"].default_value = roughness
        if emission and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat


def cone_radius(t, r_bot=0.135, r_top=0.024):
    return r_bot * ((1.0 - t) ** 1.15) + r_top * t


def make_half_cone(name, mat, r_bot=0.135, r_top=0.024, z_bot=0.048, z_top=0.185, y_offset=0.0, segs=36, ridge_amp=0.035):
    """Watertight back-half stratovolcano cone cutaway (flat face at y=y_offset facing -Y)."""
    bm = bmesh.new()
    rings = 12
    outer = []
    for ir in range(rings + 1):
        t = ir / rings
        rad = cone_radius(t, r_bot, r_top)
        z = z_bot + (z_top - z_bot) * t
        row = []
        for isg in range(segs + 1):
            ang = math.pi * (isg / segs)
            ridge = 1.0 + ridge_amp * math.sin(ang * 5.0 + t * 2.0) * (1.0 - t)
            # Taper ridge to zero right at the cutaway seam for a clean flat slice
            edge_fade = math.sin(ang)
            ridge_r = rad * (1.0 + (ridge - 1.0) * edge_fade)
            row.append(bm.verts.new(Vector((ridge_r * math.cos(ang), y_offset + ridge_r * math.sin(ang), z))))
        outer.append(row)

    for ir in range(rings):
        for isg in range(segs):
            bm.faces.new((outer[ir][isg], outer[ir][isg + 1], outer[ir + 1][isg + 1], outer[ir + 1][isg]))

    spine = [bm.verts.new(Vector((0.0, y_offset, z_bot + (z_top - z_bot) * (ir / rings)))) for ir in range(rings + 1)]
    for ir in range(rings):
        bm.faces.new((spine[ir], outer[ir][0], outer[ir + 1][0], spine[ir + 1]))
        bm.faces.new((outer[ir][segs], spine[ir], spine[ir + 1], outer[ir + 1][segs]))

    for isg in range(segs):
        bm.faces.new((spine[0], outer[0][isg + 1], outer[0][isg]))
        bm.faces.new((spine[rings], outer[rings][isg], outer[rings][isg + 1]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def make_strata_wedges(name, mat, z_bot=0.048, z_top=0.185):
    """Layered strata bands nestled flush on the front cutaway plane so alternating deposits read clearly."""
    bm = bmesh.new()
    bands = [
        (0.06, 0.16),
        (0.28, 0.39),
        (0.51, 0.62),
        (0.73, 0.83),
    ]
    y_front = -0.0018
    y_back = 0.004
    for t0, t1 in bands:
        z0 = z_bot + (z_top - z_bot) * t0
        z1 = z_bot + (z_top - z_bot) * t1
        r0 = cone_radius(t0) * 0.96
        r1 = cone_radius(t1) * 0.96
        for side in (-1.0, 1.0):
            # Inner edge stays outside the central conduit radius
            ri0 = 0.0125
            ri1 = 0.0118
            # Slight downward arch at outer slope mimics layered tephra/lava beds
            pts_f = [
                Vector((side * ri0, y_front, z0 + 0.002)),
                Vector((side * r0, y_front, z0 - 0.003)),
                Vector((side * r1, y_front, z1 - 0.003)),
                Vector((side * ri1, y_front, z1 + 0.002)),
            ]
            pts_b = [Vector((p.x, y_back, p.z)) for p in pts_f]
            vf = [bm.verts.new(p) for p in pts_f]
            vb = [bm.verts.new(p) for p in pts_b]
            if side > 0:
                bm.faces.new((vf[0], vf[1], vf[2], vf[3]))
                bm.faces.new((vb[3], vb[2], vb[1], vb[0]))
            else:
                bm.faces.new((vf[3], vf[2], vf[1], vf[0]))
                bm.faces.new((vb[0], vb[1], vb[2], vb[3]))
            for i in range(4):
                ni = (i + 1) % 4
                bm.faces.new((vf[i], vb[i], vb[ni], vf[ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def make_cylinder_segment(name, p0, p1, r0, r1, mat, segs=20):
    bm = bmesh.new()
    v = p1 - p0
    length = v.length
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r0, radius2=r1, depth=length)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = (p0 + p1) * 0.5
    if length > 1e-5:
        obj.rotation_euler = v.normalized().to_track_quat("Z", "Y").to_euler()
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def make_half_ellipsoid(name, center, scale_xyz, mat):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=16, radius=1.0)
    bmesh.ops.scale(bm, vec=scale_xyz, verts=bm.verts)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def make_box(name, center, size_xyz, mat):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    bmesh.ops.scale(bm, vec=size_xyz, verts=bm.verts)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def make_half_crater_rim(name, center, r_in, r_out, height, mat, segs=24):
    bm = bmesh.new()
    bot_in, bot_out, top_in, top_out = [], [], [], []
    for i in range(segs + 1):
        a = math.pi * (i / segs)
        bot_in.append(bm.verts.new(Vector((r_in * math.cos(a), r_in * math.sin(a), 0.0))))
        bot_out.append(bm.verts.new(Vector((r_out * math.cos(a), r_out * math.sin(a), 0.0))))
        top_in.append(bm.verts.new(Vector((r_in * 1.12 * math.cos(a), r_in * 1.12 * math.sin(a), height))))
        top_out.append(bm.verts.new(Vector((r_out * 0.94 * math.cos(a), r_out * 0.94 * math.sin(a), height))))
    for i in range(segs):
        bm.faces.new((bot_out[i], bot_out[i + 1], top_out[i + 1], top_out[i]))
        bm.faces.new((top_in[i], top_in[i + 1], bot_in[i + 1], bot_in[i]))
        bm.faces.new((top_out[i], top_out[i + 1], top_in[i + 1], top_in[i]))
        bm.faces.new((bot_in[i], bot_in[i + 1], bot_out[i + 1], bot_out[i]))
    # Cap both cut ends
    bm.faces.new((bot_in[0], bot_out[0], top_out[0], top_in[0]))
    bm.faces.new((bot_out[segs], bot_in[segs], top_in[segs], top_out[segs]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def make_slope_lava_flow(name, mat, z_bot=0.048, z_top=0.185):
    """Sculpted molten lava stream hugging the right exterior mountain slope (NOT crossing the cut face)."""
    bm = bmesh.new()
    steps = 16
    ang_base = 0.28  # radians into +Y on the right exterior slope
    rings = []
    for i in range(steps + 1):
        u = i / steps  # 0 at crater lip -> 1 at base apron
        t = 1.0 - u
        z = z_bot + (z_top - z_bot) * t
        rad = cone_radius(t) + 0.0045
        if u < 0.08:
            z += 0.008 * (1.0 - u / 0.08)
        # Gentle organic meander along slope angle
        ang = ang_base + 0.14 * math.sin(u * math.pi * 2.2)
        half_w_ang = (0.085 + 0.085 * u) * (1.0 - 0.15 * (u ** 3))
        thick = 0.005 + 0.003 * math.sin(u * math.pi)
        row = []
        for s_ang, s_r in [
            (-half_w_ang, -0.003),
            (-half_w_ang * 0.55, thick),
            (half_w_ang * 0.55, thick),
            (half_w_ang, -0.003),
        ]:
            a = max(0.03, ang + s_ang)
            rr = rad + s_r
            row.append(bm.verts.new(Vector((rr * math.cos(a), rr * math.sin(a), z))))
        rings.append(row)

    for i in range(steps):
        for j in range(3):
            bm.faces.new((rings[i][j], rings[i][j + 1], rings[i + 1][j + 1], rings[i + 1][j]))
        bm.faces.new((rings[i][3], rings[i][0], rings[i + 1][0], rings[i + 1][3]))
    # Cap start and end
    bm.faces.new((rings[0][3], rings[0][2], rings[0][1], rings[0][0]))
    bm.faces.new((rings[steps][0], rings[steps][1], rings[steps][2], rings[steps][3]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def tri_count(obj):
    return sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)


def render_preview(out_png):
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.render.use_freestyle = False
    scene.render.resolution_x = 800
    scene.render.resolution_y = 640
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = out_png
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "MATERIAL"
    scene.display.shading.show_cavity = True
    scene.world = bpy.data.worlds.new("W")
    scene.world.color = (0.043, 0.071, 0.125)
    cd = bpy.data.cameras.new("Cam")
    cd.lens = 45
    cam = bpy.data.objects.new("Cam", cd)
    scene.collection.objects.link(cam)
    scene.camera = cam
    cam.location = Vector((0.12, -0.44, 0.18))
    cam.rotation_euler = (Vector((0.0, 0.0, 0.095)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    bpy.ops.render.render(write_still=True)


def main():
    clear_scene()

    mat_rock = make_mat("Mat_Volcano_Cone", (0.28, 0.25, 0.23), roughness=0.88)
    mat_strata = make_mat("Mat_Volcano_Strata", (0.50, 0.36, 0.26), roughness=0.84)
    mat_base = make_mat("Mat_Volcano_Base", (0.20, 0.19, 0.18), roughness=0.92)
    mat_magma = make_mat("Mat_Volcano_Magma", (0.98, 0.30, 0.06), roughness=0.28, emission=(1.0, 0.32, 0.04), emission_strength=1.2)
    mat_lava = make_mat("Mat_Volcano_Lava", (1.0, 0.45, 0.08), roughness=0.25, emission=(1.0, 0.42, 0.06), emission_strength=1.0)
    mat_crater = make_mat("Mat_Volcano_Crater", (0.36, 0.22, 0.17), roughness=0.80)

    # Calculate exact slope exit point for the left secondary vent
    t_side = (0.114 - 0.048) / (0.185 - 0.048)
    r_side = cone_radius(t_side)

    objs = [
        make_half_cone("Volcano_Cone", mat_rock, r_bot=0.135, r_top=0.024, z_bot=0.048, z_top=0.185),
        make_strata_wedges("Volcano_Strata", mat_strata, z_bot=0.048, z_top=0.185),
        make_box("Volcano_Base", Vector((0.0, 0.072, 0.024)), Vector((0.30, 0.144, 0.048)), mat_base),
        make_half_ellipsoid("Volcano_MagmaChamber", Vector((0.0, -0.002, 0.024)), Vector((0.056, 0.022, 0.022)), mat_magma),
        make_cylinder_segment("Volcano_Conduit", Vector((0.0, -0.003, 0.036)), Vector((0.0, -0.003, 0.186)), 0.011, 0.0095, mat_magma),
        make_cylinder_segment("Volcano_SideVent", Vector((-0.006, -0.003, 0.082)), Vector((-r_side - 0.002, -0.002, 0.114)), 0.0055, 0.0042, mat_magma),
        make_half_crater_rim("Volcano_Crater", Vector((0.0, 0.0, 0.183)), 0.012, 0.026, 0.013, mat_crater),
        make_slope_lava_flow("Volcano_LavaFlow", mat_lava, z_bot=0.048, z_top=0.185),
    ]

    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")

    bpy.ops.wm.save_as_mainfile(filepath=WORK_BLEND)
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
        "model": "Volcano",
        "cardId": "VC-005",
        "moduleId": "volcano",
        "blender_version": bpy.app.version_string,
        "source": "Procedural educational model authored in Blender Python (CC0 / team-authored)",
        "object_count": len(objs),
        "material_count": len(bpy.data.materials),
        "total_tris": sum(tri_count(o) for o in objs),
        "fbx_bytes": os.path.getsize(EXPORT_FBX),
        "objects": [{"name": o.name, "tris": tri_count(o)} for o in objs],
    }
    with open(REPORT_JSON, "w", encoding="utf-8") as f:
        json.dump(rep, f, indent=2)
    print(f"[VOLCANO] DONE: {len(objs)} meshes | {rep['total_tris']} tris | FBX {rep['fbx_bytes']/1024:.1f} KB")


if __name__ == "__main__":
    main()
