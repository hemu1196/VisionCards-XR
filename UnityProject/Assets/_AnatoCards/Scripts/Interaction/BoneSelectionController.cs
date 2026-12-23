using System;
using AnatoCards.Anatomy;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AnatoCards.Interaction
{
    /// <summary>
    /// Handles raycast-based selection of individual skull bones and swaps the shared highlight material
    /// cleanly without leaking runtime material instances.
    /// </summary>
    public class BoneSelectionController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private AnatomyModelController modelController;
        [SerializeField] private OrbitCameraController orbitCamera;
        [SerializeField] private Material highlightMaterial;

        private BonePart _selectedBone;
        private Vector2 _mouseDownPos;
        private bool _mousePressedOutsideUi;

        public BonePart SelectedBone => _selectedBone;
        public event Action<BonePart> OnBoneSelected;

        public void Configure(
            Camera cam,
            AnatomyModelController model,
            OrbitCameraController orbit,
            Material highlightMat)
        {
            targetCamera = cam;
            modelController = model;
            orbitCamera = orbit;
            highlightMaterial = highlightMat;
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || targetCamera == null || modelController == null)
            {
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                _mousePressedOutsideUi = !overUi;
                _mouseDownPos = mouse.position.ReadValue();
            }

            if (mouse.leftButton.wasReleasedThisFrame && _mousePressedOutsideUi)
            {
                _mousePressedOutsideUi = false;
                Vector2 releasePos = mouse.position.ReadValue();
                float dragDist = Vector2.Distance(_mouseDownPos, releasePos);
                if (dragDist < 7f)
                {
                    TrySelectAtScreenPosition(releasePos);
                }
            }
        }

        public void TrySelectAtScreenPosition(Vector2 screenPosition)
        {
            if (targetCamera == null || modelController == null)
            {
                return;
            }

            Ray ray = targetCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 20f))
            {
                if (modelController.TryGetPartByCollider(hit.collider, out var part))
                {
                    SelectBone(part);
                    return;
                }
            }

            ClearSelection();
        }

        public void SelectBone(BonePart part)
        {
            if (ReferenceEquals(_selectedBone, part))
            {
                return;
            }

            RestoreSelectedMaterial();
            _selectedBone = part;

            if (_selectedBone != null && _selectedBone.Renderer != null && highlightMaterial != null)
            {
                _selectedBone.Renderer.sharedMaterial = highlightMaterial;
            }

            OnBoneSelected?.Invoke(_selectedBone);
        }

        public void ClearSelection()
        {
            if (_selectedBone == null)
            {
                return;
            }

            RestoreSelectedMaterial();
            _selectedBone = null;
            OnBoneSelected?.Invoke(null);
        }

        private void RestoreSelectedMaterial()
        {
            if (_selectedBone != null && _selectedBone.Renderer != null && _selectedBone.OriginalMaterial != null)
            {
                _selectedBone.Renderer.sharedMaterial = _selectedBone.OriginalMaterial;
            }
        }
    }
}
