/* Interactive Physical Card Simulator (Browser Simulation Only — Not Quest 3 Tracking) */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.cardSimulator = (() => {
  let scanningTimer = null;
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");

  function triggerSimulation(moduleId, state) {
    const t = window.VCXR_I18N.t;
    const mat = document.getElementById("scanner-mat");
    const cfg = window.VCXR_CONFIG.displayOrder.find((m) => m.module_id === moduleId);
    if (!cfg) return;
    if (scanningTimer) clearTimeout(scanningTimer);

    window.VCXR_STATE.set({ simCardId: cfg.card_id }, "sim-only");
    mat.innerHTML = `
      <span class="status-chip status-planned">${esc(t(state.lang, "simBanner"))}</span>
      <div class="scan-line" aria-hidden="true"></div>
      <p class="mono" style="font-size:13px;color:var(--teal);font-weight:700">${esc(t(state.lang, "scanningLabel"))}</p>
      <p style="font-size:12.5px;color:var(--ink-muted)">Reading provisional payload: <code>VCXR|v1|${esc(cfg.card_id)}|${esc(cfg.module_id)}</code></p>`;

    scanningTimer = setTimeout(() => {
      const mod = window.VCXR_DATA.modules[moduleId];
      const card = window.VCXR_DATA.registry.cards.find((c) => c.module_id === moduleId);
      const isTe = state.lang === "te";
      mat.innerHTML = `
        <span class="status-chip status-ready">SIMULATED MATCH (BROWSER DEMO)</span>
        <img src="${esc(card.files.demo_front_svg)}" alt="${esc(cfg.card_id)} simulated card" style="max-width:260px;border-radius:10px;border:1px solid var(--border)" />
        <div>
          <h3 class="editorial" style="font-size:1.4rem">${esc(cfg.creativeTitle[state.lang])}</h3>
          <p style="font-size:13px;color:var(--ink-muted);margin-top:2px">${esc(cfg.card_id)} · ${esc(cfg.scientificTitle[state.lang])} · ${mod.components.length} logical components</p>
        </div>
        <p style="font-size:12px;color:var(--warn);max-width:380px">${esc(t(state.lang, "simLoadedNote"))}</p>
        <div style="display:flex;gap:8px;flex-wrap:wrap;justify-content:center">
          <button type="button" class="btn btn-primary btn-sm" id="sim-open-explorer">${esc(t(state.lang, "exploreWorld"))} →</button>
          <button type="button" class="btn btn-secondary btn-sm" id="sim-reset">${esc(t(state.lang, "reset"))}</button>
        </div>`;
      mat.querySelector("#sim-open-explorer").addEventListener("click", () => {
        window.VCXR_STATE.set({ activeModule: moduleId, selectedComponent: null }, "module");
        document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
      });
      mat.querySelector("#sim-reset").addEventListener("click", () => {
        window.VCXR_STATE.set({ simCardId: null }, "sim");
      });
    }, 650);
  }

  function render(state) {
    const t = window.VCXR_I18N.t;
    const desk = document.getElementById("desk-cards");
    desk.innerHTML = window.VCXR_CONFIG.displayOrder
      .map((cfg) => {
        const card = window.VCXR_DATA.registry.cards.find((c) => c.module_id === cfg.module_id);
        return `
        <div class="desk-card ${state.simCardId === cfg.card_id ? "selected" : ""}" draggable="true" data-drag-mod="${cfg.module_id}">
          <img src="${esc(card.files.demo_front_svg)}" alt="${esc(cfg.card_id)} ${esc(cfg.scientificTitle.en)}" loading="lazy" />
          <div style="display:flex;justify-content:space-between;align-items:center;gap:4px">
            <span class="desk-card-title">${esc(cfg.creativeTitle[state.lang])}</span>
            <span class="id-chip" style="font-size:9.5px">${esc(cfg.card_id)}</span>
          </div>
          <button type="button" class="btn btn-secondary btn-sm" data-pick-mod="${cfg.module_id}">${esc(t(state.lang, "selectCard"))}</button>
        </div>`;
      })
      .join("");

    desk.querySelectorAll("[data-pick-mod]").forEach((btn) =>
      btn.addEventListener("click", () => triggerSimulation(btn.dataset.pickMod, state))
    );
    desk.querySelectorAll("[data-drag-mod]").forEach((el) => {
      el.addEventListener("dragstart", (e) => {
        e.dataTransfer.setData("text/plain", el.dataset.dragMod);
        e.dataTransfer.effectAllowed = "copy";
      });
    });

    const mat = document.getElementById("scanner-mat");
    if (!state.simCardId) {
      mat.innerHTML = `
        <svg viewBox="0 0 120 120" width="84" height="84" aria-hidden="true">
          <rect x="14" y="14" width="92" height="92" rx="10" fill="none" stroke="var(--border-strong)" stroke-width="2" stroke-dasharray="6 4"/>
          <path d="M24,42 L24,24 L42,24" fill="none" stroke="var(--teal)" stroke-width="3"/>
          <path d="M96,42 L96,24 L78,24" fill="none" stroke="var(--teal)" stroke-width="3"/>
          <path d="M24,78 L24,96 L42,96" fill="none" stroke="var(--teal)" stroke-width="3"/>
          <path d="M96,78 L96,96 L78,96" fill="none" stroke="var(--teal)" stroke-width="3"/>
        </svg>
        <p style="font-weight:600;color:var(--ink)">${esc(t(state.lang, "dropHint"))}</p>
        <p style="font-size:12.5px;color:var(--ink-muted)">Keyboard &amp; touch friendly · No webcam required</p>`;
    }

    mat.ondragover = (e) => {
      e.preventDefault();
      mat.classList.add("drag-over");
    };
    mat.ondragleave = () => mat.classList.remove("drag-over");
    mat.ondrop = (e) => {
      e.preventDefault();
      mat.classList.remove("drag-over");
      const modId = e.dataTransfer.getData("text/plain");
      if (modId && window.VCXR_DATA.modules[modId]) {
        triggerSimulation(modId, state);
      }
    };
  }

  return { render };
})();
