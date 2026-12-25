using AnatoCards.UI;
using UnityEngine;

namespace AnatoCards.Core
{
    /// <summary>
    /// Minimal scene entry point launching AnatomyLabAppController and binding AnatomyLabHudController.
    /// </summary>
    public class Phase2LabBootstrapper : MonoBehaviour
    {
        [SerializeField] private AnatomyLabAppController appController;
        [SerializeField] private AnatomyLabHudController hudController;
        [SerializeField] private string initialModelId = "human_skull";

        public void Configure(AnatomyLabAppController app, AnatomyLabHudController hud, string startModelId = "human_skull")
        {
            appController = app;
            hudController = hud;
            initialModelId = startModelId;
        }

        private void Start()
        {
            if (appController == null || hudController == null)
            {
                Debug.LogError("[AnatoCards] Missing bootstrapper references.");
                return;
            }

            // Initialize systems first, then bind HUD so initial state renders immediately.
            appController.InitializeAll(initialModelId);
            hudController.Bind(appController);
        }
    }
}
