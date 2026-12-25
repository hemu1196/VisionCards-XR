# Physical Card Recognition & Tracking Plan — VisionCards XR

**Status:** Architecture & shared QR payload standard published (`VCXR|v1|<CARD_ID>|<MODULE_ID>`). **Quest 3 optical recognition is NOT yet implemented or tested on headset.**

---

## 1. Evaluated Approaches for Meta Quest 3

| Approach | Hardware/OS Requirement | Pros | Cons / Limitations | Recommendation |
| --- | --- | --- | --- | --- |
| **Meta MRUK Native QR Tracking (`MRUKTrackable`)** | Meta Quest 3 / 3S, Horizon OS **v78+**, MRUK **v78+** | Official first-party API; decodes payload + provides **6DoF pose**; uses **Spatial Data permission** (no raw camera upload/privacy risk); low CPU overhead | Designed for **static or slowly moving** cards; sensitive to glare, dim light, small codes | **Primary Choice (Phase 4/5)** |
| **Passthrough Camera API + OpenCV/ZXing** | Quest 3 Horizon OS v74+, Camera permission | Custom ArUco/AprilTag/QR tuning possible | Higher latency/CPU cost; stricter privacy permissions; manual intrinsics/pose calibration | Fallback only if MRUK cannot resolve 27 mm card zones |
| **OpenXR Image Tracking** | Vendor-specific extensions | Cross-platform in theory | **Not guaranteed natively in baseline OpenXR on Quest 3** | Not relied upon |
| **User-Confirmed Manual Placement** | Any Quest 3 OS / Desktop | 100% reliable fallback regardless of lighting | Requires 1 pinch/click to place | **Always-on fallback** |

---

## 2. Tracking & Fallback State Machine

1. **Idle / Scanning:** Listen to `MRUK.Instance.TrackableAdded` for `OVRAnchor.TrackableType.QRCode`.
2. **Validate Payload:** Parse `VCXR|v1|<CARD_ID>|<MODULE_ID>` against `SharedContracts/card-registry.json`. Reject malformed/unknown payloads cleanly.
3. **Prevent Duplicate Spawning:** Ignore repeated detections of the already-active `card_id`; switch cleanly when a **different** valid card is presented.
4. **Pose Smoothing & Tracking Loss:** Apply exponential smoothing to position/rotation. On temporary loss (`TrackableRemoved`), retain the last stable pose for a grace period (no flickering) and show tracking status + option to reacquire or lock via Spatial Anchor.
5. **Privacy Guarantee:** All frame decoding occurs **locally on-device**; passthrough camera images are **never** uploaded to external AI APIs.

---

## 3. Card Sizing Note (Physical Validation Required)

MacBook's ID-1 cards (`85.6 × 54.0 mm`) reserve a **`27 × 27 mm`** QR zone. During Phase 5 physical Quest 3 testing, verify minimum comfortable detection distance and lighting; if `27 mm` is too small for reliable detection at arm's length, test the **A4 sheet printable variant** or enlarged companion marker card.
