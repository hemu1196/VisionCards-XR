using System;
using AnatoCards.Core;
using UnityEngine;
using VisionCards.Lab;

namespace VisionCards.XR
{
    public enum ExperienceMode
    {
        VirtualScienceLab,
        MixedRealityPassthrough
    }

    /// <summary>
    /// Live mode switcher between Mixed Reality (Quest 3 Passthrough — transparent camera clear color,
    /// lab walls hidden) and Virtual Science Laboratory (immersive slate/navy environment).
    /// Also tracks whether an actual XR display subsystem is running so desktop stays 100% compatible.
    /// </summary>
    public class XRExperienceModeController : MonoBehaviour
    {
        private Camera _mainCam;
        private VirtualLabEnvironment _lab;
        private Color _originalBgColor = new Color(0.043f, 0.071f, 0.125f, 1f);
        private CameraClearFlags _originalClearFlags = CameraClearFlags.SolidColor;
        private ExperienceMode _mode = ExperienceMode.VirtualScienceLab;

        public ExperienceMode CurrentMode => _mode;
        public bool IsXRHeadsetActive { get; private set; }
        public string ActiveModeLabel => _mode == ExperienceMode.MixedRealityPassthrough
            ? (IsXRHeadsetActive ? "Mixed Reality (Passthrough Active)" : "Mixed Reality (Preview — Connect Quest 3 for Live Passthrough)")
            : "Virtual Science Laboratory";

        public event Action<ExperienceMode> OnModeChanged;

        public void Initialize(Camera mainCam, VirtualLabEnvironment lab)
        {
            _mainCam = mainCam != null ? mainCam : Camera.main;
            _lab = lab;
            if (_mainCam != null)
            {
                _originalBgColor = _mainCam.backgroundColor;
                _originalClearFlags = _mainCam.clearFlags;
            }
            IsXRHeadsetActive = DetectActiveXRDisplay();
            ApplyMode(_mode);
        }

        public static bool DetectActiveXRDisplay()
        {
            try
            {
                var displays = new System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem>();
                SubsystemManager.GetSubsystems(displays);
                foreach (var d in displays)
                {
                    if (d != null && d.running) return true;
                }
            }
            catch
            {
                // Desktop build without running XR subsystem
            }
            return false;
        }

        public void SetMode(ExperienceMode mode)
        {
            _mode = mode;
            ApplyMode(mode);
            OnModeChanged?.Invoke(mode);
        }

        public void ToggleMode()
        {
            SetMode(_mode == ExperienceMode.VirtualScienceLab
                ? ExperienceMode.MixedRealityPassthrough
                : ExperienceMode.VirtualScienceLab);
        }

        private void ApplyMode(ExperienceMode mode)
        {
            bool mr = mode == ExperienceMode.MixedRealityPassthrough;
            if (_lab != null)
            {
                _lab.SetVisible(!mr);
            }

            if (_mainCam != null)
            {
                if (mr)
                {
                    _mainCam.clearFlags = CameraClearFlags.SolidColor;
                    // Alpha=0 tells Meta Quest OpenXR compositor to show live camera passthrough behind virtual objects
                    _mainCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                }
                else
                {
                    _mainCam.clearFlags = _originalClearFlags;
                    _mainCam.backgroundColor = _originalBgColor;
                }
            }
        }

        public void RecenterInFrontOfUser(Transform modelAnchor, float distanceMeters = 0.85f, float verticalOffset = -0.10f)
        {
            if (modelAnchor == null || _mainCam == null) return;
            Vector3 fwd = _mainCam.transform.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 targetPos = _mainCam.transform.position + fwd * distanceMeters + Vector3.up * verticalOffset;
            modelAnchor.position = targetPos;
            modelAnchor.rotation = Quaternion.LookRotation(-fwd, Vector3.up);
        }
    }
}
