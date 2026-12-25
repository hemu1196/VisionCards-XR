# Project Overview — VisionCards XR

## 1. Executive Summary

**VisionCards XR** is an AI-powered, card-based immersive learning platform designed to transform physical educational cards into interactive 3D learning experiences across multiple STEM domains. The initial scope focuses on **five finalized educational modules**:

| Card ID | Module ID | Title | Domain |
|---|---|---|---|
| `VC-001` | `skull` | Human Skull | Anatomy · Osteology |
| `VC-002` | `heart` | Human Heart | Anatomy · Cardiology |
| `VC-003` | `earth` | Earth's Internal Structure | Earth Science · Geophysics |
| `VC-004` | `solar-system` | Solar System | Astronomy · Astrophysics |
| `VC-005` | `volcano` | Volcano | Geology · Volcanology |

## 2. Dual-System Engineering Model

Development is intentionally split across two computers with clear file ownership so lightweight supporting work proceeds in parallel with heavy 3D/XR engineering:

```mermaid
flowchart LR
    S2["System 2 · MacBook\n(feature/mac-support)"] --> OUT2["Cards · Branding · EN/TE Content\n100 Qs · AI KB · WebDemo · Docs · Tests"]
    S1["System 1 · HP Victus\n(develop / Unity branches)"] --> OUT1["UnityProject/ · BlenderAssets/\nQuest 3 Tracking · SharedContracts/"]
    OUT2 -. "Synced contracts" .-> S1
```

## 3. Expected Educational Outcomes

- Improved spatial understanding of internal structures (e.g., heart chambers, Earth layers, volcanic conduits) through visual interaction.
- Clearer concept retention via concise bilingual (English & Telugu) summaries and explicit myth-versus-fact corrections.
- Measurable self-assessment using 100 categorized questions (easy/medium/hard; 5 question types).
- Foundation for trustworthy AI tutoring strictly grounded in verified academic references (OpenStax, USGS, NASA, Smithsonian GVP).

## 4. Scope & Limitations

- **Current Status:** Card printing, educational content, knowledge base, browser concept demo, and automated content tests are **implemented** on `feature/mac-support`.
- **Pending Integration:** Physical card QR payloads (`VCXR|v1|<CARD_ID>|<MODULE_ID>`) and front-side marker zones are **provisional** and have not yet been tested on Meta Quest 3 hardware.
- **No Live LLM:** `AIKnowledgeBase/` is RAG-ready with zero embedded API keys and no active LLM service.
- **No Fabricated XR Metrics:** Unity builds, headset FPS, latency, and optical recognition accuracy are intentionally unreported until tested on HP Victus + Meta Quest 3.
