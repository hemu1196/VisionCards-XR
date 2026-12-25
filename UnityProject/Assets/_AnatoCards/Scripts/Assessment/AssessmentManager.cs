using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnatoCards.Assessment
{
    [Serializable]
    public class QuizQuestionData
    {
        public string id;
        public string modelId;
        public string type; // "MultipleChoice", "IdentifyHighlighted", "Click3D"
        public string targetStructureId;
        public string prompt;
        public List<string> options = new List<string>();
        public int correctOptionIndex;
        public string explanation;
    }

    [Serializable]
    public class QuizDatabase
    {
        public string version;
        public string disclaimer;
        public List<QuizQuestionData> questions = new List<QuizQuestionData>();

        public List<QuizQuestionData> GetForModel(string modelId)
        {
            if (questions == null) return new List<QuizQuestionData>();
            if (string.IsNullOrWhiteSpace(modelId)) return new List<QuizQuestionData>(questions);
            return questions.FindAll(q => q != null && string.Equals(q.modelId, modelId, StringComparison.OrdinalIgnoreCase));
        }
    }

    public sealed class QuizAttemptRecord
    {
        public QuizQuestionData Question;
        public string GivenAnswer;
        public bool IsCorrect;
    }

    /// <summary>
    /// Offline rule-based educational assessment engine (NOT AI-generated).
    /// Supports MultipleChoice, IdentifyHighlighted, and Click3D questions, scoring,
    /// instant feedback, and review of incorrect answers.
    /// </summary>
    public class AssessmentManager : MonoBehaviour
    {
        private QuizDatabase _database;
        private List<QuizQuestionData> _sessionQuestions = new List<QuizQuestionData>();
        private List<QuizAttemptRecord> _attempts = new List<QuizAttemptRecord>();
        private int _currentIndex = -1;
        private bool _currentAnswered;

        public QuizDatabase Database => _database;
        public bool IsActive => _currentIndex >= 0 && _currentIndex < _sessionQuestions.Count;
        public bool IsComplete => _sessionQuestions.Count > 0 && _attempts.Count >= _sessionQuestions.Count && !IsActive;
        public QuizQuestionData CurrentQuestion => IsActive ? _sessionQuestions[_currentIndex] : null;
        public int CurrentIndex => _currentIndex;
        public int TotalQuestions => _sessionQuestions.Count;
        public int CorrectCount
        {
            get
            {
                int c = 0;
                for (int i = 0; i < _attempts.Count; i++) if (_attempts[i].IsCorrect) c++;
                return c;
            }
        }
        public IReadOnlyList<QuizAttemptRecord> Attempts => _attempts;

        public event Action<QuizQuestionData, int, int> OnQuestionChanged;
        public event Action<QuizAttemptRecord> OnAnswerEvaluated;
        public event Action<int, int, List<QuizAttemptRecord>> OnQuizCompleted;

        public void LoadDatabase(TextAsset jsonAsset)
        {
            if (jsonAsset == null || string.IsNullOrWhiteSpace(jsonAsset.text))
            {
                _database = new QuizDatabase();
                return;
            }

            try
            {
                _database = JsonUtility.FromJson<QuizDatabase>(jsonAsset.text) ?? new QuizDatabase();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[AnatoCards] Failed to parse quiz JSON: {ex.Message}");
                _database = new QuizDatabase();
            }
        }

        public bool StartQuizForModel(string modelId, out string error)
        {
            error = null;
            if (_database == null)
            {
                error = "Quiz database not loaded.";
                return false;
            }

            _sessionQuestions = _database.GetForModel(modelId);
            if (_sessionQuestions.Count == 0)
            {
                error = $"No assessment questions registered for model '{modelId}'.";
                return false;
            }

            _sessionQuestions ??= new List<QuizQuestionData>();
            _attempts ??= new List<QuizAttemptRecord>();
            _attempts.Clear();
            _currentIndex = 0;
            _currentAnswered = false;
            OnQuestionChanged?.Invoke(_sessionQuestions[0], 0, _sessionQuestions.Count);
            return true;
        }

        public QuizAttemptRecord SubmitMultipleChoice(int optionIndex)
        {
            if (!IsActive || _currentAnswered) return null;
            var q = CurrentQuestion;
            bool correct = optionIndex == q.correctOptionIndex;
            string given = (optionIndex >= 0 && optionIndex < q.options.Count) ? q.options[optionIndex] : "(invalid)";
            return RecordAttempt(q, given, correct);
        }

        public QuizAttemptRecord SubmitStructureClick(string clickedStructureId, string displayName)
        {
            if (!IsActive || _currentAnswered) return null;
            var q = CurrentQuestion;
            if (!string.Equals(q.type, "Click3D", StringComparison.OrdinalIgnoreCase)) return null;

            bool correct = !string.IsNullOrWhiteSpace(clickedStructureId) &&
                           string.Equals(clickedStructureId.Trim(), q.targetStructureId, StringComparison.OrdinalIgnoreCase);
            return RecordAttempt(q, string.IsNullOrWhiteSpace(displayName) ? "Unknown" : displayName, correct);
        }

        public void NextQuestion()
        {
            if (_sessionQuestions.Count == 0) return;
            if (_currentIndex < _sessionQuestions.Count - 1)
            {
                _currentIndex++;
                _currentAnswered = false;
                OnQuestionChanged?.Invoke(_sessionQuestions[_currentIndex], _currentIndex, _sessionQuestions.Count);
            }
            else
            {
                _currentIndex = -1;
                var incorrect = _attempts.FindAll(a => !a.IsCorrect);
                OnQuizCompleted?.Invoke(CorrectCount, _sessionQuestions.Count, incorrect);
            }
        }

        public void StopQuiz()
        {
            _currentIndex = -1;
            _currentAnswered = false;
        }

        private QuizAttemptRecord RecordAttempt(QuizQuestionData q, string given, bool correct)
        {
            _currentAnswered = true;
            var rec = new QuizAttemptRecord
            {
                Question = q,
                GivenAnswer = given,
                IsCorrect = correct
            };
            _attempts.Add(rec);
            OnAnswerEvaluated?.Invoke(rec);
            return rec;
        }
    }
}
