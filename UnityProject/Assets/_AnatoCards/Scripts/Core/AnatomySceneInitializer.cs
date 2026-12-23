using AnatoCards.Anatomy;
using AnatoCards.Interaction;
using AnatoCards.UI;
using UnityEngine;

namespace AnatoCards.Core
{
    /// <summary>
    /// Scene bootstrapper wiring the verified anatomy JSON database, HumanSkull hierarchy,
    /// camera orbit, selection, exploded view, floating labels, reset coordinator, and UI HUD.
    /// Handles missing data gracefully with clear user-facing status messages.
    /// </summary>
    public class AnatomySceneInitializer : MonoBehaviour
    {
        [Header("Data & Model")]
        [SerializeField] private TextAsset anatomyJsonAsset;
        [SerializeField] private Transform skullModelRoot;
        [SerializeField] private Material highlightMaterial;

        [Header("Controllers")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private AnatomyModelController modelController;
        [SerializeField] private OrbitCameraController orbitCamera;
        [SerializeField] private BoneSelectionController selectionController;
        [SerializeField] private ExplodedViewController explodedView;
        [SerializeField] private AnatomyLabelController labelController;
        [SerializeField] private ModelResetController resetController;
        [SerializeField] private AnatomyInformationPanel infoPanel;
        [SerializeField] private RectTransform labelLayer;

        public void Configure(
            TextAsset jsonAsset,
            Transform skullRoot,
            Material highlightMat,
            Camera cam,
            AnatomyModelController model,
            OrbitCameraController orbit,
            BoneSelectionController selection,
            ExplodedViewController exploded,
            AnatomyLabelController labels,
            ModelResetController reset,
            AnatomyInformationPanel panel,
            RectTransform lblLayer)
        {
            anatomyJsonAsset = jsonAsset;
            skullModelRoot = skullRoot;
            highlightMaterial = highlightMat;
            mainCamera = cam;
            modelController = model;
            orbitCamera = orbit;
            selectionController = selection;
            explodedView = exploded;
            labelController = labels;
            resetController = reset;
            infoPanel = panel;
            labelLayer = lblLayer;
        }

        private void Start()
        {
            infoPanel?.SetLoading(true);

            AnatomyDatabase db = null;
            string loadError = null;
            bool dbLoaded = AnatomyDataLoader.TryLoadFromTextAsset(anatomyJsonAsset, out db, out loadError);
            if (!dbLoaded)
            {
                Debug.LogWarning($"[AnatoCards] Anatomy database warning: {loadError}");
            }

            if (skullModelRoot == null)
            {
                Debug.LogError("[AnatoCards] Skull model root reference is missing.");
                infoPanel?.SetStatus("Error: HumanSkull model reference is missing.", true);
                infoPanel?.SetLoading(false);
                return;
            }

            if (modelController != null)
            {
                modelController.Initialize(skullModelRoot, db, ensureMeshColliders: true);
            }

            if (explodedView != null)
            {
                explodedView.Configure(modelController, 0.085f);
            }

            if (selectionController != null)
            {
                selectionController.Configure(mainCamera, modelController, orbitCamera, highlightMaterial);
            }

            if (labelController != null)
            {
                labelController.Configure(mainCamera, labelLayer, modelController);
            }

            if (resetController != null)
            {
                resetController.Configure(modelController, orbitCamera, selectionController, explodedView, labelController, infoPanel);
            }

            if (infoPanel != null)
            {
                infoPanel.BindControllers(modelController, orbitCamera, selectionController, explodedView, labelController, resetController);
                if (!dbLoaded)
                {
                    infoPanel.SetStatus($"Warning: {loadError}", true);
                }
                else if (modelController != null && modelController.UnmappedBoneCount > 0)
                {
                    infoPanel.SetStatus($"Loaded {modelController.Parts.Count} meshes ({modelController.UnmappedBoneCount} unmapped).", true);
                }
                else
                {
                    int total = modelController != null ? modelController.Parts.Count : 0;
                    infoPanel.SetStatus($"Ready — {total} structures loaded (22 bones + 28 teeth).");
                }
                infoPanel.SetLoading(false);
            }
        }
    }
}
