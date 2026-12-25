/* Guided Exhibition Learning — Reuses LearningContent JSON Directly */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.guided = (() => {
  let checkAnswered = false;
  let checkCorrect = false;
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");

  function buildLessonSteps(moduleId) {
    const mod = window.VCXR_DATA.modules[moduleId];
    const qb = window.VCXR_DATA.questions[moduleId];
    const featuredComps = mod.components.slice(0, 4);
    const checkQ = qb.questions.find((q) => q.difficulty === "easy" && q.question_type === "multiple_choice") || qb.questions[0];

    const steps = [{ kind: "intro", title: { en: "Exhibition Introduction", te: "పరిచయం" }, mod }];
    featuredComps.forEach((c, idx) =>
      steps.push({ kind: "component", idx: idx + 1, comp: c, mod })
    );
    steps.push({ kind: "check", question: checkQ, mod });
    steps.push({ kind: "summary", mod });
    return steps;
  }

  function render(state) {
    const t = window.VCXR_I18N.t;
    const isTe = state.lang === "te";
    const cls = isTe ? "te-text" : "";
    const completed = window.VCXR_STORAGE.get("guided_completed", {});
    const cfg = window.VCXR_CONFIG.displayOrder.find((m) => m.module_id === state.guidedModule) || window.VCXR_CONFIG.displayOrder[0];
    const card = window.VCXR_DATA.registry.cards.find((c) => c.module_id === state.guidedModule);
    const steps = buildLessonSteps(state.guidedModule);
    const idx = Math.max(0, Math.min(steps.length - 1, state.guidedStep));
    const step = steps[idx];
    const pct = Math.round(((idx + 1) / steps.length) * 100);

    // Module picker buttons (in updated order)
    const picker = document.getElementById("guided-mod-picker");
    picker.innerHTML = window.VCXR_CONFIG.displayOrder
      .map(
        (m) => `
        <button type="button" class="ctrl-btn ${m.module_id === state.guidedModule ? "active" : ""}" data-gmod="${m.module_id}">
          ${esc(m.creativeTitle[state.lang])}${completed[m.module_id] ? " ✓" : ""}
        </button>`
      )
      .join("");
    picker.querySelectorAll("[data-gmod]").forEach((b) =>
      b.addEventListener("click", () => {
        checkAnswered = false;
        checkCorrect = false;
        window.VCXR_STATE.set({ guidedModule: b.dataset.gmod, guidedStep: 0 }, "guided");
      })
    );

    document.getElementById("guided-progress-fill").style.width = `${pct}%`;
    document.getElementById("guided-step-label").textContent = `${cfg.card_id} · Step ${idx + 1} / ${steps.length}`;

    const body = document.getElementById("guided-body");
    if (step.kind === "intro") {
      body.innerHTML = `
        <div class="guided-visual">
          <img src="${esc(card.files.demo_front_svg)}" alt="${esc(cfg.card_id)}" style="width:100%;max-width:340px;border-radius:10px;border:1px solid var(--border)" />
        </div>
        <div>
          <span class="kicker">${esc(cfg.domain[state.lang])}</span>
          <h3 class="editorial" style="font-size:1.75rem;margin-bottom:8px">${esc(cfg.creativeTitle[state.lang])}</h3>
          <p style="font-size:13.5px;color:var(--teal);font-weight:600;margin-bottom:10px">${esc(cfg.scientificTitle[state.lang])}</p>
          <p class="${cls}" style="font-size:14.8px;color:var(--ink-secondary);margin-bottom:14px">${esc(isTe ? step.mod.introduction.te : step.mod.introduction.en)}</p>
          <button type="button" class="btn btn-secondary btn-sm" id="guided-open-3d">${esc(t(state.lang, "exploreWorld"))} →</button>
        </div>`;
      body.querySelector("#guided-open-3d").addEventListener("click", () => {
        window.VCXR_STATE.set({ activeModule: state.guidedModule, selectedComponent: null }, "module");
        document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
      });
    } else if (step.kind === "component") {
      const c = step.comp;
      body.innerHTML = `
        <div class="guided-visual" style="flex-direction:column;gap:12px;text-align:center">
          <span class="id-chip">${esc(c.component_id)}</span>
          <h3 class="${cls}" style="font-size:1.5rem;color:var(--ink)">${esc(isTe ? c.name_te : c.name)}</h3>
          <p style="font-size:12.5px;color:var(--ink-muted)">Component highlight ${step.idx} of 4</p>
          <button type="button" class="btn btn-accent btn-sm" id="guided-highlight-btn">${esc(t(state.lang, "highlightInExplorer"))} →</button>
        </div>
        <div>
          <span class="kicker">${isTe ? "వివరణ" : "COMPONENT SPOTLIGHT"}</span>
          <p class="${cls}" style="font-size:15px;color:var(--ink);margin-bottom:12px">${esc(isTe ? c.description.te : c.description.en)}</p>
          <div class="detail-card">
            <h4 style="font-size:13px">${isTe ? "ప్రధాన పని" : "Key Function"}</h4>
            <p class="${cls}">${esc(isTe ? c.function.te : c.function.en)}</p>
          </div>
        </div>`;
      body.querySelector("#guided-highlight-btn").addEventListener("click", () => {
        window.VCXR_STATE.set({ activeModule: state.guidedModule, selectedComponent: c.component_id, explorerTab: "explain" }, "module");
        document.getElementById("explorer").scrollIntoView({ behavior: "smooth" });
      });
    } else if (step.kind === "check") {
      const q = step.question;
      body.innerHTML = `
        <div class="guided-visual" style="flex-direction:column;gap:10px;text-align:center">
          <span class="status-chip status-ready">KNOWLEDGE CHECK</span>
          <span class="mono" style="font-size:12px;color:var(--ink-muted)">${esc(q.question_id)}</span>
          <p style="font-size:13px;color:var(--ink-secondary)">From the verified 100-question assessment bank</p>
        </div>
        <div>
          <p style="font-size:16px;font-weight:700;color:var(--ink);margin-bottom:12px">${esc(q.question)}</p>
          <div class="q-options">
            ${q.options
              .map(
                (opt) => `<button type="button" class="q-opt ${checkAnswered ? (opt === q.correct_answer ? "correct" : "") : ""}" ${checkAnswered ? "disabled" : ""} data-gopt="${esc(opt)}">${esc(opt)}</button>`
              )
              .join("")}
          </div>
          ${checkAnswered ? `<div class="q-feedback"><strong>${checkCorrect ? "Correct!" : `Answer: ${esc(q.correct_answer)}`}</strong><p style="margin-top:4px">${esc(q.explanation)}</p></div>` : ""}
        </div>`;
      body.querySelectorAll("[data-gopt]").forEach((btn) =>
        btn.addEventListener("click", () => {
          checkAnswered = true;
          checkCorrect = btn.dataset.gopt === q.correct_answer;
          render(state);
        })
      );
    } else {
      window.VCXR_STORAGE.markGuidedComplete(state.guidedModule);
      body.innerHTML = `
        <div class="guided-visual" style="flex-direction:column;gap:10px;text-align:center">
          <span class="status-chip status-done">LESSON COMPLETE</span>
          <h3 class="editorial" style="font-size:1.65rem">${esc(cfg.creativeTitle[state.lang])}</h3>
          <p style="font-size:13px;color:var(--ink-secondary)">Saved locally in your browser progress.</p>
        </div>
        <div>
          <h4 style="font-size:15px;margin-bottom:8px">${isTe ? "మీరు నేర్చుకున్న ముఖ్య అంశాలు" : "Key Takeaways"}</h4>
          <ul style="padding-left:18px;font-size:14px;color:var(--ink-secondary);display:grid;gap:7px;margin-bottom:16px" class="${cls}">
            ${step.mod.learning_objectives.map((o) => `<li>${esc(isTe ? o.te : o.en)}</li>`).join("")}
          </ul>
          <div style="display:flex;gap:8px;flex-wrap:wrap">
            <button type="button" class="btn btn-primary btn-sm" id="guided-go-quiz">${esc(t(state.lang, "startQuiz"))} →</button>
            <button type="button" class="btn btn-secondary btn-sm" id="guided-replay">${esc(t(state.lang, "replay"))}</button>
          </div>
        </div>`;
      body.querySelector("#guided-go-quiz").addEventListener("click", () => {
        document.getElementById("quiz-module-select").value = state.guidedModule;
        document.getElementById("quiz").scrollIntoView({ behavior: "smooth" });
      });
      body.querySelector("#guided-replay").addEventListener("click", () => {
        checkAnswered = false;
        window.VCXR_STATE.set({ guidedStep: 0 }, "guided");
      });
    }

    // Footer buttons
    const prevBtn = document.getElementById("guided-prev");
    const nextBtn = document.getElementById("guided-next");
    prevBtn.disabled = idx === 0;
    nextBtn.disabled = idx === steps.length - 1;
    prevBtn.onclick = () => {
      if (idx > 0) {
        checkAnswered = false;
        window.VCXR_STATE.set({ guidedStep: idx - 1 }, "guided");
      }
    };
    nextBtn.onclick = () => {
      if (idx < steps.length - 1) {
        checkAnswered = false;
        window.VCXR_STATE.set({ guidedStep: idx + 1 }, "guided");
      }
    };
    document.getElementById("guided-replay-foot").onclick = () => {
      checkAnswered = false;
      window.VCXR_STATE.set({ guidedStep: 0 }, "guided");
    };
    document.getElementById("guided-exit").onclick = () => {
      document.getElementById("worlds").scrollIntoView({ behavior: "smooth" });
    };
  }

  return { render };
})();
