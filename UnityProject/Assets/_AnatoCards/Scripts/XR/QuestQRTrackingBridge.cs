using System;
using UnityEngine;
using VisionCards.Cards;

#if VCXR_META_MRUK
using Meta.XR.MRUtilityKit;
#endif

namespace VisionCards.XR
{
    /// <summary>
    /// Hardware-facing QR tracking bridge for Meta Quest 3 (Horizon OS v78+ with MRUK v78+).
    /// When compiled WITH VCXR_META_MRUK and running on a Quest 3 with Spatial Data permission,
    /// forwards decoded VCXR|v1|&lt;CARD_ID&gt;|&lt;MODULE_ID&gt; payloads and 6DoF card poses
    /// into CardRecognitionManager as CardRecognitionSource.Quest3OpticalMRUK.
    ///
    /// When MRUK is NOT imported or headset is absent, cleanly reports availability status
    /// WITHOUT faking physical tracking.
    /// </summary>
    public class QuestQRTrackingBridge : MonoBehaviour
    {
        [SerializeField] private bool autoAnchorModelToCardPose = true;
        [SerializeField] private float cardHeightOffsetMeters = 0.14f;
        [SerializeField] private float poseSmoothSpeed = 8f;

        private CardRecognitionManager _cardManager;
        private Transform _modelAnchor;
        private bool _hasLiveOpticalPose;
        private Vector3 _targetCardPos;
        private Quaternion _targetCardRot = Quaternion.identity;

#if VCXR_META_MRUK
        public bool IsOpticalBackendCompiled => true;
        public string BackendStatus => "Meta MRUK QR Code Tracking compiled (requires Horizon OS v78+ & Spatial Data permission).";
#else
        public bool IsOpticalBackendCompiled => false;
        public string BackendStatus => "MRUK package not yet imported — using stable virtual pedestal & manual/simulated card fallback.";
#endif

        public bool HasLiveOpticalPose => _hasLiveOpticalPose;
        public event Action<string, Vector3, Quaternion> OnPhysicalCardPoseUpdated;

        public void Initialize(CardRecognitionManager cardManager, Transform modelAnchor)
        {
            _cardManager = cardManager;
            _modelAnchor = modelAnchor;
        }

#if VCXR_META_MRUK
        private void Update()
        {
            if (_cardManager == null || MRUK.Instance == null) return;

            bool sawAny = false;
            foreach (var trackable in MRUK.Instance.Trackables)
            {
                if (trackable == null) continue;
                if (trackable.TrackableType != OVRAnchor.TrackableType.QRCode) continue;

                string payload = trackable.MarkerPayloadString;
                if (string.IsNullOrWhiteSpace(payload)) continue;

                if (_cardManager.ProcessPayload(payload, CardRecognitionSource.Quest3OpticalMRUK, out _))
                {
                    sawAny = true;
                    _hasLiveOpticalPose = true;
                    _targetCardPos = trackable.transform.position + Vector3.up * cardHeightOffsetMeters;
                    _targetCardRot = trackable.transform.rotation;
                    OnPhysicalCardPoseUpdated?.Invoke(payload, _targetCardPos, _targetCardRot);
                    break; // Single active card mode first
                }
            }

            if (!sawAny && _hasLiveOpticalPose)
            {
                _hasLiveOpticalPose = false;
                _cardManager.ReportOpticalTrackingLost();
            }

            if (_hasLiveOpticalPose && autoAnchorModelToCardPose && _modelAnchor != null)
            {
                float t = Mathf.Clamp01(Time.deltaTime * poseSmoothSpeed);
                _modelAnchor.position = Vector3.Lerp(_modelAnchor.position, _targetCardPos, t);
                _modelAnchor.rotation = Quaternion.Slerp(_modelAnchor.rotation, _targetCardRot, t);
            }
        }
#endif
    }
}
