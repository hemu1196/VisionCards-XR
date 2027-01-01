using System;
using System.Collections.Generic;
using AnatoCards.Core;
using UnityEngine;
using VisionCards.AI;
using VisionCards.Animations;
using VisionCards.Cards;
using VisionCards.Lab;
using VisionCards.Learning;
using VisionCards.XR;

namespace VisionCards.UI
{
    /// <summary>
    /// Self-attaching VisionCards XR platform overlay (Phases 5–10).
    /// Adds Virtual Science Laboratory backdrop, Splash/Main Menu, skippable Tutorial,
    /// Simulated Card Scanner (VCXR|v1|...), context-aware AI Tutor drawer,
    /// bilingual EN/TE LearningContent progress/revision summary, contextual
    /// IModuleAnimator controls, and 5–7 min Faculty Presentation Mode
    /// WITHOUT modifying or risking existing serialized SkullExplorer.unity references.
    /// </summary>
    public class VisionCardsPlatformOverlay : MonoBehaviour
    {
        private enum DrawerMode
        {
            None,
            MainMenu,
            Tutorial,
            CardScanner,
            AITutor,
            Progress,
            Settings,
            Presentation
        }

        private static readonly (string cardId, string modelId, string label, string talkingPoint)[] PresentationSeq =
        {
            ("VC-003", "earth", "1. Earth's Internal Structure", "Schematic cutaway: show crust, mantle, liquid Fe-Ni outer core (geodynamo), solid inner core. Try Explode."),
            ("VC-001", "human_skull", "2. Human Skull", "50 mapped meshes (22 bones + 28 teeth). Click Frontal/Sphenoid/Mandible, isolate, or explode."),
            ("VC-004", "solar-system", "3. Solar System", "Schematic orbits & speed slider. Ask AI: 'Show me Saturn'. Note scale disclaimer."),
            ("VC-002", "human_heart", "4. Human Heart", "18 cardiac structures. Start simplified heartbeat cycle & note blue coloring is symbolic."),
            ("VC-005", "volcano", "5. Volcano", "Half-cutaway stratovolcano: magma chamber vs lava flow, ash plume, 4 eruption stages.")
        };

        private AnatomyLabAppController _app;
        private VirtualLabEnvironment _lab;
        private CardRecognitionManager _cards;
        private AITutorClient _ai;
        private BilingualLearningLibrary _bilingual;
        private XRExperienceModeController _xrMode;
        private QuestQRTrackingBridge _qrBridge;
        private string _aiEndpointDraft = "http://127.0.0.1:8088/ask";

        private DrawerMode _drawer = DrawerMode.MainMenu;
        private int _tutorialStep;
        private int _presentIndex;
        private bool _presentActive;
        private bool _reducedMotion;
        private string _aiInput = "Why is Earth's outer core liquid?";
        private string _scanInput = "VCXR|v1|VC-003|earth";
        private string _statusLine = "Virtual Science Lab ready.";
        private Font _uiFont;
        private bool _stylesReady;
        private GUIStyle _boxStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _accentBtnStyle;
        private Vector2 _scroll;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<VisionCardsPlatformOverlay>() != null) return;
            var go = new GameObject("VisionCardsPlatformSystems");
            DontDestroyOnLoad(go);
            go.AddComponent<VisionCardsPlatformOverlay>();
        }

        private void Start()
        {
            _app = FindAnyObjectByType<AnatomyLabAppController>(FindObjectsInactive.Include);
            _bilingual = new BilingualLearningLibrary();
            _bilingual.LoadAllFromResources();

            _lab = gameObject.AddComponent<VirtualLabEnvironment>();
            _lab.BuildIfNeeded();

            _cards = gameObject.AddComponent<CardRecognitionManager>();
            _cards.Initialize(_app);
            _cards.OnTrackingStateChanged += (_, msg) => _statusLine = msg;

            _ai = gameObject.AddComponent<AITutorClient>();
            _ai.Initialize(_app, _bilingual);
            _aiEndpointDraft = _ai.EndpointUrl;
            _ai.OnResponseReceived += resp =>
            {
                _statusLine = $"AI [{resp.source_mode}]" + (string.IsNullOrEmpty(_ai.LastActionStatus) ? "" : $" | {_ai.LastActionStatus}");
            };

            _xrMode = gameObject.AddComponent<XRExperienceModeController>();
            _xrMode.Initialize(Camera.main, _lab);

            _qrBridge = gameObject.AddComponent<QuestQRTrackingBridge>();
            _qrBridge.Initialize(_cards, _app != null && _app.Orbit != null ? _app.Orbit.Target : null);

            var xrBar = gameObject.AddComponent<WorldSpaceXRQuickBar>();
            xrBar.Initialize(_app, _xrMode, forceShowInDesktopPreview: false);

            try
            {
                _uiFont = Font.CreateDynamicFontFromOSFont(new[] { "Nirmala UI", "Segoe UI", "Arial" }, 13);
            }
            catch
            {
                _uiFont = null;
            }
        }

        private void EnsureStyles()
        {
            if (_stylesReady) return;
            _stylesReady = true;

            Texture2D MakeTex(Color c)
            {
                var t = new Texture2D(1, 1);
                t.SetPixel(0, 0, c);
                t.Apply();
                return t;
            }

            _boxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = MakeTex(new Color(0.05f, 0.08f, 0.13f, 0.94f)), textColor = Color.white },
                padding = new RectOffset(14, 14, 12, 12)
            };
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont,
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.32f, 0.88f, 0.98f, 1f) },
                wordWrap = true
            };
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont,
                fontSize = 13,
                normal = { textColor = new Color(0.92f, 0.94f, 0.97f, 1f) },
                wordWrap = true
            };
            _smallStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont,
                fontSize = 11,
                normal = { textColor = new Color(0.72f, 0.80f, 0.88f, 1f) },
                wordWrap = true
            };
            _btnStyle = new GUIStyle(GUI.skin.button)
            {
                font = _uiFont,
                fontSize = 12,
                normal = { background = MakeTex(new Color(0.11f, 0.16f, 0.24f, 0.96f)), textColor = Color.white },
                hover = { background = MakeTex(new Color(0.16f, 0.25f, 0.36f, 1f)), textColor = Color.white },
                padding = new RectOffset(8, 8, 6, 6)
            };
            _accentBtnStyle = new GUIStyle(_btnStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { background = MakeTex(new Color(0.08f, 0.45f, 0.62f, 1f)), textColor = Color.white },
                hover = { background = MakeTex(new Color(0.12f, 0.58f, 0.78f, 1f)), textColor = Color.white }
            };
        }

        private IModuleAnimator GetActiveAnimator()
        {
            var inst = _app?.Library?.ActiveInstance;
            return inst != null ? inst.GetComponent<IModuleAnimator>() : null;
        }

        private void OnGUI()
        {
            if (_app == null) return;
            EnsureStyles();

            DrawTopUtilityBar();
            DrawActiveAnimationBar();

            switch (_drawer)
            {
                case DrawerMode.MainMenu: DrawMainMenu(); break;
                case DrawerMode.Tutorial: DrawTutorial(); break;
                case DrawerMode.CardScanner: DrawCardScanner(); break;
                case DrawerMode.AITutor: DrawAITutor(); break;
                case DrawerMode.Progress: DrawProgress(); break;
                case DrawerMode.Settings: DrawSettings(); break;
                case DrawerMode.Presentation: DrawPresentationBar(); break;
            }
        }

        private void DrawTopUtilityBar()
        {
            float w = Mathf.Min(Screen.width - 20f, 820f);
            GUILayout.BeginArea(new Rect((Screen.width - w) * 0.5f, 8f, w, 36f));
            GUILayout.BeginHorizontal(_boxStyle);

            if (GUILayout.Button("Menu", _drawer == DrawerMode.MainMenu ? _accentBtnStyle : _btnStyle, GUILayout.Width(58)))
                _drawer = _drawer == DrawerMode.MainMenu ? DrawerMode.None : DrawerMode.MainMenu;
            if (GUILayout.Button("Scan Card", _drawer == DrawerMode.CardScanner ? _accentBtnStyle : _btnStyle, GUILayout.Width(78)))
                _drawer = _drawer == DrawerMode.CardScanner ? DrawerMode.None : DrawerMode.CardScanner;
            if (GUILayout.Button("AI Tutor", _drawer == DrawerMode.AITutor ? _accentBtnStyle : _btnStyle, GUILayout.Width(72)))
                _drawer = _drawer == DrawerMode.AITutor ? DrawerMode.None : DrawerMode.AITutor;
            if (GUILayout.Button("Progress", _drawer == DrawerMode.Progress ? _accentBtnStyle : _btnStyle, GUILayout.Width(72)))
                _drawer = _drawer == DrawerMode.Progress ? DrawerMode.None : DrawerMode.Progress;
            if (GUILayout.Button("Present", _drawer == DrawerMode.Presentation ? _accentBtnStyle : _btnStyle, GUILayout.Width(68)))
            {
                _presentActive = true;
                _drawer = DrawerMode.Presentation;
                LoadPresentationStep(_presentIndex);
            }
            if (GUILayout.Button(_bilingual.ActiveLanguage == "en" ? "EN / తెలుగు" : "తెలుగు / EN", _btnStyle, GUILayout.Width(94)))
            {
                _bilingual.ActiveLanguage = _bilingual.ActiveLanguage == "en" ? "te" : "en";
                _statusLine = _bilingual.ActiveLanguage == "te" ? "భాష: తెలుగు (OS Nirmala UI ఫాంట్)" : "Language: English";
            }
            if (GUILayout.Button("Settings", _drawer == DrawerMode.Settings ? _accentBtnStyle : _btnStyle, GUILayout.Width(68)))
                _drawer = _drawer == DrawerMode.Settings ? DrawerMode.None : DrawerMode.Settings;

            GUILayout.Label($"  {_statusLine}", _smallStyle);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawActiveAnimationBar()
        {
            var anim = GetActiveAnimator();
            if (anim == null || _drawer == DrawerMode.MainMenu) return;

            float w = 520f;
            float h = 66f;
            GUILayout.BeginArea(new Rect((Screen.width - w) * 0.5f, Screen.height - h - 10f, w, h), _boxStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label($"{anim.AnimationTitle}: {anim.CurrentStageLabel}", _bodyStyle, GUILayout.Width(240));
            if (GUILayout.Button(anim.IsPlaying ? "Pause" : "Play", _accentBtnStyle, GUILayout.Width(58)))
                anim.TogglePlayPause();
            if (GUILayout.Button("Restart", _btnStyle, GUILayout.Width(62)))
                anim.Restart();
            GUILayout.Label($"{anim.SpeedMultiplier:F1}x", _smallStyle, GUILayout.Width(32));
            float newSpd = GUILayout.HorizontalSlider(anim.SpeedMultiplier, 0.25f, 3f, GUILayout.Width(80));
            if (Mathf.Abs(newSpd - anim.SpeedMultiplier) > 0.01f) anim.SetSpeed(newSpd);
            GUILayout.EndHorizontal();
            GUILayout.Label(anim.DisclaimerText, _smallStyle);
            GUILayout.EndArea();
        }

        private void DrawMainMenu()
        {
            float w = 440f, h = 420f;
            GUILayout.BeginArea(new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h), _boxStyle);
            GUILayout.Label("VISIONCARDS XR", _titleStyle);
            GUILayout.Label("AI-Powered Multi-Domain Mixed Reality Learning Platform\n23CSE375 • Virtual Science Laboratory (Desktop Ready)", _smallStyle);
            GUILayout.Space(8);

            if (GUILayout.Button("Start Learning (VC-003 Earth → Mixed Sequence)", _accentBtnStyle))
            {
                _drawer = DrawerMode.None;
                _app.SwitchModel("earth");
            }
            if (GUILayout.Button("Explore All 5 Modules (+ Bonus Brain)", _btnStyle))
                _drawer = DrawerMode.CardScanner;
            if (GUILayout.Button("Scan Educational Card (Simulated Desktop)", _btnStyle))
                _drawer = DrawerMode.CardScanner;
            if (GUILayout.Button("Open Interactive Tutorial", _btnStyle))
            {
                _tutorialStep = 0;
                _drawer = DrawerMode.Tutorial;
            }
            if (GUILayout.Button("AI Contextual Tutor (EN / తెలుగు)", _btnStyle))
                _drawer = DrawerMode.AITutor;
            if (GUILayout.Button("Faculty Presentation Mode (5–7 min)", _btnStyle))
            {
                _presentIndex = 0;
                _presentActive = true;
                _drawer = DrawerMode.Presentation;
                LoadPresentationStep(0);
            }
            if (GUILayout.Button("Learning Progress & Revision Summary", _btnStyle))
                _drawer = DrawerMode.Progress;
            if (GUILayout.Button("Settings (Language / Motion / Lab Backdrop)", _btnStyle))
                _drawer = DrawerMode.Settings;
            GUILayout.Space(6);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Close Menu", _btnStyle)) _drawer = DrawerMode.None;
            if (GUILayout.Button("Exit App", _btnStyle)) Application.Quit();
            GUILayout.EndHorizontal();
            GUILayout.Space(6);
            GUILayout.Label($"Loaded: {_bilingual.TotalLoadedModules} bilingual modules • {_bilingual.TotalLoadedQuestions} quiz questions.\nNote: Optical Quest 3 QR tracking requires connected Horizon OS v78+ headset.", _smallStyle);
            GUILayout.EndArea();
        }

        private void DrawTutorial()
        {
            string[] steps =
            {
                "1/5 Present or Select a Card: Use 'Scan Card' to simulate VCXR|v1 payloads (or hold a printed card on Meta Quest 3).",
                "2/5 Rotate & Zoom: Left-drag to orbit smoothly around the 3D model. Scroll mouse wheel to zoom in/out.",
                "3/5 Select Components: Click directly on any bone, heart chamber, Earth layer, planet, or volcano structure.",
                "4/5 Visualize & Animate: Use the HUD tabs (Explode, Cross-Section, Transparency, Color-Code) and Play/Pause bar.",
                "5/5 Ask AI & Quiz: Open AI Tutor to ask questions in English/Telugu or test yourself with 100 adaptive questions."
            };
            float w = 430f, h = 210f;
            GUILayout.BeginArea(new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h), _boxStyle);
            GUILayout.Label("Interactive Controls Tutorial", _titleStyle);
            GUILayout.Space(6);
            GUILayout.Label(steps[Mathf.Clamp(_tutorialStep, 0, steps.Length - 1)], _bodyStyle);
            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Prev", _btnStyle) && _tutorialStep > 0) _tutorialStep--;
            if (GUILayout.Button(_tutorialStep < steps.Length - 1 ? "Next" : "Finish", _accentBtnStyle))
            {
                if (_tutorialStep < steps.Length - 1) _tutorialStep++;
                else _drawer = DrawerMode.None;
            }
            if (GUILayout.Button("Skip", _btnStyle)) _drawer = DrawerMode.None;
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawCardScanner()
        {
            float w = 390f, h = 340f;
            GUILayout.BeginArea(new Rect(14f, 54f, w, h), _boxStyle);
            GUILayout.Label("Card Scanner (SIMULATED DESKTOP MODE)", _titleStyle);
            GUILayout.Label("Simulates Meta Quest 3 MRUK QR payloads (`VCXR|v1|<CARD_ID>|<MODULE_ID>`). Not live optical camera tracking.", _smallStyle);
            GUILayout.Space(6);

            _scanInput = GUILayout.TextField(_scanInput);
            if (GUILayout.Button("Parse & Load Payload", _accentBtnStyle))
            {
                _cards.ProcessPayload(_scanInput, CardRecognitionSource.SimulatedDesktop, out _statusLine);
            }
            GUILayout.Space(6);
            GUILayout.Label("Mixed Presentation Order (VC-003 → VC-005):", _smallStyle);
            foreach (var p in PresentationSeq)
            {
                if (GUILayout.Button($"Scan {p.cardId} — {p.label.Substring(3)}", _btnStyle))
                {
                    _scanInput = $"VCXR|v1|{p.cardId}|{(p.modelId == "human_skull" ? "skull" : p.modelId == "human_heart" ? "heart" : p.modelId)}";
                    _cards.SimulateScanCardId(p.cardId, out _statusLine);
                }
            }
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Bonus: Brain", _btnStyle)) _app.SwitchModel("human_brain");
            if (GUILayout.Button("Sim Tracking Loss", _btnStyle)) _cards.ReportOpticalTrackingLost();
            if (GUILayout.Button("Close", _btnStyle)) _drawer = DrawerMode.None;
            GUILayout.EndHorizontal();
            GUILayout.Label($"State: {_cards.TrackingState} | Source: {_cards.LastSource}", _smallStyle);
            GUILayout.EndArea();
        }

        private void DrawAITutor()
        {
            float w = 410f, h = 360f;
            GUILayout.BeginArea(new Rect(14f, 54f, w, h), _boxStyle);
            GUILayout.Label("AI Contextual Science Tutor", _titleStyle);
            GUILayout.Label($"Context: {_app.Library?.ActiveEntry?.displayName ?? "none"} | Part: {_app.Selection?.SelectedBone?.Metadata?.id ?? "none"} | Lang: {_bilingual.ActiveLanguage.ToUpperInvariant()}", _smallStyle);
            GUILayout.Space(4);
            _aiInput = GUILayout.TextField(_aiInput);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(_ai.IsBusy ? "Thinking..." : "Ask Tutor", _accentBtnStyle) && !_ai.IsBusy)
                _ai.AskQuestion(_aiInput, _bilingual.ActiveLanguage);
            if (GUILayout.Button("Show Saturn", _btnStyle))
            {
                _aiInput = "Show me Saturn";
                _app.SwitchModel("solar-system");
                _ai.AskQuestion(_aiInput, _bilingual.ActiveLanguage);
            }
            if (GUILayout.Button("Close", _btnStyle)) _drawer = DrawerMode.None;
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            GUILayout.Label($"Mode: {_ai.LastSourceMode}", _smallStyle);
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(155));
            GUILayout.Label(_ai.LastAnswer, _bodyStyle);
            if (!string.IsNullOrEmpty(_ai.LastActionStatus))
                GUILayout.Label($"[{_ai.LastActionStatus}]", _smallStyle);
            GUILayout.EndScrollView();
            GUILayout.Label("Run `python AIBackend/server.py` for full 136-doc RAG (or env-configured LLM). Falls back offline automatically.", _smallStyle);
            GUILayout.EndArea();
        }

        private void DrawProgress()
        {
            float w = 390f, h = 310f;
            GUILayout.BeginArea(new Rect(14f, 54f, w, h), _boxStyle);
            GUILayout.Label("Adaptive Learning Progress", _titleStyle);
            GUILayout.Label($"Bundled question bank: {_bilingual.TotalLoadedQuestions} bilingual questions (EN/TE)", _smallStyle);
            GUILayout.Space(6);
            foreach (var p in PresentationSeq)
            {
                var prog = _bilingual.GetProgress(p.modelId);
                GUILayout.Label($"• {p.cardId} {_bilingual.GetLocalizedTitle(p.modelId, p.label)}: {prog.correct}/{prog.total} ({(prog.total > 0 ? $"{prog.accuracy * 100f:F0}%" : "not started")})", _bodyStyle);
            }
            GUILayout.Space(8);
            GUILayout.Label("Suggested Revision:", _titleStyle);
            foreach (var s in _bilingual.GetRevisionSuggestions())
                GUILayout.Label($"  – {s}", _smallStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Close", _btnStyle)) _drawer = DrawerMode.None;
            GUILayout.EndArea();
        }

        private void DrawSettings()
        {
            float w = 390f, h = 340f;
            GUILayout.BeginArea(new Rect(14f, 54f, w, h), _boxStyle);
            GUILayout.Label("VisionCards XR Settings", _titleStyle);
            if (GUILayout.Button($"Language: {(_bilingual.ActiveLanguage == "en" ? "English" : "తెలుగు (Telugu)")}", _btnStyle))
                _bilingual.ActiveLanguage = _bilingual.ActiveLanguage == "en" ? "te" : "en";
            if (_xrMode != null && GUILayout.Button($"Mode: {(_xrMode.CurrentMode == ExperienceMode.MixedRealityPassthrough ? "Mixed Reality (Passthrough)" : "Virtual Science Lab")}", _accentBtnStyle))
            {
                _xrMode.ToggleMode();
                _statusLine = _xrMode.ActiveModeLabel;
            }
            if (_xrMode != null && _app?.Orbit?.Target != null && GUILayout.Button("Recenter Model Ahead", _btnStyle))
                _xrMode.RecenterInFrontOfUser(_app.Orbit.Target);
            bool rm = GUILayout.Toggle(_reducedMotion, " Reduced Motion (pauses auto-animations)");
            if (rm != _reducedMotion)
            {
                _reducedMotion = rm;
                var anim = GetActiveAnimator();
                if (anim != null && _reducedMotion) anim.Pause();
            }
            GUILayout.Space(6);
            GUILayout.Label("AI Backend URL (run AIBackend/Start-AI-Backend-LAN.ps1 for live Quest LAN IP):", _smallStyle);
            _aiEndpointDraft = GUILayout.TextField(_aiEndpointDraft);
            if (GUILayout.Button("Save AI Endpoint", _btnStyle))
            {
                _ai.EndpointUrl = _aiEndpointDraft;
                _statusLine = $"AI endpoint set: {_ai.EndpointUrl}";
            }
            if (_qrBridge != null)
                GUILayout.Label($"QR Backend: {_qrBridge.BackendStatus}", _smallStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Close", _btnStyle)) _drawer = DrawerMode.None;
            GUILayout.EndArea();
        }

        private void DrawPresentationBar()
        {
            if (!_presentActive) return;
            var cur = PresentationSeq[Mathf.Clamp(_presentIndex, 0, PresentationSeq.Length - 1)];
            float w = 640f, h = 92f;
            GUILayout.BeginArea(new Rect((Screen.width - w) * 0.5f, 50f, w, h), _boxStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Faculty Demo ({_presentIndex + 1}/{PresentationSeq.Length}): {cur.cardId} — {cur.label}", _titleStyle);
            if (GUILayout.Button("◄ Prev", _btnStyle, GUILayout.Width(68)) && _presentIndex > 0)
                LoadPresentationStep(--_presentIndex);
            if (GUILayout.Button("Next ►", _accentBtnStyle, GUILayout.Width(68)) && _presentIndex < PresentationSeq.Length - 1)
                LoadPresentationStep(++_presentIndex);
            if (GUILayout.Button("Exit Demo", _btnStyle, GUILayout.Width(76)))
            {
                _presentActive = false;
                _drawer = DrawerMode.None;
            }
            GUILayout.EndHorizontal();
            GUILayout.Label(cur.talkingPoint, _bodyStyle);
            GUILayout.EndArea();
        }

        private void LoadPresentationStep(int idx)
        {
            _presentIndex = Mathf.Clamp(idx, 0, PresentationSeq.Length - 1);
            var step = PresentationSeq[_presentIndex];
            _app.SwitchModel(step.modelId);
            if (_reducedMotion) GetActiveAnimator()?.Pause();
            _statusLine = $"Presentation {step.cardId} loaded (manual fallback active).";
        }
    }
}
