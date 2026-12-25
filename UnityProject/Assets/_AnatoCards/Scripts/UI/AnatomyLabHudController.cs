using System;
using System.Collections.Generic;
using AnatoCards.Anatomy;
using AnatoCards.Assessment;
using AnatoCards.Core;
using AnatoCards.Interaction;
using AnatoCards.Learning;
using UnityEngine;
using UnityEngine.UI;

namespace AnatoCards.UI
{
    /// <summary>
    /// Clean tabbed Phase 2 HUD driving Explore, Visualize (Cross-Section, Transparency,
    /// Color-Coding + Legend, Measurement), Model Library (Skull/Heart/Brain),
    /// Guided Lessons, Offline Assessment Quiz, and Structure Comparison.
    /// Every control is wired to real functionality; no decorative dummy buttons.
    /// </summary>
    public class AnatomyLabHudController : MonoBehaviour
    {
        private AnatomyLabAppController _app;
        private Font _font;

        private readonly Color _bgPanel = new Color(0.048f, 0.082f, 0.145f, 0.90f);
        private readonly Color _bgButton = new Color(0.082f, 0.145f, 0.245f, 0.96f);
        private readonly Color _accentCyan = new Color(0.11f, 0.74f, 0.90f, 1.0f);
        private readonly Color _accentActive = new Color(0.07f, 0.46f, 0.62f, 1.0f);
        private readonly Color _textMain = new Color(0.95f, 0.98f, 1.0f, 1.0f);
        private readonly Color _textMuted = new Color(0.68f, 0.78f, 0.88f, 1.0f);
        private readonly Color _borderCol = new Color(0.12f, 0.64f, 0.80f, 0.42f);

        private RectTransform _leftBody;
        private Text _headerSubtitle;
        private Text _statusText;
        private Text _visCountText;
        private Text _infoTitle;
        private Text _infoSubtitle;
        private Text _infoCategory;
        private Text _infoBody;
        private Text _infoRef;
        private Button _isolateBtn;
        private Button _hideBtn;

        private readonly Dictionary<string, Button> _tabButtons = new Dictionary<string, Button>();
        private string _activeTab = "Explore";

        private InputField _searchInput;
        private RectTransform _searchList;
        private Slider _explodeSlider;
        private Text _explodeValText;
        private Toggle _labelsToggle;

        public void Bind(AnatomyLabAppController app)
        {
            _app = app;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildLayout();
            SubscribeEvents();
            ShowTab("Explore");
            UpdateInfoPanel(null);
        }

        private void SubscribeEvents()
        {
            _app.OnActiveModelSwitched += entry =>
            {
                if (_headerSubtitle != null && entry != null)
                {
                    _headerSubtitle.text = $"Model: {entry.displayName}  •  Card: {entry.cardId}  •  23CSE375 Phase 2";
                }
                UpdateInfoPanel(null);
                ShowTab(_activeTab);
            };
            _app.OnStatusMessage += (msg, warn) => SetStatus(msg, warn);
            _app.Selection.OnBoneSelected += UpdateInfoPanel;
            _app.ModelController.OnVisibilityChanged += (vis, total) =>
            {
                if (_visCountText != null) _visCountText.text = $"Visible: {vis} / {total}";
            };
            _app.Measurement.OnMeasurementUpdated += msg =>
            {
                if (!string.IsNullOrEmpty(msg)) SetStatus(msg, false);
            };
            _app.Guided.OnStepChanged += (_, __, ___) => { if (_activeTab == "Learn") ShowTab("Learn"); };
            _app.Guided.OnLessonEnded += () => { if (_activeTab == "Learn") ShowTab("Learn"); };
            _app.Assessment.OnQuestionChanged += (q, _idx, _tot) =>
            {
                if (q != null && string.Equals(q.type, "IdentifyHighlighted", StringComparison.OrdinalIgnoreCase))
                {
                    _app.HighlightStructureById(q.targetStructureId, out _);
                }
                if (_activeTab == "Quiz") ShowTab("Quiz");
            };
            _app.Assessment.OnAnswerEvaluated += rec =>
            {
                SetStatus(rec.IsCorrect ? "Correct answer!" : "Incorrect — check explanation.", !rec.IsCorrect);
                if (_activeTab == "Quiz") ShowTab("Quiz");
            };
            _app.Assessment.OnQuizCompleted += (_, __, ___) => { if (_activeTab == "Quiz") ShowTab("Quiz"); };
            _app.OnComparisonChanged += (_, __) => { if (_activeTab == "Compare") ShowTab("Compare"); };
        }

        private void BuildLayout()
        {
            // Clear any old children except LabelsLayer
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var c = transform.GetChild(i);
                if (c.name != "LabelsLayer") Destroy(c.gameObject);
            }

            // Header bar
            var header = MakePanel(transform, "HeaderBar", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 48), _bgPanel);
            MakeText(header.transform, "Title", "ANATOCARDS AI-XR", 19, FontStyle.Bold, _accentCyan, TextAnchor.MiddleLeft,
                new Vector2(0, 0), new Vector2(0.4f, 1), new Vector2(18, 0), Vector2.zero);
            _headerSubtitle = MakeText(header.transform, "Subtitle", "Model: Human Skull  •  Card: ANATO-SKULL-001  •  23CSE375 Phase 2", 11, FontStyle.Normal, _textMuted, TextAnchor.MiddleRight,
                new Vector2(0.38f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-18, 0));
            var line = new GameObject("HeaderLine", typeof(RectTransform), typeof(Image));
            line.transform.SetParent(header.transform, false);
            var lrt = line.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = new Vector2(1, 0); lrt.pivot = new Vector2(0.5f, 0); lrt.sizeDelta = new Vector2(0, 2);
            line.GetComponent<Image>().color = _accentCyan;

            // Left tabbed panel
            var left = MakePanel(transform, "LeftPanel", new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(12, -10), new Vector2(276, -104), _bgPanel);
            var tabBar = new GameObject("TabBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            tabBar.transform.SetParent(left.transform, false);
            var tbRt = tabBar.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0, 1); tbRt.anchorMax = new Vector2(1, 1);
            tbRt.offsetMin = new Vector2(6, -34); tbRt.offsetMax = new Vector2(-6, -6);
            var hlg = tabBar.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 3; hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;

            string[] tabs = { "Explore", "Viz", "Library", "Learn", "Quiz", "Compare" };
            foreach (var t in tabs)
            {
                string captured = t;
                var b = MakeFlowButton(tabBar.transform, t, 9, () => ShowTab(captured));
                _tabButtons[t] = b;
            }

            var bodyGo = new GameObject("TabBody", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(RectMask2D));
            bodyGo.transform.SetParent(left.transform, false);
            _leftBody = bodyGo.GetComponent<RectTransform>();
            _leftBody.anchorMin = new Vector2(0, 0); _leftBody.anchorMax = new Vector2(1, 1);
            _leftBody.offsetMin = new Vector2(10, 10); _leftBody.offsetMax = new Vector2(-10, -40);
            var vlg = bodyGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 5; vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true; vlg.childControlHeight = false;

            // Right anatomy info panel
            var right = MakePanel(transform, "InfoPanel", new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), new Vector2(-12, -10), new Vector2(286, -104), _bgPanel);
            MakeText(right.transform, "InfoHdr", "STRUCTURE DETAILS", 11, FontStyle.Bold, _accentCyan, TextAnchor.MiddleLeft,
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -26), new Vector2(-14, -6));
            _infoTitle = MakeText(right.transform, "InfoTitle", "Click any structure", 18, FontStyle.Bold, _textMain, TextAnchor.UpperLeft,
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -56), new Vector2(-14, -28));
            _infoSubtitle = MakeText(right.transform, "InfoSub", "Drag to orbit • Scroll to zoom", 10, FontStyle.Italic, _accentCyan, TextAnchor.UpperLeft,
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -76), new Vector2(-14, -56));
            _infoCategory = MakeText(right.transform, "InfoCat", "ANATOCARDS AI-XR", 10, FontStyle.Bold, _textMuted, TextAnchor.UpperLeft,
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -96), new Vector2(-14, -76));
            _infoBody = MakeText(right.transform, "InfoBody", "", 11, FontStyle.Normal, _textMain, TextAnchor.UpperLeft,
                new Vector2(0, 0), new Vector2(1, 1), new Vector2(14, 128), new Vector2(-14, -104));
            _infoBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            _infoBody.verticalOverflow = VerticalWrapMode.Overflow;
            _infoBody.supportRichText = true;

            // Quick Compare buttons at bottom of info panel
            var cmpRow = new GameObject("CompareAssignRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cmpRow.transform.SetParent(right.transform, false);
            var crt = cmpRow.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0, 0); crt.anchorMax = new Vector2(1, 0);
            crt.offsetMin = new Vector2(14, 92); crt.offsetMax = new Vector2(-14, 118);
            var ch = cmpRow.GetComponent<HorizontalLayoutGroup>();
            ch.spacing = 6; ch.childForceExpandWidth = true; ch.childForceExpandHeight = true;
            MakeFlowButton(cmpRow.transform, "Set Compare A", 10, () =>
            {
                if (_app.Selection.SelectedBone?.Metadata != null) { _app.AssignCompareSlotA(_app.Selection.SelectedBone.Metadata); ShowTab("Compare"); }
                else SetStatus("Select a structure first.", true);
            });
            MakeFlowButton(cmpRow.transform, "Set Compare B", 10, () =>
            {
                if (_app.Selection.SelectedBone?.Metadata != null) { _app.AssignCompareSlotB(_app.Selection.SelectedBone.Metadata); ShowTab("Compare"); }
                else SetStatus("Select a structure first.", true);
            });

            _infoRef = MakeText(right.transform, "InfoRef", "", 9, FontStyle.Normal, _textMuted, TextAnchor.LowerLeft,
                new Vector2(0, 0), new Vector2(1, 0), new Vector2(14, 10), new Vector2(-14, 86));
            _infoRef.horizontalOverflow = HorizontalWrapMode.Wrap;

            // Bottom status bar
            var status = MakePanel(transform, "StatusBar", new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 30), _bgPanel);
            _statusText = MakeText(status.transform, "StatusText", "Ready.", 11, FontStyle.Normal, _accentCyan, TextAnchor.MiddleLeft,
                new Vector2(0, 0), new Vector2(0.75f, 1), new Vector2(16, 0), Vector2.zero);
            _visCountText = MakeText(status.transform, "VisCount", "Visible: -- / --", 11, FontStyle.Bold, _textMuted, TextAnchor.MiddleRight,
                new Vector2(0.75f, 0), new Vector2(1, 1), Vector2.zero, new Vector2(-16, 0));
        }

        public void ShowTab(string tabName)
        {
            _activeTab = tabName;
            foreach (var kv in _tabButtons)
            {
                var img = kv.Value.GetComponent<Image>();
                if (img != null) img.color = kv.Key == tabName ? _accentActive : _bgButton;
            }

            ClearBody();
            switch (tabName)
            {
                case "Explore": BuildExploreTab(); break;
                case "Viz": BuildVisualizeTab(); break;
                case "Library": BuildLibraryTab(); break;
                case "Learn": BuildLearnTab(); break;
                case "Quiz": BuildQuizTab(); break;
                case "Compare": BuildCompareTab(); break;
            }
        }

        private void BuildExploreTab()
        {
            AddSectionHeader("CAMERA & ROTATION");
            var rotRow = AddRow(26);
            MakeFlowButton(rotRow, "◀ L", 10, () => _app.Orbit.RotateLeft());
            MakeFlowButton(rotRow, "R ▶", 10, () => _app.Orbit.RotateRight());
            MakeFlowButton(rotRow, "▲ U", 10, () => _app.Orbit.RotateUp());
            MakeFlowButton(rotRow, "D ▼", 10, () => _app.Orbit.RotateDown());

            var zRow = AddRow(26);
            MakeFlowButton(zRow, "+ Zoom", 10, () => _app.Orbit.ZoomIn());
            MakeFlowButton(zRow, "− Zoom", 10, () => _app.Orbit.ZoomOut());
            MakeFlowButton(zRow, "Reset", 10, () => _app.ResetAll());

            AddSectionHeader("VISIBILITY");
            var vRow = AddRow(26);
            _isolateBtn = MakeFlowButton(vRow, "Isolate", 10, () =>
            {
                if (_app.Selection.SelectedBone != null) { _app.ModelController.IsolateBone(_app.Selection.SelectedBone); SetStatus($"Isolated: {_app.Selection.SelectedBone.Name}"); }
                else SetStatus("Select a structure first.", true);
            });
            _hideBtn = MakeFlowButton(vRow, "Hide", 10, () =>
            {
                if (_app.Selection.SelectedBone != null) { string n = _app.Selection.SelectedBone.Name; _app.ModelController.HideBone(_app.Selection.SelectedBone); _app.Selection.ClearSelection(); SetStatus($"Hidden: {n}"); }
                else SetStatus("Select a structure first.", true);
            });
            MakeFlowButton(vRow, "Restore", 10, () => _app.RestoreModel());

            _labelsToggle = AddToggle("Show Anatomy Labels + Lines", _app.Labels.LabelsVisible, v => _app.SetLabelsVisible(v));

            AddSectionHeader("EXPLODED VIEW");
            (_explodeSlider, _explodeValText) = AddSlider("Separation", _app.Exploded.CurrentFactor, v => _app.SetExplosionFactor(v));

            AddSectionHeader("SEARCH STRUCTURE");
            _searchInput = AddInputField("Type e.g. sphenoid, atrium, lobe...", RefreshSearch);
            var listGo = new GameObject("SearchList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            listGo.transform.SetParent(_leftBody, false);
            var le = listGo.GetComponent<LayoutElement>(); le.preferredHeight = 200; le.flexibleHeight = 1;
            var vl = listGo.GetComponent<VerticalLayoutGroup>(); vl.spacing = 2; vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
            _searchList = listGo.GetComponent<RectTransform>();
            RefreshSearch(string.Empty);
        }

        private void BuildVisualizeTab()
        {
            var viz = _app.Visualization;
            AddSectionHeader("CROSS-SECTION CLIPPING");
            var axRow = AddRow(26);
            MakeFlowButton(axRow, "Off", 10, () => viz.SetCrossSection(CrossSectionAxis.Off, viz.CurrentClipPosition));
            MakeFlowButton(axRow, "Horiz (Y)", 10, () => { viz.SetCrossSection(CrossSectionAxis.Horizontal, viz.CurrentClipPosition); SetStatus("Horizontal clip active — cyan tint marks visualization boundary."); });
            MakeFlowButton(axRow, "Vert (X)", 10, () => { viz.SetCrossSection(CrossSectionAxis.Vertical, viz.CurrentClipPosition); SetStatus("Vertical clip active — cyan tint marks visualization boundary."); });
            AddSlider("Section Position", viz.CurrentClipPosition, v => viz.SetCrossSection(viz.CurrentClipAxis == CrossSectionAxis.Off ? CrossSectionAxis.Horizontal : viz.CurrentClipAxis, v));
            AddNote("Note: Cyan-tinted cut edges indicate visualization clipping boundaries, not real anatomical surfaces.");

            AddSectionHeader("TRANSPARENCY MODE");
            AddToggle("Surrounding Transparent", viz.TransparencyEnabled, on => viz.SetTransparency(on, viz.CurrentOpacity));
            AddSlider("Opacity", viz.CurrentOpacity, v => viz.SetTransparency(viz.TransparencyEnabled, v));
            MakeFlowButton(AddRow(26), "Toggle Selected Transparent", 10, () =>
            {
                if (_app.Selection.SelectedBone != null) viz.ToggleSelectedTransparent(_app.Selection.SelectedBone);
                else SetStatus("Select a structure first.", true);
            });

            AddSectionHeader("COLOR CODING");
            var modeRow = AddRow(26);
            MakeFlowButton(modeRow, "Natural", 10, () => { viz.SetVisualizationMode(VisualizationMode.Natural); ShowTab("Viz"); });
            MakeFlowButton(modeRow, "Color-Coded", 10, () => { viz.SetVisualizationMode(VisualizationMode.ColorCoded); ShowTab("Viz"); });

            if (viz.CurrentMode == VisualizationMode.ColorCoded)
            {
                var legend = viz.GetActiveLegend();
                foreach (var item in legend)
                {
                    var row = AddRow(18);
                    var swatch = new GameObject("Swatch", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                    swatch.transform.SetParent(row, false);
                    var sle = swatch.GetComponent<LayoutElement>(); sle.minWidth = 14; sle.preferredWidth = 14; sle.maxWidth = 14;
                    swatch.GetComponent<Image>().color = item.color;
                    var lbl = new GameObject("Txt", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
                    lbl.transform.SetParent(row, false);
                    lbl.GetComponent<LayoutElement>().flexibleWidth = 1;
                    var t = lbl.GetComponent<Text>(); t.font = _font; t.fontSize = 10; t.color = _textMain; t.text = " " + item.label; t.alignment = TextAnchor.MiddleLeft;
                }
            }

            AddSectionHeader("INTERACTIVE MEASUREMENT");
            var mRow = AddRow(26);
            MakeFlowButton(mRow, _app.Measurement.IsActive ? "Stop Measure" : "Start Measure", 10, () =>
            {
                _app.Measurement.SetActive(!_app.Measurement.IsActive);
                ShowTab("Viz");
            });
            MakeFlowButton(mRow, "Clear", 10, () => _app.Measurement.ClearMeasurement());
            AddNote("Model-based distance estimate only (not a clinical measurement).");

            MakeFlowButton(AddRow(26), "Reset All Visuals", 10, () => { viz.ResetAllVisuals(); ShowTab("Viz"); });
        }

        private void BuildLibraryTab()
        {
            AddSectionHeader("ANATOMY MODEL LIBRARY");
            AddNote("Only one model is loaded in memory at a time to stay Quest 3 friendly.");
            var models = _app.Library.Catalog.models;
            foreach (var entry in models)
            {
                var captured = entry;
                bool active = _app.Library.ActiveEntry != null && _app.Library.ActiveEntry.modelId == entry.modelId;
                var card = new GameObject($"Card_{entry.modelId}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement), typeof(Outline));
                card.transform.SetParent(_leftBody, false);
                var ce = card.GetComponent<LayoutElement>(); ce.minHeight = 96;
                card.GetComponent<Image>().color = active ? new Color(0.06f, 0.22f, 0.34f, 0.96f) : new Color(0.06f, 0.11f, 0.19f, 0.94f);
                card.GetComponent<Outline>().effectColor = active ? _accentCyan : _borderCol;
                var cv = card.GetComponent<VerticalLayoutGroup>();
                cv.padding = new RectOffset(8, 8, 6, 6); cv.spacing = 4; cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;

                var topRow = new GameObject("Top", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                topRow.transform.SetParent(card.transform, false);
                topRow.GetComponent<LayoutElement>().minHeight = 46;
                var th = topRow.GetComponent<HorizontalLayoutGroup>(); th.spacing = 8; th.childForceExpandHeight = true; th.childForceExpandWidth = false;

                var previewTex = Resources.Load<Texture2D>(entry.previewResourcePath);
                if (previewTex != null)
                {
                    var imgGo = new GameObject("Preview", typeof(RectTransform), typeof(RawImage), typeof(LayoutElement));
                    imgGo.transform.SetParent(topRow.transform, false);
                    var ile = imgGo.GetComponent<LayoutElement>(); ile.minWidth = 46; ile.preferredWidth = 46; ile.minHeight = 46;
                    imgGo.GetComponent<RawImage>().texture = previewTex;
                }

                var txtGo = new GameObject("Meta", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
                txtGo.transform.SetParent(topRow.transform, false);
                var tle = txtGo.GetComponent<LayoutElement>(); tle.flexibleWidth = 1;
                var t = txtGo.GetComponent<Text>();
                t.font = _font; t.fontSize = 10; t.color = _textMain; t.supportRichText = true;
                t.text = $"<b>{entry.displayName}</b> ({entry.expectedMeshCount} meshes)\n<color=#8FB5CC>{entry.category} • {entry.cardId}</color>";

                var btnRow = new GameObject("Btns", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                btnRow.transform.SetParent(card.transform, false);
                btnRow.GetComponent<LayoutElement>().minHeight = 24;
                var bh = btnRow.GetComponent<HorizontalLayoutGroup>(); bh.spacing = 4; bh.childForceExpandWidth = true; bh.childForceExpandHeight = true;
                MakeFlowButton(btnRow.transform, active ? "Active" : "Explore", 10, () => _app.SwitchModel(captured.modelId));
                MakeFlowButton(btnRow.transform, "Guided Lesson", 10, () =>
                {
                    _app.SwitchModel(captured.modelId);
                    _app.StartGuidedLesson(captured.defaultLessonId, out _);
                    ShowTab("Learn");
                });
            }
        }

        private void BuildLearnTab()
        {
            var modelId = _app.Library.ActiveEntry?.modelId ?? "human_skull";
            AddSectionHeader("GUIDED EXPLORATION LESSONS");
            if (_app.Guided.IsRunning)
            {
                var lesson = _app.Guided.ActiveLesson;
                var step = _app.Guided.CurrentStep;
                AddNote($"<b>{lesson.title}</b>\nStep {_app.Guided.CurrentStepIndex + 1} / {lesson.steps.Count}: <b>{step.title}</b>\n\n{step.narration}");
                var nav = AddRow(26);
                MakeFlowButton(nav, "◀ Prev", 10, () => _app.Guided.PreviousStep());
                MakeFlowButton(nav, "Next ▶", 10, () => _app.Guided.NextStep());
                MakeFlowButton(nav, "Stop", 10, () => _app.Guided.StopLesson());
                return;
            }

            var lessons = _app.Guided.Catalog?.GetForModel(modelId);
            if (lessons == null || lessons.Count == 0)
            {
                AddNote("No lessons registered for this model.");
                return;
            }

            foreach (var l in lessons)
            {
                var captured = l;
                MakeFlowButton(AddRow(28), l.title, 10, () => _app.StartGuidedLesson(captured.lessonId, out _));
                AddNote(l.description);
            }
        }

        private void BuildQuizTab()
        {
            AddSectionHeader("OFFLINE ASSESSMENT (RULE-BASED)");
            AddNote("Verified textbook questions — NOT AI-generated.");
            var quiz = _app.Assessment;
            var modelId = _app.Library.ActiveEntry?.modelId ?? "human_skull";

            if (quiz.IsActive)
            {
                var q = quiz.CurrentQuestion;
                AddNote($"<b>Q{quiz.CurrentIndex + 1}/{quiz.TotalQuestions} ({q.type})</b>\n{q.prompt}");
                bool answeredThis = quiz.Attempts.Count > quiz.CurrentIndex;
                if (q.type != "Click3D" && q.options != null)
                {
                    for (int i = 0; i < q.options.Count; i++)
                    {
                        int idx = i;
                        var b = MakeFlowButton(AddRow(26), q.options[i], 10, () => quiz.SubmitMultipleChoice(idx));
                        b.interactable = !answeredThis;
                    }
                }
                else
                {
                    AddNote(answeredThis ? "Structure click recorded." : "Click the requested structure directly on the 3D model!");
                }

                if (answeredThis)
                {
                    var last = quiz.Attempts[quiz.Attempts.Count - 1];
                    AddNote(last.IsCorrect
                        ? $"<color=#6CE69C><b>Correct!</b></color> {q.explanation}"
                        : $"<color=#FF9E6B><b>Incorrect</b></color> (You chose: {last.GivenAnswer})\n{q.explanation}");
                    MakeFlowButton(AddRow(26), quiz.CurrentIndex < quiz.TotalQuestions - 1 ? "Next Question ▶" : "Finish Quiz", 10, () => quiz.NextQuestion());
                }
                MakeFlowButton(AddRow(24), "Exit Quiz", 10, () => { quiz.StopQuiz(); ShowTab("Quiz"); });
            }
            else if (quiz.IsComplete)
            {
                AddNote($"<b>Score: {quiz.CorrectCount} / {quiz.TotalQuestions}</b>");
                var wrong = new List<QuizAttemptRecord>();
                foreach (var a in quiz.Attempts) if (!a.IsCorrect) wrong.Add(a);
                if (wrong.Count == 0)
                {
                    AddNote("<color=#6CE69C>Perfect score! Zero incorrect answers.</color>");
                }
                else
                {
                    AddSectionHeader("REVIEW INCORRECT");
                    foreach (var w in wrong)
                    {
                        AddNote($"• <b>{w.Question.prompt}</b>\n  Answer: {w.GivenAnswer}\n  Note: {w.Question.explanation}");
                    }
                }
                MakeFlowButton(AddRow(26), "Retry Quiz", 10, () => quiz.StartQuizForModel(modelId, out _));
            }
            else
            {
                MakeFlowButton(AddRow(28), $"Start Quiz ({_app.Library.ActiveEntry?.displayName})", 10, () =>
                {
                    if (!quiz.StartQuizForModel(modelId, out string err)) SetStatus(err, true);
                });
            }
        }

        private void BuildCompareTab()
        {
            AddSectionHeader("STRUCTURE COMPARISON");
            AddNote("Click any structure and press <b>Set Compare A</b> or <b>Set Compare B</b> on the right panel.");
            if (_app.CompareA != null)
            {
                AddNote($"<b>A: {_app.CompareA.anatomicalName}</b> ({_app.CompareA.category})\nLoc: {_app.CompareA.location}\nFn: {_app.CompareA.function}");
            }
            else AddNote("Slot A: <i>Empty</i>");

            if (_app.CompareB != null)
            {
                AddNote($"<b>B: {_app.CompareB.anatomicalName}</b> ({_app.CompareB.category})\nLoc: {_app.CompareB.location}\nFn: {_app.CompareB.function}");
            }
            else AddNote("Slot B: <i>Empty</i>");

            if (_app.CompareA != null && _app.CompareB != null)
            {
                string rel = _app.CompareA.category == _app.CompareB.category
                    ? $"Both belong to <b>{_app.CompareA.category}</b>."
                    : $"<b>{_app.CompareA.category}</b> vs <b>{_app.CompareB.category}</b> within the same anatomical system.";
                AddSectionHeader("RELATIONSHIP");
                AddNote(rel);
            }
            MakeFlowButton(AddRow(26), "Clear Comparison", 10, () => _app.ClearComparison());
        }

        private void RefreshSearch(string query)
        {
            if (_searchList == null) return;
            for (int i = _searchList.childCount - 1; i >= 0; i--) Destroy(_searchList.GetChild(i).gameObject);

            var matches = _app.ModelController.SearchBones(query);
            int max = Mathf.Min(matches.Count, 8);
            for (int i = 0; i < max; i++)
            {
                var bone = matches[i];
                var b = MakeFlowButton(_searchList, bone.Name, 10, () =>
                {
                    if (!bone.IsVisible) bone.Transform.gameObject.SetActive(true);
                    _app.Selection.SelectBone(bone);
                    SetStatus($"Selected: {bone.Name}");
                });
                var le = b.gameObject.GetComponent<LayoutElement>();
                le.minHeight = 22; le.preferredHeight = 22;
            }
        }

        private void UpdateInfoPanel(BonePart part)
        {
            if (_infoTitle == null) return;
            bool has = part != null;
            if (_isolateBtn != null) _isolateBtn.interactable = has;
            if (_hideBtn != null) _hideBtn.interactable = has;
            _app.Labels.SetSelectedPart(part);

            if (!has)
            {
                var active = _app.Library.ActiveEntry;
                _infoTitle.text = active != null ? active.displayName : "Select a structure";
                _infoSubtitle.text = "Drag to orbit • Scroll to zoom";
                _infoCategory.text = active != null ? $"{active.category.ToUpperInvariant()} • {active.expectedMeshCount} MESHES" : "";
                _infoBody.text = active != null
                    ? $"{active.introduction}\n\nClick any structure to inspect verified anatomical details, compare two structures, hide/isolate parts, or inspect internals via Cross-Section and Transparency."
                    : "Select a model from the Library tab.";
                _infoRef.text = "Educational visualization only — not for clinical diagnosis.\nSource: Z-Anatomy (CC BY-SA 4.0) / TA2 / OpenStax A&P 2e";
                return;
            }

            var m = part.Metadata;
            if (m == null)
            {
                _infoTitle.text = part.Name;
                _infoSubtitle.text = "Unmapped mesh";
                _infoCategory.text = "UNMAPPED";
                _infoBody.text = "No metadata entry matched this object name.";
                _infoRef.text = "";
                return;
            }

            _infoTitle.text = m.anatomicalName;
            _infoSubtitle.text = $"{m.latinName}  •  TA2: {m.ta2Id}";
            _infoCategory.text = $"{m.category.ToUpperInvariant()}  •  {m.commonName}";
            _infoBody.text = $"{m.shortExplanation}\n\n<b>Location:</b> {m.location}\n\n<b>Function:</b> {m.function}";
            _infoRef.text = $"Mesh: {part.Name}\nRef: {m.reference}";
        }

        private void SetStatus(string msg, bool warning = false)
        {
            if (_statusText == null) return;
            _statusText.text = msg;
            _statusText.color = warning ? new Color(1f, 0.78f, 0.35f, 1f) : _accentCyan;
        }

        // ===== UI factory helpers =====
        private void ClearBody()
        {
            for (int i = _leftBody.childCount - 1; i >= 0; i--) Destroy(_leftBody.GetChild(i).gameObject);
        }

        private void AddSectionHeader(string text)
        {
            var go = new GameObject("Hdr", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            go.transform.SetParent(_leftBody, false);
            var le = go.GetComponent<LayoutElement>(); le.minHeight = 16; le.preferredHeight = 16;
            var t = go.GetComponent<Text>(); t.font = _font; t.fontSize = 10; t.fontStyle = FontStyle.Bold;
            t.color = _accentCyan; t.text = text; t.alignment = TextAnchor.LowerLeft;
        }

        private void AddNote(string text)
        {
            var go = new GameObject("Note", typeof(RectTransform), typeof(Text), typeof(LayoutElement), typeof(ContentSizeFitter));
            go.transform.SetParent(_leftBody, false);
            var t = go.GetComponent<Text>(); t.font = _font; t.fontSize = 10; t.color = _textMuted;
            t.text = text; t.supportRichText = true; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            var csf = go.GetComponent<ContentSizeFitter>(); csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private Transform AddRow(float height)
        {
            var go = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(_leftBody, false);
            var le = go.GetComponent<LayoutElement>(); le.minHeight = height; le.preferredHeight = height;
            var h = go.GetComponent<HorizontalLayoutGroup>(); h.spacing = 4; h.childForceExpandWidth = true; h.childForceExpandHeight = true;
            return go.transform;
        }

        private Button MakeFlowButton(Transform parent, string label, int fontSize, Action onClick)
        {
            var go = new GameObject($"Btn_{label}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = _bgButton;
            go.GetComponent<Outline>().effectColor = _borderCol;
            var le = go.GetComponent<LayoutElement>(); le.flexibleWidth = 1; le.minHeight = 22;
            var btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            MakeText(go.transform, "Lbl", label, fontSize, FontStyle.Bold, _textMain, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return btn;
        }

        private Toggle AddToggle(string label, bool initial, Action<bool> onChanged)
        {
            var row = AddRow(22);
            var go = new GameObject("Toggle", typeof(RectTransform), typeof(Toggle), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1;
            var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image), typeof(Outline));
            bg.transform.SetParent(go.transform, false);
            var bgr = bg.GetComponent<RectTransform>(); bgr.anchorMin = new Vector2(0, 0.5f); bgr.anchorMax = new Vector2(0, 0.5f); bgr.pivot = new Vector2(0, 0.5f); bgr.sizeDelta = new Vector2(16, 16);
            bg.GetComponent<Image>().color = _bgButton; bg.GetComponent<Outline>().effectColor = _accentCyan;
            var chk = new GameObject("Chk", typeof(RectTransform), typeof(Image));
            chk.transform.SetParent(bg.transform, false);
            var cr = chk.GetComponent<RectTransform>(); cr.anchorMin = new Vector2(0.2f, 0.2f); cr.anchorMax = new Vector2(0.8f, 0.8f); cr.offsetMin = cr.offsetMax = Vector2.zero;
            chk.GetComponent<Image>().color = _accentCyan;
            MakeText(go.transform, "Lbl", label, 10, FontStyle.Bold, _textMain, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, new Vector2(22, 0), Vector2.zero);
            var tg = go.GetComponent<Toggle>(); tg.targetGraphic = bg.GetComponent<Image>(); tg.graphic = chk.GetComponent<Image>(); tg.isOn = initial;
            tg.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            return tg;
        }

        private (Slider, Text) AddSlider(string label, float initial, Action<float> onChanged)
        {
            var hdr = AddRow(16);
            var lGo = new GameObject("Lbl", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            lGo.transform.SetParent(hdr, false); lGo.GetComponent<LayoutElement>().flexibleWidth = 1;
            var lt = lGo.GetComponent<Text>(); lt.font = _font; lt.fontSize = 10; lt.fontStyle = FontStyle.Bold; lt.color = _textMuted; lt.text = label;
            var vGo = new GameObject("Val", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            vGo.transform.SetParent(hdr, false); vGo.GetComponent<LayoutElement>().preferredWidth = 42;
            var vt = vGo.GetComponent<Text>(); vt.font = _font; vt.fontSize = 10; vt.fontStyle = FontStyle.Bold; vt.color = _accentCyan; vt.alignment = TextAnchor.MiddleRight;
            vt.text = $"{Mathf.RoundToInt(initial * 100f)}%";

            var sRow = AddRow(18);
            var sGo = new GameObject("Slider", typeof(RectTransform), typeof(Slider), typeof(LayoutElement));
            sGo.transform.SetParent(sRow, false); sGo.GetComponent<LayoutElement>().flexibleWidth = 1;
            var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(sGo.transform, false);
            var bgr = bg.GetComponent<RectTransform>(); bgr.anchorMin = new Vector2(0, 0.35f); bgr.anchorMax = new Vector2(1, 0.65f); bgr.offsetMin = bgr.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.14f, 0.22f, 0.34f, 1f);
            var fa = new GameObject("FillArea", typeof(RectTransform)); fa.transform.SetParent(sGo.transform, false);
            var far = fa.GetComponent<RectTransform>(); far.anchorMin = new Vector2(0, 0.35f); far.anchorMax = new Vector2(1, 0.65f); far.offsetMin = far.offsetMax = Vector2.zero;
            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image)); fill.transform.SetParent(fa.transform, false);
            var fr = fill.GetComponent<RectTransform>(); fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = fr.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = _accentCyan;
            var ha = new GameObject("HandleArea", typeof(RectTransform)); ha.transform.SetParent(sGo.transform, false);
            var har = ha.GetComponent<RectTransform>(); har.anchorMin = Vector2.zero; har.anchorMax = Vector2.one; har.offsetMin = new Vector2(6, 0); har.offsetMax = new Vector2(-6, 0);
            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image)); handle.transform.SetParent(ha.transform, false);
            var hr = handle.GetComponent<RectTransform>(); hr.sizeDelta = new Vector2(12, 16);
            handle.GetComponent<Image>().color = _textMain;

            var s = sGo.GetComponent<Slider>(); s.fillRect = fr; s.handleRect = hr; s.targetGraphic = handle.GetComponent<Image>(); s.minValue = 0f; s.maxValue = 1f; s.value = initial;
            s.onValueChanged.AddListener(v => { vt.text = $"{Mathf.RoundToInt(v * 100f)}%"; onChanged?.Invoke(v); });
            return (s, vt);
        }

        private InputField AddInputField(string placeholder, Action<string> onChanged)
        {
            var row = AddRow(26);
            var go = new GameObject("SearchInput", typeof(RectTransform), typeof(Image), typeof(InputField), typeof(Outline), typeof(LayoutElement));
            go.transform.SetParent(row, false); go.GetComponent<LayoutElement>().flexibleWidth = 1;
            go.GetComponent<Image>().color = new Color(0.03f, 0.06f, 0.11f, 0.96f);
            go.GetComponent<Outline>().effectColor = _borderCol;
            var ph = MakeText(go.transform, "Ph", placeholder, 10, FontStyle.Italic, new Color(0.55f, 0.65f, 0.78f, 0.8f), TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, new Vector2(8, 2), new Vector2(-8, -2));
            var tx = MakeText(go.transform, "Tx", "", 10, FontStyle.Normal, _textMain, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, new Vector2(8, 2), new Vector2(-8, -2));
            tx.supportRichText = false;
            var input = go.GetComponent<InputField>(); input.placeholder = ph; input.textComponent = tx;
            input.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            return input;
        }

        private GameObject MakePanel(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
            go.GetComponent<Image>().color = col;
            var ol = go.GetComponent<Outline>(); ol.effectColor = _borderCol; ol.effectDistance = new Vector2(1, -1);
            return go;
        }

        private Text MakeText(Transform parent, string name, string txt, int size, FontStyle style, Color col, TextAnchor align, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = oMin; rt.offsetMax = oMax;
            var t = go.GetComponent<Text>(); t.font = _font; t.text = txt; t.fontSize = size; t.fontStyle = style; t.color = col; t.alignment = align; t.raycastTarget = false;
            return t;
        }
    }
}
