# Blender Asset Pipeline – AnatoCards AI-XR

**Blender Version:** `5.3.0` (`C:\Program Files\Blender Foundation\Blender 5.3\blender.exe`)  
**Automation Script:** [prepare_skull.py](file:///D:/AnatoCards-AI-XR/BlenderAssets/Scripts/prepare_skull.py)  
**Source Model:** Z-Anatomy `Startup.blend` (`292.62 MB`, extracted from `Z-Anatomy.zip`, `82.72 MB`, CC BY-SA 4.0)  
**Date Verified:** 2026-12-23

---

## 1. Pipeline Overview

The pipeline runs headlessly via Blender Python (`--background --factory-startup`) so any team member can reproduce the exact skull export deterministically:

1. **Inspection Mode (`--mode inspect`):**  
   Scans all `7,184` objects, `4,569` meshes, and `1,944` collections in `Startup.blend` and writes `z_anatomy_inventory.json` to map exact anatomical names, triangle counts, dimensions, and collection membership while filtering out Z-Anatomy `.j`/`.i` annotation helpers.
2. **Processing Mode (`--mode process`):**
   - Strictly selects the **22 canonical adult human skull bones** (covering all 14 target anatomical bone types) plus **28 permanent teeth** (including all 4 canines; optional 3rd/wisdom molars omitted).
   - Removes all `7,134` non-skull objects and `1,944` unused collections in one fast batch via `bpy.data.batch_remove(...)` to avoid O(N²) dependency-graph rebuilds.
   - Organizes objects into `HumanSkull` → `Neurocranium`, `Viscerocranium`, and `Teeth` collections while preserving original anatomical names and exact relative positions.
   - Centers the skull bounding box at `(0, 0, 0)` (already real-world metric adult human scale: `0.149 × 0.204 × 0.209 m`, so `scale_factor = 1.0`).
   - Applies transforms, sets each bone's origin to its geometry bounds center (critical for clean exploded-view radial displacement and individual rotation pivots), recalculates outward normals, and enables smooth shading.
   - Assigns reusable materials: `Mat_SkullBone` (natural ivory, roughness `0.56`) and `Mat_SkullTeeth` (enamel ivory, roughness `0.34`).
   - Purges fake users on unused source materials/meshes/images (`182` source materials reduced to **`3`**).
   - Saves unmodified working copy → `BlenderAssets/WorkingFiles/HumanSkull.blend`.
   - Applies mild proportional `COLLAPSE` decimation (`ratio = 0.718`) only to meshes with `>= 1,200` triangles, protecting thin fragile bones (`nasal`, `lacrimal`, `inferior nasal concha`, `vomer`, `ethmoid`) from anatomical distortion.
   - Saves optimized copy → `BlenderAssets/OptimizedModels/HumanSkull_Optimized.blend`.
   - Exports Unity-compatible FBX (`axis_forward='-Z'`, `axis_up='Y'`, `apply_scale_options='FBX_SCALE_UNITS'`, `mesh_smooth_type='FACE'`, `add_leaf_bones=False`, `bake_anim=False`) → `BlenderAssets/Exports/HumanSkull.fbx`.

---

## 2. Verified Output Metrics

From `BlenderAssets/Scripts/skull_processing_report.json`:

| Metric | Value |
| --- | --- |
| **Total Objects / Meshes** | `50` (`22` skull bones + `28` permanent teeth) |
| **Missing Target Structures (14 core types)** | `0` (all 14 present and individually selectable) |
| **Triangle Count (Before → After)** | `153,300` → `112,824` triangles (`ratio = 0.718`) |
| **Decimated Materials** | `182` source → `3` clean datablocks (`Mat_SkullBone`, `Mat_SkullTeeth`, default) |
| **Real-World Dimensions (Blender X × Y × Z)** | `0.14868 × 0.20365 × 0.20916 m` |
| **`WorkingFiles/HumanSkull.blend`** | `59.35 MB` (`62,234,696` bytes) |
| **`OptimizedModels/HumanSkull_Optimized.blend`** | `57.16 MB` (`59,934,756` bytes) |
| **`Exports/HumanSkull.fbx`** | **`2.84 MB`** (`2,974,204` bytes) |

---

## 3. Reproducing the Export

```powershell
& "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" `
  --background --factory-startup `
  "D:\AnatoCards-AI-XR\BlenderAssets\RawModels\Z-Anatomy\Z-Anatomy\Startup.blend" `
  --python "D:\AnatoCards-AI-XR\BlenderAssets\Scripts\prepare_skull.py" -- `
  --mode process `
  --working-blend "D:/AnatoCards-AI-XR/BlenderAssets/WorkingFiles/HumanSkull.blend" `
  --optimized-blend "D:/AnatoCards-AI-XR/BlenderAssets/OptimizedModels/HumanSkull_Optimized.blend" `
  --export-fbx "D:/AnatoCards-AI-XR/BlenderAssets/Exports/HumanSkull.fbx" `
  --report-json "D:/AnatoCards-AI-XR/BlenderAssets/Scripts/skull_processing_report.json" `
  --max-total-tris 110000
```

---

## 4. Known Notes & Limitations

- Blender preview PNG (`Tests/skull_blender_preview.png`) shows thin black/red contour lines inherited from Z-Anatomy's default Freestyle render setting; these lines are purely render-time overlays and are **not** part of `HumanSkull.fbx`.
- One Blender warning (`Applied modifier was not first`) occurred on source meshes containing existing modifier stack entries; exported FBX geometry passed visual inspection and Unity mesh checks.
- Blender `5.3.0` emitted a `DeprecationWarning` for `Material.use_nodes` (scheduled for removal in Blender `6.0`); safe to guard in a future update.
- For future standalone Quest 3 profiling (Phase 3), further decimation (e.g., `--max-total-tris 65000`) can be generated cleanly via the exact same script if needed.
