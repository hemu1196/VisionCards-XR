using UnityEngine;

namespace VisionCards.Animations
{
    /// <summary>
    /// Simplified educational heartbeat cycle pulse for the Human Heart module (VC-002).
    /// Demonstrates rhythmic filling, atrial contraction, ventricular contraction, and relaxation.
    /// Explicitly labeled as an educational simplification — NOT a clinical simulation.
    /// </summary>
    public class HeartAnimationController : MonoBehaviour, IModuleAnimator
    {
        [SerializeField] private bool playOnStart = false;
        [SerializeField, Range(0.4f, 2.5f)] private float speedMultiplier = 1f;
        [SerializeField] private float beatsPerMinute = 72f;

        private Transform _rootTarget;
        private Vector3 _baseScale = Vector3.one;
        private bool _isPlaying;
        private float _phase;
        private bool _initialized;

        public string AnimationTitle => "Heartbeat Cycle";
        public string DisclaimerText => "Simplified educational rhythm (~72 BPM scaled); NOT a clinical cardiac simulation. Blue blood coloring is symbolic.";
        public string CurrentStageLabel
        {
            get
            {
                if (!_isPlaying) return "Paused";
                float p = _phase % 1f;
                if (p < 0.20f) return "Atrial Systole (Filling Ventricles)";
                if (p < 0.50f) return "Ventricular Systole (Pumping Out)";
                return "Diastole (Relaxation & Refilling)";
            }
        }

        public bool IsPlaying => _isPlaying;
        public float SpeedMultiplier => speedMultiplier;

        private void Awake()
        {
            Initialize();
            _isPlaying = playOnStart;
        }

        public void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            _rootTarget = transform;
            _baseScale = _rootTarget.localScale;
        }

        private void Update()
        {
            if (!_isPlaying) return;
            float hz = (beatsPerMinute / 60f) * speedMultiplier;
            _phase += Time.deltaTime * hz;
            float p = _phase % 1f;

            // Lub-dub double bump envelope (subtle 4% contraction for comfortable VR viewing)
            float lub = Mathf.Exp(-Mathf.Pow((p - 0.14f) / 0.06f, 2f)) * 0.025f;
            float dub = Mathf.Exp(-Mathf.Pow((p - 0.36f) / 0.09f, 2f)) * 0.048f;
            float s = 1f + lub + dub;
            _rootTarget.localScale = _baseScale * s;
        }

        public void Play() => _isPlaying = true;
        public void Pause() => _isPlaying = false;
        public void TogglePlayPause() => _isPlaying = !_isPlaying;
        public void SetSpeed(float multiplier) => speedMultiplier = Mathf.Clamp(multiplier, 0.4f, 2.5f);

        public void Restart()
        {
            _phase = 0f;
            if (_initialized && _rootTarget != null) _rootTarget.localScale = _baseScale;
        }

        private void OnDisable()
        {
            if (_initialized && _rootTarget != null) _rootTarget.localScale = _baseScale;
        }
    }
}
