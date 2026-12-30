using UnityEngine;

namespace VisionCards.Animations
{
    /// <summary>
    /// Lightweight educational volcano eruption stage animator (VC-005).
    /// Cycles through 4 simplified stages using MaterialPropertyBlock emission pulses
    /// and a low-overdraw ParticleSystem ash/smoke plume (Quest 3 friendly).
    /// </summary>
    public class VolcanoEruptionController : MonoBehaviour, IModuleAnimator
    {
        public enum EruptionStage
        {
            MagmaPressure = 0,
            ConduitAscent = 1,
            EruptionPlume = 2,
            LavaFlowCooling = 3
        }

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly string[] StageNames =
        {
            "1/4 Magma Pressure Buildup",
            "2/4 Magma Rising in Conduit",
            "3/4 Summit Eruption & Ash Plume",
            "4/4 Lava Flow & Cooling"
        };

        [SerializeField] private bool playOnStart = true;
        [SerializeField, Range(0.25f, 3f)] private float speedMultiplier = 1f;
        [SerializeField] private float stageDurationSec = 3.2f;

        private Renderer _chamberR;
        private Renderer _conduitR;
        private Renderer _sideVentR;
        private Renderer _lavaR;
        private ParticleSystem _ashPlume;
        private MaterialPropertyBlock _mpb;

        private bool _isPlaying;
        private float _cycleTime;
        private bool _initialized;

        public string AnimationTitle => "Eruption Cycle";
        public string DisclaimerText => "Simplified educational eruption sequence; not a universal prediction model.";
        public string CurrentStageLabel => StageNames[(int)CurrentStage];
        public bool IsPlaying => _isPlaying;
        public float SpeedMultiplier => speedMultiplier;
        public EruptionStage CurrentStage => (EruptionStage)(Mathf.FloorToInt(_cycleTime / Mathf.Max(0.5f, stageDurationSec)) % 4);

        private void Awake()
        {
            Initialize();
            _isPlaying = playOnStart;
        }

        public void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            _mpb = new MaterialPropertyBlock();

            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                if (r.name == "Volcano_MagmaChamber") _chamberR = r;
                else if (r.name == "Volcano_Conduit") _conduitR = r;
                else if (r.name == "Volcano_SideVent") _sideVentR = r;
                else if (r.name == "Volcano_LavaFlow") _lavaR = r;
            }

            CreateAshPlume();
        }

        private void CreateAshPlume()
        {
            Transform crater = null;
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Volcano_Crater") { crater = t; break; }
            }

            var go = new GameObject("Volcano_AshPlume");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = crater != null ? crater.localPosition + Vector3.up * 0.008f : new Vector3(0f, 0.19f, 0f);

            _ashPlume = go.AddComponent<ParticleSystem>();
            var main = _ashPlume.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.03f, 0.065f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.032f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.32f, 0.29f, 0.28f, 0.72f), new Color(0.55f, 0.48f, 0.44f, 0.45f));
            main.maxParticles = 32; // Quest-safe low overdraw budget
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.gravityModifier = -0.02f;

            var emission = _ashPlume.emission;
            emission.rateOverTime = 0f;

            var shape = _ashPlume.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 20f;
            shape.radius = 0.008f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            var sizeLife = _ashPlume.sizeOverLifetime;
            sizeLife.enabled = true;
            sizeLife.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 2.1f)));

            var psr = go.GetComponent<ParticleSystemRenderer>();
            var shader = Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Sprites/Default");
            var mat = new Material(shader) { color = new Color(0.52f, 0.46f, 0.42f, 0.55f) };
            psr.sharedMaterial = mat;
            psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            psr.receiveShadows = false;
        }

        private void Update()
        {
            if (!_isPlaying) return;
            StepCycle(Time.deltaTime * speedMultiplier);
        }

        public void StepCycle(float dt)
        {
            if (!_initialized) Initialize();
            _cycleTime += dt;
            var stage = CurrentStage;
            float pulse = 0.5f + 0.5f * Mathf.Sin(_cycleTime * 4.5f);

            Color chamberHot = Color.Lerp(new Color(0.88f, 0.22f, 0.04f), new Color(1.00f, 0.55f, 0.12f), stage == EruptionStage.MagmaPressure ? pulse : 0.35f);
            Color conduitHot = Color.Lerp(new Color(0.65f, 0.18f, 0.06f), new Color(1.00f, 0.48f, 0.08f), stage >= EruptionStage.ConduitAscent && stage <= EruptionStage.EruptionPlume ? 0.5f + 0.5f * pulse : 0.25f);
            Color lavaHot = Color.Lerp(new Color(0.45f, 0.16f, 0.08f), new Color(1.00f, 0.52f, 0.08f), stage == EruptionStage.LavaFlowCooling ? 0.6f + 0.4f * pulse : (stage == EruptionStage.EruptionPlume ? 0.85f : 0.25f));

            ApplyTint(_chamberR, chamberHot);
            ApplyTint(_conduitR, conduitHot);
            ApplyTint(_sideVentR, conduitHot);
            ApplyTint(_lavaR, lavaHot);

            if (_ashPlume != null)
            {
                var em = _ashPlume.emission;
                em.rateOverTime = stage == EruptionStage.EruptionPlume ? 14f : (stage == EruptionStage.ConduitAscent ? 5f : (stage == EruptionStage.LavaFlowCooling ? 3f : 0.5f));
            }
        }

        private void ApplyTint(Renderer r, Color c)
        {
            if (r == null) return;
            r.GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, c);
            r.SetPropertyBlock(_mpb);
        }

        public void Play()
        {
            _isPlaying = true;
            if (_ashPlume != null) _ashPlume.Play();
        }

        public void Pause()
        {
            _isPlaying = false;
            if (_ashPlume != null) _ashPlume.Pause();
        }

        public void TogglePlayPause()
        {
            if (_isPlaying) Pause(); else Play();
        }

        public void Restart()
        {
            _cycleTime = 0f;
            if (_ashPlume != null) { _ashPlume.Clear(); _ashPlume.Play(); }
            StepCycle(0f);
        }

        public void SetSpeed(float multiplier) => speedMultiplier = Mathf.Clamp(multiplier, 0.25f, 3f);
    }
}
