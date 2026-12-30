using System;
using System.Collections;
using System.Text;
using AnatoCards.AI;
using AnatoCards.Core;
using UnityEngine;
using UnityEngine.Networking;
using VisionCards.Learning;

namespace VisionCards.AI
{
    [Serializable]
    public class AITutorResponse
    {
        public string answer;
        public string language;
        public string source_mode;
        public string matched_doc_id;
        public AnatomyAIActionCommand command;
    }

    /// <summary>
    /// Connects Unity to the local or hosted VisionCards XR AIBackend (/ask),
    /// sends active module/component context, dispatches ONLY allowlisted commands
    /// via AnatomyAIActionValidator, and gracefully falls back offline if unreachable.
    /// </summary>
    public class AITutorClient : MonoBehaviour
    {
        [SerializeField] private string endpointUrl = "http://127.0.0.1:8088/ask";
        [SerializeField] private int timeoutSeconds = 6;

        private const string PrefEndpointKey = "VCXR_AI_ENDPOINT";
        private AnatomyLabAppController _app;
        private BilingualLearningLibrary _bilingual;
        private bool _isBusy;
        private string _sessionBearerToken = string.Empty;

        public string EndpointUrl
        {
            get => endpointUrl;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) return;
                endpointUrl = value.Trim();
                PlayerPrefs.SetString(PrefEndpointKey, endpointUrl);
                PlayerPrefs.Save();
            }
        }

        public string SessionBearerToken { get => _sessionBearerToken; set => _sessionBearerToken = (value ?? string.Empty).Trim(); }
        public bool IsBusy => _isBusy;
        public string LastAnswer { get; private set; } = "Ask a question about the active module or selected part.";
        public string LastSourceMode { get; private set; } = "idle";
        public string LastActionStatus { get; private set; } = string.Empty;

        public event Action<AITutorResponse> OnResponseReceived;

        public void Initialize(AnatomyLabAppController app, BilingualLearningLibrary bilingual)
        {
            _app = app;
            _bilingual = bilingual;
            string saved = PlayerPrefs.GetString(PrefEndpointKey, string.Empty);
            if (!string.IsNullOrWhiteSpace(saved)) endpointUrl = saved;
        }

        public void AskQuestion(string question, string language = "en")
        {
            if (_isBusy || string.IsNullOrWhiteSpace(question)) return;
            StartCoroutine(SendAskCoroutine(question.Trim(), language));
        }

        private IEnumerator SendAskCoroutine(string question, string language)
        {
            _isBusy = true;
            LastActionStatus = string.Empty;

            var ctx = _app != null
                ? _app.BuildAIContextSnapshot(question)
                : new AnatomyAIContext { studentQuestion = question };
            ctx.preferredLanguage = string.IsNullOrWhiteSpace(language) ? "en" : language;

            string bodyJson = JsonUtility.ToJson(ctx);
            using var req = new UnityWebRequest(endpointUrl, "POST");
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(bodyJson));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            if (!string.IsNullOrWhiteSpace(_sessionBearerToken))
            {
                req.SetRequestHeader("Authorization", $"Bearer {_sessionBearerToken}");
            }
            req.timeout = timeoutSeconds;

            yield return req.SendWebRequest();

            AITutorResponse res = null;
            if (req.result == UnityWebRequest.Result.Success && !string.IsNullOrWhiteSpace(req.downloadHandler.text))
            {
                try
                {
                    res = JsonUtility.FromJson<AITutorResponse>(req.downloadHandler.text);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[VCXR-AI] Failed parsing response: {ex.Message}");
                }
            }

            if (res == null || string.IsNullOrWhiteSpace(res.answer))
            {
                // Honest offline fallback using bundled bilingual LearningContent
                string modId = ctx.activeModelId;
                string offlineText = _bilingual != null
                    ? (!string.IsNullOrEmpty(ctx.selectedStructureId)
                        ? _bilingual.GetComponentInfo(modId, ctx.selectedStructureId)
                        : _bilingual.GetLocalizedIntro(modId))
                    : string.Empty;
                if (string.IsNullOrWhiteSpace(offlineText))
                    offlineText = ctx.verifiedStructureSummary;
                if (string.IsNullOrWhiteSpace(offlineText))
                    offlineText = "AI server unavailable (offline mode). Start `python AIBackend/server.py` for full RAG answers.";

                res = new AITutorResponse
                {
                    answer = offlineText,
                    language = ctx.preferredLanguage,
                    source_mode = "offline_content_fallback",
                    command = null
                };
            }

            LastAnswer = res.answer;
            LastSourceMode = res.source_mode ?? "local_retrieval";

            // Strictly validate any returned command against explicit allowlist (zero arbitrary code execution)
            if (res.command != null && !string.IsNullOrWhiteSpace(res.command.action) && _app != null)
            {
                if (AnatomyAIActionValidator.TryDispatch(res.command, _app, out string cmdErr))
                    LastActionStatus = $"Executed safe action: {res.command.action}";
                else
                    LastActionStatus = $"Rejected unsafe/invalid action: {cmdErr}";
            }

            _isBusy = false;
            OnResponseReceived?.Invoke(res);
        }
    }
}
