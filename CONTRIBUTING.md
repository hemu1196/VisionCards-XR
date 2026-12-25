# Contributing to VisionCards XR

Thank you for contributing to **VisionCards XR**! To keep parallel development across **System 1 (HP Victus)** and **System 2 (MacBook)** conflict-free, please follow these ownership and Git rules.

---

## Branching Workflow

| Branch | Purpose | Push Rule |
| --- | --- | --- |
| `main` | Stable presentation branch | **Protected** — merge via PR only, never force-push |
| `develop` | Shared integration branch (MacBook + Victus) | Target branch for all feature PRs |
| `feature/victus-core` | System 1 (HP Victus) Unity/Blender/XR development | Active Victus working branch |
| `feature/mac-support` | System 2 (MacBook) cards, content, AIKB, WebDemo | Active MacBook working branch |

---

## Directory Ownership

### System 1 (HP Victus — Unity XR & Blender)
- `UnityProject/`
- `BlenderAssets/`
- `MotionCapture/`
- `SharedContracts/` *(coordinate breaking changes with System 2 first!)*
- Technical docs: `DEVELOPMENT_LOG.md`, `Documentation/ANATOMY_ARCHITECTURE.md`, `Documentation/BLENDER_PIPELINE.md`, `Documentation/UNITY_SETUP.md`, `Documentation/XR_INTEGRATION_PLAN.md`, `Documentation/AI_INTEGRATION_PLAN.md`, `Documentation/CARD_RECOGNITION_PLAN.md`

### System 2 (MacBook — Cards, Content, WebDemo & AIKB)
- `README.md`
- `EducationalCards/`
- `LearningContent/`
- `WebDemo/`
- `AIKnowledgeBase/`
- `Documentation/Product/`
- `Documentation/UserGuides/`
- `Tests/Content/`

**Rule:** Never overwrite another system's owned directories without explicit coordination.

---

## Commit & Asset Standards

- Always commit verified milestones with clear Conventional Commits (`feat:`, `fix:`, `docs:`, `test:`, `chore:`).
- Never commit secrets, `.env` files, API keys, `Library/`, `Temp/`, `Logs/`, `Builds/`, APKs, or executables.
- Document every third-party 3D/audio/image asset in `ASSET_LICENSES.md` with original URL, author, and license.
- Files larger than **25 MB** should be tracked with **Git LFS** (or stored outside Git with a documented download script).
- Never claim Meta Quest 3 or optical tracking tests succeeded unless physically verified on the headset.
