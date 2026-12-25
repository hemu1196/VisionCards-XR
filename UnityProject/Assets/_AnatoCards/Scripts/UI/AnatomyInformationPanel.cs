using System;
using System.Collections.Generic;
using AnatoCards.Anatomy;
using AnatoCards.Core;
using AnatoCards.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace AnatoCards.UI
{
    /// <summary>
    /// Binds and updates the SkullExplorer HUD: anatomical info card, transform controls,
    /// visibility actions, labels toggle, exploded-view slider, live bone search, and status banner.
    /// </summary>
    public class AnatomyInformationPanel : MonoBehaviour
    {
        [Header("Text Displays")]
        [SerializeField] private Text selectedTitleText;
        [SerializeField] private Text selectedSubtitleText;
        [SerializeField] private Text selectedCategoryText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text referenceText;
        [SerializeField] private Text visibilityCountText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text explodeValueText;
        [SerializeField] private GameObject loadingOverlay;

        [Header("Interactive Controls")]
        [SerializeField] private Button rotateLeftButton;
        [SerializeField] private Button rotateRightButton;
        [SerializeField] private Button rotateUpButton;
        [SerializeField] private Button rotateDownButton;
        [SerializeField] private Button zoomInButton;
        [SerializeField] private Button zoomOutButton;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button isolateButton;
        [SerializeField] private Button hideButton;
        [SerializeField] private Button restoreButton;
        [SerializeField] private Toggle labelsToggle;
        [SerializeField] private Slider explodeSlider;
        [SerializeField] private InputField searchInput;
        [SerializeField] private RectTransform searchResultsContainer;

        private AnatomyModelController _model;
        private OrbitCameraController _orbit;
        private BoneSelectionController _selection;
        private ExplodedViewController _exploded;
        private AnatomyLabelController _labels;
        private ModelResetController _reset;

        private readonly List<GameObject> _searchResultItems = new List<GameObject>();
        private Font _font;

        public void WireReferences(
            Text selTitle, Text selSub, Text selCat, Text desc, Text refTxt,
            Text visCount, Text status, Text explodeVal, GameObject loading,
            Button rotL, Button rotR, Button rotU, Button rotD,
            Button zoomIn, Button zoomOut, Button resetBtn,
            Button isolateBtn, Button hideBtn, Button restoreBtn,
            Toggle lblToggle, Slider expSlider, InputField search, RectTransform searchContainer)
        {
            selectedTitleText = selTitle;
            selectedSubtitleText = selSub;
            selectedCategoryText = selCat;
            descriptionText = desc;
            referenceText = refTxt;
            visibilityCountText = visCount;
            statusText = status;
            explodeValueText = explodeVal;
            loadingOverlay = loading;

            rotateLeftButton = rotL;
            rotateRightButton = rotR;
            rotateUpButton = rotU;
            rotateDownButton = rotD;
            zoomInButton = zoomIn;
            zoomOutButton = zoomOut;
            resetButton = resetBtn;
            isolateButton = isolateBtn;
            hideButton = hideBtn;
            restoreButton = restoreBtn;
            labelsToggle = lblToggle;
            explodeSlider = expSlider;
            searchInput = search;
            searchResultsContainer = searchContainer;
        }

        public void BindControllers(
            AnatomyModelController model,
            OrbitCameraController orbit,
            BoneSelectionController selection,
            ExplodedViewController exploded,
            AnatomyLabelController labels,
            ModelResetController reset)
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _model = model;
            _orbit = orbit;
            _selection = selection;
            _exploded = exploded;
            _labels = labels;
            _reset = reset;

            if (rotateLeftButton != null) rotateLeftButton.onClick.AddListener(() => _orbit?.RotateLeft());
            if (rotateRightButton != null) rotateRightButton.onClick.AddListener(() => _orbit?.RotateRight());
            if (rotateUpButton != null) rotateUpButton.onClick.AddListener(() => _orbit?.RotateUp());
            if (rotateDownButton != null) rotateDownButton.onClick.AddListener(() => _orbit?.RotateDown());
            if (zoomInButton != null) zoomInButton.onClick.AddListener(() => _orbit?.ZoomIn());
            if (zoomOutButton != null) zoomOutButton.onClick.AddListener(() => _orbit?.ZoomOut());
            if (resetButton != null) resetButton.onClick.AddListener(() => _reset?.ResetAll());

            if (isolateButton != null) isolateButton.onClick.AddListener(HandleIsolateClicked);
            if (hideButton != null) hideButton.onClick.AddListener(HandleHideClicked);
            if (restoreButton != null) restoreButton.onClick.AddListener(HandleRestoreClicked);

            if (labelsToggle != null)
            {
                labelsToggle.onValueChanged.AddListener(v => _labels?.SetLabelsVisible(v));
            }

            if (explodeSlider != null)
            {
                explodeSlider.onValueChanged.AddListener(HandleExplodeChanged);
            }

            if (searchInput != null)
            {
                searchInput.onValueChanged.AddListener(RefreshSearchResults);
            }

            if (_selection != null)
            {
                _selection.OnBoneSelected += HandleBoneSelected;
            }

            if (_model != null)
            {
                _model.OnVisibilityChanged += HandleVisibilityChanged;
                HandleVisibilityChanged(_model.GetVisibleCount(), _model.Parts.Count);
            }

            DisplayBone(null);
            RefreshSearchResults(string.Empty);
        }

        private void HandleBoneSelected(BonePart part)
        {
            DisplayBone(part);
            _labels?.SetSelectedPart(part);
        }

        private void HandleVisibilityChanged(int visible, int total)
        {
            if (visibilityCountText != null)
            {
                visibilityCountText.text = $"Visible Structures: {visible} / {total}";
            }
        }

        private void HandleIsolateClicked()
        {
            if (_selection == null || _selection.SelectedBone == null)
            {
                SetStatus("Select a bone first to isolate it.", true);
                return;
            }

            _model?.IsolateBone(_selection.SelectedBone);
            SetStatus($"Isolated: {_selection.SelectedBone.Name}");
        }

        private void HandleHideClicked()
        {
            if (_selection == null || _selection.SelectedBone == null)
            {
                SetStatus("Select a bone first to hide it.", true);
                return;
            }

            string hiddenName = _selection.SelectedBone.Name;
            _model?.HideBone(_selection.SelectedBone);
            _selection.ClearSelection();
            SetStatus($"Hidden: {hiddenName}");
        }

        private void HandleRestoreClicked()
        {
            _model?.RestoreAllBones();
            SetStatus("All skull structures restored.");
        }

        private void HandleExplodeChanged(float val)
        {
            _exploded?.SetExplosionFactor(val);
            if (explodeValueText != null)
            {
                explodeValueText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            }
        }

        public void SyncUiOnReset()
        {
            if (explodeSlider != null)
            {
                explodeSlider.SetValueWithoutNotify(0f);
            }
            if (explodeValueText != null)
            {
                explodeValueText.text = "0%";
            }
            if (labelsToggle != null)
            {
                labelsToggle.SetIsOnWithoutNotify(false);
            }
            if (searchInput != null)
            {
                searchInput.SetTextWithoutNotify(string.Empty);
                RefreshSearchResults(string.Empty);
            }
            DisplayBone(null);
        }

        public void SetLoading(bool isLoading)
        {
            if (loadingOverlay != null)
            {
                loadingOverlay.SetActive(isLoading);
            }
        }

        public void SetStatus(string message, bool isWarning = false)
        {
            if (statusText == null)
            {
                return;
            }

            statusText.text = message;
            statusText.color = isWarning
                ? new Color(1.0f, 0.78f, 0.35f, 1.0f)
                : new Color(0.62f, 0.88f, 0.96f, 1.0f);
        }

        public void DisplayBone(BonePart part)
        {
            bool hasBone = part != null;
            if (isolateButton != null) isolateButton.interactable = hasBone;
            if (hideButton != null) hideButton.interactable = hasBone;

            if (!hasBone)
            {
                if (selectedTitleText != null) selectedTitleText.text = "Click any skull bone";
                if (selectedSubtitleText != null) selectedSubtitleText.text = "Drag to orbit  |  Scroll to zoom";
                if (selectedCategoryText != null) selectedCategoryText.text = "HUMAN SKULL • 22 BONES + 28 TEETH";
                if (descriptionText != null)
                {
                    descriptionText.text = "Select a structure directly on the 3D skull or via the search list on the left to inspect verified anatomical details, isolate it, or hide it.\n\nUse the Exploded View slider to inspect internal bones such as the sphenoid, ethmoid, palatine, vomer, and inferior nasal conchae.";
                }
                if (referenceText != null)
                {
                    referenceText.text = "Educational visualization only (not for clinical diagnosis).\nSource: Z-Anatomy (CC BY-SA 4.0) / TA2 / OpenStax A&P 2e";
                }
                return;
            }

            var meta = part.Metadata;
            if (meta == null)
            {
                if (selectedTitleText != null) selectedTitleText.text = part.Name;
                if (selectedSubtitleText != null) selectedSubtitleText.text = "No metadata record mapped";
                if (selectedCategoryText != null) selectedCategoryText.text = "UNMAPPED STRUCTURE";
                if (descriptionText != null) descriptionText.text = "This mesh is present in the 3D model, but no matching record was found in skull_anatomy_data.json.";
                if (referenceText != null) referenceText.text = "Reference unavailable.";
                return;
            }

            if (selectedTitleText != null) selectedTitleText.text = meta.anatomicalName;
            if (selectedSubtitleText != null) selectedSubtitleText.text = $"{meta.latinName}  •  TA2: {meta.ta2Id}  ({part.Name})";
            if (selectedCategoryText != null) selectedCategoryText.text = $"{meta.category.ToUpperInvariant()}  •  {meta.commonName}";
            if (descriptionText != null)
            {
                descriptionText.text = $"{meta.shortExplanation}\n\n<b>Location:</b> {meta.location}\n\n<b>Function:</b> {meta.function}";
            }
            if (referenceText != null)
            {
                referenceText.text = $"Ref: {meta.reference}";
            }
        }

        public void RefreshSearchResults(string query)
        {
            if (searchResultsContainer == null || _model == null)
            {
                return;
            }

            for (int i = 0; i < _searchResultItems.Count; i++)
            {
                Destroy(_searchResultItems[i]);
            }
            _searchResultItems.Clear();

            var matches = _model.SearchBones(query);
            int maxShown = Mathf.Min(matches.Count, 12);

            for (int i = 0; i < maxShown; i++)
            {
                var bone = matches[i];
                var btnGo = new GameObject($"Item_{bone.Name}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                btnGo.transform.SetParent(searchResultsContainer, false);

                var le = btnGo.GetComponent<LayoutElement>();
                le.minHeight = 24f;
                le.preferredHeight = 24f;

                var img = btnGo.GetComponent<Image>();
                img.color = new Color(0.09f, 0.16f, 0.27f, 0.85f);

                var btn = btnGo.GetComponent<Button>();
                var colors = btn.colors;
                colors.highlightedColor = new Color(0.08f, 0.45f, 0.62f, 0.95f);
                colors.pressedColor = new Color(0.04f, 0.62f, 0.80f, 1.0f);
                btn.colors = colors;

                var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
                textGo.transform.SetParent(btnGo.transform, false);
                var tr = textGo.GetComponent<RectTransform>();
                tr.anchorMin = Vector2.zero;
                tr.anchorMax = Vector2.one;
                tr.offsetMin = new Vector2(8f, 0f);
                tr.offsetMax = new Vector2(-6f, 0f);

                var txt = textGo.GetComponent<Text>();
                txt.font = _font;
                txt.fontSize = 11;
                txt.alignment = TextAnchor.MiddleLeft;
                txt.color = new Color(0.86f, 0.94f, 1.0f, 1.0f);
                txt.text = bone.Name;

                BonePart captured = bone;
                btn.onClick.AddListener(() =>
                {
                    if (!captured.IsVisible)
                    {
                        captured.Transform.gameObject.SetActive(true);
                    }
                    _selection?.SelectBone(captured);
                    SetStatus($"Selected: {captured.Name}");
                });

                _searchResultItems.Add(btnGo);
            }
        }
    }
}
