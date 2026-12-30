"""
Read-only sync utility: bundles MacBook's LearningContent (5 bilingual EN/TE modules +
100 verified assessment questions) into Unity's Resources/LearningContent folder so
standalone Windows and Meta Quest 3 builds work completely offline.
Does NOT modify any MacBook-owned files.
"""

from __future__ import annotations

import json
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "LearningContent"
DST = ROOT / "UnityProject" / "Assets" / "_AnatoCards" / "Resources" / "LearningContent"

MODULES = ["earth", "skull", "solar-system", "heart", "volcano"]


def sync() -> None:
    DST.mkdir(parents=True, exist_ok=True)
    total_q = 0
    for mod in MODULES:
        src_mod = SRC / mod / "module.json"
        src_q = SRC / mod / "questions.json"
        if src_mod.exists():
            shutil.copyfile(src_mod, DST / f"{mod}_module.json")
        if src_q.exists():
            shutil.copyfile(src_q, DST / f"{mod}_questions.json")
            data = json.loads(src_q.read_text(encoding="utf-8"))
            total_q += len(data.get("questions", []))
    print(f"[SYNC] Bundled {len(MODULES)} bilingual modules and {total_q} questions -> {DST}")


if __name__ == "__main__":
    sync()
