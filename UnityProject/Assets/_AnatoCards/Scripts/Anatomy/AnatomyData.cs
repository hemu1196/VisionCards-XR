using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnatoCards.Anatomy
{
    /// <summary>
    /// Serializable record representing a verified anatomical structure (or paired bone group).
    /// Designed to be shared across the 3D viewer, future AI tutor context, quizzes, and card tracking.
    /// </summary>
    [Serializable]
    public class AnatomyStructureEntry
    {
        public string id;
        public string ta2Id;
        public string anatomicalName;
        public string latinName;
        public string commonName;
        public string category;
        [TextArea(2, 4)] public string location;
        [TextArea(2, 4)] public string function;
        [TextArea(2, 5)] public string shortExplanation;
        public string reference;
        public string colorHex;
        public List<string> objectNames = new List<string>();
    }

    /// <summary>
    /// Root JSON container for an anatomical model database (e.g. Human Skull, Heart, Brain).
    /// </summary>
    [Serializable]
    public class AnatomyDatabase
    {
        public string modelId;
        public string modelName;
        public string version;
        public string license;
        public string primaryReference;
        public string disclaimer;
        public List<AnatomyStructureEntry> structures = new List<AnatomyStructureEntry>();

        /// <summary>
        /// Builds a case-insensitive lookup mapping every 3D mesh object name to its verified metadata record.
        /// O(1) lookup avoids scanning the database on each bone selection or search refresh.
        /// </summary>
        public Dictionary<string, AnatomyStructureEntry> BuildObjectLookup()
        {
            var map = new Dictionary<string, AnatomyStructureEntry>(StringComparer.OrdinalIgnoreCase);
            if (structures == null)
            {
                return map;
            }

            foreach (var entry in structures)
            {
                if (entry == null || entry.objectNames == null)
                {
                    continue;
                }

                foreach (var objName in entry.objectNames)
                {
                    if (!string.IsNullOrWhiteSpace(objName))
                    {
                        map[objName.Trim()] = entry;
                    }
                }
            }

            return map;
        }

        /// <summary>
        /// Builds a case-insensitive lookup by stable unique structure ID (e.g. SKL_SPHENOID).
        /// </summary>
        public Dictionary<string, AnatomyStructureEntry> BuildIdLookup()
        {
            var map = new Dictionary<string, AnatomyStructureEntry>(StringComparer.OrdinalIgnoreCase);
            if (structures == null)
            {
                return map;
            }

            foreach (var entry in structures)
            {
                if (entry != null && !string.IsNullOrWhiteSpace(entry.id))
                {
                    map[entry.id.Trim()] = entry;
                }
            }

            return map;
        }
    }

    /// <summary>
    /// Static helper to safely parse JSON TextAssets or raw JSON strings with meaningful error reporting.
    /// </summary>
    public static class AnatomyDataLoader
    {
        public static bool TryLoadFromTextAsset(TextAsset jsonAsset, out AnatomyDatabase database, out string error)
        {
            database = null;
            if (jsonAsset == null)
            {
                error = "Anatomy data TextAsset is missing.";
                return false;
            }

            return TryLoadFromJson(jsonAsset.text, out database, out error);
        }

        public static bool TryLoadFromJson(string jsonText, out AnatomyDatabase database, out string error)
        {
            database = null;
            if (string.IsNullOrWhiteSpace(jsonText))
            {
                error = "Anatomy data JSON is empty.";
                return false;
            }

            try
            {
                database = JsonUtility.FromJson<AnatomyDatabase>(jsonText);
                if (database == null || database.structures == null || database.structures.Count == 0)
                {
                    error = "Anatomy JSON parsed successfully, but contains no structure entries.";
                    return false;
                }

                error = null;
                return true;
            }
            catch (Exception ex)
            {
                error = $"Failed to parse anatomy JSON: {ex.Message}";
                return false;
            }
        }
    }
}
