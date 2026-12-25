# Feature Matrix — Actual vs. Planned Status

This matrix transparently tracks what is **implemented on `feature/mac-support`** versus what is **planned for HP Victus / Meta Quest 3 / future AI backend**.

| Feature | Category | MacBook (`feature/mac-support`) | HP Victus / Future | Notes |
|---|---|---|---|---|
| Primary, light, dark logos & app icon | Branding | **Implemented** | — | SVG + 2× PNG in `EducationalCards/Branding/` |
| GitHub repository banner | Branding | **Implemented** | — | Embedded in `README.md` |
| 5 Double-sided printable cards (85.6 × 54 mm) | Cards | **Implemented** | — | Editable SVGs + PNG previews + individual PDFs |
| Duplex-aligned A4 combined printable PDF | Cards | **Implemented** | — | `VisionCards-XR_All_Cards_A4.pdf` |
| Replaceable visual marker region | Tracking Prep | **Implemented (Placeholder)** | Pending target swap | No fake tracking pattern claimed |
| QR codes encoding `VCXR\|v1\|<ID>\|<slug>` | Tracking Prep | **Implemented (Provisional)** | **Not Validated** | Requires Quest 3 camera test |
| Bilingual EN/TE module JSON database | Content | **Implemented** | Consume via contracts | 5 modules, logical component IDs |
| 100 Verified assessment questions | Assessment | **Implemented** | Optional in-VR quiz UI | 20/module across 5 question types |
| AI Tutor RAG-ready knowledge base | AI Prep | **Implemented (Data Only)** | RAG + LLM backend | 61 docs + 75 FAQs; zero API keys |
| Browser-based concept demo (`WebDemo/`) | Demo | **Implemented** | Optional static deploy | Concept preview only, not XR |
| Automated content validation (`pytest`) | QA | **Implemented** | Extend in Unity CI | Schema, ID, answer, asset checks |
| Manual XR & card recognition checklists | QA | **Implemented (Docs)** | Execute on Quest 3 | **No XR tests passed on Mac** |
| Unity XR project (`UnityProject/`) | XR App | Out of Scope | **Planned / Not Started** | Owned by HP Victus agent |
| Blender 3D models (`BlenderAssets/`) | 3D Assets | Out of Scope | **Planned / Not Started** | Owned by HP Victus agent |
| Meta Quest 3 passthrough tracking | Hardware XR | Out of Scope | **Planned / Not Started** | To be verified on Quest 3 |
| Live AI Tutor LLM API | AI Backend | Out of Scope | **Planned / Not Started** | No paid API selected yet |
