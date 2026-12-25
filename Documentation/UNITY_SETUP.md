# Unity Project Setup & Architecture – AnatoCards AI-XR

**Unity Editor:** `6000.7.1f1` (Unity 6.7 LTS)  
**Project Path:** `D:\AnatoCards-AI-XR\UnityProject\` *(outside OneDrive)*  
**Template Used:** Official bundled URP Blank (`com.unity.template.urp-blank-17.3.2.tgz`)

---

## 1. Installed Packages (`Packages/manifest.json`)

Only Phase 1 essential packages are installed (no XR/AI bloat yet):
- `com.unity.render-pipelines.universal`: **`17.7.0`**
- `com.unity.inputsystem`: **`6.7.0`** (active input handler = `1`, Input System only)
- `com.unity.ugui`: **`2.7.0`**
- `com.unity.ide.visualstudio`: **`2.0.29`**
- `com.unity.ide.rider`: **`3.1.2`**

*(Unity `6000.7.1f1` also includes built-in Android Build Support, SDK API `34/36/37`, NDK `r27c`, and Temurin OpenJDK `17.0.21.1+2`, ready for Phase 3 Quest 3 deployment.)*

---

## 2. Project Configuration

| Setting | Value | Rationale |
| --- | --- | --- |
| **Render Pipeline** | Universal Render Pipeline (URP) | Lightweight mobile-friendly forward rendering suitable for RTX 4050 & standalone Quest 3 |
| **Color Space** | `Linear` (`m_ActiveColorSpace: 1`) | Accurate physically based shading and lighting response |
| **Asset Serialization** | `ForceText` (`m_SerializationMode: 2`) | Clean readable Git diffs and merges |
| **Input Handling** | Input System (`activeInputHandler: 1`) | Modern event/device API (`Mouse.current`, `Keyboard.current`, `InputSystemUIInputModule`) |
| **UI Font** | Built-in `LegacyRuntime.ttf` | Zero missing TextMeshPro Essential Resources popups in headless builds; lightweight |
| **Default Resolution** | `1280 × 720` (Windowed, Resizable) | Clean desktop inspection layout without overlapping panels |
| **Lighting** | 3-point directional rig + trilight ambient | Clear anatomical silhouette readability with only 1 soft shadow-casting light (Quest-friendly) |

---

## 3. Folder Structure (`Assets/_AnatoCards/`)

```text
Assets/_AnatoCards/
├── Scenes/           # SkullExplorer.unity
├── Scripts/
│   ├── Anatomy/      # AnatomyData.cs, AnatomyModelController.cs
│   ├── Interaction/  # OrbitCameraController.cs, BoneSelectionController.cs, ExplodedViewController.cs
│   ├── Core/         # ModelResetController.cs, AnatomySceneInitializer.cs
│   ├── UI/           # AnatomyLabelController.cs, AnatomyInformationPanel.cs
│   ├── Editor/       # SkullExplorerSceneBuilder.cs (scene builder, validator, Windows builder)
│   ├── XR/           # Reserved for Phase 3 OpenXR / Meta XR SDK
│   ├── CardTracking/ # Reserved for Phase 4 MRUK QR Trackables
│   └── AI/           # Reserved for Phase 5 structured AI tutor commands
├── Models/           # HumanSkull.fbx (2.84 MB, 50 separable meshes)
├── Materials/        # Mat_SkullBone, Mat_SkullTeeth, Mat_BoneHighlight, Mat_Pedestal, Mat_CyanRing
├── Data/             # skull_anatomy_data.json (verified TA2 + OpenStax metadata)
├── Textures/ Prefabs/ Animations/ Audio/ UI/ Tests/
```

---

## 4. AR/VR Course Concept Alignment (23CSE375)

| Syllabus Concept | Where Implemented in Phase 1 |
| --- | --- |
| **Geometric Modeling** | 50 individually named anatomical polygon meshes exported from Z-Anatomy via Blender (`HumanSkull.fbx`), mild `COLLAPSE` decimation preserving landmarks |
| **3D Transformations & Homogeneous Coordinates** | `AnatomyModelController` transforms (`localPosition`, `localRotation`, `localScale`), `InverseTransformPoint`, centroid-relative bone offsets in `ExplodedViewController` |
| **Quaternions & Rotation Matrices** | `OrbitCameraController` builds `Quaternion.Euler(_pitch, _yaw, 0f)` and rotates forward vector without gimbal lock; `AnatomyModelController.RotateModelYaw` multiplies `Quaternion.AngleAxis` |
| **Perspective Projection** | `Main Camera` perspective frustum (`FOV = 38°`, `near = 0.02 m`, `far = 30 m`); `AnatomyLabelController` projects 3D bone centers to 2D viewport via `WorldToViewportPoint` |
| **Shading & Rendering Optimization** | URP Lit shader (no HDRP, no post-processing), 3-point lighting with single soft directional shadow, 5 shared materials reused across 50 meshes |
| **Object Manipulation & Selection** | Raycast bone picking via `Camera.ScreenPointToRay` + `Physics.Raycast` against per-bone `MeshCollider`, drag-vs-click threshold filtering, reversible exploded view, isolate/hide/restore |
| **XR/UI Usability Foundation** | High-contrast dark navy (`#0B1220`) / cyan (`#1AB8E0`) / ivory palette, toggleable non-cluttered screen-space labels, live bone search, and explicit status feedback |

---

## 5. Unity Editor Menu Commands

Once opened in Unity `6000.7.1f1`, the following custom menu items are available:
- **AnatoCards → Phase 1 → 1. Build SkullExplorer Scene** (regenerates materials, scene, HUD, and build settings)
- **AnatoCards → Phase 1 → 2. Run Automated Validation** (runs structural, data-mapping, transform, and error-handling checks)
- **AnatoCards → Phase 1 → 3. Build Windows Standalone** (outputs `D:\AnatoCards-AI-XR\Builds\Windows\AnatoCardsAIXR.exe`)
