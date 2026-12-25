/* Enhanced 100-Question Assessment Engine
 * Supports: module/mixed filter, difficulty filter, retry missed questions,
 * component-pick support for identify_structure items, local progress persistence.
 */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.quiz = (() => {
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");
  let session = { items: [], idx: 0, score: 0, missed: [], answered: false, modKey: "all" };

  function shuffle(list) {
    const arr = list.slice();
    for (let i = arr.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [arr[i], arr[j]] = [arr[j], arr[i]];
    }
    return arr;
  }

  function gatherPool(modKey, difficulty) {
    let pool = [];
    if (modKey === "all") {
      window.VCXR_CONFIG.displayOrder.forEach((m) => {
        pool.push(...window.VCXR_DATA.questions[m.module_id].questions);
      });
    } else {
      pool = window.VCXR_DATA.questions[modKey].questions.slice();
    }
    if (difficulty && difficulty !== "all") {
      pool = pool.filter((q) => q.difficulty === difficulty);
    }
    return pool;
  }

  function startSession(items, modKey) {
    session = { items, idx: 0, score: 0, missed: [], answered: false, modKey };
    renderQuestion();
  }

  function renderBestPill() {
    const best = window.VCXR_STORAGE.get("quiz_best", {});
    const modKey = document.getElementById("quiz-module-select")?.value || "all";
    const pill = document.getElementById("quiz-best-pill");
    if (!pill) return;
    if (best[modKey]) {
      pill.textContent = `Best (${modKey}): ${best[modKey].score}/${best[modKey].total} (${best[modKey].pct}%)`;
    } else {
      pill.textContent = "Saved locally · No score yet";
    }
  }

  function renderQuestion() {
    const area = document.getElementById("quiz-stage");
    const state = window.VCXR_STATE.get();
    const { items, idx, score, missed } = session;

    if (!items.length) {
      area.innerHTML = `<p style="color:var(--ink-secondary)">Select options above and click <strong>Start Assessment</strong> to begin.</p>`;
      return;
    }

    if (idx >= items.length) {
      const pct = Math.round((score / items.length) * 100);
      window.VCXR_STORAGE.saveQuizResult(session.modKey, score, items.length, missed.map((m) => m.question_id));
      renderBestPill();
      area.innerHTML = `
        <div class="detail-card" style="text-align:center;padding:28px">
          <span class="status-chip ${pct >= 70 ? "status-done" : "status-planned"}">ASSESSMENT COMPLETE</span>
          <h3 class="mono" style="font-size:2.2rem;margin:10px 0">${score} / ${items.length} (${pct}%)</h3>
          <p style="font-size:14px;color:var(--ink-secondary);margin-bottom:18px">Progress saved locally in your browser. ${missed.length ? `You missed ${missed.length} question(s).` : "Perfect run!"}</p>
          <div style="display:flex;gap:10px;justify-content:center;flex-wrap:wrap">
            ${missed.length ? `<button type="button" class="btn btn-accent" id="quiz-retry-missed">${esc(window.VCXR_I18N.t(state.lang, "retryWrong"))} (${missed.length})</button>` : ""}
            <button type="button" class="btn btn-primary" id="quiz-new-run">${esc(window.VCXR_I18N.t(state.lang, "startQuiz"))}</button>
          </div>
        </div>`;
      const rm = area.querySelector("#quiz-retry-missed");
      if (rm) rm.addEventListener("click", () => startSession(shuffle(missed), session.modKey));
      area.querySelector("#quiz-new-run").addEventListener("click", () => {
        const modKey = document.getElementById("quiz-module-select").value;
        const diff = document.getElementById("quiz-diff-select").value;
        const count = Number(document.getElementById("quiz-count-select").value);
        startSession(shuffle(gatherPool(modKey, diff)).slice(0, count), modKey);
      });
      return;
    }

    const q = items[idx];
    const mod = window.VCXR_DATA.modules[q.module_id];
    const showCompChips = q.question_type === "identify_structure" && q.related_component_id;

    area.innerHTML = `
      <div style="display:flex;flex-wrap:wrap;gap:7px;align-items:center;margin-bottom:10px">
        <span class="id-chip">${esc(q.question_id)}</span>
        <span class="mono" style="font-size:11px;color:var(--ink-muted)">Q ${idx + 1} / ${items.length}</span>
        <span class="status-chip status-ready">${esc(q.difficulty)}</span>
        <span class="status-chip status-done">${esc(q.question_type.replaceAll("_", " "))}</span>
      </div>
      <p style="font-size:17px;font-weight:700;color:var(--ink);margin-bottom:12px">${esc(q.question)}</p>
      <div class="q-options">
        ${q.options.map((opt) => `<button type="button" class="q-opt" data-opt="${esc(opt)}">${esc(opt)}</button>`).join("")}
      </div>
      ${
        showCompChips
          ? `<p style="font-size:12px;color:var(--ink-muted);margin-top:8px">Tip: after answering, click to inspect <code>${esc(q.related_component_id)}</code> in the ${esc(mod.title)} Explorer.</p>`
          : ""
      }
      <div id="quiz-feedback-slot"></div>`;

    area.querySelectorAll("[data-opt]").forEach((btn) =>
      btn.addEventListener("click", () => {
        if (session.answered) return;
        session.answered = true;
        const chosen = btn.dataset.opt;
        const ok = chosen === q.correct_answer;
        if (ok) session.score += 1;
        else session.missed.push(q);

        area.querySelectorAll("[data-opt]").forEach((b) => {
          b.disabled = true;
          if (b.dataset.opt === q.correct_answer) b.classList.add("correct");
          else if (b === btn && !ok) b.classList.add("wrong");
        });

        area.querySelector("#quiz-feedback-slot").innerHTML = `
          <div class="q-feedback">
            <strong>${ok ? "Correct!" : `Not quite — Answer: ${esc(q.correct_answer)}`}</strong>
            <p style="margin-top:4px">${esc(q.explanation)}</p>
            <p style="margin-top:4px;font-size:11.5px;color:var(--ink-muted)">Source: ${esc(q.reference_source)}</p>
          </div>
          <div style="display:flex;gap:8px;flex-wrap:wrap">
            <button type="button" class="btn btn-primary btn-sm" id="quiz-next-btn">${idx + 1 < items.length ? "Next Question →" : "View Summary"}</button>
            ${q.related_component_id ? `<button type="button" class="btn btn-secondary btn-sm" id="quiz-open-comp">Inspect in Explorer</button>` : ""}
          </div>`;
        area.querySelector("#quiz-next-btn").addEventListener("click", () => {
          session.idx += 1;
          session.answered = false;
          renderQuestion();
        });
        const oc = area.querySelector("#quiz-open-comp");
        if (oc) {
          oc.addEventListener("click", () => {
            window.VCXR_STATE.set({ activeModule: q.module_id, selectedComponent: q.related_component_id, explorerTab: "explain" }, "module");
            document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
          });
        }
      })
    );
  }

  function wire() {
    const modSel = document.getElementById("quiz-module-select");
    modSel.innerHTML =
      `<option value="all">All 5 Modules (Mixed · 100 Qs)</option>` +
      window.VCXR_CONFIG.displayOrder
        .map((m) => `<option value="${m.module_id}">${esc(m.card_id)} · ${esc(m.creativeTitle.en)} (${esc(m.scientificTitle.en)})</option>`)
        .join("");

    modSel.addEventListener("change", renderBestPill);

    document.getElementById("quiz-start-btn").addEventListener("click", () => {
      const modKey = modSel.value;
      const diff = document.getElementById("quiz-diff-select").value;
      const count = Number(document.getElementById("quiz-count-select").value);
      const pool = gatherPool(modKey, diff);
      startSession(shuffle(pool).slice(0, Math.min(count, pool.length)), modKey);
    });

    const retryGlobal = document.getElementById("quiz-retry-last-btn");
    retryGlobal.addEventListener("click", () => {
      const missedIds = new Set(window.VCXR_STORAGE.get("last_missed_ids", []));
      if (!missedIds.size) return;
      const found = gatherPool("all", "all").filter((q) => missedIds.has(q.question_id));
      if (found.length) startSession(shuffle(found), "missed");
    });

    renderBestPill();
  }

  return { wire, renderBestPill };
})();
