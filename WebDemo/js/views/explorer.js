/* Dedicated 3-Pane Module Explorer (Desktop) / Stacked Touch Layout (Mobile) */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.explorer = (() => {
  let activeViz = null;
  let speaking = false;
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");

  function stopSpeech() {
    if ("speechSynthesis" in window) window.speechSynthesis.cancel();
    speaking = false;
  }

  function renderDetails(state) {
    const t = window.VCXR_I18N.t;
    const isTe = state.lang === "te";
    const mod = window.VCXR_DATA.modules[state.activeModule];
    const comp = mod.components.find((c) => c.component_id === state.selectedComponent) || null;
    const body = document.getElementById("explorer-detail-body");
    const cls = isTe ? "te-text" : "";

    if (state.explorerTab === "explain") {
      if (comp) {
        body.innerHTML = `
          <div class="detail-card">
            <span class="mono" style="font-size:10.5px;color:var(--teal);font-weight:700">${esc(comp.component_id)}</span>
            <h4 class="${cls}" style="font-size:16px;margin:4px 0 6px">${esc(isTe ? comp.name_te : comp.name)}</h4>
            <p class="${cls}">${esc(isTe ? comp.description.te : comp.description.en)}</p>
            <p class="${cls}" style="margin-top:8px;color:var(--ink)"><strong>${isTe ? "పని:" : "Function:"}</strong> ${esc(isTe ? comp.function.te : comp.function.en)}</p>
          </div>
          <div style="display:flex;gap:7px;flex-wrap:wrap;margin-top:6px">
            <button type="button" class="btn btn-secondary btn-sm" id="btn-read-aloud">${esc(speaking ? t(state.lang, "stopReading") : t(state.lang, "readAloud"))}</button>
            <button type="button" class="btn btn-ghost btn-sm" id="btn-clear-comp">${esc(t(state.lang, "explorerOverview"))}</button>
          </div>
          <div id="voice-fallback-slot"></div>`;
        body.querySelector("#btn-clear-comp").addEventListener("click", () => {
          window.VCXR_STATE.set({ selectedComponent: null }, "component");
          activeViz?.setSelected?.(null);
        });
        body.querySelector("#btn-read-aloud").addEventListener("click", () => {
          const text = isTe
            ? `${comp.name_te}. ${comp.description.te} ${comp.function.te}`
            : `${comp.name}. ${comp.description.en} Function: ${comp.function.en}`;
          toggleReadAloud(text, state.lang, body.querySelector("#voice-fallback-slot"), body.querySelector("#btn-read-aloud"));
        });
      } else {
        body.innerHTML = `
          <div class="detail-card">
            <span class="mono" style="font-size:10.5px;color:var(--teal);font-weight:700">${esc(mod.card_id)} · ${esc(mod.module_id)}</span>
            <h4 class="${cls}" style="font-size:16px;margin:4px 0 6px">${esc(isTe ? mod.title_te : mod.title)}</h4>
            <p class="${cls}">${esc(isTe ? mod.introduction.te : mod.introduction.en)}</p>
          </div>
          <div class="detail-card">
            <h4 style="font-size:13px">${isTe ? "అభ్యాస లక్ష్యాలు" : "Learning Objectives"}</h4>
            <ul style="padding-left:18px;font-size:13px;color:var(--ink-secondary);display:grid;gap:5px;margin-top:6px" class="${cls}">
              ${mod.learning_objectives.map((o) => `<li>${esc(isTe ? o.te : o.en)}</li>`).join("")}
            </ul>
          </div>
          <button type="button" class="btn btn-secondary btn-sm" id="btn-read-aloud">${esc(speaking ? t(state.lang, "stopReading") : t(state.lang, "readAloud"))}</button>
          <div id="voice-fallback-slot"></div>`;
        body.querySelector("#btn-read-aloud").addEventListener("click", () => {
          const text = isTe ? mod.introduction.te : mod.introduction.en;
          toggleReadAloud(text, state.lang, body.querySelector("#voice-fallback-slot"), body.querySelector("#btn-read-aloud"));
        });
      }
    } else if (state.explorerTab === "facts") {
      body.innerHTML =
        mod.important_facts
          .map(
            (f, i) => `<div class="detail-card"><h4>${isTe ? "ముఖ్య వాస్తవం" : "Key Fact"} ${i + 1}</h4><p class="${cls}">${esc(isTe ? f.te : f.en)}</p></div>`
          )
          .join("") +
        mod.common_misconceptions
          .map(
            (m) => `<div class="detail-card">
              <p style="margin-bottom:5px"><span class="status-chip status-planned">Myth</span> ${esc(m.myth)}</p>
              <p class="${cls}"><span class="status-chip status-done">Fact</span> ${esc(isTe ? m.correction_te : m.correction_en)}</p>
            </div>`
          )
          .join("");
    } else if (state.explorerTab === "glossary") {
      body.innerHTML = mod.glossary
        .map(
          (g) => `<div class="detail-card">
            <h4 class="${cls}">${esc(isTe ? g.term_te : g.term)}</h4>
            <p style="font-size:11.5px;color:var(--ink-muted);margin-bottom:4px">${esc(isTe ? g.term : g.term_te)}</p>
            <p class="${cls}">${esc(isTe ? g.definition_te : g.definition_en)}</p>
          </div>`
        )
        .join("");
    } else {
      body.innerHTML = mod.references
        .map(
          (r) => `<div class="detail-card">
            <h4>${esc(r.title)}</h4>
            <p style="margin:3px 0">${esc(r.publisher)} · ${esc(r.license_or_access)}</p>
            <a href="${esc(r.url)}" target="_blank" rel="noopener noreferrer" style="font-size:12px;color:var(--teal);word-break:break-all">${esc(r.url)}</a>
          </div>`
        )
        .join("");
    }
  }

  function toggleReadAloud(text, lang, noteEl, btnEl) {
    const t = window.VCXR_I18N.t;
    if (speaking) {
      stopSpeech();
      btnEl.textContent = t(lang, "readAloud");
      return;
    }
    const voice = window.VCXR_I18N.findVoice(lang);
    if (!("speechSynthesis" in window) || !voice) {
      if (noteEl) noteEl.innerHTML = `<div class="voice-note">${esc(t(lang, "voiceUnavailable"))}</div>`;
      return;
    }
    if (noteEl) noteEl.innerHTML = "";
    const utter = new SpeechSynthesisUtterance(text);
    utter.voice = voice;
    utter.lang = voice.lang;
    utter.onend = () => {
      speaking = false;
      btnEl.textContent = t(lang, "readAloud");
    };
    speaking = true;
    btnEl.textContent = t(lang, "stopReading");
    window.speechSynthesis.speak(utter);
  }

  function mountVisualization(state) {
    if (activeViz) {
      activeViz.destroy();
      activeViz = null;
    }
    stopSpeech();
    const wrap = document.getElementById("viz-canvas-wrap");
    const ctrl = document.getElementById("explorer-controls-mount");
    const vizKey = state.activeModule === "solar-system" ? "solar" : state.activeModule;
    const modViz = window.VCXR_VIZ[vizKey];
    if (!modViz) return;

    activeViz = modViz.mount(wrap, ctrl, {
      labelsVisible: state.labelsVisible,
      initialComponent: state.selectedComponent,
      onSelect: (compId) => {
        window.VCXR_STATE.set({ selectedComponent: compId, explorerTab: "explain" }, "component");
      },
    });
  }

  function render(state, topic = "all") {
    const t = window.VCXR_I18N.t;
    const cfg = window.VCXR_CONFIG.displayOrder.find((m) => m.module_id === state.activeModule) || window.VCXR_CONFIG.displayOrder[0];
    const mod = window.VCXR_DATA.modules[state.activeModule];
    const isTe = state.lang === "te";

    document.getElementById("explorer-creative-title").textContent = cfg.creativeTitle[state.lang];
    document.getElementById("explorer-scientific-sub").textContent = `${cfg.card_id} · ${cfg.scientificTitle[state.lang]} · ${cfg.domain[state.lang]}`;
    document.getElementById("viz-scale-note").textContent = cfg.scaleNote[state.lang];
    document.getElementById("btn-toggle-labels").textContent = state.labelsVisible ? t(state.lang, "labelsOn") : t(state.lang, "labelsOff");

    // Left module nav (updated display order!)
    const navList = document.getElementById("explorer-mod-nav");
    navList.innerHTML = window.VCXR_CONFIG.displayOrder
      .map(
        (m) => `
        <button type="button" class="mod-nav-btn ${m.module_id === state.activeModule ? "active" : ""}" data-exp-mod="${m.module_id}">
          <span class="label-wrap"><span class="dot" style="background:${m.accent}"></span><span>${esc(m.creativeTitle[state.lang])}</span></span>
          <span class="mono" style="font-size:10px;opacity:0.8">${esc(m.card_id)}</span>
        </button>`
      )
      .join("");
    navList.querySelectorAll("[data-exp-mod]").forEach((b) =>
      b.addEventListener("click", () => window.VCXR_STATE.set({ activeModule: b.dataset.expMod, selectedComponent: null }, "module"))
    );

    // Component list
    const compList = document.getElementById("explorer-comp-list");
    compList.innerHTML = mod.components
      .map(
        (c) => `
        <button type="button" class="comp-btn ${state.selectedComponent === c.component_id ? "active" : ""}" data-comp-pick="${esc(c.component_id)}">
          <span class="${isTe ? "te-text" : ""}">${esc(isTe ? c.name_te : c.name)}</span>
          <span class="mono" style="font-size:10px;opacity:0.65">→</span>
        </button>`
      )
      .join("");
    compList.querySelectorAll("[data-comp-pick]").forEach((b) =>
      b.addEventListener("click", () => {
        const cid = b.dataset.compPick;
        window.VCXR_STATE.set({ selectedComponent: cid, explorerTab: "explain" }, "component");
        activeViz?.setSelected?.(cid);
      })
    );

    // Detail tabs active state
    document.querySelectorAll("[data-detail-tab]").forEach((btn) => {
      btn.classList.toggle("active", btn.dataset.detailTab === state.explorerTab);
    });

    if (topic === "all" || topic === "module") {
      mountVisualization(state);
    } else if (topic === "component") {
      activeViz?.setSelected?.(state.selectedComponent);
    } else if (topic === "labels") {
      activeViz?.setLabels?.(state.labelsVisible);
    }

    renderDetails(state);
  }

  function wireStaticControls() {
    document.querySelectorAll("[data-detail-tab]").forEach((btn) =>
      btn.addEventListener("click", () => window.VCXR_STATE.set({ explorerTab: btn.dataset.detailTab }, "tab"))
    );
    document.getElementById("btn-toggle-labels").addEventListener("click", () => {
      const s = window.VCXR_STATE.get();
      window.VCXR_STATE.set({ labelsVisible: !s.labelsVisible }, "labels");
    });
    document.getElementById("btn-explorer-guided").addEventListener("click", () => {
      const s = window.VCXR_STATE.get();
      window.VCXR_STATE.set({ guidedModule: s.activeModule, guidedStep: 0 }, "guided");
      document.getElementById("guided").scrollIntoView({ behavior: "smooth" });
    });
    document.getElementById("btn-explorer-quiz").addEventListener("click", () => {
      const s = window.VCXR_STATE.get();
      const sel = document.getElementById("quiz-module-select");
      if (sel) sel.value = s.activeModule;
      document.getElementById("quiz").scrollIntoView({ behavior: "smooth" });
    });
    document.getElementById("btn-explorer-fullscreen").addEventListener("click", () => {
      const shell = document.getElementById("explorer-shell");
      if (!document.fullscreenElement && shell.requestFullscreen) shell.requestFullscreen().catch(() => {});
      else if (document.fullscreenElement && document.exitFullscreen) document.exitFullscreen().catch(() => {});
    });
  }

  return { render, wireStaticControls, getActiveViz: () => activeViz };
})();
