/* Offline Educational Knowledge Search (75 Verified Bilingual FAQs)
 * Explicitly NOT a live generative AI service. Clean stub interface ready for future RAG backend.
 */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.assistant = (() => {
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");
  let query = "";
  let filterMod = "all";

  const SUGGESTIONS = ["magnetic field", "suture", "Venus", "left ventricle", "magma", "ring of fire"];

  // Clean future integration interface (no paid API or key stored)
  function connectFutureRagBackend(_endpointUrl) {
    return { status: "stub_only_offline_mode_active" };
  }

  function allFaqs() {
    const out = [];
    window.VCXR_CONFIG.displayOrder.forEach((cfg) => {
      const data = window.VCXR_DATA.faqs[cfg.module_id];
      data.faqs.forEach((f) => out.push({ ...f, creativeTitle: cfg.creativeTitle }));
    });
    return out;
  }

  function renderResults(state) {
    const t = window.VCXR_I18N.t;
    const isTe = state.lang === "te";
    const cls = isTe ? "te-text" : "";
    const q = query.trim().toLowerCase();

    const hits = allFaqs().filter((f) => {
      if (filterMod !== "all" && f.module_id !== filterMod) return false;
      if (!q) return true;
      return (
        f.question_en.toLowerCase().includes(q) ||
        f.answer_en.toLowerCase().includes(q) ||
        f.question_te.toLowerCase().includes(q) ||
        f.answer_te.toLowerCase().includes(q) ||
        (f.component_id && f.component_id.toLowerCase().includes(q))
      );
    });

    const box = document.getElementById("assistant-results");
    const countEl = document.getElementById("assistant-count");
    countEl.textContent = `${hits.length} verified FAQ${hits.length === 1 ? "" : "s"}`;

    if (!hits.length) {
      box.innerHTML = `<p style="color:var(--ink-muted)">No matching verified FAQ found. Try searching: magnetic field, suture, Venus, left ventricle, or magma.</p>`;
      return;
    }

    box.innerHTML = hits
      .slice(0, 12)
      .map(
        (fq) => `
        <article class="faq-card">
          <div style="display:flex;justify-content:space-between;align-items:center;gap:6px">
            <span class="id-chip" style="font-size:10px">${esc(fq.doc_id)}</span>
            <span class="mono" style="font-size:10.5px;color:var(--ink-muted)">${esc(fq.creativeTitle[state.lang])}</span>
          </div>
          <h4 class="${cls}">${esc(isTe ? fq.question_te : fq.question_en)}</h4>
          <p class="${cls}">${esc(isTe ? fq.answer_te : fq.answer_en)}</p>
          <div class="faq-card-foot">
            <a href="${esc(fq.source_url)}" target="_blank" rel="noopener noreferrer" style="font-size:11.5px;color:var(--teal)">${esc(fq.source_publisher)} ↗</a>
            ${
              fq.component_id
                ? `<button type="button" class="btn btn-ghost btn-sm" data-hl-mod="${esc(fq.module_id)}" data-hl-comp="${esc(fq.component_id)}">${esc(t(state.lang, "highlightInExplorer"))}</button>`
                : ""
            }
          </div>
        </article>`
      )
      .join("");

    box.querySelectorAll("[data-hl-comp]").forEach((btn) =>
      btn.addEventListener("click", () => {
        window.VCXR_STATE.set(
          { activeModule: btn.dataset.hlMod, selectedComponent: btn.dataset.hlComp, explorerTab: "explain" },
          "module"
        );
        document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
      })
    );
  }

  function render(state) {
    const modSelect = document.getElementById("assistant-mod-filter");
    modSelect.innerHTML =
      `<option value="all">All 5 Modules (75 FAQs)</option>` +
      window.VCXR_CONFIG.displayOrder
        .map((m) => `<option value="${m.module_id}" ${filterMod === m.module_id ? "selected" : ""}>${esc(m.card_id)} · ${esc(m.creativeTitle[state.lang])}</option>`)
        .join("");

    const sug = document.getElementById("assistant-suggestions");
    sug.innerHTML = SUGGESTIONS.map(
      (s) => `<button type="button" class="ctrl-btn" data-sug="${esc(s)}">${esc(s)}</button>`
    ).join("");
    sug.querySelectorAll("[data-sug]").forEach((b) =>
      b.addEventListener("click", () => {
        query = b.dataset.sug;
        document.getElementById("assistant-input").value = query;
        renderResults(state);
      })
    );

    renderResults(state);
  }

  function wire() {
    const input = document.getElementById("assistant-input");
    const modSel = document.getElementById("assistant-mod-filter");
    input.addEventListener("input", (e) => {
      query = e.target.value;
      renderResults(window.VCXR_STATE.get());
    });
    modSel.addEventListener("change", (e) => {
      filterMod = e.target.value;
      renderResults(window.VCXR_STATE.get());
    });
  }

  return { render, wire, connectFutureRagBackend };
})();
