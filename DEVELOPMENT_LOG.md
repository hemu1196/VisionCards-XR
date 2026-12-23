# Development Log – AnatoCards AI-XR

Chronological record of engineering progress, verification results, decisions, errors encountered, and next steps.

---

## Session 1 — 2026-12-23 (Phase 0 Initialization)

### Environment Analysis Completed
Inspected the Windows 11 development machine using non-destructive PowerShell queries:
- **OS:** Windows 11 Home Single Language, 64-bit, Version `10.0.26200` (Build `26200`)
- **Desktop Path (OS-resolved):** `C:\Users\rajn0\OneDrive\Attachments\OneDrive\Desktop`
- **CPU:** 13th Gen Intel Core i5-13420H (8 cores, 12 logical processors)
- **RAM:** 15.65 GB (~16 GB)
- **GPU:** NVIDIA GeForce RTX 4050 Laptop GPU (Driver `621.47` / `32.0.16.2147`, 6141 MiB VRAM) + Intel UHD Graphics
- **Storage:** Drive `C:` 286.69 GB free / 658.78 GB total; Drive `D:` 254.81 GB free / 292.97 GB total
- **Unity Hub:** `3.22.6` (`C:\Program Files\Unity Hub\Unity Hub.exe`)
- **Unity Editors Found:**
  - `6000.7.1f1` (**Unity 6.7 LTS**, active LTS) — **AndroidPlayer, SDK (android-34/36/37.0, build-tools 36.0.0), NDK r27c (27.2.12479018), OpenJDK Temurin 17.0.21.1+2 ALL INSTALLED**
  - `6000.3.0f1` (`C:\Program Files\Unity 6000.3.0f1`) — AndroidPlayer NOT installed
  - `6000.6.12f1` / `6000.6.12f1-x86_64` — AndroidPlayer NOT installed (unsupported update stream)
- **Blender:** `5.3.0` (`C:\Program Files\Blender Foundation\Blender 5.3\blender.exe`)
- **IDEs:** Visual Studio Community 2026 (`18.12.12412.261`) and VS Code (`1.151.0`)
- **Git:** `2.56.1.windows.2` (GitHub Desktop `3.7.2` also installed)
- **Python:** `3.12.0` default (`py` launcher also has `3.13`, `3.11`, `3.1`)
- **Node.js:** `22.14.0`
- **Meta Tools:** Meta VR Developer Hub `6.6.1`, Meta Horizon Link `1.115.0`
- **Standalone Android SDK:** `C:\Users\rajn0\AppData\Local\Android\Sdk` (API `android-35`). `ANDROID_HOME`/`ANDROID_SDK_ROOT` env vars are unset and `adb` is not in global `PATH` (not blocking because Unity `6000.7.1f1` embeds its own SDK/NDK/JDK/adb).

### Errors / Issues Encountered
1. Initial PowerShell inspection snippet had a minor variable-colon syntax error (`"$er:"` instead of `"${er}:"`), corrected and re-run cleanly.
2. **OneDrive Desktop Warning:** Desktop resolves inside `OneDrive\Attachments\OneDrive\Desktop`. Heavy Unity cache folders (`Library/`, `Temp/`) inside OneDrive may cause sync slowdowns or file locking during Unity imports/builds.

### Key Architectural Decisions
- Selected **Unity `6000.7.1f1` (Unity 6.7 LTS)** as the target editor because it is already installed, actively supported LTS, and includes complete Android SDK/NDK/OpenJDK tooling required for Meta Quest 3.
- Researched legal skull assets under CC BY-SA 4.0 (`High quality skull.stl` by Dr. Mariano Coretti, `Z-Anatomy` Blender atlas, `BodyParts3D`). No assets downloaded yet.
- Verified Meta Quest 3 QR tracking support: native **MRUK QR Code Tracking** (`MRUKTrackable`) is supported on Quest 3/3S running Horizon OS v78+ and MRUK v78+, providing 6DoF poses for static/slow-moving codes (to be implemented in Phase 4 after desktop validation).

### Files Created
- Folder hierarchy under `Desktop\VR Application Project\AnatoCards-AI-XR\`
- `.gitignore`
- `README.md`
- `ASSET_LICENSES.md`
- `DEVELOPMENT_LOG.md`
- `PROJECT_ROADMAP.md`
- `TECH_STACK.md`
- `HARDWARE_REQUIREMENTS.md`

### Next Action
- Initialize local Git repository in `AnatoCards-AI-XR/`.
- Confirm preferred skull asset download (Coretti 41 MB STL vs Z-Anatomy 87–130 MB archive) and initialize Unity `6000.7.1f1` URP project (`UnityProject/`) to begin Phase 1.
