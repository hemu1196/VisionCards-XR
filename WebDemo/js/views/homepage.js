/* Homepage Sections: Hero Switcher, Varied Five Scientific Worlds, 7-Step Workflow, Architecture, Status */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.homepage = (() => {
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");

  function statusChip(status, lang) {
    const t = window.VCXR_I18N.t;
    if (status === "done") return `<span class="status-chip status-done">${esc(t(lang, "statusDone"))}</span>`;
    if (status === "ready") return `<span class="status-chip status-ready">${esc(t(lang, "statusReady"))}</span>`;
    return `<span class="status-chip status-planned">${esc(t(lang, "statusPlanned"))}</span>`;
  }

  function cardFileFor(moduleId, side = "front") {
    const card = window.VCXR_DATA.registry.cards.find((c) => c.module_id === moduleId);
    return card ? card.files[`demo_${side}_svg`] : "";
  }

  function miniPreviewSvg(moduleId) {
    if (moduleId === "earth") {
      return `<svg viewBox="0 0 180 180" width="170" height="170" aria-hidden="true">
        <circle cx="90" cy="90" r="76" fill="#2563a8" stroke="#1e3a5f" stroke-width="2"/>
        <path d="M38,68 Q56,52 70,68 Q78,88 58,104 Q44,114 42,132 Q22,110 24,84 Z" fill="#3f8262"/>
        <path d="M90,90 L90,14 A76,76 0 0,1 166,90 Z" fill="#c2410c"/>
        <path d="M90,90 L90,42 A48,48 0 0,1 138,90 Z" fill="#eab308"/>
        <circle cx="90" cy="90" r="22" fill="#fef08a"/>
        <line x1="90" y1="14" x2="90" y2="90" stroke="#0f172a" stroke-width="2"/>
        <line x1="90" y1="90" x2="166" y2="90" stroke="#0f172a" stroke-width="2"/>
      </svg>`;
    }
    if (moduleId === "skull") {
      return `<svg viewBox="0 0 180 180" width="166" height="166" aria-hidden="true">
        <path d="M46,84 C42,36 66,18 90,18 C114,18 138,36 134,84 C132,96 126,108 118,116 L112,136 L108,154 L72,154 L68,136 L62,116 C54,108 48,96 46,84 Z" fill="#f8fafc" stroke="#2d3a4f" stroke-width="2.6"/>
        <path d="M56,56 Q72,48 90,54 Q108,48 124,56" fill="none" stroke="#64748b" stroke-width="1.6" stroke-dasharray="3 2"/>
        <ellipse cx="72" cy="88" rx="15" ry="13" fill="#1e293b"/>
        <ellipse cx="108" cy="88" rx="15" ry="13" fill="#1e293b"/>
        <path d="M90,102 L82,120 Q90,124 98,120 Z" fill="#2d3a4f"/>
        <rect x="70" y="128" width="40" height="13" rx="3" fill="#fff" stroke="#2d3a4f" stroke-width="1.8"/>
      </svg>`;
    }
    if (moduleId === "solar-system") {
      return `<svg viewBox="0 0 180 180" width="170" height="170" aria-hidden="true">
        <rect width="180" height="180" rx="14" fill="#0b172a"/>
        <ellipse cx="90" cy="90" rx="30" ry="20" fill="none" stroke="#36547e"/>
        <ellipse cx="90" cy="90" rx="50" ry="33" fill="none" stroke="#36547e"/>
        <ellipse cx="90" cy="90" rx="72" ry="47" fill="none" stroke="#36547e"/>
        <circle cx="90" cy="90" r="14" fill="#f59e0b"/>
        <circle cx="118" cy="84" r="3.5" fill="#94a3b8"/>
        <circle cx="48" cy="70" r="5" fill="#3b82f6"/>
        <circle cx="156" cy="72" r="8" fill="#d9a066"/>
        <g transform="translate(36,120) rotate(-18)"><ellipse rx="14" ry="4" fill="none" stroke="#e2c799" stroke-width="2"/><circle r="6.5" fill="#d4b47b"/></g>
      </svg>`;
    }
    if (moduleId === "heart") {
      return `<svg viewBox="0 0 180 180" width="166" height="166" aria-hidden="true">
        <path d="M62,34 L62,74 L78,74 L78,34 Z" fill="#3b6e9c"/>
        <path d="M84,78 C82,42 110,24 128,38 C138,46 134,62 126,70 L114,60 C118,54 116,46 108,46 C98,46 96,56 96,78 Z" fill="#c0394d"/>
        <path d="M90,74 C66,58 38,70 42,102 C46,134 78,156 96,164 C118,152 142,126 138,94 C136,72 110,60 90,74 Z" fill="#a63a50"/>
        <path d="M62,92 C66,82 82,84 84,96 L84,112 C70,114 60,106 62,92 Z" fill="#4b80af" opacity="0.65"/>
        <path d="M98,94 C102,84 120,84 122,96 L120,112 C108,114 98,108 98,94 Z" fill="#d9576b" opacity="0.65"/>
      </svg>`;
    }
    return `<svg viewBox="0 0 180 180" width="170" height="170" aria-hidden="true">
      <rect width="180" height="180" rx="14" fill="#fbf4ec"/>
      <path d="M78,62 C64,50 60,30 78,26 C86,14 108,14 114,26 C132,24 138,40 124,52 C116,58 106,60 102,62 Z" fill="#64748b" opacity="0.72"/>
      <path d="M22,146 L78,62 L102,62 L158,146 Z" fill="#6b5344"/>
      <rect x="0" y="142" width="180" height="38" fill="#4b3b31"/>
      <path d="M58,180 C54,152 72,138 90,138 C108,138 126,152 122,180 Z" fill="#dc2626"/>
      <polygon points="84,64 96,64 100,144 80,144" fill="#ea580c"/>
      <path d="M78,62 L64,86 L46,112 L54,116 L72,92 L84,64 Z" fill="#f97316"/>
    </svg>`;
  }

  function renderHero(state) {
    const t = window.VCXR_I18N.t;
    const cfg = window.VCXR_CONFIG;
    const active = cfg.displayOrder.find((m) => m.module_id === state.heroModule) || cfg.displayOrder[0];

    const switcher = document.getElementById("hero-switcher");
    switcher.innerHTML = cfg.displayOrder
      .map(
        (m) => `
        <button type="button" class="hero-topic-btn ${m.module_id === active.module_id ? "active" : ""}" data-hero-mod="${m.module_id}" aria-pressed="${m.module_id === active.module_id}">
          <span class="swatch" style="background:${m.accent}"></span>
          <span>${esc(m.creativeTitle[state.lang])}</span>
        </button>`
      )
      .join("");
    switcher.querySelectorAll("[data-hero-mod]").forEach((btn) =>
      btn.addEventListener("click", () => window.VCXR_STATE.set({ heroModule: btn.dataset.heroMod }, "hero"))
    );

    const showcase = document.getElementById("hero-showcase");
    showcase.innerHTML = `
      <div class="hero-showcase-head">
        <span class="id-chip">${esc(active.card_id)}</span>
        <span class="status-chip status-ready">${esc(t(state.lang, "heroSimBadge"))}</span>
      </div>
      <div class="hero-showcase-stage">
        <div class="hero-card-preview">
          <img src="${esc(cardFileFor(active.module_id, "front"))}" alt="${esc(active.card_id)} ${esc(active.scientificTitle.en)} card" />
        </div>
        <div class="hero-model-preview" style="border-top:3px solid ${active.accent}">
          ${miniPreviewSvg(active.module_id)}
        </div>
      </div>
      <div class="hero-showcase-foot">
        <div>
          <h3>${esc(active.creativeTitle[state.lang])}</h3>
          <div class="sub">${esc(active.scientificTitle[state.lang])} · ${esc(active.domain[state.lang])}</div>
        </div>
        <button type="button" class="btn btn-primary btn-sm" id="hero-open-explorer">${esc(t(state.lang, "exploreWorld"))} →</button>
      </div>`;
    showcase.querySelector("#hero-open-explorer").addEventListener("click", () => {
      window.VCXR_STATE.set({ activeModule: active.module_id, selectedComponent: null }, "module");
      document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
    });
  }

  function renderWorlds(state) {
    const t = window.VCXR_I18N.t;
    const container = document.getElementById("worlds-layout");
    container.innerHTML = window.VCXR_CONFIG.displayOrder
      .map((item) => {
        const modData = window.VCXR_DATA.modules[item.module_id];
        const obj = modData.learning_objectives[0][state.lang];
        const layoutClass =
          item.layout === "featured"
            ? "world-tile world-featured"
            : item.layout === "editorial-wide"
            ? "world-tile world-wide"
            : "world-tile world-half";
        return `
        <article class="${layoutClass}" style="--accent-color:${item.accent}">
          <div class="world-media">
            <span class="world-rank">0${item.rank} · ${esc(item.card_id)}</span>
            ${
              item.layout === "featured" || item.layout === "editorial-wide"
                ? `<div style="display:flex;flex-wrap:wrap;gap:14px;align-items:center;justify-content:center">
                    <img class="card-thumb" style="width:240px" src="${esc(cardFileFor(item.module_id, "front"))}" alt="${esc(item.card_id)} ${esc(item.scientificTitle.en)}" loading="lazy"/>
                    ${miniPreviewSvg(item.module_id)}
                   </div>`
                : `<img class="card-thumb" src="${esc(cardFileFor(item.module_id, "front"))}" alt="${esc(item.card_id)} ${esc(item.scientificTitle.en)}" loading="lazy"/>`
            }
          </div>
          <div class="world-body">
            <div class="world-meta">
              <span class="id-chip">${esc(item.card_id)}</span>
              <span>${esc(item.domain[state.lang])}</span>
              <span class="mono" style="margin-left:auto;color:var(--ink-muted)">${esc(item.modeLabel[state.lang])}</span>
            </div>
            <h3>${esc(item.creativeTitle[state.lang])}</h3>
            <div class="world-sci-title">${esc(item.scientificTitle[state.lang])}</div>
            <p>${esc(item.tagline[state.lang])}</p>
            <div class="world-obj">${esc(obj)}</div>
            <div class="world-actions">
              <button type="button" class="btn btn-primary btn-sm" data-open-mod="${item.module_id}">${esc(t(state.lang, "exploreWorld"))} →</button>
              <button type="button" class="btn btn-secondary btn-sm" data-guide-mod="${item.module_id}">${esc(t(state.lang, "startGuided"))}</button>
            </div>
          </div>
        </article>`;
      })
      .join("");

    container.querySelectorAll("[data-open-mod]").forEach((b) =>
      b.addEventListener("click", () => {
        window.VCXR_STATE.set({ activeModule: b.dataset.openMod, selectedComponent: null }, "module");
        document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
      })
    );
    container.querySelectorAll("[data-guide-mod]").forEach((b) =>
      b.addEventListener("click", () => {
        window.VCXR_STATE.set({ guidedModule: b.dataset.guideMod, guidedStep: 0 }, "guided");
        document.getElementById("guided").scrollIntoView({ behavior: "smooth" });
      })
    );
  }

  function workflowVisualSvg(stepNum) {
    const visuals = {
      1: `<svg viewBox="0 0 240 150" width="240" height="150"><rect x="44" y="22" width="152" height="96" rx="10" fill="#ffffff" stroke="#0f1f3d" stroke-width="2.5"/><rect x="44" y="22" width="152" height="12" rx="3" fill="#2b6cb0"/><rect x="132" y="46" width="52" height="52" rx="5" fill="#eaf2fa" stroke="#2b6cb0" stroke-dasharray="4 3"/><text x="90" y="72" text-anchor="middle" font-family="SF Mono, monospace" font-size="11" font-weight="700" fill="#0f1f3d">VC-003</text><text x="120" y="138" text-anchor="middle" font-family="Avenir Next, sans-serif" font-size="11" fill="var(--ink-muted)">ISO ID-1 · 85.6 × 54 mm</text></svg>`,
      2: `<svg viewBox="0 0 240 150" width="240" height="150"><rect x="64" y="26" width="112" height="44" rx="18" fill="#1e293b" stroke="#0e7c7b" stroke-width="2"/><circle cx="96" cy="48" r="8" fill="#334155"/><circle cx="144" cy="48" r="8" fill="#334155"/><line x1="96" y1="58" x2="72" y2="112" stroke="#0e7c7b" stroke-dasharray="4 3" stroke-width="1.5"/><line x1="144" y1="58" x2="168" y2="112" stroke="#0e7c7b" stroke-dasharray="4 3" stroke-width="1.5"/><rect x="64" y="112" width="112" height="18" rx="4" fill="#cbd5e1" stroke="#475569"/></svg>`,
      3: `<svg viewBox="0 0 240 150" width="240" height="150"><rect x="68" y="24" width="104" height="104" rx="8" fill="none" stroke="#b45309" stroke-width="2" stroke-dasharray="6 4"/><rect x="86" y="42" width="68" height="68" rx="6" fill="#fcf1e3" stroke="#b45309"/><text x="120" y="79" text-anchor="middle" font-family="SF Mono, monospace" font-size="13" font-weight="700" fill="#92400e">VC-003</text><line x1="68" y1="76" x2="172" y2="76" stroke="#0e7c7b" stroke-width="2.5"/></svg>`,
      4: `<svg viewBox="0 0 240 150" width="240" height="150"><polygon points="120,122 192,98 120,74 48,98" fill="#d9e2ec" stroke="#475569"/><circle cx="120" cy="56" r="30" fill="#2563a8"/><path d="M120,56 L120,26 A30,30 0 0,1 150,56 Z" fill="#c2410c"/><circle cx="120" cy="56" r="10" fill="#fef08a"/></svg>`,
      5: `<svg viewBox="0 0 240 150" width="240" height="150"><circle cx="120" cy="75" r="48" fill="#2563a8"/><path d="M120,75 L120,27 A48,48 0 0,1 168,75 Z" fill="#c2410c"/><circle cx="120" cy="75" r="16" fill="#fef08a" stroke="#0e7c7b" stroke-width="3"/><circle cx="120" cy="75" r="5" fill="#0e7c7b"/></svg>`,
      6: `<svg viewBox="0 0 240 150" width="240" height="150"><rect x="34" y="28" width="172" height="94" rx="10" fill="#ffffff" stroke="#0e7c7b" stroke-width="2"/><rect x="48" y="46" width="84" height="10" rx="4" fill="#0f1f3d"/><rect x="48" y="66" width="144" height="7" rx="3" fill="#94a3b8"/><rect x="48" y="80" width="128" height="7" rx="3" fill="#cbd5e1"/><rect x="48" y="96" width="66" height="12" rx="4" fill="#e3f1f0"/></svg>`,
      7: `<svg viewBox="0 0 240 150" width="240" height="150"><rect x="44" y="24" width="152" height="102" rx="10" fill="#e4f3e8" stroke="#166534" stroke-width="2"/><circle cx="120" cy="64" r="22" fill="#166534"/><polyline points="110,64 117,71 131,56" fill="none" stroke="#fff" stroke-width="3.5" stroke-linecap="round"/><text x="120" y="108" text-anchor="middle" font-family="SF Mono, monospace" font-size="12" font-weight="700" fill="#166534">100 Verified Questions</text></svg>`,
    };
    return visuals[stepNum] || visuals[1];
  }

  function renderWorkflow(state) {
    const t = window.VCXR_I18N.t;
    const steps = window.VCXR_CONFIG.workflowSteps;
    const idx = Math.max(0, Math.min(steps.length - 1, state.workflowStep));
    const cur = steps[idx];

    const listEl = document.getElementById("workflow-list");
    listEl.innerHTML = steps
      .map(
        (s, i) => `
        <button type="button" class="wf-item ${i === idx ? "active" : ""}" data-wf="${i}">
          <span class="wf-num">${s.num}</span>
          <span class="wf-title">${esc(s.title[state.lang])}</span>
          ${statusChip(s.status, state.lang)}
        </button>`
      )
      .join("");
    listEl.querySelectorAll("[data-wf]").forEach((b) =>
      b.addEventListener("click", () => window.VCXR_STATE.set({ workflowStep: Number(b.dataset.wf) }, "workflow"))
    );

    const stageEl = document.getElementById("workflow-stage");
    stageEl.innerHTML = `
      <div style="display:flex;justify-content:space-between;align-items:center;gap:10px;flex-wrap:wrap">
        <span class="mono" style="font-size:12px;font-weight:700;color:var(--teal)">STEP ${cur.num} OF ${steps.length}</span>
        ${statusChip(cur.status, state.lang)}
      </div>
      <h3 class="editorial" style="font-size:1.45rem;margin-top:8px">${esc(cur.title[state.lang])}</h3>
      <div class="wf-visual-box">${workflowVisualSvg(cur.num)}</div>
      <p style="font-size:14.8px;color:var(--ink-secondary);margin-bottom:16px">${esc(cur.desc[state.lang])}</p>
      <div class="wf-stage-nav">
        <button type="button" class="btn btn-secondary btn-sm" id="wf-prev" ${idx === 0 ? "disabled" : ""}>← ${esc(t(state.lang, "prev"))}</button>
        <span class="mono" style="font-size:11.5px;color:var(--ink-muted)">${idx + 1} / ${steps.length}</span>
        <button type="button" class="btn btn-primary btn-sm" id="wf-next" ${idx === steps.length - 1 ? "disabled" : ""}>${esc(t(state.lang, "next"))} →</button>
      </div>`;
    stageEl.querySelector("#wf-prev").addEventListener("click", () => {
      if (idx > 0) window.VCXR_STATE.set({ workflowStep: idx - 1 }, "workflow");
    });
    stageEl.querySelector("#wf-next").addEventListener("click", () => {
      if (idx < steps.length - 1) window.VCXR_STATE.set({ workflowStep: idx + 1 }, "workflow");
    });
  }

  function renderArchitecture(state) {
    const nodes = window.VCXR_CONFIG.architectureNodes;
    const selected = nodes.find((n) => n.id === state.archSelected) || nodes[0];

    const lanesEl = document.getElementById("arch-lanes");
    lanesEl.innerHTML = nodes
      .map(
        (n) => `
        <button type="button" class="arch-node ${n.id === selected.id ? "active" : ""}" data-arch="${n.id}">
          <div style="display:flex;justify-content:space-between;align-items:center;gap:8px;width:100%">
            <strong style="font-size:14px">${esc(n.title[state.lang])}</strong>
            ${statusChip(n.status, state.lang)}
          </div>
          <span class="mono" style="font-size:11px;color:var(--ink-muted)">${esc(n.subtitle)}</span>
        </button>`
      )
      .join("");
    lanesEl.querySelectorAll("[data-arch]").forEach((b) =>
      b.addEventListener("click", () => window.VCXR_STATE.set({ archSelected: b.dataset.arch }, "arch"))
    );

    const detailEl = document.getElementById("arch-detail");
    detailEl.innerHTML = `
      <span class="kicker">${esc(selected.lane.toUpperCase())} LAYER</span>
      <h3 class="editorial" style="font-size:1.5rem;margin-bottom:8px">${esc(selected.title[state.lang])}</h3>
      <div style="margin-bottom:12px">${statusChip(selected.status, state.lang)}</div>
      <p class="mono" style="font-size:12px;color:var(--ink-muted);margin-bottom:12px">${esc(selected.subtitle)}</p>
      <p style="font-size:14.5px;color:var(--ink-secondary)">${esc(selected.detail[state.lang])}</p>`;
  }

  function renderStatus(state) {
    const tbody = document.getElementById("status-tbody");
    tbody.innerHTML = window.VCXR_CONFIG.projectStatus
      .map(
        (row) => `
        <tr>
          <td><strong>${esc(row.area)}</strong></td>
          <td>${statusChip(row.status, state.lang)}</td>
          <td><span class="mono" style="font-size:12px">${esc(row.owner)}</span></td>
          <td style="color:var(--ink-secondary)">${esc(row.note)}</td>
        </tr>`
      )
      .join("");
  }

  return { renderHero, renderWorlds, renderWorkflow, renderArchitecture, renderStatus };
})();
