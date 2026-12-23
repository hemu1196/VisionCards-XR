# Technology Stack – AnatoCards AI-XR

Selections prioritize mutual compatibility, lightweight standalone Meta Quest 3 performance, and reuse of software already installed on the development laptop.

---

## Core Tools (Installed & Verified)

| Layer | Technology | Installed Version | Role |
| --- | --- | --- | --- |
| **Game / XR Engine** | Unity 6.7 LTS | `6000.7.1f1` | Primary XR app development, URP rendering, Android APK builds |
| **Editor Management** | Unity Hub | `3.22.6` | Editor/module management and project creation |
| **3D Pipeline** | Blender | `5.3.0` | Anatomy inspection, bone separation, decimation, pivot/scale fixes, FBX export |
| **Render Pipeline** | Universal Render Pipeline (URP) | Bundled with Unity 6.7 | Mobile-friendly forward rendering for Quest 3 (avoid HDRP) |
| **Android Toolchain** | Android SDK / NDK / OpenJDK (Unity-bundled) | API 34/36/37, Build-Tools `36.0.0`, NDK `r27c` (`27.2.12479018`), Temurin OpenJDK `17.0.21.1+2` | Standalone Meta Quest 3 APK compilation |
| **XR Runtime & SDK** | OpenXR + Meta XR SDK / Interaction SDK / MRUK *(to add in Phase 3)* | Latest Unity-6 compatible release (min Unity `6000.0.66f2+`; MRUK v78+ for QR Trackables) | Passthrough, controllers, hand tracking, QR code tracking |
| **Device Tooling** | Meta VR Developer Hub + Meta Horizon Link | `6.6.1` / `1.115.0` | Headset deployment, casting, logs, PC-link testing |
| **IDE** | Visual Studio Community 2026 / VS Code | `18.12.1` / `1.151.0` | C# scripting, debugging, Python/docs editing |
| **Version Control** | Git (+ GitHub Desktop) | `2.56.1.windows.2` (`3.7.2`) | Local source control (no remote until approved) |
| **Scripting / Automation** | Python | `3.12.0` (`3.13`, `3.11` also available) | Blender Python scripts, QR card generation, future AI backend |
| **Web / Future UI** | Node.js | `22.14.0` | Reserved for optional future `FacultyDashboard` |

---

## Key Architectural Decisions

1. **Unity `6000.7.1f1` (6.7 LTS) over `6000.3.0f1` / `6000.6.12f1`:**  
   `6000.7.1f1` is an active LTS release and is the **only** installed editor with Android Build Support, SDK, NDK, and OpenJDK already configured.
2. **URP over HDRP:**  
   HDRP is unsuitable for standalone Quest 3 mobile Adreno GPUs. URP with simple Lit/Simple Lit shaders, minimal real-time shadows, and single-pass instanced stereo targets ≥ 72 FPS.
3. **Desktop-First Iteration:**  
   `SkullExplorer` starts with mouse/keyboard controls on HP Victus so the team can develop and test models and UI without requiring a headset plugged in for every edit.
4. **QR Tracking Approach (Phase 4):**  
   Meta Horizon OS v78+ and MRUK v78+ provide native `MRUKTrackable` QR code tracking with 6DoF poses suited for **static or slowly moving** cards. We will pair QR ID detection with a user-confirmed spatial placement fallback in case of lighting/tracking loss.
5. **Lightweight Configurable AI (Phase 5):**  
   Avoid heavy local LLMs on 6 GB VRAM. Design `AIBackend` around a provider-agnostic interface (hosted API or lightweight endpoint) returning validated structured JSON commands to Unity.
6. **Optional Sony mocopi (Phase 6):**  
   Will use Sony's official Unity receiver plugin as an isolated module so calibration or hardware unavailability never blocks core anatomy features.

---

## Course Concept Alignment (23CSE375)

Planned documentation in `Documentation/` will explicitly map code & assets to syllabus topics:
- Geometric modeling, 3D transformations, rotation matrices, quaternions, homogeneous transforms
- Perspective projection, depth/motion perception, shading & URP rendering optimization
- Marker/QR tracking, sensor integration, hand/controller object manipulation
- XR UI comfort, VR sickness prevention, frame-rate profiling, and usability evaluation
