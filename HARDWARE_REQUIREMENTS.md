# Hardware Requirements & Environment Baseline

## Development Laptop (Measured 2026-12-23)

| Component | Specification | Notes |
| --- | --- | --- |
| **Model** | HP Victus | Windows 11 Home Single Language (64-bit, Build `26200`) |
| **CPU** | Intel Core i5-13420H (13th Gen) | 8 cores / 12 logical processors |
| **RAM** | 16 GB (`15.65 GB` usable) | Adequate for Unity 6 + Blender + browser; avoid heavy local LLMs alongside Unity Editor |
| **GPU** | NVIDIA GeForce RTX 4050 Laptop GPU | `6141 MiB` (~6 GB) dedicated VRAM, driver `621.47`; secondary Intel UHD Graphics |
| **Storage** | ~1 TB SSD (`C:` 658.78 GB total / 286.69 GB free; `D:` 292.97 GB total / 254.81 GB free) | Plenty of space for Unity, Blender assets, and Android builds |

## Target Deployment Hardware

| Device | Role | Performance Note |
| --- | --- | --- |
| **Meta Quest 3** | Primary standalone Mixed Reality headset | Mobile Snapdragon XR2 Gen 2 GPU/memory budget is **far lower** than the laptop's RTX 4050. Always optimize & profile directly on the Quest 3 (target ≥ 72 FPS). |
| **Sony mocopi** *(Optional)* | Six-sensor motion capture kit | Future isolated module; not required to build or run the core application. |

## Performance Budget Guidelines (Standalone Quest 3)

- **Target Frame Rate:** Stable **72 FPS** minimum (90 FPS stretch goal where thermal headroom allows).
- **Render Pipeline:** URP (Simple Lit / mobile-friendly Lit shaders, no heavy post-processing, minimal real-time shadows).
- **Textures:** Prefer `1024×1024` (max `2048×2048` only for hero anatomy atlases), ASTC compression on Android.
- **Mesh Optimization:** Decimate high-resolution CT/medical STLs in Blender while preserving key anatomical landmarks before importing into Unity.
- **AI Compute:** Use hosted APIs or very lightweight external services — do **not** run large local LLMs on the 6 GB RTX 4050 alongside Unity/XR runtime.

## Environment Warnings

- **OneDrive Sync Path:** The OS Desktop folder resolves to `C:\Users\rajn0\OneDrive\Attachments\OneDrive\Desktop`. Once `UnityProject/` is generated, its `Library/` cache can grow to several GB of small files. Pause OneDrive sync for this folder or move the working copy to a non-OneDrive drive (e.g., `D:\Projects\AnatoCards-AI-XR`) if you experience slow imports or file-lock errors.
- **Environment Variables:** `ANDROID_HOME` and `ANDROID_SDK_ROOT` are currently unset, and `adb` is not on global `PATH`. Unity `6000.7.1f1` works normally with its embedded Android SDK/NDK/OpenJDK; add `adb` to `PATH` only if you want command-line Quest debugging outside Meta VR Developer Hub.
