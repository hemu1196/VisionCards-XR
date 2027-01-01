# VisionCards XR — Meta Quest 3 Acceptance Test Report & Hardware Instructions

> **Hardware Status (2026-12-30):** No Meta Quest 3 headset was detected via `adb devices -l` on the HP Victus laptop (`NVIDIA GeForce RTX 4050`, driver **`621.47`**, kept untouched). All physical headset items below are honestly marked **`NOT TESTED`** until the headset is attached and authorized.

## 1. Environment Verification (Completed on HP Victus)
| Component | Verified Value | Status |
|---|---|---|
| Unity Editor | `6000.7.1f1` (`d6f3d73be958`) | PASS |
| Android Build Support | `android-34`, `android-36`, `android-37.0`, build-tools `36.0.0`, NDK present, OpenJDK `17.0.21.1+2` | PASS |
| ADB (`platform-tools`) | `1.0.41` (`37.0.1-15733141`) in Unity Android SDK | PASS |
| NVIDIA GPU / Driver | `RTX 4050 Laptop GPU` (`6141 MiB`), driver `621.47` | PASS |
| Meta Tools | `Meta VR Developer Hub 6.6.1`, `Meta Horizon Link 1.115.0` | PASS |
| Connected Quest 3 | `adb devices -l` returned empty list | **NOT CONNECTED** |

## 2. How to Connect & Authorize Your Meta Quest 3 (Manual Steps)
1. **Enable Developer Mode:** Open the **Meta Horizon** phone app → Menu → Devices → select your **Quest 3** → Headset Settings → Developer Mode → toggle **ON**.
2. **Connect USB-C Data Cable:** Plug the Quest 3 into the HP Victus (use a USB data cable, not a charge-only cable).
3. **Approve USB Debugging:** Put on the headset and click **Allow** (check *Always allow from this computer*) when the USB debugging prompt appears.
4. **Verify Connection on HP Victus PowerShell:**
   ```powershell
   $adb = "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
   & $adb devices -l
   ```
   You should see your headset serial followed by `device` (not `unauthorized`).
5. **Install the Built APK:**
   ```powershell
   & $adb install -r "D:\VisionCards-XR\Builds\Quest3\VisionCardsXR.apk"
   ```
6. **Optional Quest → Laptop AI Backend (Same Wi-Fi LAN):**
   ```powershell
   $env:VCXR_AI_HOST = "0.0.0.0"
   $env:VCXR_AI_PORT = "8088"
   # Optional external LLM (never commit keys!):
   # $env:VCXR_LLM_PROVIDER = "gemini" # or openai / groq
   # $env:VCXR_LLM_API_KEY = "<YOUR_LOCAL_KEY>"
   python D:\VisionCards-XR\AIBackend\server.py
   ```
   In the Quest app → **Settings** → set AI Backend URL printed by `AIBackend\Start-AI-Backend-LAN.ps1` (current detected Wi-Fi LAN IP on 2027-01-01: `http://10.12.235.234:8088/ask`).

## 3. Physical Headset Acceptance Matrix
| Test Item | Status | Notes |
|---|---|---|
| Application launches on Quest 3 | `NOT TESTED` | Pending USB/ADB headset connection |
| 6DoF Head tracking | `NOT TESTED` | OpenXR configured (`com.unity.xr.openxr 1.19.1`, `meta-openxr 2.7.1`) |
| Controller ray/grab input | `NOT TESTED` | Pending headset |
| Hand interaction | `NOT TESTED` | Optional permission declared (`required="false"`) |
| Live Mixed Reality Passthrough | `NOT TESTED` | `XRExperienceModeController` sets camera alpha `0`; requires MRUK/OpenXR passthrough feature enabled in Editor XR settings |
| Printed Earth card (`VC-003`) optical QR scan | `NOT TESTED` | `QuestQRTrackingBridge` compiled behind `#if VCXR_META_MRUK` (Horizon OS `v78+` + Spatial Data permission) |
| Printed Skull card (`VC-001`) optical QR scan | `NOT TESTED` | Pending physical card test |
| Printed Solar System card (`VC-004`) optical QR scan | `NOT TESTED` | Pending physical card test |
| Printed Heart card (`VC-002`) optical QR scan | `NOT TESTED` | Pending physical card test |
| Printed Volcano card (`VC-005`) optical QR scan | `NOT TESTED` | Pending physical card test |
| Tracking loss hold & reacquisition | `NOT TESTED` | Logic implemented in `CardRecognitionManager.cs` |
| Manual card/module fallback | `PASS` (Desktop) / `NOT TESTED` (Quest) | Verified across all 6 models (`238` meshes) |
| Component selection & animations | `PASS` (Desktop) / `NOT TESTED` (Quest) | Verified on RTX 4050 URP |
| AI tutor contextual EN/TE RAG | `PASS` (Backend `6/6`) / `NOT TESTED` (Quest LAN) | Local retrieval verified; generative LLM requires local API key env var |
| Telugu font rendering on Android | `NOT TESTED` | Desktop uses Windows OS `Nirmala UI`; for guaranteed Android/Quest 3 Telugu glyphs (without bundling proprietary Windows fonts), add open-source `NotoSansTelugu-Regular.ttf` (SIL OFL 1.1) to `Resources/Fonts/` |
| Measured Quest 3 FPS (target `72 FPS`) | `NOT TESTED` | Measure via Meta VR Developer Hub / OVR Metrics Tool after install |
| Critical runtime errors check (`logcat`) | `NOT TESTED` | Pending install |

## 4. Printed Card Requirements
- Use standard unmodified QR codes (Version ≤ 10, no embedded center logo) generated in `EducationalCards/`:
  - `VCXR|v1|VC-003|earth`
  - `VCXR|v1|VC-001|skull`
  - `VCXR|v1|VC-004|solar-system`
  - `VCXR|v1|VC-002|heart`
  - `VCXR|v1|VC-005|volcano`
- Test **`VC-003` Earth** first in bright, glare-free lighting. If the `27 × 27 mm` ID-1 card QR zone is too small for comfortable detection distance, print an enlarged test sheet (e.g., `60–100 mm` QR) before redesigning final cards.
