/* Central lightweight pub/sub state store */
window.VCXR_STATE = (() => {
  const initialLang = window.VCXR_STORAGE.get("lang", "en");
  const initialTheme = window.VCXR_STORAGE.get("theme", "light");

  const state = {
    lang: initialLang === "te" ? "te" : "en",
    theme: initialTheme === "dark" ? "dark" : "light",
    heroModule: "earth",        // Rank 1 in updated display order
    activeModule: "earth",      // Rank 1 in updated display order
    selectedComponent: null,
    labelsVisible: true,
    explorerTab: "explain",
    workflowStep: 0,
    archSelected: "cards",
    simCardId: null,
    guidedModule: "earth",
    guidedStep: 0,
    presentationOpen: false,
    presentationSlide: 0,
  };

  const listeners = new Set();

  function get() { return state; }

  function set(patch, topic = "all") {
    Object.assign(state, patch);
    if ("lang" in patch) window.VCXR_STORAGE.set("lang", state.lang);
    if ("theme" in patch) window.VCXR_STORAGE.set("theme", state.theme);
    listeners.forEach((fn) => fn(state, topic));
  }

  function subscribe(fn) {
    listeners.add(fn);
    return () => listeners.delete(fn);
  }

  return { get, set, subscribe };
})();
