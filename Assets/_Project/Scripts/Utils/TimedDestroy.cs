using UnityEngine;

namespace ZooChaos.Utils
{
    /// <summary>Destroys temporary VFX and debris after a fixed lifetime.</summary>
    public sealed class TimedDestroy : MonoBehaviour
    {
        public float seconds = 2f;

        private void Start()
        {
            Destroy(gameObject, seconds);
        }
    }
}
