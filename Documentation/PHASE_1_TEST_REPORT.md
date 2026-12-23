# Phase 1 Test Report – AnatoCards AI-XR

**Date:** 2026-12-23  
**Unity Editor:** `6000.7.1f1` (Unity 6.7 LTS)  
**Blender:** `5.3.0`  
**Scene:** `Assets/_AnatoCards/Scenes/SkullExplorer.unity`  
**Automated Validation JSON:** [phase1_unity_test_report.json](file:///D:/AnatoCards-AI-XR/Tests/phase1_unity_test_report.json)  
**Windows Build JSON:** [phase1_windows_build_report.json](file:///D:/AnatoCards-AI-XR/Tests/phase1_windows_build_report.json)

---

## 1. Automated Unity Validation Results (`13 / 13 PASSED`)

Executed via Unity batchmode (`AnatoCards.Editor.SkullExplorerSceneBuilder.RunAutomatedValidation`):

| # | Check Name | Result | Evidence / Measured Detail |
| --- | --- | --- | --- |
| 1 | `SceneOpens` | **PASS** | `Scene=SkullExplorer` |
| 2 | `AnatomyJsonLoads` | **PASS** | `15` verified structure groups loaded (`14` bone types + `Permanent teeth`) |
| 3 | `MissingDataHandledGracefully` | **PASS** | Empty and malformed JSON rejected cleanly with explicit error messages |
| 4 | `CoreReferencesPresent` | **PASS** | `modelCtrl=True`, `initCtrl=True`, `HumanSkull=True` |
| 5 | `MeshCountMatches50` | **PASS** | `50` meshes found (`22` canonical skull bones + `28` permanent teeth) |
| 6 | `AllBonesMappedToData` | **PASS** | `Unmapped=0` (`50/50` mapped to TA2 + OpenStax metadata) |
| 7 | `All14CanonicalStructuresPresent` | **PASS** | `14/14` verified (`Frontal`, `Parietal`, `Temporal`, `Occipital`, `Sphenoid`, `Ethmoid`, `Nasal`, `Zygomatic`, `Maxilla`, `Mandible`, `Lacrimal`, `Palatine`, `Vomer`, `Inferior nasal concha`) |
| 8 | `SelectionCollidersPresent` | **PASS** | `Missing colliders=0` (`50` `MeshCollider` components) |
| 9 | `ExplodedViewReversible` | **PASS** | `maxDisplacement = 0.1148 m`, `restoreError = 0.0000000 m` |
| 10 | `HideIsolateRestore` | **PASS** | `afterHide=49`, `afterIsolate=1`, `afterRestore=50` |
| 11 | `TransformResetInvariant` | **PASS** | `resetOk=True` (position, quaternion rotation, and scale restored exactly) |
| 12 | `SearchLookupWorks` | **PASS** | Matches for `'sphenoid'`: `1` (`Sphenoid bone`) |
| 13 | `UiAndEventSystemPresent` | **PASS** | `EventSystem=True`, `Panel=True`, `Labels=True` |

---

## 2. Blender Pipeline Verification

- **Source:** Z-Anatomy `Startup.blend` (`292.62 MB`, `7,184` objects, `4,569` meshes, `1,944` collections)
- **Extracted Working Blend:** `BlenderAssets/WorkingFiles/HumanSkull.blend` (`59.35 MB`)
- **Optimized Blend:** `BlenderAssets/OptimizedModels/HumanSkull_Optimized.blend` (`57.16 MB`)
- **Unity FBX Export:** `BlenderAssets/Exports/HumanSkull.fbx` (`2.84 MB`, `50` meshes, `153,300` → `112,824` triangles, `3` materials)
- **Visual Check:** Inspected [skull_blender_preview.png](file:///D:/AnatoCards-AI-XR/Tests/skull_blender_preview.png) — anatomically complete, properly proportioned (`0.149 × 0.204 × 0.209 m`), all 4 canine teeth included. (Contour lines in preview are Blender Freestyle overlay only; not present in FBX.)
- **Orientation Check:** Unity scene builder verified `Nasal bone.l` vs `Occipital bone` Z coordinates and automatically rotated `HumanSkull` `180° Y` so the anterior face points toward the default camera.

---

## 3. Windows Standalone Build Verification

| Metric | Value |
| --- | --- |
| **Output Executable** | `D:\AnatoCards-AI-XR\Builds\Windows\AnatoCardsAIXR.exe` |
| **Build Configuration** | Standalone Windows 64-bit (`Development`) |
| **Result** | **`Succeeded`** |
| **Total Build Size** | `172.59 MB` (`180,971,310` bytes) |
| **Errors / Warnings** | **`0` Errors / `1` Warning** |
| **Build Duration** | `404.26 s` (`~6.7 min`, includes first-time URP shader compilation) |
| **Headless Smoke Test** | **PASS** — launched `AnatoCardsAIXR.exe -batchmode -nographics`, initialized Unity `6000.7.1f1` Mono runtime cleanly (`ProjectName: AnatoCards AI-XR`), remained alive for 6 s without crash or exceptions (stopped cleanly after check) |

---

## 4. Known Warnings & Limitations

1. **Unity 6.7 Pre-baked Collision Notice:** Build logged `Pre-baked collision is disabled on 50 mesh(es) referenced by Mesh Collider components`. Collision still works in this build, but before Phase 3 Quest deployment we should enable pre-baked collision in `HumanSkull.fbx` import settings (or use simplified proxy colliders).
2. **Headless Visual Rendering:** Scene build, validation, and player build ran in Unity `-batchmode -nographics`, so no **in-game Unity screenshot** was captured automatically. Please launch `AnatoCardsAIXR.exe` directly on your HP Victus for final visual & interactive QA (checklist below).
3. **Standalone Quest 3 FPS Not Yet Measured:** All graphics optimizations (URP, minimal shadows, reused materials, mild decimation) are Quest-oriented, but stable **≥ 72 FPS** on Meta Quest 3 remains an unverified Phase 3 target until profiled on the actual headset.
4. **Teeth Scope:** Includes 28 permanent teeth; optional 3rd/wisdom molars are omitted from the Phase 1 extract.

---

## 5. Manual Interactive GUI QA Checklist (User Verification)

Launch **`D:\AnatoCards-AI-XR\Builds\Windows\AnatoCardsAIXR.exe`** (no Unity Editor, headset, or internet required) and verify:

1. Skull renders upright, facing forward on the dark navy studio pedestal with ivory bone & whiter enamel teeth.
2. Left-drag orbits smoothly; scroll wheel zooms; arrow/`WASD`/`+`/`-` keyboard shortcuts work.
3. Clicking individual bones highlights them in soft cyan and updates the right info panel (`name`, `Latin`, `TA2 ID`, `location`, `function`, `reference`).
4. **Isolate**, **Hide**, and **Restore** work cleanly.
5. **Show Anatomy Labels** toggles clean floating bone labels.
6. **Exploded View** slider smoothly separates bones (exposing sphenoid, ethmoid, vomer, palatine, conchae) and returns to `0%` cleanly.
7. **Search Bone by Name** (e.g., `mandible`, `sphenoid`, `lacrimal`) filters clickable bone results.
8. **Reset** restores camera, selection, labels, exploded slider, and skull visibility.
