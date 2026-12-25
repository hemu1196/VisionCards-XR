"""Lightweight smoke & integrity tests for VisionCards XR WebDemo/."""

from __future__ import annotations

import functools
import http.server
import json
import threading
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
WEBDEMO = ROOT / "WebDemo"


def test_webdemo_required_files_and_disclaimer():
    for rel in ("index.html", "styles.css", "app.js", "package.json", "DEPLOYMENT.md", "data/content.js"):
        assert (WEBDEMO / rel).is_file(), f"Missing WebDemo/{rel}"

    html = (WEBDEMO / "index.html").read_text(encoding="utf-8")
    assert "Browser-Based Concept Demonstration" in html
    assert "not</em> the Meta Quest 3 Mixed Reality app" in html
    assert "https://github.com/hemu1196/VisionCards-XR" in html


def test_webdemo_synced_bundle_matches_sources():
    raw = (WEBDEMO / "data" / "content.js").read_text(encoding="utf-8")
    start = raw.index("{")
    end = raw.rindex("}") + 1
    bundle = json.loads(raw[start:end])

    assert bundle["registry"]["total_cards"] == 5
    assert set(bundle["modules"].keys()) == {"skull", "heart", "earth", "solar-system", "volcano"}
    total_q = sum(len(qb["questions"]) for qb in bundle["questions"].values())
    total_faq = sum(len(fb["faqs"]) for fb in bundle["faqs"].values())
    assert total_q == 100
    assert total_faq == 75

    # Verify every demo SVG card asset referenced in the bundle exists
    for card in bundle["registry"]["cards"]:
        assert (WEBDEMO / card["files"]["demo_front_svg"]).is_file()
        assert (WEBDEMO / card["files"]["demo_back_svg"]).is_file()


def test_webdemo_local_http_smoke():
    handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(WEBDEMO))
    server = http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler)
    port = server.server_address[1]
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    try:
        for path in (
            "/",
            "/styles.css",
            "/app.js",
            "/data/content.js",
            "/assets/branding/logo-primary.svg",
            "/assets/cards/VC-001_skull_front.svg",
        ):
            with urllib.request.urlopen(f"http://127.0.0.1:{port}{path}", timeout=5) as resp:
                assert resp.status == 200, f"Unexpected status {resp.status} for {path}"
                assert len(resp.read()) > 100
    finally:
        server.shutdown()
        server.server_close()
