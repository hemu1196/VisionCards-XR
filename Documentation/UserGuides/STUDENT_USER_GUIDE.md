# Student User Guide — VisionCards XR

Welcome to **VisionCards XR**! This guide helps you learn effectively using the five physical educational cards and the lightweight interactive browser concept demo.

## 1. The Five Learning Modules

| Card | Topic | Telugu Title | What You Will Learn |
|---|---|---|---|
| `VC-001` | **Human Skull** | మానవ పుర్రె | Cranial vs. facial bones, sutures, orbits, jaws, and brain protection |
| `VC-002` | **Human Heart** | మానవ గుండె | Four chambers, major vessels, valves, and dual blood circulation |
| `VC-003` | **Earth's Internal Structure** | భూమి అంతర్గత నిర్మాణం | Crust, mantle, outer core, inner core, seismic waves, magnetic field |
| `VC-004` | **Solar System** | సౌర కుటుంబం | Sun, 8 planets, asteroid belt, orbits, and planetary scale |
| `VC-005` | **Volcano** | అగ్నిపర్వతం | Magma chamber, conduit, crater, strata, lava, hazards & benefits |

## 2. Opening the Browser Concept Demo

You do not need a VR headset, Unity, or Blender to use the browser preview:

```bash
cd WebDemo
python3 -m http.server 8080
```
Then open `http://localhost:8080` in Chrome, Safari, Edge, or Firefox.

> Remember: this website is a **concept demonstration**, not the final Meta Quest 3 Mixed Reality app.

## 3. Recommended 4-Step Study Loop

1. **Read the Card First:** Flip the physical card (or click **Flip Front / Back** in the web demo) and read the three learning objectives.
2. **Explore Interactively:** Click **Explore Module** to interact with the diagram:
   - *Skull:* Click numbered pins `1–7` to highlight anatomical parts.
   - *Heart:* Switch between **Resting (72 BPM)**, **Brisk Walk (108 BPM)**, and **Running (148 BPM)**.
   - *Earth:* Isolate **Crust**, **Mantle**, **Outer Core**, or **Inner Core**.
   - *Solar System:* Pause orbits or adjust speed (`0.5×`, `1×`, `2.2×`).
   - *Volcano:* Click numbered pins `1–5` to inspect the plume, crater, conduit, side vent, and magma chamber.
3. **Switch Languages & Check Myths:** Toggle **EN / తెలుగు** at the top right for bilingual explanations. Always check the **Myths vs Facts** and **AI KB FAQs** tabs (note: FAQ search uses verified local files, not a live AI chatbot).
4. **Test Yourself:** Scroll to **Interactive Sample Quiz**, pick a module (or **All 5 Modules**), start with 5 or 10 questions, read every explanation, and retry until you score 80%+.
