# Reusable Anatomy Architecture – AnatoCards AI-XR

**Design Goal:** Support multiple anatomical systems (Skull, Heart, Brain — and future Lungs/Skeleton) through a single modular Unity XR-ready architecture without hardcoding skull-specific object names.

---

## 1. Layered Architecture Overview

```mermaid
flowchart TD
    UI["Desktop HUD / Future XR World-Space UI"] --> Sink["IAnatomyCommandSink"]
    AI["Future AI Tutor (Validated JSON Allowlist)"] --> Val["AnatomyAIActionValidator"]
    Val --> Sink
    Input["Mouse/Keyboard (Future: XR Controllers / Hands / Voice)"] --> Sel["BoneSelectionController / OrbitCameraController"]
    Sel --> Sink
    Sink --> App["AnatomyLabAppController"]
    App --> Lib["AnatomyModelLibrary (Load/Unload Active Prefab)"]
    App --> Model["AnatomyModelController (Cached Parts & Lookup)"]
    App --> Viz["VisualizationController (URP Clip / Transparency / Color-Coding)"]
    App --> Exp["ExplodedViewController (Reversible Radial Displacement)"]
    App --> Meas["MeasurementToolController (Model-Based Distance Estimate)"]
    App --> Learn["GuidedExplorationController (JSON Lessons)"]
    App --> Quiz["AssessmentManager (Offline Rule-Based Quiz)"]
    App --> Cards["AnatomyCardCatalog (Card ID -> Model Mapping)"]
    App --> Lbl["AnatomyLabelController (Leader Lines + De-Overlap)"]
```

---

## 2. Core Modules & Responsibilities

| Module | Script(s) | Key Responsibility |
| --- | --- | --- |
| **Contracts & Interfaces** | `Scripts/Core/AnatomyContracts.cs` | Shared enums (`LearningMode`, `VisualizationMode`, `CrossSectionAxis`), `IAnatomyCommandSink`, model catalog, and physical card records |
| **Model Library** | `Scripts/Library/AnatomyModelLibrary.cs` | Loads **only one active model prefab** from `Resources/AnatomyModels/`, destroys previous instance and calls `Resources.UnloadUnusedAssets()` |
| **Anatomy Data & Lookup** | `Scripts/Anatomy/AnatomyData.cs`, `AnatomyModelController.cs` | Parses verified TA2/OpenStax JSON, builds O(1) lookup dicts by both `objectName` and stable `structureId` (`SKL_*`, `HRT_*`, `BRN_*`), caches transforms/renderers/colliders |
| **URP Visualization** | `Scripts/Interaction/VisualizationController.cs`, `Shaders/AnatomyClippedLit.shader`, `AnatomyClippedTransparent.shader` | Shared opaque/transparent URP shaders with stereo instancing + `MaterialPropertyBlock` (zero runtime material cloning!) for cross-section clipping, transparency, color coding, and cyan selection highlight |
| **Interaction Tools** | `OrbitCameraController.cs`, `BoneSelectionController.cs`, `ExplodedViewController.cs`, `MeasurementToolController.cs` | Spherical quaternion orbit camera (Input System), raycast picking against pre-baked `MeshCollider`s, smooth reversible exploded view, 2-point distance estimate |
| **Guided Learning & Assessment** | `GuidedExplorationController.cs`, `AssessmentManager.cs` | JSON-driven lessons with highlights/labels/explode steps; offline rule-based quiz supporting Multiple Choice, Identify Highlighted, and Click3D questions + incorrect review |
| **Physical Card Mapping** | `AnatomyCardCatalog.cs`, `Resources/AnatomyData/anatomy_cards.json` | Maps `ANATO-SKULL-001`, `ANATO-HEART-001`, `ANATO-BRAIN-001` to models, lessons, and QR payloads (Phase 4 MRUK-ready) |
| **AI Action Safety** | `Scripts/AI/AnatomyAIContracts.cs` | Defines `AnatomyAIContext` snapshot and `AnatomyAIActionValidator` allowlist rejecting unrecognized/arbitrary actions |
| **HUD Presentation** | `AnatomyLabHudController.cs`, `AnatomyLabelController.cs` | Tabbed dark-navy/cyan educational UI (`Explore`, `Viz`, `Library`, `Learn`, `Quiz`, `Compare`), screen-space labels with thin cyan leader lines and 3-pass vertical de-overlapping |

---

## 3. Why `MaterialPropertyBlock` + Two Shared Shaders?

In Phase 1, selecting a bone swapped `Renderer.sharedMaterial` to a single highlight material. In Phase 2, adding **cross-section clipping**, **color-coding**, **per-bone transparency**, and **multi-structure lesson highlighting** would normally trigger up to `144` cloned `Material` instances per model (hurting memory and draw calls on Quest 3). Using **`MaterialPropertyBlock`** with only **two shared materials** (`Mat_AnatomyOpaque`, `Mat_AnatomyTransparent`) keeps GPU memory clean, eliminates runtime material leaks, and supports SRP/GPU instancing and stereo rendering cleanly.

---

## 4. Stable Identifier Convention

Every anatomical structure uses a model-prefixed uppercase ID independent of Blender mesh naming:
- **Skull:** `SKL_FRONTAL`, `SKL_PARIETAL`, `SKL_TEMPORAL`, `SKL_OCCIPITAL`, `SKL_SPHENOID`, `SKL_ETHMOID`, `SKL_NASAL`, `SKL_ZYGOMATIC`, `SKL_MAXILLA`, `SKL_MANDIBLE`, `SKL_LACRIMAL`, `SKL_PALATINE`, `SKL_VOMER`, `SKL_INF_CONCHA`, `SKL_TEETH`
- **Heart:** `HRT_RIGHT_ATRIUM`, `HRT_LEFT_ATRIUM`, `HRT_RIGHT_VENTRICLE`, `HRT_LEFT_VENTRICLE`, `HRT_PULMONARY_TRUNK`, `HRT_TRICUSPID_VALVE`, `HRT_MITRAL_VALVE`, `HRT_PULMONARY_VALVE`, `HRT_AORTIC_VALVE`, `HRT_PAPILLARY_LEFT`, `HRT_PAPILLARY_RIGHT`
- **Brain:** `BRN_FRONTAL_LOBE`, `BRN_PARIETAL_LOBE`, `BRN_TEMPORAL_LOBE`, `BRN_OCCIPITAL_LOBE`, `BRN_CEREBELLUM`, `BRN_BRAINSTEM`, `BRN_LIMBIC_COMMISSURE`, `BRN_DEEP_NUCLEI`, `BRN_VENTRICLES`
