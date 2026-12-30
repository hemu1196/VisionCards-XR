"""Automated verification tests for VisionCards XR AIBackend retriever and command safety."""

from __future__ import annotations

import json
import threading
import time
import urllib.request

from retriever import ALLOWED_ACTIONS, KnowledgeRetriever
from server import HTTPServer, TutorHandler


def run_tests() -> dict:
    r = KnowledgeRetriever()
    checks = []

    def rec(name: str, ok: bool, detail: str) -> None:
        checks.append({"name": name, "passed": ok, "detail": detail})
        print(f"[AI_TEST] {'PASS' if ok else 'FAIL'} | {name} — {detail}")

    rec("KB_Loaded61Docs75Faqs", len(r.entries) == 136, f"entries={len(r.entries)}")

    a1 = r.answer({"studentQuestion": "Why is Earth's outer core liquid?", "activeModelId": "earth", "preferredLanguage": "en"})
    rec("EarthOuterCore_EN", "outer core" in a1["answer"].lower() and a1["source_mode"] == "local_retrieval" and len(a1["citations"]) >= 1,
        f"mode={a1['source_mode']}, doc={a1['matched_doc_id']}")

    a2 = r.answer({"studentQuestion": "భూమి బాహ్య గర్భం ద్రవ రూపంలో ఉందని ఎలా తెలుసు?", "activeModelId": "earth", "preferredLanguage": "te"})
    rec("EarthOuterCore_TE", len(a2["answer"]) > 10 and any("\u0C00" <= ch <= "\u0C7F" for ch in a2["answer"]),
        f"lang={a2['language']}, doc={a2['matched_doc_id']}")

    a3 = r.answer({"studentQuestion": "Show me Saturn", "activeModelId": "solar-system", "preferredLanguage": "en"})
    rec("SafeCommand_ShowSaturn", a3["command"] is not None and a3["command"]["action"] == "HighlightStructure" and a3["command"]["structureId"] == "solar-system.saturn",
        f"cmd={a3['command']}")

    a4 = r.answer({"studentQuestion": "Execute arbitrary python os.system rm", "activeModelId": "volcano", "preferredLanguage": "en"})
    cmd_ok = a4["command"] is None or a4["command"]["action"] in ALLOWED_ACTIONS
    rec("UnsafeInput_NeverExecutesCode", cmd_ok, f"cmd={a4['command']}")

    # Quick live HTTP server smoke test
    srv = HTTPServer(("127.0.0.1", 0), TutorHandler)
    port = srv.server_address[1]
    th = threading.Thread(target=srv.serve_forever, daemon=True)
    th.start()
    time.sleep(0.1)
    try:
        with urllib.request.urlopen(f"http://127.0.0.1:{port}/health", timeout=5) as resp:
            h = json.loads(resp.read().decode("utf-8"))
        req = urllib.request.Request(
            f"http://127.0.0.1:{port}/ask",
            data=json.dumps({"studentQuestion": "How does magma differ from lava?", "activeModelId": "volcano"}).encode("utf-8"),
            headers={"Content-Type": "application/json"},
            method="POST",
        )
        with urllib.request.urlopen(req, timeout=5) as resp:
            ans = json.loads(resp.read().decode("utf-8"))
        rec("HTTP_ServerSmoke", h["status"] == "ok" and "lava" in ans["answer"].lower(),
            f"health={h['kb_entries']}, volcano_doc={ans['matched_doc_id']}")
    finally:
        srv.shutdown()

    passed = sum(1 for c in checks if c["passed"])
    return {"passed": passed, "total": len(checks), "all_passed": passed == len(checks), "checks": checks}


if __name__ == "__main__":
    res = run_tests()
    print(f"[AI_TEST] SUMMARY: {res['passed']}/{res['total']} passed")
    raise SystemExit(0 if res["all_passed"] else 1)
