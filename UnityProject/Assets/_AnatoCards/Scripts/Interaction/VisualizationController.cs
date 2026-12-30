using System;
using System.Collections.Generic;
using AnatoCards.Anatomy;
using AnatoCards.Core;
using UnityEngine;

namespace AnatoCards.Interaction
{
    /// <summary>
    /// Centralizes Phase 2 URP visualization states using shared materials + MaterialPropertyBlock
    /// (zero runtime material cloning / memory leaks):
    /// - Cross-section clipping plane (Off / Horizontal / Vertical)
    /// - Transparency mode (selected structure or surrounding anatomy)
    /// - Natural vs Educational Color-Coded mode with consistent legend colors
    /// - Crisp cyan selection highlight
    /// </summary>
    public class VisualizationController : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
        private static readonly int ClipEnabledId = Shader.PropertyToID("_ClipEnabled");
        private static readonly int ClipPlaneId = Shader.PropertyToID("_ClipPlane");
        private static readonly int CutCapColorId = Shader.PropertyToID("_CutCapColor");

        private static readonly Color HighlightColor = new Color(0.16f, 0.78f, 0.96f, 1.0f);
        private static readonly Color HighlightEmission = new Color(0.05f, 0.30f, 0.44f, 1.0f);
        private static readonly Color CutBoundaryColor = new Color(0.12f, 0.85f, 0.94f, 1.0f);

        private readonly Dictionary<string, Color> CategoryPalette = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
        {
            // Skull
            { "Neurocranium", new Color(0.24f, 0.62f, 0.92f, 1.0f) },
            { "Viscerocranium", new Color(0.92f, 0.64f, 0.28f, 1.0f) },
            { "Teeth", new Color(0.94f, 0.95f, 0.82f, 1.0f) },
            // Heart
            { "Right Heart", new Color(0.32f, 0.52f, 0.88f, 1.0f) },
            { "Left Heart", new Color(0.86f, 0.26f, 0.28f, 1.0f) },
            { "Valves", new Color(0.94f, 0.80f, 0.32f, 1.0f) },
            { "Great Vessels", new Color(0.42f, 0.72f, 0.92f, 1.0f) },
            { "Cardiac Muscle", new Color(0.72f, 0.28f, 0.44f, 1.0f) },
            // Brain
            { "Frontal Lobe", new Color(0.32f, 0.66f, 0.94f, 1.0f) },
            { "Parietal Lobe", new Color(0.42f, 0.82f, 0.56f, 1.0f) },
            { "Temporal Lobe", new Color(0.94f, 0.72f, 0.28f, 1.0f) },
            { "Occipital Lobe", new Color(0.82f, 0.44f, 0.76f, 1.0f) },
            { "Cerebellum", new Color(0.88f, 0.46f, 0.36f, 1.0f) },
            { "Brainstem", new Color(0.90f, 0.86f, 0.62f, 1.0f) },
            { "Limbic & Commissure", new Color(0.56f, 0.48f, 0.88f, 1.0f) },
            { "Deep Nuclei", new Color(0.92f, 0.52f, 0.62f, 1.0f) },
            { "Ventricles", new Color(0.24f, 0.84f, 0.92f, 1.0f) },
            { "Pituitary", new Color(0.94f, 0.38f, 0.42f, 1.0f) },
            // Earth (VC-003)
            { "Crust", new Color(0.24f, 0.60f, 0.88f, 1.0f) },
            { "Mantle", new Color(0.86f, 0.34f, 0.16f, 1.0f) },
            { "Outer Core", new Color(0.98f, 0.64f, 0.12f, 1.0f) },
            { "Inner Core", new Color(1.00f, 0.92f, 0.46f, 1.0f) },
            // Solar System (VC-004)
            { "Star", new Color(1.00f, 0.72f, 0.15f, 1.0f) },
            { "Rocky Planet", new Color(0.76f, 0.50f, 0.34f, 1.0f) },
            { "Gas Giant", new Color(0.86f, 0.72f, 0.48f, 1.0f) },
            { "Ice Giant", new Color(0.36f, 0.70f, 0.90f, 1.0f) },
            { "Minor Bodies", new Color(0.55f, 0.53f, 0.50f, 1.0f) },
            // Volcano (VC-005)
            { "Internal Plumbing", new Color(0.98f, 0.38f, 0.10f, 1.0f) },
            { "Eruption Products", new Color(1.00f, 0.56f, 0.12f, 1.0f) },
            { "Surface Structure", new Color(0.54f, 0.36f, 0.28f, 1.0f) },
            { "Volcanic Cone", new Color(0.52f, 0.44f, 0.40f, 1.0f) },
            { "Host Geology", new Color(0.28f, 0.28f, 0.30f, 1.0f) },
        };

        [SerializeField] private Material sharedOpaqueMaterial;
        [SerializeField] private Material sharedTransparentMaterial;

        private AnatomyModelController _model;
        private BonePart _selectedPart;
        private HashSet<BonePart> _highlightedGroup = new HashSet<BonePart>();
        private HashSet<BonePart> _transparentParts = new HashSet<BonePart>();
        private MaterialPropertyBlock _mpb;

        private VisualizationMode _mode = VisualizationMode.Natural;
        private CrossSectionAxis _clipAxis = CrossSectionAxis.Off;
        private float _clipPositionNormalized = 0.5f;
        private bool _transparencyEnabled;
        private float _transparencyOpacity = 0.32f;

        public VisualizationMode CurrentMode => _mode;
        public CrossSectionAxis CurrentClipAxis => _clipAxis;
        public float CurrentClipPosition => _clipPositionNormalized;
        public bool TransparencyEnabled => _transparencyEnabled;
        public float CurrentOpacity => _transparencyOpacity;
        public Material SharedOpaqueMaterial => sharedOpaqueMaterial;
        public Material SharedTransparentMaterial => sharedTransparentMaterial;

        public event Action OnVisualizationChanged;

        public void Configure(Material opaqueMat, Material transparentMat, AnatomyModelController model)
        {
            EnsureCollections();
            sharedOpaqueMaterial = opaqueMat;
            sharedTransparentMaterial = transparentMat;
            _model = model;
            _selectedPart = null;
            _highlightedGroup.Clear();
            _transparentParts.Clear();
            ApplyAll();
        }

        public void SetModel(AnatomyModelController model)
        {
            EnsureCollections();
            _model = model;
            _selectedPart = null;
            _highlightedGroup.Clear();
            _transparentParts.Clear();
            ApplyAll();
        }

        public void SetVisualizationMode(VisualizationMode mode)
        {
            _mode = mode;
            ApplyAll();
            OnVisualizationChanged?.Invoke();
        }

        public void SetCrossSection(CrossSectionAxis axis, float normalizedPos)
        {
            _clipAxis = axis;
            _clipPositionNormalized = Mathf.Clamp01(normalizedPos);
            ApplyAll();
            OnVisualizationChanged?.Invoke();
        }

        public void SetTransparency(bool enabled, float opacity)
        {
            _transparencyEnabled = enabled;
            _transparencyOpacity = Mathf.Clamp(opacity, 0.12f, 0.95f);
            ApplyAll();
            OnVisualizationChanged?.Invoke();
        }

        public void ToggleSelectedTransparent(BonePart part)
        {
            EnsureCollections();
            if (part == null) return;
            if (!_transparentParts.Add(part))
            {
                _transparentParts.Remove(part);
            }
            _transparencyEnabled = _transparentParts.Count > 0;
            ApplyAll();
            OnVisualizationChanged?.Invoke();
        }

        public void SetSelectedPart(BonePart part)
        {
            _selectedPart = part;
            _highlightedGroup.Clear();
            ApplyAll();
        }

        private void EnsureCollections()
        {
            _highlightedGroup ??= new HashSet<BonePart>();
            _transparentParts ??= new HashSet<BonePart>();
            _mpb ??= new MaterialPropertyBlock();
        }

        public void SetHighlightedGroup(IEnumerable<BonePart> parts)
        {
            EnsureCollections();
            _highlightedGroup.Clear();
            if (parts != null)
            {
                foreach (var p in parts)
                {
                    if (p != null) _highlightedGroup.Add(p);
                }
            }
            ApplyAll();
        }

        public void ResetAllVisuals()
        {
            EnsureCollections();
            _mode = VisualizationMode.Natural;
            _clipAxis = CrossSectionAxis.Off;
            _clipPositionNormalized = 0.5f;
            _transparencyEnabled = false;
            _transparencyOpacity = 0.32f;
            _selectedPart = null;
            _highlightedGroup.Clear();
            _transparentParts.Clear();
            ApplyAll();
            OnVisualizationChanged?.Invoke();
        }

        public IReadOnlyList<(string label, Color color)> GetActiveLegend()
        {
            var result = new List<(string, Color)>();
            if (_model == null || _model.Parts.Count == 0) return result;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in _model.Parts)
            {
                if (p.Metadata == null || string.IsNullOrWhiteSpace(p.Metadata.category)) continue;
                if (seen.Add(p.Metadata.category))
                {
                    result.Add((p.Metadata.category, GetCategoryColor(p.Metadata.category, p.Metadata.colorHex)));
                }
            }
            return result;
        }

        public void ApplyAll()
        {
            if (_model == null || _model.Parts == null) return;
            EnsureCollections();

            Vector4 clipPlane = ComputeClipPlane(out bool clipOn);
            var parts = _model.Parts;

            for (int i = 0; i < parts.Count; i++)
            {
                var p = parts[i];
                if (p?.Renderer == null) continue;

                bool isSelected = ReferenceEquals(p, _selectedPart) || _highlightedGroup.Contains(p);
                bool makeTransparent = !isSelected && (
                    _transparentParts.Contains(p) ||
                    (_transparencyEnabled && _transparentParts.Count == 0 && (_selectedPart != null || _highlightedGroup.Count > 0))
                );

                // Pick shared opaque or shared transparent material (zero cloned materials!)
                Material targetMat = makeTransparent && sharedTransparentMaterial != null
                    ? sharedTransparentMaterial
                    : (sharedOpaqueMaterial != null ? sharedOpaqueMaterial : p.OriginalMaterial);
                if (p.Renderer.sharedMaterial != targetMat && targetMat != null)
                {
                    p.Renderer.sharedMaterial = targetMat;
                }

                Color baseCol = ResolveBaseColor(p, isSelected);
                float smoothness = p.Metadata != null && p.Metadata.category == "Teeth" ? 0.68f : 0.44f;
                Color emission = isSelected ? HighlightEmission : ResolveNaturalEmission(p.Metadata?.id, baseCol);

                p.Renderer.GetPropertyBlock(_mpb);
                _mpb.SetColor(BaseColorId, baseCol);
                _mpb.SetFloat(SmoothnessId, smoothness);
                _mpb.SetColor(EmissionColorId, emission);
                _mpb.SetFloat(OpacityId, makeTransparent ? _transparencyOpacity : 1.0f);
                _mpb.SetFloat(ClipEnabledId, clipOn ? 1.0f : 0.0f);
                _mpb.SetVector(ClipPlaneId, clipPlane);
                _mpb.SetColor(CutCapColorId, CutBoundaryColor);
                p.Renderer.SetPropertyBlock(_mpb);
            }
        }

        private static Color ResolveNaturalEmission(string id, Color baseCol)
        {
            if (string.IsNullOrEmpty(id)) return Color.black;
            if (id == "solar-system.sun") return baseCol * 0.55f;
            if (id == "earth.outer-core") return baseCol * 0.25f;
            if (id == "earth.inner-core") return baseCol * 0.35f;
            if (id == "volcano.magma-chamber" || id == "volcano.conduit" || id == "volcano.side-vent" || id == "volcano.lava-flow")
                return baseCol * 0.38f;
            return Color.black;
        }

        private Color ResolveBaseColor(BonePart part, bool isSelected)
        {
            if (isSelected) return HighlightColor;

            if (_mode == VisualizationMode.ColorCoded && part.Metadata != null)
            {
                return GetCategoryColor(part.Metadata.category, part.Metadata.colorHex);
            }

            // Natural anatomical color from JSON or fallback material base color
            if (part.Metadata != null && !string.IsNullOrWhiteSpace(part.Metadata.colorHex)
                && ColorUtility.TryParseHtmlString(part.Metadata.colorHex, out Color parsed))
            {
                return parsed;
            }

            if (part.OriginalMaterial != null)
            {
                if (part.OriginalMaterial.HasProperty(BaseColorId)) return part.OriginalMaterial.GetColor(BaseColorId);
                if (part.OriginalMaterial.HasProperty("_Color")) return part.OriginalMaterial.GetColor("_Color");
            }

            return new Color(0.87f, 0.82f, 0.72f, 1.0f);
        }

        private Color GetCategoryColor(string category, string hexOverride)
        {
            if (CategoryPalette != null && !string.IsNullOrWhiteSpace(category) && CategoryPalette.TryGetValue(category, out Color c))
            {
                return c;
            }
            if (!string.IsNullOrWhiteSpace(hexOverride) && ColorUtility.TryParseHtmlString(hexOverride, out Color parsed))
            {
                return parsed;
            }
            return new Color(0.45f, 0.72f, 0.88f, 1.0f);
        }

        private Vector4 ComputeClipPlane(out bool enabled)
        {
            if (_clipAxis == CrossSectionAxis.Off || _model == null || _model.Parts.Count == 0)
            {
                enabled = false;
                return new Vector4(0f, 1f, 0f, 100f);
            }

            Bounds b = default;
            bool hasBounds = false;
            for (int i = 0; i < _model.Parts.Count; i++)
            {
                var r = _model.Parts[i].Renderer;
                if (r == null || !_model.Parts[i].IsVisible) continue;
                if (!hasBounds) { b = r.bounds; hasBounds = true; }
                else b.Encapsulate(r.bounds);
            }

            if (!hasBounds)
            {
                enabled = false;
                return new Vector4(0f, 1f, 0f, 100f);
            }

            enabled = true;
            // Margin avoids slicing completely empty air at slider extremes.
            if (_clipAxis == CrossSectionAxis.Horizontal)
            {
                float y = Mathf.Lerp(b.min.y + 0.005f, b.max.y + 0.005f, _clipPositionNormalized);
                return new Vector4(0f, 1f, 0f, y);
            }
            else
            {
                float x = Mathf.Lerp(b.min.x + 0.005f, b.max.x + 0.005f, _clipPositionNormalized);
                return new Vector4(1f, 0f, 0f, x);
            }
        }
    }
}
