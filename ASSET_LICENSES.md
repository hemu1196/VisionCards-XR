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
| **Z-Anatomy Human Anatomy Atlas** *(Complete Skull + Full Body)* | GitHub — [Z-Anatomy/Models-of-human-anatomy](https://github.com/Z-Anatomy/Models-of-human-anatomy) (`master` branch) | Gauthier Kervyn (design, 3D, anatomy) & Marcin Zielinski (Python); derived from BodyParts3D (DBCLS) | **CC BY-SA 4.0** *(note: specific included sub-models such as Inner Ear are CC BY-NC-SA 4.0 and Kidney is CC BY-NC 4.0 — fine for non-commercial academic use; Phase 1 extracts ONLY the 22 canonical skull bones + 28 permanent teeth)* | Yes — *"Z-Anatomy - The libre 3D atlas of anatomy - CC-BY-SA 4.0"* and *"BodyParts3D - The Database Center for Life Science - CC-BY-SA 2.1 Japan"*, plus ShareAlike | `Z-Anatomy.zip` — **82.72 MB** (SHA256 verified), extracted `Startup.blend` (`292.62 MB`), plus `TA2.csv` (`1.44 MB`) | `153,300` → `112,824` tris (50 skull/tooth meshes extracted) | Clean reusable ivory bone & enamel URP materials (`Mat_SkullBone`, `Mat_SkullTeeth`) | Yes (`HumanSkull.fbx`, `2.84 MB` imported cleanly in Unity `6000.7.1f1`) | **Yes** — all 22 skull bones + 28 teeth individually named & selectable | `Processed` |
| **BodyParts3D Skull** | Wikimedia Commons — [File:BodyParts3D_Skull.stl](https://commons.wikimedia.org/wiki/File:BodyParts3D_Skull.stl) & DBCLS [LSDB Archive](http://dbarchive.biosciencedbc.jp/en/bodyparts3d/download.html) | Database Center for Life Science (DBCLS), Japan | **CC BY-SA 2.1 JP** (some newer archive packages under CC BY 4.0 — verify per package) | Yes — *"BodyParts3D, © The Database Center for Life Science licensed under CC Attribution-Share Alike 2.1 Japan"* | `.stl` / `.obj` archive (size varies by resolution tier) | High to medium (reduced-polygon archives available) | None (geometry only) | Yes (Blender imports STL/OBJ natively) | Individual bone OBJs exist in full DBCLS archive; Wikimedia single STL is combined | `Candidate` |

---

## Supporting Free Asset Libraries (CC0)

| Library | Official URL | License | Planned Use | Status |
| --- | --- | --- | --- | --- |
| **Poly Haven** | [polyhaven.com](https://polyhaven.com) | CC0 1.0 (Public Domain) | Lightweight HDRI lighting maps (desktop editor preview only), neutral lab surface PBR textures | `Candidate` |
| **Kenney Assets** | [kenney.nl](https://kenney.nl) | CC0 1.0 (Public Domain) | Simple UI icons, prototyping audio clicks/chimes | `Candidate` |
| **Meta / Unity Official Samples** | Unity Package Manager / GitHub `oculus-samples` | Meta/Unity sample license (verify per package) | MRUK QRCodeDetection reference, XR Interaction starter prefabs | `Candidate` |

---

## Active Phase 1 Attribution Notice

**Human Skull 3D Model (`HumanSkull.fbx`):**  
- *"Z-Anatomy - The libre 3D atlas of anatomy - CC-BY-SA 4.0"* (https://github.com/Z-Anatomy/Models-of-human-anatomy) — Gauthier Kervyn & Marcin Zielinski.  
- *"BodyParts3D, © The Database Center for Life Science licensed under CC Attribution-Share Alike 2.1 Japan"* (https://dbarchive.biosciencedbc.jp/en/bodyparts3d/download.html).  
- **Modifications Made:** Extracted the 22 canonical adult human skull bones and 28 permanent teeth via `BlenderAssets/Scripts/prepare_skull.py` (Blender `5.3.0`), centered at origin, recalculated normals, applied mild `COLLAPSE` decimation (`153,300` → `112,824` triangles), assigned simplified ivory/enamel URP materials, and exported as Unity FBX (`2.84 MB`).  
- **Anatomical Reference Data (`skull_anatomy_data.json`):** Verified Terminologia Anatomica 2 IDs/Latin names from `TA2.csv` (Z-Anatomy repository) and OpenStax *Anatomy & Physiology 2e*, Chapter 7 (The Skull), Rice University (CC BY 4.0).  
- **Educational Use Notice:** Strictly for academic AR/VR education (`23CSE375`), not for clinical diagnosis.

### Additional Phase 2 Extracted Models (Same Z-Anatomy / BodyParts3D Source)
- **Human Heart (`HumanHeart.fbx`, `2.28 MB`):** Extracted 18 named cardiac chamber, valve leaflet, pulmonary trunk, and papillary muscle meshes (`63,032` tris, un-decimated). Source: Z-Anatomy (CC BY-SA 4.0) / BodyParts3D (CC BY-SA 2.1 JP). Metadata: TA2 + OpenStax *A&P 2e* Ch. 19.
- **Human Brain (`HumanBrain.fbx`, `2.73 MB`):** Extracted 144 named cortical gyri/sulci, cerebellar lobule, brainstem, limbic/commissure, deep nuclei, and ventricle meshes (`329,991` → `103,029` tris, `ratio = 0.2879`). Excluded `Hypothalamus` source artifact (`0.476 m` tract) and inner white-matter shell (`270,576` tris). Source: Z-Anatomy (CC BY-SA 4.0) / BodyParts3D (CC BY-SA 2.1 JP). Metadata: TA2 + OpenStax *A&P 2e* Ch. 13.

### VisionCards XR Phase 3 — Procedural Earth Model (`VC-003`)
- **Earth's Internal Structure (`EarthStructure.fbx`, `264.1 KB`, `6` layers, `18,880` tris):** Authored procedurally in Blender `5.3.0` Python (`BlenderAssets/Scripts/prepare_earth.py`). **CC0 / Team-Authored**. Educational facts sourced from USGS *Inside the Earth* (Public Domain) and NASA Science.

### VisionCards XR Phase 4 — Procedural Solar System (`VC-004`) & Volcano (`VC-005`)
- **Solar System (`SolarSystem.fbx`, `155.1 KB`, `12` meshes, `7,592` tris):** Authored procedurally in Blender `5.3.0` Python (`BlenderAssets/Scripts/prepare_solar_system.py`). **CC0 / Team-Authored**. Strictly schematic scale. Educational facts sourced from NASA Science Solar System Exploration (Public Domain).
- **Volcano (`Volcano.fbx`, `71.7 KB`, `8` meshes, `2,412` tris):** Half-cutaway stratovolcano authored procedurally in Blender `5.3.0` Python (`BlenderAssets/Scripts/prepare_volcano.py`). **CC0 / Team-Authored**. Educational facts sourced from USGS Volcano Hazards Program (Public Domain) and Smithsonian Global Volcanism Program.

### Unused Alternative Candidates
- **High quality skull.stl** by Dr. Mariano Coretti (`41.06 MB`, CC BY-SA 4.0, Wikimedia Commons) — **not downloaded** (automated CLI request returned `HTTP 429` in Phase 0; preserved as an alternate reference).
