using System;
using AnatoCards.Core;
using UnityEngine;
using UnityEngine.UI;
using VisionCards.Animations;

namespace VisionCards.XR
{
    /// <summary>
    /// Lightweight stereoscopic World-Space Canvas toolbar created automatically ONLY when
    /// an active XR headset display is running (e.g., Meta Quest 3), because legacy OnGUI
    /// does not render comfortably in binocular Vulkan Multiview.
    /// Keeps desktop screens clean while giving Quest users readable floating buttons.
    /// </summary>
    public class WorldSpaceXRQuickBar : MonoBehaviour
    {
        private AnatomyLabAppController _app;
        private XRExperienceModeController _xrMode;
        private GameObject _canvasGo;
        private Text _statusText;
        private Font _font;

        public void Initialize(AnatomyLabAppController app, XRExperienceModeController xrMode, bool forceShowInDesktopPreview = false)
        {
            _app = app;
            _xrMode = xrMode;
            if (!forceShowInDesktopPreview && !XRExperienceModeController.DetectActiveXRDisplay())
            {
                return;
            }
            BuildCanvas();
        }

        private void BuildCanvas()
        {
            if (_canvasGo != null) return;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            _canvasGo = new GameObject("VisionCards_WorldSpaceXRBar");
            var canvas = _canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            _canvasGo.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
            _canvasGo.AddComponent<GraphicRaycaster>();

            var rt = _canvasGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(960f, 170f);
            rt.localScale = Vector3.one * 0.0009f; // ~0.86 m wide at 1.15 m comfortable reading distance
            rt.position = new Vector3(0f, -0.34f, -0.58f);
            rt.rotation = Quaternion.Euler(14f, 0f, 0f);

            var bg = _canvasGo.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.08f, 0.14f, 0.90f);

            // Title / status strip
            var titleGo = new GameObject("Status");
            titleGo.transform.SetParent(_canvasGo.transform, false);
            var trt = titleGo.AddComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.02f, 0.62f);
            trt.anchorMax = new Vector2(0.98f, 0.95f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            _statusText = titleGo.AddComponent<Text>();
            _statusText.font = _font;
            _statusText.fontSize = 24;
            _statusText.alignment = TextAnchor.MiddleCenter;
            _statusText.color = new Color(0.32f, 0.88f, 0.98f, 1f);
            _statusText.text = "VISIONCARDS XR — Mixed Reality Control Bar (VC-003 -> VC-005)";

            // Row of large VR-friendly buttons
            var rowGo = new GameObject("ButtonsRow");
            rowGo.transform.SetParent(_canvasGo.transform, false);
            var rrt = rowGo.AddComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.02f, 0.10f);
            rrt.anchorMax = new Vector2(0.98f, 0.56f);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;
            var hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            AddButton(rowGo.transform, "Earth", () => Switch("earth", "VC-003 Earth"));
            AddButton(rowGo.transform, "Skull", () => Switch("human_skull", "VC-001 Skull"));
            AddButton(rowGo.transform, "Solar", () => Switch("solar-system", "VC-004 Solar System"));
            AddButton(rowGo.transform, "Heart", () => Switch("human_heart", "VC-002 Heart"));
            AddButton(rowGo.transform, "Volcano", () => Switch("volcano", "VC-005 Volcano"));
            AddButton(rowGo.transform, "Explode", () =>
            {
                if (_app == null) return;
                float next = _app.Exploded.CurrentFactor > 0.2f ? 0f : 0.6f;
                _app.SetExplosionFactor(next);
                SetStatus(next > 0f ? "Exploded view active" : "Restored assembled model");
            });
            AddButton(rowGo.transform, "Play/Pause", () =>
            {
                var anim = _app?.Library?.ActiveInstance?.GetComponent<IModuleAnimator>();
                if (anim != null) { anim.TogglePlayPause(); SetStatus($"{anim.AnimationTitle}: {anim.CurrentStageLabel}"); }
                else SetStatus("No animation on active model");
            });
            AddButton(rowGo.transform, "MR / Lab", () =>
            {
                if (_xrMode == null) return;
                _xrMode.ToggleMode();
                SetStatus(_xrMode.ActiveModeLabel);
            });
            AddButton(rowGo.transform, "Reset", () =>
            {
                _app?.ResetAll();
                SetStatus("Model & view reset");
            });
        }

        private void AddButton(Transform parent, string label, Action onClick)
        {
            var go = new GameObject($"Btn_{label}");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.11f, 0.20f, 0.32f, 0.96f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var tgo = new GameObject("Text");
            tgo.transform.SetParent(go.transform, false);
            var trt = tgo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var txt = tgo.AddComponent<Text>();
            txt.font = _font;
            txt.fontSize = 18;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = label;
        }

        private void Switch(string modelId, string label)
        {
            if (_app == null) return;
            _app.SwitchModel(modelId);
            SetStatus($"Active: {label}");
        }

        private void SetStatus(string msg)
        {
            if (_statusText != null) _statusText.text = msg;
        }
    }
}
