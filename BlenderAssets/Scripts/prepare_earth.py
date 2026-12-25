"""
VisionCards XR — Procedural Blender Builder for Module 3: Earth's Internal Structure (VC-003)
Builds a scientifically informed, watertight quarter-cutaway globe with individually selectable
concentric layers (clearly labeled schematic thicknesses for education):
  - Earth_Oceanic_Crust      (outer r=0.100 m, inner r=0.095 m, ocean shell + subtle relief)
  - Earth_Continental_Crust  (outer r=0.1025 m, inner r=0.095 m, stylized continent caps)
  - Earth_Upper_Mantle       (outer r=0.095 m, inner r=0.076 m)
  - Earth_Lower_Mantle       (outer r=0.076 m, inner r=0.052 m)
  - Earth_Outer_Core         (outer r=0.052 m, inner r=0.024 m, liquid iron-nickel)
  - Earth_Inner_Core         (solid sphere r=0.024 m, solid iron-nickel)

Exports:
  - D:/VisionCards-XR/BlenderAssets/WorkingFiles/EarthStructure.blend
  - D:/VisionCards-XR/BlenderAssets/Exports/EarthStructure.fbx
  - D:/VisionCards-XR/BlenderAssets/Scripts/earth_processing_report.json
  - D:/VisionCards-XR/Tests/earth_blender_preview.png
"""

import json
import math
import os
import bmesh
import bpy
from mathutils import Vector

BASE = r"D:\VisionCards-XR"
WORK_BLEND = os.path.join(BASE, r"BlenderAssets\WorkingFiles\EarthStructure.blend")
EXPORT_FBX = os.path.join(BASE, r"BlenderAssets\Exports\EarthStructure.fbx")
REPORT_JSON = os.path.join(BASE, r"BlenderAssets\Scripts\earth_processing_report.json")
PREVIEW_PNG = os.path.join(BASE, r"Tests\earth_blender_preview.png")

for d in (os.path.dirname(WORK_BLEND), os.path.dirname(EXPORT_FBX), os.path.dirname(REPORT_JSON), os.path.dirname(PREVIEW_PNG)):
    os.makedirs(d, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name, color, roughness=0.5, metallic=0.0, emission=None, emission_strength=0.0):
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


def create_cutaway_shell(name, r_inner, r_outer, mat, seg_lon=48, seg_lat=28, theta_start=0.0, theta_end=1.5 * math.pi, phi_start=0.0, phi_end=math.pi):
    """
    Creates a watertight spherical shell covering longitude [theta_start, theta_end]
    and polar angle [phi_start, phi_end] (0 = +Z North Pole, pi = -Z South Pole).
    The missing quadrant theta in (1.5*pi, 2*pi) opens cleanly toward (+X, -Y) in Blender
    (which becomes (+X, +Z) / camera-front after FBX export orientation fix).
    """
    bm = bmesh.new()

    def sph(r, theta, phi):
        return Vector((
            r * math.sin(phi) * math.cos(theta),
            r * math.sin(phi) * math.sin(theta),
            r * math.cos(phi),
        ))

    def build_surface(r):
        grid = []
        for i in range(seg_lat + 1):
            phi = phi_start + (phi_end - phi_start) * (i / seg_lat)
            row = []
            for j in range(seg_lon + 1):
                th = theta_start + (theta_end - theta_start) * (j / seg_lon)
                row.append(bm.verts.new(sph(r, th, phi)))
            grid.append(row)
        return grid

    outer = build_surface(r_outer)
    inner = build_surface(r_inner) if r_inner > 0 else None

    for i in range(seg_lat):
        for j in range(seg_lon):
            bm.faces.new((outer[i][j], outer[i + 1][j], outer[i + 1][j + 1], outer[i][j + 1]))
            if inner is not None:
                bm.faces.new((inner[i][j], inner[i][j + 1], inner[i + 1][j + 1], inner[i + 1][j]))

    # Close cut walls at theta_start and theta_end
    if inner is not None:
        for i in range(seg_lat):
            bm.faces.new((outer[i][0], inner[i][0], inner[i + 1][0], outer[i + 1][0]))
            bm.faces.new((outer[i][seg_lon], outer[i + 1][seg_lon], inner[i + 1][seg_lon], inner[i][seg_lon]))
        # Close top/bottom caps if partial latitude
        if phi_start > 1e-4:
            for j in range(seg_lon):
                bm.faces.new((outer[0][j], outer[0][j + 1], inner[0][j + 1], inner[0][j]))
        if phi_end < math.pi - 1e-4:
            for j in range(seg_lon):
                bm.faces.new((outer[seg_lat][j], inner[seg_lat][j], inner[seg_lat][j + 1], outer[seg_lat][j + 1]))

    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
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


def create_solid_sphere(name, radius, mat, segs=36, rings=24):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=radius)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(mat)
    for p in obj.data.polygons:
        p.use_smooth = True
    return obj


def create_continent_patches(name, r_inner, r_outer, mat):
    """
    Creates stylized raised continental crust landmasses on the non-cutaway outer globe
    (keeps the front-right cutaway wedge clean and clearly distinguishable from oceanic crust).
    """
    # (lon_deg_start, lon_deg_end, lat_deg_start, lat_deg_end) — schematic continent footprints
    # Avoid cutaway wedge longitude 270..360 deg (1.5*pi .. 2*pi)
    patches = [
        (10, 62, 18, 62),    # Europe/W-Asia
        (68, 138, 14, 64),   # Asia
        (18, 62, -32, 16),   # Africa
        (112, 152, -38, -12),# Australia
        (188, 256, 18, 66),  # North America
        (216, 260, -48, 12), # South America
    ]
    bm = bmesh.new()

    def sph(r, theta, phi):
        return Vector((r * math.sin(phi) * math.cos(theta), r * math.sin(phi) * math.sin(theta), r * math.cos(phi)))

    for lon0, lon1, lat0, lat1 in patches:
        slon, slat = 12, 8
        t0, t1 = math.radians(lon0), math.radians(lon1)
        p0, p1 = math.radians(90 - lat1), math.radians(90 - lat0)
        outer = [[bm.verts.new(sph(r_outer, t0 + (t1 - t0) * j / slon, p0 + (p1 - p0) * i / slat)) for j in range(slon + 1)] for i in range(slat + 1)]
        inner = [[bm.verts.new(sph(r_inner, t0 + (t1 - t0) * j / slon, p0 + (p1 - p0) * i / slat)) for j in range(slon + 1)] for i in range(slat + 1)]
        for i in range(slat):
            for j in range(slon):
                bm.faces.new((outer[i][j], outer[i + 1][j], outer[i + 1][j + 1], outer[i][j + 1]))
                bm.faces.new((inner[i][j], inner[i][j + 1], inner[i + 1][j + 1], inner[i + 1][j]))
        for j in range(slon):
            bm.faces.new((outer[0][j], outer[0][j + 1], inner[0][j + 1], inner[0][j]))
            bm.faces.new((outer[slat][j], inner[slat][j], inner[slat][j + 1], outer[slat][j + 1]))
        for i in range(slat):
            bm.faces.new((outer[i][0], inner[i][0], inner[i + 1][0], outer[i + 1][0]))
            bm.faces.new((outer[i][slon], outer[i + 1][slon], inner[i + 1][slon], inner[i][slon]))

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
    scene.render.resolution_x = 640
    scene.render.resolution_y = 640
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = out_png
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "MATERIAL"
    scene.display.shading.show_cavity = True
    scene.world = bpy.data.worlds.new("W")
    scene.world.color = (0.043, 0.071, 0.125)

    cd = bpy.data.cameras.new("Cam")
    cd.lens = 50
    cam = bpy.data.objects.new("Cam", cd)
    scene.collection.objects.link(cam)
    scene.camera = cam
    # Look straight into the open (+X, -Y) cutaway wedge from upper front-right!
    cam.location = Vector((0.26, -0.26, 0.15))
    cam.rotation_euler = (Vector((0, 0, 0)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    bpy.ops.render.render(write_still=True)


def main():
    clear_scene()

    # Materials (natural educational palette)
    mat_ocean = make_mat("Mat_Earth_Ocean", (0.12, 0.38, 0.68), roughness=0.35)
    mat_land = make_mat("Mat_Earth_Continent", (0.28, 0.56, 0.28), roughness=0.72)
    mat_upper_mantle = make_mat("Mat_Earth_UpperMantle", (0.82, 0.30, 0.14), roughness=0.62)
    mat_lower_mantle = make_mat("Mat_Earth_LowerMantle", (0.68, 0.20, 0.12), roughness=0.65)
    mat_outer_core = make_mat("Mat_Earth_OuterCore", (0.96, 0.58, 0.12), roughness=0.32, emission=(0.95, 0.45, 0.06), emission_strength=0.45)
    mat_inner_core = make_mat("Mat_Earth_InnerCore", (1.00, 0.90, 0.48), roughness=0.25, emission=(1.0, 0.88, 0.38), emission_strength=0.8)

    # Open quarter wedge at theta in (1.5*pi, 2*pi) on upper hemisphere too (full vertical quarter wedge!)
    t0, t1 = 0.0, 1.5 * math.pi
    objs = [
        create_cutaway_shell("Earth_Oceanic_Crust", 0.095, 0.100, mat_ocean, seg_lon=48, seg_lat=28, theta_start=t0, theta_end=t1),
        create_continent_patches("Earth_Continental_Crust", 0.099, 0.1028, mat_land),
        create_cutaway_shell("Earth_Upper_Mantle", 0.075, 0.095, mat_upper_mantle, seg_lon=42, seg_lat=24, theta_start=t0, theta_end=t1),
        create_cutaway_shell("Earth_Lower_Mantle", 0.052, 0.075, mat_lower_mantle, seg_lon=36, seg_lat=22, theta_start=t0, theta_end=t1),
        create_cutaway_shell("Earth_Outer_Core", 0.024, 0.052, mat_outer_core, seg_lon=32, seg_lat=20, theta_start=t0, theta_end=t1),
        create_solid_sphere("Earth_Inner_Core", 0.024, mat_inner_core, segs=32, rings=20),
    ]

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

    report = {
        "model": "EarthStructure",
        "cardId": "VC-003",
        "moduleId": "earth",
        "blender_version": bpy.app.version_string,
        "source": "Procedural educational model authored in Blender Python (CC0 / team-authored)",
        "schematicScaleNote": "Layer thicknesses are schematic for classroom readability; not strictly proportional to Earth's 6,371 km radius (real crust is <1% of radius).",
        "object_count": len(objs),
        "material_count": len(bpy.data.materials),
        "total_tris": sum(tri_count(o) for o in objs),
        "fbx_bytes": os.path.getsize(EXPORT_FBX),
        "objects": [{"name": o.name, "tris": tri_count(o)} for o in objs],
    }
    with open(REPORT_JSON, "w", encoding="utf-8") as f:
        json.dump(report, f, indent=2)
    print(f"[EARTH] DONE: {len(objs)} layers | {report['total_tris']} tris | FBX {report['fbx_bytes']/1024:.1f} KB")


if __name__ == "__main__":
    main()
