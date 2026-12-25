# Meta Quest 3 XR Integration Plan – AnatoCards AI-XR

**Target Headset:** Meta Quest 3 (Standalone Mixed Reality, Snapdragon XR2 Gen 2)  
**Installed Unity Editor:** `6000.7.1f1` (Unity 6.7 LTS) — includes Android Build Support, SDK API `34/36/37`, NDK `r27c` (`27.2.12479018`), OpenJDK Temurin `17.0.21.1+2`.  
**Status:** Architecture prepared in Phase 2 (**do NOT install XR packages until Phase 3** to keep desktop build lean and stable).

---

## 1. Compatible Package Matrix (Researched for Unity 6)

Meta deprecates the legacy Oculus XR Plugin in Unity 6 in favor of **OpenXR**. Recommended mutually compatible packages for Phase 3:

| Package | Purpose | Minimum / Target Version |
| --- | --- | --- |
| `com.unity.xr.openxr` | Standard XR runtime abstraction | `1.15.0+` (prefer `1.16.1+`) |
| `com.unity.xr.meta-openxr` | Unity OpenXR: Meta features (passthrough, hand tracking, anchors) | `2.2.0` – `2.7.0+` (match Unity `6000.7`) |
| `com.meta.xr.sdk.all` *(or individual packages below)* | Meta XR Core, Interaction SDK, MRUK | v78+ baseline (latest Unity 6 stream e.g. v210+ when verified in Package Manager) |
| `com.meta.xr.mrutilitykit` (MRUK) | Room/scene understanding & native **QR Code Tracking (`MRUKTrackable`)** | Match Core SDK version (min **v78+** + Quest Horizon OS **v78+**) |

---

## 2. How Phase 2 Decouples Desktop Input from Future XR Input

- **`AnatomyModelController`** — exposes pure transform/visibility commands (`RotateModelYaw`, `AdjustModelScale`, `HideBone`, `IsolateBone`, `RestoreAllBones`, `ResetRootTransform`) with zero mouse/keyboard dependency.
- **`IAnatomyInputDriver` / `IAnatomyCommandSink`** (`Scripts/Core/AnatomyContracts.cs`) — decouples **who** triggers an action (mouse, XR controller ray, hand pinch, voice command, or validated AI JSON command) from **what** happens to the 3D anatomy model.
- **`VisualizationController`** — manages clipping planes, opacity/transparency, natural vs color-coded modes without referencing desktop UI widgets.
- **`AnatomyModelLibrary`** — loads only one active model prefab at a time and cleanly unloads inactive resources (critical for Quest 3 RAM/VRAM limits).
- **UI Layout Compatibility:** All panels use standard UGUI `Canvas` components so Phase 3 can switch the root canvas to **World Space** with Meta `PointableCanvas` for ray/poke hand interaction at comfortable viewing distances (`0.8 – 1.5 m`).

---

## 3. Physical Anatomy Card Strategy (Phase 4)

- Card identifiers registered in `Assets/_AnatoCards/Data/anatomy_cards.json`:
  - `ANATO-SKULL-001` → `human_skull`
  - `ANATO-HEART-001` → `human_heart`
  - `ANATO-BRAIN-001` → `human_brain`
- **Tracking Plan:** On Meta Quest 3 running Horizon OS **v78+**, MRUK exposes QR codes as **`MRUKTrackable` (`OVRAnchor.TrackableType.QRCode`)** providing decoded payload + 6DoF pose for **static or slowly moving** printed cards (requires Spatial Data permission, not raw camera feed).
- **Fallback:** Because QR tracking accuracy degrades with dim lighting, glare, small codes, or rapid movement, pair QR ID decoding with a **user-confirmed spatial placement mode** (tap/pinch to lock anatomy prefab onto a desk surface or spatial anchor).
- **Disclaimer:** QR tracking and spatial anchoring are **not yet implemented or tested on Meta Quest 3**.

---

## 4. Phase 3 Quest Setup Checklist

1. Duplicate `ProjectSettings` backup / create a Git branch (`feat/phase3-quest-xr`).
2. Switch Build Target to **Android** (`ASTC` texture compression, `IL2CPP`, `ARM64`, min API matching Quest 3).
3. Install `com.unity.xr.openxr`, `com.unity.xr.meta-openxr`, and Meta XR SDK packages (matching versions).
4. Run Meta **Project Setup Tool / Project Validation** (`Edit > Project Validation`) to fix OpenXR feature groups, passthrough, and hand-tracking flags automatically.
5. Verify shaders use stereo instancing (`UNITY_VERTEX_OUTPUT_STEREO` already included in `AnatomyClippedLit` and `AnatomyClippedTransparent`!).
6. Profile directly on Quest 3 via Meta VR Developer Hub / OVR Metrics Tool (target stable **≥ 72 FPS**, draw call budget `< 100`, single-pass instanced stereo).
7. Add `Bootstrap`, `MainMenu`, `AnatomyLab`, `XRInteractionTest`, and `CardTrackingDemo` scenes incrementally.
