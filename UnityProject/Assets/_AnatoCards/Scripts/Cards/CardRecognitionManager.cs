using System;
using AnatoCards.Core;
using UnityEngine;

namespace VisionCards.Cards
{
    public enum CardTrackingState
    {
        Idle,
        Tracking,
        HoldingLastPose,
        Lost,
        InvalidPayload
    }

    public enum CardRecognitionSource
    {
        SimulatedDesktop,
        Quest3OpticalMRUK
    }

    /// <summary>
    /// Reusable physical-card recognition state machine aligned with SharedContracts:
    /// Payload format: VCXR|v1|<CARD_ID>|<MODULE_ID>
    /// Supports duplicate suppression, tracking-loss pose hold, reacquisition,
    /// invalid payload handling, and clear honesty between simulated vs live Quest tracking.
    /// </summary>
    public class CardRecognitionManager : MonoBehaviour
    {
        public const string PayloadPrefix = "VCXR|v1|";

        [SerializeField] private float duplicateCooldownSec = 1.5f;
        [SerializeField] private float trackingHoldGraceSec = 2.5f;

        private AnatomyLabAppController _app;
        private string _activeCardId;
        private float _lastAcceptedTime = -100f;
        private float _lastSeenTime = -100f;
        private CardTrackingState _state = CardTrackingState.Idle;
        private CardRecognitionSource _lastSource = CardRecognitionSource.SimulatedDesktop;
        private string _lastStatus = "Ready — present a VisionCards XR card (VC-001..VC-005).";

        public CardTrackingState TrackingState => _state;
        public CardRecognitionSource LastSource => _lastSource;
        public string ActiveCardId => _activeCardId;
        public string LastStatus => _lastStatus;

        public event Action<CardTrackingState, string> OnTrackingStateChanged;

        public void Initialize(AnatomyLabAppController app) => _app = app;

        public static bool TryParsePayload(string payload, out string cardId, out string moduleId, out string error)
        {
            cardId = null;
            moduleId = null;
            error = null;

            if (string.IsNullOrWhiteSpace(payload))
            {
                error = "Empty card payload.";
                return false;
            }

            string trimmed = payload.Trim();
            if (!trimmed.StartsWith(PayloadPrefix, StringComparison.OrdinalIgnoreCase))
            {
                error = $"Invalid prefix (expected '{PayloadPrefix}<CARD_ID>|<MODULE_ID>').";
                return false;
            }

            string[] parts = trimmed.Split('|');
            if (parts.Length != 4 || string.IsNullOrWhiteSpace(parts[2]) || string.IsNullOrWhiteSpace(parts[3]))
            {
                error = "Malformed VCXR payload (expected 4 pipe-separated fields).";
                return false;
            }

            cardId = parts[2].Trim().ToUpperInvariant();
            moduleId = parts[3].Trim().ToLowerInvariant();
            return true;
        }

        public bool ProcessPayload(string payload, CardRecognitionSource source, out string statusMessage)
        {
            _lastSource = source;
            if (!TryParsePayload(payload, out string cardId, out string moduleId, out string parseErr))
            {
                _state = CardTrackingState.InvalidPayload;
                statusMessage = $"Invalid card: {parseErr}";
                _lastStatus = statusMessage;
                OnTrackingStateChanged?.Invoke(_state, statusMessage);
                return false;
            }

            if (_app == null || _app.CardCatalog == null)
            {
                statusMessage = "Card catalog not initialized.";
                _lastStatus = statusMessage;
                return false;
            }

            var rec = _app.CardCatalog.ResolveCardId(cardId);
            if (rec == null)
            {
                _state = CardTrackingState.InvalidPayload;
                statusMessage = $"Unknown card ID '{cardId}'. Expected VC-001..VC-005.";
                _lastStatus = statusMessage;
                OnTrackingStateChanged?.Invoke(_state, statusMessage);
                return false;
            }

            // Duplicate suppression prevents rapid re-spawning while holding the same card steady
            bool isDuplicate = string.Equals(_activeCardId, cardId, StringComparison.OrdinalIgnoreCase)
                               && (Time.realtimeSinceStartup - _lastAcceptedTime) < duplicateCooldownSec;
            _lastSeenTime = Time.realtimeSinceStartup;

            if (isDuplicate)
            {
                _state = CardTrackingState.Tracking;
                statusMessage = $"Holding {rec.displayName} ({cardId}) [{SourceTag(source)}].";
                _lastStatus = statusMessage;
                return true;
            }

            bool loaded = _app.SwitchModel(rec.modelId);
            if (!loaded)
            {
                _state = CardTrackingState.InvalidPayload;
                statusMessage = $"Card {cardId} recognized, but module '{rec.modelId}' failed to load.";
                _lastStatus = statusMessage;
                OnTrackingStateChanged?.Invoke(_state, statusMessage);
                return false;
            }

            _activeCardId = cardId;
            _lastAcceptedTime = Time.realtimeSinceStartup;
            _state = CardTrackingState.Tracking;
            statusMessage = $"Detected {rec.displayName} ({cardId} / {moduleId}) [{SourceTag(source)}].";
            _lastStatus = statusMessage;
            OnTrackingStateChanged?.Invoke(_state, statusMessage);
            return true;
        }

        public bool SimulateScanCardId(string cardId, out string statusMessage)
        {
            var rec = _app?.CardCatalog?.ResolveCardId(cardId);
            string payload = rec != null ? rec.qrPayload : $"VCXR|v1|{cardId}|unknown";
            return ProcessPayload(payload, CardRecognitionSource.SimulatedDesktop, out statusMessage);
        }

        public void ReportOpticalTrackingLost()
        {
            if (string.IsNullOrEmpty(_activeCardId)) return;
            _state = CardTrackingState.HoldingLastPose;
            _lastStatus = $"Card {_activeCardId} occluded — holding last stable placement.";
            OnTrackingStateChanged?.Invoke(_state, _lastStatus);
        }

        private void Update()
        {
            if (_state == CardTrackingState.HoldingLastPose &&
                (Time.realtimeSinceStartup - _lastSeenTime) > trackingHoldGraceSec)
            {
                _state = CardTrackingState.Lost;
                _lastStatus = $"Tracking lost for {_activeCardId}. Present card again or pick manually.";
                OnTrackingStateChanged?.Invoke(_state, _lastStatus);
            }
        }

        private static string SourceTag(CardRecognitionSource s) =>
            s == CardRecognitionSource.Quest3OpticalMRUK ? "Quest 3 MRUK" : "Simulated Scan";
    }
}
