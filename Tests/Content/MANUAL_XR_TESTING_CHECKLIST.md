# Manual XR Testing Checklist — Meta Quest 3 (HP Victus Only)

> **IMPORTANT STATUS:** **NOT EXECUTED.** All items below are **pending** HP Victus Unity integration and physical **Meta Quest 3** hardware access. Do **not** mark any XR item as passed from the MacBook.

## Test Environment (Fill During Quest 3 Testing)
- Unity Version: `TBD (HP Victus)`
- Meta XR / OpenXR SDK Version: `TBD (HP Victus)`
- Quest 3 OS Build: `TBD`
- Room Lighting Lux / Condition: `TBD`
- Card Print Stock: `250–300 gsm matte cardstock recommended`

## 1. Card Detection & Tracking
- [ ] `VC-001` (Human Skull) detected and mapped to skull 3D asset.
- [ ] `VC-002` (Human Heart) detected and mapped to heart 3D asset.
- [ ] `VC-003` (Earth's Internal Structure) detected and mapped to Earth 3D asset.
- [ ] `VC-004` (Solar System) detected and mapped to Solar System 3D asset.
- [ ] `VC-005` (Volcano) detected and mapped to Volcano 3D asset.
- [ ] Zero cross-confusion between adjacent cards placed side by side on a desk.
- [ ] Tracking re-acquires cleanly within target threshold after temporary hand occlusion.

## 2. 3D Model Alignment & Logical Component Mapping
- [ ] Model spawns upright above the physical card at comfortable tabletop scale.
- [ ] Every logical `component_id` in `LearningContent/*/module.json` maps to a valid mesh/transform in `SharedContracts/`.
- [ ] Grab, rotate, scale, and reset gestures work smoothly via hand tracking and controllers.
- [ ] Component highlight panel displays verified EN/TE descriptions matching `LearningContent/`.

## 3. Comfort, Safety & Performance
- [ ] Passthrough view remains stable with readable physical cards through the headset.
- [ ] No noticeable jitter or drift during normal head movement.
- [ ] Frame rate, memory usage, and battery drain recorded directly from Quest 3 profiler logs.
- [ ] Boundary/guardian safety messages and seated/standing comfort verified.

## 4. Sign-Off
- Tested By: `Pending HP Victus Agent`
- Date: `Pending`
- Result: **PENDING HARDWARE EXECUTION**
