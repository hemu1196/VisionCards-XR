using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VisionCards.Learning
{
    [Serializable]
    public class BilingualText
    {
        public string en;
        public string te;

        public string Get(string lang) =>
            string.Equals(lang, "te", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(te) ? te : (en ?? string.Empty);
    }

    [Serializable]
    public class LCComponent
    {
        public string component_id;
        public string name;
        public string name_te;
        public BilingualText description;
        public BilingualText function;
    }

    [Serializable]
    public class LCModule
    {
        public string module_id;
        public string card_id;
        public string title;
        public string title_te;
        public string category;
        public BilingualText introduction;
        public List<BilingualText> learning_objectives = new List<BilingualText>();
        public List<LCComponent> components = new List<LCComponent>();
        public List<BilingualText> important_facts = new List<BilingualText>();
    }

    [Serializable]
    public class LCQuestion
    {
        public string id;
        public string question_id;
        public string module_id;
        public string difficulty;
        public string type;
        public BilingualText prompt;
        public string question_en;
        public string question_te;
        public List<string> options_en = new List<string>();
        public List<string> options_te = new List<string>();
        public List<BilingualText> options = new List<BilingualText>();
        public int correct_index;
        public string answer;
        public BilingualText explanation;
        public string explanation_en;
        public string explanation_te;
    }

    [Serializable]
    public class LCQuestionBank
    {
        public string module_id;
        public List<LCQuestion> questions = new List<LCQuestion>();
    }

    /// <summary>
    /// Runtime loader for MacBook's bundled bilingual EN/TE LearningContent
    /// (5 modules + 100 verified assessment questions). Persists lightweight local
    /// adaptive progress scores in PlayerPrefs without requiring user accounts.
    /// </summary>
    public class BilingualLearningLibrary
    {
        private static readonly string[] Modules = { "earth", "skull", "solar-system", "heart", "volcano" };
        private readonly Dictionary<string, LCModule> _modules = new Dictionary<string, LCModule>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<LCQuestion>> _questions = new Dictionary<string, List<LCQuestion>>(StringComparer.OrdinalIgnoreCase);

        public string ActiveLanguage { get; set; } = "en";
        public int TotalLoadedModules => _modules.Count;
        public int TotalLoadedQuestions => _questions.Values.Sum(l => l.Count);

        public void LoadAllFromResources()
        {
            _modules.Clear();
            _questions.Clear();

            foreach (var mod in Modules)
            {
                var mAsset = Resources.Load<TextAsset>($"LearningContent/{mod}_module");
                if (mAsset != null && !string.IsNullOrWhiteSpace(mAsset.text))
                {
                    var m = JsonUtility.FromJson<LCModule>(mAsset.text);
                    if (m != null) _modules[mod] = m;
                }

                var qAsset = Resources.Load<TextAsset>($"LearningContent/{mod}_questions");
                if (qAsset != null && !string.IsNullOrWhiteSpace(qAsset.text))
                {
                    var q = JsonUtility.FromJson<LCQuestionBank>(qAsset.text);
                    if (q?.questions != null) _questions[mod] = q.questions;
                }
            }
        }

        public static string NormalizeModuleKey(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return string.Empty;
            string v = id.Trim().ToLowerInvariant();
            if (v == "human_skull") return "skull";
            if (v == "human_heart") return "heart";
            return v;
        }

        public LCModule GetModule(string modelId)
        {
            _modules.TryGetValue(NormalizeModuleKey(modelId), out var m);
            return m;
        }

        public List<LCQuestion> GetQuestions(string modelId)
        {
            return _questions.TryGetValue(NormalizeModuleKey(modelId), out var list) ? list : new List<LCQuestion>();
        }

        public string GetLocalizedTitle(string modelId, string fallback)
        {
            var m = GetModule(modelId);
            if (m == null) return fallback;
            return ActiveLanguage == "te" && !string.IsNullOrWhiteSpace(m.title_te) ? m.title_te : (m.title ?? fallback);
        }

        public string GetLocalizedIntro(string modelId)
        {
            var m = GetModule(modelId);
            return m?.introduction != null ? m.introduction.Get(ActiveLanguage) : string.Empty;
        }

        public string GetComponentInfo(string modelId, string componentId)
        {
            var m = GetModule(modelId);
            if (m == null || string.IsNullOrWhiteSpace(componentId)) return string.Empty;
            var c = m.components?.FirstOrDefault(x => string.Equals(x.component_id, componentId, StringComparison.OrdinalIgnoreCase));
            if (c == null) return string.Empty;
            string name = ActiveLanguage == "te" && !string.IsNullOrWhiteSpace(c.name_te) ? c.name_te : c.name;
            return $"{name}\n{c.description?.Get(ActiveLanguage)}\n\n{(ActiveLanguage == "te" ? "పని" : "Function")}: {c.function?.Get(ActiveLanguage)}";
        }

        public void RecordAttempt(string modelId, int correct, int total)
        {
            string key = NormalizeModuleKey(modelId);
            if (string.IsNullOrEmpty(key) || total <= 0) return;
            int prevCorrect = PlayerPrefs.GetInt($"VCXR_PROG_C_{key}", 0);
            int prevTotal = PlayerPrefs.GetInt($"VCXR_PROG_T_{key}", 0);
            PlayerPrefs.SetInt($"VCXR_PROG_C_{key}", prevCorrect + correct);
            PlayerPrefs.SetInt($"VCXR_PROG_T_{key}", prevTotal + total);
            PlayerPrefs.Save();
        }

        public (int correct, int total, float accuracy) GetProgress(string modelId)
        {
            string key = NormalizeModuleKey(modelId);
            int c = PlayerPrefs.GetInt($"VCXR_PROG_C_{key}", 0);
            int t = PlayerPrefs.GetInt($"VCXR_PROG_T_{key}", 0);
            return (c, t, t > 0 ? (float)c / t : 0f);
        }

        public List<string> GetRevisionSuggestions()
        {
            var list = new List<string>();
            foreach (var mod in Modules)
            {
                var p = GetProgress(mod);
                if (p.total == 0) list.Add($"{GetLocalizedTitle(mod, mod)} — not attempted yet");
                else if (p.accuracy < 0.7f) list.Add($"{GetLocalizedTitle(mod, mod)} — revise ({p.correct}/{p.total}, {p.accuracy * 100f:F0}%)");
            }
            if (list.Count == 0) list.Add("Great mastery across all 5 modules!");
            return list;
        }
    }
}
