# Asset Licenses & Acquisition Plan

All anatomical and supporting assets used in **AnatoCards AI-XR** must be freely available, legally reusable, and properly attributed. No pirated, restricted, or unverified assets may be added to this repository.

> **Status Key:** `Candidate` = Researched, not yet downloaded | `Downloaded` = Stored locally in `BlenderAssets/RawModels/` | `Processed` = Optimized and exported to `UnityProject/`.

---

## Priority Model List

1. **Human Skull (Phase 1 Prototype Focus)**
2. Individual Skull Bones (included if supported by the chosen skull asset)
3. Human Heart *(Phase 2+)*
4. Human Brain *(Phase 2+)*
5. Human Lungs *(Phase 2+)*
6. Human Skeleton *(Phase 2+ / Optional mocopi reference)*

---

## Researched Candidate Assets (Human Skull – Phase 1)

| Asset Name | Source & URL | Author | License | Attribution Required? | Format & Size | Poly Count | Textures | Blender / Unity Compatible? | Separable Individual Structures? | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **High quality skull.stl** *(Decomposable virtual skull in 54 elements)* | Wikimedia Commons — [File:High_quality_skull.stl](https://commons.wikimedia.org/wiki/File:High_quality_skull.stl) | Dr. Mariano Coretti (University of L'Aquila, Italy) | **CC BY-SA 4.0** (plus Wikimedia 3D patent license grant) | Yes — credit Dr. Mariano Coretti, link CC BY-SA 4.0, note modifications; ShareAlike applies to derivatives | `.stl` — **41.06 MB** (single combined STL; check page for linked/zipped 54-part Blender source) | High (exact triangle count to verify after import into Blender) | None (geometry only; author/team applies procedural or lightweight bone PBR material) | Yes (Blender imports STL natively; export FBX to Unity) | Original thesis created 54 separable elements; verify whether STL contains discrete loose parts (`Separate > By Loose Parts`) or locate original `.blend` release | `Candidate` |
| **Z-Anatomy Human Anatomy Atlas** *(Complete Skull + Full Body)* | GitHub — [Z-Anatomy/Models-of-human-anatomy](https://github.com/Z-Anatomy/Models-of-human-anatomy) (`master` branch) | Gauthier Kervyn (design, 3D, anatomy) & Marcin Zielinski (Python); derived from BodyParts3D (DBCLS) | **CC BY-SA 4.0** *(note: specific included sub-models such as Inner Ear are CC BY-NC-SA 4.0 and Kidney is CC BY-NC 4.0 — fine for non-commercial academic use; verify per extracted organ)* | Yes — *"Z-Anatomy - The libre 3D atlas of anatomy - CC-BY-SA 4.0"* and *"BodyParts3D - The Database Center for Life Science - CC-BY-SA 2.1 Japan"*, plus ShareAlike | `Z-Anatomy.zip` — **82.72 MB** (plus optional `TA2.csv` terminology table, `1.44 MB`) | Very high (full atlas: 7,180+ objects total; extract skull bones only) | Blender materials/shaders (simplify to Quest URP bone material) | Yes (native Blender `.blend`; extract skull collection only before FBX export) | **Yes** — named anatomical bones organized in collections | `Candidate` |
| **BodyParts3D Skull** | Wikimedia Commons — [File:BodyParts3D_Skull.stl](https://commons.wikimedia.org/wiki/File:BodyParts3D_Skull.stl) & DBCLS [LSDB Archive](http://dbarchive.biosciencedbc.jp/en/bodyparts3d/download.html) | Database Center for Life Science (DBCLS), Japan | **CC BY-SA 2.1 JP** (some newer archive packages under CC BY 4.0 — verify per package) | Yes — *"BodyParts3D, © The Database Center for Life Science licensed under CC Attribution-Share Alike 2.1 Japan"* | `.stl` / `.obj` archive (size varies by resolution tier) | High to medium (reduced-polygon archives available) | None (geometry only) | Yes (Blender imports STL/OBJ natively) | Individual bone OBJs exist in full DBCLS archive; Wikimedia single STL is combined | `Candidate` |

---

## Supporting Free Asset Libraries (CC0)

| Library | Official URL | License | Planned Use | Status |
| --- | --- | --- | --- | --- |
| **Poly Haven** | [polyhaven.com](https://polyhaven.com) | CC0 1.0 (Public Domain) | Lightweight HDRI lighting maps (desktop editor preview only), neutral lab surface PBR textures | `Candidate` |
| **Kenney Assets** | [kenney.nl](https://kenney.nl) | CC0 1.0 (Public Domain) | Simple UI icons, prototyping audio clicks/chimes | `Candidate` |
| **Meta / Unity Official Samples** | Unity Package Manager / GitHub `oculus-samples` | Meta/Unity sample license (verify per package) | MRUK QRCodeDetection reference, XR Interaction starter prefabs | `Candidate` |

---

## Recommended Primary Selection for Phase 1

1. **Primary Candidate (Recommended for Multi-Bone Phase 1/2):** **Z-Anatomy `Z-Anatomy.zip`** (`82.72 MB`, CC BY-SA 4.0, GitHub `master` branch) — directly contains pre-named, individually separable skull bones (plus Heart, Brain, Lungs, Skeleton for later phases) and `TA2.csv` (`1.44 MB`) anatomical terminology. Non-commercial sub-model caveat applies to Inner Ear/Kidney only, not skull bones (verify upon extraction).
2. **Compact Single-File Alternative:** **High quality skull.stl** by Dr. Mariano Coretti (`41.06 MB`, CC BY-SA 4.0, Wikimedia Commons — featured/quality media; thesis reports 54 separable elements). Note: automated CLI download returned **HTTP 429 (Too many requests)** from Wikimedia on 2026-12-23, so if selected it should be downloaded manually via a web browser into `BlenderAssets/RawModels/`.
   - *Note:* Waiting for user confirmation before downloading either archive and before creating Unity `Library/` files inside the OneDrive-synced Desktop path.
