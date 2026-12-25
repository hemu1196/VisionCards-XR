using System;
using System.Collections.Generic;
using AnatoCards.Anatomy;
using AnatoCards.Core;
using UnityEngine;

namespace AnatoCards.Learning
{
    [Serializable]
    public class GuidedLessonStep
    {
        public string title;
        public List<string> highlightStructureIds = new List<string>();
        [TextArea(2, 5)] public string narration;
        public float explodeFactor;
        public bool enableTransparency;
        public bool enableLabels;
        public string visualizationMode;
    }

    [Serializable]
    public class GuidedLessonData
    {
        public string lessonId;
        public string modelId;
        public string title;
        public string description;
        public List<GuidedLessonStep> steps = new List<GuidedLessonStep>();
    }

    [Serializable]
    public class GuidedLessonCatalog
    {
        public string version;
        public List<GuidedLessonData> lessons = new List<GuidedLessonData>();

        public GuidedLessonData FindById(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || lessons == null) return null;
            return lessons.Find(l => l != null && string.Equals(l.lessonId, id, StringComparison.OrdinalIgnoreCase));
        }

        public List<GuidedLessonData> GetForModel(string modelId)
        {
            if (lessons == null) return new List<GuidedLessonData>();
            return lessons.FindAll(l => l != null && string.Equals(l.modelId, modelId, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Steps through predefined verified guided anatomy exploration sequences,
    /// highlighting relevant structures and coordinating optional labels/explosion/transparency.
    /// </summary>
    public class GuidedExplorationController : MonoBehaviour
    {
        private GuidedLessonCatalog _catalog;
        private GuidedLessonData _activeLesson;
        private int _stepIndex = -1;

        public GuidedLessonCatalog Catalog => _catalog;
        public GuidedLessonData ActiveLesson => _activeLesson;
        public int CurrentStepIndex => _stepIndex;
        public bool IsRunning => _activeLesson != null && _stepIndex >= 0 && _stepIndex < _activeLesson.steps.Count;
        public GuidedLessonStep CurrentStep => IsRunning ? _activeLesson.steps[_stepIndex] : null;

        public event Action<GuidedLessonData, int, GuidedLessonStep> OnStepChanged;
        public event Action OnLessonEnded;

        public void LoadCatalog(TextAsset jsonAsset)
        {
            if (jsonAsset == null || string.IsNullOrWhiteSpace(jsonAsset.text))
            {
                _catalog = new GuidedLessonCatalog();
                return;
            }

            try
            {
                _catalog = JsonUtility.FromJson<GuidedLessonCatalog>(jsonAsset.text) ?? new GuidedLessonCatalog();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[AnatoCards] Failed to parse guided lessons JSON: {ex.Message}");
                _catalog = new GuidedLessonCatalog();
            }
        }

        public bool StartLesson(string lessonId, out string error)
        {
            error = null;
            if (_catalog == null)
            {
                error = "Lesson catalog is not loaded.";
                return false;
            }

            var lesson = _catalog.FindById(lessonId);
            if (lesson == null || lesson.steps == null || lesson.steps.Count == 0)
            {
                error = $"Lesson '{lessonId}' not found or empty.";
                return false;
            }

            _activeLesson = lesson;
            _stepIndex = 0;
            OnStepChanged?.Invoke(_activeLesson, _stepIndex, _activeLesson.steps[0]);
            return true;
        }

        public void NextStep()
        {
            if (_activeLesson == null) return;
            if (_stepIndex < _activeLesson.steps.Count - 1)
            {
                _stepIndex++;
                OnStepChanged?.Invoke(_activeLesson, _stepIndex, _activeLesson.steps[_stepIndex]);
            }
            else
            {
                StopLesson();
            }
        }

        public void PreviousStep()
        {
            if (_activeLesson == null || _stepIndex <= 0) return;
            _stepIndex--;
            OnStepChanged?.Invoke(_activeLesson, _stepIndex, _activeLesson.steps[_stepIndex]);
        }

        public void StopLesson()
        {
            _activeLesson = null;
            _stepIndex = -1;
            OnLessonEnded?.Invoke();
        }
    }
}
