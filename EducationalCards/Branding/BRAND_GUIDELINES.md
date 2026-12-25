# VisionCards XR — Brand Guidelines & Design System

This guide defines the visual identity for **VisionCards XR** (*AI-Powered Card-Based Immersive Learning Platform for Multi-Domain Education Using Augmented and Virtual Reality*). The aesthetic is intentionally academic, calm, high-contrast, and print-ready — avoiding excessive gradients, neon glows, and cluttered decorative motifs.

## 1. Logo Assets

All files reside in [`EducationalCards/Branding/`](./):

| Asset | SVG | PNG | Usage |
|---|---|---|---|
| Primary Logo | `logo-primary.svg` | `logo-primary.png` | Transparent lockup for documents, slides, and light web headers |
| Light-Background Logo | `logo-light.svg` | `logo-light.png` | Framed lockup for white/ivory backgrounds and print covers |
| Dark-Background Logo | `logo-dark.svg` | `logo-dark.png` | Inverted lockup for dark headers, posters, and presentation slides |
| Application Icon | `app-icon.svg` | `app-icon.png` | Compact rounded-square emblem (`VC·XR`) for favicons, launcher tiles, and docs |
| GitHub Banner | `github-banner.svg` | `github-banner.png` | Repository header showcasing the five finalized educational modules |

### Logo Concept

The emblem depicts an **isometric physical card** rising cleanly into a **dashed spatial registration plane** with a single focal anchor dot. It symbolizes how VisionCards XR bridges tangible printed cards with interactive 3D spatial learning.

### Clear Space & Minimum Size

- Maintain clear space equal to at least the height of the `XR` badge around the lockup.
- Do not stretch, rotate, add drop shadows, or recolor individual parts of the emblem.
- Minimum print width: `22 mm` for the horizontal lockup (`10 mm` for the icon alone).

## 2. Color Palette

### Core Brand Colors

| Role | Name | Hex | RGB | Usage |
|---|---|---|---|---|
| Primary | Oxford Navy | `#0F1F3D` | `15, 31, 61` | Primary text, headers, dark logo surface, structural borders |
| Secondary | Spatial Teal | `#0E7C7B` | `14, 124, 123` | `XR` badge, active states, spatial marker accents |
| Highlight | Archival Amber | `#C46A2B` | `196, 106, 43` | Anchor focal dot, attention callouts, warm contrast |
| Surface | Archival Ivory | `#F7F8FA` | `247, 248, 250` | Page backgrounds, card back panels |
| Border | Mist Rule | `#D5DCE6` | `213, 220, 230` | Dividers, tables, card frames |
| Muted Text | Slate Ink | `#4A5B73` | `74, 91, 115` | Subtitles, metadata, captions |

### Module Accent Colors

Each finalized module uses a distinct, restrained, academic accent color suitable for both print and screen:

| Card ID | Module ID | Title | Subject Category | Accent Hex |
|---|---|---|---|---|
| `VC-001` | `skull` | Human Skull | Anatomy · Osteology | `#4F5D75` |
| `VC-002` | `heart` | Human Heart | Anatomy · Cardiology | `#A63A50` |
| `VC-003` | `earth` | Earth's Internal Structure | Earth Science · Geophysics | `#2B6CB0` |
| `VC-004` | `solar-system` | Solar System | Astronomy · Astrophysics | `#1E3A5F` |
| `VC-005` | `volcano` | Volcano | Geology · Volcanology | `#B45309` |

## 3. Typography

| Purpose | Preferred Stack | Notes |
|---|---|---|
| Display & UI | `'Avenir Next', 'Helvetica Neue', 'Inter', Arial, sans-serif` | Clean geometric humanist readability |
| Identifiers & Code | `'SF Mono', Menlo, Consolas, monospace` | Used for `VC-001`–`VC-005`, `XR` badge, technical labels |
| Telugu Educational Text | `'Kohinoor Telugu', 'Noto Sans Telugu', sans-serif` | Verified native macOS Telugu shaping for bilingual content |

## 4. Physical Card Design System

- **Standard ISO/IEC 7810 ID-1 Card Size**: `85.6 mm × 54.0 mm` (corner radius `3.18 mm`)
- **Safe Margin**: `3.5 mm` minimum from trim edge for text and critical symbols
- **Front Side Layout**:
  1. Left/primary zone (~60%): Subject badge, compact VisionCards XR mark, bold module title, original educational SVG illustration, unique Card ID pill.
  2. Right/reserved zone (~36%): Clearly defined dashed **replaceable marker area** so the HP Victus / Unity team can insert validated optical tracking patterns later without redesigning the card layout.
- **Back Side Layout**:
  1. Header bar with compact title, subject category, and Card ID.
  2. Left content column: concise topic introduction, 3 key learning objectives, and brief usage instructions.
  3. Right QR column: vector QR code encoding the provisional payload (`VCXR|v1|<CARD_ID>|<MODULE_ID>`), clearly noted as pending Quest 3 tracking validation.

> **Important:** Do not modify tracking assumptions inside `SharedContracts/` without coordinating with the HP Victus Unity agent. Marker regions and QR codes are intentionally decoupled from headset validation until tested on Meta Quest 3 hardware.
