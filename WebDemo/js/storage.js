/* Safe localStorage helper with graceful fallback when storage is disabled */
window.VCXR_STORAGE = (() => {
  const PREFIX = "vcxr_v2_";
  const memory = {};

  function get(key, fallback = null) {
    try {
      const raw = window.localStorage.getItem(PREFIX + key);
      if (raw === null) return key in memory ? memory[key] : fallback;
      return JSON.parse(raw);
    } catch {
      return key in memory ? memory[key] : fallback;
    }
  }

  function set(key, value) {
    memory[key] = value;
    try {
      window.localStorage.setItem(PREFIX + key, JSON.stringify(value));
    } catch {
      // Storage unavailable (private browsing/quota); in-memory only
    }
  }

  function saveQuizResult(moduleKey, score, total, missedIds) {
    const history = get("quiz_history", []);
    history.unshift({
      module: moduleKey,
      score,
      total,
      pct: Math.round((score / total) * 100),
      missedCount: missedIds.length,
      ts: new Date().toISOString(),
    });
    set("quiz_history", history.slice(0, 12));
    if (missedIds.length) {
      set("last_missed_ids", missedIds);
    }
    const best = get("quiz_best", {});
    const pct = Math.round((score / total) * 100);
    if (!best[moduleKey] || pct > best[moduleKey].pct) {
      best[moduleKey] = { score, total, pct };
      set("quiz_best", best);
    }
  }

  function markGuidedComplete(moduleId) {
    const done = get("guided_completed", {});
    done[moduleId] = true;
    set("guided_completed", done);
  }

  return { get, set, saveQuizResult, markGuidedComplete };
})();
