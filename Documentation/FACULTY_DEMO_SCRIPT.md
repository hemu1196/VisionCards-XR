# VisionCards XR — 5–7 Minute Faculty Presentation Script

**Mixed Presentation Sequence:** `VC-003` Earth → `VC-001` Skull → `VC-004` Solar System → `VC-002` Heart → `VC-005` Volcano  
*(Optional Bonus: Human Brain — 144 mapped meshes)*

---

## Pre-Demo Checklist (2 min before faculty arrives)
1. Start AI backend on HP Victus:
   ```powershell
   python D:\VisionCards-XR\AIBackend\server.py
   ```
   Confirm `136 verified KB entries` printed on console. (If an LLM key is exported via env vars, note `source_mode = generative_llm`; otherwise state honestly it is running in **verified offline local RAG mode**.)
2. Launch `D:\VisionCards-XR\Builds\Windows\VisionCardsXR.exe` (or Quest 3 APK if connected).
3. Place the 5 printed cards in sequence: Earth, Skull, Solar System, Heart, Volcano.

## Live Demo Beats (5–7 minutes)
| Time | Step | Action | Key Talking Point |
|---|---|---|---|
| `0:00` | Launch & Menu | Show **VisionCards XR** Main Menu & **Settings** | Academic project `23CSE375`: single reusable multi-domain XR platform built from one shared architecture. |
| `0:30` | Mode Switch | Show **Virtual Science Lab** ↔ **Mixed Reality (Passthrough)** toggle | Live mode switch with zero restart; transparent camera clear color passes real world through on Quest 3. |
| `0:55` | **1. Earth (`VC-003`)** | Click **Present** (or scan `VCXR\|v1\|VC-003\|earth`). Drag **Explode** slider, select **Outer Core**. | Procedural 6-layer cutaway facing camera (`18,880` tris). Liquid Fe-Ni outer core drives geodynamo; schematic thickness disclaimer noted. |
| `1:50` | **2. Skull (`VC-001`)** | Next card → click **Frontal Bone** or **Mandible**, try **Isolate** & **Color-Code**. | Real Z-Anatomy / BodyParts3D extract: `50` mapped meshes (`22` bones + `28` teeth), `0` unmapped, TA2/OpenStax verified. |
| `2:45` | **3. Solar System (`VC-004`)** | Next card → adjust **Speed** slider, pause/resume. | Keplerian-ordered revolution, Venus retrograde spin, Uranus ~98° axial tilt, cyan `LineRenderer` orbits, explicit schematic scale note. |
| `3:35` | **4. Heart (`VC-002`)** | Next card → toggle **Play** on Heartbeat Cycle, select **Left Ventricle**. | `18` cardiac meshes; simplified rhythmic pulse with clear disclaimer that blue coloring is symbolic and it is not a clinical simulator. |
| `4:20` | **5. Volcano (`VC-005`)** | Next card → step eruption cycle & briefly explode strata. | Clean half-cutaway stratovolcano: magma vs lava distinction, central conduit, side vent, sculpted slope flow, `maxParticles=32` plume. |
| `5:00` | **AI Tutor** | Open **AI Tutor**, ask *"Show me Saturn"* or *"Why is Earth's outer core liquid?"* | Context-aware RAG over `136` verified docs/FAQs. Safe command allowlist highlights Saturn — zero arbitrary code execution! |
| `5:40` | **EN / తెలుగు Switch** | Toggle **EN / తెలుగు** in top bar & ask a Telugu question. | Bilingual English + Telugu learning content (`5` modules, `100` questions) bundled offline. |
| `6:10` | **Quiz & Progress** | Show Quiz tab + **Progress** drawer revision suggestions. | Local adaptive progress tracking without requiring login. Close with syllabus alignment (`SYLLABUS_ALIGNMENT.md`). |

## Reliable Fallback
If physical card lighting fails or Wi-Fi drops during presentation:
- Click **Present ► Next** (manual fallback uses the exact same module loader & `IAnatomyCommandSink`).
- `AITutorClient` automatically falls back to bundled offline `LearningContent/` if `AIBackend/server.py` is unreachable.
