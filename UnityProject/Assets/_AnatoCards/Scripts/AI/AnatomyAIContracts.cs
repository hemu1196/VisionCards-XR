using System;
using AnatoCards.Core;
using UnityEngine;

namespace AnatoCards.AI
{
    /// <summary>
    /// Explicit allowlist of safe structured actions that a future AI tutor or voice assistant
    /// may request. Arbitrary code execution is strictly disallowed.
    /// </summary>
    public enum AnatomyAIActionType
    {
        HighlightStructure,
        IsolateStructure,
        HideStructure,
        RestoreModel,
        SetLabelsVisible,
        SetVisualizationMode,
        SetCrossSection,
        StartGuidedLesson
    }

    /// <summary>
    /// Contextual snapshot describing what the student is currently viewing in AnatoCards AI-XR.
    /// Ready to be serialized and sent to a configurable RAG tutor in Phase 5.
    /// </summary>
    [Serializable]
    public class AnatomyAIContext
    {
        public string activeModelId;
        public string selectedStructureId;
        public string selectedMeshName;
        public string activeLearningMode;
        public string activeVisualizationMode;
        public string activeLessonId;
        public int activeLessonStepIndex;
        public string studentQuestion;
        public string verifiedStructureSummary;
        public string verifiedReference;
        public string preferredLanguage = "en";
    }

    /// <summary>
    /// Validated structured command envelope returned by a future AI backend.
    /// </summary>
    [Serializable]
    public class AnatomyAIActionCommand
    {
        public string action;
        public string structureId;
        public string lessonId;
        public string visualizationMode;
        public string crossSectionAxis;
        public float normalizedPosition;
        public bool boolValue;
    }

    /// <summary>
    /// Safe dispatcher validating AI action commands against the explicit allowlist
    /// before forwarding to IAnatomyCommandSink.
    /// </summary>
    public static class AnatomyAIActionValidator
    {
        public static bool TryDispatch(AnatomyAIActionCommand cmd, IAnatomyCommandSink sink, out string error)
        {
            error = null;
            if (cmd == null || sink == null)
            {
                error = "Command or sink is null.";
                return false;
            }

            if (!Enum.TryParse(cmd.action, ignoreCase: true, out AnatomyAIActionType parsedAction))
            {
                error = $"Action '{cmd.action}' is not permitted by the AI action allowlist.";
                return false;
            }

            switch (parsedAction)
            {
                case AnatomyAIActionType.HighlightStructure:
                    return sink.HighlightStructureById(cmd.structureId, out error);

                case AnatomyAIActionType.IsolateStructure:
                    return sink.IsolateStructureById(cmd.structureId, out error);

                case AnatomyAIActionType.HideStructure:
                    return sink.HideStructureById(cmd.structureId, out error);

                case AnatomyAIActionType.RestoreModel:
                    sink.RestoreModel();
                    return true;

                case AnatomyAIActionType.SetLabelsVisible:
                    sink.SetLabelsVisible(cmd.boolValue);
                    return true;

                case AnatomyAIActionType.SetVisualizationMode:
                    if (!Enum.TryParse(cmd.visualizationMode, ignoreCase: true, out VisualizationMode mode))
                    {
                        error = $"Unknown visualization mode '{cmd.visualizationMode}'.";
                        return false;
                    }
                    return sink.SetVisualizationMode(mode, out error);

                case AnatomyAIActionType.SetCrossSection:
                    if (!Enum.TryParse(cmd.crossSectionAxis, ignoreCase: true, out CrossSectionAxis axis))
                    {
                        error = $"Unknown cross-section axis '{cmd.crossSectionAxis}'.";
                        return false;
                    }
                    sink.SetCrossSection(axis, Mathf.Clamp01(cmd.normalizedPosition));
                    return true;

                case AnatomyAIActionType.StartGuidedLesson:
                    return sink.StartGuidedLesson(cmd.lessonId, out error);

                default:
                    error = $"Unhandled action '{parsedAction}'.";
                    return false;
            }
        }
    }
}
