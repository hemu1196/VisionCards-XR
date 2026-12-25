/* VisionCards XR — Lightweight Interactive Browser Concept Demo */
(() => {
  const DATA = window.VCXR_DATA;
  if (!DATA) {
    document.body.innerHTML =
      '<p style="padding:2rem;font-family:sans-serif">Missing data/content.js. Run EducationalCards/scripts/sync_webdemo_data.py.</p>';
    return;
  }

  const state = {
    lang: "en",
    activeModule: "skull",
    activeInfoTab: "components",
    highlightComp: null,
    faqQuery: "",
    orbitAnimId: null,
    orbitPaused: false,
    orbitSpeed: 1,
    heartBpm: 72,
    earthLayer: "all",
    quiz: { items: [], idx: 0, score: 0, answered: false },
  };

  const escapeHtml = (str) =>
    String(str ?? "")
      .replaceAll("&", "&amp;")
      .replaceAll("<", "&lt;")
      .replaceAll(">", "&gt;")
      .replaceAll('"', "&quot;");

  /* -------------------- Cards Deck -------------------- */
  function renderCardDeck() {
    const grid = document.getElementById("card-grid");
    grid.innerHTML = DATA.registry.cards
      .map((card) => {
        const frontSrc = card.files.demo_front_svg;
        const backSrc = card.files.demo_back_svg;
        return `
        <article class="vc-card-item" data-module="${escapeHtml(card.module_id)}">
          <div class="vc-card-top">
            <span class="id-badge">${escapeHtml(card.card_id)}</span>
            <span class="cat-text">${escapeHtml(card.category)}</span>
          </div>
          <div class="flip-scene" role="button" tabindex="0" aria-label="Flip ${escapeHtml(card.title)} card">
            <div class="flip-inner">
              <div class="flip-face flip-front">
                <img src="${escapeHtml(frontSrc)}" alt="${escapeHtml(card.card_id)} ${escapeHtml(card.title)} front" loading="lazy" />
              </div>
              <div class="flip-face flip-back">
                <img src="${escapeHtml(backSrc)}" alt="${escapeHtml(card.card_id)} ${escapeHtml(card.title)} back" loading="lazy" />
              </div>
            </div>
          </div>
          <div class="vc-card-meta">
            <h3>${escapeHtml(card.title)}</h3>
            <div class="te-label">${escapeHtml(card.title_te)}</div>
          </div>
          <div class="vc-card-actions">
            <button type="button" class="btn-secondary btn-flip">Flip Front / Back</button>
            <button type="button" class="btn-primary btn-open-mod" data-open="${escapeHtml(card.module_id)}">Explore Module</button>
          </div>
        </article>`;
      })
      .join("");

    grid.querySelectorAll(".vc-card-item").forEach((el) => {
      const scene = el.querySelector(".flip-scene");
      const toggleFlip = () => scene.classList.toggle("flipped");
      scene.addEventListener("click", toggleFlip);
      scene.addEventListener("keydown", (e) => {
        if (e.key === "Enter" || e.key === " ") {
          e.preventDefault();
          toggleFlip();
        }
      });
      el.querySelector(".btn-flip").addEventListener("click", toggleFlip);
      el.querySelector(".btn-open-mod").addEventListener("click", () => {
        state.activeModule = el.dataset.module;
        state.highlightComp = null;
        state.faqQuery = "";
        renderExplorer();
        document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
      });
    });
  }

  /* -------------------- Module Tabs -------------------- */
  function renderModuleTabs() {
    const container = document.getElementById("module-tabs");
    container.innerHTML = DATA.registry.cards
      .map(
        (c) =>
          `<button type="button" role="tab" class="mod-tab ${state.activeModule === c.module_id ? "active" : ""}" data-mod="${escapeHtml(c.module_id)}">${escapeHtml(c.card_id)} · ${escapeHtml(c.module_id)}</button>`
      )
      .join("");

    container.querySelectorAll(".mod-tab").forEach((btn) => {
      btn.addEventListener("click", () => {
        state.activeModule = btn.dataset.mod;
        state.highlightComp = null;
        state.faqQuery = "";
        renderExplorer();
      });
    });
  }

  /* -------------------- Lightweight Animated Visualizers -------------------- */
  function stopOrbitLoop() {
    if (state.orbitAnimId !== null) {
      cancelAnimationFrame(state.orbitAnimId);
      state.orbitAnimId = null;
    }
  }

  function selectComponent(compId) {
    state.highlightComp = compId;
    state.activeInfoTab = "components";
    renderInfoTabs();
    renderInfoBody();
    const target = document.querySelector(`.info-item[data-comp="${compId}"]`);
    if (target) target.scrollIntoView({ behavior: "smooth", block: "nearest" });
  }

  function renderSkullStage(stage, controls, caption) {
    stage.innerHTML = `
      <svg viewBox="0 0 320 270" width="320" height="270" role="img" aria-label="Interactive Human Skull diagram">
        <circle cx="160" cy="134" r="108" fill="#EEF1F5" stroke="#CBD5E1" stroke-dasharray="4 4"/>
        <path d="M90,126 C84,56 116,24 160,24 C204,24 236,56 230,126 C228,146 218,162 208,170 L200,196 C198,208 188,210 180,210 L178,232 C175,240 168,244 160,244 C152,244 145,240 142,232 L140,210 C132,210 122,208 120,196 L112,170 C102,162 92,146 90,126 Z" fill="#FFFFFF" stroke="#2D3A4F" stroke-width="3.5"/>
        <path d="M106,82 Q124,74 138,82 Q150,72 160,79 Q170,72 182,82 Q196,74 214,82" fill="none" stroke="#64748B" stroke-width="2" stroke-dasharray="4 3"/>
        <ellipse cx="132" cy="126" rx="23" ry="20" fill="#1E293B"/>
        <ellipse cx="188" cy="126" rx="23" ry="20" fill="#1E293B"/>
        <path d="M160,144 L148,176 Q160,182 172,176 Z" fill="#2D3A4F"/>
        <rect x="132" y="191" width="56" height="19" rx="4" fill="#F8FAFC" stroke="#2D3A4F" stroke-width="2.2"/>
        <line x1="132" y1="200.5" x2="188" y2="200.5" stroke="#2D3A4F" stroke-width="1.8"/>
        <!-- Interactive Hotspot Pins -->
        ${[
          ["skull.cranium", 160, 42, "1"],
          ["skull.coronal-suture", 198, 78, "2"],
          ["skull.orbits", 132, 126, "3"],
          ["skull.nasal-cavity", 160, 165, "4"],
          ["skull.zygomatic-bone", 212, 146, "5"],
          ["skull.maxilla", 142, 189, "6"],
          ["skull.mandible", 160, 232, "7"],
        ]
          .map(
            ([id, cx, cy, label]) => `
            <g class="hotspot" data-comp="${id}">
              <circle cx="${cx}" cy="${cy}" r="11" fill="${state.highlightComp === id ? "#0E7C7B" : "#C46A2B"}" stroke="#fff" stroke-width="2"/>
              <text x="${cx}" y="${cy + 4}" text-anchor="middle" font-size="11" font-weight="700" fill="#fff" font-family="SF Mono, monospace">${label}</text>
            </g>`
          )
          .join("")}
      </svg>`;
    stage.querySelectorAll(".hotspot").forEach((g) => {
      g.addEventListener("click", () => {
        selectComponent(g.dataset.comp);
        renderSkullStage(stage, controls, caption);
      });
    });
    controls.innerHTML = `<span class="cat-text">Click numbered pins on the skull to highlight components.</span>`;
    caption.textContent = "Illustrative 2D anatomy preview (logical component IDs; awaiting Blender 3D mapping on HP Victus).";
  }

  function renderHeartStage(stage, controls, caption) {
    const dur = (60 / state.heartBpm).toFixed(2);
    stage.innerHTML = `
      <div class="heart-beating" style="--beat-dur:${dur}s">
        <svg viewBox="0 0 260 250" width="260" height="250" role="img" aria-label="Animated beating Human Heart">
          <circle cx="130" cy="126" r="102" fill="#FBF0F2" stroke="#E5C8D0" stroke-dasharray="4 4"/>
          <path d="M88,42 L88,96 L108,96 L108,42 Z" fill="#3B6E9C" stroke="#1E3A5F" stroke-width="2.5"/>
          <path d="M120,104 C118,54 154,32 176,50 C188,60 184,78 176,88 L162,78 C168,69 166,62 160,59 C151,54 138,66 138,104 Z" fill="#C0394D" stroke="#6E1D2B" stroke-width="2.5"/>
          <path d="M122,98 C122,76 150,70 182,74 L182,88 C156,84 136,86 136,102 Z" fill="#4B80AF" stroke="#1E3A5F" stroke-width="2.2"/>
          <path d="M130,96 C98,74 58,92 64,136 C68,180 112,212 138,226 C166,208 202,172 198,124 C194,92 158,78 130,96 Z" fill="#A63A50" stroke="#631C2A" stroke-width="3"/>
          <path d="M90,118 C92,108 114,108 118,124 L120,142 C102,146 88,136 90,118 Z" fill="#4B80AF" opacity="0.6" stroke="#FBF0F2" stroke-width="1.6"/>
          <path d="M92,150 C104,150 118,152 122,160 L128,196 C110,184 94,170 92,150 Z" fill="#3B6E9C" opacity="0.6" stroke="#FBF0F2" stroke-width="1.6"/>
          <path d="M144,120 C146,108 172,108 174,124 L172,142 C158,146 144,138 144,120 Z" fill="#D9576B" opacity="0.6" stroke="#FBF0F2" stroke-width="1.6"/>
          <path d="M142,152 C156,150 172,150 174,160 C172,180 158,196 142,206 Z" fill="#C74358" opacity="0.65" stroke="#FBF0F2" stroke-width="1.6"/>
          <path d="M134,108 Q130,148 150,186" fill="none" stroke="#FDE2E4" stroke-width="2.2" stroke-linecap="round"/>
        </svg>
      </div>`;
    controls.innerHTML = `
      <button type="button" class="ctrl-btn ${state.heartBpm === 72 ? "active" : ""}" data-bpm="72">Resting · 72 BPM</button>
      <button type="button" class="ctrl-btn ${state.heartBpm === 108 ? "active" : ""}" data-bpm="108">Brisk Walk · 108 BPM</button>
      <button type="button" class="ctrl-btn ${state.heartBpm === 148 ? "active" : ""}" data-bpm="148">Running · 148 BPM</button>`;
    controls.querySelectorAll("[data-bpm]").forEach((b) =>
      b.addEventListener("click", () => {
        state.heartBpm = Number(b.dataset.bpm);
        renderHeartStage(stage, controls, caption);
      })
    );
    caption.textContent = `Simulated CSS heartbeat rhythm (${state.heartBpm} BPM). Blue = oxygen-poor loop, crimson = oxygen-rich loop (diagram convention).`;
  }

  function renderEarthStage(stage, controls, caption) {
    const sel = state.earthLayer;
    const op = (layer) => (sel === "all" || sel === layer ? "1" : "0.26");
    const layerInfo = {
      all: "Click a layer button to isolate Earth's crust, mantle, outer core, or inner core.",
      crust: "Crust: 5–70 km thick · solid rocky shell supporting continents, oceans, and life.",
      mantle: "Mantle: ~2,890 km deep · ~84% of Earth's volume · hot solid rock creeping slowly.",
      "outer-core": "Outer Core: ~2,890–5,150 km · molten iron-nickel generating Earth's magnetic field.",
      "inner-core": "Inner Core: ~1,220 km radius · solid iron-nickel under crushing pressure (~5,400 °C).",
    };
    stage.innerHTML = `
      <svg viewBox="0 0 280 280" width="280" height="280" role="img" aria-label="Interactive Earth internal layers cutaway">
        <g class="earth-ring-spin">
          <circle cx="140" cy="140" r="126" fill="none" stroke="#93C5FD" stroke-width="1.5" stroke-dasharray="6 8"/>
        </g>
        <circle cx="140" cy="140" r="110" fill="#2B6CB0" stroke="#1A365D" stroke-width="2.5" opacity="${op("crust")}"/>
        <path d="M58,96 Q82,78 98,98 Q106,120 88,136 Q70,144 66,164 Q80,180 74,202 Q48,180 42,140 Q42,114 58,96 Z" fill="#4D8B6F" opacity="${op("crust")}"/>
        <!-- Cutaway Wedge -->
        <path d="M140,140 L140,30 A110,110 0 0,1 250,140 L238,140 A98,98 0 0,0 140,42 Z" fill="#475569" opacity="${op("crust")}"/>
        <path d="M140,140 L140,42 A98,98 0 0,1 238,140 Z" fill="#D97706" opacity="${op("mantle")}"/>
        <path d="M140,140 L140,68 A72,72 0 0,1 212,140 Z" fill="#B45309" opacity="${op("mantle")}"/>
        <path d="M140,140 L140,90 A50,50 0 0,1 190,140 Z" fill="#EAB308" opacity="${op("outer-core")}"/>
        <circle cx="140" cy="140" r="26" fill="#FEF08A" stroke="#CA8A04" stroke-width="2" opacity="${op("inner-core")}"/>
        <line x1="140" y1="30" x2="140" y2="140" stroke="#0F172A" stroke-width="2"/>
        <line x1="140" y1="140" x2="250" y2="140" stroke="#0F172A" stroke-width="2"/>
      </svg>`;
    controls.innerHTML = [
      ["all", "All Layers"],
      ["crust", "Crust"],
      ["mantle", "Mantle"],
      ["outer-core", "Outer Core"],
      ["inner-core", "Inner Core"],
    ]
      .map(
        ([key, label]) =>
          `<button type="button" class="ctrl-btn ${sel === key ? "active" : ""}" data-layer="${key}">${label}</button>`
      )
      .join("");
    controls.querySelectorAll("[data-layer]").forEach((b) =>
      b.addEventListener("click", () => {
        state.earthLayer = b.dataset.layer;
        renderEarthStage(stage, controls, caption);
        if (b.dataset.layer === "crust") selectComponent("earth.crust");
        if (b.dataset.layer === "mantle") selectComponent("earth.lower-mantle");
        if (b.dataset.layer === "outer-core") selectComponent("earth.outer-core");
        if (b.dataset.layer === "inner-core") selectComponent("earth.inner-core");
      })
    );
    caption.textContent = layerInfo[sel];
  }

  function renderSolarStage(stage, controls, caption) {
    stage.innerHTML = `<canvas id="solar-canvas" width="460" height="310" aria-label="Animated Solar System orbits"></canvas>`;
    const canvas = stage.querySelector("#solar-canvas");
    const ctx = canvas.getContext("2d");
    const planets = [
      { name: "Mercury", r: 28, size: 3.2, color: "#94A3B8", speed: 0.032, a: 0.4 },
      { name: "Venus", r: 44, size: 4.5, color: "#EAB308", speed: 0.022, a: 1.8 },
      { name: "Earth", r: 62, size: 5.4, color: "#3B82F6", speed: 0.017, a: 3.1 },
      { name: "Mars", r: 79, size: 4.1, color: "#EF4444", speed: 0.013, a: 4.9 },
      { name: "Jupiter", r: 108, size: 9.2, color: "#D9A066", speed: 0.0085, a: 0.9 },
      { name: "Saturn", r: 136, size: 7.4, color: "#E2C799", speed: 0.0062, a: 2.6, ring: true },
      { name: "Uranus", r: 162, size: 5.2, color: "#67E8F9", speed: 0.0044, a: 5.4 },
      { name: "Neptune", r: 184, size: 5.0, color: "#60A5FA", speed: 0.0033, a: 4.0 },
    ];
    const cx = canvas.width / 2;
    const cy = canvas.height / 2;

    function draw() {
      ctx.fillStyle = "#0F1F3D";
      ctx.fillRect(0, 0, canvas.width, canvas.height);

      // Subtle stars
      ctx.fillStyle = "rgba(255,255,255,0.65)";
      for (let i = 0; i < 28; i++) {
        const sx = (i * 73) % canvas.width;
        const sy = (i * 47) % canvas.height;
        ctx.fillRect(sx, sy, 1.4, 1.4);
      }

      // Asteroid belt dashed ellipse
      ctx.save();
      ctx.setLineDash([2, 5]);
      ctx.strokeStyle = "rgba(148,163,184,0.35)";
      ctx.beginPath();
      ctx.ellipse(cx, cy, 93, 62, 0, 0, Math.PI * 2);
      ctx.stroke();
      ctx.restore();

      // Orbits
      planets.forEach((p) => {
        ctx.strokeStyle = "rgba(148,163,184,0.22)";
        ctx.lineWidth = 1;
        ctx.beginPath();
        ctx.ellipse(cx, cy, p.r, p.r * 0.66, 0, 0, Math.PI * 2);
        ctx.stroke();
      });

      // Sun
      const glow = ctx.createRadialGradient(cx, cy, 4, cx, cy, 28);
      glow.addColorStop(0, "#FEF08A");
      glow.addColorStop(0.5, "#F59E0B");
      glow.addColorStop(1, "rgba(245,158,11,0)");
      ctx.fillStyle = glow;
      ctx.beginPath();
      ctx.arc(cx, cy, 28, 0, Math.PI * 2);
      ctx.fill();
      ctx.fillStyle = "#F59E0B";
      ctx.beginPath();
      ctx.arc(cx, cy, 13, 0, Math.PI * 2);
      ctx.fill();

      // Planets
      planets.forEach((p) => {
        if (!state.orbitPaused) p.a += p.speed * state.orbitSpeed;
        const x = cx + Math.cos(p.a) * p.r;
        const y = cy + Math.sin(p.a) * p.r * 0.66;
        if (p.ring) {
          ctx.save();
          ctx.translate(x, y);
          ctx.rotate(-0.3);
          ctx.strokeStyle = "rgba(240,223,188,0.85)";
          ctx.lineWidth = 2;
          ctx.beginPath();
          ctx.ellipse(0, 0, p.size * 1.9, p.size * 0.55, 0, 0, Math.PI * 2);
          ctx.stroke();
          ctx.restore();
        }
        ctx.fillStyle = p.color;
        ctx.beginPath();
        ctx.arc(x, y, p.size, 0, Math.PI * 2);
        ctx.fill();
      });
      state.orbitAnimId = requestAnimationFrame(draw);
    }

    stopOrbitLoop();
    draw();

    controls.innerHTML = `
      <button type="button" class="ctrl-btn" id="orbit-toggle">${state.orbitPaused ? "Play Orbits" : "Pause Orbits"}</button>
      <button type="button" class="ctrl-btn ${state.orbitSpeed === 0.5 ? "active" : ""}" data-spd="0.5">0.5×</button>
      <button type="button" class="ctrl-btn ${state.orbitSpeed === 1 ? "active" : ""}" data-spd="1">1×</button>
      <button type="button" class="ctrl-btn ${state.orbitSpeed === 2.2 ? "active" : ""}" data-spd="2.2">2.2×</button>`;
    controls.querySelector("#orbit-toggle").addEventListener("click", (e) => {
      state.orbitPaused = !state.orbitPaused;
      e.target.textContent = state.orbitPaused ? "Play Orbits" : "Pause Orbits";
    });
    controls.querySelectorAll("[data-spd]").forEach((b) =>
      b.addEventListener("click", () => {
        state.orbitSpeed = Number(b.dataset.spd);
        controls.querySelectorAll("[data-spd]").forEach((x) => x.classList.remove("active"));
        b.classList.add("active");
      })
    );
    caption.textContent = "Not-to-scale Canvas 2D orbital preview illustrating the Sun, 4 rocky planets, asteroid belt, and 4 giant planets.";
  }

  function renderVolcanoStage(stage, controls, caption) {
    stage.innerHTML = `
      <svg viewBox="0 0 320 270" width="320" height="270" role="img" aria-label="Animated Volcano cross-section">
        <rect x="8" y="8" width="304" height="254" rx="16" fill="#FBF4EC" stroke="#E8D5BF"/>
        <g class="ash-anim">
          <path d="M142,88 C118,74 108,46 132,38 C142,20 176,20 188,36 C214,32 230,52 214,70 C202,80 184,84 178,88 Z" fill="#64748B" opacity="0.72"/>
          <path d="M148,84 C138,66 144,46 164,46 C184,46 196,60 178,84 Z" fill="#94A3B8" opacity="0.6"/>
        </g>
        <path d="M28,220 L142,88 L178,88 L292,220 Z" fill="#6B5344" stroke="#3F2E24" stroke-width="2.5"/>
        <path d="M56,188 L146,120 L174,120 L264,188 L272,198 L48,198 Z" fill="#8D6E5A" opacity="0.65"/>
        <path d="M84,158 L150,104 L170,104 L236,158 L244,166 L76,166 Z" fill="#574235" opacity="0.7"/>
        <rect x="8" y="216" width="304" height="46" fill="#4B3B31"/>
        <g class="magma-pulse">
          <path d="M98,262 C92,228 122,206 160,206 C198,206 228,228 222,262 Z" fill="#DC2626"/>
          <path d="M116,262 C112,236 134,218 160,218 C186,218 208,236 204,262 Z" fill="#F59E0B"/>
          <polygon points="150,90 170,90 178,216 142,216" fill="#EA580C"/>
          <polygon points="155,90 165,90 170,216 150,216" fill="#FDE047" opacity="0.78"/>
          <path d="M170,164 L222,150 L228,159 L172,175 Z" fill="#EA580C"/>
          <path d="M142,88 L124,118 L108,136 L90,166 L100,172 L120,140 L136,120 L150,90 Z" fill="#F97316"/>
        </g>
        <ellipse cx="160" cy="89" rx="20" ry="6" fill="#B91C1C"/>
        <ellipse cx="160" cy="89" rx="13" ry="3.2" fill="#FEF08A"/>
        ${[
          ["volcano.ash-plume", 172, 46, "1"],
          ["volcano.crater", 160, 89, "2"],
          ["volcano.conduit", 160, 154, "3"],
          ["volcano.side-vent", 214, 156, "4"],
          ["volcano.magma-chamber", 160, 236, "5"],
        ]
          .map(
            ([id, cx, cy, label]) => `
            <g class="hotspot" data-comp="${id}">
              <circle cx="${cx}" cy="${cy}" r="11" fill="${state.highlightComp === id ? "#0E7C7B" : "#0F1F3D"}" stroke="#fff" stroke-width="2"/>
              <text x="${cx}" y="${cy + 4}" text-anchor="middle" font-size="11" font-weight="700" fill="#fff" font-family="SF Mono, monospace">${label}</text>
            </g>`
          )
          .join("")}
      </svg>`;
    stage.querySelectorAll(".hotspot").forEach((g) =>
      g.addEventListener("click", () => {
        selectComponent(g.dataset.comp);
        renderVolcanoStage(stage, controls, caption);
      })
    );
    controls.innerHTML = `<span class="cat-text">Click numbered pins (1–5) to inspect plume, crater, conduit, side vent, and magma chamber.</span>`;
    caption.textContent = "Animated CSS cutaway showing magma ascent, secondary vent, alternating strata, and rising ash plume.";
  }

  /* -------------------- Info Panel -------------------- */
  function renderInfoTabs() {
    document.querySelectorAll(".info-tab").forEach((t) => {
      t.classList.toggle("active", t.dataset.tab === state.activeInfoTab);
    });
  }

  function renderInfoBody() {
    const mod = DATA.modules[state.activeModule];
    const faqData = DATA.faqs[state.activeModule];
    const body = document.getElementById("info-body");
    const isTe = state.lang === "te";
    const cls = isTe ? "te-text" : "";

    if (state.activeInfoTab === "components") {
      body.innerHTML = mod.components
        .map(
          (c) => `
          <div class="info-item ${state.highlightComp === c.component_id ? "highlight" : ""}" data-comp="${escapeHtml(c.component_id)}">
            <h4>
              <span>${escapeHtml(isTe ? c.name_te : c.name)}</span>
              <span class="meta-id">${escapeHtml(c.component_id)}</span>
            </h4>
            <p class="${cls}">${escapeHtml(isTe ? c.description.te : c.description.en)}</p>
            <p class="${cls}" style="margin-top:4px;color:#0f1f3d"><strong>${isTe ? "పని:" : "Function:"}</strong> ${escapeHtml(isTe ? c.function.te : c.function.en)}</p>
          </div>`
        )
        .join("");
    } else if (state.activeInfoTab === "facts") {
      body.innerHTML =
        mod.important_facts
          .map(
            (f, i) => `
          <div class="info-item">
            <h4><span>${isTe ? "ముఖ్య వాస్తవం" : "Important Fact"} ${i + 1}</span></h4>
            <p class="${cls}">${escapeHtml(isTe ? f.te : f.en)}</p>
          </div>`
          )
          .join("") +
        mod.real_world_examples
          .map(
            (ex) => `
          <div class="info-item">
            <h4><span>${escapeHtml(ex.title)}</span><span class="meta-id">EXAMPLE</span></h4>
            <p class="${cls}">${escapeHtml(isTe ? ex.te : ex.en)}</p>
          </div>`
          )
          .join("");
    } else if (state.activeInfoTab === "myths") {
      body.innerHTML = mod.common_misconceptions
        .map(
          (m) => `
          <div class="info-item">
            <p style="margin-bottom:6px"><span class="myth-badge">MYTH</span> ${escapeHtml(m.myth)}</p>
            <p class="${cls}"><span class="fact-badge">FACT</span> ${escapeHtml(isTe ? m.correction_te : m.correction_en)}</p>
          </div>`
        )
        .join("");
    } else if (state.activeInfoTab === "glossary") {
      body.innerHTML = mod.glossary
        .map(
          (g) => `
          <div class="info-item">
            <h4><span>${escapeHtml(isTe ? g.term_te : g.term)}</span><span class="cat-text">${escapeHtml(isTe ? g.term : g.term_te)}</span></h4>
            <p class="${cls}">${escapeHtml(isTe ? g.definition_te : g.definition_en)}</p>
          </div>`
        )
        .join("");
    } else if (state.activeInfoTab === "faqs") {
      const q = state.faqQuery.trim().toLowerCase();
      const filtered = faqData.faqs.filter(
        (item) =>
          !q ||
          item.question_en.toLowerCase().includes(q) ||
          item.answer_en.toLowerCase().includes(q) ||
          item.question_te.toLowerCase().includes(q) ||
          item.answer_te.toLowerCase().includes(q)
      );
      body.innerHTML = `
        <p class="kb-note">Local keyword search over <strong>${faqData.total_faqs} verified FAQs</strong> in <code>AIKnowledgeBase/${escapeHtml(mod.module_id)}/faqs.json</code>. No live LLM is connected yet.</p>
        <input type="search" id="faq-search-input" class="faq-search" placeholder="${isTe ? "ప్రశ్నలను వెతకండి..." : "Search verified student questions..."}" value="${escapeHtml(state.faqQuery)}" />
        ${
          filtered.length
            ? filtered
                .map(
                  (fq) => `
              <div class="info-item">
                <h4 class="${cls}"><span>${escapeHtml(isTe ? fq.question_te : fq.question_en)}</span><span class="meta-id">${escapeHtml(fq.doc_id)}</span></h4>
                <p class="${cls}">${escapeHtml(isTe ? fq.answer_te : fq.answer_en)}</p>
              </div>`
                )
                .join("")
            : '<p class="cat-text">No matching FAQs found.</p>'
        }`;
      const input = body.querySelector("#faq-search-input");
      if (input) {
        input.addEventListener("input", (e) => {
          state.faqQuery = e.target.value;
          const pos = e.target.selectionStart;
          renderInfoBody();
          const newInput = document.getElementById("faq-search-input");
          if (newInput) {
            newInput.focus();
            newInput.setSelectionRange(pos, pos);
          }
        });
      }
    }
  }

  function renderExplorer() {
    renderModuleTabs();
    stopOrbitLoop();

    const mod = DATA.modules[state.activeModule];
    const isTe = state.lang === "te";
    document.getElementById("explorer-title").textContent = isTe
      ? `${mod.title} — ${mod.title_te}`
      : mod.title;
    document.getElementById("visual-card-id").textContent = mod.card_id;
    document.getElementById("visual-category").textContent = mod.category;
    const introEl = document.getElementById("module-intro");
    introEl.textContent = isTe ? mod.introduction.te : mod.introduction.en;
    introEl.classList.toggle("te-text", isTe);

    const stage = document.getElementById("visual-stage");
    const controls = document.getElementById("visual-controls");
    const caption = document.getElementById("visual-caption");

    if (mod.module_id === "skull") renderSkullStage(stage, controls, caption);
    else if (mod.module_id === "heart") renderHeartStage(stage, controls, caption);
    else if (mod.module_id === "earth") renderEarthStage(stage, controls, caption);
    else if (mod.module_id === "solar-system") renderSolarStage(stage, controls, caption);
    else if (mod.module_id === "volcano") renderVolcanoStage(stage, controls, caption);

    renderInfoTabs();
    renderInfoBody();
  }

  /* -------------------- Interactive Quiz -------------------- */
  function shuffle(arr) {
    const copy = arr.slice();
    for (let i = copy.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [copy[i], copy[j]] = [copy[j], copy[i]];
    }
    return copy;
  }

  function startQuiz() {
    const modKey = document.getElementById("quiz-module").value;
    const count = Number(document.getElementById("quiz-count").value);
    let pool = [];
    if (modKey === "all") {
      Object.values(DATA.questions).forEach((qb) => pool.push(...qb.questions));
    } else {
      pool = DATA.questions[modKey].questions.slice();
    }
    state.quiz = {
      items: shuffle(pool).slice(0, Math.min(count, pool.length)),
      idx: 0,
      score: 0,
      answered: false,
    };
    renderQuizQuestion();
  }

  function renderQuizQuestion() {
    const area = document.getElementById("quiz-area");
    const { items, idx, score } = state.quiz;
    if (idx >= items.length) {
      const pct = Math.round((score / items.length) * 100);
      area.innerHTML = `
        <div class="quiz-score">
          <h3>${score} / ${items.length} (${pct}%)</h3>
          <p style="margin-bottom:14px;color:#4a5b73">Quiz completed using verified VisionCards XR assessment items.</p>
          <button type="button" class="btn-primary" id="quiz-retry">Try Another Quiz</button>
        </div>`;
      area.querySelector("#quiz-retry").addEventListener("click", startQuiz);
      return;
    }

    const q = items[idx];
    area.innerHTML = `
      <div class="q-meta">
        <span class="id-badge">${escapeHtml(q.question_id)}</span>
        <span class="q-tag">Q ${idx + 1} of ${items.length}</span>
        <span class="q-tag">${escapeHtml(q.difficulty.toUpperCase())}</span>
        <span class="q-tag">${escapeHtml(q.question_type.replaceAll("_", " ").toUpperCase())}</span>
        ${q.related_component_id ? `<span class="q-tag">${escapeHtml(q.related_component_id)}</span>` : ""}
      </div>
      <p class="q-text">${escapeHtml(q.question)}</p>
      <div class="q-options">
        ${q.options
          .map((opt) => `<button type="button" class="q-opt" data-opt="${escapeHtml(opt)}">${escapeHtml(opt)}</button>`)
          .join("")}
      </div>
      <div id="q-feedback-slot"></div>`;

    area.querySelectorAll(".q-opt").forEach((btn) => {
      btn.addEventListener("click", () => {
        if (state.quiz.answered) return;
        state.quiz.answered = true;
        const chosen = btn.dataset.opt;
        const correct = chosen === q.correct_answer;
        if (correct) state.quiz.score += 1;

        area.querySelectorAll(".q-opt").forEach((b) => {
          b.disabled = true;
          if (b.dataset.opt === q.correct_answer) b.classList.add("correct");
          else if (b === btn && !correct) b.classList.add("wrong");
        });

        area.querySelector("#q-feedback-slot").innerHTML = `
          <div class="q-feedback">
            <strong>${correct ? "Correct!" : `Not quite — Answer: ${escapeHtml(q.correct_answer)}`}</strong>
            <p style="margin-top:4px">${escapeHtml(q.explanation)}</p>
            <p style="margin-top:4px;font-size:12px;color:#64748b">Source: ${escapeHtml(q.reference_source)}</p>
          </div>
          <button type="button" class="btn-primary" id="q-next">${idx + 1 < items.length ? "Next Question →" : "View Score"}</button>`;
        area.querySelector("#q-next").addEventListener("click", () => {
          state.quiz.idx += 1;
          state.quiz.answered = false;
          renderQuizQuestion();
        });
      });
    });
  }

  /* -------------------- Wire Global Controls -------------------- */
  document.querySelectorAll(".lang-btn").forEach((btn) => {
    btn.addEventListener("click", () => {
      state.lang = btn.dataset.lang;
      document.querySelectorAll(".lang-btn").forEach((b) => b.classList.toggle("active", b === btn));
      renderExplorer();
    });
  });

  document.querySelectorAll(".info-tab").forEach((btn) => {
    btn.addEventListener("click", () => {
      state.activeInfoTab = btn.dataset.tab;
      renderInfoTabs();
      renderInfoBody();
    });
  });

  document.getElementById("quiz-start").addEventListener("click", startQuiz);

  // Initial render
  renderCardDeck();
  renderExplorer();
})();
