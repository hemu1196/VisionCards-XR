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

## Phase 1 — Initial Graphical Prototype (`SkullExplorer` Desktop) *(Next / In Progress)*
- [ ] Initialize Unity `6000.7.1f1` URP project inside `UnityProject/` with modular `Assets/_AnatoCards/` folder layout.
- [ ] Acquire approved open-licensed human skull model into `BlenderAssets/RawModels/`.
- [ ] Inspect mesh topology, normals, scale, pivots, and separable bones in Blender `5.3.0`.
- [ ] Optimize mesh & materials for standalone Quest 3 and export FBX into `BlenderAssets/Exports/`.
- [ ] Build `SkullExplorer` scene with desktop camera/input controls: **rotate**, **zoom/scale**, **reset**.
- [ ] Verify lighting, bone material, and stable frame rate on HP Victus.

## Phase 2 — Interactive Anatomy Exploration
- [ ] Add modular script architecture (`Core`, `XR`, `CardTracking`, `Anatomy`, `Interaction`, `AI`, `UI`).
- [ ] Implement individual bone selection, highlighting, isolate/hide, and restore-all controls.
- [ ] Add ScriptableObject anatomy metadata (name, verified short description, source attribution).
- [ ] Implement toggleable floating labels and exploded view (if model bones are separable).
- [ ] Build reusable UI prefabs with medical-education visual style (cyan/blue accents, high contrast).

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
