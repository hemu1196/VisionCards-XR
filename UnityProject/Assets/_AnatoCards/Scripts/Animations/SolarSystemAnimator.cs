using System;
using System.Collections.Generic;
using UnityEngine;

namespace VisionCards.Animations
{
    /// <summary>
    /// Lightweight schematic Solar System orbital & axial rotation animator (VC-004).
    /// Uses scientifically informed relative order (Mercury fastest -> Neptune slowest)
    /// while explicitly noting that sizes, distances, and speeds are schematic.
    /// </summary>
    public class SolarSystemAnimator : MonoBehaviour, IModuleAnimator
    {
        [Serializable]
        private class PlanetOrbit
        {
            public string meshName;
            public string ringMeshName;
            public Transform planet;
            public Transform ring;
            public float orbitRadius;
            public float orbitDegPerSec;
            public float spinDegPerSec;
            public float startAngleDeg;
            public float currentAngleDeg;
            public float axialTiltDeg;
            public Vector3 baseOffset;
        }

        [SerializeField] private bool playOnStart = true;
        [SerializeField, Range(0.1f, 5f)] private float speedMultiplier = 1f;
        [SerializeField] private bool drawOrbitLines = true;

        private readonly List<PlanetOrbit> _orbits = new List<PlanetOrbit>();
        private readonly List<GameObject> _orbitLines = new List<GameObject>();
        private Transform _sun;
        private Transform _belt;
        private Vector3 _centerLocal;
        private bool _initialized;
        private bool _isPlaying;

        public string AnimationTitle => "Orbital Simulation";
        public string DisclaimerText => "Schematic scale: sizes, distances, and speeds are compressed for XR viewing.";
        public string CurrentStageLabel => _isPlaying ? $"Orbiting ({speedMultiplier:F1}x)" : "Paused";
        public bool IsPlaying => _isPlaying;
        public float SpeedMultiplier => speedMultiplier;

        private void Awake()
        {
            InitializeOrbits();
            _isPlaying = playOnStart;
        }

        public void InitializeOrbits()
        {
            if (_initialized) return;
            _initialized = true;
            _orbits.Clear();

            var map = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
            foreach (var tr in GetComponentsInChildren<Transform>(true))
            {
                if (!map.ContainsKey(tr.name)) map[tr.name] = tr;
            }

            map.TryGetValue("Solar_Sun", out _sun);
            map.TryGetValue("Solar_AsteroidBelt", out _belt);
            _centerLocal = _sun != null ? _sun.localPosition : Vector3.zero;

            // Schematic radii matching Blender export scale; relative speeds inspired by Keplerian ordering
            var specs = new (string body, string ring, float baseDegPerSec, float spinDegPerSec, float tiltDeg)[]
            {
                ("Solar_Mercury", null, 48.0f, 8.0f, 0.03f),
                ("Solar_Venus", null, 35.0f, -5.0f, 177.4f),   // retrograde spin
                ("Solar_Earth", null, 27.0f, 45.0f, 23.4f),
                ("Solar_Mars", null, 21.0f, 42.0f, 25.2f),
                ("Solar_Jupiter", null, 13.0f, 85.0f, 3.1f),
                ("Solar_Saturn", "Solar_SaturnRings", 9.0f, 75.0f, 26.7f),
                ("Solar_Uranus", "Solar_UranusRings", 6.2f, -50.0f, 97.8f), // sideways tilt
                ("Solar_Neptune", null, 4.5f, 55.0f, 28.3f)
            };

            foreach (var sp in specs)
            {
                if (!map.TryGetValue(sp.body, out var bodyTr) || bodyTr == null) continue;
                Transform ringTr = null;
                if (!string.IsNullOrEmpty(sp.ring)) map.TryGetValue(sp.ring, out ringTr);

                Vector3 rel = bodyTr.localPosition - _centerLocal;
                rel.y = 0f;
                float r = rel.magnitude;
                if (r < 0.005f) continue;

                float startAng = Mathf.Atan2(rel.z, rel.x) * Mathf.Rad2Deg;
                var po = new PlanetOrbit
                {
                    meshName = sp.body,
                    ringMeshName = sp.ring,
                    planet = bodyTr,
                    ring = ringTr,
                    orbitRadius = r,
                    orbitDegPerSec = sp.baseDegPerSec,
                    spinDegPerSec = sp.spinDegPerSec,
                    startAngleDeg = startAng,
                    currentAngleDeg = startAng,
                    axialTiltDeg = sp.tiltDeg,
                    baseOffset = bodyTr.localPosition - _centerLocal
                };
                _orbits.Add(po);

                if (drawOrbitLines) CreateOrbitLine(sp.body, r);
            }
        }

        private void CreateOrbitLine(string planetName, float radius)
        {
            const int segs = 64;
            var go = new GameObject($"OrbitPath_{planetName}");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = _centerLocal;
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.loop = true;
            lr.positionCount = segs;
            lr.startWidth = 0.0012f;
            lr.endWidth = 0.0012f;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(shader) { color = new Color(0.28f, 0.72f, 0.90f, 0.40f) };
            lr.sharedMaterial = mat;
            for (int i = 0; i < segs; i++)
            {
                float a = (2f * Mathf.PI * i) / segs;
                lr.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius));
            }
            _orbitLines.Add(go);
        }

        public void SetOrbitLinesVisible(bool visible)
        {
            foreach (var go in _orbitLines)
            {
                if (go != null) go.SetActive(visible);
            }
        }

        private void Update()
        {
            if (!_isPlaying) return;
            StepSimulation(Time.deltaTime * speedMultiplier);
        }

        public void StepSimulation(float dt)
        {
            if (!_initialized) InitializeOrbits();
            foreach (var po in _orbits)
            {
                if (po.planet == null) continue;
                po.currentAngleDeg = (po.currentAngleDeg + po.orbitDegPerSec * dt) % 360f;
                float rad = po.currentAngleDeg * Mathf.Deg2Rad;
                Vector3 pos = _centerLocal + new Vector3(Mathf.Cos(rad) * po.orbitRadius, po.baseOffset.y, Mathf.Sin(rad) * po.orbitRadius);
                po.planet.localPosition = pos;
                po.planet.localRotation = Quaternion.Euler(0f, 0f, po.axialTiltDeg) * Quaternion.Euler(0f, po.currentAngleDeg * 2.5f + po.spinDegPerSec * Time.time * 0.2f, 0f);
                if (po.ring != null)
                {
                    po.ring.localPosition = pos;
                    po.ring.localRotation = Quaternion.Euler(0f, 0f, po.axialTiltDeg);
                }
            }

            if (_sun != null) _sun.Rotate(Vector3.up, 8f * dt, Space.Self);
            if (_belt != null) _belt.Rotate(Vector3.up, 3.2f * dt, Space.Self);
        }

        public void Play() => _isPlaying = true;
        public void Pause() => _isPlaying = false;
        public void TogglePlayPause() => _isPlaying = !_isPlaying;
        public void SetSpeed(float multiplier) => speedMultiplier = Mathf.Clamp(multiplier, 0.1f, 5f);

        public void Restart()
        {
            if (!_initialized) InitializeOrbits();
            foreach (var po in _orbits)
            {
                po.currentAngleDeg = po.startAngleDeg;
                if (po.planet != null)
                {
                    po.planet.localPosition = _centerLocal + po.baseOffset;
                    po.planet.localRotation = Quaternion.identity;
                }
                if (po.ring != null)
                {
                    po.ring.localPosition = _centerLocal + po.baseOffset;
                    po.ring.localRotation = Quaternion.identity;
                }
            }
            if (_belt != null) _belt.localRotation = Quaternion.identity;
        }
    }
}
