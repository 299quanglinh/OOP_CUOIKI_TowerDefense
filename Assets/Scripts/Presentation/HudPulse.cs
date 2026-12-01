using UnityEngine;

namespace TowerDefense.Presentation
{
    // Unscaled time keeps the pause menu responsive while gameplay is frozen.
    public sealed class HudPulse : MonoBehaviour
    {
        private const float Duration = 0.16f;
        private Vector3 restingScale;
        private float elapsed;

        private void Awake() => restingScale = transform.localScale;
        private void OnEnable() => Pulse();

        public void Pulse()
        {
            elapsed = 0f;
            transform.localScale = restingScale * 0.96f;
        }

        private void Update()
        {
            if (elapsed >= Duration) return;
            elapsed = Mathf.Min(Duration, elapsed + Time.unscaledDeltaTime);
            transform.localScale = restingScale * Mathf.SmoothStep(0.96f, 1f, elapsed / Duration);
        }

        private void OnDisable() => transform.localScale = restingScale;
    }
}
