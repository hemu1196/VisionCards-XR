<p align="center">
  <img src="EducationalCards/Branding/github-banner.svg" alt="VisionCards XR Banner" width="100%" />
</p>

<h1 align="center">VisionCards XR</h1>

<p align="center">
  <strong>AI-Powered Card-Based Immersive Learning Platform for Multi-Domain Education Using Augmented and Virtual Reality</strong>
</p>

<p align="center">
  <img alt="Status" src="https://img.shields.io/badge/status-active%20development-0E7C7B?style=flat-square" />
  <img alt="Modules" src="https://img.shields.io/badge/cards-5%20finalized-0F1F3D?style=flat-square" />
  <img alt="Questions" src="https://img.shields.io/badge/question%20bank-100%20verified-2B6CB0?style=flat-square" />
  <img alt="Languages" src="https://img.shields.io/badge/languages-English%20%7C%20Telugu-C46A2B?style=flat-square" />
  <img alt="Branch" src="https://img.shields.io/badge/mac--support-feature%2Fmac--support-4F5D75?style=flat-square" />
</p>

---

## 1. Project Introduction

**VisionCards XR** is an academic multi-domain learning platform designed to transform physical educational cards into interactive 3D Augmented, Virtual, and Mixed Reality learning experiences. By pairing tangible **85.6 mm × 54 mm** printed cards with structured bilingual content (English & Telugu), verified assessments, a planned AI tutor grounded in Retrieval-Augmented Generation (RAG), and a target **Meta Quest 3** Unity application, VisionCards XR aims to make complex anatomy, earth science, astronomy, and geology concepts easier to visualize and retain.

> **Transparency Note:** This repository is developed simultaneously across two systems:
> - **System 1 (HP Victus laptop):** Unity, Blender, XR configuration, Quest 3 tracking validation, and builds (not yet pushed to this repository on `feature/mac-support`).
> - **System 2 (MacBook):** Branding, physical printable cards, structured bilingual educational content, 100-question assessment bank, AI tutor knowledge base, lightweight browser concept demo, product documentation, and content validation tests.
>
> All unimplemented XR, Unity, headset tracking, and live AI tutor features are explicitly labeled as **Planned** or **In Development**.

---

## 2. Problem Statement

Traditional textbook diagrams struggle to convey three-dimensional spatial relationships — such as the internal chambers of the human heart, the concentric thermal layers of Earth, orbital mechanics of the Solar System, cranial bone sutures, or magma pathways inside a volcano. Conversely, standalone VR applications often isolate students from physical classroom materials and lack structured, curriculum-aligned assessments or regional-language support.

## 3. Proposed Solution

VisionCards XR bridges **physical learning materials** and **immersive spatial computing** through:

1. **Tangible Double-Sided Cards:** Five standardized printable cards carrying unique identifiers (`VC-001`–`VC-005`), replaceable visual marker areas, and QR codes.
2. **Structured Bilingual Knowledge:** Student-friendly explanations, component definitions, misconceptions, glossaries, and 100 assessment questions in **English and Telugu**.
3. **Interactive 3D & MR Visualization *(Planned on Quest 3)*:** Scanning a physical card in Unity/Meta Quest 3 will anchor and display its corresponding 3D educational model with layer/component inspection.
4. **Grounded AI Tutor *(Knowledge Base Ready; LLM Backend Planned)*:** A curated, citation-backed knowledge base prepared for future RAG indexing so student questions receive verified, hallucination-resistant answers.
5. **Lightweight Browser Concept Demo:** An accessible HTML/CSS/JS interactive preview demonstrating the five cards, animated diagrams, bilingual notes, and sample quizzes without requiring Unity or a headset.

---

## 4. Project Objectives

- Design standardized, print-ready double-sided educational cards with clear marker zones replaceable by the Unity tracking pipeline.
- Build a validated, bilingual (English & Telugu) multi-domain learning content database using logical component IDs decoupled from engine internals.
- Author 100 verified assessment questions (20 per module) covering MCQ, True/False, identify-the-structure, conceptual, and application types.
- Prepare a clean, citation-backed AI knowledge base (75+ verified FAQs across 5 modules) ready for future RAG integration with zero embedded API keys.
- Deliver a lightweight browser-based concept demonstration for faculty review and non-XR access.
- Support smooth two-computer collaboration with clear file ownership boundaries and automated content validation tests.

---

## 5. Five Finalized Educational Modules

All cards, educational content, assessments, AI knowledge records, and demos use these exact identifiers:

| Card ID | Module ID | Title | Subject Category | Accent | Content & Assessments |
|---|---|---|---|---|---|
| `VC-001` | `skull` | **Human Skull** | Anatomy · Osteology | `#4F5D75` | 8 logical components · 20 questions · 15 FAQs |
| `VC-002` | `heart` | **Human Heart** | Anatomy · Cardiology | `#A63A50` | 8 logical components · 20 questions · 15 FAQs |
| `VC-003` | `earth` | **Earth's Internal Structure** | Earth Science · Geophysics | `#2B6CB0` | 7 logical components · 20 questions · 15 FAQs |
| `VC-004` | `solar-system` | **Solar System** | Astronomy · Astrophysics | `#1E3A5F` | 10 logical components · 20 questions · 15 FAQs |
| `VC-005` | `volcano` | **Volcano** | Geology · Volcanology | `#B45309` | 8 logical components · 20 questions · 15 FAQs |

---

## 6. Key Features

### Implemented on `feature/mac-support`
- Brand identity system (primary, light, dark logos, app icon, GitHub banner, guidelines).
- Five double-sided **85.6 mm × 54 mm** cards in editable SVG, high-DPI PNG previews, individual 2-page PDFs, and a duplex-aligned A4 printable sheet.
- Provisional QR codes (`VCXR|v1|<CARD_ID>|<MODULE_ID>`) and replaceable tracking marker zones.
- Structured JSON educational content for all 5 modules with English and Telugu explanations, objectives, facts, real-world examples, misconceptions, glossaries, and verified references.
- 100 validated assessment questions (20/module) across 5 question types and 3 difficulty levels.
- AI Tutor RAG-ready knowledge base (`knowledge.md`, `knowledge.json`, `faqs.json`) with 75 verified student Q&As.
- Responsive browser-based **concept demonstration** (`WebDemo/`) with interactive card flip, animated SVG/Canvas diagrams, bilingual toggle, sample quizzes, and architecture views.
- Complete product and user-guide documentation suite (`Documentation/Product/`, `Documentation/UserGuides/`).
- Automated Python/pytest content validation suite and manual XR/accessibility checklists (`Tests/Content/`).

### Planned (HP Victus / Future Backend)
- Unity XR project (`UnityProject/`) and Blender 3D educational assets (`BlenderAssets/`).
- Optical marker/QR recognition validation on physical **Meta Quest 3** passthrough cameras.
- Interactive 3D manipulation (grab, rotate, scale, cutaway/explode layers) and spatial audio.
- Future RAG retrieval service + LLM tutor backend connected to `AIKnowledgeBase/` (no paid service or API keys configured yet).

---

## 7. Technology Stack

| Layer | Technologies | Status |
|---|---|---|
| **Cards & Branding** | SVG, HTML/CSS Print Media, Headless Chrome PDF/PNG, Python `qrcode` | Implemented |
| **Educational Data & AI KB** | JSON, Markdown, JSON Schema | Implemented |
| **Browser Concept Demo** | HTML5, CSS3, Vanilla ES Modules JavaScript, SVG & Canvas 2D | Implemented |
| **Content QA & Validation** | Python 3, `pytest`, `jsonschema`, Pillow | Implemented |
| **3D Assets & XR App** | Blender, Unity, OpenXR / Meta XR SDK *(Victus System)* | Planned |
| **Target Hardware** | Meta Quest 3 (Mixed Reality passthrough) | Planned |
| **AI Tutor Service** | Vector Index + RAG over `AIKnowledgeBase/` + LLM API | Planned |

---

## 8. System Architecture

```mermaid
flowchart LR
    subgraph Physical["Physical Layer"]
        C["Printed VisionCards\n85.6 × 54 mm (VC-001..VC-005)\nMarker Zone + QR"]
    end

    subgraph MacBook["System 2 · MacBook (Implemented)"]
        LC["LearningContent/\nBilingual JSON + 100 Qs"]
        KB["AIKnowledgeBase/\nRAG-Ready Docs + 75 FAQs"]
        WD["WebDemo/\nBrowser Concept Demo"]
        EC["EducationalCards/\nSVG · PNG · PDF · QR"]
    end

    subgraph Victus["System 1 · HP Victus (Planned)"]
        UN["Unity XR App\nMeta Quest 3"]
        BL["Blender 3D Models\nLogical Component Mapping"]
        TR["Card Tracking & Anchor\nValidation Pipeline"]
    end

    subgraph FutureAI["AI Backend (Planned)"]
        RAG["RAG Retriever +\nGrounded Tutor API"]
    end

    EC --> C
    C -. "Target camera scan" .-> TR
    TR -. "Resolves Card ID" .-> UN
    BL -. "3D prefabs" .-> UN
    LC --> WD
    LC -. "Shared contracts" .-> UN
    KB -. "Indexed chunks" .-> RAG
    RAG -. "Cited EN/TE answers" .-> UN
```

---

## 9. Application Workflow

```mermaid
flowchart TD
    A["Student selects physical card\n(e.g., VC-002 Human Heart)"] --> B["Read short intro, 3 objectives\nand usage instructions on card back"]
    B --> C{"Learning Mode"}
    C -->|"Browser Concept Demo\n(Available Now)"| D["Open WebDemo/ in browser\nFlip card · View animated diagram\nToggle EN/TE · Take sample quiz"]
    C -->|"Meta Quest 3 XR App\n(Planned on Victus)"| E["Point headset at card marker zone"]
    E --> F["Resolve Card ID & load mapped 3D model"]
    F --> G["Inspect anatomical/scientific components\nAsk grounded AI Tutor questions"]
    D --> H["Complete module quiz & review explanations"]
    G --> H
```

---

## 10. Physical Card Concept

Each physical card conforms to the **ISO/IEC 7810 ID-1** standard (`85.6 mm × 54.0 mm`, `3.18 mm` corner radius), making it durable, pocket-sized, and easy to print in bulk on A4 cardstock.

- **Front Side:** VisionCards XR logo, module title, subject category, original educational illustration, unique Card ID (`VC-001`–`VC-005`), and a clearly bounded **replaceable visual marker area**.
- **Back Side:** Brief topic introduction, three key learning objectives, card usage instructions, unique Card ID, and a vector **QR code** encoding `VCXR|v1|<CARD_ID>|<MODULE_ID>`.

> **Validation Status:** The QR codes and marker regions are **provisional** and have **not yet been validated with Meta Quest 3 tracking**. The dashed marker zone is intentionally isolated so the HP Victus agent can swap in finalized tracking targets without redesigning card layouts.

---

## 11. AI Integration Plan

1. **Knowledge Preparation *(Completed)*:** Clean Markdown documents, structured JSON records, misconception corrections, and 75 verified bilingual FAQs under `AIKnowledgeBase/`, annotated with `doc_id`, `module_id`, `component_id`, and authoritative source URLs.
2. **Indexing & Retrieval *(Planned)*:** Chunk documents by `component_id` and generate embeddings in a lightweight vector store (local or cloud, no paid API hardcoded here).
3. **Grounded Generation *(Planned)*:** Enforce citation-first prompting so the tutor explains concepts strictly from verified records, responds in English or Telugu, and avoids hallucinated scientific claims.
4. **Security Hygiene:** Zero API keys or credentials are stored in this repository.

## 12. Meta Quest 3 Integration Plan

- **Phase 1 (HP Victus):** Establish `UnityProject/`, `BlenderAssets/`, and `SharedContracts/` mapping logical component IDs (e.g., `heart.left-ventricle`) to actual 3D mesh transforms.
- **Phase 2:** Validate physical card detection (QR / image target / fiducial marker) under classroom lighting conditions using the scenarios in `Tests/Content/CARD_RECOGNITION_TEST_SCENARIOS.md`.
- **Phase 3:** Build interactive MR placement, grab/rotate/scale gestures, layer isolation, and bilingual floating info panels.
- **Phase 4:** Execute `Tests/Content/MANUAL_XR_TESTING_CHECKLIST.md` directly on Quest 3 hardware.

---

## 13. Repository Structure

```text
VisionCards-XR/
├── README.md                           # Project overview and documentation hub
├── EducationalCards/
│   ├── Branding/                       # Logos (primary/light/dark), icon, banner, guidelines
│   ├── Designs/                        # Editable front & back SVGs (85.6 × 54 mm)
│   ├── Previews/                       # High-DPI PNG previews + overview sheet
│   ├── Printable/                      # Individual 2-page PDFs + duplex A4 sheet
│   ├── Markers/                        # Provisional QR SVGs/PNGs + marker-registry.json
│   ├── scripts/                        # Reproducible Python generators (branding, cards, data)
│   └── card-registry.json              # Authoritative Mac-side registry reference
├── LearningContent/
│   ├── index.json                      # Master index of 5 modules & 100 questions
│   ├── schema/                         # Reference JSON schemas (module & questions)
│   ├── skull/                          # VC-001 module.json + questions.json
│   ├── heart/                          # VC-002 module.json + questions.json
│   ├── earth/                          # VC-003 module.json + questions.json
│   ├── solar-system/                   # VC-004 module.json + questions.json
│   └── volcano/                        # VC-005 module.json + questions.json
├── WebDemo/                            # Lightweight browser concept demo (no Unity required)
│   ├── index.html
│   ├── styles.css
│   ├── app.js
│   ├── data/content.js                 # Synced from LearningContent/
│   ├── assets/                         # Branding & card artwork
│   ├── package.json
│   └── DEPLOYMENT.md                   # Static hosting guide (manual deploy)
├── AIKnowledgeBase/
│   ├── README.md                       # RAG schema & indexing guide
│   ├── index.json
│   └── {skull,heart,earth,solar-system,volcano}/
│       ├── knowledge.md
│       ├── knowledge.json
│       └── faqs.json                   # 15 verified Q&As per module (75 total)
├── Documentation/
│   ├── Product/                        # Problem, overview, reqs, use cases, matrix, scripts
│   └── UserGuides/                     # Card usage & student guides
└── Tests/
    └── Content/                        # pytest validation suite & manual XR/a11y checklists
```

*(Note: `UnityProject/`, `BlenderAssets/`, `MotionCapture/`, `Builds/`, and `SharedContracts/` are reserved for System 1 / HP Victus.)*

---

## 14. Development Setup (System 2 — MacBook)

### Prerequisites
- Git 2.x, Python 3.10+, Google Chrome (for SVG→PNG/PDF regeneration)
- Optional: Node.js & npm (for `npm run dev` convenience script)
- Python packages: `qrcode`, `jsonschema`, `pytest`, `Pillow`

> Do **not** install Unity, Blender, Android SDK, or Meta Quest SDK on the MacBook workflow.

### Clone & Work on Feature Branch
```bash
git clone https://github.com/hemu1196/VisionCards-XR.git
cd VisionCards-XR
git fetch origin
git checkout -b feature/mac-support origin/main   # Switch base to origin/develop once published
```

### Run the Browser Concept Demo
```bash
cd WebDemo
python3 -m http.server 8080
# Open http://localhost:8080
```

### Run Content Validation Tests
```bash
python3 -m pytest Tests/Content -v
```

### Regenerate Branding, Cards & Demo Data
```bash
python3 EducationalCards/scripts/generate_branding.py
python3 EducationalCards/scripts/generate_cards.py
python3 EducationalCards/scripts/sync_webdemo_data.py
```

---

## 15. Team Collaboration Workflow

| System | Branch / Ownership | Allowed Paths |
|---|---|---|
| **System 1 (HP Victus)** | `develop` & Unity feature branches | `UnityProject/`, `BlenderAssets/`, `MotionCapture/`, `Builds/`, `SharedContracts/`, technical XR docs |
| **System 2 (MacBook)** | `feature/mac-support` | `README.md`, `EducationalCards/`, `LearningContent/`, `WebDemo/`, `AIKnowledgeBase/`, `Documentation/Product/`, `Documentation/UserGuides/`, `Tests/Content/` |

- Never force-push or push directly to `main`.
- Read `SharedContracts/` when published by HP Victus; coordinate before changing any shared schema.
- Open pull requests targeting `develop` once the HP Victus agent publishes `develop`.

---

## 16. Development Roadmap

- [x] **M1 — Identity & Docs:** Brand guidelines, logos, banner, README, product documentation
- [x] **M2 — Physical Cards:** 5 double-sided SVGs, PNG previews, QR placeholders, individual & A4 PDFs
- [x] **M3 — Educational Content:** Bilingual EN/TE module JSONs + 100 verified assessment questions
- [x] **M4 — AI Knowledge Base:** RAG-ready Markdown/JSON docs + 75 verified FAQs
- [x] **M5 — Browser Concept Demo:** Responsive interactive web demo with animated SVG/Canvas visuals
- [x] **M6 — Content QA:** Automated pytest validation & manual XR/accessibility checklists
- [ ] **M7 — Shared Contracts Sync:** Align Mac JSON/QR payloads with HP Victus `SharedContracts/`
- [ ] **M8 — Unity & Blender Integration:** Build 3D models & Quest 3 passthrough scene *(HP Victus)*
- [ ] **M9 — Hardware Tracking Validation:** Verify card recognition & QR reading on Quest 3 *(HP Victus)*
- [ ] **M10 — RAG AI Tutor Service:** Connect `AIKnowledgeBase/` to a secure backend tutor API

---

## 17. Actual Implementation Status

| Component | Status | Notes |
|---|---|---|
| Branding & Logo Suite | **Completed** | SVG + 2x PNG generated via headless Chrome |
| Five Printable Cards | **Completed (Draft Tracking)** | Marker region & QR payload pending Quest 3 validation |
| Bilingual Content Database | **Completed** | 5 modules, logical component IDs, EN + TE |
| 100-Question Bank | **Completed** | Automated schema & ID validation passes |
| AI Knowledge Base | **Completed** | Ready for RAG indexing; no live LLM connected |
| Browser Concept Demo | **Completed** | Concept demo only; does not perform XR tracking |
| Unity XR Project & 3D Assets | **Not Started (Victus)** | Owned by HP Victus agent |
| Meta Quest 3 Build & Testing | **Not Started (Victus)** | No XR test results claimed on MacBook |

---

## 18. Asset Credits & Licences

- **Original Illustrations & Icons:** Created specifically for VisionCards XR as clean procedural SVG vector artwork (`EducationalCards/Branding/`, `EducationalCards/Designs/`, `WebDemo/`). No copyrighted third-party images are bundled.
- **Educational References:** Explanations are written originally and informed by verified open academic sources:
  - OpenStax *Anatomy and Physiology 2e* (CC BY 4.0) — Human Skull & Human Heart
  - USGS (Public Domain) — Earth's Internal Structure & Volcano
  - NASA Science / Solar System Exploration (Public Domain) — Solar System & Earth
  - Smithsonian Global Volcanism Program — Volcano case studies
- **Typography:** Uses standard system fonts (`Avenir Next`, `Helvetica Neue`, `SF Mono`, `Kohinoor Telugu`).

---

## 19. Previews

### Printable Card Deck (`VC-001`–`VC-005`)

<p align="center">
  <img src="EducationalCards/Previews/cards-overview.png" alt="Overview of the five VisionCards XR educational cards" width="96%" />
</p>

### Web Experience 2.0 — Browser Concept Demo (`WebDemo/`)

Genuine screenshots captured via headless Chrome + Playwright (`WebDemo/screenshots/`). Browser simulations only — **no Unity/Meta Quest 3 headset screenshots exist yet**.

| Homepage Hero (Light) | 3D Earth Explorer (Exploded + Compare) |
|---|---|
| <img src="WebDemo/screenshots/01_homepage_hero.png" alt="VisionCards XR Web Experience 2.0 Hero" width="100%" /> | <img src="WebDemo/screenshots/03_explorer_earth.png" alt="Interactive 3D Earth layers explorer" width="100%" /> |

| Solar System Orbital Explorer | Physical Card Simulator (Browser Simulation) |
|---|---|
| <img src="WebDemo/screenshots/05_explorer_solar_system.png" alt="Solar System orbital simulation and size comparison" width="100%" /> | <img src="WebDemo/screenshots/08_card_simulation.png" alt="Virtual desk browser card simulation" width="100%" /> |

| Telugu Interface (`తెలుగు`) | Faculty Presentation Mode |
|---|---|
| <img src="WebDemo/screenshots/11_telugu_interface.png" alt="VisionCards XR Telugu language interface" width="100%" /> | <img src="WebDemo/screenshots/13_presentation_mode.png" alt="Fullscreen faculty presentation mode" width="100%" /> |

*Presentation display order (defined only in `WebDemo/js/config.js`; Card IDs unchanged): `1. Inside Our Earth (VC-003)` · `2. Beyond the Bones (VC-001)` · `3. Journey Through Space (VC-004)` · `4. The Rhythm of Life (VC-002)` · `5. Beneath the Volcano (VC-005)`.*
