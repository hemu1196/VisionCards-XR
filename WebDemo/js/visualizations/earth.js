/* Earth Visualization — Featured Interactive 3D Three.js Globe (with full SVG Fallback)
 * Supports: rotation, zoom, complete globe, cross-section cutaway, exploded view,
 * adjustable layer separation, layer isolation, convection overlay, comparison bars, labels, reset.
 */
window.VCXR_VIZ = window.VCXR_VIZ || {};

window.VCXR_VIZ.earth = (() => {
  const LAYERS = [
    { key: "crust", compId: "earth.crust", label: "Crust", depth: "0–70 km", state: "Solid rock", temp: "15–400 °C", color: "#3b82f6", hex: 0x3b82f6, pct: 6 },
    { key: "mantle", compId: "earth.lower-mantle", label: "Mantle", depth: "70–2,890 km", state: "Solid (slow creep)", temp: "500–4,000 °C", color: "#c2410c", hex: 0xc2410c, pct: 46 },
    { key: "outer-core", compId: "earth.outer-core", label: "Outer Core", depth: "2,890–5,150 km", state: "Liquid Fe–Ni", temp: "4,000–5,500 °C", color: "#eab308", hex: 0xeab308, pct: 35 },
    { key: "inner-core", compId: "earth.inner-core", label: "Inner Core", depth: "5,150–6,371 km", state: "Solid Fe–Ni", temp: "5,000–6,000 °C", color: "#fef08a", hex: 0xfef08a, pct: 19 },
  ];

  function canUseWebGL() {
    if (!window.THREE) return false;
    try {
      const c = document.createElement("canvas");
      return !!(window.WebGLRenderingContext && (c.getContext("webgl") || c.getContext("experimental-webgl")));
    } catch {
      return false;
    }
  }

  function compToLayer(compId) {
    if (!compId) return "all";
    if (compId.includes("crust") || compId.includes("lithosphere")) return "crust";
    if (compId.includes("mantle") || compId.includes("asthenosphere")) return "mantle";
    if (compId.includes("outer-core")) return "outer-core";
    if (compId.includes("inner-core")) return "inner-core";
    return "all";
  }

  function mount(container, controlsEl, callbacks = {}) {
    let viewMode = "cutaway"; // "globe" | "cutaway" | "exploded"
    let isolated = compToLayer(callbacks.initialComponent);
    let separation = 0.55;
    let showLabels = callbacks.labelsVisible !== false;
    let showConvection = false;
    let showCompare = false;
    let playing = true;
    let zoom = 6.2;
    let rotX = 0.28;
    let rotY = 0.72;
    let raf = null;
    let renderer = null;
    let scene = null;
    let camera = null;
    let usingWebGL = canUseWebGL() && !callbacks.forceFallback;
    let cleanupEvents = () => {};

    // Clean Three.js references
    let group = null;
    let shellMeshes = {};
    let convectionGroup = null;
    let capGroup = null;

    function buildControls() {
      if (!controlsEl) return;
      controlsEl.innerHTML = `
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${viewMode === "globe" ? "active" : ""}" data-view="globe">Globe</button>
          <button type="button" class="ctrl-btn ${viewMode === "cutaway" ? "active" : ""}" data-view="cutaway">Cutaway</button>
          <button type="button" class="ctrl-btn ${viewMode === "exploded" ? "active" : ""}" data-view="exploded">Exploded</button>
          <button type="button" class="ctrl-btn ${showConvection ? "active" : ""}" data-act="convection">Convection</button>
          <button type="button" class="ctrl-btn ${showCompare ? "active" : ""}" data-act="compare">Compare</button>
        </div>
        <div class="ctrl-group">
          ${viewMode === "exploded" ? `<label class="ctrl-slider"><span>Split</span><input type="range" min="0.1" max="1.2" step="0.05" value="${separation}" data-slider="sep" aria-label="Layer separation" /></label>` : ""}
          <button type="button" class="ctrl-btn ${playing ? "active" : ""}" data-act="play">${playing ? "Pause" : "Play"}</button>
          <button type="button" class="ctrl-btn" data-act="reset">Reset</button>
        </div>`;

      controlsEl.querySelectorAll("[data-view]").forEach((b) =>
        b.addEventListener("click", () => {
          viewMode = b.dataset.view;
          buildControls();
          syncVisual();
        })
      );
      controlsEl.querySelector("[data-act='convection']").addEventListener("click", () => {
        showConvection = !showConvection;
        buildControls();
        syncVisual();
      });
      controlsEl.querySelector("[data-act='compare']").addEventListener("click", () => {
        showCompare = !showCompare;
        buildControls();
        renderOverlay();
      });
      controlsEl.querySelector("[data-act='play']").addEventListener("click", () => {
        playing = !playing;
        buildControls();
      });
      controlsEl.querySelector("[data-act='reset']").addEventListener("click", reset);
      const sepInput = controlsEl.querySelector("[data-slider='sep']");
      if (sepInput) {
        sepInput.addEventListener("input", (e) => {
          separation = Number(e.target.value);
          syncVisual();
        });
      }
    }

    function renderOverlay() {
      let existing = container.querySelector(".earth-compare-panel");
      if (!showCompare) {
        if (existing) existing.remove();
        return;
      }
      if (!existing) {
        existing = document.createElement("div");
        existing.className = "earth-compare-panel";
        existing.style.cssText =
          "position:absolute;bottom:10px;left:10px;right:10px;background:color-mix(in srgb,var(--bg-elevated) 95%,transparent);border:1px solid var(--border);border-radius:8px;padding:10px 12px;font-size:11.5px;z-index:4;";
        container.appendChild(existing);
      }
      existing.innerHTML = `<strong style="font-size:11px;font-family:var(--font-mono);color:var(--ink-muted)">LAYER THICKNESS COMPARISON (SCHEMATIC)</strong>
        <div class="compare-bars">
          ${LAYERS.map(
            (l) => `
            <div class="compare-row">
              <span>${l.label}</span>
              <div class="compare-track"><div class="compare-fill" style="width:${l.pct * 1.9}%;background:${l.color}"></div></div>
              <span class="mono" style="text-align:right;color:var(--ink-muted)">${l.depth}</span>
            </div>`
          ).join("")}
        </div>`;
    }

    function renderLabelBadge() {
      let lbl = container.querySelector(".viz-overlay-label");
      if (!lbl) {
        lbl = document.createElement("div");
        lbl.className = "viz-overlay-label";
        container.appendChild(lbl);
      }
      lbl.style.display = showLabels ? "block" : "none";
      const activeObj = LAYERS.find((l) => l.key === isolated);
      const rendererTag = usingWebGL ? "WebGL 3D · Drag to Rotate · Scroll to Zoom" : "SVG Fallback (WebGL Unavailable)";
      lbl.textContent = activeObj
        ? `${activeObj.label} (${activeObj.depth} · ${activeObj.state}) — ${rendererTag}`
        : `${rendererTag}`;
    }

    /* -------- Fallback High-Quality Interactive SVG Renderer -------- */
    function renderFallbackSVG() {
      const op = (k) => (isolated === "all" || isolated === k ? "1" : "0.22");
      const dx = viewMode === "exploded" ? Math.round(separation * 28) : 0;
      const showCut = viewMode !== "globe";
      const svg = `
        <svg viewBox="0 0 380 310" width="380" height="310" role="img" aria-label="Earth internal layers interactive diagram">
          <defs>
            <linearGradient id="earthOcean" x1="0" y1="0" x2="1" y2="1">
              <stop offset="0%" stop-color="#3b82f6"/>
              <stop offset="100%" stop-color="#1e40af"/>
            </linearGradient>
          </defs>
          <!-- Magnetic field lines -->
          <ellipse cx="190" cy="155" rx="158" ry="126" fill="none" stroke="#60a5fa" stroke-width="1.2" stroke-dasharray="5 6" opacity="0.45"/>
          <g transform="translate(${-dx * 0.45},0)">
            <circle cx="190" cy="155" r="118" fill="url(#earthOcean)" stroke="#1e3a5f" stroke-width="2" opacity="${op("crust")}" class="hotspot" data-comp="earth.crust"/>
            <path d="M110,104 Q138,84 156,106 Q168,132 142,150 Q126,158 118,184 Q138,200 130,226 Q98,202 88,158 Q86,124 110,104 Z" fill="#3f8262" opacity="${op("crust")}"/>
            <path d="M148,224 Q172,212 186,232 Q188,252 170,262 Q146,256 148,224 Z" fill="#3f8262" opacity="${op("crust")}"/>
          </g>
          ${
            showCut
              ? `
            <g transform="translate(${dx * 0.2}, ${-dx * 0.12})" class="hotspot" data-comp="earth.lower-mantle" opacity="${op("mantle")}">
              <path d="M190,155 L190,46 A109,109 0 0,1 299,155 Z" fill="#c2410c" stroke="#7c2d12" stroke-width="1.6"/>
              <path d="M190,155 L190,62 A93,93 0 0,1 283,155 Z" fill="#ea580c" opacity="0.8"/>
            </g>
            <g transform="translate(${dx * 0.55}, ${-dx * 0.28})" class="hotspot" data-comp="earth.outer-core" opacity="${op("outer-core")}">
              <path d="M190,155 L190,94 A61,61 0 0,1 251,155 Z" fill="#eab308" stroke="#a16207" stroke-width="1.5"/>
            </g>
            <g transform="translate(${dx * 0.9}, ${-dx * 0.44})" class="hotspot" data-comp="earth.inner-core" opacity="${op("inner-core")}">
              <circle cx="190" cy="155" r="28" fill="#fef08a" stroke="#ca8a04" stroke-width="2"/>
            </g>
            ${
              showConvection
                ? `<g stroke="#fef08a" stroke-width="2" fill="none" stroke-dasharray="4 3">
                    <path d="M214,108 Q232,92 246,112"/>
                    <path d="M236,136 Q262,130 264,148"/>
                   </g>`
                : ""
            }
          `
              : ""
          }
          ${
            showLabels && showCut
              ? `<g font-family="SF Mono, monospace" font-size="10.5" font-weight="700" fill="var(--ink)">
                  <text x="195" y="34">Crust</text>
                  <text x="275" y="72">Mantle</text>
                  <text x="260" y="128">Outer Core</text>
                  <text x="190" y="159" text-anchor="middle" fill="#713f12">Inner</text>
                </g>`
              : ""
          }
        </svg>`;
      const wrap = container.querySelector(".earth-svg-slot") || document.createElement("div");
      wrap.className = "earth-svg-slot";
      wrap.style.cssText = "display:flex;align-items:center;justify-content:center;width:100%;height:100%;";
      wrap.innerHTML = svg;
      if (!wrap.parentElement) container.appendChild(wrap);
      wrap.querySelectorAll(".hotspot").forEach((el) => {
        el.addEventListener("click", () => {
          const cid = el.dataset.comp;
          isolated = compToLayer(cid);
          renderFallbackSVG();
          renderLabelBadge();
          if (callbacks.onSelect) callbacks.onSelect(cid);
        });
      });
    }

    /* -------- Real Three.js 3D Globe Renderer -------- */
    function initThree() {
      const THREE = window.THREE;
      const w = Math.max(container.clientWidth || 500, 300);
      const h = Math.max(container.clientHeight || 380, 320);

      scene = new THREE.Scene();
      camera = new THREE.PerspectiveCamera(40, w / h, 0.1, 100);
      camera.position.set(0, 0.35, zoom);

      renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
      renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
      renderer.setSize(w, h);
      renderer.domElement.setAttribute("role", "img");
      renderer.domElement.setAttribute("aria-label", "Interactive 3D Earth layers globe");
      renderer.domElement.style.cursor = "grab";
      container.innerHTML = "";
      container.appendChild(renderer.domElement);

      // Clean studio lighting (no neon!)
      scene.add(new THREE.AmbientLight(0xffffff, 0.62));
      const key = new THREE.DirectionalLight(0xfff7ed, 1.05);
      key.position.set(5, 6, 7);
      scene.add(key);
      const rim = new THREE.DirectionalLight(0x93c5fd, 0.45);
      rim.position.set(-5, -2, -4);
      scene.add(rim);

      group = new THREE.Group();
      scene.add(group);

      // Build procedural continent texture on Canvas for realistic Earth surface
      const texCanvas = document.createElement("canvas");
      texCanvas.width = 512;
      texCanvas.height = 256;
      const ctx = texCanvas.getContext("2d");
      ctx.fillStyle = "#2563a8";
      ctx.fillRect(0, 0, 512, 256);
      ctx.fillStyle = "#3c8060";
      const landmasses = [
        [95, 75, 48, 34], [130, 145, 28, 42], [250, 72, 58, 28],
        [270, 128, 36, 46], [345, 86, 74, 38], [418, 170, 32, 22],
      ];
      landmasses.forEach(([x, y, rx, ry]) => {
        ctx.beginPath();
        ctx.ellipse(x, y, rx, ry, 0.2, 0, Math.PI * 2);
        ctx.fill();
      });
      // Subtle latitude grid
      ctx.strokeStyle = "rgba(255,255,255,0.12)";
      ctx.lineWidth = 1;
      for (let y = 32; y < 256; y += 32) {
        ctx.beginPath();
        ctx.moveTo(0, y);
        ctx.lineTo(512, y);
        ctx.stroke();
      }
      const earthTex = new THREE.CanvasTexture(texCanvas);

      // Helper: create sphere with optional quarter cutaway using phiLength
      const specs = [
        { key: "crust", r: 1.72, mat: new THREE.MeshStandardMaterial({ map: earthTex, roughness: 0.72, metalness: 0.05, side: THREE.DoubleSide, transparent: true, opacity: 1 }) },
        { key: "mantle", r: 1.56, mat: new THREE.MeshStandardMaterial({ color: 0xc2410c, roughness: 0.62, metalness: 0.08, side: THREE.DoubleSide, transparent: true, opacity: 1 }) },
        { key: "outer-core", r: 1.02, mat: new THREE.MeshStandardMaterial({ color: 0xeab308, emissive: 0x854d0e, emissiveIntensity: 0.35, roughness: 0.35, metalness: 0.25, side: THREE.DoubleSide, transparent: true, opacity: 1 }) },
        { key: "inner-core", r: 0.52, mat: new THREE.MeshStandardMaterial({ color: 0xfef08a, emissive: 0xf59e0b, emissiveIntensity: 0.5, roughness: 0.25, metalness: 0.3, transparent: true, opacity: 1 }) },
      ];

      shellMeshes = {};
      specs.forEach((s) => {
        const fullGeo = new THREE.SphereGeometry(s.r, 42, 28);
        const cutGeo = s.key === "inner-core"
          ? new THREE.SphereGeometry(s.r, 32, 24)
          : new THREE.SphereGeometry(s.r, 42, 28, 0, Math.PI * 1.5);
        const mesh = new THREE.Mesh(cutGeo, s.mat);
        mesh.userData = { fullGeo, cutGeo, radius: s.r, key: s.key };
        group.add(mesh);
        shellMeshes[s.key] = mesh;
      });

      // Convection arrows (simplified mantle circulation loops)
      convectionGroup = new THREE.Group();
      for (let i = 0; i < 6; i++) {
        const angle = (i / 6) * Math.PI * 1.4;
        const ringGeo = new THREE.TorusGeometry(0.18, 0.022, 8, 18);
        const ringMat = new THREE.MeshBasicMaterial({ color: 0xfde047 });
        const arrow = new THREE.Mesh(ringGeo, ringMat);
        arrow.position.set(Math.cos(angle) * 1.28, (i % 2 === 0 ? 0.35 : -0.35), Math.sin(angle) * 1.28);
        arrow.rotation.y = angle;
        convectionGroup.add(arrow);
      }
      group.add(convectionGroup);

      // Clean inner core equatorial glow ring
      capGroup = new THREE.Group();
      const magGeo = new THREE.TorusGeometry(2.15, 0.012, 8, 64);
      const magMat = new THREE.MeshBasicMaterial({ color: 0x60a5fa, transparent: true, opacity: 0.35 });
      const magRing = new THREE.Mesh(magGeo, magMat);
      magRing.rotation.x = Math.PI * 0.5;
      capGroup.add(magRing);
      group.add(capGroup);

      // Pointer drag-to-orbit & wheel zoom
      let dragging = false;
      let lastX = 0;
      let lastY = 0;

      const onDown = (e) => {
        dragging = true;
        lastX = e.clientX;
        lastY = e.clientY;
        renderer.domElement.style.cursor = "grabbing";
      };
      const onMove = (e) => {
        if (!dragging) return;
        rotY += (e.clientX - lastX) * 0.008;
        rotX = Math.max(-1.1, Math.min(1.1, rotX + (e.clientY - lastY) * 0.008));
        lastX = e.clientX;
        lastY = e.clientY;
      };
      const onUp = () => {
        dragging = false;
        renderer.domElement.style.cursor = "grab";
      };
      const onWheel = (e) => {
        e.preventDefault();
        zoom = Math.max(3.2, Math.min(8.2, zoom + e.deltaY * 0.003));
        camera.position.z = zoom;
      };
      const onResize = () => {
        if (!renderer || !container.clientWidth) return;
        const nw = container.clientWidth;
        const nh = Math.max(container.clientHeight || 380, 300);
        camera.aspect = nw / nh;
        camera.updateProjectionMatrix();
        renderer.setSize(nw, nh);
      };

      renderer.domElement.addEventListener("pointerdown", onDown);
      window.addEventListener("pointermove", onMove);
      window.addEventListener("pointerup", onUp);
      renderer.domElement.addEventListener("wheel", onWheel, { passive: false });
      window.addEventListener("resize", onResize);

      cleanupEvents = () => {
        renderer.domElement.removeEventListener("pointerdown", onDown);
        window.removeEventListener("pointermove", onMove);
        window.removeEventListener("pointerup", onUp);
        renderer.domElement.removeEventListener("wheel", onWheel);
        window.removeEventListener("resize", onResize);
      };

      const animate = () => {
        raf = requestAnimationFrame(animate);
        if (playing && !dragging) rotY += 0.0045;
        group.rotation.x = rotX;
        group.rotation.y = rotY;
        if (convectionGroup.visible && playing) {
          convectionGroup.children.forEach((m, idx) => {
            m.rotation.z += idx % 2 === 0 ? 0.035 : -0.035;
          });
        }
        renderer.render(scene, camera);
      };
      syncVisual();
      animate();
    }

    function syncVisual() {
      if (usingWebGL && shellMeshes.crust) {
        const order = ["crust", "mantle", "outer-core", "inner-core"];
        order.forEach((k, idx) => {
          const mesh = shellMeshes[k];
          mesh.geometry = viewMode === "globe" ? mesh.userData.fullGeo : mesh.userData.cutGeo;
          const isVis = isolated === "all" || isolated === k;
          mesh.material.opacity = isVis ? 1 : 0.14;
          mesh.material.depthWrite = isVis;
          // Exploded offset cleanly along diagonal axis
          const offset = viewMode === "exploded" ? (idx - 1.5) * separation * 0.95 : 0;
          mesh.position.set(offset, -offset * 0.15, offset * 0.3);
        });
        convectionGroup.visible = showConvection && viewMode !== "globe";
        if (camera) {
          const targetZ = viewMode === "exploded" ? Math.max(zoom, 7.6) : zoom;
          camera.position.z = targetZ;
        }
        renderLabelBadge();
        renderOverlay();
      } else {
        container.innerHTML = "";
        renderFallbackSVG();
        renderLabelBadge();
        renderOverlay();
      }
    }

    function reset() {
      viewMode = "cutaway";
      isolated = "all";
      separation = 0.55;
      showConvection = false;
      showCompare = false;
      playing = true;
      zoom = 6.2;
      rotX = 0.28;
      rotY = 0.72;
      buildControls();
      syncVisual();
    }

    // Boot
    try {
      if (usingWebGL) initThree();
      else syncVisual();
    } catch {
      usingWebGL = false;
      syncVisual();
    }
    buildControls();

    return {
      reset,
      setSelected(compId) {
        isolated = compToLayer(compId);
        syncVisual();
      },
      setLabels(visible) {
        showLabels = visible;
        if (!usingWebGL) renderFallbackSVG();
        renderLabelBadge();
      },
      togglePlay() {
        playing = !playing;
        buildControls();
      },
      destroy() {
        if (raf) cancelAnimationFrame(raf);
        cleanupEvents();
        if (scene) {
          scene.traverse((obj) => {
            if (obj.geometry) obj.geometry.dispose();
            if (obj.userData) {
              obj.userData.fullGeo?.dispose?.();
              obj.userData.cutGeo?.dispose?.();
            }
            if (obj.material) {
              obj.material.map?.dispose?.();
              obj.material.dispose?.();
            }
          });
        }
        if (renderer) {
          renderer.dispose();
          renderer = null;
        }
      },
    };
  }

  return { mount, LAYERS };
})();
