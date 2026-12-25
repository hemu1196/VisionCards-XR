using System;
using AnatoCards.Anatomy;
using UnityEngine;

namespace AnatoCards.Interaction
{
    /// <summary>
    /// Reversible exploded-view controller translating each bone outward along its cached radial
    /// direction in model-root local space. Factor 0 guarantees exact restoration of baseline positions.
    /// </summary>
    public class ExplodedViewController : MonoBehaviour
    {
        [SerializeField] private AnatomyModelController modelController;
        [SerializeField] private float maxOffsetMeters = 0.085f;
        [Range(0f, 1f)] [SerializeField] private float currentFactor;
        [SerializeField] private float smoothSpeed = 8f;

        private float _targetFactor;
        private bool _isAnimating;

        public float CurrentFactor => currentFactor;
        public float TargetFactor => _targetFactor;
        public float MaxOffsetMeters => maxOffsetMeters;
        public event Action<float> OnExplosionChanged;

        public void Configure(AnatomyModelController model, float maxOffset = 0.085f)
        {
            modelController = model;
            maxOffsetMeters = Mathf.Max(0.01f, maxOffset);
            currentFactor = 0f;
            _targetFactor = 0f;
            _isAnimating = false;
        }

        public void SetExplosionFactor(float factor)
        {
            _targetFactor = Mathf.Clamp01(factor);
            currentFactor = _targetFactor;
            _isAnimating = false;
            ApplyFactor(currentFactor);
        }

        public void AnimateToFactor(float factor)
        {
            _targetFactor = Mathf.Clamp01(factor);
            _isAnimating = Mathf.Abs(_targetFactor - currentFactor) > 0.001f;
            if (!_isAnimating) ApplyFactor(_targetFactor);
        }

        private void Update()
        {
            if (!_isAnimating) return;
            currentFactor = Mathf.MoveTowards(currentFactor, _targetFactor, Time.unscaledDeltaTime * (smoothSpeed * 0.25f));
            ApplyFactor(currentFactor);
            if (Mathf.Abs(currentFactor - _targetFactor) <= 0.0005f)
            {
                currentFactor = _targetFactor;
                ApplyFactor(currentFactor);
                _isAnimating = false;
            }
        }

        private void ApplyFactor(float f)
        {
            if (modelController == null)
            {
                return;
            }

            var parts = modelController.Parts;
            for (int i = 0; i < parts.Count; i++)
            {
                var p = parts[i];
                if (p.Transform == null)
                {
                    continue;
                }

                float multiplier = 1f;
                if (p.Metadata != null)
                {
                    if (p.Metadata.id == "SKL_MANDIBLE") multiplier = 1.25f;
                    else if (p.Metadata.category == "Teeth") multiplier = 1.35f;
                    else if (p.Metadata.category == "Valves") multiplier = 1.15f;
                }

                p.Transform.localPosition = p.OriginalLocalPosition + p.ExplodeDirectionLocal * (maxOffsetMeters * multiplier * f);
            }

            OnExplosionChanged?.Invoke(f);
        }

        public void RestoreAssembled()
        {
            SetExplosionFactor(0f);
        }
    }
}
