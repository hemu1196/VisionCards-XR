# Setup Guide — VisionCards XR

## 1. System 1 Setup (Windows / HP Victus — Unity XR & Blender)

### Verified Prerequisites
- Windows 11 64-bit (Intel Core i5-13420H, RTX 4050 Laptop 6 GB VRAM, 16 GB RAM recommended)
- **Unity `6000.7.1f1` (Unity 6.7 LTS)** with Android Build Support, SDK (`34/36/37`), NDK `r27c`, and OpenJDK `17`
- **Blender `5.3.0`**
- **Git `2.56+`** (+ Git LFS `3.8+`)
- **Python `3.12`** (with Pillow and OpenCV for card/QR validation)
- **Visual Studio Community 2026** or **VS Code**
- **Meta VR Developer Hub `6.6+`** / **Meta Horizon Link** (for Phase 4+ Quest 3 testing)

### Clone & Open
```powershell
git clone https://github.com/hemu1196/VisionCards-XR.git D:\VisionCards-XR
cd D:\VisionCards-XR
git checkout feature/victus-core
```
*(Keep the repository outside OneDrive to prevent `Library/` file-lock conflicts.)*

1. Open **Unity Hub → Add → Add project from disk → `D:\VisionCards-XR\UnityProject`**.
2. Open `Assets/_AnatoCards/Scenes/SkullExplorer.unity`.
3. Press **Play** to launch the interactive multi-domain lab (`VC-001` Skull, `VC-002` Heart, `VC-003` Earth, plus Bonus Brain).

### Rebuild Procedural 3D Assets (Optional)
```powershell
& "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" --background --factory-startup --python "D:\VisionCards-XR\BlenderAssets\Scripts\prepare_earth.py"
```

### Run Automated Unity Validation & Windows Build
Inside Unity Editor:
- **VisionCards XR → Integrate Earth Module (VC-003)**
- **VisionCards XR → Capture Earth Screenshots**
- **VisionCards XR → Run Full VisionCards Validation**
- **VisionCards XR → Build Windows Standalone** → outputs `D:\VisionCards-XR\Builds\Windows\VisionCardsXR.exe`

---

## 2. System 2 Setup (MacBook — Cards, Content, WebDemo & AIKB)

```bash
git clone https://github.com/hemu1196/VisionCards-XR.git
cd VisionCards-XR
git fetch origin
git checkout -b feature/mac-support origin/develop
python3 -m pytest Tests/Content -v
```
*(Read `SharedContracts/` before editing any card IDs, QR payloads, or module schemas.)*

---

## 3. Card Registry Alignment

All cards use **`VCXR|v1|<CARD_ID>|<MODULE_ID>`** QR payloads (ECC Level `M`):
- `VC-001` → `skull`
- `VC-002` → `heart`
- `VC-003` → `earth`
- `VC-004` → `solar-system`
- `VC-005` → `volcano`
