using AnatoCards.Anatomy;
using AnatoCards.Interaction;
using AnatoCards.UI;
using UnityEngine;

namespace AnatoCards.Core
{
    /// <summary>
    /// Coordinates a complete reversible reset back to the default assembled SkullExplorer state.
    /// </summary>
    public class ModelResetController : MonoBehaviour
    {
        [SerializeField] private AnatomyModelController modelController;
        [SerializeField] private OrbitCameraController orbitCamera;
        [SerializeField] private BoneSelectionController selectionController;
        [SerializeField] private ExplodedViewController explodedView;
        [SerializeField] private AnatomyLabelController labelController;
        [SerializeField] private AnatomyInformationPanel infoPanel;

        public void Configure(
            AnatomyModelController model,
            OrbitCameraController orbit,
            BoneSelectionController selection,
            ExplodedViewController exploded,
            AnatomyLabelController labels,
            AnatomyInformationPanel panel)
        {
            modelController = model;
            orbitCamera = orbit;
            selectionController = selection;
            explodedView = exploded;
            labelController = labels;
            infoPanel = panel;
        }

        public void ResetAll()
        {
            explodedView?.RestoreAssembled();
            modelController?.RestoreBoneLocalTransforms();
            modelController?.RestoreAllBones();
            modelController?.ResetRootTransform();
            selectionController?.ClearSelection();
            labelController?.SetLabelsVisible(false);
            orbitCamera?.ResetCamera(false);
            infoPanel?.SyncUiOnReset();
            infoPanel?.SetStatus("View, selection, and skull transforms reset.");
        }
    }
}
