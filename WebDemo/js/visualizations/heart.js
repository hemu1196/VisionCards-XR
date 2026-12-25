/* Heart Visualization — Interactive Cutaway SVG with Guided Circulation Sequence
 * Explicitly labeled educational simulation — NOT a medical diagnostic tool.
 */
window.VCXR_VIZ = window.VCXR_VIZ || {};

window.VCXR_VIZ.heart = (() => {
  const FLOW_SEQUENCE = [
    { compId: "heart.vena-cava", label: "1. Vena Cava", desc: "Oxygen-poor blood returns from body." },
    { compId: "heart.right-atrium", label: "2. Right Atrium", desc: "Collects venous blood." },
    { compId: "heart.right-ventricle", label: "3. Right Ventricle", desc: "Pumps blood toward the lungs." },
    { compId: "heart.pulmonary-artery", label: "4. Pulmonary Artery", desc: "Carries low-O₂ blood to lungs." },
    { compId: "heart.left-atrium", label: "5. Left Atrium", desc: "Receives fresh O₂-rich blood." },
    { compId: "heart.left-ventricle", label: "6. Left Ventricle", desc: "Thickest wall drives systemic flow." },
    { compId: "heart.aorta", label: "7. Aorta", desc: "Distributes O₂-rich blood to body." },
  ];

  function mount(container, controlsEl, callbacks = {}) {
    let bpm = 72;
    let playing = true;
    let showLabels = callbacks.labelsVisible !== false;
    let selected = callbacks.initialComponent || null;
    let flowIdx = -1;
    let flowTimer = null;

    function strokeFor(id) {
      return selected === id ? "#0e7c7b" : "#ffffff";
    }

    function stopFlow() {
      if (flowTimer) {
        clearInterval(flowTimer);
        flowTimer = null;
      }
      flowIdx = -1;
    }

    function startFlow() {
      stopFlow();
      flowIdx = 0;
      selected = FLOW_SEQUENCE[0].compId;
      render();
      if (callbacks.onSelect) callbacks.onSelect(selected);
      flowTimer = setInterval(() => {
        flowIdx = (flowIdx + 1) % FLOW_SEQUENCE.length;
        selected = FLOW_SEQUENCE[flowIdx].compId;
        render();
        if (callbacks.onSelect) callbacks.onSelect(selected);
      }, 2100);
      buildControls();
    }

    function render() {
      const dur = (60 / bpm).toFixed(2);
      const stepBanner = flowIdx >= 0
        ? `<div style="position:absolute;bottom:10px;left:10px;right:10px;background:color-mix(in srgb,var(--bg-elevated) 95%,transparent);border:1px solid var(--teal);border-radius:7px;padding:7px 10px;font-size:12px;"><strong>${FLOW_SEQUENCE[flowIdx].label}:</strong> ${FLOW_SEQUENCE[flowIdx].desc}</div>`
        : "";
      container.innerHTML = `
        <div class="heart-pulse ${playing ? "" : "paused"}" style="--beat-dur:${dur}s">
          <svg viewBox="0 0 320 290" width="320" height="290" role="img" aria-label="Interactive Human Heart cutaway diagram">
            <circle cx="160" cy="148" r="120" fill="#fbf0f2" stroke="#e5c8d0" stroke-dasharray="4 4"/>
            <!-- Vena Cava -->
            <path d="M104,40 L104,108 L128,108 L128,40 Z" fill="#3b6e9c" stroke="${strokeFor("heart.vena-cava")}" stroke-width="${selected === "heart.vena-cava" ? 4 : 2.2}" class="hotspot" data-comp="heart.vena-cava"/>
            <!-- Aorta -->
            <path d="M148,118 C144,54 190,26 218,48 C234,60 230,86 218,98 L200,84 C208,74 206,66 198,62 C186,56 170,68 170,118 Z"
                  fill="#c0394d" stroke="${strokeFor("heart.aorta")}" stroke-width="${selected === "heart.aorta" ? 4 : 2.2}" class="hotspot" data-comp="heart.aorta"/>
            <!-- Pulmonary Artery -->
            <path d="M150,112 C150,82 184,74 226,80 L226,96 C192,92 168,94 168,116 Z"
                  fill="#4b80af" stroke="${strokeFor("heart.pulmonary-artery")}" stroke-width="${selected === "heart.pulmonary-artery" ? 4 : 2.2}" class="hotspot" data-comp="heart.pulmonary-artery"/>
            <!-- Heart Outer Shell -->
            <path d="M160,110 C118,82 66,104 74,160 C80,214 134,254 168,270 C204,248 250,204 244,146 C240,104 194,88 160,110 Z"
                  fill="#a63a50" stroke="#631c2a" stroke-width="3"/>
            <!-- Right Atrium -->
            <path d="M108,136 C110,122 140,122 146,144 L148,166 C124,172 104,158 108,136 Z"
                  fill="#4b80af" stroke="${strokeFor("heart.right-atrium")}" stroke-width="${selected === "heart.right-atrium" ? 4 : 1.8}" class="hotspot" data-comp="heart.right-atrium"/>
            <!-- Right Ventricle -->
            <path d="M110,174 C126,174 146,176 150,188 L158,236 C136,220 114,200 110,174 Z"
                  fill="#3b6e9c" stroke="${strokeFor("heart.right-ventricle")}" stroke-width="${selected === "heart.right-ventricle" ? 4 : 1.8}" class="hotspot" data-comp="heart.right-ventricle"/>
            <!-- Left Atrium -->
            <path d="M174,140 C176,124 210,124 214,144 L212,166 C192,172 174,162 174,140 Z"
                  fill="#d9576b" stroke="${strokeFor("heart.left-atrium")}" stroke-width="${selected === "heart.left-atrium" ? 4 : 1.8}" class="hotspot" data-comp="heart.left-atrium"/>
            <!-- Left Ventricle (thick muscular wall) -->
            <path d="M172,176 C190,174 212,174 214,188 C212,214 192,236 172,248 Z"
                  fill="#c74358" stroke="${strokeFor("heart.left-ventricle")}" stroke-width="${selected === "heart.left-ventricle" ? 4 : 1.8}" class="hotspot" data-comp="heart.left-ventricle"/>
            <!-- Valves highlight nodes -->
            <circle cx="144" cy="171" r="6" fill="#fef3c7" stroke="${selected === "heart.valves" ? "#0e7c7b" : "#92400e"}" stroke-width="2" class="hotspot" data-comp="heart.valves"/>
            <circle cx="182" cy="172" r="6" fill="#fef3c7" stroke="${selected === "heart.valves" ? "#0e7c7b" : "#92400e"}" stroke-width="2" class="hotspot" data-comp="heart.valves"/>
            ${
              showLabels
                ? `<g font-family="SF Mono, monospace" font-size="9.5" font-weight="700" fill="#0f1f3d">
                    <text x="116" y="32" text-anchor="middle">Vena Cava</text>
                    <text x="216" y="28" text-anchor="middle">Aorta</text>
                    <text x="242" y="92">Pulm. Art.</text>
                    <text x="128" y="150" text-anchor="middle" fill="#fff">RA</text>
                    <text x="134" y="204" text-anchor="middle" fill="#fff">RV</text>
                    <text x="194" y="150" text-anchor="middle" fill="#fff">LA</text>
                    <text x="194" y="208" text-anchor="middle" fill="#fff">LV</text>
                    <text x="160" y="283" text-anchor="middle" fill="#475569">Blue = Low O₂ · Red = High O₂ (diagram convention)</text>
                  </g>`
                : ""
            }
          </svg>
        </div>
        <div class="viz-overlay-label" style="display:${showLabels ? "block" : "none"}">${bpm} BPM · Educational simulation (not medical)</div>
        ${stepBanner}`;
      container.querySelectorAll(".hotspot").forEach((el) => {
        el.addEventListener("click", () => {
          stopFlow();
          selected = el.dataset.comp;
          buildControls();
          render();
          if (callbacks.onSelect) callbacks.onSelect(selected);
        });
      });
    }

    function buildControls() {
      if (!controlsEl) return;
      controlsEl.innerHTML = `
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${playing ? "active" : ""}" data-act="play">${playing ? "Pause Beat" : "Play Beat"}</button>
          <label class="ctrl-slider"><span>${bpm} BPM</span><input type="range" min="50" max="170" step="2" value="${bpm}" data-slider="bpm" aria-label="Educational heartbeat BPM" /></label>
          <button type="button" class="ctrl-btn ${flowIdx >= 0 ? "active" : ""}" data-act="flow">${flowIdx >= 0 ? "Stop Flow" : "Guided Blood Flow"}</button>
          <button type="button" class="ctrl-btn" data-act="reset">Reset</button>
        </div>`;
      controlsEl.querySelector("[data-act='play']").addEventListener("click", () => {
        playing = !playing;
        buildControls();
        render();
      });
      controlsEl.querySelector("[data-slider='bpm']").addEventListener("input", (e) => {
        bpm = Number(e.target.value);
        controlsEl.querySelector(".ctrl-slider span").textContent = `${bpm} BPM`;
        const pulse = container.querySelector(".heart-pulse");
        if (pulse) pulse.style.setProperty("--beat-dur", (60 / bpm).toFixed(2) + "s");
        const lbl = container.querySelector(".viz-overlay-label");
        if (lbl) lbl.textContent = `${bpm} BPM · Educational simulation (not medical)`;
      });
      controlsEl.querySelector("[data-act='flow']").addEventListener("click", () => {
        if (flowIdx >= 0) {
          stopFlow();
          buildControls();
          render();
        } else {
          startFlow();
        }
      });
      controlsEl.querySelector("[data-act='reset']").addEventListener("click", reset);
    }

    function reset() {
      stopFlow();
      bpm = 72;
      playing = true;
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
      destroy() {
        stopFlow();
      },
    };
  }

  return { mount, FLOW_SEQUENCE };
})();
