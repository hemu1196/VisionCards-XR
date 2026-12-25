# Card Recognition Testing Scenarios — VisionCards XR

These scenarios define structured tests for the **HP Victus / Unity** team once optical tracking targets (or validated QR payloads) are integrated into the replaceable marker region of cards `VC-001`–`VC-005`.

> **Current Status:** All scenarios are **Not Yet Executed** (MacBook cannot run Quest 3 camera recognition).

| Scenario ID | Condition | Setup | Expected Outcome | Status |
|---|---|---|---|---|
| CR-01 | Ideal tabletop lighting | Card flat on matte desk, 40–60 cm distance, uniform indoor LED light | Correct `card_id` resolved consistently with minimal jitter | Pending (Victus) |
| CR-02 | Oblique viewing angle | Card viewed at 30°, 45°, and 60° tilt | Correct `card_id` retained or graceful tracking-loss indicator | Pending (Victus) |
| CR-03 | Low classroom lighting | Dimmed lights (~100 lux, projector presentation mode) | Measure detection reliability & report threshold | Pending (Victus) |
| CR-04 | Harsh glare / glossy print | Card under direct overhead lamp or glossy sleeve | Confirm matte cardstock advantage over glossy lamination | Pending (Victus) |
| CR-05 | Partial occlusion | Hand covers 20–30% of card margin (outside marker core) | Tracking either holds or re-acquires cleanly when hand moves | Pending (Victus) |
| CR-06 | Multi-card desk layout | Place `VC-001`, `VC-002`, and `VC-003` side by side (10 cm apart) | Each card maps to its exact distinct module; no ID swapping | Pending (Victus) |
| CR-07 | Card rotation (0°/90°/180°/270°) | Rotate physical card in place on desk | Model stays aligned cleanly with expected forward orientation | Pending (Victus) |
| CR-08 | Back-side QR scan | Present card back QR (`VCXR\|v1\|<CARD_ID>\|<MODULE_ID>`) at 25–45 cm | Verify whether Quest 3 camera pipeline decodes provisional QR cleanly | Pending (Victus) |
| CR-09 | Distance sweep | Move card slowly from 25 cm to 100 cm away | Document minimum and maximum reliable recognition distance | Pending (Victus) |
| CR-10 | Print scale check | Verify printed card measures exactly `85.6 × 54.0 mm` | Ensure 100% scale print matches expected physical marker width | Pending (Victus) |
