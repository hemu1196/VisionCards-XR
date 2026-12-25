# SharedContracts — VisionCards XR

Official cross-platform data contracts coordinating **System 1 (HP Victus — Unity XR & Blender)** and **System 2 (MacBook — Cards, Bilingual LearningContent, AIKnowledgeBase, WebDemo)**.

---

## Published Files

| File | Purpose |
| --- | --- |
| [card-registry.json](card-registry.json) | Canonical mapping for **`VC-001`..`VC-005`** (`skull`, `heart`, `earth`, `solar-system`, `volcano`), QR payload format (`VCXR\|v1\|<CARD_ID>\|<MODULE_ID>`, ECC `M`), Unity prefab paths, and real implementation status |
| [module.schema.json](module.schema.json) | Schema for educational modules shared between `LearningContent/` and `UnityProject/` |
| [component.schema.json](component.schema.json) | Schema for component-level explanations (Quick / Detailed / Advanced, EN + TE localization, source references, Unity mesh mapping) |
| [ai-contracts.schema.json](ai-contracts.schema.json) | Safe RAG AI context envelope & **strict action allowlist** (no arbitrary C# execution permitted) |

---

## QR Payload Standard (Aligned with MacBook Cards)

```text
VCXR|v1|<CARD_ID>|<MODULE_ID>
```

| Card ID | Module ID | QR Payload | Status |
| --- | --- | --- | --- |
| `VC-001` | `skull` | `VCXR\|v1\|VC-001\|skull` | Unity desktop verified (`50` meshes); Quest 3 tracking pending Phase 4/5 |
| `VC-002` | `heart` | `VCXR\|v1\|VC-002\|heart` | Unity desktop verified (`18` meshes); Quest 3 tracking pending Phase 4/5 |
| `VC-003` | `earth` | `VCXR\|v1\|VC-003\|earth` | Procedural cutaway ready (`6` layers); Unity integration in progress |
| `VC-004` | `solar-system` | `VCXR\|v1\|VC-004\|solar-system` | Content ready (MacBook); 3D module planned Phase 6 |
| `VC-005` | `volcano` | `VCXR\|v1\|VC-005\|volcano` | Content ready (MacBook); 3D module planned Phase 6 |

---

## Branch & Ownership Rules

- **`main`** — protected stable integration branch (no direct force pushes).
- **`develop`** — shared integration branch containing BOTH MacBook content and Victus Unity/Blender code.
- **`feature/victus-core`** — System 1 (HP Victus) active development branch (PRs target `develop`).
- **`feature/mac-support`** — System 2 (MacBook) branch (PRs target `develop`).

**Breaking changes** to any file in `SharedContracts/` must be coordinated between System 1 and System 2 before merging into `develop`.
