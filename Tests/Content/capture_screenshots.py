#!/usr/bin/env python3
"""Capture genuine optimized screenshots of VisionCards XR Web Experience 2.0.

Stores PNGs under WebDemo/screenshots/ using headless Google Chrome + Playwright.
"""

from __future__ import annotations

import functools
import http.server
import threading
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
WEBDEMO = ROOT / "WebDemo"
OUT = WEBDEMO / "screenshots"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"


def start_server():
    handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(WEBDEMO))
    server = http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler)
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    return server, server.server_address[1]


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    server, port = start_server()
    base = f"http://127.0.0.1:{port}/"
    try:
        with sync_playwright() as p:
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
            # Desktop 1440×900
            page = browser.new_page(viewport={"width": 1440, "height": 900}, device_scale_factor=1)
            page.goto(base, wait_until="networkidle")
            page.wait_for_timeout(500)

            page.screenshot(path=str(OUT / "01_homepage_hero.png"))
            print("Saved 01_homepage_hero.png")

            page.locator("#worlds").scroll_into_view_if_needed()
            page.wait_for_timeout(300)
            page.screenshot(path=str(OUT / "02_five_scientific_worlds.png"))
            print("Saved 02_five_scientific_worlds.png")

            # Explorer: Earth (Exploded 3D)
            page.locator("#explorer").scroll_into_view_if_needed()
            page.wait_for_timeout(450)
            page.locator("#explorer-controls-mount [data-view='exploded']").click()
            page.locator("#explorer-controls-mount [data-act='compare']").click()
            page.wait_for_timeout(500)
            page.locator("#explorer-shell").screenshot(path=str(OUT / "03_explorer_earth.png"))
            print("Saved 03_explorer_earth.png")

            # Explorer: Skull (Side View)
            page.locator("#explorer-mod-nav [data-exp-mod='skull']").click()
            page.wait_for_timeout(300)
            page.locator("#explorer-comp-list button", has_text="Mandible").click()
            page.wait_for_timeout(200)
            page.locator("#explorer-shell").screenshot(path=str(OUT / "04_explorer_skull.png"))
            print("Saved 04_explorer_skull.png")

            # Explorer: Solar System
            page.locator("#explorer-mod-nav [data-exp-mod='solar-system']").click()
            page.wait_for_timeout(450)
            page.locator("#explorer-controls-mount [data-act='compare']").click()
            page.wait_for_timeout(250)
            page.locator("#explorer-shell").screenshot(path=str(OUT / "05_explorer_solar_system.png"))
            print("Saved 05_explorer_solar_system.png")

            # Explorer: Heart (Guided Blood Flow)
            page.locator("#explorer-mod-nav [data-exp-mod='heart']").click()
            page.wait_for_timeout(300)
            page.locator("#explorer-controls-mount [data-act='flow']").click()
            page.wait_for_timeout(250)
            page.locator("#explorer-shell").screenshot(path=str(OUT / "06_explorer_heart.png"))
            page.locator("#explorer-controls-mount [data-act='flow']").click()
            print("Saved 06_explorer_heart.png")

            # Explorer: Volcano (Lava stage)
            page.locator("#explorer-mod-nav [data-exp-mod='volcano']").click()
            page.wait_for_timeout(250)
            page.locator(".tl-step").nth(4).click()
            page.wait_for_timeout(200)
            page.locator("#explorer-shell").screenshot(path=str(OUT / "07_explorer_volcano.png"))
            print("Saved 07_explorer_volcano.png")

            # Card Simulation (Earth selected)
            page.locator("#simulator").scroll_into_view_if_needed()
            page.locator("#desk-cards [data-pick-mod='earth']").click()
            page.wait_for_timeout(850)
            page.locator("#simulator").screenshot(path=str(OUT / "08_card_simulation.png"))
            print("Saved 08_card_simulation.png")

            # Guided Learning
            page.locator("#guided").scroll_into_view_if_needed()
            page.locator("#guided-next").click()
            page.wait_for_timeout(250)
            page.locator("#guided").screenshot(path=str(OUT / "09_guided_learning.png"))
            print("Saved 09_guided_learning.png")

            # Quiz mode
            page.locator("#quiz").scroll_into_view_if_needed()
            page.locator("#quiz-start-btn").click()
            page.wait_for_timeout(200)
            page.locator("#quiz-stage [data-opt]").first.click()
            page.wait_for_timeout(200)
            page.locator("#quiz").screenshot(path=str(OUT / "10_quiz_mode.png"))
            print("Saved 10_quiz_mode.png")

            # Telugu interface (Hero + Dark theme check on one extra!)
            page.evaluate("window.scrollTo(0, 0)")
            page.locator("[data-lang-btn='te']").click()
            page.wait_for_timeout(450)
            page.screenshot(path=str(OUT / "11_telugu_interface.png"))
            print("Saved 11_telugu_interface.png")
            page.locator("[data-lang-btn='en']").click()
            page.wait_for_timeout(200)

            # Dark theme hero
            page.locator("#btn-theme-toggle").click()
            page.wait_for_timeout(300)
            page.screenshot(path=str(OUT / "12_dark_theme_hero.png"))
            print("Saved 12_dark_theme_hero.png")
            page.locator("#btn-theme-toggle").click()

            # Presentation Mode (Earth 3D slide)
            page.locator("#btn-open-present").click()
            page.wait_for_timeout(200)
            page.keyboard.press("ArrowRight")
            page.keyboard.press("ArrowRight")
            page.wait_for_timeout(500)
            page.screenshot(path=str(OUT / "13_presentation_mode.png"))
            page.keyboard.press("Escape")
            print("Saved 13_presentation_mode.png")

            # Tablet 1024×768
            tab = browser.new_page(viewport={"width": 1024, "height": 768}, device_scale_factor=1)
            tab.goto(base, wait_until="networkidle")
            tab.wait_for_timeout(400)
            tab.screenshot(path=str(OUT / "14_tablet_layout.png"))
            tab.close()
            print("Saved 14_tablet_layout.png")

            # Mobile 390×844
            mob = browser.new_page(viewport={"width": 390, "height": 844}, device_scale_factor=1)
            mob.goto(base, wait_until="networkidle")
            mob.wait_for_timeout(450)
            mob.screenshot(path=str(OUT / "15_mobile_layout.png"))
            mob.close()
            print("Saved 15_mobile_layout.png")

            browser.close()
    finally:
        server.shutdown()
        server.server_close()


if __name__ == "__main__":
    main()
