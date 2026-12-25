/* Skull Visualization — Interactive Front & Side Anatomical Illustrations
 * Note: Accurate separated 3D skull meshes are NOT bundled on MacBook; this module
 * uses clean vector front/lateral views and exposes a documented hook for future
 * optimized GLB models exported by the HP Victus / Blender pipeline.
 */
window.VCXR_VIZ = window.VCXR_VIZ || {};

window.VCXR_VIZ.skull = (() => {
  const EXTERNAL_MODEL_HOOK = { url: null };

  function registerExternalModel(glbUrl) {
    EXTERNAL_MODEL_HOOK.url = glbUrl;
  }

  const BONE_GROUPS = {
    cranial: new Set(["skull.cranium", "skull.frontal-bone", "skull.coronal-suture"]),
    facial: new Set(["skull.orbits", "skull.nasal-cavity", "skull.zygomatic-bone", "skull.maxilla", "skull.mandible"]),
  };

  function mount(container, controlsEl, callbacks = {}) {
    let view = "front"; // "front" | "side"
    let categoryFilter = "all"; // "all" | "cranial" | "facial"
    let selected = callbacks.initialComponent || null;
    let showLabels = callbacks.labelsVisible !== false;

    function op(id) {
      if (categoryFilter === "all") return 1;
      return BONE_GROUPS[categoryFilter].has(id) ? 1 : 0.25;
    }

    function pinColor(id) {
      return selected === id ? "#0e7c7b" : "#b45309";
    }

    function renderFront() {
      const pins = [
        ["skull.cranium", 180, 44, "Cranium"],
        ["skull.frontal-bone", 136, 76, "Frontal"],
        ["skull.coronal-suture", 224, 68, "Coronal Suture"],
        ["skull.orbits", 148, 146, "Orbit"],
        ["skull.nasal-cavity", 180, 186, "Nasal Cavity"],
        ["skull.zygomatic-bone", 236, 166, "Zygomatic"],
        ["skull.maxilla", 150, 214, "Maxilla"],
        ["skull.mandible", 180, 256, "Mandible"],
      ];
      return `
        <svg viewBox="0 0 360 300" width="360" height="300" role="img" aria-label="Human Skull front anatomical illustration">
          <circle cx="180" cy="148" r="122" fill="var(--bg-subtle)" stroke="var(--border)" stroke-dasharray="4 4"/>
          <!-- Cranium -->
          <path d="M104,142 C96,62 132,28 180,28 C228,28 264,62 256,142 C254,160 244,174 234,182 L222,204 L138,204 L126,182 C116,174 106,160 104,142 Z"
                fill="#f8fafc" stroke="#2d3a4f" stroke-width="3" opacity="${op("skull.cranium")}" class="hotspot" data-comp="skull.cranium"/>
          <!-- Frontal highlight -->
          <path d="M120,96 C126,56 150,42 180,42 C210,42 234,56 240,96 Q180,108 120,96 Z"
                fill="${selected === "skull.frontal-bone" ? "#cceae8" : "#eef2f6"}" stroke="#475569" stroke-width="1.2" opacity="${op("skull.frontal-bone")}" class="hotspot" data-comp="skull.frontal-bone"/>
          <!-- Coronal Suture -->
          <path d="M114,88 Q134,78 150,86 Q166,74 180,82 Q194,74 210,86 Q226,78 246,88"
                fill="none" stroke="${selected === "skull.coronal-suture" ? "#0e7c7b" : "#64748b"}" stroke-width="${selected === "skull.coronal-suture" ? "3.5" : "2"}" stroke-dasharray="4 3" opacity="${op("skull.coronal-suture")}" class="hotspot" data-comp="skull.coronal-suture"/>
          <!-- Zygomatic arches -->
          <path d="M106,154 Q118,176 138,172" fill="none" stroke="#2d3a4f" stroke-width="5" stroke-linecap="round" opacity="${op("skull.zygomatic-bone")}" class="hotspot" data-comp="skull.zygomatic-bone"/>
          <path d="M254,154 Q242,176 222,172" fill="none" stroke="#2d3a4f" stroke-width="5" stroke-linecap="round" opacity="${op("skull.zygomatic-bone")}" class="hotspot" data-comp="skull.zygomatic-bone"/>
          <!-- Orbits -->
          <ellipse cx="148" cy="146" rx="25" ry="22" fill="#1e293b" opacity="${op("skull.orbits")}" class="hotspot" data-comp="skull.orbits"/>
          <ellipse cx="212" cy="146" rx="25" ry="22" fill="#1e293b" opacity="${op("skull.orbits")}" class="hotspot" data-comp="skull.orbits"/>
          <!-- Nasal cavity -->
          <path d="M180,164 L167,196 Q180,204 193,196 Z" fill="#2d3a4f" opacity="${op("skull.nasal-cavity")}" class="hotspot" data-comp="skull.nasal-cavity"/>
          <line x1="180" y1="168" x2="180" y2="198" stroke="#94a3b8" stroke-width="1.8" opacity="${op("skull.nasal-cavity")}"/>
          <!-- Maxilla -->
          <rect x="148" y="206" width="64" height="16" rx="4" fill="#ffffff" stroke="#2d3a4f" stroke-width="2.2" opacity="${op("skull.maxilla")}" class="hotspot" data-comp="skull.maxilla"/>
          <!-- Mandible -->
          <path d="M134,198 L140,242 C144,262 158,270 180,270 C202,270 216,262 220,242 L226,198 L212,224 L148,224 Z"
                fill="#f1f5f9" stroke="#2d3a4f" stroke-width="2.8" stroke-linejoin="round" opacity="${op("skull.mandible")}" class="hotspot" data-comp="skull.mandible"/>
          <!-- Teeth dividers -->
          <g stroke="#64748b" stroke-width="1.2">
            <line x1="160" y1="206" x2="160" y2="232"/><line x1="170" y1="206" x2="170" y2="232"/>
            <line x1="180" y1="206" x2="180" y2="232"/><line x1="190" y1="206" x2="190" y2="232"/>
            <line x1="200" y1="206" x2="200" y2="232"/>
          </g>
          ${pins
            .map(([id, cx, cy, label], i) => {
              const show = categoryFilter === "all" || BONE_GROUPS[categoryFilter].has(id);
              return `<g class="hotspot" data-comp="${id}" opacity="${show ? 1 : 0.2}">
                <circle cx="${cx}" cy="${cy}" r="10" fill="${pinColor(id)}" stroke="#fff" stroke-width="2"/>
                <text x="${cx}" y="${cy + 3.5}" text-anchor="middle" font-family="SF Mono, monospace" font-size="10" font-weight="700" fill="#fff">${i + 1}</text>
                ${showLabels && selected === id ? `<text x="${cx}" y="${cy - 14}" text-anchor="middle" font-family="Avenir Next, sans-serif" font-size="10.5" font-weight="700" fill="var(--ink)">${label}</text>` : ""}
              </g>`;
            })
            .join("")}
        </svg>`;
    }

    function renderSide() {
      const pins = [
        ["skull.cranium", 196, 78, "Cranium"],
        ["skull.frontal-bone", 122, 86, "Frontal"],
        ["skull.coronal-suture", 172, 62, "Coronal Suture"],
        ["skull.orbits", 106, 146, "Orbit"],
        ["skull.zygomatic-bone", 142, 162, "Zygomatic"],
        ["skull.maxilla", 102, 200, "Maxilla"],
        ["skull.mandible", 132, 242, "Mandible"],
      ];
      return `
        <svg viewBox="0 0 360 300" width="360" height="300" role="img" aria-label="Human Skull lateral side illustration">
          <circle cx="180" cy="148" r="122" fill="var(--bg-subtle)" stroke="var(--border)" stroke-dasharray="4 4"/>
          <!-- Cranial vault (lateral) -->
          <path d="M108,142 C96,68 140,34 202,38 C258,42 288,88 282,146 C276,184 252,202 222,204 L182,198 L156,216 L112,214 L92,198 L108,164 Z"
                fill="#f8fafc" stroke="#2d3a4f" stroke-width="3" stroke-linejoin="round" opacity="${op("skull.cranium")}" class="hotspot" data-comp="skull.cranium"/>
          <!-- Coronal suture (vertical seam) -->
          <path d="M174,40 Q168,78 176,112 Q170,136 178,154" fill="none" stroke="${selected === "skull.coronal-suture" ? "#0e7c7b" : "#64748b"}" stroke-width="2.4" stroke-dasharray="4 3" opacity="${op("skull.coronal-suture")}" class="hotspot" data-comp="skull.coronal-suture"/>
          <!-- Orbit rim (side) -->
          <ellipse cx="108" cy="146" rx="14" ry="18" fill="#1e293b" opacity="${op("skull.orbits")}" class="hotspot" data-comp="skull.orbits"/>
          <!-- Ear canal -->
          <circle cx="204" cy="168" r="8" fill="#334155"/>
          <!-- Zygomatic arch -->
          <path d="M118,164 Q158,156 196,166" fill="none" stroke="#475569" stroke-width="6" stroke-linecap="round" opacity="${op("skull.zygomatic-bone")}" class="hotspot" data-comp="skull.zygomatic-bone"/>
          <!-- Mandible (hinged L-shape) -->
          <path d="M188,186 L192,232 C188,252 162,258 112,254 L94,244 L96,218 L156,220 L176,186 Z"
                fill="#e2e8f0" stroke="#2d3a4f" stroke-width="2.8" stroke-linejoin="round" opacity="${op("skull.mandible")}" class="hotspot" data-comp="skull.mandible"/>
          ${pins
            .map(([id, cx, cy, label], i) => {
              const show = categoryFilter === "all" || BONE_GROUPS[categoryFilter].has(id);
              return `<g class="hotspot" data-comp="${id}" opacity="${show ? 1 : 0.2}">
                <circle cx="${cx}" cy="${cy}" r="10" fill="${pinColor(id)}" stroke="#fff" stroke-width="2"/>
                <text x="${cx}" y="${cy + 3.5}" text-anchor="middle" font-family="SF Mono, monospace" font-size="10" font-weight="700" fill="#fff">${i + 1}</text>
                ${showLabels && selected === id ? `<text x="${cx}" y="${cy - 14}" text-anchor="middle" font-family="Avenir Next, sans-serif" font-size="10.5" font-weight="700" fill="var(--ink)">${label}</text>` : ""}
              </g>`;
            })
            .join("")}
        </svg>`;
    }

    function render() {
      container.innerHTML = (view === "front" ? renderFront() : renderSide()) +
        `<div class="viz-overlay-label" style="display:${showLabels ? "block" : "none"}">${view === "front" ? "Anterior (Front) View" : "Lateral (Side) View"} · SVG Anatomy${EXTERNAL_MODEL_HOOK.url ? " · GLB Linked" : " · 3D GLB Slot Ready"}</div>`;
      container.querySelectorAll(".hotspot").forEach((el) => {
        el.addEventListener("click", () => {
          selected = el.dataset.comp;
          render();
          if (callbacks.onSelect) callbacks.onSelect(selected);
        });
      });
    }

    function buildControls() {
      if (!controlsEl) return;
      controlsEl.innerHTML = `
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${view === "front" ? "active" : ""}" data-view="front">Front View</button>
          <button type="button" class="ctrl-btn ${view === "side" ? "active" : ""}" data-view="side">Side View</button>
        </div>
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${categoryFilter === "all" ? "active" : ""}" data-cat="all">All Bones</button>
          <button type="button" class="ctrl-btn ${categoryFilter === "cranial" ? "active" : ""}" data-cat="cranial">Cranial (8)</button>
          <button type="button" class="ctrl-btn ${categoryFilter === "facial" ? "active" : ""}" data-cat="facial">Facial (14)</button>
          <button type="button" class="ctrl-btn" data-act="reset">Reset</button>
        </div>`;
      controlsEl.querySelectorAll("[data-view]").forEach((b) =>
        b.addEventListener("click", () => {
          view = b.dataset.view;
          buildControls();
          render();
        })
      );
      controlsEl.querySelectorAll("[data-cat]").forEach((b) =>
        b.addEventListener("click", () => {
          categoryFilter = b.dataset.cat;
          buildControls();
          render();
        })
      );
      controlsEl.querySelector("[data-act='reset']").addEventListener("click", reset);
    }

    function reset() {
      view = "front";
      categoryFilter = "all";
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
      togglePlay() {},
      destroy() {},
    };
  }

  return { mount, registerExternalModel };
})();
