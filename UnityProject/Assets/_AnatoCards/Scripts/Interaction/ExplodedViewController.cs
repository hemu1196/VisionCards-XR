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

        public float CurrentFactor => currentFactor;
        public float MaxOffsetMeters => maxOffsetMeters;
        public event Action<float> OnExplosionChanged;

        public void Configure(AnatomyModelController model, float maxOffset = 0.085f)
        {
            modelController = model;
            maxOffsetMeters = Mathf.Max(0.01f, maxOffset);
            currentFactor = 0f;
        }

        public void SetExplosionFactor(float factor)
        {
            currentFactor = Mathf.Clamp01(factor);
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

                // Slightly larger displacement for lower jaw and peripheral facial bones improves visual clarity.
                float multiplier = 1f;
                if (p.Metadata != null)
                {
                    if (p.Metadata.id == "SKL_MANDIBLE") multiplier = 1.25f;
                    else if (p.Metadata.category == "Teeth") multiplier = 1.35f;
                }

                p.Transform.localPosition = p.OriginalLocalPosition + p.ExplodeDirectionLocal * (maxOffsetMeters * multiplier * currentFactor);
            }

            OnExplosionChanged?.Invoke(currentFactor);
        }

        public void RestoreAssembled()
        {
            SetExplosionFactor(0f);
        }
    }
}
