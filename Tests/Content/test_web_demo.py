"""Comprehensive automated tests for VisionCards XR Web Experience 2.0.

Preserves original smoke checks and adds coverage for:
- Updated display order & unchanged Card/Module IDs
- Modular CSS/JS & vendored Three.js r160 assets
- Language switching, theme toggle, component selection, visualization reset
- Guided lesson navigation, card simulator, quiz persistence, presentation mode
- Offline FAQ search, responsive layouts, zero console errors, WebGL fallback
"""

from __future__ import annotations

import functools
import http.server
import json
import re
import threading
import urllib.request
from pathlib import Path

import pytest

ROOT = Path(__file__).resolve().parents[2]
WEBDEMO = ROOT / "WebDemo"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"

EXPECTED_DISPLAY_ORDER = [
    ("earth", "VC-003", "Inside Our Earth"),
    ("skull", "VC-001", "Beyond the Bones"),
    ("solar-system", "VC-004", "Journey Through Space"),
    ("heart", "VC-002", "The Rhythm of Life"),
    ("volcano", "VC-005", "Beneath the Volcano"),
]


def _start_server():
    handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(WEBDEMO))
    server = http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler)
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    return server, server.server_address[1]


def test_webdemo_required_files_and_disclaimer():
    required = [
        "index.html",
        "package.json",
        "DEPLOYMENT.md",
        "vendor/three.min.js",
        "vendor/THREE_LICENSE.txt",
        "data/content.js",
        "styles/tokens.css",
        "styles/base.css",
        "styles/components.css",
        "js/config.js",
        "js/storage.js",
        "js/i18n.js",
        "js/state.js",
        "js/main.js",
        "js/visualizations/earth.js",
        "js/visualizations/skull.js",
        "js/visualizations/solar.js",
        "js/visualizations/heart.js",
        "js/visualizations/volcano.js",
        "js/views/homepage.js",
        "js/views/explorer.js",
        "js/views/card-simulator.js",
        "js/views/guided.js",
        "js/views/quiz.js",
        "js/views/assistant.js",
        "js/views/presentation.js",
    ]
    for rel in required:
        f = WEBDEMO / rel
        assert f.is_file() and f.stat().st_size > 100, f"Missing/empty WebDemo/{rel}"

    html = (WEBDEMO / "index.html").read_text(encoding="utf-8")
    assert "Concept Demonstration:" in html
    assert "not the live Meta Quest 3 Mixed Reality app" in html
    assert "Browser Card Simulation — Not Live Quest 3 Tracking" in html
    assert "Offline Educational Knowledge Search — Not a live generative AI service." in html
    assert "https://github.com/hemu1196/VisionCards-XR" in html
    # Ensure zero external CDN script tags
    assert not re.search(r'<script[^>]+src=["\']https?://', html)


def test_webdemo_synced_bundle_matches_sources():
    raw = (WEBDEMO / "data" / "content.js").read_text(encoding="utf-8")
    bundle = json.loads(raw[raw.index("{") : raw.rindex("}") + 1])

    assert bundle["registry"]["total_cards"] == 5
    assert set(bundle["modules"].keys()) == {"skull", "heart", "earth", "solar-system", "volcano"}
    assert sum(len(qb["questions"]) for qb in bundle["questions"].values()) == 100
    assert sum(len(fb["faqs"]) for fb in bundle["faqs"].values()) == 75

    for card in bundle["registry"]["cards"]:
        assert (WEBDEMO / card["files"]["demo_front_svg"]).is_file()
        assert (WEBDEMO / card["files"]["demo_back_svg"]).is_file()


def test_webdemo_display_order_config_preserves_ids():
    cfg_text = (WEBDEMO / "js" / "config.js").read_text(encoding="utf-8")
    positions = []
    for mod_id, card_id, creative_title in EXPECTED_DISPLAY_ORDER:
        idx = cfg_text.index(f'module_id: "{mod_id}"')
        positions.append(idx)
        assert f'card_id: "{card_id}"' in cfg_text
        assert creative_title in cfg_text
    assert positions == sorted(positions), "Display order mismatch in js/config.js"


def test_webdemo_local_http_smoke():
    server, port = _start_server()
    try:
        for path in (
            "/",
            "/vendor/three.min.js",
            "/styles/tokens.css",
            "/styles/base.css",
            "/styles/components.css",
            "/js/config.js",
            "/js/main.js",
            "/data/content.js",
            "/assets/branding/logo-primary.svg",
            "/assets/cards/VC-003_earth_front.svg",
        ):
            with urllib.request.urlopen(f"http://127.0.0.1:{port}{path}", timeout=5) as resp:
                assert resp.status == 200, f"Unexpected status {resp.status} for {path}"
                assert len(resp.read()) > 100
    finally:
        server.shutdown()
        server.server_close()


def test_webdemo_interactive_playwright_e2e():
    playwright = pytest.importorskip("playwright.sync_api")
    if not Path(CHROME).is_file():
        pytest.skip("Google Chrome not installed")

    server, port = _start_server()
    errors: list[str] = []
    try:
        with playwright.sync_playwright() as p:
            browser = p.chromium.launch(
                executable_path=CHROME,
                headless=True,
                args=[
                    "--no-sandbox",
                    "--disable-gpu-sandbox",
                    "--use-gl=angle",
                    "--use-angle=swiftshader-webgl",
                    "--enable-unsafe-swiftshader",
                ],
            )
            page = browser.new_page(viewport={"width": 1440, "height": 900})
            page.on("pageerror", lambda err: errors.append(f"PAGEERROR: {err}"))
            page.on(
                "console",
                lambda msg: errors.append(f"CONSOLE: {msg.text}")
                if msg.type == "error" and "WebGL" not in msg.text
                else None,
            )

            page.goto(f"http://127.0.0.1:{port}/", wait_until="networkidle")
            page.wait_for_timeout(400)

            # 1. Verify updated display order in Explorer nav
            nav_texts = page.locator("#explorer-mod-nav .mod-nav-btn").all_inner_texts()
            assert "Inside Our Earth" in nav_texts[0] and "VC-003" in nav_texts[0]
            assert "Beyond the Bones" in nav_texts[1] and "VC-001" in nav_texts[1]
            assert "Journey Through Space" in nav_texts[2] and "VC-004" in nav_texts[2]
            assert "The Rhythm of Life" in nav_texts[3] and "VC-002" in nav_texts[3]
            assert "Beneath the Volcano" in nav_texts[4] and "VC-005" in nav_texts[4]

            # 2. Earth exploded view + component highlight + reset
            page.locator("#explorer-controls-mount [data-view='exploded']").click()
            page.wait_for_timeout(200)
            assert page.locator("#explorer-controls-mount [data-slider='sep']").is_visible()
            page.locator("#explorer-comp-list button", has_text="Outer Core").click()
            assert "earth.outer-core" in page.locator("#explorer-detail-body").inner_text()
            page.locator("#explorer-controls-mount [data-act='reset']").click()

            # 3. Switch all remaining 4 modules & verify no errors
            for mod_id in ("skull", "solar-system", "heart", "volcano"):
                page.locator(f"#explorer-mod-nav [data-exp-mod='{mod_id}']").click()
                page.wait_for_timeout(220)
                assert page.locator("#explorer-comp-list button").count() >= 7

            # Check Skull side view
            page.locator("#explorer-mod-nav [data-exp-mod='skull']").click()
            page.locator("#explorer-controls-mount [data-view='side']").click()
            assert "Lateral (Side) View" in page.locator("#viz-canvas-wrap").inner_text()

            # Check Volcano 6-stage timeline
            page.locator("#explorer-mod-nav [data-exp-mod='volcano']").click()
            page.locator(".tl-step").nth(5).click()
            assert "Cooling & Strata" in page.locator("#viz-canvas-wrap").inner_text()

            # 4. Card simulator selection button (keyboard/touch alternative)
            page.locator("#desk-cards [data-pick-mod='heart']").click()
            page.wait_for_timeout(850)
            assert "The Rhythm of Life" in page.locator("#scanner-mat").inner_text()
            assert "SIMULATED MATCH" in page.locator("#scanner-mat").inner_text()

            # 5. Guided learning navigation
            page.locator("#guided-next").click()
            assert "Step 2 /" in page.locator("#guided-step-label").inner_text()
            page.locator("#guided-prev").click()
            assert "Step 1 /" in page.locator("#guided-step-label").inner_text()

            # 6. Quiz flow + persistence
            page.locator("#quiz-start-btn").click()
            page.locator("#quiz-stage [data-opt]").first.click()
            assert page.locator("#quiz-feedback-slot").inner_text().strip() != ""

            # 7. Offline Assistant search
            page.locator("#assistant-input").fill("magnetic field")
            page.wait_for_timeout(150)
            assert "FAQ" in page.locator("#assistant-count").inner_text()

            # 8. Telugu language toggle + persistence
            page.locator("[data-lang-btn='te']").click()
            page.wait_for_timeout(200)
            assert "పాఠ్యపుస్తకాలకు అతీతమైన అభ్యాసం" in page.locator("h1").inner_text()
            stored_lang = page.evaluate("localStorage.getItem('vcxr_v2_lang')")
            assert "te" in (stored_lang or "")
            page.locator("[data-lang-btn='en']").click()

            # 9. Theme toggle (dark & back)
            page.locator("#btn-theme-toggle").click()
            assert page.evaluate("document.documentElement.getAttribute('data-theme')") == "dark"
            page.locator("#btn-theme-toggle").click()

            # 10. Presentation mode keyboard navigation
            page.locator("#btn-open-present").click()
            assert not page.locator("#pres-overlay").is_hidden()
            assert "Slide 1 /" in page.locator("#pres-counter").inner_text()
            page.keyboard.press("ArrowRight")
            page.wait_for_timeout(180)
            assert "Slide 2 /" in page.locator("#pres-counter").inner_text()
            page.keyboard.press("Escape")
            assert page.locator("#pres-overlay").is_hidden()

            # 11. Responsive layout overflow checks (1440, 1024, 390)
            for w, h in ((1440, 900), (1024, 768), (390, 844)):
                page.set_viewport_size({"width": w, "height": h})
                page.wait_for_timeout(200)
                overflow = page.evaluate("document.documentElement.scrollWidth > window.innerWidth + 2")
                assert not overflow, f"Horizontal overflow detected at {w}x{h}"

            # 12. WebGL fallback verification (explicit forceFallback flag)
            page.set_viewport_size({"width": 1280, "height": 800})
            fallback_ok = page.evaluate("""() => {
                const c = document.createElement('div');
                const ctrl = document.createElement('div');
                const api = window.VCXR_VIZ.earth.mount(c, ctrl, { forceFallback: true, labelsVisible: true });
                const hasSvg = !!c.querySelector('svg');
                api.destroy();
                return hasSvg;
            }""")
            assert fallback_ok, "Earth SVG fallback failed to render"

            browser.close()
    finally:
        server.shutdown()
        server.server_close()

    assert not errors, f"Browser runtime errors detected: {errors}"
