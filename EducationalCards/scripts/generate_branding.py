#!/usr/bin/env python3
"""Generate VisionCards XR branding SVGs and PNG renders via headless Chrome.

Produces clean, academic, technology-oriented vector branding assets under
EducationalCards/Branding/ without neon effects or heavy dependencies.
"""

from __future__ import annotations

import os
import subprocess
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
BRAND_DIR = ROOT / "EducationalCards" / "Branding"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"

PALETTE = {
    "navy": "#0F1F3D",
    "navy_mid": "#1C355E",
    "teal": "#0E7C7B",
    "teal_soft": "#E6F4F3",
    "amber": "#C46A2B",
    "ivory": "#F7F8FA",
    "white": "#FFFFFF",
    "border": "#D5DCE6",
    "slate": "#4A5B73",
    "dark_bg": "#0B1528",
    "dark_surface": "#13233E",
}


def emblem_svg(
    *,
    card_front: str,
    card_mid: str,
    card_top_stroke: str,
    accent: str,
    dot_color: str,
) -> str:
    """Isometric layered card rising into a minimal spatial plane."""
    return f"""
    <g transform="translate(8,8)">
      <!-- Base physical card shadow plane -->
      <polygon points="48,74 90,56 48,38 6,56" fill="{card_mid}" opacity="0.95"/>
      <polygon points="48,74 90,56 90,62 48,80" fill="{card_front}" opacity="0.45"/>
      <polygon points="48,74 6,56 6,62 48,80" fill="{card_front}" opacity="0.65"/>

      <!-- Mid spatial registration frame -->
      <polygon points="48,59 86,43 48,27 10,43" fill="{card_front}" stroke="{card_top_stroke}" stroke-width="2.2" stroke-linejoin="round"/>

      <!-- Raised XR projection plane -->
      <polygon points="48,40 80,26 48,12 16,26" fill="none" stroke="{accent}" stroke-width="2.4" stroke-linejoin="round"/>

      <!-- Vertical spatial corner guides -->
      <line x1="16" y1="26" x2="10" y2="43" stroke="{accent}" stroke-width="1.5" stroke-dasharray="3 2.5" opacity="0.8"/>
      <line x1="80" y1="26" x2="86" y2="43" stroke="{accent}" stroke-width="1.5" stroke-dasharray="3 2.5" opacity="0.8"/>
      <line x1="48" y1="12" x2="48" y2="27" stroke="{accent}" stroke-width="1.5" stroke-dasharray="3 2.5" opacity="0.6"/>

      <!-- Focal anchor node -->
      <circle cx="48" cy="26" r="5" fill="{dot_color}"/>
      <circle cx="48" cy="26" r="2.2" fill="{card_front}"/>

      <!-- Subtle card registration marks on middle card -->
      <polyline points="22,42 26,40 26,43" fill="none" stroke="{accent}" stroke-width="1.6" stroke-linecap="round" opacity="0.85"/>
      <polyline points="74,42 70,40 70,43" fill="none" stroke="{accent}" stroke-width="1.6" stroke-linecap="round" opacity="0.85"/>
    </g>
    """


def logo_lockup(variant: str) -> str:
    if variant == "dark":
        bg = PALETTE["navy"]
        word = "#FFFFFF"
        sub = "#A9BDD6"
        xr_bg = PALETTE["teal"]
        xr_fg = "#FFFFFF"
        emblem = emblem_svg(
            card_front="#162B4F",
            card_mid="#0A1428",
            card_top_stroke="#DDE6F2",
            accent="#39B5B0",
            dot_color="#E58B4C",
        )
        show_bg = True
    elif variant == "light":
        bg = "#FFFFFF"
        word = PALETTE["navy"]
        sub = PALETTE["slate"]
        xr_bg = PALETTE["navy"]
        xr_fg = "#FFFFFF"
        emblem = emblem_svg(
            card_front="#FFFFFF",
            card_mid="#DCE5F0",
            card_top_stroke=PALETTE["navy"],
            accent=PALETTE["teal"],
            dot_color=PALETTE["amber"],
        )
        show_bg = True
    else:  # primary transparent
        bg = "transparent"
        word = PALETTE["navy"]
        sub = PALETTE["slate"]
        xr_bg = PALETTE["teal"]
        xr_fg = "#FFFFFF"
        emblem = emblem_svg(
            card_front="#FFFFFF",
            card_mid="#D2DCE8",
            card_top_stroke=PALETTE["navy"],
            accent=PALETTE["teal"],
            dot_color=PALETTE["amber"],
        )
        show_bg = False

    bg_rect = (
        f'<rect width="540" height="128" rx="14" fill="{bg}"'
        + (f' stroke="{PALETTE["border"]}" stroke-width="1.5"' if variant == "light" else "")
        + "/>"
        if show_bg
        else ""
    )

    return f"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 128" width="540" height="128" role="img" aria-label="VisionCards XR logo">
  <title>VisionCards XR Logo ({variant})</title>
  {bg_rect}
  <g transform="translate(18,12)">
    {emblem}
  </g>
  <g transform="translate(138,0)">
    <text x="0" y="64" font-family="'Avenir Next', 'Helvetica Neue', Arial, sans-serif" font-size="39" font-weight="700" letter-spacing="-0.8" fill="{word}">VisionCards</text>
    <rect x="242" y="34" width="60" height="33" rx="6" fill="{xr_bg}"/>
    <text x="272" y="58" text-anchor="middle" font-family="'SF Mono', Menlo, Consolas, monospace" font-size="20" font-weight="700" letter-spacing="1" fill="{xr_fg}">XR</text>
    <text x="2" y="90" font-family="'Avenir Next', 'Helvetica Neue', Arial, sans-serif" font-size="13.5" font-weight="500" letter-spacing="1.6" fill="{sub}">IMMERSIVE CARD-BASED LEARNING</text>
  </g>
</svg>
"""


def app_icon_svg() -> str:
    return f"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" width="512" height="512" role="img" aria-label="VisionCards XR App Icon">
  <title>VisionCards XR App Icon</title>
  <rect x="0" y="0" width="512" height="512" rx="108" fill="{PALETTE['navy']}"/>
  <rect x="28" y="28" width="456" height="456" rx="84" fill="none" stroke="#24406E" stroke-width="2.5"/>
  <!-- Subtle technical crosshair ticks -->
  <line x1="256" y1="54" x2="256" y2="76" stroke="#39B5B0" stroke-width="3" opacity="0.55"/>
  <g transform="translate(86,86) scale(3.15)">
    {emblem_svg(
        card_front="#172D52",
        card_mid="#0A1426",
        card_top_stroke="#E8EEF7",
        accent="#39B5B0",
        dot_color="#E58B4C",
    )}
  </g>
  <rect x="190" y="394" width="132" height="46" rx="10" fill="{PALETTE['teal']}"/>
  <text x="256" y="426" text-anchor="middle" font-family="'SF Mono', Menlo, Consolas, monospace" font-size="26" font-weight="700" letter-spacing="2.5" fill="#FFFFFF">VC·XR</text>
</svg>
"""


def github_banner_svg() -> str:
    # Module swatch pills for the five finalized cards
    modules = [
        ("VC-001", "Human Skull", "#4F5D75"),
        ("VC-002", "Human Heart", "#A63A50"),
        ("VC-003", "Earth Layers", "#2B6CB0"),
        ("VC-004", "Solar System", "#2C5282"),
        ("VC-005", "Volcano", "#B45309"),
    ]
    pills = []
    x = 76
    for cid, label, color in modules:
        pills.append(
            f'<g transform="translate({x},296)">'
            f'<rect width="164" height="44" rx="8" fill="#132645" stroke="#28436D" stroke-width="1.2"/>'
            f'<circle cx="18" cy="22" r="5" fill="{color}"/>'
            f'<text x="31" y="19" font-family="\'SF Mono\', Menlo, monospace" font-size="10.5" font-weight="700" fill="#8FB3D9">{cid}</text>'
            f'<text x="31" y="34" font-family="\'Avenir Next\', \'Helvetica Neue\', sans-serif" font-size="12" font-weight="600" fill="#F0F4FA">{label}</text>'
            f"</g>"
        )
        x += 176

    return f"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1280 390" width="1280" height="390" role="img" aria-label="VisionCards XR GitHub Banner">
  <title>VisionCards XR GitHub Banner</title>
  <rect width="1280" height="390" fill="{PALETTE['navy']}"/>
  <!-- Clean architectural dot grid -->
  <defs>
    <pattern id="grid" width="32" height="32" patternUnits="userSpaceOnUse">
      <circle cx="16" cy="16" r="1" fill="#284673" opacity="0.55"/>
    </pattern>
  </defs>
  <rect width="1280" height="390" fill="url(#grid)"/>

  <!-- Right-side geometric card motif -->
  <g transform="translate(918,46) scale(2.8)" opacity="0.92">
    {emblem_svg(
        card_front="#162B4F",
        card_mid="#0A1428",
        card_top_stroke="#DCE6F5",
        accent="#39B5B0",
        dot_color="#E58B4C",
    )}
  </g>

  <!-- Subtle left accent bar -->
  <rect x="0" y="0" width="8" height="390" fill="{PALETTE['teal']}"/>
  <rect x="0" y="296" width="8" height="94" fill="{PALETTE['amber']}"/>

  <!-- Eyebrow tag -->
  <g transform="translate(76,66)">
    <rect width="268" height="30" rx="15" fill="#132645" stroke="#2D5B7A" stroke-width="1.2"/>
    <circle cx="18" cy="15" r="4.5" fill="#39B5B0"/>
    <text x="32" y="20" font-family="'SF Mono', Menlo, monospace" font-size="11.5" font-weight="600" letter-spacing="1.2" fill="#9FD6D4">AR · VR · MIXED REALITY · AI</text>
  </g>

  <!-- Title -->
  <g transform="translate(76,162)">
    <text x="0" y="0" font-family="'Avenir Next', 'Helvetica Neue', Arial, sans-serif" font-size="68" font-weight="700" letter-spacing="-1.6" fill="#FFFFFF">VisionCards</text>
    <rect x="408" y="-50" width="102" height="56" rx="10" fill="{PALETTE['teal']}"/>
    <text x="459" y="-10" text-anchor="middle" font-family="'SF Mono', Menlo, Consolas, monospace" font-size="34" font-weight="700" letter-spacing="2" fill="#FFFFFF">XR</text>
  </g>

  <!-- Academic subtitle -->
  <text x="76" y="212" font-family="'Avenir Next', 'Helvetica Neue', Arial, sans-serif" font-size="22" font-weight="500" fill="#CBD8EA">AI-Powered Card-Based Immersive Learning Platform</text>
  <text x="76" y="242" font-family="'Avenir Next', 'Helvetica Neue', Arial, sans-serif" font-size="17" font-weight="400" fill="#8FA6C4">Physical Educational Cards  ·  Interactive 3D Models  ·  Bilingual Content (EN / TE)  ·  Meta Quest 3 Target</text>

  <!-- Divider -->
  <line x1="76" y1="272" x2="940" y2="272" stroke="#28436D" stroke-width="1.2"/>

  <!-- Five finalized modules -->
  {''.join(pills)}
</svg>
"""


def render_svg_to_png(svg_path: Path, png_path: Path, width: int, height: int, transparent: bool = False) -> None:
    html = f"""<!doctype html>
<html>
<head>
<meta charset="utf-8">
<style>
  * {{ margin: 0; padding: 0; box-sizing: border-box; }}
  html, body {{ width: {width}px; height: {height}px; background: {'transparent' if transparent else '#ffffff'}; overflow: hidden; }}
  img, svg {{ width: {width}px; height: {height}px; display: block; }}
</style>
</head>
<body>{svg_path.read_text(encoding='utf-8')}</body>
</html>"""
    with tempfile.NamedTemporaryFile("w", suffix=".html", delete=False, encoding="utf-8") as tmp:
        tmp.write(html)
        tmp_path = Path(tmp.name)
    try:
        cmd = [
            CHROME,
            "--headless=new",
            "--disable-gpu",
            "--no-sandbox",
            "--hide-scrollbars",
            f"--window-size={width},{height}",
            "--force-device-scale-factor=2",
            f"--screenshot={png_path}",
        ]
        if transparent:
            cmd.append("--default-background-color=00000000")
        cmd.append(tmp_path.as_uri())
        subprocess.run(cmd, check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    finally:
        tmp_path.unlink(missing_ok=True)


def main() -> None:
    BRAND_DIR.mkdir(parents=True, exist_ok=True)
    specs = [
        ("logo-primary", logo_lockup("primary"), 540, 128, True),
        ("logo-light", logo_lockup("light"), 540, 128, False),
        ("logo-dark", logo_lockup("dark"), 540, 128, False),
        ("app-icon", app_icon_svg(), 512, 512, True),
        ("github-banner", github_banner_svg(), 1280, 390, False),
    ]
    for name, content, w, h, transparent in specs:
        svg_path = BRAND_DIR / f"{name}.svg"
        png_path = BRAND_DIR / f"{name}.png"
        svg_path.write_text(content.strip() + "\n", encoding="utf-8")
        render_svg_to_png(svg_path, png_path, w, h, transparent=transparent)
        print(f"Generated {svg_path.name} and {png_path.name} ({png_path.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
