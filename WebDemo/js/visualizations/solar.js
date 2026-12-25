/* Solar System Visualization — Live Orbital Canvas 2D
 * Includes: Sun + 8 planets, axial rotation indicator, elliptical orbits,
 * planet selection & focus zoom, pause/resume, speed slider, size comparison strip,
 * rotation vs. revolution explanation toggle, compressed-scale disclosure.
 */
window.VCXR_VIZ = window.VCXR_VIZ || {};

window.VCXR_VIZ.solar = (() => {
  const BODIES = [
    { key: "sun", compId: "solar-system.sun", name: "Sun", r: 0, size: 17, relDiam: 109, color: "#f59e0b", period: "—", speed: 0, spin: 0.015 },
    { key: "mercury", compId: "solar-system.mercury", name: "Mercury", r: 38, size: 3.4, relDiam: 0.38, color: "#94a3b8", period: "88 d", speed: 0.042, spin: 0.008 },
    { key: "venus", compId: "solar-system.venus", name: "Venus", r: 58, size: 5.2, relDiam: 0.95, color: "#eab308", period: "225 d", speed: 0.029, spin: -0.004 },
    { key: "earth", compId: "solar-system.earth", name: "Earth", r: 80, size: 5.8, relDiam: 1.0, color: "#3b82f6", period: "365 d", speed: 0.021, spin: 0.045 },
    { key: "mars", compId: "solar-system.mars", name: "Mars", r: 102, size: 4.5, relDiam: 0.53, color: "#ef4444", period: "687 d", speed: 0.015, spin: 0.042 },
    { key: "jupiter", compId: "solar-system.jupiter", name: "Jupiter", r: 138, size: 11.2, relDiam: 11.2, color: "#d9a066", period: "11.9 y", speed: 0.009, spin: 0.09 },
    { key: "saturn", compId: "solar-system.saturn", name: "Saturn", r: 172, size: 9.2, relDiam: 9.45, color: "#e2c799", period: "29.5 y", speed: 0.0062, spin: 0.08, ring: true },
    { key: "uranus", compId: "solar-system.uranus", name: "Uranus", r: 204, size: 6.8, relDiam: 4.0, color: "#67e8f9", period: "84 y", speed: 0.0042, spin: -0.05 },
    { key: "neptune", compId: "solar-system.neptune", name: "Neptune", r: 232, size: 6.4, relDiam: 3.88, color: "#60a5fa", period: "165 y", speed: 0.0031, spin: 0.055 },
  ];

  function mount(container, controlsEl, callbacks = {}) {
    let playing = true;
    let speedMult = 1;
    let showLabels = callbacks.labelsVisible !== false;
    let focusedComp = callbacks.initialComponent || null;
    let compareMode = false;
    let raf = null;

    const angles = BODIES.map((_, i) => i * 0.92 + 0.35);
    const spins = BODIES.map(() => 0);

    container.innerHTML = `<canvas width="560" height="360" style="width:100%;height:100%;max-height:390px;object-fit:contain;background:#0b172a;border-radius:8px;" role="img" aria-label="Interactive Solar System orbital simulation"></canvas>
      <div class="viz-overlay-label" style="display:${showLabels ? "block" : "none"}">Compressed Scale · Click any planet · Spin = Rotation · Path = Revolution</div>`;
    const canvas = container.querySelector("canvas");
    const ctx = canvas.getContext("2d");

    // Track last rendered screen coords for click picking
    let lastPositions = [];

    function drawComparePanel() {
      let existing = container.querySelector(".solar-compare");
      if (!compareMode) {
        if (existing) existing.remove();
        return;
      }
      if (!existing) {
        existing = document.createElement("div");
        existing.className = "solar-compare";
        existing.style.cssText =
          "position:absolute;bottom:10px;left:10px;right:10px;background:rgba(11,23,42,0.94);color:#e6eef8;border:1px solid #334e75;border-radius:8px;padding:10px 12px;font-size:11px;";
        container.appendChild(existing);
      }
      const planetsOnly = BODIES.slice(1);
      existing.innerHTML = `<strong style="font-family:var(--font-mono);color:#7dd3fc">RELATIVE DIAMETER (EARTH = 1.0×) · ROTATION VS. REVOLUTION</strong>
        <div style="display:flex;align-items:flex-end;justify-content:space-between;gap:6px;margin-top:8px;height:58px;">
          ${planetsOnly
            .map((p) => {
              const px = Math.max(5, Math.min(44, Math.sqrt(p.relDiam) * 12));
              return `<div style="text-align:center;flex:1">
                <div style="width:${px}px;height:${px}px;border-radius:50%;background:${p.color};margin:0 auto 4px"></div>
                <div style="font-size:9.5px">${p.name.slice(0, 3)} ${p.relDiam}×</div>
              </div>`;
            })
            .join("")}
        </div>
        <div style="font-size:10px;color:#9db6d6;margin-top:5px"><strong>Rotation:</strong> spinning on axis (day/night). <strong>Revolution:</strong> orbiting the Sun (year).</div>`;
    }

    function buildControls() {
      if (!controlsEl) return;
      controlsEl.innerHTML = `
        <div class="ctrl-group">
          <button type="button" class="ctrl-btn ${playing ? "active" : ""}" data-act="play">${playing ? "Pause" : "Play"}</button>
          <label class="ctrl-slider"><span>Speed ${speedMult.toFixed(1)}×</span><input type="range" min="0.2" max="3" step="0.2" value="${speedMult}" data-slider="speed" aria-label="Orbital simulation speed" /></label>
          <button type="button" class="ctrl-btn ${compareMode ? "active" : ""}" data-act="compare">Size Compare</button>
          <button type="button" class="ctrl-btn" data-act="reset">Reset</button>
        </div>
        <div class="ctrl-group">
          ${focusedComp ? `<button type="button" class="ctrl-btn" data-act="unfocus">Show Full System</button>` : ""}
        </div>`;
      controlsEl.querySelector("[data-act='play']").addEventListener("click", () => {
        playing = !playing;
        buildControls();
      });
      controlsEl.querySelector("[data-slider='speed']").addEventListener("input", (e) => {
        speedMult = Number(e.target.value);
        controlsEl.querySelector(".ctrl-slider span").textContent = `Speed ${speedMult.toFixed(1)}×`;
      });
      controlsEl.querySelector("[data-act='compare']").addEventListener("click", () => {
        compareMode = !compareMode;
        buildControls();
        drawComparePanel();
      });
      controlsEl.querySelector("[data-act='reset']").addEventListener("click", reset);
      const unf = controlsEl.querySelector("[data-act='unfocus']");
      if (unf) {
        unf.addEventListener("click", () => {
          focusedComp = null;
          buildControls();
        });
      }
    }

    canvas.addEventListener("click", (e) => {
      const rect = canvas.getBoundingClientRect();
      const sx = ((e.clientX - rect.left) / rect.width) * canvas.width;
      const sy = ((e.clientY - rect.top) / rect.height) * canvas.height;
      let hit = null;
      for (const p of lastPositions) {
        if (Math.hypot(sx - p.x, sy - p.y) <= Math.max(12, p.size + 6)) {
          hit = p;
          break;
        }
      }
      if (hit) {
        focusedComp = hit.compId;
        buildControls();
        if (callbacks.onSelect) callbacks.onSelect(hit.compId);
      }
    });

    function frame() {
      raf = requestAnimationFrame(frame);
      const w = canvas.width;
      const h = canvas.height;
      const cx = w / 2;
      const cy = h / 2;

      ctx.fillStyle = "#0b172a";
      ctx.fillRect(0, 0, w, h);

      // Subtle deterministic starfield
      ctx.fillStyle = "rgba(255,255,255,0.6)";
      for (let i = 0; i < 42; i++) {
        ctx.fillRect((i * 89) % w, (i * 53) % h, i % 5 === 0 ? 1.8 : 1.1, i % 5 === 0 ? 1.8 : 1.1);
      }

      // Focus zoom transform
      const focusIdx = BODIES.findIndex((b) => b.compId === focusedComp);
      let zoomFactor = focusIdx >= 0 ? 1.55 : 1.0;
      let tx = 0;
      let ty = 0;

      if (playing) {
        BODIES.forEach((b, i) => {
          angles[i] += b.speed * speedMult;
          spins[i] += b.spin * speedMult;
        });
      }

      if (focusIdx > 0) {
        const fb = BODIES[focusIdx];
        tx = Math.cos(angles[focusIdx]) * fb.r * 0.48;
        ty = Math.sin(angles[focusIdx]) * fb.r * 0.65 * 0.48;
      }

      // Asteroid belt
      ctx.save();
      ctx.setLineDash([2, 6]);
      ctx.strokeStyle = "rgba(148,163,184,0.34)";
      ctx.lineWidth = 2;
      ctx.beginPath();
      ctx.ellipse(cx - tx, cy - ty, 120 * zoomFactor, 120 * 0.64 * zoomFactor, 0, 0, Math.PI * 2);
      ctx.stroke();
      ctx.restore();

      // Orbits
      BODIES.slice(1).forEach((b) => {
        const isSel = b.compId === focusedComp;
        ctx.strokeStyle = isSel ? "rgba(44,177,170,0.85)" : "rgba(148,163,184,0.2)";
        ctx.lineWidth = isSel ? 1.8 : 1;
        ctx.beginPath();
        ctx.ellipse(cx - tx, cy - ty, b.r * zoomFactor, b.r * 0.64 * zoomFactor, 0, 0, Math.PI * 2);
        ctx.stroke();
      });

      lastPositions = [];
      BODIES.forEach((b, i) => {
        const x = b.r === 0 ? cx - tx : cx - tx + Math.cos(angles[i]) * b.r * zoomFactor;
        const y = b.r === 0 ? cy - ty : cy - ty + Math.sin(angles[i]) * b.r * 0.64 * zoomFactor;
        const rad = b.size * (b.r === 0 ? 1 : Math.min(1.3, zoomFactor));
        lastPositions.push({ x, y, size: rad, compId: b.compId });

        if (b.key === "sun") {
          const glow = ctx.createRadialGradient(x, y, 6, x, y, 38);
          glow.addColorStop(0, "#fef08a");
          glow.addColorStop(0.45, "rgba(245,158,11,0.55)");
          glow.addColorStop(1, "rgba(245,158,11,0)");
          ctx.fillStyle = glow;
          ctx.beginPath();
          ctx.arc(x, y, 38, 0, Math.PI * 2);
          ctx.fill();
        }

        if (b.ring) {
          ctx.save();
          ctx.translate(x, y);
          ctx.rotate(-0.28);
          ctx.strokeStyle = "rgba(240,223,188,0.88)";
          ctx.lineWidth = 2.2;
          ctx.beginPath();
          ctx.ellipse(0, 0, rad * 1.95, rad * 0.56, 0, 0, Math.PI * 2);
          ctx.stroke();
          ctx.restore();
        }

        ctx.fillStyle = b.color;
        ctx.beginPath();
        ctx.arc(x, y, rad, 0, Math.PI * 2);
        ctx.fill();

        // Axial spin tick mark (shows rotation clearly)
        ctx.strokeStyle = b.key === "sun" ? "#92400e" : "rgba(255,255,255,0.75)";
        ctx.lineWidth = 1.4;
        ctx.beginPath();
        ctx.moveTo(x, y);
        ctx.lineTo(x + Math.cos(spins[i]) * rad * 0.85, y + Math.sin(spins[i]) * rad * 0.85);
        ctx.stroke();

        if (b.compId === focusedComp) {
          ctx.strokeStyle = "#2cb1aa";
          ctx.lineWidth = 2;
          ctx.beginPath();
          ctx.arc(x, y, rad + 6, 0, Math.PI * 2);
          ctx.stroke();
        }

        if (showLabels) {
          ctx.fillStyle = b.compId === focusedComp ? "#7dd3fc" : "rgba(226,232,240,0.88)";
          ctx.font = "600 10.5px 'Avenir Next', sans-serif";
          ctx.textAlign = "center";
          ctx.fillText(b.name, x, y - rad - 6);
        }
      });
    }

    function reset() {
      playing = true;
      speedMult = 1;
      focusedComp = null;
      compareMode = false;
      buildControls();
      drawComparePanel();
    }

    buildControls();
    drawComparePanel();
    frame();

    return {
      reset,
      setSelected(compId) {
        focusedComp = compId;
        buildControls();
      },
      setLabels(visible) {
        showLabels = visible;
        const lbl = container.querySelector(".viz-overlay-label");
        if (lbl) lbl.style.display = visible ? "block" : "none";
      },
      togglePlay() {
        playing = !playing;
        buildControls();
      },
      destroy() {
        if (raf) cancelAnimationFrame(raf);
      },
    };
  }

  return { mount, BODIES };
})();
