using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AnatoCards.Interaction
{
    /// <summary>
    /// Desktop orbit camera using spherical coordinates (yaw, pitch, distance) converted to
    /// Quaternion rotation + homogeneous world-space camera position around the skull target.
    /// Uses the Unity Input System (Mouse/Keyboard) with zero legacy Input Manager dependencies.
    /// </summary>
    public class OrbitCameraController : MonoBehaviour
    {
        [Header("Target & Framing")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 0.02f, 0f);

        [Header("Orbit Limits")]
        [SerializeField] private float defaultYaw = 28f;
        [SerializeField] private float defaultPitch = 10f;
        [SerializeField] private float defaultDistance = 0.62f;
        [SerializeField] private float minDistance = 0.28f;
        [SerializeField] private float maxDistance = 1.45f;
        [SerializeField] private float minPitch = -55f;
        [SerializeField] private float maxPitch = 75f;

        [Header("Sensitivity")]
        [SerializeField] private float orbitSpeed = 0.24f;
        [SerializeField] private float zoomSpeed = 0.00055f;
        [SerializeField] private float buttonRotateStep = 25f;
        [SerializeField] private float buttonZoomStep = 0.09f;
        [SerializeField] private float damping = 12f;

        private float _yaw;
        private float _pitch;
        private float _distance;
        private float _targetYaw;
        private float _targetPitch;
        private float _targetDistance;

        private bool _isDragging;
        private bool _pointerStartedOverUi;
        private float _dragAccumulatedPixels;

        public Transform Target => target;
        public float CurrentDistance => _targetDistance;
        public float DragAccumulatedPixels => _dragAccumulatedPixels;
        public bool WasClickWithoutDrag => _dragAccumulatedPixels < 6f;

        public void Configure(Transform orbitTarget, float yaw, float pitch, float distance, Vector3 offset)
        {
            target = orbitTarget;
            defaultYaw = yaw;
            defaultPitch = pitch;
            defaultDistance = distance;
            targetOffset = offset;
            ResetCamera(true);
        }

        private void Awake()
        {
            ResetCamera(true);
        }

        private void LateUpdate()
        {
            HandlePointerInput();
            HandleKeyboardInput();

            float t = 1f - Mathf.Exp(-damping * Time.unscaledDeltaTime);
            _yaw = Mathf.LerpAngle(_yaw, _targetYaw, t);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, t);
            _distance = Mathf.Lerp(_distance, _targetDistance, t);

            ApplyCameraTransform();
        }

        private void HandlePointerInput()
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
            {
                _pointerStartedOverUi = overUi;
                _isDragging = !_pointerStartedOverUi;
                _dragAccumulatedPixels = 0f;
            }

            if (_isDragging && (mouse.leftButton.isPressed || mouse.rightButton.isPressed))
            {
                Vector2 delta = mouse.delta.ReadValue();
                _dragAccumulatedPixels += delta.magnitude;
                _targetYaw += delta.x * orbitSpeed;
                _targetPitch = Mathf.Clamp(_targetPitch - delta.y * orbitSpeed, minPitch, maxPitch);
            }

            if (mouse.leftButton.wasReleasedThisFrame || mouse.rightButton.wasReleasedThisFrame)
            {
                _isDragging = false;
            }

            if (!overUi)
            {
                float scrollY = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scrollY) > 0.01f)
                {
                    _targetDistance = Mathf.Clamp(_targetDistance - scrollY * zoomSpeed, minDistance, maxDistance);
                }
            }
        }

        private void HandleKeyboardInput()
        {
            var kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            // Skip keyboard orbit shortcuts when user is typing inside an InputField.
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
            {
                if (EventSystem.current.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>() != null)
                {
                    return;
                }
            }

            float dt = Time.unscaledDeltaTime;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) _targetYaw += 65f * dt;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) _targetYaw -= 65f * dt;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) _targetPitch = Mathf.Clamp(_targetPitch + 45f * dt, minPitch, maxPitch);
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) _targetPitch = Mathf.Clamp(_targetPitch - 45f * dt, minPitch, maxPitch);
            if (kb.equalsKey.isPressed || kb.numpadPlusKey.isPressed) _targetDistance = Mathf.Clamp(_targetDistance - 0.55f * dt, minDistance, maxDistance);
            if (kb.minusKey.isPressed || kb.numpadMinusKey.isPressed) _targetDistance = Mathf.Clamp(_targetDistance + 0.55f * dt, minDistance, maxDistance);
        }

        private void ApplyCameraTransform()
        {
            Vector3 pivot = target != null ? target.position + targetOffset : targetOffset;
            Quaternion orbitRotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 cameraPos = pivot - (orbitRotation * Vector3.forward) * _distance;
            transform.SetPositionAndRotation(cameraPos, orbitRotation);
        }

        public void RotateLeft() => _targetYaw += buttonRotateStep;
        public void RotateRight() => _targetYaw -= buttonRotateStep;
        public void RotateUp() => _targetPitch = Mathf.Clamp(_targetPitch + buttonRotateStep * 0.6f, minPitch, maxPitch);
        public void RotateDown() => _targetPitch = Mathf.Clamp(_targetPitch - buttonRotateStep * 0.6f, minPitch, maxPitch);
        public void ZoomIn() => _targetDistance = Mathf.Clamp(_targetDistance - buttonZoomStep, minDistance, maxDistance);
        public void ZoomOut() => _targetDistance = Mathf.Clamp(_targetDistance + buttonZoomStep, minDistance, maxDistance);

        public void ResetCamera(bool immediate = false)
        {
            _targetYaw = defaultYaw;
            _targetPitch = defaultPitch;
            _targetDistance = defaultDistance;
            if (immediate)
            {
                _yaw = _targetYaw;
                _pitch = _targetPitch;
                _distance = _targetDistance;
                ApplyCameraTransform();
            }
        }
    }
}
