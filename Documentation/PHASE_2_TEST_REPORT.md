# Phase 2 Test Report – AnatoCards AI-XR

**Date:** 2026-12-25  
**Unity Editor:** `6000.7.1f1` (Unity 6.7 LTS, URP `17.7.0`, Input System `6.7.0`)  
**Blender:** `5.3.0`  
**Previous Verified Commit:** `b94131e` (Phase 1 backup preserved at `D:\AnatoCards-AI-XR\Builds\Windows_Phase1_Backup\`)  
**Automated Test JSON:** [phase2_unity_test_report.json](file:///D:/AnatoCards-AI-XR/Tests/phase2_unity_test_report.json)  
**Windows Build JSON:** [phase2_windows_build_report.json](file:///D:/AnatoCards-AI-XR/Tests/phase2_windows_build_report.json)  
**Card Verification JSON:** [card_generation_report.json](file:///D:/AnatoCards-AI-XR/AnatomyCards/CardDesigns/card_generation_report.json)

---

## 1. Phase 1 Warning Resolution (Root Cause Fix)

- **Issue:** Unity `6000.7` reported `Pre-baked collision is disabled on 50 mesh(es) referenced by Mesh Collider components`.
- **Root Cause:** `HumanSkull.fbx.meta` had `preBakeTriangleCollisionMesh: 0`.
- **Fix:** Updated `Phase2SceneBuilder.ConfigureFbxWithPrebakedCollision()` to enable `preBakeTriangleCollisionMesh: 1` on `HumanSkull.fbx`, `HumanHeart.fbx`, and `HumanBrain.fbx` before prefab creation and build.
- **Verification:** `PreBakedMeshCollisionEnabled` test confirmed **`3 / 3`** FBX models enabled; Phase 2 Windows build reported **`0` Errors / `0` Warnings**.

---

## 2. Automated Phase 1 + Phase 2 Regression Tests (`17 / 17 PASSED`)

| # | Check Name | Result | Evidence / Measured Detail |
| --- | --- | --- | --- |
| 1 | `SceneOpensAndHasAppController` | **PASS** | `scene=SkullExplorer, app=True` |
| 2 | `PreBakedMeshCollisionEnabled` | **PASS** | `3/3` FBX models have `preBakeTriangleCollisionMesh=1` |
| 3 | `SkullLoads50Meshes0Unmapped` | **PASS** | `count=50, unmapped=0` |
| 4 | `SkullCollidersIntact` | **PASS** | `missingColliders=0` |
| 5 | `ExplodedViewReversible` | **PASS** | `disp=0.1148m, restoreErr=0.0000000m` |
| 6 | `HideIsolateRestore` | **PASS** | `hide=49, iso=1, restore=50` |
| 7 | `CrossSectionControls` | **PASS** | Horizontal set & reset cleanly |
| 8 | `TransparencyAndMaterialRestore` | **PASS** | Activated `0.28` opacity & restored cleanly |
| 9 | `ColorCodedVisualizationAndLegend` | **PASS** | `legendCategories=3` |
| 10 | `GuidedLessonProgression` | **PASS** | `steps=0->1->0->stopped` |
| 11 | `ModelSwitchingAndCleanup` | **PASS** | `heart=18(unmapped=0), brain=144(unmapped=0), skull=50` |
| 12 | `StructureIdLookup` | **PASS** | `SKL_MANDIBLE` resolved and highlighted |
| 13 | `AIActionAllowlistValidation` | **PASS** | Rejected arbitrary action; allowed `SetLabelsVisible` |
| 14 | `OfflineAssessmentScoring` | **PASS** | `correct=1/2 attempted` |
| 15 | `CardToModelMapping` | **PASS** | All 3 card IDs mapped cleanly |
| 16 | `InvalidDataHandling` | **PASS** | Unknown model & corrupt JSON rejected cleanly |
| 17 | `ResourceCleanup` | **PASS** | Active instance destroyed cleanly |

---

## 3. Real Unity URP Screenshot Visual Verification (RTX 4050 GPU)

Captured via Unity `6000.7.1f1` **with GPU enabled** (not `-nographics`) and visually inspected:
- [unity_skull_default.png](file:///D:/AnatoCards-AI-XR/Tests/unity_skull_default.png) — front-facing ivory skull, pearly enamel teeth, dark matte pedestal + thin cyan accent rim.
- [unity_skull_colorcoded.png](file:///D:/AnatoCards-AI-XR/Tests/unity_skull_colorcoded.png) — crisp Neurocranium (blue) vs Viscerocranium (amber) vs Teeth (ivory).
- [unity_skull_exploded.png](file:///D:/AnatoCards-AI-XR/Tests/unity_skull_exploded.png) — cleanly separated bones & teeth exposing internal cranial base.
- [unity_skull_cross_section.png](file:///D:/AnatoCards-AI-XR/Tests/unity_skull_cross_section.png) — vertical clipping plane with clear cyan visualization boundary edge.
- [unity_skull_transparent.png](file:///D:/AnatoCards-AI-XR/Tests/unity_skull_transparent.png) — translucent skull cleanly revealing cyan-highlighted internal **sphenoid bone**.
- [unity_heart_default.png](file:///D:/AnatoCards-AI-XR/Tests/unity_heart_default.png) — anterior four-chamber cardiac extract with pulmonary trunk.
- [unity_brain_colorcoded.png](file:///D:/AnatoCards-AI-XR/Tests/unity_brain_colorcoded.png) — color-coded cerebral lobes, cerebellum, and brainstem.

*(Note: During visual review, initial captures caught inverted `180° Y` orientation because `AnatomyModelLibrary.SwitchToModel` reset prefab rotation, plus pedestal ring z-fighting; both were fixed and re-captured cleanly.)*

---

## 4. Printable A4 Anatomy Cards & QR Verification

Generated via pure-Python ISO/IEC 18004 encoder (`AnatomyCards/generate_cards.py`) and verified with **OpenCV `cv2.QRCodeDetector()`**:
- `ANATO-SKULL-001` → `ANATOCARDS:v1:ANATO-SKULL-001:human_skull` (**Decoded OK**)
- `ANATO-HEART-001` → `ANATOCARDS:v1:ANATO-HEART-001:human_heart` (**Decoded OK**)
- `ANATO-BRAIN-001` → `ANATOCARDS:v1:ANATO-BRAIN-001:human_brain` (**Decoded OK**)

---

## 5. Windows Standalone Build & Performance Notes

| Metric | Phase 1 | Phase 2 |
| --- | --- | --- |
| **Result** | `Succeeded` | **`Succeeded`** |
| **Total Size** | `172.59 MB` | **`178.29 MB`** (`186,951,562` bytes — includes 3 models + previews) |
| **Errors / Warnings** | `0` / `1` | **`0` / `0`** |
| **Build Time** | `404.26 s` | `150.51 s` |
| **Shared Anatomy Shaders** | URP Lit (5 mats) | **2 shared clipping materials + `MaterialPropertyBlock`** |

**Geometry Budget Per Active Model (only 1 loaded at a time):**
- **Human Skull:** `50` meshes, `112,824` tris, `2.84 MB` FBX
- **Human Heart:** `18` meshes, `63,032` tris, `2.28 MB` FBX
- **Human Brain:** `144` meshes, `103,029` tris, `2.73 MB` FBX

---

## 6. Known Limitations & Interactive GUI QA Checklist

1. **Quest 3 FPS Not Yet Measured:** Stable **≥ 72 FPS** on Meta Quest 3 remains a Phase 3 target pending headset deployment and profiling.
2. **QR Tracking Not Yet Implemented:** A4 QR cards are printable and OpenCV-verified, but Quest 3 MRUK tracking & spatial anchoring belong to Phase 3/4.
3. **Heart & Brain Source Extract Limits:** Heart omits aorta/venae cavae and select leaflets; Brain excludes the `0.476 m` Z-Anatomy `Hypothalamus` artifact and `270k`-tri white-matter shell (`Medulla.r` absent in extract).
4. **Manual Desktop GUI Check:** Launch `D:\AnatoCards-AI-XR\Builds\Windows\AnatoCardsAIXR.exe` and test all 6 left-panel tabs (**Explore**, **Viz**, **Library**, **Learn**, **Quiz**, **Compare**), click-to-highlight, cross-section slider, transparency toggle, measurement tool, and Reset button. (Live HUD screenshot was not captured automatically because `CaptureUnityScreenshots` renders the 3D camera RenderTexture; full-window UGUI HUD can be verified interactively in the executable.)
