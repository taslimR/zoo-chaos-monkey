using UnityEngine;
using ZooChaos.AI;

namespace ZooChaos.UI
{
    /// <summary>
    /// Pure placement maths for keeper threat indicators. Keeping the edge
    /// projection out of HudController makes the screen-edge behaviour testable.
    /// </summary>
    public static class ThreatIndicatorMath
    {
        /// <summary>
        /// True when a keeper is suspicious enough to warrant a HUD cue. The
        /// 0.2 threshold catches suspicion before the AI enters Suspicious.
        /// </summary>
        public static bool ShouldShow(NpcState state, float suspicion)
        {
            return state == NpcState.Chase ||
                   state == NpcState.Suspicious ||
                   suspicion >= 0.2f;
        }

        /// <summary>
        /// Keeps a target point inside <paramref name="rect"/>. When the point is
        /// outside, the result is the nearest rect-edge intersection and
        /// <paramref name="angleDegrees"/> points an up-facing arrow at it.
        /// </summary>
        public static Vector2 ClampToRect(
            Vector2 point,
            Rect rect,
            out bool onScreen,
            out float angleDegrees)
        {
            onScreen = rect.Contains(point);
            if (onScreen)
            {
                angleDegrees = 0f;
                return point;
            }

            Vector2 center = rect.center;
            Vector2 direction = point - center;
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = Vector2.up;
            }

            float tx = float.PositiveInfinity;
            if (direction.x > 0f)
            {
                tx = (rect.xMax - center.x) / direction.x;
            }
            else if (direction.x < 0f)
            {
                tx = (rect.xMin - center.x) / direction.x;
            }

            float ty = float.PositiveInfinity;
            if (direction.y > 0f)
            {
                ty = (rect.yMax - center.y) / direction.y;
            }
            else if (direction.y < 0f)
            {
                ty = (rect.yMin - center.y) / direction.y;
            }

            float t = Mathf.Min(tx, ty);
            if (float.IsInfinity(t) || float.IsNaN(t))
            {
                t = 0f;
            }

            angleDegrees = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            return center + direction * t;
        }
    }
}
