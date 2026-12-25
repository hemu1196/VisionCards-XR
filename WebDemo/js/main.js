/* VisionCards XR — Web Experience 2.0 Bootstrap */
(() => {
  if (!window.VCXR_DATA || !window.VCXR_CONFIG) {
    document.body.innerHTML =
      '<p style="padding:2rem;font-family:sans-serif">Missing data/content.js or js/config.js. Run EducationalCards/scripts/sync_webdemo_data.py.</p>';
    return;
  }

  function applyThemeAndLang(state) {
    document.documentElement.setAttribute("data-theme", state.theme);
    document.documentElement.setAttribute("data-lang", state.lang);
    document.documentElement.lang = state.lang;

    // Update all [data-i18n] nodes
    document.querySelectorAll("[data-i18n]").forEach((el) => {
      el.textContent = window.VCXR_I18N.t(state.lang, el.dataset.i18n);
    });
    document.querySelectorAll("[data-i18n-placeholder]").forEach((el) => {
      el.placeholder = window.VCXR_I18N.t(state.lang, el.dataset.i18nPlaceholder);
    });

    // Update segmented switches
    document.querySelectorAll("[data-lang-btn]").forEach((b) => {
      const active = b.dataset.langBtn === state.lang;
      b.classList.toggle("active", active);
      b.setAttribute("aria-pressed", String(active));
    });
    const themeBtn = document.getElementById("btn-theme-toggle");
    if (themeBtn) {
      themeBtn.textContent = state.theme === "dark" ? window.VCXR_I18N.t(state.lang, "themeLight") : window.VCXR_I18N.t(state.lang, "themeDark");
      themeBtn.setAttribute("aria-label", `Switch to ${state.theme === "dark" ? "light" : "dark"} theme`);
    }
  }

  function renderAll(state, topic = "all") {
    applyThemeAndLang(state);
    if (topic === "all" || topic === "hero") window.VCXR_VIEWS.homepage.renderHero(state);
    if (topic === "all") {
      window.VCXR_VIEWS.homepage.renderWorlds(state);
      window.VCXR_VIEWS.homepage.renderWorkflow(state);
      window.VCXR_VIEWS.homepage.renderArchitecture(state);
      window.VCXR_VIEWS.homepage.renderStatus(state);
      window.VCXR_VIEWS.cardSimulator.render(state);
      window.VCXR_VIEWS.guided.render(state);
      window.VCXR_VIEWS.assistant.render(state);
      window.VCXR_VIEWS.explorer.render(state, "all");
    } else if (topic === "workflow") {
      window.VCXR_VIEWS.homepage.renderWorkflow(state);
    } else if (topic === "arch") {
      window.VCXR_VIEWS.homepage.renderArchitecture(state);
    } else if (topic === "sim") {
      window.VCXR_VIEWS.cardSimulator.render(state);
    } else if (topic === "guided") {
      window.VCXR_VIEWS.guided.render(state);
    } else if (topic === "module" || topic === "component" || topic === "tab" || topic === "labels") {
      window.VCXR_VIEWS.explorer.render(state, topic);
    }
  }

  function boot() {
    // Wire language switcher
    document.querySelectorAll("[data-lang-btn]").forEach((btn) =>
      btn.addEventListener("click", () => {
        window.VCXR_STATE.set({ lang: btn.dataset.langBtn }, "all");
      })
    );

    // Wire theme switcher
    document.getElementById("btn-theme-toggle").addEventListener("click", () => {
      const cur = window.VCXR_STATE.get().theme;
      window.VCXR_STATE.set({ theme: cur === "dark" ? "light" : "dark" }, "all");
    });

    // Wire mobile nav menu
    const menuBtn = document.getElementById("btn-mobile-menu");
    const nav = document.getElementById("primary-nav");
    menuBtn.addEventListener("click", () => {
      const open = nav.classList.toggle("open");
      menuBtn.setAttribute("aria-expanded", String(open));
    });
    nav.querySelectorAll("a").forEach((a) =>
      a.addEventListener("click", () => {
        nav.classList.remove("open");
        menuBtn.setAttribute("aria-expanded", "false");
      })
    );

    // Wire module views
    window.VCXR_VIEWS.explorer.wireStaticControls();
    window.VCXR_VIEWS.quiz.wire();
    window.VCXR_VIEWS.assistant.wire();
    window.VCXR_VIEWS.presentation.wire();

    // Subscribe state -> view
    window.VCXR_STATE.subscribe(renderAll);

    // Initial paint
    renderAll(window.VCXR_STATE.get(), "all");
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
