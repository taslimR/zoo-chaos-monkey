using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.AI
{
    /// <summary>
    /// Vision geometry and an optional translucent cone. The math is static so
    /// EditMode tests can validate range, angle, and line-of-sight rules.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VisionCone : MonoBehaviour
    {
        /// <summary>True when the target is inside the flat range and field-of-view wedge.</summary>
        public static bool InView(
            Vector3 origin,
            Vector3 forward,
            Vector3 target,
            float range,
            float angleDegrees,
            float heightTolerance = 3.2f)
        {
            Vector3 toTarget = target - origin;
            if (Mathf.Abs(toTarget.y) > heightTolerance)
            {
                return false;
            }

            toTarget.y = 0f;
            float sqrDistance = toTarget.sqrMagnitude;
            if (sqrDistance > range * range)
            {
                return false;
            }

            if (sqrDistance < 0.0001f)
            {
                return true;
            }

            Vector3 flatForward = forward;
            flatForward.y = 0f;
            if (flatForward.sqrMagnitude < 0.0001f)
            {
                return true;
            }

            float angle = Vector3.Angle(flatForward.normalized, toTarget);
            return angle <= angleDegrees * 0.5f;
        }

        /// <summary>Line-of-sight test. Obstacle mask should exclude the NPC and player layers.</summary>
        public static bool HasLineOfSight(Vector3 origin, Vector3 target, int obstacleMask)
        {
            return !Physics.Linecast(origin, target, obstacleMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Builds the optional cone visual used by keepers on high quality.</summary>
        public void Build(float range, float angleDegrees, Color color)
        {
            const int segments = 18;
            float half = angleDegrees * 0.5f;

            Vector3[] vertices = new Vector3[segments + 2];
            int[] triangles = new int[segments * 3];
            vertices[0] = Vector3.zero;

            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.Lerp(-half, half, i / (float)segments) * Mathf.Deg2Rad;
                vertices[i + 1] = new Vector3(Mathf.Sin(angle) * range, 0f, Mathf.Cos(angle) * range);
            }

            for (int i = 0; i < segments; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }

            Mesh mesh = new Mesh { name = "VisionCone" };
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();

            GameObject visual = new GameObject("VisionConeVisual");
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, 1.55f, 0.2f);
            MeshFilter filter = visual.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = visual.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(color);
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
