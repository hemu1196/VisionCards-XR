# Use Cases, Personas & User Journeys — VisionCards XR

## 1. User Personas

| Persona | Profile | Core Goal | Primary Pain Point |
|---|---|---|---|
| **Ananya (Student, Grade 9–12 / UG Intro)** | Visual learner fluent in Telugu and English; studies on phone/laptop at home and in school labs. | Understand complex 3D science concepts quickly and prepare for exams. | Flat textbook diagrams and English-only apps slow comprehension. |
| **Prof. Rao (Faculty / Educator)** | Science lecturer guiding 30–60 students in a classroom or lab session. | Demonstrate anatomy/earth science clearly and run quick comprehension checks. | Pure VR demos isolate students; lack of printable handouts and verified quiz banks. |
| **HP Victus XR Developer** | Builds Unity/Blender scenes and runs Meta Quest 3 tracking tests. | Consume stable card IDs, logical component IDs, and validated educational JSONs without rework. | Changing card IDs or missing component mappings break Unity prefabs. |

## 2. Core Use Cases

```mermaid
flowchart LR
    S(("Student")) --> UC1["UC-1: Study Physical Card\n(Front + Back + Objectives)"]
    S --> UC2["UC-2: Explore Browser Concept Demo\n(Flip, Animate, EN/TE Toggle)"]
    S --> UC3["UC-3: Take 100-Q Practice Quiz\n(Instant Explanations)"]
    S --> UC4["UC-4: Search Verified AI KB FAQs\n(Local Now / RAG Planned)"]
    S -. "Planned on Quest 3" .-> UC5["UC-5: Scan Card in Mixed Reality\n& Inspect 3D Model"]
    F(("Faculty")) --> UC6["UC-6: Print A4 Card Deck &\nReview Project Demo"]
    V(("Victus Dev")) --> UC7["UC-7: Map Logical Component IDs\nto Blender/Unity Meshes"]
```

### UC-1: Study a Printed Educational Card *(Implemented)*
1. Student picks up a printed card (e.g., `VC-002 | Human Heart`).
2. Reads the title, category, and illustration on the front.
3. Flips the card to review the introduction, three learning objectives, and usage steps.

### UC-2: Explore the Browser Concept Demo *(Implemented)*
1. Student opens `WebDemo/` locally or on static hosting.
2. Flips the card preview in 3D CSS, clicks **Explore Module**, and switches between **EN** and **తెలుగు**.
3. Interacts with the animated visual (e.g., toggling Earth's layers, adjusting heart BPM, clicking skull pins, pausing planet orbits).

### UC-3: Complete a Practice Quiz *(Implemented)*
1. Student selects a single module or **All 5 Modules (Mixed)** and picks 5, 10, or 20 questions.
2. Answers each item and immediately reads the verified explanation and source reference.
3. Reviews final score and retries with shuffled items.

### UC-5: Scan Card in Meta Quest 3 *(Planned — HP Victus)*
1. Student puts on Meta Quest 3 and places card flat on a matte, well-lit desk.
2. Headset recognizes the finalized visual marker/QR zone and resolves the Card ID.
3. Unity spawns the mapped 3D model, enabling grab/rotate/scale and component highlights.

## 3. Student Journey Summary

`Print / Receive Card` → `Read Back Objectives` → `Explore Browser Demo (or Quest 3 XR when ready)` → `Check Misconceptions & FAQs` → `Complete Verified Quiz` → `Track Understanding`.
