import json
import os
import shutil

MODELS_DIR = r"D:\AnatoCards-AI-XR\UnityProject\Assets\_AnatoCards\Models"
RES_DATA = r"D:\AnatoCards-AI-XR\UnityProject\Assets\_AnatoCards\Resources\AnatomyData"
LEGACY_DATA = r"D:\AnatoCards-AI-XR\UnityProject\Assets\_AnatoCards\Data"

os.makedirs(RES_DATA, exist_ok=True)
shutil.copy2(r"D:\AnatoCards-AI-XR\BlenderAssets\Exports\HumanHeart.fbx", os.path.join(MODELS_DIR, "HumanHeart.fbx"))
shutil.copy2(r"D:\AnatoCards-AI-XR\BlenderAssets\Exports\HumanBrain.fbx", os.path.join(MODELS_DIR, "HumanBrain.fbx"))

# 1. Skull JSON
with open(os.path.join(LEGACY_DATA, "skull_anatomy_data.json"), encoding="utf-8") as f:
    skull = json.load(f)
for s in skull["structures"]:
    s["colorHex"] = "#F2EEE0" if s["category"] == "Teeth" else "#DDD1B7"
for path in (os.path.join(RES_DATA, "skull_anatomy_data.json"), os.path.join(LEGACY_DATA, "skull_anatomy_data.json")):
    with open(path, "w", encoding="utf-8") as f:
        json.dump(skull, f, indent=2)

# 2. Heart JSON
with open(r"D:\AnatoCards-AI-XR\BlenderAssets\Scripts\heart_processing_report.json", encoding="utf-8") as f:
    hc = json.load(f)["categories"]

heart_db = {
    "modelId": "human_heart",
    "modelName": "Human Heart",
    "version": "1.0.0",
    "license": "CC BY-SA 4.0 (Z-Anatomy, derived from BodyParts3D CC BY-SA 2.1 JP)",
    "primaryReference": "Terminologia Anatomica 2 (TA2) & OpenStax Anatomy and Physiology 2e, Ch. 19: The Cardiovascular System: The Heart",
    "disclaimer": "Educational visualization only. Not intended for clinical diagnosis. Great vessels such as the aorta and venae cavae are not included in this static chamber/valve extract.",
    "structures": [
        {"id": "HRT_RIGHT_ATRIUM", "ta2Id": "4022", "anatomicalName": "Right atrium", "latinName": "Atrium dextrum", "commonName": "Right upper chamber", "category": "Right Heart", "colorHex": "#963E4D", "location": "Superior right side of the heart receiving systemic venous blood.", "function": "Collects deoxygenated blood from the body and delivers it through the tricuspid valve into the right ventricle.", "shortExplanation": "Upper right receiving chamber handling oxygen-poor blood returning from the systemic circulation.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4022", "objectNames": hc["right_atrium"]},
        {"id": "HRT_LEFT_ATRIUM", "ta2Id": "4054", "anatomicalName": "Left atrium", "latinName": "Atrium sinistrum", "commonName": "Left upper chamber", "category": "Left Heart", "colorHex": "#B83036", "location": "Posterior superior left side of the heart.", "function": "Receives oxygenated blood from the pulmonary veins and empties it into the left ventricle via the mitral valve.", "shortExplanation": "Upper left receiving chamber collecting oxygen-rich blood returning from the lungs.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4054", "objectNames": hc["left_atrium"]},
        {"id": "HRT_RIGHT_VENTRICLE", "ta2Id": "4038", "anatomicalName": "Right ventricle", "latinName": "Ventriculus dexter", "commonName": "Right lower pumping chamber", "category": "Right Heart", "colorHex": "#8A3646", "location": "Anterior inferior right portion of the heart.", "function": "Pumps deoxygenated blood through the pulmonary semilunar valve into the pulmonary trunk toward the lungs.", "shortExplanation": "Lower right chamber that ejects blood along the lower-pressure pulmonary circuit to the lungs.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4038", "objectNames": hc["right_ventricle"]},
        {"id": "HRT_LEFT_VENTRICLE", "ta2Id": "4062", "anatomicalName": "Left ventricle", "latinName": "Ventriculus sinister", "commonName": "Left lower pumping chamber", "category": "Left Heart", "colorHex": "#B32B30", "location": "Inferior left side forming the apex of the heart.", "function": "Pumps oxygenated blood through the aortic valve into the systemic aorta; has the thickest myocardium.", "shortExplanation": "The strongest, thickest-walled chamber of the heart driving oxygenated blood throughout the entire body.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4062", "objectNames": hc["left_ventricle"]},
        {"id": "HRT_PULMONARY_TRUNK", "ta2Id": "4075", "anatomicalName": "Pulmonary trunk", "latinName": "Truncus pulmonalis", "commonName": "Main pulmonary artery stem", "category": "Great Vessels", "colorHex": "#5670AD", "location": "Arises superiorly from the right ventricle.", "function": "Carries deoxygenated blood from the right ventricle before bifurcating into left and right pulmonary arteries.", "shortExplanation": "Large outflow vessel conveying oxygen-poor blood away from the right ventricle toward the lungs.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4075", "objectNames": hc["pulmonary_trunk"]},
        {"id": "HRT_TRICUSPID_VALVE", "ta2Id": "4031", "anatomicalName": "Right AV (tricuspid) valve", "latinName": "Valva atrioventricularis dextra", "commonName": "Tricuspid valve (partial extract)", "category": "Valves", "colorHex": "#E2CFBA", "location": "Between the right atrium and right ventricle.", "function": "Prevents backflow of blood into the right atrium during right ventricular contraction.", "shortExplanation": "One-way valve guarding the right AV opening (note: anterior leaflet omitted in source extract).", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4031", "objectNames": hc["tricuspid_valve"]},
        {"id": "HRT_MITRAL_VALVE", "ta2Id": "4059", "anatomicalName": "Left AV (mitral) valve", "latinName": "Valva atrioventricularis sinistra", "commonName": "Mitral valve (partial extract)", "category": "Valves", "colorHex": "#E2CFBA", "location": "Between the left atrium and left ventricle.", "function": "Prevents backflow of oxygenated blood into the left atrium during left ventricular systole.", "shortExplanation": "High-pressure one-way valve separating the left atrium and left ventricle (posterior leaflet present in extract).", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4059", "objectNames": hc["mitral_valve"]},
        {"id": "HRT_PULMONARY_VALVE", "ta2Id": "4049", "anatomicalName": "Pulmonary valve", "latinName": "Valva trunci pulmonalis", "commonName": "Pulmonary semilunar valve", "category": "Valves", "colorHex": "#E5D3BE", "location": "At the exit of the right ventricle into the pulmonary trunk.", "function": "Prevents blood from flowing back into the right ventricle during ventricular relaxation.", "shortExplanation": "Three-cusp semilunar valve regulating blood exit into the pulmonary trunk.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4049", "objectNames": hc["pulmonary_valve"]},
        {"id": "HRT_AORTIC_VALVE", "ta2Id": "4071", "anatomicalName": "Aortic valve", "latinName": "Valva aortae", "commonName": "Aortic semilunar valve", "category": "Valves", "colorHex": "#E5D3BE", "location": "At the outflow tract of the left ventricle.", "function": "Ensures unidirectional flow into the aorta and prevents regurgitation into the left ventricle.", "shortExplanation": "Three-leaflet semilunar valve (left/right coronary and non-coronary cusps) at the left ventricular exit.", "reference": "OpenStax A&P 2e, Sec. 19.1; TA2 ID 4071", "objectNames": hc["aortic_valve"]},
        {"id": "HRT_PAPILLARY_LEFT", "ta2Id": "4068", "anatomicalName": "Left ventricular papillary muscle", "latinName": "Musculus papillaris ventriculi sinistri", "commonName": "Valve anchor muscle (left)", "category": "Cardiac Muscle", "colorHex": "#872A30", "location": "Projecting from the inner wall of the left ventricle.", "function": "Tenses chordae tendineae during contraction to prevent mitral valve leaflets from prolapsing.", "shortExplanation": "Specialized muscular pillar anchoring the left AV valve leaflets during systole.", "reference": "OpenStax A&P 2e, Sec. 19.1", "objectNames": hc["papillary_muscle_left"]},
        {"id": "HRT_PAPILLARY_RIGHT", "ta2Id": "4045", "anatomicalName": "Right ventricular papillary muscles", "latinName": "Musculi papillares ventriculi dextri", "commonName": "Valve anchor muscles (right)", "category": "Cardiac Muscle", "colorHex": "#872A30", "location": "Projecting from the inner walls of the right ventricle.", "function": "Prevents inversion of the tricuspid valve leaflets into the right atrium during contraction.", "shortExplanation": "Anterior, inferior, and septal muscular pillars stabilizing the right AV valve.", "reference": "OpenStax A&P 2e, Sec. 19.1", "objectNames": hc["papillary_muscle_right"]},
    ]
}
with open(os.path.join(RES_DATA, "heart_anatomy_data.json"), "w", encoding="utf-8") as f:
    json.dump(heart_db, f, indent=2)

# 3. Brain JSON (move Base of peduncle into Brainstem accurately)
with open(r"D:\AnatoCards-AI-XR\BlenderAssets\Scripts\brain_processing_report.json", encoding="utf-8") as f:
    bc = json.load(f)["categories"]
cerebellum_objs = [n for n in bc["cerebellum"] if "Base of peduncle" not in n]
brainstem_objs = bc["brainstem"] + [n for n in bc["cerebellum"] if "Base of peduncle" in n]

brain_db = {
    "modelId": "human_brain",
    "modelName": "Human Brain",
    "version": "1.0.0",
    "license": "CC BY-SA 4.0 (Z-Anatomy, derived from BodyParts3D CC BY-SA 2.1 JP)",
    "primaryReference": "Terminologia Anatomica 2 (TA2) & OpenStax Anatomy and Physiology 2e, Ch. 13: Anatomy of the Nervous System",
    "disclaimer": "Educational visualization only. Not intended for clinical diagnosis. Hypothalamus outlier mesh (0.476 m artifact) and heavy inner white-matter shell (270k tris) excluded; Medulla oblongata.r absent in source collection extract.",
    "structures": [
        {"id": "BRN_FRONTAL_LOBE", "ta2Id": "5445", "anatomicalName": "Frontal lobe", "latinName": "Lobus frontalis", "commonName": "Anterior cerebral lobe", "category": "Frontal Lobe", "colorHex": "#DBA39E", "location": "Anterior region of both cerebral hemispheres behind the frontal bone.", "function": "Executive function, decision making, personality, speech production, and voluntary motor control (precentral gyrus).", "shortExplanation": "Largest anterior lobe governing planning, reasoning, language output, and voluntary movement.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 ID 5445", "objectNames": bc["frontal_lobe"]},
        {"id": "BRN_PARIETAL_LOBE", "ta2Id": "5467", "anatomicalName": "Parietal lobe", "latinName": "Lobus parietalis", "commonName": "Superior middle lobe", "category": "Parietal Lobe", "colorHex": "#D1B89E", "location": "Superior middle region of the cerebrum behind the central sulcus.", "function": "Processes somatosensory input (touch, temperature, pain), proprioception, and spatial awareness.", "shortExplanation": "Upper cerebral lobe integrating touch, body position, and spatial navigation cues.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 ID 5467", "objectNames": bc["parietal_lobe"]},
        {"id": "BRN_TEMPORAL_LOBE", "ta2Id": "5488", "anatomicalName": "Temporal lobe", "latinName": "Lobus temporalis", "commonName": "Lateral lower lobe", "category": "Temporal Lobe", "colorHex": "#C2A8AE", "location": "Inferior lateral sides of each cerebral hemisphere.", "function": "Auditory perception, language comprehension, and encoding of long-term memory.", "shortExplanation": "Lower side lobe essential for hearing, speech understanding, and memory processing.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 ID 5488", "objectNames": bc["temporal_lobe"]},
        {"id": "BRN_OCCIPITAL_LOBE", "ta2Id": "5480", "anatomicalName": "Occipital lobe", "latinName": "Lobus occipitalis", "commonName": "Posterior visual lobe", "category": "Occipital Lobe", "colorHex": "#C79EA8", "location": "Most posterior region of each cerebral hemisphere.", "function": "Primary visual processing including depth, color, motion, and object recognition.", "shortExplanation": "Rearmost lobe dedicated to receiving and interpreting visual information from the eyes.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 ID 5480", "objectNames": bc["occipital_lobe"]},
        {"id": "BRN_CEREBELLUM", "ta2Id": "5788", "anatomicalName": "Cerebellum", "latinName": "Cerebellum", "commonName": "Little brain", "category": "Cerebellum", "colorHex": "#B88F85", "location": "Posterior inferior cranial fossa beneath the occipital lobes.", "function": "Coordinates smooth voluntary movement, posture, balance, and motor learning.", "shortExplanation": "Densely folded hindbrain structure that fine-tunes balance, timing, and coordinated motion.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 ID 5788", "objectNames": cerebellum_objs},
        {"id": "BRN_BRAINSTEM", "ta2Id": "5874", "anatomicalName": "Brainstem (Midbrain, Pons, Medulla)", "latinName": "Truncus encephali", "commonName": "Vital relay stalk", "category": "Brainstem", "colorHex": "#DBCCB8", "location": "Inferior central axis connecting cerebrum and cerebellum to the spinal cord.", "function": "Relays sensory/motor tracts and regulates vital autonomic functions including breathing, heart rate, and blood pressure.", "shortExplanation": "Central stalk comprising midbrain, pons, and medulla (Medulla.r absent in extract).", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 IDs 5874, 5921, 5983", "objectNames": brainstem_objs},
        {"id": "BRN_LIMBIC_COMMISSURE", "ta2Id": "5604", "anatomicalName": "Limbic system & Corpus callosum", "latinName": "Corpus callosum / Systema limbicum", "commonName": "Interhemispheric bridge & limbic ring", "category": "Limbic & Commissure", "colorHex": "#E0C2AE", "location": "Deep midline region spanning between left and right hemispheres.", "function": "Corpus callosum connects both hemispheres; hippocampus and cingulate structures support memory, emotion, and navigation.", "shortExplanation": "Internal structures including the corpus callosum, hippocampus, cingulate cortex, and insula.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 IDs 5604, 5518", "objectNames": bc["limbic_commissure"]},
        {"id": "BRN_DEEP_NUCLEI", "ta2Id": "5678", "anatomicalName": "Thalamus & Basal nuclei", "latinName": "Thalamus / Nuclei basales", "commonName": "Relay hub & motor nuclei", "category": "Deep Nuclei", "colorHex": "#AE94B8", "location": "Paired deep gray-matter structures within the central cerebrum.", "function": "Thalamus relays most sensory signals to cortex; caudate, putamen, and globus pallidus modulate motor planning.", "shortExplanation": "Deep central nuclei comprising thalamus, caudate nucleus, putamen, and globus pallidus.", "reference": "OpenStax A&P 2e, Sec. 13.2; TA2 IDs 5678, 5561, 5566, 5569", "objectNames": bc["deep_nuclei"]},
        {"id": "BRN_VENTRICLES", "ta2Id": "5639", "anatomicalName": "Cerebral ventricles", "latinName": "Ventriculi encephali", "commonName": "CSF cavities", "category": "Ventricles", "colorHex": "#7AC2E0", "location": "Interconnected fluid-filled cavities inside the brain and brainstem.", "function": "Produce and circulate cerebrospinal fluid (CSF) to cushion, buoy, and nourish brain tissue.", "shortExplanation": "Lateral, third, and fourth ventricles containing protective cerebrospinal fluid.", "reference": "OpenStax A&P 2e, Sec. 13.3; TA2 IDs 5639, 5769, 5966", "objectNames": bc["ventricles"]},
    ]
}
with open(os.path.join(RES_DATA, "brain_anatomy_data.json"), "w", encoding="utf-8") as f:
    json.dump(brain_db, f, indent=2)

# 4. Catalog, Cards, Lessons, Quiz
catalog = {
    "version": "1.0.0",
    "models": [
        {"modelId": "human_skull", "displayName": "Human Skull", "category": "Skeletal System", "introduction": "Interactive adult human cranium and facial skeleton comprising 22 canonical skull bones and 28 permanent teeth.", "resourcePrefabPath": "AnatomyModels/HumanSkull", "dataResourcePath": "AnatomyData/skull_anatomy_data", "previewResourcePath": "Previews/preview_skull", "cardId": "ANATO-SKULL-001", "defaultLessonId": "skull_intro", "expectedMeshCount": 50, "license": "CC BY-SA 4.0 (Z-Anatomy / BodyParts3D)", "structureHighlights": ["22 canonical skull bones", "28 permanent teeth", "Internal sphenoid & ethmoid"]},
        {"modelId": "human_heart", "displayName": "Human Heart", "category": "Cardiovascular System", "introduction": "Four-chambered cardiac anatomy extract including atria, ventricles, pulmonary trunk, valve leaflets, and papillary muscles.", "resourcePrefabPath": "AnatomyModels/HumanHeart", "dataResourcePath": "AnatomyData/heart_anatomy_data", "previewResourcePath": "Previews/preview_heart", "cardId": "ANATO-HEART-001", "defaultLessonId": "heart_chambers", "expectedMeshCount": 18, "license": "CC BY-SA 4.0 (Z-Anatomy / BodyParts3D)", "structureHighlights": ["4 cardiac chambers", "4 heart valves", "Papillary muscles"]},
        {"modelId": "human_brain", "displayName": "Human Brain", "category": "Nervous System", "introduction": "Detailed cortical gyri, lobes, cerebellum, brainstem, corpus callosum, deep nuclei, and CSF ventricles.", "resourcePrefabPath": "AnatomyModels/HumanBrain", "dataResourcePath": "AnatomyData/brain_anatomy_data", "previewResourcePath": "Previews/preview_brain", "cardId": "ANATO-BRAIN-001", "defaultLessonId": "brain_regions", "expectedMeshCount": 144, "license": "CC BY-SA 4.0 (Z-Anatomy / BodyParts3D)", "structureHighlights": ["4 cerebral lobes", "Cerebellum & Brainstem", "Ventricles & Deep nuclei"]}
    ]
}
with open(os.path.join(RES_DATA, "anatomy_models.json"), "w", encoding="utf-8") as f:
    json.dump(catalog, f, indent=2)

cards = {
    "version": "1.0.0",
    "disclaimer": "Physical card registry prepared in Phase 2. QR tracking and spatial anchoring are NOT yet implemented or tested on Meta Quest 3 (planned for Phase 3/4).",
    "cards": [
        {"cardId": "ANATO-SKULL-001", "modelId": "human_skull", "displayName": "Human Skull Card", "learningObjective": "Identify the 14 cranial and facial bone types and explain the protective role of the neurocranium.", "associatedLessonId": "skull_intro", "modelPrefabPath": "AnatomyModels/HumanSkull", "qrPayload": "ANATOCARDS:v1:ANATO-SKULL-001:human_skull", "trackingStatus": "Planned (Phase 4 — Quest 3 MRUK)"},
        {"cardId": "ANATO-HEART-001", "modelId": "human_heart", "displayName": "Human Heart Card", "learningObjective": "Trace blood flow through the four chambers, valves, and pulmonary trunk.", "associatedLessonId": "heart_chambers", "modelPrefabPath": "AnatomyModels/HumanHeart", "qrPayload": "ANATOCARDS:v1:ANATO-HEART-001:human_heart", "trackingStatus": "Planned (Phase 4 — Quest 3 MRUK)"},
        {"cardId": "ANATO-BRAIN-001", "modelId": "human_brain", "displayName": "Human Brain Card", "learningObjective": "Locate the four cerebral lobes, cerebellum, brainstem, and CSF-filled ventricles.", "associatedLessonId": "brain_regions", "modelPrefabPath": "AnatomyModels/HumanBrain", "qrPayload": "ANATOCARDS:v1:ANATO-BRAIN-001:human_brain", "trackingStatus": "Planned (Phase 4 — Quest 3 MRUK)"}
    ]
}
with open(os.path.join(RES_DATA, "anatomy_cards.json"), "w", encoding="utf-8") as f:
    json.dump(cards, f, indent=2)

lessons = {
    "version": "1.0.0",
    "lessons": [
        {"lessonId": "skull_intro", "modelId": "human_skull", "title": "Introduction to the Human Skull", "description": "Overview of cranial vault protection, central keystone bones, and facial framework.", "steps": [
            {"title": "Neurocranium Vault", "highlightStructureIds": ["SKL_FRONTAL", "SKL_PARIETAL", "SKL_OCCIPITAL"], "narration": "The frontal, paired parietal, and occipital bones form the protective upper and rear dome around the brain.", "explodeFactor": 0.0, "enableTransparency": False, "enableLabels": True, "visualizationMode": "ColorCoded"},
            {"title": "Keystone Sphenoid", "highlightStructureIds": ["SKL_SPHENOID"], "narration": "The butterfly-shaped sphenoid bone sits at the skull base and articulates with nearly every other cranial bone.", "explodeFactor": 0.55, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "Movable Mandible", "highlightStructureIds": ["SKL_MANDIBLE"], "narration": "The mandible is the largest, strongest, and only freely movable bone of the adult skull.", "explodeFactor": 0.15, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"}
        ]},
        {"lessonId": "cranial_bones", "modelId": "human_skull", "title": "Cranial Bones (Neurocranium)", "description": "Explore the bones that enclose and protect the brain.", "steps": [
            {"title": "Frontal Bone", "highlightStructureIds": ["SKL_FRONTAL"], "narration": "Forms the forehead, roof of both orbits, and frontal sinuses.", "explodeFactor": 0.1, "enableTransparency": False, "enableLabels": False, "visualizationMode": "ColorCoded"},
            {"title": "Temporal Bones", "highlightStructureIds": ["SKL_TEMPORAL"], "narration": "Paired bones housing the ear structures and jaw joint socket (TMJ).", "explodeFactor": 0.25, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "Ethmoid & Sphenoid", "highlightStructureIds": ["SKL_ETHMOID", "SKL_SPHENOID"], "narration": "Deep internal bones supporting the orbits, nasal septum, pituitary gland, and olfactory nerves.", "explodeFactor": 0.75, "enableTransparency": False, "enableLabels": False, "visualizationMode": "ColorCoded"}
        ]},
        {"lessonId": "facial_bones", "modelId": "human_skull", "title": "Facial Bones (Viscerocranium)", "description": "Survey the cheek, nasal, orbital, palatal, and upper jaw bones.", "steps": [
            {"title": "Zygomatic & Nasal", "highlightStructureIds": ["SKL_ZYGOMATIC", "SKL_NASAL"], "narration": "Paired cheekbones and nasal bridge bones define facial contours and frame the eyes and nose.", "explodeFactor": 0.15, "enableTransparency": False, "enableLabels": False, "visualizationMode": "ColorCoded"},
            {"title": "Maxilla & Palatine", "highlightStructureIds": ["SKL_MAXILLA", "SKL_PALATINE"], "narration": "The maxillae hold all upper teeth and join the posterior palatine bones to form the hard palate.", "explodeFactor": 0.45, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "Internal Nasal Skeleton", "highlightStructureIds": ["SKL_VOMER", "SKL_INF_CONCHA", "SKL_LACRIMAL"], "narration": "Thin midline vomer, scroll-like inferior nasal conchae, and delicate lacrimal bones shape the nasal and tear pathways.", "explodeFactor": 0.80, "enableTransparency": False, "enableLabels": False, "visualizationMode": "ColorCoded"}
        ]},
        {"lessonId": "mandible_jaw", "modelId": "human_skull", "title": "Mandible & Jaw Articulation", "description": "Understand how the mandible connects with the temporal bone.", "steps": [
            {"title": "Lower Jawbone", "highlightStructureIds": ["SKL_MANDIBLE"], "narration": "The mandible supports the lower dental arch and serves as attachment for powerful chewing muscles.", "explodeFactor": 0.0, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "TMJ Partners", "highlightStructureIds": ["SKL_MANDIBLE", "SKL_TEMPORAL"], "narration": "Each mandibular condyle articulates with the temporal bone to form the temporomandibular joint (TMJ).", "explodeFactor": 0.25, "enableTransparency": False, "enableLabels": True, "visualizationMode": "ColorCoded"}
        ]},
        {"lessonId": "dental_anatomy", "modelId": "human_skull", "title": "Dental Anatomy", "description": "Inspect the 28 permanent teeth anchored in the maxilla and mandible.", "steps": [
            {"title": "Upper & Lower Arches", "highlightStructureIds": ["SKL_TEETH"], "narration": "Incisors cut food, canines tear, and premolars/molars grind. This model includes 28 permanent teeth (wisdom molars omitted).", "explodeFactor": 0.2, "enableTransparency": True, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "Alveolar Bone Support", "highlightStructureIds": ["SKL_MAXILLA", "SKL_MANDIBLE"], "narration": "All teeth sit firmly within alveolar sockets of the paired maxillae and single mandible.", "explodeFactor": 0.4, "enableTransparency": False, "enableLabels": False, "visualizationMode": "ColorCoded"}
        ]},
        {"lessonId": "heart_chambers", "modelId": "human_heart", "title": "Cardiac Chambers & Valves", "description": "Trace blood flow across the four heart chambers and valve leaflets.", "steps": [
            {"title": "Right Side (Pulmonary Circuit)", "highlightStructureIds": ["HRT_RIGHT_ATRIUM", "HRT_RIGHT_VENTRICLE", "HRT_PULMONARY_TRUNK"], "narration": "Oxygen-poor blood enters the right atrium, moves into the right ventricle, and exits via the pulmonary trunk to the lungs.", "explodeFactor": 0.0, "enableTransparency": False, "enableLabels": True, "visualizationMode": "ColorCoded"},
            {"title": "Left Side (Systemic Circuit)", "highlightStructureIds": ["HRT_LEFT_ATRIUM", "HRT_LEFT_VENTRICLE"], "narration": "Oxygen-rich blood returns to the left atrium and enters the thick-walled left ventricle for pumping throughout the body.", "explodeFactor": 0.15, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "Valves & Papillary Muscles", "highlightStructureIds": ["HRT_TRICUSPID_VALVE", "HRT_MITRAL_VALVE", "HRT_AORTIC_VALVE", "HRT_PULMONARY_VALVE"], "narration": "One-way AV and semilunar valves enforce forward blood flow while papillary muscles prevent leaflet prolapse.", "explodeFactor": 0.65, "enableTransparency": True, "enableLabels": False, "visualizationMode": "ColorCoded"}
        ]},
        {"lessonId": "brain_regions", "modelId": "human_brain", "title": "Major Regions of the Human Brain", "description": "Explore the cerebral lobes, cerebellum, brainstem, and CSF ventricles.", "steps": [
            {"title": "Four Cerebral Lobes", "highlightStructureIds": ["BRN_FRONTAL_LOBE", "BRN_PARIETAL_LOBE", "BRN_TEMPORAL_LOBE", "BRN_OCCIPITAL_LOBE"], "narration": "Color-coded lobes highlight executive/motor (frontal), sensory (parietal), hearing/memory (temporal), and vision (occipital).", "explodeFactor": 0.0, "enableTransparency": False, "enableLabels": True, "visualizationMode": "ColorCoded"},
            {"title": "Cerebellum & Brainstem", "highlightStructureIds": ["BRN_CEREBELLUM", "BRN_BRAINSTEM"], "narration": "The cerebellum refines balance and coordination; the brainstem regulates vital breathing and cardiac reflexes.", "explodeFactor": 0.35, "enableTransparency": False, "enableLabels": False, "visualizationMode": "Natural"},
            {"title": "Deep Nuclei & CSF Ventricles", "highlightStructureIds": ["BRN_DEEP_NUCLEI", "BRN_VENTRICLES"], "narration": "Deep inside lie the thalamus/basal nuclei and the fluid-filled ventricles circulating protective cerebrospinal fluid.", "explodeFactor": 0.80, "enableTransparency": True, "enableLabels": False, "visualizationMode": "ColorCoded"}
        ]}
    ]
}
with open(os.path.join(RES_DATA, "guided_lessons.json"), "w", encoding="utf-8") as f:
    json.dump(lessons, f, indent=2)

quiz = {
    "version": "1.0.0",
    "disclaimer": "Offline rule-based educational assessment (not AI-generated). Verified against TA2 & OpenStax A&P 2e.",
    "questions": [
        {"id": "Q1", "modelId": "human_skull", "type": "MultipleChoice", "targetStructureId": "SKL_MANDIBLE", "prompt": "Which is the only freely movable bone of the adult human skull?", "options": ["Maxilla", "Mandible", "Zygomatic bone", "Sphenoid bone"], "correctOptionIndex": 1, "explanation": "The mandible articulates at the temporomandibular joint (TMJ) for chewing and speech."},
        {"id": "Q2", "modelId": "human_skull", "type": "Click3D", "targetStructureId": "SKL_FRONTAL", "prompt": "Click directly on the Frontal bone (forehead bone) on the 3D skull.", "options": [], "correctOptionIndex": 0, "explanation": "The unpaired frontal bone forms the forehead and the superior orbital rims."},
        {"id": "Q3", "modelId": "human_skull", "type": "IdentifyHighlighted", "targetStructureId": "SKL_OCCIPITAL", "prompt": "Identify the cyan-highlighted cranial bone at the back/base of the skull.", "options": ["Parietal bone", "Temporal bone", "Occipital bone", "Ethmoid bone"], "correctOptionIndex": 2, "explanation": "The occipital bone forms the posterior base of the cranium and surrounds the foramen magnum."},
        {"id": "Q4", "modelId": "human_skull", "type": "MultipleChoice", "targetStructureId": "SKL_SPHENOID", "prompt": "Which butterfly-shaped bone acts as the keystone uniting the cranium and cradles the pituitary gland?", "options": ["Sphenoid bone", "Vomer", "Lacrimal bone", "Palatine bone"], "correctOptionIndex": 0, "explanation": "The sphenoid bone sits centrally at the skull base and houses the sella turcica."},
        {"id": "Q5", "modelId": "human_skull", "type": "Click3D", "targetStructureId": "SKL_ZYGOMATIC", "prompt": "Click either Zygomatic bone (cheekbone) on the 3D skull.", "options": [], "correctOptionIndex": 0, "explanation": "Paired zygomatic bones form the lateral prominence of the cheeks and lower-outer orbital rims."},
        {"id": "Q6", "modelId": "human_heart", "type": "MultipleChoice", "targetStructureId": "HRT_LEFT_VENTRICLE", "prompt": "Which chamber has the thickest muscular wall to pump blood throughout the systemic body?", "options": ["Right atrium", "Left atrium", "Right ventricle", "Left ventricle"], "correctOptionIndex": 3, "explanation": "The left ventricle drives oxygenated blood through the entire systemic circulation."},
        {"id": "Q7", "modelId": "human_heart", "type": "IdentifyHighlighted", "targetStructureId": "HRT_RIGHT_ATRIUM", "prompt": "Identify the cyan-highlighted receiving chamber of the heart.", "options": ["Right atrium", "Left ventricle", "Pulmonary trunk", "Aortic valve"], "correctOptionIndex": 0, "explanation": "The right atrium collects deoxygenated blood returning from the body."},
        {"id": "Q8", "modelId": "human_brain", "type": "MultipleChoice", "targetStructureId": "BRN_OCCIPITAL_LOBE", "prompt": "Which cerebral lobe is primarily responsible for visual processing?", "options": ["Frontal lobe", "Parietal lobe", "Temporal lobe", "Occipital lobe"], "correctOptionIndex": 3, "explanation": "The occipital lobe sits posteriorly and houses the primary visual cortex."},
        {"id": "Q9", "modelId": "human_brain", "type": "IdentifyHighlighted", "targetStructureId": "BRN_CEREBELLUM", "prompt": "Identify the cyan-highlighted region essential for balance and coordinated movement.", "options": ["Brainstem", "Cerebellum", "Frontal lobe", "Ventricles"], "correctOptionIndex": 1, "explanation": "The cerebellum fine-tunes posture, balance, timing, and smooth voluntary movement."}
    ]
}
with open(os.path.join(RES_DATA, "anatomy_quiz.json"), "w", encoding="utf-8") as f:
    json.dump(quiz, f, indent=2)

# Verify 100% coverage!
def verify(db, report_path, label):
    with open(report_path, encoding="utf-8") as f:
        rep = json.load(f)
    mesh_set = {b["name"] for b in rep["bones"]} if "bones" in rep else {n for lst in rep["categories"].values() for n in lst}
    mapped = {n for s in db["structures"] for n in s["objectNames"]}
    missing = mesh_set - mapped
    extra = mapped - mesh_set
    print(f"[VERIFY {label}] meshes={len(mesh_set)}, mapped={len(mapped)}, unmapped={len(missing)}, extra={len(extra)}")
    if missing: print("  UNMAPPED:", sorted(missing)[:10])
    if extra: print("  EXTRA:", sorted(extra)[:10])

verify(skull, r"D:\AnatoCards-AI-XR\BlenderAssets\Scripts\skull_processing_report.json", "SKULL")
verify(heart_db, r"D:\AnatoCards-AI-XR\BlenderAssets\Scripts\heart_processing_report.json", "HEART")
verify(brain_db, r"D:\AnatoCards-AI-XR\BlenderAssets\Scripts\brain_processing_report.json", "BRAIN")
print("ALL Phase 2 JSON databases generated successfully!")
