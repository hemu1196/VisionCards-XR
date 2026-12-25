"""Automated validation tests for VisionCards XR MacBook deliverables.

Covers:
- Card ID & Module ID uniqueness and exact finalized mapping
- Branding, SVG cards, PNG previews, QR codes, individual & A4 PDFs
- JSON Schema validation for LearningContent/ module & question banks
- 100 unique questions, answer correctness integrity, 5 question types/module
- Logical component_id cross-references
- AIKnowledgeBase completeness (15+ verified FAQs/module, zero API keys)
- Documentation file existence
"""

from __future__ import annotations

import json
import re
from pathlib import Path

import pytest
from jsonschema import Draft202012Validator, FormatChecker

ROOT = Path(__file__).resolve().parents[2]

EXPECTED_CARDS = [
    ("VC-001", "skull", "Human Skull"),
    ("VC-002", "heart", "Human Heart"),
    ("VC-003", "earth", "Earth's Internal Structure"),
    ("VC-004", "solar-system", "Solar System"),
    ("VC-005", "volcano", "Volcano"),
]

REQUIRED_Q_TYPES = {
    "multiple_choice",
    "true_false",
    "identify_structure",
    "conceptual",
    "application",
}

SECRET_PATTERNS = [
    re.compile(r"sk-[A-Za-z0-9]{20,}"),
    re.compile(r"AIza[0-9A-Za-z\-_]{35}"),
    re.compile(r"ghp_[A-Za-z0-9]{36}"),
]


def load_json(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def test_branding_assets_exist():
    brand_dir = ROOT / "EducationalCards" / "Branding"
    for name in ("logo-primary", "logo-light", "logo-dark", "app-icon", "github-banner"):
        svg = brand_dir / f"{name}.svg"
        png = brand_dir / f"{name}.png"
        assert svg.is_file() and svg.stat().st_size > 200, f"Missing/empty {svg}"
        assert png.is_file() and png.stat().st_size > 1000, f"Missing/empty {png}"
    assert (brand_dir / "BRAND_GUIDELINES.md").is_file()


def test_card_registry_and_files():
    reg = load_json(ROOT / "EducationalCards" / "card-registry.json")
    assert reg["total_cards"] == 5
    seen_ids = set()
    seen_mods = set()

    for (exp_id, exp_mod, exp_title), entry in zip(EXPECTED_CARDS, reg["cards"]):
        assert entry["card_id"] == exp_id
        assert entry["module_id"] == exp_mod
        assert entry["title"] == exp_title
        assert entry["dimensions_mm"]["width"] == 85.6
        assert entry["dimensions_mm"]["height"] == 54.0
        assert entry["tracking_status"] == "provisional_pending_quest3_validation"
        assert exp_id not in seen_ids
        assert exp_mod not in seen_mods
        seen_ids.add(exp_id)
        seen_mods.add(exp_mod)

        for key, rel_path in entry["files"].items():
            f = ROOT / rel_path
            assert f.is_file() and f.stat().st_size > 200, f"Missing/empty {key}: {f}"

        pdf_bytes = (ROOT / entry["files"]["individual_pdf"]).read_bytes()
        assert pdf_bytes.startswith(b"%PDF-"), f"Invalid PDF header: {entry['files']['individual_pdf']}"

    a4 = ROOT / "EducationalCards" / "Printable" / "VisionCards-XR_All_Cards_A4.pdf"
    assert a4.is_file() and a4.read_bytes().startswith(b"%PDF-") and a4.stat().st_size > 50_000
    overview = ROOT / "EducationalCards" / "Previews" / "cards-overview.png"
    assert overview.is_file() and overview.stat().st_size > 50_000


def test_marker_registry_honest_status():
    reg = load_json(ROOT / "EducationalCards" / "Markers" / "marker-registry.json")
    assert reg["quest3_validation_status"] == "not_yet_validated"
    assert len(reg["markers"]) == 5
    for m, (exp_id, exp_mod, _) in zip(reg["markers"], EXPECTED_CARDS):
        assert m["card_id"] == exp_id
        assert m["module_id"] == exp_mod
        assert m["quest3_validated"] is False
        assert m["qr_payload"] == f"VCXR|v1|{exp_id}|{exp_mod}"


@pytest.mark.parametrize("card_id,module_id,title", EXPECTED_CARDS)
def test_learning_module_schema_and_bilingual_content(card_id: str, module_id: str, title: str):
    schema = load_json(ROOT / "LearningContent" / "schema" / "module.schema.json")
    mod = load_json(ROOT / "LearningContent" / module_id / "module.json")
    Draft202012Validator(schema, format_checker=FormatChecker()).validate(mod)

    assert mod["card_id"] == card_id
    assert mod["module_id"] == module_id
    assert mod["title"] == title
    assert len(mod["learning_objectives"]) == 3
    comp_ids = [c["component_id"] for c in mod["components"]]
    assert len(comp_ids) == len(set(comp_ids)), f"Duplicate component_ids in {module_id}"
    assert all(cid.startswith(f"{module_id}.") for cid in comp_ids)
    # Verify Telugu Unicode characters actually exist in intro & title_te
    assert re.search(r"[\u0C00-\u0C7F]", mod["title_te"])
    assert re.search(r"[\u0C00-\u0C7F]", mod["introduction"]["te"])


def test_question_bank_100_unique_and_valid():
    q_schema = load_json(ROOT / "LearningContent" / "schema" / "questions.schema.json")
    validator = Draft202012Validator(q_schema)

    all_q_ids: set[str] = set()
    total = 0

    for card_id, module_id, _ in EXPECTED_CARDS:
        mod = load_json(ROOT / "LearningContent" / module_id / "module.json")
        valid_comp_ids = {c["component_id"] for c in mod["components"]}

        qb = load_json(ROOT / "LearningContent" / module_id / "questions.json")
        validator.validate(qb)

        assert qb["card_id"] == card_id
        assert qb["module_id"] == module_id
        assert qb["total_questions"] == 20
        assert len(qb["questions"]) == 20

        types_present = set()
        for q in qb["questions"]:
            qid = q["question_id"]
            assert qid.startswith(f"{card_id}-Q")
            assert qid not in all_q_ids, f"Duplicate question_id: {qid}"
            all_q_ids.add(qid)
            assert q["module_id"] == module_id
            assert len(q["options"]) == len(set(q["options"])), f"Duplicate options in {qid}"
            assert q["correct_answer"] in q["options"], f"Answer not in options for {qid}"
            if q["question_type"] == "true_false":
                assert q["options"] == ["True", "False"]
            if q["related_component_id"] is not None:
                assert q["related_component_id"] in valid_comp_ids, (
                    f"Unknown component_id {q['related_component_id']} in {qid}"
                )
            types_present.add(q["question_type"])
            total += 1

        assert types_present == REQUIRED_Q_TYPES, f"Missing types in {module_id}: {REQUIRED_Q_TYPES - types_present}"

    assert total == 100
    assert len(all_q_ids) == 100


def test_ai_knowledge_base_completeness_and_no_secrets():
    index = load_json(ROOT / "AIKnowledgeBase" / "index.json")
    assert index["total_modules"] == 5
    assert index["total_faqs"] == 75
    assert index["api_keys_stored"] is False

    seen_doc_ids: set[str] = set()
    for card_id, module_id, _ in EXPECTED_CARDS:
        d = ROOT / "AIKnowledgeBase" / module_id
        md = d / "knowledge.md"
        kj = load_json(d / "knowledge.json")
        fj = load_json(d / "faqs.json")
        assert md.is_file() and md.stat().st_size > 1000
        assert kj["card_id"] == card_id and kj["module_id"] == module_id
        assert fj["total_faqs"] >= 15 and len(fj["faqs"]) >= 15

        for doc in kj["documents"]:
            assert doc["doc_id"] not in seen_doc_ids
            seen_doc_ids.add(doc["doc_id"])
            assert doc["source_url"].startswith("https://")
        for fq in fj["faqs"]:
            assert fq["doc_id"] not in seen_doc_ids
            seen_doc_ids.add(fq["doc_id"])
            assert re.search(r"[\u0C00-\u0C7F]", fq["question_te"])
            assert re.search(r"[\u0C00-\u0C7F]", fq["answer_te"])

        raw_text = md.read_text(encoding="utf-8") + (d / "knowledge.json").read_text(encoding="utf-8")
        for pat in SECRET_PATTERNS:
            assert not pat.search(raw_text), f"Potential secret detected in {d}"


def test_required_documentation_files_exist():
    required = [
        "README.md",
        "Documentation/Product/PROBLEM_STATEMENT.md",
        "Documentation/Product/PROJECT_OVERVIEW.md",
        "Documentation/Product/REQUIREMENTS.md",
        "Documentation/Product/USE_CASES.md",
        "Documentation/Product/FEATURE_MATRIX.md",
        "Documentation/Product/PROJECT_DEMO_SCRIPT.md",
        "Documentation/Product/FACULTY_REVIEW_NOTES.md",
        "Documentation/UserGuides/CARD_USAGE_GUIDE.md",
        "Documentation/UserGuides/STUDENT_USER_GUIDE.md",
        "Tests/Content/ACCESSIBILITY_CHECKLIST.md",
        "Tests/Content/MANUAL_XR_TESTING_CHECKLIST.md",
        "Tests/Content/CARD_RECOGNITION_TEST_SCENARIOS.md",
    ]
    for rel in required:
        f = ROOT / rel
        assert f.is_file() and f.stat().st_size > 400, f"Missing/incomplete doc: {rel}"
