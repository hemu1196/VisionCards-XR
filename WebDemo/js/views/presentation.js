/* Fullscreen Faculty Presentation Mode
 * Keyboard shortcuts: Right/Left arrows, Space (play/pause), R (reset), Escape (exit).
 * Safely ignores shortcuts when focus is inside an input, textarea, or select element.
 */
window.VCXR_VIEWS = window.VCXR_VIEWS || {};

window.VCXR_VIEWS.presentation = (() => {
  let presViz = null;
  const esc = (s) => String(s ?? "").replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");

  function buildSlides() {
    const slides = [
      { kind: "intro", title: "VisionCards XR", sub: "Learning beyond the textbook.", body: "AI-Powered Card-Based Immersive Learning Platform combining standardized 85.6 × 54 mm physical cards, bilingual English & Telugu knowledge, 100 verified assessment questions, and a planned Meta Quest 3 Unity application." },
      { kind: "workflow", title: "Dual-System Card Workflow", sub: "System 2 (MacBook) + System 1 (HP Victus)", body: "Cards, branding, bilingual data, assessments, RAG-ready KB, and this offline browser concept demo are complete. Unity XR, Blender 3D meshes, and Meta Quest 3 tracking validation run on the HP Victus laptop." },
    ];
    window.VCXR_CONFIG.displayOrder.forEach((cfg) => {
      slides.push({ kind: "module", cfg });
    });
    slides.push({
      kind: "quiz",
      title: "Live Knowledge Check",
      sub: "100 Verified Questions · 5 Types",
      question: window.VCXR_DATA.questions.earth.questions[0],
    });
    slides.push({
      kind: "status",
      title: "Implementation Status & Next Steps",
      sub: "Transparent Academic Progress",
      body: "MacBook milestone complete: 5 printable cards, bilingual database, 100 questions, 75 AI KB FAQs, Web Experience 2.0, and automated tests. Next: integrate SharedContracts/ and execute Meta Quest 3 tracking validation on HP Victus.",
    });
    return slides;
  }

  function destroyPresViz() {
    if (presViz) {
      presViz.destroy();
      presViz = null;
    }
  }

  function renderSlide() {
    const state = window.VCXR_STATE.get();
    const overlay = document.getElementById("pres-overlay");
    if (!state.presentationOpen) {
      overlay.hidden = true;
      destroyPresViz();
      return;
    }
    overlay.hidden = false;

    const slides = buildSlides();
    const idx = Math.max(0, Math.min(slides.length - 1, state.presentationSlide));
    const slide = slides[idx];

    document.getElementById("pres-counter").textContent = `Slide ${idx + 1} / ${slides.length}`;
    const stage = document.getElementById("pres-stage");
    destroyPresViz();

    if (slide.kind === "module") {
      const cfg = slide.cfg;
      const mod = window.VCXR_DATA.modules[cfg.module_id];
      stage.innerHTML = `
        <div>
          <span class="status-chip status-ready" style="margin-bottom:12px">${esc(cfg.card_id)} · ${esc(cfg.domain[state.lang])}</span>
          <h2>${esc(cfg.creativeTitle[state.lang])}</h2>
          <p style="color:#7dd3fc;font-weight:600;margin-bottom:14px">${esc(cfg.scientificTitle[state.lang])}</p>
          <p style="margin-bottom:16px">${esc(mod.introduction[state.lang])}</p>
          <p style="font-size:13.5px;color:#93abc7">${esc(cfg.scaleNote[state.lang])}</p>
        </div>
        <div class="pres-visual" style="flex-direction:column;gap:12px">
          <div id="pres-viz-mount" style="width:100%;height:330px;display:flex;align-items:center;justify-content:center;position:relative"></div>
          <div id="pres-viz-controls" style="display:flex;flex-wrap:wrap;gap:6px;justify-content:center"></div>
        </div>`;
      const vizKey = cfg.module_id === "solar-system" ? "solar" : cfg.module_id;
      presViz = window.VCXR_VIZ[vizKey].mount(
        stage.querySelector("#pres-viz-mount"),
        stage.querySelector("#pres-viz-controls"),
        { labelsVisible: true }
      );
    } else if (slide.kind === "quiz") {
      const q = slide.question;
      stage.innerHTML = `
        <div>
          <span class="status-chip status-done" style="margin-bottom:12px">ASSESSMENT SAMPLE</span>
          <h2>${esc(slide.title)}</h2>
          <p style="color:#7dd3fc;margin-bottom:14px">${esc(slide.sub)}</p>
          <p>${esc(q.question)}</p>
        </div>
        <div class="pres-visual" style="flex-direction:column;gap:10px;align-items:stretch">
          ${q.options.map((o) => `<button type="button" class="q-opt" style="background:#14243d;color:#f2f4f7;border-color:#354e75" data-popt="${esc(o)}">${esc(o)}</button>`).join("")}
          <div id="pres-q-msg" style="font-size:14px;color:#93abc7;margin-top:6px"></div>
        </div>`;
      stage.querySelectorAll("[data-popt]").forEach((btn) =>
        btn.addEventListener("click", () => {
          const ok = btn.dataset.popt === q.correct_answer;
          stage.querySelectorAll("[data-popt]").forEach((b) => {
            if (b.dataset.popt === q.correct_answer) {
              b.style.background = "#14532d";
              b.style.borderColor = "#4ade80";
            }
          });
          stage.querySelector("#pres-q-msg").textContent = `${ok ? "Correct! " : "Answer: " + q.correct_answer + " — "}${q.explanation}`;
        })
      );
    } else {
      stage.innerHTML = `
        <div>
          <span class="status-chip status-ready" style="margin-bottom:12px">VISIONCARDS XR · PRESENTATION</span>
          <h2>${esc(slide.title)}</h2>
          <p style="color:#7dd3fc;font-weight:600;margin-bottom:14px">${esc(slide.sub)}</p>
          <p>${esc(slide.body)}</p>
        </div>
        <div class="pres-visual">
          <img src="${slide.kind === "intro" ? "assets/branding/logo-dark.svg" : "assets/cards/VC-003_earth_front.svg"}" alt="VisionCards XR visual" style="max-width:90%;border-radius:10px" />
        </div>`;
    }
  }

  function open() {
    window.VCXR_STATE.set({ presentationOpen: true, presentationSlide: 0 }, "pres");
    renderSlide();
  }

  function close() {
    window.VCXR_STATE.set({ presentationOpen: false }, "pres");
    renderSlide();
  }

  function step(delta) {
    const s = window.VCXR_STATE.get();
    const total = buildSlides().length;
    const next = Math.max(0, Math.min(total - 1, s.presentationSlide + delta));
    window.VCXR_STATE.set({ presentationSlide: next }, "pres");
    renderSlide();
  }

  function wire() {
    document.getElementById("btn-open-present").addEventListener("click", open);
    document.getElementById("pres-close").addEventListener("click", close);
    document.getElementById("pres-prev").addEventListener("click", () => step(-1));
    document.getElementById("pres-next").addEventListener("click", () => step(1));

    document.addEventListener("keydown", (e) => {
      if (!window.VCXR_STATE.get().presentationOpen) return;
      const tag = (e.target && e.target.tagName) || "";
      if (tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT") return;
      if (e.key === "ArrowRight") {
        e.preventDefault();
        step(1);
      } else if (e.key === "ArrowLeft") {
        e.preventDefault();
        step(-1);
      } else if (e.key === " ") {
        e.preventDefault();
        presViz?.togglePlay?.();
      } else if (e.key === "r" || e.key === "R") {
        presViz?.reset?.();
      } else if (e.key === "Escape") {
        close();
      }
    });
  }

  return { wire, open, close, renderSlide };
})();
