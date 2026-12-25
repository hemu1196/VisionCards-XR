# VisionCards XR Web Demo — Run & Static Deployment Guide

> **Notice:** `WebDemo/` is a lightweight **browser-based concept demonstration** built with static HTML, CSS, JavaScript, SVG, and Canvas 2D. It requires **no Unity, no Blender, no backend server, and no API keys**. Do **not** publish automatically without review.

## 1. Run Locally

### Option A — Python Built-in Server (Recommended)
```bash
cd WebDemo
python3 -m http.server 8080
# Open http://localhost:8080
```

### Option B — npm convenience script
```bash
cd WebDemo
npm run dev
# Open http://localhost:8080
```

### Option C — Sync Latest Content First
Whenever `LearningContent/`, `AIKnowledgeBase/`, or `EducationalCards/` changes:
```bash
python3 EducationalCards/scripts/sync_webdemo_data.py
```

## 2. Static Hosting Options (Manual Publishing Only)

### GitHub Pages
1. Open repository **Settings → Pages** on `https://github.com/hemu1196/VisionCards-XR`.
2. Either deploy from a dedicated `gh-pages` branch containing only the contents of `WebDemo/`, or add a manual workflow copying `WebDemo/` as the artifact root.
3. No build step is required.

### Netlify (Drag & Drop or CLI)
1. Sign in to Netlify and choose **Add new site → Deploy manually**.
2. Upload the `WebDemo/` folder (no build command; publish directory is `.`).
3. Verify the disclaimer banner and card flips render cleanly before sharing the preview URL.

### Vercel (Manual CLI)
```bash
cd WebDemo
npx vercel --prod
```
Select **Other (Static)** as framework preset, leave build command blank, and set output directory to `.`.

## 3. Pre-Deployment Checklist

- [ ] Honest disclaimer banner visible: *Browser-based concept demo, not Meta Quest 3 app*
- [ ] All 5 cards (`VC-001`–`VC-005`) flip front ↔ back cleanly
- [ ] Animated diagrams work on desktop and mobile widths
- [ ] English / Telugu toggle updates Explorer text & FAQs
- [ ] Quiz scores accurately across all 5 modules (100 questions total)
- [ ] No API keys, credentials, or external CDN blockers present
