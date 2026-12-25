# Anatomical Asset Inventory – AnatoCards AI-XR

**Primary Source:** Z-Anatomy Human Anatomy Atlas (`Z-Anatomy/Models-of-human-anatomy`, GitHub `master` branch)  
**Local Archive:** `BlenderAssets/RawModels/Z-Anatomy.zip` (`82.72 MB`, SHA256: `E029688545627BD0214B269E1063143ABB580AAD72B2C2445D6D8A9A0D9DA736`)  
**Terminology Table:** `BlenderAssets/RawModels/TA2.csv` (`1.44 MB`, SHA256: `0F9092A328B27DCD15D696D9F9A4087DEB229A1AAD21B75876657622DE835974`)  
**Extracted Atlas:** `BlenderAssets/RawModels/Z-Anatomy/Z-Anatomy/Startup.blend` (`292.62 MB`)  
**Full Atlas Totals:** `7,184` objects | `4,569` meshes | `1,944` collections (inspected via Blender `5.3.0`)

---

## 1. Phase 1 Extracted Model — Human Skull (`HumanSkull.fbx`)

All **14 canonical anatomical bone types (22 individual bones)** plus **28 permanent teeth** are present, named, separable, and verified (`0` missing target structures):

| TA2 ID | Anatomical Name | Latin Name | Category | Extracted Mesh Objects | Original Tris | Optimized Tris |
| --- | --- | --- | --- | --- | ---: | ---: |
| `520` | Frontal bone | *Os frontale* | Neurocranium | `Frontal bone` | `7,776` | `5,786` |
| `504` | Parietal bone | *Os parietale* | Neurocranium | `Parietal bone.l`, `Parietal bone.r` | `13,666` | `10,168` |
| `641` | Temporal bone | *Os temporale* | Neurocranium | `Temporal bone.l`, `Temporal bone.r` | `28,188` | `20,214` |
| `552` | Occipital bone | *Os occipitale* | Neurocranium | `Occipital bone` | `7,531` | `5,603` |
| `584` | Sphenoid bone | *Os sphenoideum* | Neurocranium | `Sphenoid bone` | `7,308` | `5,438` |
| `721` | Ethmoid bone | *Os ethmoideum* | Neurocranium | `Ethmoid bone` | `4,215` | `3,135` |
| `748` | Nasal bone | *Os nasale* | Viscerocranium | `Nasal bone.l`, `Nasal bone.r` | `584` | `584` |
| `818` | Zygomatic bone | *Os zygomaticum* | Viscerocranium | `Zygomatic bone.l`, `Zygomatic bone.r` | `2,656` | `1,976` |
| `756` | Maxilla | *Maxilla* | Viscerocranium | `Maxilla.l`, `Maxilla.r` | `9,596` | `7,140` |
| `835` | Mandible | *Mandibula* | Viscerocranium | `Mandible` | `18,838` | `14,018` |
| `744` | Lacrimal bone | *Os lacrimale* | Viscerocranium | `Lacrimal bone.l`, `Lacrimal bone.r` | `1,176` | `1,176` |
| `798` | Palatine bone | *Os palatinum* | Viscerocranium | `Palatine bone.l`, `Palatine bone.r` | `2,920` | `2,172` |
| `751` | Vomer | *Vomer* | Viscerocranium | `Vomer` | `1,022` | `1,022` |
| `3151` | Inferior nasal concha | *Concha inferior nasi* | Viscerocranium | `Inferior nasal concha bone.l`, `.r` | `952` | `952` |
| `901` | Permanent teeth | *Dentes* | Teeth | `28` individual upper/lower teeth (incisors, canines, premolars, 1st/2nd molars) | `36,870` | `33,440` |
| — | **Total** | — | — | **50 meshes** | **`153,300`** | **`112,824`** |

*(Exact per-bone counts stored in `BlenderAssets/Scripts/skull_processing_report.json`; note optimized totals include all 22 skull bones + 28 teeth. Note: third/wisdom molars are omitted from the source extract, and optional `Hyoid bone` and auditory ossicles `Malleus`/`Incus`/`Stapes` exist in Z-Anatomy for future modules.)*

---

## 2. Phase 2 Extracted Models — Human Heart & Human Brain

Processed from the existing local Z-Anatomy `Startup.blend` via [prepare_heart_and_brain.py](file:///D:/AnatoCards-AI-XR/BlenderAssets/Scripts/prepare_heart_and_brain.py) (Blender `5.3.0`). **100% of extracted meshes** are mapped to verified TA2 + OpenStax *Anatomy & Physiology 2e* records (`0` unmapped).

### Human Heart (`HumanHeart.fbx`)
- **Output:** `2.28 MB` (`2,391,676` bytes) | **`18` meshes** | `63,032` → `63,032` tris (no decimation needed) | `5` source materials | Scale factor `1.57741` (raw `0.119 × 0.113 × 0.121 m` → normalized display height `0.19 m`)
- **Included structures (`heart_anatomy_data.json`):** `Right atrium`, `Left atrium`, `Right ventricle`, `Left ventricle`, `Pulmonary trunk`, `Right AV (tricuspid) valve` leaflets *(inferior & septal)*, `Left AV (mitral) valve` *(posterior leaflet)*, `Pulmonary valve` *(3 semilunar cusps)*, `Aortic valve` *(left/right coronary & non-coronary cusps)*, `Left ventricular papillary muscle`, `Right ventricular papillary muscles` *(anterior, inferior, septal)*.
- **Documented limitations:** Great vessels (`Ascending aorta`, `Superior/Inferior vena cava`) and select valve cusps (tricuspid anterior leaflet, mitral anterior leaflet) are **not** present in this static chamber/valve extract and are not fabricated.

### Human Brain (`HumanBrain.fbx`)
- **Output:** `2.73 MB` (`2,860,028` bytes) | **`144` meshes** | `329,991` → `103,029` tris (`decimate_ratio = 0.2879`) | `9` source materials | Scale factor `1.10701` (raw `0.138 × 0.181 × 0.160 m` → normalized display height `0.20 m`)
- **Included structures (`brain_anatomy_data.json`):** `Frontal lobe` (`20` gyri/sulci), `Parietal lobe` (`14`), `Temporal lobe` (`22`), `Occipital lobe` (`16`), `Cerebellum` (`31` lobules/vermis parts), `Brainstem` (`10` parts: midbrain, pons, medulla.l, pyramids, aqueduct, peduncle bases), `Limbic system & Corpus callosum` (`19`), `Thalamus & Basal nuclei` (`8`: thalamus, caudate, putamen, globus pallidus), `Cerebral ventricles` (`4`: lateral, third, fourth).
- **Documented limitations:**
  - `Hypothalamus` excluded because the Z-Anatomy source mesh has a `0.4758 m` dangling-tract outlier artifact.
  - Ultra-dense `White matter of telencephalon.l/r` (`270,576` tris combined) excluded so internal deep nuclei and ventricles stay visible and mobile-friendly.
  - `Medulla oblongata.r` was absent from the filtered Z-Anatomy collection extract.

---

## 3. Future Anatomical Modules Available in `Startup.blend` (Not Yet Extracted)

Confirmed present during headless Blender inspection (`z_anatomy_inventory.json`):

| Module | Collection / Representative Named Meshes Confirmed | Status |
| --- | --- | --- |
| **Skull Extras** | `Hyoid bone` (`1,324` tris), `Malleus.l/r` (`3,982` tris each), `Incus.l/r` (`2,532` tris each), `Stapes.l/r` (`4,342` tris each), ethmoidal air cells | Available (deferred; note inner ear license caveat in `ASSET_LICENSES.md`) |
| **Human Lungs** | `Superior/Middle/Inferior lobe of right lung` (`1,910 / 1,818 / 2,074`), `Superior/Inferior lobe of left lung` (`2,265 / 2,275`), `Trachea` (`4,756`), `Pleura` (`6,876`) | Available for future Phase 3+ |
| **Full Skeleton** | `1: Skeletal system` collection (`1,244` meshes total, `598,979` tris including ligaments/annotations; filter `.j`/`.i` helpers when extracting) | Available for future Phase 3+ / optional mocopi reference |

---

## 4. Terminology & Verification Notes

- Z-Anatomy stores anatomical landmark/annotation helpers with `.j`, `.i`, `.g`, and `.t` suffixes (0 triangles). Always filter them out during extraction.
- Keyword matching for `"ventricle"` returns both cardiac chambers (`Left/Right ventricle`) and brain ventricles (`Lateral/Third/Fourth ventricle`); future extraction scripts must filter by collection hierarchy (`5: Cardiovascular system` vs nervous system) just like `prepare_skull.py` did for the skull.
- All Phase 1 educational metadata uses verified **Terminologia Anatomica 2 (`TA2.csv`)** IDs/Latin names and **OpenStax *Anatomy & Physiology 2e*, Chapter 7 (The Skull)**.
