using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnatoCards.Anatomy
{
    /// <summary>
    /// Cached transform, renderer, collider, and metadata handle for a single selectable anatomical mesh.
    /// Caching eliminates repeated GetComponent calls during interaction, highlighting, and exploded view.
    /// </summary>
    public sealed class BonePart
    {
        public string Name { get; }
        public Transform Transform { get; }
        public Renderer Renderer { get; }
        public Collider Collider { get; }
        public Material OriginalMaterial { get; }
        public Vector3 OriginalLocalPosition { get; }
        public Quaternion OriginalLocalRotation { get; }
        public Vector3 OriginalLocalScale { get; }
        public Vector3 ExplodeDirectionLocal { get; set; }
        public AnatomyStructureEntry Metadata { get; set; }

        public bool IsVisible => Transform != null && Transform.gameObject.activeSelf;

        public BonePart(
            Transform transform,
            Renderer renderer,
            Collider collider,
            Material originalMaterial,
            AnatomyStructureEntry metadata)
        {
            Transform = transform;
            Name = transform.name;
            Renderer = renderer;
            Collider = collider;
            OriginalMaterial = originalMaterial;
            OriginalLocalPosition = transform.localPosition;
            OriginalLocalRotation = transform.localRotation;
            OriginalLocalScale = transform.localScale;
            Metadata = metadata;
        }
    }

    /// <summary>
    /// Owns the loaded 3D anatomy model hierarchy, caches all selectable bone parts,
    /// stores baseline transforms, and exposes safe visibility, rotation, scaling, and search APIs.
    /// </summary>
    public class AnatomyModelController : MonoBehaviour
    {
        [Header("Model Root")]
        [SerializeField] private Transform modelRoot;

        [Header("Scale Limits")]
        [SerializeField] private float minScale = 0.5f;
        [SerializeField] private float maxScale = 2.6f;

        private List<BonePart> _parts = new List<BonePart>();
        private Dictionary<string, BonePart> _partsByName = new Dictionary<string, BonePart>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<Collider, BonePart> _partsByCollider = new Dictionary<Collider, BonePart>();

        private Vector3 _initialRootLocalPosition;
        private Quaternion _initialRootLocalRotation = Quaternion.identity;
        private Vector3 _initialRootLocalScale = Vector3.one;
        private Vector3 _modelLocalCenter;
        private bool _initialized;

        public IReadOnlyList<BonePart> Parts => _parts;
        public Transform ModelRoot => modelRoot;
        public Vector3 ModelLocalCenter => _modelLocalCenter;
        public AnatomyDatabase Database { get; private set; }
        public int UnmappedBoneCount { get; private set; }

        public event Action<int, int> OnVisibilityChanged;

        /// <summary>
        /// Scans all mesh renderers under modelRoot, attaches colliders if missing, binds verified metadata,
        /// and precomputes outward exploded-view directions relative to the skull centroid.
        /// </summary>
        public void Initialize(Transform root, AnatomyDatabase database, bool ensureMeshColliders = true)
        {
            modelRoot = root != null ? root : transform;
            Database = database;

            _initialRootLocalPosition = modelRoot.localPosition;
            _initialRootLocalRotation = modelRoot.localRotation;
            _initialRootLocalScale = modelRoot.localScale;

            _parts ??= new List<BonePart>();
            _partsByName ??= new Dictionary<string, BonePart>(StringComparer.OrdinalIgnoreCase);
            _partsByCollider ??= new Dictionary<Collider, BonePart>();
            _parts.Clear();
            _partsByName.Clear();
            _partsByCollider.Clear();
            UnmappedBoneCount = 0;

            var lookup = database != null
                ? database.BuildObjectLookup()
                : new Dictionary<string, AnatomyStructureEntry>(StringComparer.OrdinalIgnoreCase);

            var renderers = modelRoot.GetComponentsInChildren<MeshRenderer>(true);
            Vector3 boundsSum = Vector3.zero;
            int validCount = 0;

            foreach (var rend in renderers)
            {
                if (rend == null)
                {
                    continue;
                }

                var col = rend.GetComponent<Collider>();
                if (col == null && ensureMeshColliders)
                {
                    var meshCol = rend.gameObject.AddComponent<MeshCollider>();
                    var mf = rend.GetComponent<MeshFilter>();
                    if (mf != null)
                    {
                        meshCol.sharedMesh = mf.sharedMesh;
                    }
                    meshCol.convex = false;
                    col = meshCol;
                }

                lookup.TryGetValue(rend.gameObject.name, out var metadata);
                if (metadata == null)
                {
                    UnmappedBoneCount++;
                }

                var part = new BonePart(rend.transform, rend, col, rend.sharedMaterial, metadata);
                _parts.Add(part);
                _partsByName[part.Name] = part;
                if (col != null)
                {
                    _partsByCollider[col] = part;
                }

                // Compute centroid in modelRoot local space using renderer world bounds transformed back.
                Vector3 localPos = modelRoot.InverseTransformPoint(rend.bounds.center);
                boundsSum += localPos;
                validCount++;
            }

            _modelLocalCenter = validCount > 0 ? boundsSum / validCount : Vector3.zero;

            // Precompute normalized radial directions once so exploded view is smooth and allocation-free.
            for (int i = 0; i < _parts.Count; i++)
            {
                var p = _parts[i];
                Vector3 worldCenter = p.Renderer != null ? p.Renderer.bounds.center : p.Transform.position;
                Vector3 localCenter = modelRoot.InverseTransformPoint(worldCenter);
                Vector3 dir = localCenter - _modelLocalCenter;
                if (dir.sqrMagnitude < 1e-6f)
                {
                    dir = Vector3.up;
                }
                p.ExplodeDirectionLocal = dir.normalized;
            }

            _initialized = true;
            NotifyVisibilityChanged();
        }

        public bool TryGetPartByCollider(Collider col, out BonePart part)
        {
            part = null;
            return col != null && _partsByCollider.TryGetValue(col, out part);
        }

        public bool TryGetPartByName(string name, out BonePart part)
        {
            part = null;
            return !string.IsNullOrWhiteSpace(name) && _partsByName.TryGetValue(name.Trim(), out part);
        }

        public int GetVisibleCount()
        {
            int count = 0;
            for (int i = 0; i < _parts.Count; i++)
            {
                if (_parts[i].IsVisible)
                {
                    count++;
                }
            }
            return count;
        }

        public void HideBone(BonePart part)
        {
            if (part == null || part.Transform == null)
            {
                return;
            }

            part.Transform.gameObject.SetActive(false);
            NotifyVisibilityChanged();
        }

        public void IsolateBone(BonePart part)
        {
            if (part == null || part.Transform == null)
            {
                return;
            }

            string targetGroupId = part.Metadata != null ? part.Metadata.id : null;
            for (int i = 0; i < _parts.Count; i++)
            {
                var p = _parts[i];
                bool keepVisible = ReferenceEquals(p, part)
                    || (!string.IsNullOrEmpty(targetGroupId) && p.Metadata != null && p.Metadata.id == targetGroupId && targetGroupId != "SKL_TEETH");
                if (p.Transform != null)
                {
                    p.Transform.gameObject.SetActive(keepVisible);
                }
            }

            NotifyVisibilityChanged();
        }

        public void RestoreAllBones()
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                if (_parts[i].Transform != null)
                {
                    _parts[i].Transform.gameObject.SetActive(true);
                }
            }

            NotifyVisibilityChanged();
        }

        /// <summary>
        /// Rotates the model root around the local Y axis using quaternion multiplication (avoids gimbal lock).
        /// </summary>
        public void RotateModelYaw(float degrees)
        {
            if (!_initialized || modelRoot == null)
            {
                return;
            }

            Quaternion delta = Quaternion.AngleAxis(degrees, Vector3.up);
            modelRoot.localRotation = delta * modelRoot.localRotation;
        }

        public void AdjustModelScale(float deltaMultiplier)
        {
            if (!_initialized || modelRoot == null)
            {
                return;
            }

            float nextScale = Mathf.Clamp(modelRoot.localScale.x * deltaMultiplier, minScale, maxScale);
            modelRoot.localScale = Vector3.one * nextScale;
        }

        public void ResetRootTransform()
        {
            if (!_initialized || modelRoot == null)
            {
                return;
            }

            modelRoot.localPosition = _initialRootLocalPosition;
            modelRoot.localRotation = _initialRootLocalRotation;
            modelRoot.localScale = _initialRootLocalScale;
        }

        public void RestoreBoneLocalTransforms()
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                var p = _parts[i];
                if (p.Transform == null)
                {
                    continue;
                }

                p.Transform.localPosition = p.OriginalLocalPosition;
                p.Transform.localRotation = p.OriginalLocalRotation;
                p.Transform.localScale = p.OriginalLocalScale;
            }
        }

        public List<BonePart> GetPartsByStructureId(string structureId)
        {
            var results = new List<BonePart>();
            if (string.IsNullOrWhiteSpace(structureId)) return results;
            string target = structureId.Trim();
            for (int i = 0; i < _parts.Count; i++)
            {
                var p = _parts[i];
                if (p.Metadata != null && string.Equals(p.Metadata.id, target, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(p);
                }
            }
            return results;
        }

        public void ClearCachedParts()
        {
            _parts ??= new List<BonePart>();
            _partsByName ??= new Dictionary<string, BonePart>(StringComparer.OrdinalIgnoreCase);
            _partsByCollider ??= new Dictionary<Collider, BonePart>();
            _parts.Clear();
            _partsByName.Clear();
            _partsByCollider.Clear();
            Database = null;
            UnmappedBoneCount = 0;
            _initialized = false;
        }

        public List<BonePart> SearchBones(string query)
        {
            var results = new List<BonePart>();
            string q = query == null ? string.Empty : query.Trim().ToLowerInvariant();
            for (int i = 0; i < _parts.Count; i++)
            {
                var p = _parts[i];
                if (string.IsNullOrEmpty(q))
                {
                    results.Add(p);
                    continue;
                }

                bool match = p.Name.ToLowerInvariant().Contains(q);
                if (!match && p.Metadata != null)
                {
                    match = (p.Metadata.anatomicalName != null && p.Metadata.anatomicalName.ToLowerInvariant().Contains(q))
                        || (p.Metadata.commonName != null && p.Metadata.commonName.ToLowerInvariant().Contains(q))
                        || (p.Metadata.latinName != null && p.Metadata.latinName.ToLowerInvariant().Contains(q))
                        || (p.Metadata.category != null && p.Metadata.category.ToLowerInvariant().Contains(q));
                }

                if (match)
                {
                    results.Add(p);
                }
            }

            return results;
        }

        private void NotifyVisibilityChanged()
        {
            OnVisibilityChanged?.Invoke(GetVisibleCount(), _parts.Count);
        }
    }
}
