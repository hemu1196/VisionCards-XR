# Content & Web Demo Testing Suite — VisionCards XR

This folder contains **MacBook-executable automated validation tests** (`pytest`) plus manual checklists for accessibility and future HP Victus / Meta Quest 3 hardware testing.

## Run Automated Tests

```bash
python3 -m pytest Tests/Content -v
```

## What Is Verified Automatically on MacBook
- `test_content_validation.py`
  - Exact 5 finalized Card IDs (`VC-001`–`VC-005`) and Module IDs (`skull`, `heart`, `earth`, `solar-system`, `volcano`) with zero duplicates.
  - All branding SVGs/PNGs, 10 card design SVGs, 10 preview PNGs, overview sheet, 5 QR SVG/PNG pairs, 5 individual PDFs, and combined A4 PDF exist and are non-empty.
  - `EducationalCards/card-registry.json` and `Markers/marker-registry.json` stay consistent and mark Quest 3 tracking as unvalidated.
  - All 5 `LearningContent/*/module.json` files validate strictly against `module.schema.json` (including non-empty English & Telugu content and valid HTTPS references).
  - All 5 `LearningContent/*/questions.json` files validate strictly against `questions.schema.json` (**100 total unique questions**), verifying every `correct_answer` exists in `options`, all 5 question types are represented per module, and every non-null `related_component_id` maps to a real logical component in `module.json`.
  - All 5 `AIKnowledgeBase/*/` folders include `knowledge.md`, `knowledge.json`, and `faqs.json` with **15 unique verified FAQs/module (75 total)** and zero hardcoded API keys.
- `test_web_demo.py`
  - Verifies `WebDemo/` required files, honest concept-demo disclaimer, zero unreferenced local assets, `data/content.js` integrity, and serves `WebDemo/` briefly over local HTTP to confirm `200 OK` responses.

## What Is **Not** Tested on MacBook
- Unity compilation, Blender meshes, Quest 3 passthrough rendering, optical marker tracking, and headset performance. See `MANUAL_XR_TESTING_CHECKLIST.md` and `CARD_RECOGNITION_TEST_SCENARIOS.md` (both reserved for HP Victus).
