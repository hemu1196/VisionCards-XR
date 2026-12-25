#!/usr/bin/env python3
"""Build RAG-ready AIKnowledgeBase/ from verified LearningContent/ modules.

Produces for each module (skull, heart, earth, solar-system, volcano):
- knowledge.md   (clean chunkable Markdown with YAML-like metadata headers)
- knowledge.json (structured documents with doc_id, module_id, component_id, source metadata)
- faqs.json      (15 verified bilingual EN/TE student Q&As per module = 75 total)

Also writes AIKnowledgeBase/index.json. Zero API keys, zero LLM calls.
"""

from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
LC_DIR = ROOT / "LearningContent"
KB_DIR = ROOT / "AIKnowledgeBase"

MODULES = ["skull", "heart", "earth", "solar-system", "volcano"]

# Curated student-focused FAQs (15 verified Q&As per module) grounded in LearningContent references.
EXTRA_FAQS: dict[str, list[dict]] = {
    "skull": [
        ("How many bones are in the adult human skull?", "పెద్దవారి పుర్రెలో ఎన్ని ఎముకలు ఉంటాయి?", "There are 22 bones: 8 cranial bones protecting the brain and 14 facial bones shaping the face (excluding the 6 tiny middle-ear ossicles).", "మెదడును రక్షించే 8 కపాల ఎముకలు మరియు ముఖాన్ని ఏర్పరిచే 14 ముఖ ఎముకలతో కలిపి మొత్తం 22 ఎముకలు ఉంటాయి.", "skull.cranium"),
        ("Which bone in the skull can move?", "పుర్రెలో ఏ ఎముక కదలగలదు?", "Only the mandible (lower jaw) moves freely, hinged at the temporomandibular joints (TMJ) for chewing and speaking.", "కేవలం దిగువ దవడ (మ్యాండిబుల్) మాత్రమే TMJ కీళ్ల వద్ద స్వేచ్ఛగా కదలగలదు.", "skull.mandible"),
        ("What are skull sutures?", "పుర్రె సూచర్లు అంటే ఏమిటి?", "Sutures are immovable, zigzag fibrous joints that interlock neighboring cranial and facial bones tightly together.", "సూచర్లు అనేవి పక్కపక్క పుర్రె ఎముకలను గట్టిగా కలిపి ఉంచే కదలని అస్థిబంధాలు.", "skull.coronal-suture"),
        ("Why do newborn babies have soft spots on their heads?", "నవజాత శిశువుల తలపై మెత్తని భాగాలు ఎందుకు ఉంటాయి?", "Those soft spots (fontanelles) allow gentle flexibility during birth and give the infant brain space to grow rapidly.", "ఫాంటనెల్స్ జనన సమయంలో సౌలభ్యాన్ని ఇచ్చి, శిశువు మెదడు వేగంగా పెరగడానికి స్థలం కల్పిస్తాయి.", "skull.coronal-suture"),
        ("How does the skull protect the brain from injury?", "పుర్రె మెదడును గాయాల నుండి ఎలా రక్షిస్తుంది?", "The curved 8-bone cranium acts like a rigid shell that absorbs and spreads out mechanical impact forces.", "8 ఎముకల కపాలం హెల్మెట్‌లా పనిచేసి దెబ్బ తీవ్రతను విస్తృతంగా పంపిణీ చేస్తుంది.", "skull.cranium"),
        ("What is the difference between the maxilla and mandible?", "మ్యాక్సిల్లా మరియు మ్యాండిబుల్ మధ్య తేడా ఏమిటి?", "The maxilla is the fused, immovable upper jaw forming the hard palate; the mandible is the movable lower jaw.", "మ్యాక్సిల్లా కదలని పై దవడ; మ్యాండిబుల్ కదిలే దిగువ దవడ.", "skull.maxilla"),
        ("Are teeth considered bones?", "దంతాలను ఎముకలుగా పరిగణిస్తారా?", "No. Teeth are hard mineralized structures coated in enamel and anchored in jaw sockets, but they lack living marrow and cannot heal fractures like bone.", "కాదు. దంతాలు ఎనామెల్‌తో కప్పబడిన ఖనిజ నిర్మాణాలు; అవి విరిగితే ఎముకల్లా అతుక్కోలేవు.", "skull.maxilla"),
        ("What bones make up the eye sockets?", "కంటి గుంటలు ఏ ఎముకలతో ఏర్పడతాయి?", "Each orbit is a deep bony cone formed by seven different cranial and facial bones, including the frontal and zygomatic bones.", "ప్రతి కంటి గుంట ఫ్రంటల్, జైగోమాటిక్ సహా ఏడు వేర్వేరు ఎముకలతో నిర్మితమవుతుంది.", "skull.orbits"),
        ("What is the foramen magnum?", "ఫొరామెన్ మాగ్నమ్ అంటే ఏమిటి?", "It is the large opening at the base of the occipital bone where the spinal cord connects to the brain.", "పుర్రె అడుగున వెన్నుపాము మెదడుతో కలిసే పెద్ద రంధ్రమే ఫొరామెన్ మాగ్నమ్.", "skull.cranium"),
        ("Why does the skull have hollow sinuses?", "పుర్రెలో గాలితో నిండిన సైనస్‌లు ఎందుకు ఉంటాయి?", "Paranasal sinuses reduce the front weight of the skull and act as resonance chambers that shape your voice.", "సైనస్‌లు పుర్రె బరువును తగ్గించి, మన గొంతు ప్రతిధ్వనించేలా చేస్తాయి.", "skull.frontal-bone"),
        ("Why does my voice sound different during a cold?", "జలుబు వచ్చినప్పుడు మన గొంతు ఎందుకు మారుతుంది?", "Mucus blocks the air-filled sinuses, reducing normal acoustic resonance and giving your voice a stuffy tone.", "సైనస్‌లలో శ్లేష్మం చేరడం వల్ల ప్రతిధ్వని తగ్గి గొంతు బొంగురుగా వినిపిస్తుంది.", "skull.frontal-bone"),
        ("What does the zygomatic bone do?", "జైగోమాటిక్ ఎముక పని ఏమిటి?", "It forms your cheekbone, shields the outer edge of the eye, and anchors strong jaw muscles for chewing.", "ఇది చెంప ఆకారాన్ని ఏర్పరిచి, కంటి పక్క భాగాన్ని రక్షిస్తుంది మరియు నమలడం కండరాలకు ఆధారమిస్తుంది.", "skull.zygomatic-bone"),
        ("How does the nasal cavity help breathing?", "నాసికా కుహరం శ్వాసలో ఎలా సహాయపడుతుంది?", "It warms, humidifies, and filters dust from inhaled air before the air reaches your lungs.", "పీల్చే గాలిని వెచ్చగా, తేమగా చేసి దుమ్మును వడపోసి ఊపిరితిత్తులకు పంపుతుంది.", "skull.nasal-cavity"),
        ("What causes clicking or soreness near the ear when chewing?", "నమిలేటప్పుడు చెవి దగ్గర శబ్దం లేదా నొప్పి ఎందుకు వస్తుంది?", "Discomfort right in front of the ear often involves the temporomandibular joint (TMJ), where the mandible hinges against the skull.", "అది సాధారణంగా దిగువ దవడను పుర్రెతో కలిపే TMJ కీలు సమస్య వల్ల వస్తుంది.", "skull.mandible"),
        ("Why is the coronal suture jagged instead of straight?", "కరోనల్ సూచర్ తిన్నగా కాకుండా వంకరగా ఎందుకు ఉంటుంది?", "Interlocking jagged edges resist shearing forces far better than a smooth straight crack, strengthening the cranial vault.", "రంపపు అంచు ఆకారం ఎముకలను గట్టిగా బంధించి దెబ్బల నుండి ఎక్కువ బలాన్ని ఇస్తుంది.", "skull.coronal-suture"),
    ],
    "heart": [
        ("How many chambers does the human heart have?", "మానవ గుండెలో ఎన్ని గదులు ఉంటాయి?", "Four chambers: the right atrium, right ventricle, left atrium, and left ventricle.", "నాలుగు గదులు: కుడి కర్ణిక, కుడి జఠరిక, ఎడమ కర్ణిక మరియు ఎడమ జఠరిక.", "heart.right-atrium"),
        ("How many times does a healthy heart beat each day?", "ఆరోగ్యకరమైన గుండె రోజుకు ఎన్నిసార్లు కొట్టుకుంటుంది?", "At a typical resting rate of 60–100 beats per minute, an adult heart beats roughly 100,000 times per day.", "నిమిషానికి 60–100 సార్ల చొప్పున రోజుకు సుమారు 1,00,000 సార్లు కొట్టుకుంటుంది.", "heart.right-atrium"),
        ("Why is the left ventricle thicker than the right ventricle?", "ఎడమ జఠరిక గోడ కుడి జఠరిక కంటే ఎందుకు మందంగా ఉంటుంది?", "The left ventricle must push oxygenated blood under high pressure through the entire body, whereas the right ventricle only pumps to nearby lungs.", "ఎడమ జఠరిక శరీరమంతా రక్తాన్ని అధిక పీడనంతో పంపాలి కాబట్టి దాని గోడ మూడు రెట్లు మందంగా ఉంటుంది.", "heart.left-ventricle"),
        ("Is human blood ever actually blue inside veins?", "సిరలలో మానవ రక్తం నిజంగా నీలం రంగులో ఉంటుందా?", "No. Human blood is always red—bright red when oxygenated and dark burgundy when low in oxygen. Blue is used only for textbook diagrams.", "కాదు. మానవ రక్తం ఎప్పుడూ ఎరుపు రంగులోనే ఉంటుంది; పుస్తకాలలో తేడా చూపించడానికే నీలం రంగు వాడతారు.", "heart.vena-cava"),
        ("What causes the 'lub-dub' sound of a heartbeat?", "గుండె 'లబ్-డబ్' శబ్దం ఎందుకు వస్తుంది?", "The sound comes from the snapping closure of the four one-way heart valves ('lub' = tricuspid & mitral; 'dub' = pulmonary & aortic).", "ఒకే దిశలో పనిచేసే నాలుగు గుండె కవాటాలు మూసుకునేటప్పుడు 'లబ్-డబ్' శబ్దం వస్తుంది.", "heart.valves"),
        ("What is the difference between arteries and veins?", "ధమనులు మరియు సిరల మధ్య తేడా ఏమిటి?", "Arteries carry blood away from the heart; veins return blood toward the heart. Note that the pulmonary artery carries oxygen-poor blood!", "ధమనులు గుండె నుండి రక్తాన్ని బయటకు తీసుకెళ్తాయి; సిరలు గుండె వైపుకు తెస్తాయి.", "heart.pulmonary-artery"),
        ("Which artery carries oxygen-poor blood?", "ఏ ధమని ఆక్సిజన్ తక్కువ రక్తాన్ని మోస్తుంది?", "The pulmonary artery carries deoxygenated blood from the right ventricle to the lungs for gas exchange.", "పుపుస ధమని (పల్మనరీ ఆర్టరీ) ఆక్సిజన్ తక్కువ రక్తాన్ని ఊపిరితిత్తులకు తీసుకెళ్తుంది.", "heart.pulmonary-artery"),
        ("What is the largest artery in the body?", "శరీరంలో అతి పెద్ద ధమని ఏది?", "The aorta arches upward from the left ventricle and distributes oxygenated blood to the entire body.", "ఎడమ జఠరిక నుండి మొదలయ్యే మహాధమని (అయోర్టా) శరీరంలో అతి పెద్ద ధమని.", "heart.aorta"),
        ("Where is the heart located in the chest?", "ఛాతీలో గుండె ఎక్కడ ఉంటుంది?", "Most of the heart rests centrally behind the sternum (breastbone), with its lower tip tilted slightly to the left.", "గుండె ఛాతీ మధ్యలో స్టెర్నమ్ వెనుక ఉండి, దిగువ భాగం కొద్దిగా ఎడమవైపు వంగి ఉంటుంది.", "heart.left-ventricle"),
        ("What does the cardiac septum do?", "గుండె సెప్టమ్ (విభాజక గోడ) ఏం చేస్తుంది?", "It divides the left and right sides of the heart so oxygen-poor and oxygen-rich blood never mix.", "కుడి మరియు ఎడమ గదులను వేరు చేసి రెండు రకాల రక్తాలు కలవకుండా చూస్తుంది.", None),
        ("How does the heart muscle get its own oxygen?", "గుండె కండరాలకు ఆక్సిజన్ ఎలా అందుతుంది?", "Coronary arteries branch off the base of the aorta and wrap across the heart surface to supply oxygen-rich blood.", "మహాధమని మూలం నుండి బయలుదేరే కరోనరీ ధమనులు గుండె కండరాలకు రక్తాన్ని అందిస్తాయి.", "heart.aorta"),
        ("What starts each electrical heartbeat signal?", "ప్రతి గుండె చప్పుడు విద్యుత్ సంకేతం ఎక్కడ మొదలవుతుంది?", "The sinoatrial (SA) node in the upper right atrium acts as the heart's natural pacemaker.", "కుడి కర్ణికలోని ఎస్‌ఏ నోడ్ (పేస్‌మేకర్) ప్రతి విద్యుత్ సంకేతాన్ని ప్రారంభిస్తుంది.", "heart.right-atrium"),
        ("Why does my heart beat faster when I exercise?", "వ్యాయామం చేసేటప్పుడు గుండె ఎందుకు వేగంగా కొట్టుకుంటుంది?", "Working muscles demand extra oxygen and produce more CO₂, so the heart pumps faster to increase blood flow.", "చురుకైన కండరాలకు ఎక్కువ ఆక్సిజన్ అందించడానికి గుండె వేగంగా కొట్టుకుంటుంది.", "heart.left-ventricle"),
        ("What happens if a heart valve leaks?", "గుండె కవాటం సరిగ్గా మూసుకోకపోతే ఏమవుతుంది?", "Blood can flow backward (regurgitation), forcing the heart to work harder to keep circulation moving forward.", "రక్తం వెనక్కి ప్రవహించి గుండెపై అదనపు ఒత్తిడి పెరుగుతుంది.", "heart.valves"),
        ("What does the vena cava do?", "వీనా కావా (మహా సిరలు) ఏం చేస్తాయి?", "The superior and inferior vena cava return low-oxygen blood from the upper and lower body into the right atrium.", "శరీర పై మరియు దిగువ భాగాల నుండి ఆక్సిజన్ తక్కువ రక్తాన్ని కుడి కర్ణికకు చేర్చుతాయి.", "heart.vena-cava"),
    ],
    "earth": [
        ("What are the four main layers of Earth?", "భూమి యొక్క నాలుగు ప్రధాన పొరలు ఏవి?", "From outside to center: the crust, the mantle, the liquid outer core, and the solid inner core.", "బయటి నుండి లోపలికి: భూపటలం (క్రస్ట్), మ్యాంటిల్, ద్రవ బాహ్య గర్భం మరియు ఘన అంతర గర్భం.", "earth.crust"),
        ("Which layer of Earth is the thickest?", "భూమిలో అతి మందమైన పొర ఏది?", "The mantle extends from the Moho boundary down to ~2,890 km and accounts for roughly 84% of Earth's volume.", "మ్యాంటిల్ భూమి ఘనపరిమాణంలో సుమారు 84% కలిగి ఉన్న అతి మందమైన పొర.", "earth.lower-mantle"),
        ("Is Earth's mantle made of liquid lava?", "భూమి మ్యాంటిల్ ద్రవ రూప లావాతో నిండి ఉందా?", "No. The mantle is mostly hot solid silicate rock that creeps slowly over millions of years via convection.", "కాదు. మ్యాంటిల్ ఎక్కువగా వేడి ఘన రాతి పొర; ఇది చాలా నెమ్మదిగా కదులుతుంది.", "earth.upper-mantle"),
        ("How do scientists know the outer core is liquid?", "బాహ్య గర్భం ద్రవ రూపంలో ఉందని శాస్త్రవేత్తలకు ఎలా తెలుసు?", "Seismic shear waves (S-waves) cannot pass through liquids, and they abruptly stop at the outer core boundary.", "S-తరంగాలు ద్రవాలలో ప్రయాణించలేవు; అవి బాహ్య గర్భం వద్ద ఆగిపోతాయి కాబట్టి అది ద్రవమని నిర్ధారించారు.", "earth.outer-core"),
        ("Why is the inner core solid if it is hotter than the outer core?", "బాహ్య గర్భం కంటే వేడిగా ఉన్నా అంతర గర్భం ఘనంగా ఎందుకు ఉంది?", "Immense overlying pressure at Earth's center squeezes iron and nickel atoms so tightly they cannot melt into liquid.", "పైన ఉన్న పొరల అత్యధిక పీడనం ఇనుము-నికెల్ పరమాణువులను ఘన స్థితిలో ఉంచుతుంది.", "earth.inner-core"),
        ("What metals mainly make up Earth's core?", "భూగర్భంలో ప్రధానంగా ఏ లోహాలు ఉంటాయి?", "Both the outer and inner cores are composed primarily of iron and nickel.", "బాహ్య మరియు అంతర గర్భాలు రెండూ ప్రధానంగా ఇనుము మరియు నికెల్‌తో నిర్మితమయ్యాయి.", "earth.inner-core"),
        ("What creates Earth's magnetic field?", "భూమి అయస్కాంత క్షేత్రాన్ని ఏది ఉత్పత్తి చేస్తుంది?", "Churning currents of electrically conducting liquid iron in the outer core generate a planetary geodynamo.", "ద్రవ బాహ్య గర్భంలోని ఇనుము ప్రవాహాలు 'జియోడైనమో' ద్వారా అయస్కాంత క్షేత్రాన్ని సృష్టిస్తాయి.", "earth.outer-core"),
        ("How deep have humans ever drilled into Earth?", "మానవులు భూమిలో ఎంత లోతు వరకు తవ్వారు?", "The deepest borehole (Kola Superdeep Borehole) reached about 12.2 km—less than 0.2% of Earth's ~6,371 km radius.", "కోలా సూపర్‌డీప్ బోర్‌హోల్ సుమారు 12.2 కి.మీ. మాత్రమే చేరుకుంది (వ్యాసార్థంలో 0.2% లోపు).", "earth.crust"),
        ("What is the difference between continental and oceanic crust?", "ఖండ భూపటలం మరియు సముద్ర భూపటలం మధ్య తేడా ఏమిటి?", "Continental crust is thicker (30–70 km) and less dense; oceanic crust is thinner (5–10 km) and denser basalt.", "ఖండ భూపటలం మందంగా (30–70 కి.మీ.) ఉంటుంది; సముద్ర భూపటలం సన్నగా (5–10 కి.మీ.) మరియు దట్టంగా ఉంటుంది.", "earth.crust"),
        ("What is the lithosphere?", "లిథోస్పియర్ (శిలావరణం) అంటే ఏమిటి?", "The rigid outer shell consisting of the crust plus the uppermost solid mantle, broken into moving tectonic plates.", "భూపటలం మరియు ఎగువ మ్యాంటిల్‌లోని గట్టి భాగం కలిసి ఏర్పడిన టెక్టోనిక్ ప్లేట్ల పొర.", "earth.lithosphere"),
        ("What is the asthenosphere?", "అస్థెనోస్పియర్ అంటే ఏమిటి?", "A softer, hotter, ductile upper-mantle zone beneath the lithosphere that allows tectonic plates to drift smoothly.", "లిథోస్పియర్ కింద ఉండి టెక్టోనిక్ ప్లేట్లు కదలడానికి తోడ్పడే మృదువైన వేడి పొర.", "earth.asthenosphere"),
        ("What is the Moho discontinuity?", "మోహో సరిహద్దు అంటే ఏమిటి?", "The seismic boundary marking the sharp transition between Earth's crust and the denser mantle below.", "భూపటలం మరియు మ్యాంటిల్‌ను వేరు చేసే సరిహద్దు.", "earth.upper-mantle"),
        ("Why does a compass needle point north?", "దిక్సూచి సూది ఉత్తర దిశను ఎందుకు చూపిస్తుంది?", "It aligns along Earth's magnetic field lines powered by the liquid iron outer core.", "ద్రవ బాహ్య గర్భం వల్ల ఏర్పడే భూమి అయస్కాంత క్షేత్ర దిశలో సూది అమరుతుంది.", "earth.outer-core"),
        ("How do earthquakes help scientists map Earth's interior?", "భూకంపాలు భూమి లోపలి భాగాలను తెలుసుకోవడానికి ఎలా సహాయపడతాయి?", "P-waves and S-waves change speed and bend as they cross layers of different density, acting like a global CT scan.", "P మరియు S తరంగాలు వివిధ పొరల ద్వారా వెళ్లేటప్పుడు వేగం మారుతుంది, తద్వారా లోపలి నిర్మాణం తెలుస్తుంది.", None),
        ("What is geothermal energy?", "భూఉష్ణ శక్తి అంటే ఏమిటి?", "Renewable heat energy harvested from warm rocks and fluids beneath Earth's crust for heating and electricity.", "భూపటలం కింద ఉన్న సహజ వేడి నుండి ఉత్పత్తి చేసే పునరుత్పాదక విద్యుత్ శక్తి.", "earth.crust"),
    ],
    "solar-system": [
        ("How many major planets are in our Solar System?", "మన సౌర కుటుంబంలో ఎన్ని ప్రధాన గ్రహాలు ఉన్నాయి?", "Eight major planets: Mercury, Venus, Earth, Mars, Jupiter, Saturn, Uranus, and Neptune.", "ఎనిమిది ప్రధాన గ్రహాలు: బుధుడు, శుక్రుడు, భూమి, అంగారకుడు, బృహస్పతి, శని, యురేనస్, నెప్ట్యూన్.", "solar-system.sun"),
        ("What percentage of the Solar System's mass is in the Sun?", "సౌర కుటుంబ ద్రవ్యరాశిలో సూర్యుడి వాటా ఎంత?", "About 99.86% of the entire mass of the Solar System resides in the Sun.", "సౌర కుటుంబ మొత్తం ద్రవ్యరాశిలో సుమారు 99.86% సూర్యుడిలోనే ఉంటుంది.", "solar-system.sun"),
        ("Which planet is the hottest, and why?", "అత్యంత వేడి గ్రహం ఏది? ఎందుకు?", "Venus (~465 °C), not Mercury, because its dense CO₂ atmosphere causes a runaway greenhouse effect trapping heat.", "శుక్రుడు (~465 °C). దీని దట్టమైన CO₂ వాతావరణం విపరీతమైన గ్రీన్‌హౌస్ ప్రభావాన్ని కలిగిస్తుంది.", "solar-system.venus"),
        ("Which planet is the largest?", "అతి పెద్ద గ్రహం ఏది?", "Jupiter, a gas giant more than twice as massive as all the other planets combined.", "బృహస్పతి; ఇది మిగిలిన అన్ని గ్రహాల కంటే రెట్టింపు పెద్దది.", "solar-system.jupiter"),
        ("Why are Earth's seasons not caused by distance from the Sun?", "భూమి రుతువులు సూర్యుడి దూరం వల్ల ఎందుకు రావు?", "Earth's 23.5° axial tilt changes the sunlight angle and daylight duration throughout the year far more than its slight orbital eccentricity.", "రుతువులు భూమి యొక్క 23.5° అక్షపు వంపు వల్ల కలుగుతాయి, సూర్యుడి దూరం వల్ల కాదు.", "solar-system.earth"),
        ("What separates the inner rocky planets from the outer giant planets?", "లోపలి రాతి గ్రహాలను, బయటి దిగ్గజ గ్రహాలను ఏది వేరు చేస్తుంది?", "The main Asteroid Belt, orbiting between Mars and Jupiter.", "అంగారకుడు మరియు బృహస్పతి మధ్య ఉన్న గ్రహశకలాల పట్టీ (ఆస్ట్రాయిడ్ బెల్ట్).", "solar-system.asteroid-belt"),
        ("Is the Asteroid Belt crowded like in movies?", "సినిమాల్లో చూపించినట్లు గ్రహశకలాల పట్టీ రద్దీగా ఉంటుందా?", "No. Asteroids are spaced hundreds of thousands of kilometers apart on average, so spacecraft cross easily.", "కాదు. గ్రహశకలాల మధ్య లక్షలాది కిలోమీటర్ల ఖాళీ ఉంటుంది.", "solar-system.asteroid-belt"),
        ("Do any other planets besides Saturn have rings?", "శని కాకుండా ఇతర గ్రహాలకు కూడా వలయాలు ఉన్నాయా?", "Yes! Jupiter, Uranus, and Neptune all have fainter ring systems, though Saturn's icy rings are by far the brightest.", "అవును, బృహస్పతి, యురేనస్, నెప్ట్యూన్‌లకు కూడా సన్నని వలయాలు ఉన్నాయి.", "solar-system.saturn"),
        ("Why is Mars called the Red Planet?", "అంగారకుడిని ఎరుపు గ్రహం అని ఎందుకు అంటారు?", "Its dusty surface contains abundant iron oxide (rust), giving the planet its distinctive reddish tint.", "దీని ఉపరితల ధూళిలో ఇనుప ఆక్సైడ్ (తుప్పు) అధికంగా ఉండటం వల్ల ఎర్రగా కనిపిస్తుంది.", "solar-system.mars"),
        ("How do planets stay in orbit around the Sun?", "గ్రహాలు సూర్యుని చుట్టూ కక్ష్యలో ఎలా ఉంటాయి?", "Their sideways orbital velocity constantly balances the Sun's inward gravitational pull, producing stable elliptical orbits.", "గ్రహాల పక్క దిశ వేగం సూర్యుడి గురుత్వాకర్షణతో సమతుల్యం కావడం వల్ల అవి కక్ష్యలో తిరుగుతాయి.", "solar-system.sun"),
        ("How does the Sun produce its energy?", "సూర్యుడు తన శక్తిని ఎలా ఉత్పత్తి చేస్తాడు?", "Deep in its core, nuclear fusion combines hydrogen atoms into helium, releasing enormous light and heat.", "కేంద్రంలో హైడ్రోజన్ పరమాణువులను హీలియంగా మార్చే కేంద్రక సంలీనం ద్వారా శక్తిని విడుదల చేస్తాడు.", "solar-system.sun"),
        ("Why is Pluto classified as a dwarf planet?", "ప్లూటోను మరుగుజ్జు గ్రహంగా ఎందుకు వర్గీకరించారు?", "In 2006 the IAU classified Pluto as a dwarf planet because it has not cleared its orbital neighborhood of other similar Kuiper Belt objects.", "తన కక్ష్య పరిసరాలను ఇతర మంచు వస్తువుల నుండి శుభ్రం చేసుకోలేకపోవడం వల్ల 2006లో మరుగుజ్జు గ్రహంగా మార్చారు.", None),
        ("What is the difference between gas giants and ice giants?", "వాయు దిగ్గజాలకు మరియు మంచు దిగ్గజాలకు తేడా ఏమిటి?", "Jupiter and Saturn are dominated by hydrogen and helium; Uranus and Neptune contain larger proportions of water, ammonia, and methane 'ices'.", "బృహస్పతి, శనిలో హైడ్రోజన్/హీలియం ఎక్కువ; యురేనస్, నెప్ట్యూన్‌లో నీరు, అమ్మోనియా, మీథేన్ మంచు ఎక్కువ.", "solar-system.uranus"),
        ("How long does sunlight take to reach Earth?", "సూర్యకాంతి భూమిని చేరుకోవడానికి ఎంత సమయం పడుతుంది?", "About 8 minutes and 20 seconds to travel 1 Astronomical Unit (~149.6 million km).", "సుమారు 8 నిమిషాల 20 సెకన్లు పడుతుంది.", "solar-system.earth"),
        ("Which planet takes the longest to orbit the Sun?", "సూర్యుని చుట్టూ తిరగడానికి ఏ గ్రహం ఎక్కువ సమయం తీసుకుంటుంది?", "Neptune, the eighth and farthest major planet, completes one orbit roughly every 165 Earth years.", "నెప్ట్యూన్ ఒక కక్ష్యను పూర్తి చేయడానికి సుమారు 165 భూమి సంవత్సరాలు తీసుకుంటుంది.", "solar-system.neptune"),
    ],
    "volcano": [
        ("What is the difference between magma and lava?", "మాగ్మా మరియు లావా మధ్య తేడా ఏమిటి?", "Both are molten rock. It is called magma while underground and lava once it erupts onto Earth's surface.", "రెండూ కరిగిన శిలలే. భూమి లోపల మాగ్మా, ఉపరితలంపైకి బయటకు వస్తే లావా అంటారు.", "volcano.magma-chamber"),
        ("Where do most of the world's active volcanoes form?", "ప్రపంచంలోని ఎక్కువ చురుకైన అగ్నిపర్వతాలు ఎక్కడ ఏర్పడతాయి?", "Around 75% lie along tectonic subduction zones surrounding the Pacific Ocean, known as the Ring of Fire.", "సుమారు 75% పసిఫిక్ మహాసముద్రం చుట్టూ ఉన్న 'రింగ్ ఆఫ్ ఫైర్' వద్ద ఏర్పడతాయి.", None),
        ("Which is India's only active volcano?", "భారతదేశంలో ఉన్న ఏకైక చురుకైన అగ్నిపర్వతం ఏది?", "Barren Island in the Andaman and Nicobar Islands is India's only confirmed active volcano.", "అండమాన్-నికోబార్ దీవులలోని బ్యారెన్ ఐలాండ్ భారతదేశం యొక్క ఏకైక చురుకైన అగ్నిపర్వతం.", "volcano.strata"),
        ("What is a magma chamber?", "మాగ్మా గది అంటే ఏమిటి?", "An underground reservoir beneath a volcano storing molten rock, crystals, and dissolved gases prior to eruption.", "అగ్నిపర్వతం అడుగున కరిగిన శిలలు మరియు వాయువులు నిల్వ ఉండే భూగర్భ గది.", "volcano.magma-chamber"),
        ("What causes some volcanoes to explode violently?", "కొన్ని అగ్నిపర్వతాలు ఎందుకు భయంకరంగా పేలుతాయి?", "Thick, silica-rich magma traps expanding gas bubbles until immense pressure bursts outward explosively.", "చిక్కని సిలికా మాగ్మా వాయు బుడగలను బంధించి, పీడనం పెరిగినప్పుడు ఒక్కసారిగా పేలుతుంది.", "volcano.conduit"),
        ("What is a stratovolcano?", "స్ట్రాటో-అగ్నిపర్వతం అంటే ఏమిటి?", "A tall, steep cone built from alternating layers (strata) of hardened lava flows and compacted volcanic ash.", "గట్టిపడిన లావా మరియు బూడిద పొరలతో ఒకదానిపై ఒకటి నిర్మితమైన ఎత్తైన అగ్నిపర్వతం.", "volcano.strata"),
        ("What is a pyroclastic flow?", "పైరోక్లాస్టిక్ ప్రవాహం అంటే ఏమిటి?", "A ground-hugging, fast-moving avalanche of superheated gas, ash, and rock—often the deadliest volcanic hazard.", "వేడి వాయువులు, బూడిద మరియు రాళ్లతో అత్యంత వేగంగా పర్వతం వాలుపై దూసుకెళ్లే ప్రమాదకర ప్రవాహం.", "volcano.pyroclastic-flow"),
        ("Why is volcanic ash dangerous to airplanes?", "అగ్నిపర్వత బూడిద విమానాలకు ఎందుకు ప్రమాదకరం?", "Ash contains abrasive glassy rock fragments that melt inside hot jet engines and coat turbine blades, risking failure.", "బూడిదలోని రాతి కణాలు జెట్ ఇంజిన్‌లో కరిగి టర్బైన్ బ్లేడ్లను దెబ్బతీస్తాయి.", "volcano.ash-plume"),
        ("What is the difference between a crater and a caldera?", "క్రేటర్ మరియు కాల్డెరా మధ్య తేడా ఏమిటి?", "A crater is the bowl-shaped summit opening around a vent; a caldera is a much larger depression formed when a drained volcano collapses inward.", "క్రేటర్ శిఖరం వద్ద చిన్న గిన్నె ఆకారపు గుంత; కాల్డెరా పెద్ద మాగ్మా గది ఖాళీ అయి కూలిపోగా ఏర్పడే భారీ గుంత.", "volcano.crater"),
        ("Can a dormant volcano erupt again?", "నిద్రాణమైన అగ్నిపర్వతం మళ్ళీ పేలగలదా?", "Yes. Dormant simply means quiet for now; many volcanoes awaken after decades or centuries of inactivity.", "అవును. నిద్రాణమైన అగ్నిపర్వతాలు దశాబ్దాలు లేదా శతాబ్దాల తర్వాత మళ్ళీ పేలవచ్చు.", "volcano.magma-chamber"),
        ("What are the positive effects of volcanoes?", "అగ్నిపర్వతాల వల్ల కలిగే లాభాలు ఏమిటి?", "Over time they form mineral-rich fertile agricultural soils, new land masses, valuable ores, and geothermal energy.", "సారవంతమైన వ్యవసాయ నేలలు, ఖనిజాలు, కొత్త ద్వీపాలు మరియు భూఉష్ణ శక్తిని అందిస్తాయి.", "volcano.lava-flow"),
        ("Can volcanoes form away from plate boundaries?", "టెక్టోనిక్ ప్లేట్ సరిహద్దులకు దూరంగా అగ్నిపర్వతాలు ఏర్పడగలవా?", "Yes. Deep mantle hotspots can melt through moving plates, producing chains like the Hawaiian Islands.", "అవును. హాట్‌స్పాట్‌ల వల్ల హవాయి దీవుల వంటి అగ్నిపర్వత శ్రేణులు ఏర్పడతాయి.", "volcano.lava-flow"),
        ("How do scientists monitor volcanoes for warnings?", "శాస్త్రవేత్తలు అగ్నిపర్వతాలను ఎలా పర్యవేక్షిస్తారు?", "They track small earthquake swarms, ground swelling (GPS/tiltmeters), gas emissions (SO₂), and thermal satellites.", "చిన్న భూకంపాలు, భూమి ఉబ్బడం (GPS), వాయువుల మార్పులు మరియు ఉపగ్రహ చిత్రాల ద్వారా పర్యవేక్షిస్తారు.", "volcano.magma-chamber"),
        ("What is a secondary (side) vent?", "ద్వితీయ ద్వారం (సైడ్ వెంట్) అంటే ఏమిటి?", "A branch fracture on the flank of a volcano where magma escapes sideways, sometimes forming smaller parasitic cones.", "పర్వతం పక్క భాగం నుండి మాగ్మా బయటకు వచ్చే శాఖా మార్గం.", "volcano.side-vent"),
        ("Can large volcanic eruptions briefly cool Earth's climate?", "పెద్ద అగ్నిపర్వత విస్ఫోటనాలు భూమి వాతావరణాన్ని తాత్కాలికంగా చల్లబరుస్తాయా?", "Yes. Stratospheric SO₂ forms reflective sulfate aerosols that scatter incoming sunlight for months to years.", "అవును. స్ట్రాటోస్పియర్‌లోకి చేరే SO₂ వాయువు సూర్యకిరణాలను వెనక్కి పంపి తాత్కాలికంగా చల్లదనం కలిగిస్తుంది.", "volcano.ash-plume"),
    ],
}


def build_module(slug: str) -> dict:
    mod = json.loads((LC_DIR / slug / "module.json").read_text(encoding="utf-8"))
    out_dir = KB_DIR / slug
    out_dir.mkdir(parents=True, exist_ok=True)

    primary_src = mod["references"][0]
    docs: list[dict] = []

    # Overview document
    docs.append(
        {
            "doc_id": f"{mod['card_id']}-DOC-INTRO",
            "card_id": mod["card_id"],
            "module_id": slug,
            "component_id": None,
            "doc_type": "overview",
            "title": f"{mod['title']} — Overview",
            "content_en": mod["introduction"]["en"],
            "content_te": mod["introduction"]["te"],
            "source_title": primary_src["title"],
            "source_url": primary_src["url"],
            "source_publisher": primary_src["publisher"],
        }
    )

    # Component documents
    for idx, comp in enumerate(mod["components"], start=1):
        docs.append(
            {
                "doc_id": f"{mod['card_id']}-DOC-C{idx:02d}",
                "card_id": mod["card_id"],
                "module_id": slug,
                "component_id": comp["component_id"],
                "doc_type": "component",
                "title": comp["name"],
                "title_te": comp["name_te"],
                "content_en": f"{comp['description']['en']} Function: {comp['function']['en']}",
                "content_te": f"{comp['description']['te']} పని: {comp['function']['te']}",
                "source_title": primary_src["title"],
                "source_url": primary_src["url"],
                "source_publisher": primary_src["publisher"],
            }
        )

    # Misconception correction documents
    for idx, misc in enumerate(mod["common_misconceptions"], start=1):
        docs.append(
            {
                "doc_id": f"{mod['card_id']}-DOC-M{idx:02d}",
                "card_id": mod["card_id"],
                "module_id": slug,
                "component_id": None,
                "doc_type": "misconception_correction",
                "title": f"Myth: {misc['myth']}",
                "content_en": f"Common misconception: '{misc['myth']}' Correction: {misc['correction_en']}",
                "content_te": f"అపోహకు వివరణ: {misc['correction_te']}",
                "source_title": primary_src["title"],
                "source_url": primary_src["url"],
                "source_publisher": primary_src["publisher"],
            }
        )

    # Structured FAQs (15 verified Q&As per module)
    faq_records = []
    for idx, (q_en, q_te, a_en, a_te, comp_id) in enumerate(EXTRA_FAQS[slug], start=1):
        faq_records.append(
            {
                "doc_id": f"{mod['card_id']}-FAQ-{idx:02d}",
                "card_id": mod["card_id"],
                "module_id": slug,
                "component_id": comp_id,
                "question_en": q_en,
                "question_te": q_te,
                "answer_en": a_en,
                "answer_te": a_te,
                "source_title": primary_src["title"],
                "source_url": primary_src["url"],
                "source_publisher": primary_src["publisher"],
            }
        )

    # Write knowledge.json & faqs.json
    knowledge_payload = {
        "schema_version": "1.0.0-draft",
        "card_id": mod["card_id"],
        "module_id": slug,
        "title": mod["title"],
        "title_te": mod["title_te"],
        "category": mod["category"],
        "document_count": len(docs),
        "faq_count": len(faq_records),
        "documents": docs,
        "glossary": mod["glossary"],
        "references": mod["references"],
    }
    (out_dir / "knowledge.json").write_text(
        json.dumps(knowledge_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    (out_dir / "faqs.json").write_text(
        json.dumps(
            {
                "schema_version": "1.0.0-draft",
                "card_id": mod["card_id"],
                "module_id": slug,
                "total_faqs": len(faq_records),
                "faqs": faq_records,
            },
            indent=2,
            ensure_ascii=False,
        )
        + "\n",
        encoding="utf-8",
    )

    # Write chunkable Markdown knowledge document
    md_lines = [
        f"---",
        f"card_id: {mod['card_id']}",
        f"module_id: {slug}",
        f"title: {mod['title']}",
        f"title_te: {mod['title_te']}",
        f"category: {mod['category']}",
        f"languages: [en, te]",
        f"status: verified_educational_reference_no_llm_backend",
        f"---",
        "",
        f"# {mod['card_id']} · {mod['title']} ({mod['title_te']})",
        "",
        "## Overview",
        "",
        f"**EN:** {mod['introduction']['en']}",
        "",
        f"**TE:** {mod['introduction']['te']}",
        "",
        "## Components & Logical IDs",
        "",
    ]
    for comp in mod["components"]:
        md_lines.extend(
            [
                f"### {comp['name']} (`{comp['component_id']}`)",
                f"- **Telugu:** {comp['name_te']}",
                f"- **Description (EN):** {comp['description']['en']}",
                f"- **Function (EN):** {comp['function']['en']}",
                f"- **Description (TE):** {comp['description']['te']}",
                f"- **Function (TE):** {comp['function']['te']}",
                "",
            ]
        )

    md_lines.extend(["## Misconception Corrections", ""])
    for misc in mod["common_misconceptions"]:
        md_lines.extend(
            [
                f"- **Myth:** {misc['myth']}",
                f"  - **Correction (EN):** {misc['correction_en']}",
                f"  - **Correction (TE):** {misc['correction_te']}",
            ]
        )

    md_lines.extend(["", "## Frequently Asked Questions (15 Verified Q&As)", ""])
    for fq in faq_records:
        md_lines.extend(
            [
                f"### {fq['doc_id']} — {fq['question_en']}",
                f"- **TE Q:** {fq['question_te']}",
                f"- **EN A:** {fq['answer_en']}",
                f"- **TE A:** {fq['answer_te']}",
                f"- **Component ID:** `{fq['component_id'] or 'general'}`",
                "",
            ]
        )

    md_lines.extend(["## Verified Sources", ""])
    for ref in mod["references"]:
        md_lines.append(
            f"- **{ref['title']}** — {ref['publisher']} ({ref['license_or_access']}): {ref['url']}"
        )

    (out_dir / "knowledge.md").write_text("\n".join(md_lines) + "\n", encoding="utf-8")

    return {
        "card_id": mod["card_id"],
        "module_id": slug,
        "title": mod["title"],
        "documents": len(docs),
        "faqs": len(faq_records),
        "files": [
            f"AIKnowledgeBase/{slug}/knowledge.md",
            f"AIKnowledgeBase/{slug}/knowledge.json",
            f"AIKnowledgeBase/{slug}/faqs.json",
        ],
    }


def main() -> None:
    KB_DIR.mkdir(parents=True, exist_ok=True)
    summaries = [build_module(slug) for slug in MODULES]
    index = {
        "schema_version": "1.0.0-draft",
        "project": "VisionCards XR AI Tutor Knowledge Base",
        "llm_backend_status": "not_implemented_ready_for_rag_indexing",
        "api_keys_stored": False,
        "total_modules": len(summaries),
        "total_documents": sum(s["documents"] for s in summaries),
        "total_faqs": sum(s["faqs"] for s in summaries),
        "modules": summaries,
    }
    (KB_DIR / "index.json").write_text(
        json.dumps(index, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    print(
        f"Built AIKnowledgeBase: {index['total_modules']} modules, "
        f"{index['total_documents']} docs, {index['total_faqs']} FAQs"
    )


if __name__ == "__main__":
    main()
