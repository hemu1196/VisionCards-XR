# VisionCards XR Web Experience 2.0 — Run & Deployment Guide

> **Notice:** `WebDemo/` is a **fully offline-capable, zero-CDN browser-based concept demonstration**. It bundles pinned `three@0.160.1` locally under `vendor/three.min.js`, requires **no Unity, no Blender, no backend server, and no API keys**, and clearly distinguishes simulated features from planned Meta Quest 3 functionality.

## 1. Local Launch Instructions

```bash
cd /Users/hemachandra/VisionCards-XR/WebDemo
python3 -m http.server 8080
# Open http://localhost:8080
```

Or via npm convenience script:
```bash
cd /Users/hemachandra/VisionCards-XR/WebDemo
npm run dev
```

## 2. Updated Display Order (Config-Only)

Presentation order is defined in [js/config.js](js/config.js) without altering any Card ID (`VC-001`–`VC-005`), Module ID, QR payload, or JSON data mapping:

1. **Inside Our Earth** — Earth's Internal Structure (`VC-003` · `earth`)
2. **Beyond the Bones** — Human Skull (`VC-001` · `skull`)
3. **Journey Through Space** — Solar System (`VC-004` · `solar-system`)
4. **The Rhythm of Life** — Human Heart (`VC-002` · `heart`)
5. **Beneath the Volcano** — Volcano (`VC-005` · `volcano`)

## 3. Vendored Dependency

- `vendor/three.min.js` — Three.js **`0.160.1`** (MIT license, `vendor/THREE_LICENSE.txt`).
- To reproduce locally: `npm install three@0.160.1` in a temp folder and copy `node_modules/three/build/three.min.js` and `LICENSE` into `WebDemo/vendor/`.
- If WebGL is unavailable, `js/visualizations/earth.js` automatically falls back to an interactive SVG cross-section & exploded diagram.

## 4. Manual Static Hosting (No Auto-Publish)

- **GitHub Pages:** Publish the `WebDemo/` directory contents directly (no build step).
- **Netlify:** Upload `WebDemo/` manually with blank build command and publish directory `.`.
- **Vercel:** `cd WebDemo && npx vercel --prod` (Static preset).

## 5. Run Automated Tests

```bash
cd /Users/hemachandra/VisionCards-XR
python3 -m pytest Tests/Content -v
```
