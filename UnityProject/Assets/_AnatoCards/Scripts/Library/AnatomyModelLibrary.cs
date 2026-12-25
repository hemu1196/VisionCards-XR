using System;
using AnatoCards.Anatomy;
using AnatoCards.Core;
using UnityEngine;

namespace AnatoCards.Library
{
    /// <summary>
    /// Manages loading and unloading anatomy modules (Skull, Heart, Brain) from Resources
    /// so only one active 3D anatomy model occupies memory at any time.
    /// </summary>
    public class AnatomyModelLibrary : MonoBehaviour
    {
        [SerializeField] private Transform modelAnchor;

        private AnatomyModelCatalog _catalog = new AnatomyModelCatalog();
        private GameObject _activeInstance;
        private AnatomyModelCatalogEntry _activeEntry;
        private AnatomyDatabase _activeDatabase;

        public AnatomyModelCatalog Catalog => _catalog;
        public AnatomyModelCatalogEntry ActiveEntry => _activeEntry;
        public AnatomyDatabase ActiveDatabase => _activeDatabase;
        public GameObject ActiveInstance => _activeInstance;

        public event Action<AnatomyModelCatalogEntry, GameObject, AnatomyDatabase> OnModelLoaded;

        public bool LoadCatalog(TextAsset jsonAsset, out string error)
        {
            error = null;
            if (jsonAsset == null || string.IsNullOrWhiteSpace(jsonAsset.text))
            {
                error = "Model catalog JSON is missing or empty.";
                _catalog = new AnatomyModelCatalog();
                return false;
            }

            try
            {
                _catalog = JsonUtility.FromJson<AnatomyModelCatalog>(jsonAsset.text) ?? new AnatomyModelCatalog();
                if (_catalog.models == null || _catalog.models.Count == 0)
                {
                    error = "Model catalog contains zero models.";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                error = $"Failed to parse model catalog JSON: {ex.Message}";
                _catalog = new AnatomyModelCatalog();
                return false;
            }
        }

        public bool SwitchToModel(string modelId, out GameObject instance, out AnatomyDatabase db, out string error)
        {
            instance = null;
            db = null;
            error = null;

            var entry = _catalog?.FindById(modelId);
            if (entry == null)
            {
                error = $"Model '{modelId}' not found in anatomy model catalog.";
                return false;
            }

            var prefab = Resources.Load<GameObject>(entry.resourcePrefabPath);
            if (prefab == null)
            {
                error = $"Model prefab not found at Resources/{entry.resourcePrefabPath}.";
                return false;
            }

            var dataAsset = Resources.Load<TextAsset>(entry.dataResourcePath);
            if (!AnatomyDataLoader.TryLoadFromTextAsset(dataAsset, out db, out string dataErr))
            {
                error = $"Model '{modelId}' data error: {dataErr}";
                return false;
            }

            // Unload previous model before instantiating next to keep Quest/laptop memory footprint low.
            UnloadActiveModel();

            if (modelAnchor == null)
            {
                modelAnchor = transform;
            }

            _activeInstance = Instantiate(prefab, modelAnchor);
            _activeInstance.name = entry.displayName.Replace(" ", string.Empty);
            // Preserve the prefab's verified orientation and vertical pedestal offset.
            _activeInstance.transform.localPosition = prefab.transform.localPosition;
            _activeInstance.transform.localRotation = prefab.transform.localRotation;
            _activeInstance.transform.localScale = prefab.transform.localScale;

            _activeEntry = entry;
            _activeDatabase = db;
            instance = _activeInstance;

            OnModelLoaded?.Invoke(_activeEntry, _activeInstance, _activeDatabase);
            return true;
        }

        public void UnloadActiveModel()
        {
            if (_activeInstance != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_activeInstance);
                }
                else
                {
                    DestroyImmediate(_activeInstance);
                }
                _activeInstance = null;
            }

            _activeEntry = null;
            _activeDatabase = null;
            if (Application.isPlaying)
            {
                Resources.UnloadUnusedAssets();
            }
        }
    }
}
