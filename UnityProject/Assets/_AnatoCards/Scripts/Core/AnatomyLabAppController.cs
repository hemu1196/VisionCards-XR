using System;
using System.Collections.Generic;
using AnatoCards.AI;
using AnatoCards.Anatomy;
using AnatoCards.Assessment;
using AnatoCards.Cards;
using AnatoCards.Core;
using AnatoCards.Interaction;
using AnatoCards.Learning;
using AnatoCards.Library;
using AnatoCards.UI;
using UnityEngine;

namespace AnatoCards.Core
{
    /// <summary>
    /// Phase 2 central coordinator implementing IAnatomyCommandSink.
    /// Connects model library switching (Skull/Heart/Brain), visualization modes, cross-section,
    /// transparency, measurement, guided lessons, structure comparison, offline quiz, and AI context snapshots.
    /// </summary>
    public class AnatomyLabAppController : MonoBehaviour, IAnatomyCommandSink
    {
        [Header("Catalog & Data Assets")]
        [SerializeField] private TextAsset modelCatalogAsset;
        [SerializeField] private TextAsset cardRegistryAsset;
        [SerializeField] private TextAsset guidedLessonsAsset;
        [SerializeField] private TextAsset quizDatabaseAsset;

        [Header("Materials & Camera")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Material sharedOpaqueMaterial;
        [SerializeField] private Material sharedTransparentMaterial;
        [SerializeField] private Transform modelAnchor;
        [SerializeField] private RectTransform labelLayer;

        [Header("Subsystem Controllers")]
        [SerializeField] private AnatomyModelLibrary modelLibrary;
        [SerializeField] private AnatomyModelController modelController;
        [SerializeField] private OrbitCameraController orbitCamera;
        [SerializeField] private BoneSelectionController selectionController;
        [SerializeField] private ExplodedViewController explodedView;
        [SerializeField] private VisualizationController visualizationController;
        [SerializeField] private MeasurementToolController measurementTool;
        [SerializeField] private GuidedExplorationController guidedExploration;
        [SerializeField] private AssessmentManager assessmentManager;
        [SerializeField] private AnatomyCardCatalog cardCatalog;
        [SerializeField] private AnatomyLabelController labelController;
        [SerializeField] private ModelResetController resetController;

        private AnatomyStructureEntry _compareA;
        private AnatomyStructureEntry _compareB;
        private LearningMode _learningMode = LearningMode.Explore;

        public AnatomyModelLibrary Library => modelLibrary;
        public AnatomyModelController ModelController => modelController;
        public VisualizationController Visualization => visualizationController;
        public MeasurementToolController Measurement => measurementTool;
        public GuidedExplorationController Guided => guidedExploration;
        public AssessmentManager Assessment => assessmentManager;
        public AnatomyCardCatalog CardCatalog => cardCatalog;
        public AnatomyLabelController Labels => labelController;
        public OrbitCameraController Orbit => orbitCamera;
        public ExplodedViewController Exploded => explodedView;
        public BoneSelectionController Selection => selectionController;
        public LearningMode CurrentLearningMode => _learningMode;
        public AnatomyStructureEntry CompareA => _compareA;
        public AnatomyStructureEntry CompareB => _compareB;

        public event Action<AnatomyModelCatalogEntry> OnActiveModelSwitched;
        public event Action<string, bool> OnStatusMessage;
        public event Action<AnatomyStructureEntry, AnatomyStructureEntry> OnComparisonChanged;
        public event Action<LearningMode> OnLearningModeChanged;

        public void ConfigureReferences(
            TextAsset catalog, TextAsset cards, TextAsset lessons, TextAsset quiz,
            Camera cam, Material opaqueMat, Material transparentMat, Transform anchor, RectTransform lblLayer,
            AnatomyModelLibrary lib, AnatomyModelController model, OrbitCameraController orbit,
            BoneSelectionController sel, ExplodedViewController exp, VisualizationController viz,
            MeasurementToolController meas, GuidedExplorationController guided, AssessmentManager assess,
            AnatomyCardCatalog cardCat, AnatomyLabelController labels, ModelResetController reset)
        {
            modelCatalogAsset = catalog;
            cardRegistryAsset = cards;
            guidedLessonsAsset = lessons;
            quizDatabaseAsset = quiz;
            mainCamera = cam;
            sharedOpaqueMaterial = opaqueMat;
            sharedTransparentMaterial = transparentMat;
            modelAnchor = anchor;
            labelLayer = lblLayer;
            modelLibrary = lib;
            modelController = model;
            orbitCamera = orbit;
            selectionController = sel;
            explodedView = exp;
            visualizationController = viz;
            measurementTool = meas;
            guidedExploration = guided;
            assessmentManager = assess;
            cardCatalog = cardCat;
            labelController = labels;
            resetController = reset;
        }

        public void InitializeAll(string initialModelId = "human_skull")
        {
            modelLibrary.LoadCatalog(modelCatalogAsset, out _);
            cardCatalog.Load(cardRegistryAsset, out _);
            guidedExploration.LoadCatalog(guidedLessonsAsset);
            assessmentManager.LoadDatabase(quizDatabaseAsset);

            guidedExploration.OnStepChanged -= HandleLessonStepChanged;
            guidedExploration.OnStepChanged += HandleLessonStepChanged;
            guidedExploration.OnLessonEnded -= HandleLessonEnded;
            guidedExploration.OnLessonEnded += HandleLessonEnded;

            selectionController.OnSurfaceClicked -= HandleSurfaceClicked;
            selectionController.OnSurfaceClicked += HandleSurfaceClicked;

            SwitchModel(initialModelId);
        }

        public bool SwitchModel(string modelId)
        {
            guidedExploration.StopLesson();
            assessmentManager.StopQuiz();
            measurementTool.SetActive(false);
            ClearComparison();

            if (!modelLibrary.SwitchToModel(modelId, out GameObject instance, out AnatomyDatabase db, out string err))
            {
                Debug.LogError($"[AnatoCards] {err}");
                OnStatusMessage?.Invoke($"Error: {err}", true);
                return false;
            }

            // Ensure accurate MeshColliders are present (pre-baked on FBX import)
            modelController.Initialize(instance.transform, db, ensureMeshColliders: true);
            explodedView.Configure(modelController, 0.085f);
            visualizationController.Configure(sharedOpaqueMaterial, sharedTransparentMaterial, modelController);
            selectionController.Configure(mainCamera, modelController, orbitCamera, null, visualizationController, measurementTool);
            labelController.Configure(mainCamera, labelLayer, modelController);

            // Re-frame orbit camera cleanly to model bounds center (tailored per module)
            var renderers = instance.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length > 0)
            {
                Bounds b = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
                float maxDim = Mathf.Max(b.size.x, b.size.y, b.size.z);
                float dist = Mathf.Clamp(maxDim * 2.55f, 0.42f, 0.85f);
                float yaw = 24f;
                float pitch = 8f;
                Vector3 offset = new Vector3(0f, b.center.y - modelAnchor.position.y, 0f);
                if (modelId == "solar-system")
                {
                    yaw = 16f;
                    pitch = 32f;
                    dist = Mathf.Clamp(maxDim * 1.38f, 0.56f, 0.90f);
                    offset = new Vector3(0f, b.center.y - modelAnchor.position.y + 0.01f, 0f);
                }
                else if (modelId == "volcano")
                {
                    yaw = 14f;
                    pitch = 10f;
                    dist = Mathf.Clamp(maxDim * 1.85f, 0.46f, 0.78f);
                }
                else if (modelId == "earth")
                {
                    yaw = 20f;
                    pitch = 8f;
                }
                orbitCamera.Configure(modelAnchor, yaw, pitch, dist, offset);
            }

            _learningMode = LearningMode.Explore;
            OnLearningModeChanged?.Invoke(_learningMode);
            OnActiveModelSwitched?.Invoke(modelLibrary.ActiveEntry);
            OnStatusMessage?.Invoke($"Loaded {modelLibrary.ActiveEntry.displayName} — {modelController.Parts.Count} meshes ({modelController.UnmappedBoneCount} unmapped).", modelController.UnmappedBoneCount > 0);
            return true;
        }

        public void SetLearningMode(LearningMode mode)
        {
            _learningMode = mode;
            if (mode != LearningMode.GuidedLesson) guidedExploration.StopLesson();
            if (mode != LearningMode.Assessment) assessmentManager.StopQuiz();
            OnLearningModeChanged?.Invoke(_learningMode);
        }

        public void AssignCompareSlotA(AnatomyStructureEntry entry)
        {
            _compareA = entry;
            OnComparisonChanged?.Invoke(_compareA, _compareB);
        }

        public void AssignCompareSlotB(AnatomyStructureEntry entry)
        {
            _compareB = entry;
            OnComparisonChanged?.Invoke(_compareA, _compareB);
        }

        public void ClearComparison()
        {
            _compareA = null;
            _compareB = null;
            OnComparisonChanged?.Invoke(null, null);
        }

        public AnatomyAIContext BuildAIContextSnapshot(string studentQuestion = "")
        {
            var selMeta = selectionController?.SelectedBone?.Metadata;
            return new AnatomyAIContext
            {
                activeModelId = modelLibrary?.ActiveEntry?.modelId ?? string.Empty,
                selectedStructureId = selMeta?.id ?? string.Empty,
                selectedMeshName = selectionController?.SelectedBone?.Name ?? string.Empty,
                activeLearningMode = _learningMode.ToString(),
                activeVisualizationMode = visualizationController?.CurrentMode.ToString() ?? "Natural",
                activeLessonId = guidedExploration?.ActiveLesson?.lessonId ?? string.Empty,
                activeLessonStepIndex = guidedExploration != null ? guidedExploration.CurrentStepIndex : -1,
                studentQuestion = studentQuestion ?? string.Empty,
                verifiedStructureSummary = selMeta != null ? $"{selMeta.shortExplanation} Function: {selMeta.function}" : string.Empty,
                verifiedReference = selMeta?.reference ?? string.Empty,
                preferredLanguage = "en"
            };
        }

        // ===== IAnatomyCommandSink implementation =====
        public bool HighlightStructureById(string structureId, out string error)
        {
            error = null;
            var parts = modelController.GetPartsByStructureId(structureId);
            if (parts.Count == 0)
            {
                error = $"Structure '{structureId}' not found in active model.";
                return false;
            }
            visualizationController.SetHighlightedGroup(parts);
            selectionController.SelectBone(parts[0]);
            return true;
        }

        public bool IsolateStructureById(string structureId, out string error)
        {
            error = null;
            var parts = modelController.GetPartsByStructureId(structureId);
            if (parts.Count == 0)
            {
                error = $"Structure '{structureId}' not found in active model.";
                return false;
            }
            modelController.IsolateBone(parts[0]);
            return true;
        }

        public bool HideStructureById(string structureId, out string error)
        {
            error = null;
            var parts = modelController.GetPartsByStructureId(structureId);
            if (parts.Count == 0)
            {
                error = $"Structure '{structureId}' not found in active model.";
                return false;
            }
            foreach (var p in parts) modelController.HideBone(p);
            return true;
        }

        public void RestoreModel()
        {
            modelController.RestoreAllBones();
            visualizationController.ResetAllVisuals();
            OnStatusMessage?.Invoke("All structures and materials restored.", false);
        }

        public void SetLabelsVisible(bool visible) => labelController.SetLabelsVisible(visible);

        public bool SetVisualizationMode(VisualizationMode mode, out string error)
        {
            error = null;
            visualizationController.SetVisualizationMode(mode);
            return true;
        }

        public void SetCrossSection(CrossSectionAxis axis, float normalizedPosition)
        {
            visualizationController.SetCrossSection(axis, normalizedPosition);
        }

        public void SetTransparency(bool enabled, float opacity)
        {
            visualizationController.SetTransparency(enabled, opacity);
        }

        public void SetExplosionFactor(float factor)
        {
            explodedView.SetExplosionFactor(factor);
        }

        public void ResetAll()
        {
            guidedExploration.StopLesson();
            measurementTool.SetActive(false);
            explodedView.RestoreAssembled();
            modelController.RestoreBoneLocalTransforms();
            modelController.RestoreAllBones();
            modelController.ResetRootTransform();
            selectionController.ClearSelection();
            visualizationController.ResetAllVisuals();
            labelController.SetLabelsVisible(false);
            orbitCamera.ResetCamera(false);
            OnStatusMessage?.Invoke("Reset complete.", false);
        }

        public bool StartGuidedLesson(string lessonId, out string error)
        {
            _learningMode = LearningMode.GuidedLesson;
            OnLearningModeChanged?.Invoke(_learningMode);
            return guidedExploration.StartLesson(lessonId, out error);
        }

        private void HandleLessonStepChanged(GuidedLessonData lesson, int idx, GuidedLessonStep step)
        {
            modelController.RestoreAllBones();
            var group = new List<BonePart>();
            if (step.highlightStructureIds != null)
            {
                foreach (var sid in step.highlightStructureIds)
                {
                    group.AddRange(modelController.GetPartsByStructureId(sid));
                }
            }

            if (Enum.TryParse(step.visualizationMode, ignoreCase: true, out VisualizationMode mode))
            {
                visualizationController.SetVisualizationMode(mode);
            }
            visualizationController.SetTransparency(step.enableTransparency, 0.30f);
            visualizationController.SetHighlightedGroup(group);
            labelController.SetLabelsVisible(step.enableLabels);
            explodedView.AnimateToFactor(step.explodeFactor);
            OnStatusMessage?.Invoke($"Lesson {idx + 1}/{lesson.steps.Count}: {step.title}", false);
        }

        private void HandleLessonEnded()
        {
            explodedView.AnimateToFactor(0f);
            visualizationController.SetTransparency(false, 0.32f);
            visualizationController.SetHighlightedGroup(null);
            if (_learningMode == LearningMode.GuidedLesson)
            {
                _learningMode = LearningMode.Explore;
                OnLearningModeChanged?.Invoke(_learningMode);
            }
        }

        private void HandleSurfaceClicked(BonePart part, Vector3 worldPoint)
        {
            if (assessmentManager != null && assessmentManager.IsActive && part?.Metadata != null)
            {
                if (string.Equals(assessmentManager.CurrentQuestion?.type, "Click3D", StringComparison.OrdinalIgnoreCase))
                {
                    assessmentManager.SubmitStructureClick(part.Metadata.id, part.Metadata.anatomicalName);
                }
            }
        }
    }
}
