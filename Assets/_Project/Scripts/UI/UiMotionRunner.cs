using System.Collections;
using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Runs UIMotion coroutines on the target rect. Added on demand and reused
    /// so repeated pops do not create a new component each time.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiMotionRunner : MonoBehaviour
    {
        public static UiMotionRunner For(RectTransform target)
        {
            UiMotionRunner runner = target.GetComponent<UiMotionRunner>();
            if (runner == null)
            {
                runner = target.gameObject.AddComponent<UiMotionRunner>();
            }

            return runner;
        }

        public void Play(IEnumerator routine)
        {
            if (routine == null || !isActiveAndEnabled)
            {
                return;
            }

            // One motion per rect keeps a rapid coin streak or combo from
            // stacking competing scale routines.
            StopAllCoroutines();
            StartCoroutine(routine);
        }
    }
}
