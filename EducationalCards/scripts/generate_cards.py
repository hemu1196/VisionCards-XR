#!/usr/bin/env python3
"""Generate VisionCards XR double-sided printable educational cards (85.6 × 54 mm).

Creates:
- EducationalCards/Designs/*.svg       (10 editable front/back SVGs)
- EducationalCards/Markers/*.svg/.png  (5 provisional QR codes + marker-registry.json)
- EducationalCards/Previews/*.png      (10 card previews + cards-overview.png)
- EducationalCards/Printable/*.pdf     (5 individual 2-page PDFs + combined duplex A4 PDF)
- EducationalCards/card-registry.json  (authoritative Mac-side card registry reference)

Uses pure Python + qrcode + headless Google Chrome for crisp vector PDFs,
high-DPI PNGs, and native macOS CoreText shaping for Telugu text.
"""

from __future__ import annotations

import html
import json
import subprocess
import tempfile
from pathlib import Path

import qrcode
import qrcode.image.svg

ROOT = Path(__file__).resolve().parents[2]
EC_DIR = ROOT / "EducationalCards"
DESIGNS_DIR = EC_DIR / "Designs"
PREVIEWS_DIR = EC_DIR / "Previews"
PRINT_DIR = EC_DIR / "Printable"
MARKERS_DIR = EC_DIR / "Markers"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"

CARDS = [
    {
        "card_id": "VC-001",
        "module_id": "skull",
        "title": "Human Skull",
        "title_te": "మానవ పుర్రె",
        "category": "Anatomy · Osteology",
        "subtitle": "22 interlocking bones protecting brain & senses",
        "accent": "#4F5D75",
        "accent_soft": "#EEF1F5",
        "intro": "The human skull is a protective bony framework made of 8 cranial bones that house the brain and 14 facial bones that shape the face and support sensory organs.",
        "objectives": [
            "Distinguish cranial bones from facial bones.",
            "Locate major sutures, orbits, and the mandible.",
            "Explain how the skull protects the brain and enables speech.",
        ],
    },
    {
        "card_id": "VC-002",
        "module_id": "heart",
        "title": "Human Heart",
        "title_te": "మానవ గుండె",
        "category": "Anatomy · Cardiology",
        "subtitle": "Four-chamber muscular pump of circulation",
        "accent": "#A63A50",
        "accent_soft": "#FBF0F2",
        "intro": "The human heart is a muscular four-chambered organ that continuously drives oxygen-poor blood to the lungs and oxygen-rich blood to the entire body.",
        "objectives": [
            "Identify the four chambers and major blood vessels.",
            "Trace blood flow through pulmonary and systemic loops.",
            "Explain how heart valves prevent backward blood flow.",
        ],
    },
    {
        "card_id": "VC-003",
        "module_id": "earth",
        "title": "Earth's Internal Structure",
        "title_te": "భూమి అంతర్గత నిర్మాణం",
        "category": "Earth Science · Geophysics",
        "subtitle": "Concentric crust, mantle, and dual-layer core",
        "accent": "#2B6CB0",
        "accent_soft": "#EEF5FC",
        "intro": "Earth is composed of layered concentric shells—crust, mantle, liquid outer core, and solid inner core—revealed by seismic waves traveling inside the planet.",
        "objectives": [
            "Order Earth's layers from crust to inner core.",
            "Compare thickness, temperature, and state of each layer.",
            "Connect core convection to Earth's magnetic field.",
        ],
    },
    {
        "card_id": "VC-004",
        "module_id": "solar-system",
        "title": "Solar System",
        "title_te": "సౌర కుటుంబం",
        "category": "Astronomy · Astrophysics",
        "subtitle": "Sun, eight orbiting planets, and minor bodies",
        "accent": "#1E3A5F",
        "accent_soft": "#EDF2F8",
        "intro": "Bound by the Sun's gravity, the Solar System spans four rocky inner planets, the asteroid belt, four giant outer planets, and distant icy worlds.",
        "objectives": [
            "Classify terrestrial versus gas and ice giant planets.",
            "Compare orbital order and relative planetary scale.",
            "Explain how gravity governs elliptical planetary orbits.",
        ],
    },
    {
        "card_id": "VC-005",
        "module_id": "volcano",
        "title": "Volcano",
        "title_te": "అగ్నిపర్వతం",
        "category": "Geology · Volcanology",
        "subtitle": "Magma conduit, crater, and volcanic strata",
        "accent": "#B45309",
        "accent_soft": "#FCF4EB",
        "intro": "A volcano is an opening in Earth's crust where magma, gases, and tephra escape from deep underground, shaping landforms along tectonic boundaries.",
        "objectives": [
            "Label the magma chamber, conduit, crater, and strata.",
            "Distinguish magma beneath ground from erupted lava.",
            "Explain why eruptions occur near plate boundaries.",
        ],
    },
]


def mini_brand_mark(accent: str) -> str:
    return f"""
    <g transform="scale(0.32)">
      <polygon points="48,74 90,56 48,38 6,56" fill="#CBD5E1"/>
      <polygon points="48,59 86,43 48,27 10,43" fill="#FFFFFF" stroke="#0F1F3D" stroke-width="5" stroke-linejoin="round"/>
      <polygon points="48,40 80,26 48,12 16,26" fill="none" stroke="{accent}" stroke-width="5.5" stroke-linejoin="round"/>
      <circle cx="48" cy="26" r="7" fill="#C46A2B"/>
    </g>
    """


def illustration_skull() -> str:
    return """
    <svg viewBox="0 0 220 200" xmlns="http://www.w3.org/2000/svg">
      <!-- Subtle drafting ring -->
      <circle cx="110" cy="96" r="80" fill="#E6EBF2" stroke="#CBD5E1" stroke-width="1.5" stroke-dasharray="4 4"/>
      <!-- Cranium dome -->
      <path d="M56,96 C52,44 76,20 110,20 C144,20 168,44 164,96 C163,111 156,122 148,128 L142,148 C140,156 134,158 128,158 L126,174 C124,180 118,182 110,182 C102,182 96,180 94,174 L92,158 C86,158 80,156 78,148 L72,128 C64,122 57,111 56,96 Z"
            fill="#F8FAFC" stroke="#2D3A4F" stroke-width="3.2" stroke-linejoin="round"/>
      <!-- Subtle shading -->
      <path d="M110,22 C142,22 165,45 161,95 C160,108 154,119 146,126 L139,147 C138,152 134,155 129,155 L125,172 C123,176 118,179 110,179 L110,145 Z"
            fill="#E9EEF5" opacity="0.55"/>
      <!-- Coronal suture line -->
      <path d="M68,62 Q82,56 92,62 Q102,54 110,60 Q118,54 128,62 Q138,56 152,62"
            fill="none" stroke="#64748B" stroke-width="1.6" stroke-dasharray="3 2"/>
      <!-- Zygomatic arches -->
      <path d="M60,106 Q70,120 82,118" fill="none" stroke="#2D3A4F" stroke-width="2.4" stroke-linecap="round"/>
      <path d="M160,106 Q150,120 138,118" fill="none" stroke="#2D3A4F" stroke-width="2.4" stroke-linecap="round"/>
      <!-- Left & right orbits -->
      <ellipse cx="88" cy="96" rx="18" ry="16" transform="rotate(-6 88 96)" fill="#2D3A4F"/>
      <ellipse cx="88" cy="96" rx="14" ry="12" transform="rotate(-6 88 96)" fill="#1E293B"/>
      <ellipse cx="132" cy="96" rx="18" ry="16" transform="rotate(6 132 96)" fill="#2D3A4F"/>
      <ellipse cx="132" cy="96" rx="14" ry="12" transform="rotate(6 132 96)" fill="#1E293B"/>
      <!-- Nasal cavity (piriform aperture) -->
      <path d="M110,109 L101,132 Q110,136 119,132 Z" fill="#2D3A4F"/>
      <line x1="110" y1="112" x2="110" y2="133" stroke="#94A3B8" stroke-width="1.4"/>
      <!-- Teeth row (maxilla & mandible) -->
      <rect x="86" y="143" width="48" height="15" rx="4" fill="#FFFFFF" stroke="#2D3A4F" stroke-width="2"/>
      <line x1="86" y1="150.5" x2="134" y2="150.5" stroke="#2D3A4F" stroke-width="1.6"/>
      <line x1="94" y1="143" x2="94" y2="158" stroke="#64748B" stroke-width="1.2"/>
      <line x1="102" y1="143" x2="102" y2="158" stroke="#64748B" stroke-width="1.2"/>
      <line x1="110" y1="143" x2="110" y2="158" stroke="#2D3A4F" stroke-width="1.4"/>
      <line x1="118" y1="143" x2="118" y2="158" stroke="#64748B" stroke-width="1.2"/>
      <line x1="126" y1="143" x2="126" y2="158" stroke="#64748B" stroke-width="1.2"/>
      <!-- Chin ridge -->
      <path d="M98,171 Q110,176 122,171" fill="none" stroke="#64748B" stroke-width="1.8" stroke-linecap="round"/>
      <!-- Callout dots -->
      <circle cx="110" cy="36" r="3.5" fill="#0E7C7B"/>
      <circle cx="67" cy="112" r="3.5" fill="#C46A2B"/>
      <circle cx="144" cy="158" r="3.5" fill="#4F5D75"/>
    </svg>
    """


def illustration_heart() -> str:
    return """
    <svg viewBox="0 0 220 200" xmlns="http://www.w3.org/2000/svg">
      <circle cx="110" cy="100" r="80" fill="#F9EBEF" stroke="#E5C8D0" stroke-width="1.5" stroke-dasharray="4 4"/>
      <!-- Superior Vena Cava (deoxygenated blue) -->
      <path d="M74,30 L74,78 L92,78 L92,30 Z" fill="#3B6E9C" stroke="#1E3A5F" stroke-width="2.4"/>
      <ellipse cx="83" cy="30" rx="9" ry="3.5" fill="#2A5378" stroke="#1E3A5F" stroke-width="1.8"/>
      <!-- Aorta arch (oxygenated crimson) -->
      <path d="M100,82 C98,42 128,24 146,38 C156,46 154,62 146,72 L134,62 C139,55 138,49 133,46 C125,42 114,52 115,82 Z"
            fill="#C0394D" stroke="#6E1D2B" stroke-width="2.4" stroke-linejoin="round"/>
      <!-- Aortic branches -->
      <rect x="114" y="21" width="6" height="17" rx="2" fill="#C0394D" stroke="#6E1D2B" stroke-width="1.8"/>
      <rect x="125" y="18" width="6" height="16" rx="2" fill="#C0394D" stroke="#6E1D2B" stroke-width="1.8"/>
      <rect x="136" y="22" width="6" height="15" rx="2" fill="#C0394D" stroke="#6E1D2B" stroke-width="1.8"/>
      <!-- Pulmonary artery -->
      <path d="M102,78 C102,60 124,54 150,58 L150,69 C128,66 114,68 114,82 Z"
            fill="#4B80AF" stroke="#1E3A5F" stroke-width="2.2" stroke-linejoin="round"/>
      <!-- Main heart silhouette -->
      <path d="M108,76 C84,60 52,72 56,108 C60,144 96,170 116,180 C138,166 168,136 164,98 C162,72 132,62 108,76 Z"
            fill="#A63A50" stroke="#631C2A" stroke-width="3" stroke-linejoin="round"/>
      <!-- Right side subtle blue tint showing septum/dual circuit -->
      <path d="M108,77 C86,62 56,74 59,108 C62,138 92,162 113,174 L111,116 C109,98 108,86 108,77 Z"
            fill="#7D3043" opacity="0.65"/>
      <!-- Chamber cutaway hints -->
      <path d="M76,94 C78,86 96,86 99,98 L100,114 C86,118 74,110 76,94 Z" fill="#4B80AF" opacity="0.55" stroke="#F9EBEF" stroke-width="1.4"/>
      <path d="M78,120 C88,120 100,122 103,128 L108,158 C92,148 80,136 78,120 Z" fill="#3B6E9C" opacity="0.55" stroke="#F9EBEF" stroke-width="1.4"/>
      <path d="M120,96 C122,86 144,86 146,100 L144,114 C132,118 120,112 120,96 Z" fill="#D9576B" opacity="0.55" stroke="#F9EBEF" stroke-width="1.4"/>
      <path d="M119,122 C130,120 144,120 146,128 C144,144 132,158 119,166 Z" fill="#C74358" opacity="0.6" stroke="#F9EBEF" stroke-width="1.4"/>
      <!-- Coronary vessels -->
      <path d="M112,86 Q108,118 124,148" fill="none" stroke="#FDE2E4" stroke-width="2" stroke-linecap="round"/>
      <path d="M111,112 Q126,116 140,128" fill="none" stroke="#FDE2E4" stroke-width="1.4" stroke-linecap="round"/>
      <!-- Flow indicator dots -->
      <circle cx="83" cy="54" r="3" fill="#93C5FD"/>
      <circle cx="144" cy="48" r="3" fill="#FCA5A5"/>
    </svg>
    """


def illustration_earth() -> str:
    return """
    <svg viewBox="0 0 220 200" xmlns="http://www.w3.org/2000/svg">
      <!-- Subtle atmosphere halo -->
      <circle cx="110" cy="100" r="84" fill="#EBF4FC" stroke="#BFD8F2" stroke-width="1.4" stroke-dasharray="4 3"/>
      <!-- Outer Earth sphere (ocean blue) -->
      <circle cx="110" cy="100" r="74" fill="#2B6CB0" stroke="#1A365D" stroke-width="2.6"/>
      <!-- Stylised continents on visible left-bottom surface -->
      <path d="M52,72 Q68,62 78,74 Q84,88 72,98 Q62,102 58,114 Q68,124 64,142 Q46,128 42,102 Q42,84 52,72 Z" fill="#4D8B6F"/>
      <path d="M74,146 Q88,136 102,148 Q106,162 96,170 Q76,166 74,146 Z" fill="#4D8B6F"/>
      <!-- Cutaway wedge (top-right quadrant) -->
      <!-- Mantle -->
      <path d="M110,100 L110,26 A74,74 0 0,1 184,100 Z" fill="#C2410C" stroke="#7C2D12" stroke-width="1.8"/>
      <!-- Crust rim on cutaway -->
      <path d="M110,26 A74,74 0 0,1 184,100 L177,100 A67,67 0 0,0 110,33 Z" fill="#475569"/>
      <!-- Outer mantle (lighter) -->
      <path d="M110,100 L110,33 A67,67 0 0,1 177,100 Z" fill="#D97706" opacity="0.88"/>
      <!-- Lower mantle -->
      <path d="M110,100 L110,48 A52,52 0 0,1 162,100 Z" fill="#B45309"/>
      <!-- Outer core (molten amber-gold) -->
      <path d="M110,100 L110,64 A36,36 0 0,1 146,100 Z" fill="#EAB308"/>
      <!-- Inner core (solid bright core) -->
      <path d="M110,100 L110,82 A18,18 0 0,1 128,100 Z" fill="#FEF08A" stroke="#CA8A04" stroke-width="1.5"/>
      <!-- Full inner center dot -->
      <circle cx="110" cy="100" r="9" fill="#FEF9C3" stroke="#A16207" stroke-width="1.4"/>
      <!-- Cutaway crisp edge lines -->
      <line x1="110" y1="26" x2="110" y2="100" stroke="#1E293B" stroke-width="2"/>
      <line x1="110" y1="100" x2="184" y2="100" stroke="#1E293B" stroke-width="2"/>
      <!-- Subtle layer indicator labels -->
      <line x1="154" y1="45" x2="176" y2="30" stroke="#1E293B" stroke-width="1.2"/>
      <circle cx="154" cy="45" r="2.2" fill="#1E293B"/>
      <text x="178" y="29" font-family="'Avenir Next', sans-serif" font-size="8.5" font-weight="700" fill="#1E293B">Mantle</text>
      <line x1="133" y1="77" x2="177" y2="54" stroke="#1E293B" stroke-width="1.2"/>
      <circle cx="133" cy="77" r="2.2" fill="#1E293B"/>
      <text x="180" y="56" font-family="'Avenir Next', sans-serif" font-size="8.5" font-weight="700" fill="#1E293B">Core</text>
      <text x="115" y="19" font-family="'Avenir Next', sans-serif" font-size="8" font-weight="700" fill="#475569">Crust</text>
    </svg>
    """


def illustration_solar_system() -> str:
    return """
    <svg viewBox="0 0 220 200" xmlns="http://www.w3.org/2000/svg">
      <!-- Deep observatory backdrop -->
      <rect x="10" y="16" width="200" height="168" rx="18" fill="#12243F"/>
      <!-- Subtle stars -->
      <circle cx="32" cy="36" r="1.2" fill="#E2E8F0" opacity="0.8"/>
      <circle cx="182" cy="40" r="1.4" fill="#FFFFFF" opacity="0.85"/>
      <circle cx="192" cy="148" r="1.1" fill="#CBD5E1" opacity="0.75"/>
      <circle cx="44" cy="158" r="1.3" fill="#E2E8F0" opacity="0.7"/>
      <circle cx="152" cy="32" r="0.9" fill="#93C5FD" opacity="0.8"/>
      <circle cx="28" cy="112" r="1" fill="#FFFFFF" opacity="0.6"/>
      <circle cx="174" cy="164" r="1" fill="#E2E8F0" opacity="0.65"/>
      <!-- Elliptical orbits -->
      <ellipse cx="110" cy="100" rx="28" ry="18" fill="none" stroke="#36547E" stroke-width="1"/>
      <ellipse cx="110" cy="100" rx="40" ry="26" fill="none" stroke="#36547E" stroke-width="1"/>
      <ellipse cx="110" cy="100" rx="54" ry="35" fill="none" stroke="#476B9C" stroke-width="1.1"/>
      <ellipse cx="110" cy="100" rx="68" ry="44" fill="none" stroke="#36547E" stroke-width="1"/>
      <ellipse cx="110" cy="100" rx="84" ry="55" fill="none" stroke="#36547E" stroke-width="1"/>
      <ellipse cx="110" cy="100" rx="95" ry="64" fill="none" stroke="#2D4A73" stroke-width="1" stroke-dasharray="3 3"/>
      <!-- Sun -->
      <circle cx="110" cy="100" r="20" fill="#F59E0B" opacity="0.28"/>
      <circle cx="110" cy="100" r="14" fill="#F59E0B"/>
      <circle cx="107" cy="96" r="5" fill="#FDE68A" opacity="0.75"/>
      <!-- Planets -->
      <!-- Mercury -->
      <circle cx="136" cy="93" r="3" fill="#94A3B8"/>
      <!-- Venus -->
      <circle cx="76" cy="84" r="4.2" fill="#EAB308"/>
      <!-- Earth + Moon -->
      <circle cx="144" cy="127" r="5.2" fill="#2563EB" stroke="#93C5FD" stroke-width="0.9"/>
      <circle cx="143" cy="126" r="2.2" fill="#4ADE80"/>
      <circle cx="152" cy="122" r="1.4" fill="#E2E8F0"/>
      <!-- Mars -->
      <circle cx="52" cy="124" r="4" fill="#DC4C3E"/>
      <!-- Jupiter -->
      <circle cx="182" cy="70" r="9" fill="#D9A066"/>
      <path d="M174,69 Q182,66 190,69" fill="none" stroke="#9A5B2A" stroke-width="1.5"/>
      <path d="M174,73 Q182,76 190,73" fill="none" stroke="#B4713E" stroke-width="1.2"/>
      <!-- Saturn with ring -->
      <g transform="translate(46,56) rotate(-18)">
        <ellipse cx="0" cy="0" rx="14" ry="4" fill="none" stroke="#E2C799" stroke-width="2.2"/>
        <circle cx="0" cy="0" r="7" fill="#D4B47B"/>
        <path d="M-13,0 A13,3.8 0 0,0 13,0" fill="none" stroke="#F0DFBC" stroke-width="1.8"/>
      </g>
      <!-- Uranus -->
      <circle cx="192" cy="122" r="4.8" fill="#67E8F9"/>
      <!-- Neptune -->
      <circle cx="88" cy="161" r="4.6" fill="#3B82F6"/>
    </svg>
    """


def illustration_volcano() -> str:
    return """
    <svg viewBox="0 0 220 200" xmlns="http://www.w3.org/2000/svg">
      <!-- Sky backdrop -->
      <rect x="10" y="14" width="200" height="172" rx="18" fill="#FBF4EC" stroke="#E8D5BF" stroke-width="1.4"/>
      <!-- Ash & gas plume -->
      <path d="M98,66 C82,56 76,38 92,32 C98,20 120,20 128,31 C146,28 156,42 146,54 C138,60 126,64 122,66 Z"
            fill="#64748B" opacity="0.72"/>
      <path d="M102,64 C94,52 98,38 112,38 C126,38 134,48 122,64 Z" fill="#94A3B8" opacity="0.6"/>
      <!-- Erupting lava arcs -->
      <path d="M106,68 Q94,46 82,58" fill="none" stroke="#EA580C" stroke-width="2.2" stroke-linecap="round"/>
      <path d="M114,68 Q128,44 142,56" fill="none" stroke="#DC2626" stroke-width="2.2" stroke-linecap="round"/>
      <circle cx="79" cy="61" r="2.3" fill="#F97316"/>
      <circle cx="145" cy="60" r="2.2" fill="#EF4444"/>
      <!-- Volcano mountain cone (strata cutaway) -->
      <path d="M22,158 L98,66 L122,66 L198,158 Z" fill="#6B5344" stroke="#3F2E24" stroke-width="2.4" stroke-linejoin="round"/>
      <!-- Strata bands -->
      <path d="M40,136 L102,88 L118,88 L180,136 L186,144 L34,144 Z" fill="#8D6E5A" opacity="0.65"/>
      <path d="M58,116 L104,78 L116,78 L162,116 L168,122 L52,122 Z" fill="#574235" opacity="0.7"/>
      <!-- Ground cross section -->
      <rect x="10" y="154" width="200" height="32" rx="0" fill="#4B3B31"/>
      <rect x="10" y="154" width="200" height="6" fill="#78716C"/>
      <!-- Magma chamber & conduit -->
      <path d="M68,186 C64,162 84,148 110,148 C136,148 156,162 152,186 Z" fill="#DC2626"/>
      <path d="M80,186 C78,168 92,156 110,156 C128,156 142,168 140,186 Z" fill="#F59E0B"/>
      <!-- Central pipe / conduit -->
      <polygon points="103,68 117,68 122,154 98,154" fill="#EA580C"/>
      <polygon points="106,68 114,68 117,154 103,154" fill="#FACC15" opacity="0.75"/>
      <!-- Secondary side vent / sill -->
      <path d="M116,120 L152,110 L156,116 L117,128 Z" fill="#EA580C"/>
      <!-- Lava flowing down slope -->
      <path d="M98,66 L86,86 L74,98 L62,118 L68,122 L82,102 L94,88 L103,68 Z" fill="#F97316"/>
      <!-- Crater rim glow -->
      <ellipse cx="110" cy="67" rx="13" ry="4" fill="#B91C1C"/>
      <ellipse cx="110" cy="67" rx="9" ry="2.2" fill="#FDE047"/>
      <!-- Subtle corner labels -->
      <text x="150" y="169" font-family="'Avenir Next', sans-serif" font-size="8" font-weight="700" fill="#FDE68A">Magma</text>
      <text x="148" y="88" font-family="'Avenir Next', sans-serif" font-size="8" font-weight="700" fill="#3F2E24">Strata</text>
    </svg>
    """


ILLUSTRATIONS = {
    "skull": illustration_skull,
    "heart": illustration_heart,
    "earth": illustration_earth,
    "solar-system": illustration_solar_system,
    "volcano": illustration_volcano,
}


def make_qr_svg(payload: str, out_svg: Path, out_png: Path) -> str:
    """Create vector QR code SVG + PNG and return inner SVG markup for embedding."""
    qr = qrcode.QRCode(
        version=None,
        error_correction=qrcode.constants.ERROR_CORRECT_M,
        box_size=10,
        border=2,
    )
    qr.add_data(payload)
    qr.make(fit=True)

    # PNG output
    img = qr.make_image(fill_color="#0F1F3D", back_color="#FFFFFF")
    img.save(out_png)

    # Build clean crisp path-free rect SVG (universally compatible)
    matrix = qr.get_matrix()
    n = len(matrix)
    rects = []
    for r, row in enumerate(matrix):
        for c, val in enumerate(row):
            if val:
                rects.append(f'<rect x="{c}" y="{r}" width="1.02" height="1.02"/>')
    svg_full = (
        f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {n} {n}" '
        f'width="300" height="300" shape-rendering="crispEdges">'
        f'<rect width="{n}" height="{n}" fill="#FFFFFF"/>'
        f'<g fill="#0F1F3D">{"".join(rects)}</g></svg>\n'
    )
    out_svg.write_text(svg_full, encoding="utf-8")
    return (
        f'<svg viewBox="0 0 {n} {n}" shape-rendering="crispEdges" '
        f'width="180" height="180">'
        f'<rect width="{n}" height="{n}" fill="#FFFFFF"/>'
        f'<g fill="#0F1F3D">{"".join(rects)}</g></svg>'
    )


def card_front_svg(card: dict) -> str:
    cid = card["card_id"]
    accent = card["accent"]
    accent_soft = card["accent_soft"]
    title = html.escape(card["title"])
    subtitle = html.escape(card["subtitle"])
    category = html.escape(card["category"].upper())
    illus = ILLUSTRATIONS[card["module_id"]]()
    # Adapt font size cleanly for longer title
    title_size = 33 if len(card["title"]) > 18 else 42
    title_y = 114 if len(card["title"]) > 18 else 118

    # Wrap long title cleanly
    if card["module_id"] == "earth":
        title_svg = (
            f'<text x="42" y="106" font-family="\'Avenir Next\', \'Helvetica Neue\', sans-serif" '
            f'font-size="30" font-weight="700" letter-spacing="-0.6" fill="#0F1F3D">Earth\'s Internal</text>'
            f'<text x="42" y="138" font-family="\'Avenir Next\', \'Helvetica Neue\', sans-serif" '
            f'font-size="30" font-weight="700" letter-spacing="-0.6" fill="#0F1F3D">Structure</text>'
        )
        subtitle_y = 160
        illus_y = 176
        illus_size = 290
        illus_x = 128
    else:
        title_svg = (
            f'<text x="42" y="{title_y}" font-family="\'Avenir Next\', \'Helvetica Neue\', sans-serif" '
            f'font-size="{title_size}" font-weight="700" letter-spacing="-0.8" fill="#0F1F3D">{title}</text>'
        )
        subtitle_y = 144
        illus_y = 166
        illus_size = 304
        illus_x = 118

    return f"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 856 540" width="856" height="540" role="img" aria-label="{cid} {title} Front">
  <title>{cid} {title} — Front (85.6 mm × 54.0 mm)</title>
  <defs>
    <clipPath id="cardClip-{cid}-f">
      <rect width="856" height="540" rx="31.8"/>
    </clipPath>
    <pattern id="dotGrid-{cid}" width="24" height="24" patternUnits="userSpaceOnUse">
      <circle cx="12" cy="12" r="1" fill="#CBD5E1" opacity="0.55"/>
    </pattern>
  </defs>

  <g clip-path="url(#cardClip-{cid}-f)">
    <!-- Card background -->
    <rect width="856" height="540" fill="#FFFFFF"/>
    <rect width="856" height="540" fill="url(#dotGrid-{cid})"/>
    <!-- Subtle module tint band on right marker side -->
    <rect x="526" y="0" width="330" height="540" fill="{accent_soft}" opacity="0.72"/>
    <line x1="526" y1="0" x2="526" y2="540" stroke="#D5DCE6" stroke-width="1.5"/>

    <!-- Top accent rail -->
    <rect x="0" y="0" width="856" height="18" fill="{accent}"/>
    <rect x="0" y="0" width="140" height="18" fill="#0E7C7B"/>

    <!-- Brand mark (top-left) -->
    <g transform="translate(38,34)">
      {mini_brand_mark(accent)}
      <text x="38" y="21" font-family="'Avenir Next', 'Helvetica Neue', sans-serif" font-size="16" font-weight="700" fill="#0F1F3D">VisionCards</text>
      <rect x="135" y="7" width="30" height="18" rx="4" fill="#0E7C7B"/>
      <text x="150" y="20" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="10.5" font-weight="700" fill="#FFFFFF">XR</text>
    </g>

    <!-- Subject category pill -->
    <g transform="translate(360,39)">
      <rect x="-134" y="0" width="276" height="24" rx="12" fill="{accent_soft}" stroke="{accent}" stroke-width="1.2" opacity="0.95"/>
      <text x="4" y="16" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="10.2" font-weight="700" letter-spacing="0.6" fill="{accent}">{category}</text>
    </g>

    <!-- Card title & subtitle -->
    {title_svg}
    <text x="42" y="{subtitle_y}" font-family="'Avenir Next', 'Helvetica Neue', sans-serif" font-size="14.5" font-weight="500" fill="#4A5B73">{subtitle}</text>

    <!-- Original educational vector illustration -->
    <g transform="translate({illus_x},{illus_y})">
      <svg width="{illus_size}" height="{illus_size}" viewBox="0 0 220 200">{illus}</svg>
    </g>

    <!-- Bottom metadata bar (left side) -->
    <g transform="translate(42,478)">
      <rect x="0" y="0" width="102" height="28" rx="6" fill="#0F1F3D"/>
      <text x="51" y="19" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="14" font-weight="700" letter-spacing="1" fill="#FFFFFF">{cid}</text>
      <text x="114" y="19" font-family="'SF Mono', Menlo, monospace" font-size="11.5" font-weight="600" fill="#64748B">ID: {card['module_id']}</text>
      <text x="462" y="19" text-anchor="end" font-family="'Avenir Next', sans-serif" font-size="11.5" font-weight="600" fill="#64748B">85.6 × 54 mm · FRONT</text>
    </g>

    <!-- Right side: clearly defined replaceable marker area -->
    <g transform="translate(556,48)">
      <text x="135" y="14" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="10.5" font-weight="700" letter-spacing="1.2" fill="{accent}">VISUAL MARKER AREA</text>
      <text x="135" y="30" text-anchor="middle" font-family="'Avenir Next', sans-serif" font-size="10.5" font-weight="500" fill="#4A5B73">Replaceable tracking target zone</text>

      <!-- Marker box 270 x 270 (27 mm × 27 mm inside 29 mm zone) -->
      <rect x="0" y="48" width="270" height="270" rx="10" fill="#FFFFFF" stroke="{accent}" stroke-width="2" stroke-dasharray="9 6"/>

      <!-- Crisp optical registration corner brackets -->
      <path d="M18,86 L18,66 L38,66" fill="none" stroke="#0F1F3D" stroke-width="4" stroke-linecap="square"/>
      <path d="M232,66 L252,66 L252,86" fill="none" stroke="#0F1F3D" stroke-width="4" stroke-linecap="square"/>
      <path d="M18,280 L18,300 L38,300" fill="none" stroke="#0F1F3D" stroke-width="4" stroke-linecap="square"/>
      <path d="M232,300 L252,300 L252,280" fill="none" stroke="#0F1F3D" stroke-width="4" stroke-linecap="square"/>

      <!-- Minimal neutral placeholder reticle (NOT a fake tracking pattern) -->
      <circle cx="135" cy="183" r="46" fill="none" stroke="#CBD5E1" stroke-width="1.8" stroke-dasharray="4 4"/>
      <line x1="135" y1="120" x2="135" y2="246" stroke="#E2E8F0" stroke-width="1.4"/>
      <line x1="72" y1="183" x2="198" y2="183" stroke="#E2E8F0" stroke-width="1.4"/>
      <rect x="103" y="151" width="64" height="64" rx="8" fill="{accent_soft}" stroke="{accent}" stroke-width="1.6"/>
      <text x="135" y="180" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="14" font-weight="700" fill="{accent}">{cid}</text>
      <text x="135" y="198" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="9" font-weight="600" fill="#4A5B73">MARKER</text>

      <!-- Honest status note below marker box -->
      <rect x="0" y="340" width="270" height="68" rx="8" fill="#FFFFFF" stroke="#D5DCE6" stroke-width="1.2"/>
      <circle cx="18" cy="361" r="4.5" fill="#C46A2B"/>
      <text x="30" y="365" font-family="'Avenir Next', sans-serif" font-size="11" font-weight="700" fill="#0F1F3D">Status: Provisional Layout</text>
      <text x="14" y="383" font-family="'Avenir Next', sans-serif" font-size="10.2" fill="#4A5B73">Quest 3 optical target to be inserted</text>
      <text x="14" y="397" font-family="'Avenir Next', sans-serif" font-size="10.2" fill="#4A5B73">after HP Victus tracking validation.</text>

      <!-- Card ID echo -->
      <text x="135" y="454" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="11" font-weight="600" letter-spacing="0.8" fill="#4A5B73">KEEP CLEAR · NO GLOSS LAMINATION</text>
    </g>
  </g>
  <!-- Crisp trim outline -->
  <rect x="0.75" y="0.75" width="854.5" height="538.5" rx="31" fill="none" stroke="#B8C5D6" stroke-width="1.5"/>
</svg>
"""


def wrap_svg_text(text: str, max_chars: int) -> list[str]:
    words = text.split()
    lines: list[str] = []
    cur = ""
    for w in words:
        if len(cur) + len(w) + (1 if cur else 0) <= max_chars:
            cur = f"{cur} {w}".strip()
        else:
            lines.append(cur)
            cur = w
    if cur:
        lines.append(cur)
    return lines


def card_back_svg(card: dict, qr_inner_svg: str, payload: str) -> str:
    cid = card["card_id"]
    accent = card["accent"]
    accent_soft = card["accent_soft"]
    title = html.escape(card["title"])
    title_te = html.escape(card["title_te"])
    category = html.escape(card["category"])

    intro_lines = wrap_svg_text(card["intro"], 58)
    intro_tspans = "".join(
        f'<tspan x="40" dy="{"0" if i == 0 else "18"}">{html.escape(line)}</tspan>'
        for i, line in enumerate(intro_lines)
    )

    obj_items = []
    y = 240
    for idx, obj in enumerate(card["objectives"], start=1):
        obj_items.append(
            f'<circle cx="49" cy="{y - 4}" r="9" fill="{accent}"/>'
            f'<text x="49" y="{y}" text-anchor="middle" font-family="\'SF Mono\', Menlo, monospace" font-size="10.5" font-weight="700" fill="#FFFFFF">{idx}</text>'
            f'<text x="66" y="{y}" font-family="\'Avenir Next\', \'Helvetica Neue\', sans-serif" font-size="13.2" font-weight="500" fill="#1E293B">{html.escape(obj)}</text>'
        )
        y += 29

    steps = [
        "Place card flat on a matte, well-lit surface facing upward.",
        "Open WebDemo/ preview now, or scan later in the Quest 3 app.",
        "Inspect components, switch EN/TE notes, and complete the quiz.",
    ]
    step_items = []
    sy = 374
    for idx, st in enumerate(steps, start=1):
        step_items.append(
            f'<text x="40" y="{sy}" font-family="\'SF Mono\', Menlo, monospace" font-size="11.5" font-weight="700" fill="#0E7C7B">0{idx}</text>'
            f'<text x="64" y="{sy}" font-family="\'Avenir Next\', \'Helvetica Neue\', sans-serif" font-size="12.5" fill="#334155">{html.escape(st)}</text>'
        )
        sy += 24

    return f"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 856 540" width="856" height="540" role="img" aria-label="{cid} {title} Back">
  <title>{cid} {title} — Back (85.6 mm × 54.0 mm)</title>
  <defs>
    <clipPath id="cardClip-{cid}-b">
      <rect width="856" height="540" rx="31.8"/>
    </clipPath>
  </defs>

  <g clip-path="url(#cardClip-{cid}-b)">
    <!-- Background -->
    <rect width="856" height="540" fill="#F8FAFC"/>
    <!-- Right QR panel -->
    <rect x="572" y="84" width="284" height="456" fill="#FFFFFF"/>
    <line x1="572" y1="84" x2="572" y2="540" stroke="#D5DCE6" stroke-width="1.5"/>

    <!-- Header bar -->
    <rect x="0" y="0" width="856" height="84" fill="#0F1F3D"/>
    <rect x="0" y="76" width="856" height="8" fill="{accent}"/>
    <rect x="0" y="76" width="180" height="8" fill="#0E7C7B"/>

    <!-- Header text -->
    <text x="40" y="38" font-family="'Avenir Next', 'Helvetica Neue', sans-serif" font-size="25" font-weight="700" fill="#FFFFFF">{title}</text>
    <text x="40" y="60" font-family="'Kohinoor Telugu', 'Noto Sans Telugu', sans-serif" font-size="14" font-weight="600" fill="#A9C7E8">{title_te}  ·  {html.escape(category)}</text>

    <!-- Header Card ID badge -->
    <rect x="706" y="22" width="112" height="36" rx="7" fill="{accent}"/>
    <text x="762" y="46" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="17" font-weight="700" letter-spacing="1.2" fill="#FFFFFF">{cid}</text>

    <!-- Topic Introduction -->
    <text x="40" y="114" font-family="'SF Mono', Menlo, monospace" font-size="10.8" font-weight="700" letter-spacing="1.2" fill="{accent}">TOPIC INTRODUCTION</text>
    <line x1="40" y1="121" x2="540" y2="121" stroke="#CBD5E1" stroke-width="1.2"/>
    <text x="40" y="143" font-family="'Avenir Next', 'Helvetica Neue', sans-serif" font-size="13.2" fill="#1E293B">{intro_tspans}</text>

    <!-- Learning Objectives -->
    <text x="40" y="212" font-family="'SF Mono', Menlo, monospace" font-size="10.8" font-weight="700" letter-spacing="1.2" fill="{accent}">THREE LEARNING OBJECTIVES</text>
    <line x1="40" y1="219" x2="540" y2="219" stroke="#CBD5E1" stroke-width="1.2"/>
    {''.join(obj_items)}

    <!-- Usage Instructions -->
    <text x="40" y="344" font-family="'SF Mono', Menlo, monospace" font-size="10.8" font-weight="700" letter-spacing="1.2" fill="#0E7C7B">HOW TO USE THIS CARD</text>
    <line x1="40" y1="351" x2="540" y2="351" stroke="#CBD5E1" stroke-width="1.2"/>
    {''.join(step_items)}

    <!-- Footer left -->
    <line x1="40" y1="470" x2="540" y2="470" stroke="#D5DCE6" stroke-width="1.1"/>
    <text x="40" y="494" font-family="'Avenir Next', sans-serif" font-size="11.2" font-weight="700" fill="#0F1F3D">VisionCards XR</text>
    <text x="132" y="494" font-family="'Avenir Next', sans-serif" font-size="10.8" fill="#64748B">AI-Powered Card-Based Immersive Learning</text>
    <text x="40" y="512" font-family="'SF Mono', Menlo, monospace" font-size="10" fill="#64748B">github.com/hemu1196/VisionCards-XR  ·  BACK</text>

    <!-- Right Column: QR code -->
    <text x="714" y="114" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="10.5" font-weight="700" letter-spacing="1.1" fill="#0F1F3D">CARD IDENTIFIER QR</text>
    <rect x="614" y="128" width="200" height="200" rx="10" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1.6"/>
    <g transform="translate(624,138)">
      {qr_inner_svg}
    </g>

    <rect x="614" y="344" width="200" height="32" rx="6" fill="{accent_soft}"/>
    <text x="714" y="364" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="10.8" font-weight="700" fill="{accent}">{html.escape(payload)}</text>

    <!-- Honest tracking caveat -->
    <rect x="606" y="394" width="216" height="66" rx="8" fill="#FFFBEB" stroke="#E5C07B" stroke-width="1.2"/>
    <text x="714" y="416" text-anchor="middle" font-family="'Avenir Next', sans-serif" font-size="10.5" font-weight="700" fill="#92400E">Provisional Payload</text>
    <text x="714" y="432" text-anchor="middle" font-family="'Avenir Next', sans-serif" font-size="9.6" fill="#78350F">QR is not yet validated for</text>
    <text x="714" y="446" text-anchor="middle" font-family="'Avenir Next', sans-serif" font-size="9.6" fill="#78350F">Meta Quest 3 tracking.</text>

    <!-- Small bilingual footer tag -->
    <text x="714" y="494" text-anchor="middle" font-family="'SF Mono', Menlo, monospace" font-size="12" font-weight="700" fill="#0F1F3D">{cid} · {card['module_id']}</text>
    <text x="714" y="512" text-anchor="middle" font-family="'Avenir Next', sans-serif" font-size="10" fill="#64748B">ISO/IEC 7810 ID-1 (85.6 × 54 mm)</text>
  </g>
  <rect x="0.75" y="0.75" width="854.5" height="538.5" rx="31" fill="none" stroke="#B8C5D6" stroke-width="1.5"/>
</svg>
"""


def render_html_to_png(html_text: str, out_png: Path, width: int, height: int, scale: int = 2) -> None:
    with tempfile.NamedTemporaryFile("w", suffix=".html", delete=False, encoding="utf-8") as tmp:
        tmp.write(html_text)
        tmp_path = Path(tmp.name)
    try:
        subprocess.run(
            [
                CHROME,
                "--headless=new",
                "--disable-gpu",
                "--no-sandbox",
                "--hide-scrollbars",
                f"--window-size={width},{height}",
                f"--force-device-scale-factor={scale}",
                f"--screenshot={out_png}",
                tmp_path.as_uri(),
            ],
            check=True,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )
    finally:
        tmp_path.unlink(missing_ok=True)


def render_html_to_pdf(html_text: str, out_pdf: Path) -> None:
    with tempfile.NamedTemporaryFile("w", suffix=".html", delete=False, encoding="utf-8") as tmp:
        tmp.write(html_text)
        tmp_path = Path(tmp.name)
    try:
        subprocess.run(
            [
                CHROME,
                "--headless=new",
                "--disable-gpu",
                "--no-sandbox",
                "--no-pdf-header-footer",
                f"--print-to-pdf={out_pdf}",
                tmp_path.as_uri(),
            ],
            check=True,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )
    finally:
        tmp_path.unlink(missing_ok=True)


def main() -> None:
    for d in (DESIGNS_DIR, PREVIEWS_DIR, PRINT_DIR, MARKERS_DIR):
        d.mkdir(parents=True, exist_ok=True)

    registry_cards = []
    marker_entries = []
    overview_items = []
    a4_front_cells = []
    a4_back_cells = []

    for card in CARDS:
        cid = card["card_id"]
        slug = card["module_id"]
        base = f"{cid}_{slug}"
        payload = f"VCXR|v1|{cid}|{slug}"

        qr_svg_path = MARKERS_DIR / f"{base}_qr.svg"
        qr_png_path = MARKERS_DIR / f"{base}_qr.png"
        qr_inner = make_qr_svg(payload, qr_svg_path, qr_png_path)

        front_svg = card_front_svg(card)
        back_svg = card_back_svg(card, qr_inner, payload)

        front_svg_path = DESIGNS_DIR / f"{base}_front.svg"
        back_svg_path = DESIGNS_DIR / f"{base}_back.svg"
        front_svg_path.write_text(front_svg, encoding="utf-8")
        back_svg_path.write_text(back_svg, encoding="utf-8")

        front_png_path = PREVIEWS_DIR / f"{base}_front.png"
        back_png_path = PREVIEWS_DIR / f"{base}_back.png"

        for svg_content, png_path in ((front_svg, front_png_path), (back_svg, back_png_path)):
            render_html_to_png(
                f"""<!doctype html><html><head><meta charset="utf-8">
                <style>*{{margin:0;padding:0;box-sizing:border-box}}html,body{{width:856px;height:540px;background:#ffffff;overflow:hidden}}svg{{width:856px;height:540px;display:block}}</style>
                </head><body>{svg_content}</body></html>""",
                png_path,
                856,
                540,
                scale=2,
            )

        # Individual 2-page printable PDF (exact 85.6 mm × 54.0 mm)
        pdf_path = PRINT_DIR / f"{base}_print.pdf"
        render_html_to_pdf(
            f"""<!doctype html><html><head><meta charset="utf-8">
            <style>
              @page {{ size: 85.6mm 54mm; margin: 0; }}
              * {{ margin: 0; padding: 0; box-sizing: border-box; }}
              html, body {{ width: 85.6mm; background: #ffffff; }}
              .page {{ width: 85.6mm; height: 54mm; page-break-after: always; overflow: hidden; }}
              .page:last-child {{ page-break-after: auto; }}
              .page svg {{ width: 85.6mm; height: 54mm; display: block; }}
            </style></head><body>
              <div class="page">{front_svg}</div>
              <div class="page">{back_svg}</div>
            </body></html>""",
            pdf_path,
        )

        overview_items.append(
            f"""<div class="card-pair">
              <div class="pair-head"><span class="badge">{cid}</span><strong>{html.escape(card['title'])}</strong><span class="cat">{html.escape(card['category'])}</span></div>
              <div class="pair-imgs">
                <img src="{front_png_path.as_uri()}" alt="{cid} front"/>
                <img src="{back_png_path.as_uri()}" alt="{cid} back"/>
              </div>
            </div>"""
        )

        a4_front_cells.append(f'<div class="slot"><div class="crop">{front_svg}</div></div>')
        a4_back_cells.append(f'<div class="slot"><div class="crop">{back_svg}</div></div>')

        registry_cards.append(
            {
                "card_id": cid,
                "module_id": slug,
                "title": card["title"],
                "title_te": card["title_te"],
                "category": card["category"],
                "dimensions_mm": {"width": 85.6, "height": 54.0, "corner_radius": 3.18},
                "accent_color": card["accent"],
                "qr_payload": payload,
                "tracking_status": "provisional_pending_quest3_validation",
                "files": {
                    "front_svg": f"EducationalCards/Designs/{base}_front.svg",
                    "back_svg": f"EducationalCards/Designs/{base}_back.svg",
                    "front_png": f"EducationalCards/Previews/{base}_front.png",
                    "back_png": f"EducationalCards/Previews/{base}_back.png",
                    "individual_pdf": f"EducationalCards/Printable/{base}_print.pdf",
                    "qr_svg": f"EducationalCards/Markers/{base}_qr.svg",
                    "qr_png": f"EducationalCards/Markers/{base}_qr.png",
                },
            }
        )
        marker_entries.append(
            {
                "card_id": cid,
                "module_id": slug,
                "marker_zone_mm": {"width": 27.0, "height": 27.0, "position": "front_right"},
                "qr_payload": payload,
                "qr_error_correction": "M",
                "qr_svg": f"EducationalCards/Markers/{base}_qr.svg",
                "qr_png": f"EducationalCards/Markers/{base}_qr.png",
                "quest3_validated": False,
                "notes": "Replaceable marker region. Final optical tracking pattern to be supplied by HP Victus / Unity team after Meta Quest 3 validation.",
            }
        )
        print(f"Generated card assets for {base}")

    # Combined A4 duplex-aligned printable sheet (2 columns × 3 rows, 5 cards)
    # Pad 6th slot so horizontal flip on page 2 aligns cleanly for flip-on-long-edge duplex printing
    empty_slot = '<div class="slot empty"><div class="crop placeholder">VisionCards XR · Extra Cut Margin / Alignment Check</div></div>'
    fronts_grid = a4_front_cells + [empty_slot]
    backs_padded = a4_back_cells + [empty_slot]
    # Mirror each pair of columns (0<->1, 2<->3, 4<->5) for duplex long-edge flip
    backs_mirrored = [
        backs_padded[1], backs_padded[0],
        backs_padded[3], backs_padded[2],
        backs_padded[5], backs_padded[4],
    ]

    a4_pdf = PRINT_DIR / "VisionCards-XR_All_Cards_A4.pdf"
    a4_html = f"""<!doctype html><html><head><meta charset="utf-8">
    <style>
      @page {{ size: A4 portrait; margin: 0; }}
      * {{ margin: 0; padding: 0; box-sizing: border-box; }}
      body {{ font-family: 'Avenir Next', 'Helvetica Neue', sans-serif; background: #fff; color: #0F1F3D; }}
      .sheet {{ width: 210mm; height: 297mm; padding: 16mm 14mm 14mm 14mm; page-break-after: always; position: relative; }}
      .sheet:last-child {{ page-break-after: auto; }}
      .head {{ display: flex; justify-content: space-between; align-items: baseline; border-bottom: 0.4mm solid #CBD5E1; padding-bottom: 3mm; margin-bottom: 10mm; }}
      .head h1 {{ font-size: 13pt; font-weight: 700; letter-spacing: -0.2pt; }}
      .head span {{ font-size: 8pt; color: #4A5B73; font-family: 'SF Mono', Menlo, monospace; }}
      .grid {{ display: grid; grid-template-columns: 85.6mm 85.6mm; column-gap: 10.8mm; row-gap: 14mm; justify-content: center; }}
      .slot {{ position: relative; width: 85.6mm; height: 54mm; }}
      .crop {{ width: 85.6mm; height: 54mm; outline: 0.25mm dashed #94A3B8; outline-offset: 1.5mm; }}
      .crop svg {{ width: 85.6mm; height: 54mm; display: block; }}
      .empty .crop {{ display: flex; align-items: center; justify-content: center; font-size: 7.5pt; color: #64748B; text-align: center; padding: 4mm; background: #F8FAFC; }}
      .foot {{ position: absolute; bottom: 10mm; left: 14mm; right: 14mm; display: flex; justify-content: space-between; font-size: 7.2pt; color: #64748B; border-top: 0.3mm solid #E2E8F0; padding-top: 2.5mm; }}
    </style></head><body>
      <div class="sheet">
        <div class="head">
          <h1>VisionCards XR — Printable Card Sheet (FRONTS · Page 1 of 2)</h1>
          <span>PRINT AT 100% SCALE · ISO ID-1 (85.6 × 54 mm)</span>
        </div>
        <div class="grid">{''.join(fronts_grid)}</div>
        <div class="foot">
          <span>Cut along dashed guides. Matte cardstock (250–300 gsm) recommended to minimize glare.</span>
          <span>VC-001 to VC-005 · Provisional tracking zones</span>
        </div>
      </div>
      <div class="sheet">
        <div class="head">
          <h1>VisionCards XR — Printable Card Sheet (BACKS MIRRORED · Page 2 of 2)</h1>
          <span>DUPLEX: FLIP ON LONG EDGE · 100% SCALE</span>
        </div>
        <div class="grid">{''.join(backs_mirrored)}</div>
        <div class="foot">
          <span>Columns are horizontally mirrored so Page 2 aligns with Page 1 when printed duplex (flip on long edge).</span>
          <span>QR codes pending Meta Quest 3 validation</span>
        </div>
      </div>
    </body></html>"""
    render_html_to_pdf(a4_html, a4_pdf)
    print(f"Generated {a4_pdf.name} ({a4_pdf.stat().st_size} bytes)")

    # Composite overview PNG for README & review
    overview_png = PREVIEWS_DIR / "cards-overview.png"
    overview_html = f"""<!doctype html><html><head><meta charset="utf-8">
    <style>
      * {{ margin: 0; padding: 0; box-sizing: border-box; }}
      body {{ width: 1200px; background: #F1F5F9; padding: 30px; font-family: 'Avenir Next', 'Helvetica Neue', sans-serif; color: #0F1F3D; }}
      .top {{ display: flex; justify-content: space-between; align-items: center; margin-bottom: 22px; }}
      .top h1 {{ font-size: 24px; font-weight: 700; letter-spacing: -0.5px; }}
      .top p {{ font-size: 13px; color: #4A5B73; }}
      .card-pair {{ background: #FFFFFF; border: 1px solid #CBD5E1; border-radius: 12px; padding: 14px 16px; margin-bottom: 14px; }}
      .pair-head {{ display: flex; align-items: center; gap: 10px; margin-bottom: 10px; }}
      .badge {{ font-family: 'SF Mono', Menlo, monospace; font-size: 11px; font-weight: 700; background: #0F1F3D; color: #FFFFFF; padding: 3px 8px; border-radius: 5px; }}
      .pair-head strong {{ font-size: 15px; }}
      .cat {{ margin-left: auto; font-size: 12px; color: #4A5B73; }}
      .pair-imgs {{ display: grid; grid-template-columns: 1fr 1fr; gap: 14px; }}
      .pair-imgs img {{ width: 100%; height: auto; display: block; border-radius: 14px; border: 1px solid #E2E8F0; }}
    </style></head><body>
      <div class="top">
        <div>
          <h1>VisionCards XR — Printable Card Deck Overview (VC-001 to VC-005)</h1>
          <p>Double-sided ISO/IEC 7810 ID-1 (85.6 × 54 mm) · Provisional QR & replaceable marker regions pending Quest 3 validation</p>
        </div>
      </div>
      {''.join(overview_items)}
    </body></html>"""
    render_html_to_png(overview_html, overview_png, 1200, 2245, scale=1)
    print(f"Generated {overview_png.name} ({overview_png.stat().st_size} bytes)")

    # Write registries
    card_registry = {
        "schema_version": "1.0.0-draft",
        "project": "VisionCards XR",
        "note": "Mac-side card registry reference. Align with SharedContracts/ once published by HP Victus.",
        "standard": "ISO/IEC 7810 ID-1 (85.6 mm × 54.0 mm)",
        "total_cards": len(registry_cards),
        "cards": registry_cards,
    }
    (EC_DIR / "card-registry.json").write_text(
        json.dumps(card_registry, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    marker_registry = {
        "schema_version": "1.0.0-draft",
        "qr_payload_format": "VCXR|v1|<CARD_ID>|<MODULE_ID>",
        "quest3_validation_status": "not_yet_validated",
        "markers": marker_entries,
    }
    (MARKERS_DIR / "marker-registry.json").write_text(
        json.dumps(marker_registry, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    print("Wrote card-registry.json and marker-registry.json")


if __name__ == "__main__":
    main()
