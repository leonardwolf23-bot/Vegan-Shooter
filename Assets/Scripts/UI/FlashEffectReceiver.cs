using System;
using UnityEngine;

namespace VeganShooter.UI
{
    public class FlashEffectReceiver : MonoBehaviour
    {
        [SerializeField] CanvasGroup flashOverlay;
        float flashEndTime;

        public event Action<bool> OnFlashStateChanged;

        void Update()
        {
            if (!flashOverlay) return;
            bool flashing = Time.time < flashEndTime;
            flashOverlay.alpha = flashing ? 0.9f : 0f;
            flashOverlay.gameObject.SetActive(flashing);
        }

        public void ApplyFlash(float duration)
        {
            flashEndTime = Time.time + duration;
            OnFlashStateChanged?.Invoke(true);
        }
    }
}
