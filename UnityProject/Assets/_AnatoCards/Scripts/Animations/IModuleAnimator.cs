using UnityEngine;

namespace VisionCards.Animations
{
    /// <summary>
    /// Common contract implemented by animated VisionCards XR modules
    /// (Solar System orbits, Volcano eruption stages, Heartbeat cycle).
    /// Allows the shared UI toolbar to expose Play/Pause/Restart/Speed
    /// only when the active module supports live animation.
    /// </summary>
    public interface IModuleAnimator
    {
        string AnimationTitle { get; }
        string DisclaimerText { get; }
        string CurrentStageLabel { get; }
        bool IsPlaying { get; }
        float SpeedMultiplier { get; }

        void Play();
        void Pause();
        void TogglePlayPause();
        void Restart();
        void SetSpeed(float multiplier);
    }
}
