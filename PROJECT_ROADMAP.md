# Project Roadmap – AnatoCards AI-XR

Course: **23CSE375 – Augmented Reality and Virtual Reality**  
Incremental milestone plan prioritizing a working graphical prototype before XR tracking and AI integration.

---

## Phase 0 — Foundation & Environment Readiness *(Completed)*
- [x] Inspect Windows 11 hardware, drivers, editors, SDKs, Blender, Git, Python, and Meta tools.
- [x] Resolve OS Desktop path and create project directory tree.
- [x] Create root documentation (`README`, `ASSET_LICENSES`, `DEVELOPMENT_LOG`, `PROJECT_ROADMAP`, `TECH_STACK`, `HARDWARE_REQUIREMENTS`, `.gitignore`).
- [x] Research legally reusable human skull assets and Meta Quest 3 QR tracking capabilities.
- [x] Initialize local Git repository (no remote).

## Phase 1 — Initial Graphical Prototype (`SkullExplorer` Desktop) *(Completed)*
- [x] Move active project to `D:\AnatoCards-AI-XR\` outside OneDrive (Desktop Phase 0 copy preserved).
- [x] Initialize Unity `6000.7.1f1` URP project inside `UnityProject/` with modular `Assets/_AnatoCards/` folder layout.
- [x] Download, verify (SHA256), extract, and inventory Z-Anatomy (`82.72 MB`, CC BY-SA 4.0) + `TA2.csv`.
- [x] Extract 22 canonical skull bones + 28 permanent teeth (50 meshes), optimize (`153,300` → `112,824` tris), and export `HumanSkull.fbx` (`2.84 MB`) via Blender `5.3.0` (`prepare_skull.py`).
- [x] Build `SkullExplorer` scene with desktop camera/input controls: **rotate**, **zoom/scale**, **reset**, dark-navy/cyan medical HUD.
- [x] Run automated Unity validation (**13/13 checks passed**).
- [ ] Manual interactive desktop QA + frame-rate check on HP Victus (user launches `Builds/Windows/AnatoCardsAIXR.exe`).

## Phase 2 — Advanced Anatomy Visualization & Multi-Model Lab *(Completed)*
- [x] Fix Unity `6000.7` pre-baked triangle collision warning on all 3 FBX models (`preBakeTriangleCollisionMesh = 1`).
- [x] Capture real RTX 4050 Unity URP screenshots (`Tests/unity_*.png`) and visually verify orientation & shading.
- [x] Extract, optimize, and map **Human Heart** (`18` meshes) and **Human Brain** (`144` meshes) alongside **Human Skull** (`50` meshes) from local Z-Anatomy archive.
- [x] Implement reusable multi-model architecture (`IAnatomyCommandSink`, `AnatomyModelLibrary`, `MaterialPropertyBlock` + shared URP clipping shaders).
- [x] Implement Cross-Section (Horizontal/Vertical), Transparency, Color-Coding + Legend, Interactive Measurement, Structure Comparison, and Leader-Line Labels with de-overlapping.
- [x] Implement Guided Exploration Lessons (`7` lessons) and Offline Rule-Based Assessment (`9` verified questions).
- [x] Prepare AI action allowlist contracts (`AnatomyAIActionValidator`), Quest 3 XR integration plan, and OpenCV-verified A4 QR anatomy cards (`ANATO-SKULL-001`, `ANATO-HEART-001`, `ANATO-BRAIN-001`).
- [x] Pass **17 / 17** automated Phase 1 + Phase 2 regression tests and build updated Windows executable (`Builds/Windows/AnatoCardsAIXR.exe`).

## Phase 3 — Meta Quest 3 Standalone XR Integration
- [ ] Configure Android build target, OpenXR, Meta XR SDK, Interaction SDK, Passthrough, and MRUK.
- [ ] Add `Bootstrap`, `MainMenu`, `AnatomyLab`, and `XRInteractionTest` scenes.
- [ ] Implement controller + hand-tracking grab/rotate/scale interactions with comfort bounds.
- [ ] Deploy APK via Meta VR Developer Hub / adb and profile FPS, draw calls, and thermals on Quest 3 (target ≥ 72 FPS).

## Phase 4 — Physical Anatomy Cards & QR Workflow
- [ ] Design printable A4 **Skull Anatomy Card** (unique card ID, QR code, illustration, learning objective).
- [ ] Maintain data mapping (`CardRegistry` ScriptableObject / JSON) between Card IDs and anatomy prefabs.
- [ ] Build `CardTrackingDemo` using Meta MRUK `MRUKTrackable` QR tracking (Horizon OS v78+) with user-confirmed spatial placement fallback for robustness.
- [ ] Document tracking accuracy, lighting constraints, and 6DoF limitations.

## Phase 5 — Modular AI Tutoring & Assessment *(Post-Graphics)*
- [ ] Define validated structured command contract between AI service and Unity actions (no arbitrary code execution).
- [ ] Build lightweight `AIBackend` (configurable cloud/local LLM provider, verified RAG sources).
- [ ] Support contextual explanations in English and Telugu, voice-guided exploration, and `AssessmentRoom` quiz/viva mode.
- [ ] Add basic learning analytics / misconception feedback prototype.

## Phase 6 — Optional Extensions & Final Submission
- [ ] Optional: Evaluate Sony mocopi Unity receiver plugin for live skeletal movement comparison (non-blocking).
- [ ] Expand to additional anatomy cards (Heart, Brain, Lungs, Skeleton) as time permits.
- [ ] Conduct usability testing and document AR/VR syllabus alignment (`Documentation/`).
- [ ] Finalize presentation, demo build, and course report.
