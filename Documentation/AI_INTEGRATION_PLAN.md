# AI Integration Plan & Safe Action Contracts – AnatoCards AI-XR

**Status:** Interfaces and structured contracts implemented in Phase 2 (`Scripts/AI/AnatomyAIContracts.cs`). **No live LLM backend is connected yet.**

---

## 1. Design Principles

1. **Lightweight & Configurable:** The development laptop has `6 GB` VRAM (`RTX 4050`) and `16 GB` RAM. Prefer configurable hosted APIs or a lightweight external microservice (`AIBackend/`) rather than running heavy local LLMs alongside Unity Editor / XR runtimes.
2. **Grounded in Verified Data:** Responses must retrieve verified facts from `TA2.csv`, OpenStax *Anatomy & Physiology 2e*, and the project's structured JSON databases (`skull_anatomy_data.json`, `heart_anatomy_data.json`, `brain_anatomy_data.json`) with source citations.
3. **Never Execute Arbitrary Code:** The AI tutor may **only** emit validated structured JSON commands matching the explicit allowlist below. Unity validates parameters against loaded model/structure IDs before execution.
4. **Educational Disclaimer:** The tutor explains anatomy for academic learning (`23CSE375`) and explicitly avoids clinical/medical diagnosis.

---

## 2. Contextual Snapshot Sent to Future AI (`AnatomyAIContext`)

Whenever a student asks a question (text or voice), Unity serializes:
- `activeModelId` (e.g., `human_skull`, `human_heart`, `human_brain`)
- `selectedStructureId` (e.g., `SKL_SPHENOID`, `HRT_LEFT_VENTRICLE`)
- `selectedMeshName`
- `activeLearningMode` (`Explore`, `GuidedLesson`, `Compare`, `Assessment`)
- `activeVisualizationMode` (`Natural`, `ColorCoded`, `Transparent`, `CrossSection`)
- `activeLessonId` and current step index
- `studentQuestion`
- `verifiedStructureContext` (name, Latin, TA2 ID, location, function, reference)
- `preferredLanguage` (`en` or `te` — future English/Telugu explanations)

---

## 3. Explicit Action Allowlist (`AnatomyAIActionType`)

| Action | Required Parameters | Validation Rule |
| --- | --- | --- |
| `HighlightStructure` | `structureId` | Must exist in currently loaded model's database |
| `IsolateStructure` | `structureId` | Must exist in currently loaded model's database |
| `HideStructure` | `structureId` | Must exist in currently loaded model's database |
| `RestoreModel` | *(none)* | Safe unconditional restore |
| `SetLabelsVisible` | `boolValue` | Boolean only |
| `SetVisualizationMode` | `modeName` | Must match `Natural` or `ColorCoded` |
| `SetCrossSection` | `axis`, `position` | `axis` in `{Off, Horizontal, Vertical}`, `position` clamped `[0, 1]` |
| `StartGuidedLesson` | `lessonId` | Must exist in registered lesson catalog |
| `AskAssessmentQuestion` | `questionId` *(optional)* | Validated against question schema before display |

Unrecognized actions, invalid IDs, or malformed JSON are rejected with a logged warning (`IAnatomyActionDispatcher` returns `false` + error reason).

---

## 4. Assessment Integration Path

Phase 2 ships a **rule-based offline assessment engine** (`AssessmentManager.cs` + `anatomy_quiz.json`). Because it uses strict typed JSON (`QuizQuestionData`), Phase 5 can request structured practice or viva questions from the AI backend, validate them against the exact same schema and verified `structureId` list, and present them in the existing UI without rewriting the quiz system.
