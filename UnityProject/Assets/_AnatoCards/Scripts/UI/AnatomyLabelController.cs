using System.Collections.Generic;
using AnatoCards.Anatomy;
using UnityEngine;
using UnityEngine.UI;

namespace AnatoCards.UI
{
    /// <summary>
    /// Displays pooled floating screen-space anatomy labels projected from 3D bone centers.
    /// Avoids per-frame allocations and shows one clean label per canonical bone structure.
    /// </summary>
    public class AnatomyLabelController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private RectTransform labelContainer;
        [SerializeField] private AnatomyModelController modelController;
        [SerializeField] private bool labelsVisible;

        private sealed class LabelEntry
        {
            public BonePart Part;
            public RectTransform Rect;
            public Image Background;
            public Text LabelText;
        }

        private readonly List<LabelEntry> _labels = new List<LabelEntry>();
        private readonly Color _normalBg = new Color(0.05f, 0.11f, 0.20f, 0.80f);
        private readonly Color _selectedBg = new Color(0.04f, 0.56f, 0.72f, 0.94f);
        private readonly Color _normalText = new Color(0.88f, 0.95f, 1.0f, 1.0f);
        private readonly Color _selectedText = Color.white;
        private BonePart _selectedPart;

        public bool LabelsVisible => labelsVisible;

        public void Configure(Camera cam, RectTransform container, AnatomyModelController model)
        {
            targetCamera = cam;
            labelContainer = container;
            modelController = model;
            BuildLabelPool();
            SetLabelsVisible(labelsVisible);
        }

        private void BuildLabelPool()
        {
            if (labelContainer == null || modelController == null)
            {
                return;
            }

            foreach (var entry in _labels)
            {
                if (entry.Rect != null)
                {
                    Destroy(entry.Rect.gameObject);
                }
            }
            _labels.Clear();

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var seenCategories = new HashSet<string>();
            var parts = modelController.Parts;

            for (int i = 0; i < parts.Count; i++)
            {
                var p = parts[i];
                if (p == null || p.Renderer == null)
                {
                    continue;
                }

                // Skip individual tooth labels to prevent visual clutter; label the dental arch group once.
                string labelKey = p.Metadata != null ? p.Metadata.id : p.Name;
                if (p.Metadata != null && p.Metadata.category == "Teeth")
                {
                    if (!seenCategories.Add("SKL_TEETH"))
                    {
                        continue;
                    }
                    labelKey = "SKL_TEETH";
                }
                else if (p.Name.EndsWith(".r"))
                {
                    // Prefer labeling one side of symmetric paired bones unless left side is absent.
                    string leftName = p.Name.Substring(0, p.Name.Length - 2) + ".l";
                    if (modelController.TryGetPartByName(leftName, out _))
                    {
                        continue;
                    }
                }

                string displayName = p.Metadata != null ? p.Metadata.anatomicalName : p.Name;

                var go = new GameObject($"Label_{labelKey}", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(labelContainer, false);

                var rect = go.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(148f, 24f);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);

                var bg = go.GetComponent<Image>();
                bg.color = _normalBg;
                bg.raycastTarget = false;

                var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
                textGo.transform.SetParent(go.transform, false);
                var textRect = textGo.GetComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = new Vector2(6f, 2f);
                textRect.offsetMax = new Vector2(-6f, -2f);

                var txt = textGo.GetComponent<Text>();
                txt.font = font;
                txt.fontSize = 11;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.color = _normalText;
                txt.text = displayName;
                txt.raycastTarget = false;

                _labels.Add(new LabelEntry
                {
                    Part = p,
                    Rect = rect,
                    Background = bg,
                    LabelText = txt
                });
            }
        }

        public void SetLabelsVisible(bool visible)
        {
            labelsVisible = visible;
            if (labelContainer != null)
            {
                labelContainer.gameObject.SetActive(visible);
            }
            if (visible)
            {
                UpdateLabelPositions();
            }
        }

        public void ToggleLabels()
        {
            SetLabelsVisible(!labelsVisible);
        }

        public void SetSelectedPart(BonePart selected)
        {
            _selectedPart = selected;
            for (int i = 0; i < _labels.Count; i++)
            {
                var entry = _labels[i];
                bool isSel = _selectedPart != null && ReferenceEquals(entry.Part, _selectedPart);
                if (entry.Background != null) entry.Background.color = isSel ? _selectedBg : _normalBg;
                if (entry.LabelText != null) entry.LabelText.color = isSel ? _selectedText : _normalText;
            }
        }

        private void LateUpdate()
        {
            if (labelsVisible)
            {
                UpdateLabelPositions();
            }
        }

        private void UpdateLabelPositions()
        {
            if (targetCamera == null || labelContainer == null)
            {
                return;
            }

            float w = labelContainer.rect.width;
            float h = labelContainer.rect.height;

            for (int i = 0; i < _labels.Count; i++)
            {
                var entry = _labels[i];
                if (entry.Part == null || entry.Part.Renderer == null || !entry.Part.IsVisible)
                {
                    entry.Rect.gameObject.SetActive(false);
                    continue;
                }

                Vector3 worldPos = entry.Part.Renderer.bounds.center;
                Vector3 viewport = targetCamera.WorldToViewportPoint(worldPos);
                bool inFront = viewport.z > 0f && viewport.x >= 0.05f && viewport.x <= 0.95f && viewport.y >= 0.05f && viewport.y <= 0.95f;
                entry.Rect.gameObject.SetActive(inFront);
                if (inFront)
                {
                    entry.Rect.anchoredPosition = new Vector2(viewport.x * w, viewport.y * h);
                }
            }
        }
    }
}
