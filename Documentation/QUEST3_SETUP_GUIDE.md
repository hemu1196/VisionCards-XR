# VisionCards XR — Meta Quest 3 Setup & Physical Card Validation Guide

> **Current Hardware Status (2026-12-30):** No Meta Quest 3 was detected via `adb devices -l` on the HP Victus laptop (`NVIDIA RTX 4050 6 GB`, driver `621.47` kept untouched). This guide provides exact steps to validate standalone APK & PCVR Link once the headset is connected.

## 1. Prerequisites Installed on HP Victus
- Unity `6000.7.1f1` (satisfies Meta Quest minimum `6000.0.66f2+`)
- Android Build Support (`android-34`, `36`, `37.0`, build-tools `36.0.0`)
- Android NDK `r27c` (`27.2.12479018`)
- OpenJDK Temurin `17.0.21.1+2`
- Meta VR Developer Hub `6.6.1` & Meta Horizon Link `1.115.0`
- **NVIDIA driver:** `621.47` — do **not** downgrade unless official Meta Horizon Link release notes flag a regression.

## 2. Recommended XR Package Matrix (Install on Branch `feature/quest3-xr`)
Keep the stable Windows desktop build on `feature/complete-modules`. When ready for Quest 3 standalone:
1. `git checkout -b feature/quest3-xr`
2. Open `D:\VisionCards-XR\UnityProject` in Unity `6000.7.1f1`.
3. Install mutually compatible packages via Package Manager:
   - `com.unity.xr.management` (XR Plug-in Management)
   - `com.unity.xr.openxr` (`1.15+` / `1.16.1+`)
   - `com.unity.xr.meta-openxr` (`2.2–2.7+`)
   - `com.unity.xr.interaction.toolkit` (ray + grab interaction)
   - Meta XR Core SDK + Mixed Reality Utility Kit (**MRUK `v78+`** for `MRUKTrackable` QR code tracking)
4. Enable **OpenXR** under *Project Settings → XR Plug-in Management → Android*.
5. Enable **Meta Quest Support**, **Hand Tracking Subsystem**, and **Meta Quest Passthrough**.
6. Request **Spatial Data** permission (required for MRUK QR tracking on Horizon OS `v78+`).
7. Keep URP Linear color space, disable heavy post-processing/bloom, and leave `preBakeTriangleCollisionMesh: 1` on all FBX models.

## 3. Physical Headset Connection & Verification Steps
1. Put on Quest 3 → enable **Developer Mode** in the Meta Horizon mobile app.
2. Connect via USB-C data cable and allow **USB Debugging** inside the headset.
3. Verify on HP Victus PowerShell:
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" devices -l
   ```
4. Check Horizon OS version (`v78+` required for native MRUK QR Code Tracking).
5. Build & install Android APK (`Build Target: Android`, `Texture Compression: ASTC`, `Scripting Backend: IL2CPP`, `ARM64`).
6. Validate **one printed card first (`VC-003` Earth)** in good indoor lighting (`27 × 27 mm` ID-1 QR payload `VCXR|v1|VC-003|earth`). If `27 mm` proves too small for reliable detection distance, test an enlarged A4/poster card before extending to all 5 cards.
7. Measure **actual** Quest 3 frame rate (target `72 FPS`), memory usage, and tracking latency via **Meta VR Developer Hub / OVR Metrics Tool** before recording results.

## 4. Two Supported Deployment Paths
- **Primary (Mixed Reality + Passthrough + Physical Cards):** Native Android standalone APK on Quest 3.
- **Secondary (PCVR Virtual Science Laboratory):** Windows build (`VisionCardsXR.exe`) over Meta Horizon Link.

## 5. Honest Limitations
- Optical QR detection does **not** guarantee jitter-free 6DoF tracking for fast-moving handheld cards. Use tracking-loss pose hold + manual card selection fallback during demonstrations.
- Local desktop card-scan simulation (`CardRecognitionManager.SimulateScan(...)`) must always be distinguished from real Quest 3 optical recognition.
