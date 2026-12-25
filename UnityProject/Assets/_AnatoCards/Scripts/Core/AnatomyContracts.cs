using System;
using System.Collections.Generic;
using AnatoCards.Anatomy;
using UnityEngine;

namespace AnatoCards.Core
{
    public enum LearningMode
    {
        Explore,
        GuidedLesson,
        Compare,
        Assessment
    }

    public enum VisualizationMode
    {
        Natural,
        ColorCoded
    }

    public enum CrossSectionAxis
    {
        Off,
        Horizontal,
        Vertical
    }

    /// <summary>
    /// Decoupled command sink allowing desktop input, future XR controllers, hand tracking,
    /// voice commands, or validated AI JSON actions to manipulate the active anatomy model identically.
    /// </summary>
    public interface IAnatomyCommandSink
    {
        bool HighlightStructureById(string structureId, out string error);
        bool IsolateStructureById(string structureId, out string error);
        bool HideStructureById(string structureId, out string error);
        void RestoreModel();
        void SetLabelsVisible(bool visible);
        bool SetVisualizationMode(VisualizationMode mode, out string error);
        void SetCrossSection(CrossSectionAxis axis, float normalizedPosition);
        void SetTransparency(bool enabled, float opacity);
        void SetExplosionFactor(float factor);
        void ResetAll();
        bool StartGuidedLesson(string lessonId, out string error);
    }

    /// <summary>
    /// Metadata entry registering one swappable anatomy module (Skull, Heart, Brain, etc.).
    /// </summary>
    [Serializable]
    public class AnatomyModelCatalogEntry
    {
        public string modelId;
        public string displayName;
        public string category;
        [TextArea(2, 4)] public string introduction;
        public string resourcePrefabPath;
        public string dataResourcePath;
        public string previewResourcePath;
        public string cardId;
        public string defaultLessonId;
        public int expectedMeshCount;
        public string license;
        public List<string> structureHighlights = new List<string>();
    }

    [Serializable]
    public class AnatomyModelCatalog
    {
        public string version;
        public List<AnatomyModelCatalogEntry> models = new List<AnatomyModelCatalogEntry>();

        public AnatomyModelCatalogEntry FindById(string modelId)
        {
            if (string.IsNullOrWhiteSpace(modelId) || models == null)
            {
                return null;
            }

            foreach (var m in models)
            {
                if (m != null && string.Equals(m.modelId, modelId, StringComparison.OrdinalIgnoreCase))
                {
                    return m;
                }
            }

            return null;
        }
    }

    /// <summary>
    /// Reusable physical anatomy card mapping record (Phase 4 Quest MRUK readiness).
    /// </summary>
    [Serializable]
    public class AnatomyCardRecord
    {
        public string cardId;
        public string modelId;
        public string displayName;
        public string learningObjective;
        public string associatedLessonId;
        public string modelPrefabPath;
        public string qrPayload;
        public string trackingStatus;
    }

    [Serializable]
    public class AnatomyCardRegistry
    {
        public string version;
        public string disclaimer;
        public List<AnatomyCardRecord> cards = new List<AnatomyCardRecord>();

        public AnatomyCardRecord FindByCardId(string cardId)
        {
            if (string.IsNullOrWhiteSpace(cardId) || cards == null) return null;
            foreach (var c in cards)
            {
                if (c != null && string.Equals(c.cardId, cardId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }
            }
            return null;
        }

        public AnatomyCardRecord FindByModelId(string modelId)
        {
            if (string.IsNullOrWhiteSpace(modelId) || cards == null) return null;
            foreach (var c in cards)
            {
                if (c != null && string.Equals(c.modelId, modelId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }
            }
            return null;
        }
    }
}
