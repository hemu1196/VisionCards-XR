using System;
using AnatoCards.Core;
using UnityEngine;

namespace AnatoCards.Cards
{
    /// <summary>
    /// Loads and queries the physical anatomy card registry (ANATO-SKULL-001, ANATO-HEART-001, ANATO-BRAIN-001).
    /// Prepares clean data mapping for Phase 4 Meta Quest 3 MRUK QR tracking without claiming tracking works yet.
    /// </summary>
    public class AnatomyCardCatalog : MonoBehaviour
    {
        public AnatomyCardRegistry Registry { get; private set; } = new AnatomyCardRegistry();

        public bool Load(TextAsset jsonAsset, out string error)
        {
            error = null;
            if (jsonAsset == null || string.IsNullOrWhiteSpace(jsonAsset.text))
            {
                error = "Card registry JSON is missing or empty.";
                Registry = new AnatomyCardRegistry();
                return false;
            }

            try
            {
                Registry = JsonUtility.FromJson<AnatomyCardRegistry>(jsonAsset.text) ?? new AnatomyCardRegistry();
                return Registry.cards != null && Registry.cards.Count > 0;
            }
            catch (Exception ex)
            {
                error = $"Failed to parse card registry: {ex.Message}";
                Registry = new AnatomyCardRegistry();
                return false;
            }
        }

        public AnatomyCardRecord ResolveCardId(string cardId) => Registry?.FindByCardId(cardId);
        public AnatomyCardRecord ResolveModelId(string modelId) => Registry?.FindByModelId(modelId);
    }
}
