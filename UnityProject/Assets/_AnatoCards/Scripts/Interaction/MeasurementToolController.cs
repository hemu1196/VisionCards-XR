using System;
using UnityEngine;

namespace AnatoCards.Interaction
{
    /// <summary>
    /// Interactive 2-point educational distance estimator rendered with a thin cyan line and endpoints.
    /// Explicitly reports values as model-based estimates, not clinical measurements.
    /// </summary>
    public class MeasurementToolController : MonoBehaviour
    {
        [SerializeField] private bool isActive;
        [SerializeField] private Color lineColor = new Color(0.14f, 0.90f, 0.98f, 1.0f);

        private LineRenderer _line;
        private GameObject _markerA;
        private GameObject _markerB;
        private bool _hasPointA;
        private bool _hasPointB;
        private Vector3 _pointA;
        private Vector3 _pointB;

        public bool IsActive => isActive;
        public bool HasCompleteMeasurement => _hasPointA && _hasPointB;
        public float DistanceMeters => HasCompleteMeasurement ? Vector3.Distance(_pointA, _pointB) : 0f;
        public float DistanceMillimeters => DistanceMeters * 1000f;

        public event Action<string> OnMeasurementUpdated;

        private void Awake()
        {
            EnsureVisuals();
            HideVisuals();
        }

        public void SetActive(bool active)
        {
            isActive = active;
            if (!active)
            {
                ClearMeasurement();
            }
            else
            {
                OnMeasurementUpdated?.Invoke("Measurement active: click point A on the model. (Model-based estimate only)");
            }
        }

        public void RecordPoint(Vector3 worldPoint)
        {
            if (!isActive) return;
            EnsureVisuals();

            if (!_hasPointA || _hasPointB)
            {
                _pointA = worldPoint;
                _hasPointA = true;
                _hasPointB = false;
                _markerA.transform.position = _pointA;
                _markerA.SetActive(true);
                _markerB.SetActive(false);
                _line.enabled = false;
                OnMeasurementUpdated?.Invoke("Point A placed. Click point B to estimate distance. (Model-based estimate only)");
            }
            else
            {
                _pointB = worldPoint;
                _hasPointB = true;
                _markerB.transform.position = _pointB;
                _markerB.SetActive(true);
                _line.SetPosition(0, _pointA);
                _line.SetPosition(1, _pointB);
                _line.enabled = true;
                float mm = DistanceMillimeters;
                OnMeasurementUpdated?.Invoke($"Estimate: {mm:F1} mm ({mm / 10f:F2} cm) — model-based, not clinical.");
            }
        }

        public void ClearMeasurement()
        {
            _hasPointA = false;
            _hasPointB = false;
            HideVisuals();
            OnMeasurementUpdated?.Invoke(string.Empty);
        }

        private void EnsureVisuals()
        {
            if (_line != null) return;

            var lineGo = new GameObject("MeasurementLine", typeof(LineRenderer));
            lineGo.transform.SetParent(transform, false);
            _line = lineGo.GetComponent<LineRenderer>();
            _line.positionCount = 2;
            _line.startWidth = 0.0025f;
            _line.endWidth = 0.0025f;
            _line.useWorldSpace = true;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default"));
            mat.color = lineColor;
            _line.sharedMaterial = mat;

            _markerA = CreateMarker("MeasurePointA", mat);
            _markerB = CreateMarker("MeasurePointB", mat);
        }

        private static GameObject CreateMarker(string name, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.localScale = Vector3.one * 0.008f;
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.SetActive(false);
            return go;
        }

        private void HideVisuals()
        {
            if (_line != null) _line.enabled = false;
            if (_markerA != null) _markerA.SetActive(false);
            if (_markerB != null) _markerB.SetActive(false);
        }
    }
}
