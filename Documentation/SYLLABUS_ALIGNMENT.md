# 23CSE375 — AR & VR Course Syllabus Alignment (`VisionCards XR`)

This document maps each syllabus concept to either **team-authored code/assets** or **Unity / Meta XR platform services** in `D:\VisionCards-XR\`.

## Unit 1 — Hardware, Geometric Modelling & 3D Transformations
| Concept | Implementation | Owner |
|---|---|---|
| VR hardware & sensors | Meta Quest 3 (6DoF IMU + optical cameras), Touch Plus controllers; optional Sony mocopi 6-sensor IMU | Platform / Future Extension |
| Geometric modelling | Z-Anatomy skull/heart/brain meshes cleaned & decimated in Blender 5.3; procedural watertight Earth cutaway, Solar System, and Volcano cutaway (`BlenderAssets/Scripts/*.py`) | **Team-authored** |
| 3D transformations & matrices | Local/world hierarchy transforms for multi-part models, exploded-view radial displacement preserving original `localPosition`, pedal-seated bounds normalization | **Team-authored** |
| Rotation & quaternion operations | `OrbitCameraController.cs` spherical-to-quaternion camera orbit; `SolarSystemAnimator.cs` axial tilt × spin quaternion composition (`Quaternion.Euler`) | **Team-authored** |
| Perspective & viewing transforms | Unity URP `Camera` projection matrix, FOV framing calculated dynamically from renderer `Bounds` | Unity + **Team-authored framing** |

## Unit 2 — Perception, Tracking & Frame Rates
| Concept | Implementation | Owner |
|---|---|---|
| Depth perception | Stereoscopic binocular rendering target (URP stereo shaders with `UNITY_VERTEX_OUTPUT_STEREO`), soft key/fill studio lighting, contact pedestal shadows | **Team-authored shaders** + Unity XR |
| Motion perception | Smooth damped camera transitions, Keplerian-ordered planetary orbits, simplified heartbeat pulse, 4-stage volcano eruption sequence | **Team-authored** |
| Frame rates & optimization | Low-poly procedural assets (`SolarSystem`: 7,592 tris; `Volcano`: 2,412 tris; `Earth`: 18,880 tris), shared materials + `MaterialPropertyBlock`, `maxParticles=32` plume, single active prefab unloaded cleanly via `Resources.UnloadUnusedAssets()` | **Team-authored** |
| Head & orientation tracking | OpenXR / Quest 3 IMU + SLAM sensor fusion | Platform SDK (pending headset attach) |
| Camera-based card tracking | `CardRecognitionManager.cs` parsing `VCXR|v1|<CARD_ID>|<MODULE_ID>` with duplicate suppression, hysteresis, tracking-loss hold, and manual fallback | **Team-authored logic** + MRUK `v78+` target |

## Unit 3 — Rendering, Interfaces, Manipulation & Evaluation
| Concept | Implementation | Owner |
|---|---|---|
| Visual rendering & shading | Custom URP `AnatomyClippedLit.shader` & `AnatomyClippedTransparent.shader` with world-space H/V cross-section plane discard & cyan boundary tint | **Team-authored** |
| Rasterization | Unity URP Forward+ / Mobile renderer (Linear color space) | Unity URP |
| VR interfaces & system control | World-space-ready spatial UI hierarchy, de-overlapped leader-line labels (`AnatomyLabelController.cs`), mixed presentation mode, EN/TE runtime switch | **Team-authored** |
| Object manipulation | Ray/click component picking via pre-baked `MeshCollider`s, isolate/hide/restore, exploded view slider, transparency opacity, 2-point model-based measurement | **Team-authored** |
| Mixed reality & comfort | Restrained dark navy/cyan palette (no bloom/flashing), comfortable framing distance, reduced-motion / pause toggles, educational disclaimers | **Team-authored** |
| Evaluation of VR systems | Automated Unity validation suite (`Tests/visioncards_phase4_all_modules_report.json`), AI backend tests (`AIBackend/test_backend.py`), manual Quest 3 comfort/FPS checklist (`Documentation/PHASE_2_TEST_REPORT.md`) | **Team-authored** |
