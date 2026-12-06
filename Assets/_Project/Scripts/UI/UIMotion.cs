using System.Collections;
using UnityEngine;
using ZooChaos.Core;

namespace ZooChaos.UI
{
    /// <summary>
    /// Small, allocation-free UI motion helpers. Every animation runs on
    /// unscaled time and snaps to its end state when the player has enabled
    /// "Reduce Motion" in settings.
    /// </summary>
    public static class UIMotion
    {
        /// <summary>True when the saved profile asks for reduced motion.</summary>
        public static bool ReduceMotion
        {
            get
            {
                GameManager manager = GameManager.Instance;
                if (manager == null)
                {
                    return false;
                }

                try
                {
                    return manager.Save != null && manager.Save.reduceMotion;
                }
                catch
                {
                    // A half-initialized manager must never break UI motion.
                    return false;
                }
            }
        }

        /// <summary>Scale pop: 0.85 -> 1.05 -> 1.0.</summary>
        public static void PopIn(RectTransform target, float duration = 0.18f)
        {
            if (target == null)
            {
                return;
            }

            if (ReduceMotion || duration <= 0f || !target.gameObject.activeInHierarchy)
            {
                target.localScale = Vector3.one;
                return;
            }

            UiMotionRunner.For(target).Play(PopInRoutine(target, duration));
        }

        /// <summary>One soft scale pulse, useful for stars, combos, and coins.</summary>
        public static void Pulse(RectTransform target, float duration = 0.25f, float scale = 1.08f)
        {
            if (target == null)
            {
                return;
            }

            if (ReduceMotion || duration <= 0f || !target.gameObject.activeInHierarchy)
            {
                target.localScale = Vector3.one;
                return;
            }

            UiMotionRunner.For(target).Play(PulseRoutine(target, duration, scale));
        }

        /// <summary>
        /// Quick emphasis pop. Used for combos, coins, stars, and lost hearts.
        /// The optional delay lets a caller stagger a row of stars.
        /// </summary>
        public static void Pop(RectTransform target, float duration = 0.22f,
            float scale = 1.12f, float delay = 0f)
        {
            if (target == null)
            {
                return;
            }

            if (ReduceMotion || duration <= 0f || !target.gameObject.activeInHierarchy)
            {
                target.localScale = Vector3.one;
                return;
            }

            UiMotionRunner.For(target).Play(PopRoutine(target, duration, scale, delay));
        }

        /// <summary>Horizontal shake that decays to rest.</summary>
        public static void Shake(RectTransform target, float duration = 0.3f, float magnitude = 12f)
        {
            if (target == null || ReduceMotion || duration <= 0f || !target.gameObject.activeInHierarchy)
            {
                return;
            }

            UiMotionRunner.For(target).Play(ShakeRoutine(target, duration, magnitude));
        }

        /// <summary>Fades a canvas group to the requested alpha.</summary>
        public static void FadeGroup(RectTransform target, float duration = 0.2f, float targetAlpha = 1f)
        {
            if (target == null)
            {
                return;
            }

            CanvasGroup group = target.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = target.gameObject.AddComponent<CanvasGroup>();
            }

            if (ReduceMotion || duration <= 0f || !target.gameObject.activeInHierarchy)
            {
                group.alpha = Mathf.Clamp01(targetAlpha);
                return;
            }

            UiMotionRunner.For(target).Play(FadeRoutine(group, duration, Mathf.Clamp01(targetAlpha)));
        }

        private static IEnumerator PopInRoutine(RectTransform target, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = t < 0.6f
                    ? Mathf.Lerp(0.85f, 1.05f, t / 0.6f)
                    : Mathf.Lerp(1.05f, 1f, (t - 0.6f) / 0.4f);
                target.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            target.localScale = Vector3.one;
        }

        private static IEnumerator PulseRoutine(RectTransform target, float duration, float scale)
        {
            float elapsed = 0f;
            float peak = Mathf.Max(1f, scale);
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float value = 1f + Mathf.Sin(t * Mathf.PI) * (peak - 1f);
                target.localScale = new Vector3(value, value, 1f);
                yield return null;
            }

            target.localScale = Vector3.one;
        }

        private static IEnumerator PopRoutine(RectTransform target, float duration, float scale, float delay)
        {
            if (delay > 0f)
            {
                yield return new WaitForSecondsRealtime(delay);
            }

            float elapsed = 0f;
            float peak = Mathf.Max(1f, scale);
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float value = 1f + Mathf.Sin(t * Mathf.PI) * (peak - 1f);
                target.localScale = new Vector3(value, value, 1f);
                yield return null;
            }

            target.localScale = Vector3.one;
        }

        private static IEnumerator ShakeRoutine(RectTransform target, float duration, float magnitude)
        {
            Vector2 basePosition = target.anchoredPosition;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float decay = 1f - t;
                float offset = Mathf.Sin(t * Mathf.PI * 8f) * magnitude * decay;
                target.anchoredPosition = basePosition + new Vector2(offset, 0f);
                yield return null;
            }

            target.anchoredPosition = basePosition;
        }

        private static IEnumerator FadeRoutine(CanvasGroup group, float duration, float targetAlpha)
        {
            float start = group.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(start, targetAlpha, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }

            group.alpha = targetAlpha;
        }
    }
}
