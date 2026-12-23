# AnatoCards AI-XR

**Full Title:** AnatoCards AI-XR – AI-Powered Card-Based Mixed Reality Anatomy Visualization and Intelligent Learning System  
**Course:** 23CSE375 – Augmented Reality and Virtual Reality  
**Program:** B.Tech Computer Science (Third Year)  
**Team Size:** 4 Members  
**Target Headset:** Meta Quest 3 (Standalone Mixed Reality)  
**Development Platform:** Windows 11 (HP Victus, Intel Core i5-13420H, NVIDIA RTX 4050 6 GB, 16 GB RAM)

> **Educational Disclaimer:** AnatoCards AI-XR is strictly an **educational prototype** designed for anatomy learning and AR/VR coursework. It is **not** intended for clinical or medical diagnosis.

---

## Problem Statement

Traditional anatomy education relies heavily on 2D textbook diagrams and costly physical models that are limited in availability and cannot provide interactive exploration, personalized explanations, or adaptive assessment. **AnatoCards AI-XR** bridges this gap by using printed physical cards as entry points into interactive 3D anatomical visualization in Mixed Reality on Meta Quest 3, with future support for contextual AI tutoring, voice control, and adaptive learning.

---

## Project Structure

```text
AnatoCards-AI-XR/
├── UnityProject/              # Unity 6 LTS (URP) XR application (to be initialized)
├── BlenderAssets/
│   ├── RawModels/             # Original unmodified source downloads
│   ├── WorkingFiles/          # Active .blend editing & separation files
│   ├── OptimizedModels/       # Decimated, UV/material-optimized Quest-ready .blend files
│   └── Exports/               # Unity-compatible FBX/GLB exports
├── AnatomyCards/
│   ├── QR-Codes/              # Generated QR payload codes mapped to Card IDs
│   ├── CardDesigns/           # Editable card layouts & illustrations
│   └── PrintableCards/        # Print-ready A4 card PDFs/PNGs
├── AIBackend/                 # Future lightweight AI tutor / RAG service
├── FacultyDashboard/          # Future faculty card/analytics interface
├── MotionCapture/             # Optional future Sony mocopi integration
├── Documentation/             # Course mapping, design docs, architecture notes
├── References/                # Verified anatomy references & research links
├── Tests/                     # Evaluation logs, test plans & usability results
├── README.md
├── ASSET_LICENSES.md
├── DEVELOPMENT_LOG.md
├── PROJECT_ROADMAP.md
├── TECH_STACK.md
├── HARDWARE_REQUIREMENTS.md
└── .gitignore
```

---

## Development Approach

We build incrementally, prioritizing a **verified, lightweight graphical prototype** first:

1. **Phase 0 (Completed):** Environment inspection, folder structure, documentation, local Git repo, asset research & plan.
2. **Phase 1 (Current):** Unity 6.7 LTS URP project initialization, legal human skull acquisition, Blender optimization, `SkullExplorer` desktop-first prototype (rotate, scale, reset, inspect).
3. **Phase 2:** Individual bone selection, highlighting, isolation, labels, and verified educational descriptions.
4. **Phase 3:** Meta Quest 3 standalone XR setup (OpenXR, Meta XR SDK, MRUK, Passthrough, controllers/hand tracking).
5. **Phase 4:** Physical A4 Anatomy Card + QR identification & MRUK Trackables spatial placement.
6. **Phase 5:** Modular AI Tutor backend (configurable provider, RAG, English/Telugu, structured safe Unity commands).
7. **Phase 6:** Assessment, viva mode, optional Sony mocopi prototype, profiling & course report.

---

## Quick Status

- **Environment Ready:** Unity 6.7 LTS (`6000.7.1f1`) with Android SDK/NDK/OpenJDK, Blender `5.3.0`, Git `2.56.1`, Python `3.12`/`3.13`, VS Code `1.151`, VS Community 2026, Meta VR Developer Hub `6.6.1`, Meta Horizon Link `1.115.0`.
- **OneDrive Warning:** The resolved Windows Desktop resides under `OneDrive\Attachments\OneDrive\Desktop`. Pausing OneDrive sync (or moving `UnityProject/` out of OneDrive later if file-locking occurs) is strongly recommended once Unity builds begin.
