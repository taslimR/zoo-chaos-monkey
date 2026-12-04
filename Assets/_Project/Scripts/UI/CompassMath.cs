using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>Pure bearing maths for the Golden Banana compass chip.</summary>
    public static class CompassMath
    {
        /// <summary>
        /// Signed angle from <paramref name="forward"/> to <paramref name="to"/>
        /// around the world up axis. Positive means the target is to the right.
        /// Both vectors are flattened onto the XZ plane; zero-length input is 0.
        /// </summary>
        public static float BearingDegrees(Vector3 forward, Vector3 to)
        {
            forward.y = 0f;
            to.y = 0f;

            if (forward.sqrMagnitude < 0.0001f || to.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            return Vector3.SignedAngle(forward, to, Vector3.up);
        }

        /// <summary>
        /// Compass label for a distance. Inside three metres the player should
        /// look around rather than chase a number.
        /// </summary>
        public static string FormatDistance(float meters)
        {
            return meters <= 3f ? "RIGHT HERE" : $"{Mathf.RoundToInt(meters)}m";
        }
    }
}
