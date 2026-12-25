# Accessibility Checklist — VisionCards XR (Mac Deliverables)

Use this checklist to review `WebDemo/` and `EducationalCards/` accessibility before faculty reviews and static deployment.

## Visual & Color Accessibility
- [x] Core text contrast uses deep navy `#0F1F3D` / slate `#132238` against white `#FFFFFF` / ivory `#F7F9FC` (exceeds WCAG AA 4.5:1).
- [x] Module categories are distinguished by **text ID + label + color** (`VC-001`–`VC-005`), never color alone.
- [x] Printed cards use matte-friendly, restrained palette without neon glow or low-contrast thin text.
- [ ] Run automated Lighthouse / axe-core contrast & ARIA audit in browser before public static deployment.

## Keyboard & Screen Reader Support
- [x] Card flip tiles support `role="button"`, `tabindex="0"`, `Enter`, and `Space` keyboard activation.
- [x] Module and info panels use semantic `role="tablist"` / `role="tab"` and `aria-live="polite"`.
- [x] All SVG emblems, card previews, and diagrams carry descriptive `alt`, `aria-label`, or `<title>` elements.
- [ ] Verify full keyboard-only traversal of quiz option buttons and FAQ search input with VoiceOver on macOS.

## Language & Readability
- [x] Bilingual English & Telugu (`తెలుగు`) text uses crisp `Kohinoor Telugu` / `Noto Sans Telugu` fallback stack with comfortable line height (`1.7`).
- [x] Simple, student-friendly explanations with dedicated **Glossary** and **Myths vs Facts** tabs.
- [ ] Conduct native Telugu educator proofreading review of all 5 modules & 75 FAQs.

## Print & Motion
- [x] Printable cards respect `≥ 3.5 mm` safe margin inside `85.6 × 54 mm` trim edge.
- [ ] Add `@media (prefers-reduced-motion: reduce)` rule in `WebDemo/styles.css` if user feedback requests disabling heartbeat/ash/spin CSS animations.
