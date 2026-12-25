using System.Collections.Generic;
using AnatoCards.Anatomy;
using UnityEngine;
using UnityEngine.UI;

namespace AnatoCards.UI
{
    /// <summary>
    /// Displays pooled floating screen-space anatomy labels with thin cyan leader lines
    /// and lightweight overlap repulsion so labels remain clear across Skull, Heart, and Brain models.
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
            public RectTransform PillRect;
            public RectTransform LineRect;
            public Image Background;
            public Image LineImage;
            public Text LabelText;
            public Vector2 AnchorPos;
            public Vector2 LabelPos;
        }

        private List<LabelEntry> _labels = new List<LabelEntry>();
        private readonly Color _normalBg = new Color(0.05f, 0.11f, 0.20f, 0.86f);
        private readonly Color _selectedBg = new Color(0.06f, 0.58f, 0.76f, 0.96f);
        private readonly Color _lineColor = new Color(0.18f, 0.78f, 0.92f, 0.62f);
        private readonly Color _normalText = new Color(0.90f, 0.96f, 1.0f, 1.0f);
        private readonly Color _selectedText = Color.white;
        private BonePart _selectedPart;

        public bool LabelsVisible => labelsVisible;
        public int LabelCount => _labels.Count;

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

            _labels ??= new List<LabelEntry>();
            foreach (var entry in _labels)
            {
                if (entry.PillRect != null) Destroy(entry.PillRect.gameObject);
                if (entry.LineRect != null) Destroy(entry.LineRect.gameObject);
            }
            _labels.Clear();

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var seenGroups = new HashSet<string>();
            var parts = modelController.Parts;

            for (int i = 0; i < parts.Count; i++)
            {
                var p = parts[i];
                if (p == null || p.Renderer == null) continue;

                // One clean label per canonical structure group prevents label clutter on 50–144 mesh models.
                string groupKey = p.Metadata != null ? p.Metadata.id : p.Name;
                if (!seenGroups.Add(groupKey)) continue;

                string displayName = p.Metadata != null ? p.Metadata.anatomicalName : p.Name;
                if (displayName.Length > 26)
                {
                    displayName = displayName.Substring(0, 24) + "..";
                }

                // Leader line behind label pill
                var lineGo = new GameObject($"Leader_{groupKey}", typeof(RectTransform), typeof(Image));
                lineGo.transform.SetParent(labelContainer, false);
                var lineRect = lineGo.GetComponent<RectTransform>();
                lineRect.anchorMin = Vector2.zero;
                lineRect.anchorMax = Vector2.zero;
                lineRect.pivot = new Vector2(0f, 0.5f);
                var lineImg = lineGo.GetComponent<Image>();
                lineImg.color = _lineColor;
                lineImg.raycastTarget = false;

                // Label pill
                var go = new GameObject($"Label_{groupKey}", typeof(RectTransform), typeof(Image), typeof(Outline));
                go.transform.SetParent(labelContainer, false);
                var rect = go.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(Mathf.Clamp(displayName.Length * 6.8f + 16f, 88f, 178f), 22f);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);

                var bg = go.GetComponent<Image>();
                bg.color = _normalBg;
                bg.raycastTarget = false;
                var ol = go.GetComponent<Outline>();
                ol.effectColor = new Color(0.14f, 0.72f, 0.88f, 0.45f);
                ol.effectDistance = new Vector2(1f, -1f);

                var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
                textGo.transform.SetParent(go.transform, false);
                var textRect = textGo.GetComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = new Vector2(6f, 1f);
                textRect.offsetMax = new Vector2(-6f, -1f);

                var txt = textGo.GetComponent<Text>();
                txt.font = font;
                txt.fontSize = 10;
                txt.fontStyle = FontStyle.Bold;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.color = _normalText;
                txt.text = displayName;
                txt.raycastTarget = false;

                _labels.Add(new LabelEntry
                {
                    Part = p,
                    PillRect = rect,
                    LineRect = lineRect,
                    Background = bg,
                    LineImage = lineImg,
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

        public void ToggleLabels() => SetLabelsVisible(!labelsVisible);

        public void SetSelectedPart(BonePart selected)
        {
            _selectedPart = selected;
            string selId = selected?.Metadata?.id;
            for (int i = 0; i < _labels.Count; i++)
            {
                var entry = _labels[i];
                bool isSel = _selectedPart != null && (ReferenceEquals(entry.Part, _selectedPart)
                    || (!string.IsNullOrEmpty(selId) && entry.Part?.Metadata?.id == selId));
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
            if (targetCamera == null || labelContainer == null) return;

            float w = labelContainer.rect.width;
            float h = labelContainer.rect.height;
            float midX = w * 0.5f;

            var visibleList = new List<LabelEntry>(_labels.Count);
            for (int i = 0; i < _labels.Count; i++)
            {
                var e = _labels[i];
                if (e.Part == null || e.Part.Renderer == null || !e.Part.IsVisible)
                {
                    e.PillRect.gameObject.SetActive(false);
                    e.LineRect.gameObject.SetActive(false);
                    continue;
                }

                Vector3 vp = targetCamera.WorldToViewportPoint(e.Part.Renderer.bounds.center);
                bool inFront = vp.z > 0f && vp.x >= 0.08f && vp.x <= 0.92f && vp.y >= 0.08f && vp.y <= 0.92f;
                e.PillRect.gameObject.SetActive(inFront);
                e.LineRect.gameObject.SetActive(inFront);
                if (!inFront) continue;

                e.AnchorPos = new Vector2(vp.x * w, vp.y * h);
                float side = e.AnchorPos.x >= midX ? 1f : -1f;
                e.LabelPos = e.AnchorPos + new Vector2(side * 96f, 0f);
                // Keep labels inside central viewport clear of left/right HUD panels
                e.LabelPos.x = Mathf.Clamp(e.LabelPos.x, 310f, w - 345f);
                e.LabelPos.y = Mathf.Clamp(e.LabelPos.y, 68f, h - 82f);
                visibleList.Add(e);
            }

            // Simple 3-pass vertical de-overlapping keeps floating labels cleanly readable
            visibleList.Sort((a, b) => a.LabelPos.y.CompareTo(b.LabelPos.y));
            const float minSpacingY = 25f;
            for (int pass = 0; pass < 3; pass++)
            {
                for (int i = 1; i < visibleList.Count; i++)
                {
                    var prev = visibleList[i - 1];
                    var curr = visibleList[i];
                    if (Mathf.Abs(curr.LabelPos.x - prev.LabelPos.x) < 120f)
                    {
                        float dy = curr.LabelPos.y - prev.LabelPos.y;
                        if (dy < minSpacingY)
                        {
                            float push = (minSpacingY - dy) * 0.5f;
                            prev.LabelPos.y = Mathf.Max(64f, prev.LabelPos.y - push);
                            curr.LabelPos.y = Mathf.Min(h - 78f, curr.LabelPos.y + push);
                        }
                    }
                }
            }

            for (int i = 0; i < visibleList.Count; i++)
            {
                var e = visibleList[i];
                e.PillRect.anchoredPosition = e.LabelPos;
                Vector2 diff = e.LabelPos - e.AnchorPos;
                float dist = diff.magnitude;
                e.LineRect.anchoredPosition = e.AnchorPos;
                e.LineRect.sizeDelta = new Vector2(dist, 1.4f);
                e.LineRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
            }
        }
    }
}
