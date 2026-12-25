/* Volcano Visualization — Interactive Cutaway / External Views + 6-Stage Eruption Timeline */
window.VCXR_VIZ = window.VCXR_VIZ || {};

window.VCXR_VIZ.volcano = (() => {
  const STAGES = [
    { key: "movement", short: "1. Magma", title: "Magma Movement", compId: "volcano.magma-chamber", desc: "Buoyant magma accumulates deep inside the underground reservoir." },
    { key: "gas", short: "2. Gas", title: "Gas Expansion", compId: "volcano.magma-chamber", desc: "Dissolved H₂O and CO₂ form bubbles as pressure shifts." },
    { key: "rising", short: "3. Rising", title: "Magma Rising", compId: "volcano.conduit", desc: "Expanding bubbles drive magma upward through the main conduit." },
    { key: "eruption", short: "4. Erupt", title: "Eruption", compId: "volcano.ash-plume", desc: "Ash, steam, and fragmented rock burst upward from the summit crater." },
    { key: "lava", short: "5. Lava", title: "Lava Flow", compId: "volcano.lava-flow", desc: "Degassed molten rock pours down the slopes as lava streams." },
    { key: "cooling", short: "6. Deposit", title: "Cooling & Strata", compId: "volcano.strata", desc: "Hardened lava and compacted ash build alternating volcanic strata." },
  ];

  function mount(container, controlsEl, callbacks = {}) {
    let view = "cutaway"; // "cutaway" | "external"
    let stageIdx = 3;
    let playing = true;
    let speed = 1;
    let showLabels = callbacks.labelsVisible !== false;
    let selected = callbacks.initialComponent || null;

    function render() {
      const stage = STAGES[stageIdx];
      const dur = (3.2 / speed).toFixed(2);
      const showPlume = stageIdx >= 3;
      const showLava = stageIdx >= 4;
      const showRising = stageIdx >= 2;
      const showGas = stageIdx >= 1;
      const magmaGlow = stageIdx <= 3 ? 1 : 0.7;

      const body =
        view === "cutaway"
          ? `
        <svg viewBox="0 0 360 280" width="360" height="280" role="img" aria-label="Interactive Volcano cross-section">
          <rect x="8" y="8" width="344" height="264" rx="14" fill="#fbf4ec" stroke="#e5cfb8"/>
          ${
            showPlume
              ? `<g class="ash-rise ${playing ? "" : "paused"}" style="--eruption-dur:${dur}s">
                  <path d="M160,88 C130,72 118,40 148,32 C158,14 198,14 212,30 C242,26 260,48 242,68 C228,80 206,84 200,88 Z"
                        fill="#64748b" opacity="${stageIdx === 5 ? 0.42 : 0.78}" class="hotspot" data-comp="volcano.ash-plume"/>
                 </g>`
              : ""
          }
          <!-- Cone & strata -->
          <path d="M26,222 L160,88 L200,88 L334,222 Z" fill="#6b5344" stroke="#3f2e24" stroke-width="2.4" class="hotspot" data-comp="volcano.strata"/>
          <path d="M62,188 L164,116 L196,116 L298,188 L306,198 L54,198 Z" fill="#8d6e5a" opacity="0.7" class="hotspot" data-comp="volcano.strata"/>
          <path d="M96,156 L168,100 L192,100 L264,156 L272,164 L88,164 Z" fill="${stageIdx === 5 ? "#475569" : "#574235"}" opacity="0.78" class="hotspot" data-comp="volcano.strata"/>
          <!-- Bedrock -->
          <rect x="8" y="218" width="344" height="54" fill="#4b3b31"/>
          <!-- Magma chamber -->
          <g class="lava-glow ${playing ? "" : "paused"}" style="--eruption-dur:${dur}s;opacity:${magmaGlow}">
            <path d="M108,272 C102,232 136,208 180,208 C224,208 258,232 252,272 Z" fill="#dc2626" class="hotspot" data-comp="volcano.magma-chamber"/>
            <path d="M130,272 C126,242 150,220 180,220 C210,220 234,242 230,272 Z" fill="#f59e0b" class="hotspot" data-comp="volcano.magma-chamber"/>
            ${showGas ? `<circle cx="166" cy="236" r="4" fill="#fef08a"/><circle cx="192" cy="242" r="5" fill="#fef08a"/><circle cx="178" cy="228" r="3" fill="#fff"/>` : ""}
            <!-- Main Conduit -->
            <polygon points="${showRising ? "168,90 192,90" : "172,158 188,158"} 198,218 162,218" fill="#ea580c" class="hotspot" data-comp="volcano.conduit"/>
            <!-- Side Vent -->
            ${showRising ? `<path d="M190,164 L250,148 L256,158 L194,176 Z" fill="#ea580c" class="hotspot" data-comp="volcano.side-vent"/>` : ""}
            <!-- Lava Flow -->
            ${showLava ? `<path d="M160,88 L138,118 L118,142 L94,178 L108,184 L132,148 L152,122 L170,90 Z" fill="${stageIdx === 5 ? "#64748b" : "#f97316"}" class="hotspot" data-comp="volcano.lava-flow"/>` : ""}
          </g>
          <!-- Crater -->
          <ellipse cx="180" cy="89" rx="22" ry="6" fill="#991b1b" class="hotspot" data-comp="volcano.crater"/>
          <ellipse cx="180" cy="89" rx="14" ry="3.2" fill="${showPlume ? "#fef08a" : "#f97316"}" class="hotspot" data-comp="volcano.crater"/>
          ${
            showLabels
              ? `<g font-family="SF Mono, monospace" font-size="9.5" font-weight="700" fill="#1e293b">
                  <text x="180" y="252" text-anchor="middle" fill="#fef3c7">Magma Chamber</text>
                  <text x="206" y="138">Conduit</text>
                  <text x="260" y="156">Side Vent</text>
                  <text x="180" y="77" text-anchor="middle">Crater</text>
                  <text x="72" y="152">Lava Flow</text>
                  <text x="268" y="206" fill="#fef3c7">Strata</text>
                </g>`
              : ""
          }
        </svg>`
          : `
        <svg viewBox="0 0 360 280" width="360" height="280" role="img" aria-label="Volcano external view">
          <rect x="8" y="8" width="344" height="264" rx="14" fill="#eef4f8" stroke="#cbd5e1"/>
          ${showPlume ? `<path class="ash-rise ${playing ? "" : "paused"}" style="--eruption-dur:${dur}s" d="M162,88 C126,64 118,34 156,28 C172,14 206,18 220,34 C252,32 260,56 238,72 C222,82 204,86 198,88 Z" fill="#64748b" opacity="0.72"/>` : ""}
          <path d="M24,226 L118,144 L162,88 L198,88 L244,144 L336,226 Z" fill="#57473c" stroke="#3b2f27" stroke-width="2"/>
          <path d="M162,88 L142,126 L124,148 L102,190 L114,196 L138,154 L156,126 L172,90 Z" fill="${showLava ? (stageIdx === 5 ? "#64748b" : "#f97316") : "#6e5a4d"}"/>
          <rect x="8" y="224" width="344" height="48" fill="#3f6212" opacity="0.65"/>
          <ellipse cx="180" cy="88" rx="20" ry="5" fill="#991b1b"/>
        </svg>`;

      container.innerHTML = `<div style="display:flex;flex-direction:column;align-items:center;width:100%;padding:8px 12px;">
        ${body}
        <div class="timeline-bar" role="group" aria-label="6-stage eruption timeline">
          ${STAGES.map(
            (s, i) => `<button type="button" class="tl-step ${i === stageIdx ? "active" : ""}" data-stage="${i}">${s.short}</button>`
          ).join("")}
        </div>
        <div style="font-size:12px;color:var(--ink-secondary);margin-top:6px;text-align:center;"><strong>${stage.title}:</strong> ${stage.desc}</div>
      </div>
      <div class="viz-overlay-label" style="display:${showLabels ? "block" : "none"}">${view === "cutaway" ? "Cross-Section" : "External View"} · Simplified Educational Model</div>`;

      container.querySelectorAll(".hotspot").forEach((el) =>
        el.addEventListener("click", () => {
          selected = el.dataset.comp;
          if (callbacks.onSelect) callbacks.onSelect(selected);
        })
      );
      container.querySelectorAll("[data-stage]").forEach((b) =>
        b.addEventListener("click", () => {
          stageIdx = Number(b.dataset.stage);
          selected = STAGES[stageIdx].compId;
          render();
          if (callbacks.onSelect) callbacks.onSelect(selected);
        })
      );
    }

    function buildControls() {
      if (!controlsEl) return;
      controlsEl.innerHTML = `
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${view === "cutaway" ? "active" : ""}" data-view="cutaway">Cross-Section</button>
          <button type="button" class="ctrl-btn ${view === "external" ? "active" : ""}" data-view="external">External View</button>
        </div>
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${playing ? "active" : ""}" data-act="play">${playing ? "Pause" : "Play"}</button>
          <label class="ctrl-slider"><span>Speed ${speed.toFixed(1)}×</span><input type="range" min="0.5" max="2.5" step="0.25" value="${speed}" data-slider="spd" aria-label="Eruption animation speed" /></label>
          <button type="button" class="ctrl-btn" data-act="reset">Reset</button>
        </div>`;
      controlsEl.querySelectorAll("[data-view]").forEach((b) =>
        b.addEventListener("click", () => {
          view = b.dataset.view;
          buildControls();
          render();
        })
      );
      controlsEl.querySelector("[data-act='play']").addEventListener("click", () => {
        playing = !playing;
        buildControls();
        render();
      });
      controlsEl.querySelector("[data-slider='spd']").addEventListener("input", (e) => {
        speed = Number(e.target.value);
        controlsEl.querySelector(".ctrl-slider span").textContent = `Speed ${speed.toFixed(1)}×`;
        render();
      });
      controlsEl.querySelector("[data-act='reset']").addEventListener("click", reset);
    }

    function reset() {
      view = "cutaway";
      stageIdx = 3;
      playing = true;
      speed = 1;
      selected = null;
      buildControls();
      render();
    }

    buildControls();
    render();

    return {
      reset,
      setSelected(compId) {
        selected = compId;
        render();
      },
      setLabels(visible) {
        showLabels = visible;
        render();
      },
      togglePlay() {
        playing = !playing;
        buildControls();
        render();
      },
      destroy() {},
    };
  }

  return { mount, STAGES };
})();
