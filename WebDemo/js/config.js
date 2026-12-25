/* VisionCards XR — Separate Display-Order & Editorial Presentation Configuration
 * Card IDs (VC-001..VC-005), Module IDs, QR payloads, and component IDs are NEVER altered here.
 */
window.VCXR_CONFIG = {
  version: "2.0.0",
  threeVersion: "0.160.1",
  repoUrl: "https://github.com/hemu1196/VisionCards-XR",

  // Intentional mixed-domain presentation order
  displayOrder: [
    {
      rank: 1,
      module_id: "earth",
      card_id: "VC-003",
      creativeTitle: { en: "Inside Our Earth", te: "మన భూమి లోపల" },
      scientificTitle: { en: "Earth's Internal Structure", te: "భూమి అంతర్గత నిర్మాణం" },
      domain: { en: "Earth Science · Geophysics", te: "భూవిజ్ఞాన శాస్త్రం · భూభౌతిక శాస్త్రం" },
      tagline: {
        en: "Peel back 6,371 km of rock and molten metal to discover what powers Earth's magnetic shield.",
        te: "6,371 కి.మీ. లోతు వరకు పొరలను పరిశీలించి, భూమి అయస్కాంత కవచాన్ని నడిపించే శక్తిని తెలుసుకోండి.",
      },
      accent: "#2B6CB0",
      accentDark: "#60A5FA",
      accentSoft: "#EAF2FA",
      featured: true,
      layout: "featured",
      modeLabel: { en: "Interactive 3D Globe (WebGL + Fallback)", te: "ఇంటరాక్టివ్ 3D గ్లోబ్" },
      scaleNote: {
        en: "Schematic scale — layer thicknesses and convection flow are simplified for clarity.",
        te: "నమూనా పరిమాణం — సులభంగా అర్థం కావడానికి పొరల మందం, సంవహనం సరళీకరించబడ్డాయి.",
      },
    },
    {
      rank: 2,
      module_id: "skull",
      card_id: "VC-001",
      creativeTitle: { en: "Beyond the Bones", te: "ఎముకల వెనుక నిర్మాణం" },
      scientificTitle: { en: "Human Skull", te: "మానవ పుర్రె" },
      domain: { en: "Anatomy · Osteology", te: "శరీర నిర్మాణ శాస్త్రం · అస్థి శాస్త్రం" },
      tagline: {
        en: "Explore 22 interlocking cranial and facial bones engineered to shelter the brain and senses.",
        te: "మెదడు మరియు ఇంద్రియాలను రక్షించే 22 కపాల మరియు ముఖ ఎముకలను పరిశీలించండి.",
      },
      accent: "#4F5D75",
      accentDark: "#94A3B8",
      accentSoft: "#EEF1F5",
      featured: false,
      layout: "editorial-left",
      modeLabel: { en: "Front & Side Anatomy SVG", te: "ముందు & పక్క అనాటమీ SVG" },
      scaleNote: {
        en: "Interactive anatomical illustration. Optimized 3D skull GLB slot reserved for HP Victus exports.",
        te: "ఇంటరాక్టివ్ అనాటమీ చిత్రం. 3D మోడల్ కోసం HP Victus ఎగుమతి స్థలం కేటాయించబడింది.",
      },
    },
    {
      rank: 3,
      module_id: "solar-system",
      card_id: "VC-004",
      creativeTitle: { en: "Journey Through Space", te: "అంతరిక్ష యాత్ర" },
      scientificTitle: { en: "Solar System", te: "సౌర కుటుంబం" },
      domain: { en: "Astronomy · Astrophysics", te: "ఖగోళ శాస్త్రం" },
      tagline: {
        en: "Follow eight planets in orbital motion around the Sun and compare rocky worlds with giants.",
        te: "సూర్యుని చుట్టూ తిరిగే ఎనిమిది గ్రహాల కక్ష్యలను గమనించి, వాటి పరిమాణాలను పోల్చండి.",
      },
      accent: "#1E3A5F",
      accentDark: "#7DD3FC",
      accentSoft: "#EBF1F8",
      featured: false,
      layout: "editorial-wide",
      modeLabel: { en: "Live Orbital Canvas 2D", te: "లైవ్ కక్ష్య కాన్వాస్ 2D" },
      scaleNote: {
        en: "Compressed orbital distances and simplified planetary sizes for classroom visibility.",
        te: "స్పష్టంగా కనిపించడానికి గ్రహాల దూరాలు, పరిమాణాలు కుదించబడ్డాయి.",
      },
    },
    {
      rank: 4,
      module_id: "heart",
      card_id: "VC-002",
      creativeTitle: { en: "The Rhythm of Life", te: "జీవన లయ" },
      scientificTitle: { en: "Human Heart", te: "మానవ గుండె" },
      domain: { en: "Anatomy · Cardiology", te: "శరీర నిర్మాణ శాస్త్రం · హృదయ శాస్త్రం" },
      tagline: {
        en: "Trace oxygen-poor and oxygen-rich blood through four chambers driving every beat.",
        te: "ప్రతి గుండె చప్పుడుతో నాలుగు గదుల గుండా రక్త ప్రసరణ మార్గాన్ని అనుసరించండి.",
      },
      accent: "#A63A50",
      accentDark: "#FB7185",
      accentSoft: "#FAEEF1",
      featured: false,
      layout: "compact-split",
      modeLabel: { en: "Cutaway SVG · Guided Flow", te: "కట్‌అవే SVG · రక్త ప్రవాహం" },
      scaleNote: {
        en: "Educational BPM & color simulation only — blue/red are textbook conventions, not a medical diagnostic tool.",
        te: "విద్యాపరమైన BPM నమూనా మాత్రమే — వైద్య నిర్ధారణ పరికరం కాదు; నీలం/ఎరుపు రంగులు సూచనాత్మకమే.",
      },
    },
    {
      rank: 5,
      module_id: "volcano",
      card_id: "VC-005",
      creativeTitle: { en: "Beneath the Volcano", te: "అగ్నిపర్వతం అంతరంగం" },
      scientificTitle: { en: "Volcano", te: "అగ్నిపర్వతం" },
      domain: { en: "Geology · Volcanology", te: "భూగర్భ శాస్త్రం · అగ్నిపర్వత శాస్త్రం" },
      tagline: {
        en: "Step through a six-stage eruption sequence from pressurized magma chamber to hardened strata.",
        te: "మాగ్మా గది పీడనం నుండి లావా చల్లబడటం వరకు ఆరు దశల విస్ఫోటన క్రమాన్ని చూడండి.",
      },
      accent: "#B45309",
      accentDark: "#FBBF24",
      accentSoft: "#FCF3E8",
      featured: false,
      layout: "compact-split",
      modeLabel: { en: "6-Stage Eruption Cutaway", te: "6-దశల విస్ఫోటన నమూనా" },
      scaleNote: {
        en: "Simplified educational representation of a composite stratovolcano.",
        te: "స్ట్రాటో-అగ్నిపర్వతం యొక్క సరళీకృత విద్యాపరమైన నమూనా.",
      },
    },
  ],

  workflowSteps: [
    {
      num: 1,
      status: "done",
      icon: "card",
      title: { en: "Choose a physical educational card", te: "భౌతిక విద్యా కార్డును ఎంచుకోండి" },
      desc: {
        en: "Pick one of the five ISO ID-1 (85.6 × 54 mm) cards and read its learning objectives on the back.",
        te: "ఐదు ప్రామాణిక కార్డులలో ఒకదానిని ఎంచుకుని, వెనుక ఉన్న అభ్యాస లక్ష్యాలను చదవండి.",
      },
    },
    {
      num: 2,
      status: "planned",
      icon: "headset",
      title: { en: "Present the card to Meta Quest 3", te: "కార్డును Meta Quest 3 కి చూపండి" },
      desc: {
        en: "Planned hardware flow: hold the card flat on a matte, evenly lit surface facing the passthrough camera.",
        te: "ప్రణాళికాబద్ధ ప్రక్రియ: మంచి వెలుతురులో కార్డును హెడ్‌సెట్ కెమెరాకు సమతలంగా చూపండి.",
      },
    },
    {
      num: 3,
      status: "planned",
      icon: "scan",
      title: { en: "Recognize the card identifier", te: "కార్డ్ ఐడెంటిఫైయర్‌ను గుర్తించడం" },
      desc: {
        en: "Planned on HP Victus: optical tracking resolves the replaceable marker zone to its unique Card ID (VC-001–VC-005). Provisional QR not yet Quest-validated.",
        te: "ప్రణాళికాబద్ధం: ట్రాకింగ్ విధానం ప్రత్యేక కార్డ్ ఐడిని గుర్తిస్తుంది. QR ఇంకా Quest 3 లో ధృవీకరించబడలేదు.",
      },
    },
    {
      num: 4,
      status: "planned",
      icon: "cube",
      title: { en: "Place the associated virtual model", te: "అనుబంధిత వర్చువల్ మోడల్‌ను ఉంచడం" },
      desc: {
        en: "Unity maps the Card ID to an optimized Blender 3D asset anchored cleanly above the physical card.",
        te: "Unity ఆ కార్డ్ ఐడికి తగిన Blender 3D మోడల్‌ను కార్డుపై స్థిరంగా ప్రదర్శిస్తుంది.",
      },
    },
    {
      num: 5,
      status: "done",
      icon: "pointer",
      title: { en: "Select an individual scientific component", te: "ఒక శాస్త్రీయ భాగాన్ని ఎంచుకోండి" },
      desc: {
        en: "Available now in browser concept demo (and planned in MR): click or tap any layer, bone, planet, chamber, or vent.",
        te: "బ్రౌజర్ డెమోలో ఇప్పుడు అందుబాటులో ఉంది: ఏదైనా పొర, ఎముక, గ్రహం, గది లేదా బిలాన్ని ఎంచుకోండి.",
      },
    },
    {
      num: 6,
      status: "done",
      icon: "spark",
      title: { en: "View its explanation and animation", te: "వివరణ మరియు యానిమేషన్ చూడండి" },
      desc: {
        en: "Read verified English or Telugu descriptions, observe simplified animations, and check common misconceptions.",
        te: "ధృవీకరించిన తెలుగు లేదా ఇంగ్లీష్ వివరణలు చదివి, యానిమేషన్ మరియు అపోహల నివారణ చూడండి.",
      },
    },
    {
      num: 7,
      status: "done",
      icon: "check",
      title: { en: "Complete an interactive assessment", te: "ఇంటరాక్టివ్ పరీక్ష పూర్తి చేయండి" },
      desc: {
        en: "Reinforce understanding with 100 verified questions (20 per module) featuring immediate explanations and score tracking.",
        te: "తక్షణ వివరణలతో కూడిన 100 ధృవీకరించిన ప్రశ్నల ద్వారా మీ అవగాహనను పరీక్షించుకోండి.",
      },
    },
  ],

  architectureNodes: [
    {
      id: "cards",
      lane: "physical",
      status: "done",
      title: { en: "Physical Cards", te: "భౌతిక కార్డులు" },
      subtitle: "VC-001 – VC-005 · 85.6 × 54 mm",
      detail: {
        en: "Five finalized double-sided printable cards with replaceable visual marker zones and provisional QR codes. Generated cleanly from SVG masters on MacBook.",
        te: "మార్చుకోగల మార్కర్ స్థలాలు మరియు తాత్కాలిక QR కోడ్‌లతో కూడిన ఐదు రెండు వైపుల ప్రింట్ కార్డులు.",
      },
    },
    {
      id: "content",
      lane: "mac",
      status: "done",
      title: { en: "Educational Data", te: "విద్యా డేటాబేస్" },
      subtitle: "LearningContent/ · 5 Modules · 100 Qs",
      detail: {
        en: "Schema-validated bilingual (EN/TE) JSON content using logical component IDs decoupled from engine internals, informed by OpenStax, USGS, NASA & Smithsonian GVP.",
        te: "OpenStax, USGS, NASA ఆధారిత తెలుగు/ఇంగ్లీష్ JSON పాఠ్యాంశాలు మరియు 100 ప్రశ్నల బ్యాంక్.",
      },
    },
    {
      id: "webdemo",
      lane: "mac",
      status: "done",
      title: { en: "Browser Concept Demo", te: "బ్రౌజర్ కాన్సెప్ట్ డెమో" },
      subtitle: "WebDemo/ · Three.js + SVG + Canvas",
      detail: {
        en: "Offline-ready static web experience: 3D Earth layers, interactive Skull/Heart/Solar/Volcano explorers, virtual card simulator, guided lessons, quiz, and presentation mode.",
        te: "ఇంటర్నెట్ లేకుండా నడిచే ఇంటరాక్టివ్ వెబ్ డెమో, 3D భూమి, కార్డ్ సిమ్యులేటర్ మరియు ప్రెజెంటేషన్ మోడ్.",
      },
    },
    {
      id: "recognition",
      lane: "victus",
      status: "planned",
      title: { en: "Card Recognition", te: "కార్డ్ గుర్తింపు" },
      subtitle: "Optical Target / QR · Pending Quest 3",
      detail: {
        en: "Owned by HP Victus: evaluate Quest 3 passthrough camera recognition across classroom lighting, distance, and occlusion scenarios. Not yet validated.",
        te: "HP Victus బాధ్యత: Quest 3 కెమెరా ద్వారా కార్డ్ గుర్తింపు పరీక్షలు ఇంకా జరగాలి.",
      },
    },
    {
      id: "blender",
      lane: "victus",
      status: "planned",
      title: { en: "Blender 3D Assets", te: "Blender 3D మోడల్స్" },
      subtitle: "BlenderAssets/ · Mesh Export",
      detail: {
        en: "High-craft separated 3D meshes mapped to logical component IDs (e.g., skull.mandible, earth.outer-core) for both Unity XR and optional web GLB previews.",
        te: "లాజికల్ భాగాల ఐడిలతో జతచేసే 3D మోడల్స్; Unity XR మరియు భవిష్యత్తు వెబ్ GLB కోసం.",
      },
    },
    {
      id: "unity",
      lane: "victus",
      status: "planned",
      title: { en: "Unity + Meta Quest 3", te: "Unity + Meta Quest 3" },
      subtitle: "UnityProject/ · OpenXR / MR",
      detail: {
        en: "Target Mixed Reality runtime: passthrough anchoring, hand/controller manipulation, cutaway layers, and in-headset bilingual info panels.",
        te: "టార్గెట్ మిక్స్‌డ్ రియాలిటీ యాప్: పాస్‌త్రూ, హ్యాండ్ ట్రాకింగ్, 3D పొరల పరిశీలన.",
      },
    },
    {
      id: "ai",
      lane: "future",
      status: "ready",
      title: { en: "Future AI Tutor (RAG)", te: "భవిష్యత్తు AI ట్యూటర్ (RAG)" },
      subtitle: "AIKnowledgeBase/ · 61 Docs · 75 FAQs",
      detail: {
        en: "Data corpus is prepared with doc_id, component_id, and source URLs. Live LLM retrieval service is NOT connected yet; zero API keys are stored.",
        te: "75 ధృవీకరించిన FAQ లతో డేటా సిద్ధంగా ఉంది. లైవ్ LLM ఇంకా అనుసంధానించబడలేదు; API కీలు లేవు.",
      },
    },
  ],

  projectStatus: [
    { area: "Branding & Visual Identity", status: "done", owner: "MacBook", note: "Logos, icon, banner & design guidelines." },
    { area: "Printable Card Deck (VC-001–VC-005)", status: "done", owner: "MacBook", note: "85.6 × 54 mm SVGs, PNGs, individual & A4 PDFs (provisional markers)." },
    { area: "Bilingual Educational Database (EN/TE)", status: "done", owner: "MacBook", note: "5 modules, logical IDs, citations, glossary, myths." },
    { area: "100-Question Assessment Bank", status: "done", owner: "MacBook", note: "20 verified items/module across 5 types; automated schema QA." },
    { area: "AI Knowledge Base (RAG-Ready Data)", status: "ready", owner: "MacBook", note: "61 docs + 75 bilingual FAQs. No live LLM service yet." },
    { area: "Web Experience 2.0 (Concept Demo)", status: "done", owner: "MacBook", note: "3D Earth, 5 explorers, card simulator, guided lessons, presentation mode." },
    { area: "Blender 3D Meshes & Unity XR App", status: "planned", owner: "HP Victus", note: "Separate system; not included in this repository branch yet." },
    { area: "Meta Quest 3 Card Tracking & QA", status: "planned", owner: "HP Victus", note: "Unvalidated. Checklists ready in Tests/Content/." },
  ],
};
