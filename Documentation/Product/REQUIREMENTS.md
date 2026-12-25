# System Requirements — VisionCards XR

Requirements are categorized as **Implemented (MacBook)**, **Planned (HP Victus / Unity)**, or **Future (AI Backend)**.

## 1. Functional Requirements

| ID | Requirement | Priority | Status |
|---|---|---|---|
| FR-01 | Maintain five finalized unique card/module identifiers (`VC-001`–`VC-005`). | Must | Implemented |
| FR-02 | Provide double-sided ISO/IEC 7810 ID-1 (`85.6 × 54 mm`) cards in editable SVG, PNG previews, individual PDFs, and combined A4 duplex PDF. | Must | Implemented |
| FR-03 | Include a clearly bounded, replaceable visual marker region on every card front and a provisional QR code on every card back. | Must | Implemented (Tracking Pending) |
| FR-04 | Deliver bilingual (**English & Telugu**) educational content for all five modules using logical component IDs decoupled from Unity meshes. | Must | Implemented |
| FR-05 | Provide 20 verified questions per module (100 total) spanning MCQ, True/False, Identify Structure, Conceptual, and Application types. | Must | Implemented |
| FR-06 | Offer a lightweight, responsive browser-based concept demo with card flipping, animated SVG/Canvas diagrams, bilingual toggle, and interactive quiz. | Should | Implemented |
| FR-07 | Maintain a RAG-ready knowledge base (`AIKnowledgeBase/`) with at least 15 verified student FAQs per module and source citations. | Should | Implemented |
| FR-08 | Detect physical VisionCards via Meta Quest 3 passthrough cameras and resolve their Card ID reliably. | Must | Planned (Victus) |
| FR-09 | Load corresponding Blender/Unity 3D educational models and allow grab, rotate, scale, and component highlight interactions. | Must | Planned (Victus) |
| FR-10 | Provide grounded EN/TE AI tutor responses referencing `AIKnowledgeBase/` citations and refusing unsupported claims. | Could | Future (RAG Backend) |

## 2. Non-Functional Requirements

| ID | Category | Requirement | Target / Verification |
|---|---|---|---|
| NFR-01 | Portability | MacBook workflow must run without Unity, Blender, Android SDK, or Meta Quest SDK. | Verified (Python 3 + Chrome + Static HTML) |
| NFR-02 | Print Quality | Cards must export at exact physical scale (`85.6 × 54 mm`) with crisp vector QR codes and `≥ 3.5 mm` safe margin. | Verified via `@page` vector PDF generation |
| NFR-03 | Data Integrity | All Card IDs, Question IDs, FAQ `doc_id`s, answer mappings, and `component_id` references must pass automated validation. | Enforced by `Tests/Content/test_content_validation.py` |
| NFR-04 | Accessibility | High-contrast palette, keyboard-flippable cards, semantic headings, alt text, and readable Telugu font shaping. | Checklist in `Tests/Content/ACCESSIBILITY_CHECKLIST.md` |
| NFR-05 | Security | Zero API keys, tokens, or credentials stored in repository code or knowledge base files. | Audited; no LLM service integrated yet |
| NFR-06 | Honesty / Transparency | UI, README, and docs must clearly distinguish concept demos and provisional markers from validated XR builds. | Enforced across all deliverables |
| NFR-07 | XR Performance *(Planned)* | Maintain comfortable frame rate and stable card tracking on Meta Quest 3 under typical classroom lighting. | To be measured on HP Victus + Quest 3 |
