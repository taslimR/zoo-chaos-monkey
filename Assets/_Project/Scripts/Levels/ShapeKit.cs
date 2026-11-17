using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Cached procedural meshes that give the placeholder kit softer silhouettes
    /// than raw Unity primitives: beveled boxes, lathed vessels, tapered limbs,
    /// smooth spheres and noisy foliage blobs. Everything stays asset-free so the
    /// SRP batcher keeps drawing the zoo in a handful of material groups.
    /// </summary>
    public static class ShapeKit
    {
        private const int BlobSegments = 16;
        private const int BlobRings = 10;
        private const int SphereSegments = 20;
        private const int SphereRings = 12;

        private static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        /// <summary>Adds a beveled box built from a rounded-cube mesh.</summary>
        public static GameObject RoundedBox(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 size,
            Color color,
            float bevel = 0.05f,
            bool collider = true,
            float smoothness = 0.18f,
            float metallic = 0f)
        {
            GameObject go = Create(parent, name, position, Vector3.one);
            go.AddComponent<MeshFilter>().sharedMesh = RoundedBoxMesh(size, bevel);
            AddRenderer(go, color, smoothness, metallic);
            if (collider)
            {
                BoxCollider box = go.AddComponent<BoxCollider>();
                box.size = size;
                box.center = Vector3.zero;
            }

            return go;
        }

        /// <summary>Builds (and caches) a rounded box mesh with the given world size.</summary>
        public static Mesh RoundedBoxMesh(Vector3 size, float bevel = 0.05f)
        {
            size = new Vector3(Mathf.Max(0.002f, size.x), Mathf.Max(0.002f, size.y), Mathf.Max(0.002f, size.z));
            Vector3 half = size * 0.5f;
            float limit = Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.49f;
            bevel = Mathf.Clamp(bevel, 0.0015f, limit);
            // Even subdivisions keep a sample on the flat centre of every face.
            // Without one, a large bevel pulls the whole face inwards and the
            // mesh shrinks below the requested size.
            float bevelRatio = bevel / Mathf.Min(half.x, Mathf.Min(half.y, half.z));
            int divisions = bevelRatio > 0.3f ? 6 : bevelRatio > 0.12f ? 4 : 2;

            string key = $"rbox_{size.x:F3}_{size.y:F3}_{size.z:F3}_{bevel:F3}_{divisions}";
            if (Cache.TryGetValue(key, out Mesh cached) && cached != null)
            {
                return cached;
            }

            Vector3 inner = half - Vector3.one * bevel;
            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<int> triangles = new List<int>();

            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int tangentU = (axis + 1) % 3;
                    int tangentV = (axis + 2) % 3;
                    int start = vertices.Count;

                    for (int iy = 0; iy <= divisions; iy++)
                    {
                        for (int ix = 0; ix <= divisions; ix++)
                        {
                            float u = -1f + 2f * ix / divisions;
                            float v = -1f + 2f * iy / divisions;
                            Vector3 surface = Vector3.zero;
                            surface = SetAxis(surface, axis, sign * GetAxis(half, axis));
                            surface = SetAxis(surface, tangentU, u * GetAxis(half, tangentU));
                            surface = SetAxis(surface, tangentV, v * GetAxis(half, tangentV));

                            Vector3 clamped = new Vector3(
                                Mathf.Clamp(surface.x, -inner.x, inner.x),
                                Mathf.Clamp(surface.y, -inner.y, inner.y),
                                Mathf.Clamp(surface.z, -inner.z, inner.z));
                            Vector3 offset = surface - clamped;
                            if (offset.sqrMagnitude < 1e-8f)
                            {
                                offset = SetAxis(Vector3.zero, axis, sign);
                            }

                            Vector3 normal = offset.normalized;
                            vertices.Add(clamped + normal * bevel);
                            normals.Add(normal);
                        }
                    }

                    for (int iy = 0; iy < divisions; iy++)
                    {
                        for (int ix = 0; ix < divisions; ix++)
                        {
                            int a = start + iy * (divisions + 1) + ix;
                            int b = a + 1;
                            int c = a + divisions + 1;
                            int d = c + 1;
                            triangles.Add(a);
                            triangles.Add(c);
                            triangles.Add(b);
                            triangles.Add(b);
                            triangles.Add(c);
                            triangles.Add(d);
                        }
                    }
                }
            }

            FixWinding(vertices, normals, triangles);
            Mesh mesh = new Mesh { name = key };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            Cache[key] = mesh;
            return mesh;
        }

        /// <summary>Adds a smooth lathed vessel. Profile points run bottom to top as (radius, height).</summary>
        public static GameObject Lathe(
            Transform parent,
            string name,
            Vector3 position,
            Color color,
            Vector2[] profile,
            int segments = 14,
            bool collider = false,
            float smoothness = 0.2f,
            float metallic = 0f)
        {
            GameObject go = Create(parent, name, position, Vector3.one);
            go.AddComponent<MeshFilter>().sharedMesh = LatheMesh(profile, segments);
            AddRenderer(go, color, smoothness, metallic);
            if (collider)
            {
                float height = profile[profile.Length - 1].y - profile[0].y;
                AddCapsuleCollider(go, MaxRadius(profile), height, profile[0].y + height * 0.5f);
            }

            return go;
        }

        /// <summary>Builds (and caches) a lathed mesh from a bottom-to-top profile.</summary>
        public static Mesh LatheMesh(Vector2[] profile, int segments = 14)
        {
            if (profile == null || profile.Length < 2)
            {
                return SphereMesh();
            }

            segments = Mathf.Clamp(segments, 3, 32);
            string key = ProfileKey(profile, segments);
            if (Cache.TryGetValue(key, out Mesh cached) && cached != null)
            {
                return cached;
            }

            int rings = profile.Length;
            List<Vector3> vertices = new List<Vector3>(rings * segments);
            List<Vector3> normals = new List<Vector3>(rings * segments);
            List<int> triangles = new List<int>((rings - 1) * segments * 6);

            for (int i = 0; i < rings; i++)
            {
                Vector2 point = profile[i];
                Vector2 normal = ProfileNormal(profile, i);
                for (int s = 0; s < segments; s++)
                {
                    float angle = s * Mathf.PI * 2f / segments;
                    float cos = Mathf.Cos(angle);
                    float sin = Mathf.Sin(angle);
                    vertices.Add(new Vector3(point.x * cos, point.y, point.x * sin));
                    normals.Add(new Vector3(normal.x * cos, normal.y, normal.x * sin).normalized);
                }
            }

            for (int i = 0; i < rings - 1; i++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    int a = i * segments + s;
                    int b = i * segments + next;
                    int c = (i + 1) * segments + s;
                    int d = (i + 1) * segments + next;
                    triangles.Add(a);
                    triangles.Add(c);
                    triangles.Add(b);
                    triangles.Add(b);
                    triangles.Add(c);
                    triangles.Add(d);
                }
            }

            FixWinding(vertices, normals, triangles);
            Mesh mesh = new Mesh { name = key };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            Cache[key] = mesh;
            return mesh;
        }

        /// <summary>Adds a tapered capsule that hangs down from its pivot.</summary>
        public static GameObject Limb(
            Transform parent,
            string name,
            Vector3 position,
            float length,
            float topRadius,
            float bottomRadius,
            Color color,
            int segments = 10)
        {
            GameObject go = Create(parent, name, position, Vector3.one);
            go.AddComponent<MeshFilter>().sharedMesh = LimbMesh(length, topRadius, bottomRadius, segments);
            AddRenderer(go, color, 0.22f, 0f);
            return go;
        }

        /// <summary>Builds a limb mesh extending from y = 0 down to y = -length.</summary>
        public static Mesh LimbMesh(float length, float topRadius, float bottomRadius, int segments = 10)
        {
            length = Mathf.Max(0.02f, length);
            topRadius = Mathf.Max(0.01f, topRadius);
            bottomRadius = Mathf.Max(0.01f, bottomRadius);
            float caps = topRadius + bottomRadius;
            if (caps > length * 0.94f)
            {
                float scale = length * 0.94f / caps;
                topRadius *= scale;
                bottomRadius *= scale;
            }

            string key = $"limb_{length:F3}_{topRadius:F3}_{bottomRadius:F3}_{segments}";
            if (Cache.TryGetValue(key, out Mesh cached) && cached != null)
            {
                return cached;
            }

            const int capSteps = 3;
            List<Vector2> profile = new List<Vector2>(capSteps * 2 + 4);
            float bottomCenter = -length + bottomRadius;
            for (int i = 0; i <= capSteps; i++)
            {
                float angle = Mathf.Lerp(-Mathf.PI * 0.5f, 0f, i / (float)capSteps);
                profile.Add(new Vector2(bottomRadius * Mathf.Cos(angle), bottomCenter + bottomRadius * Mathf.Sin(angle)));
            }

            float topCenter = -topRadius;
            for (int i = 0; i <= capSteps; i++)
            {
                float angle = Mathf.Lerp(0f, Mathf.PI * 0.5f, i / (float)capSteps);
                profile.Add(new Vector2(topRadius * Mathf.Cos(angle), topCenter + topRadius * Mathf.Sin(angle)));
            }

            Mesh mesh = LatheMesh(profile.ToArray(), segments);
            Cache[key] = mesh;
            return mesh;
        }

        /// <summary>Adds a smooth sphere mesh with a uniform scale.</summary>
        public static GameObject Sphere(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            bool collider = false,
            float smoothness = 0.2f)
        {
            GameObject go = Create(parent, name, position, scale);
            go.AddComponent<MeshFilter>().sharedMesh = SphereMesh();
            AddRenderer(go, color, smoothness, 0f);
            if (collider)
            {
                SphereCollider sphere = go.AddComponent<SphereCollider>();
                sphere.radius = 0.5f;
            }

            return go;
        }

        /// <summary>Builds (and caches) a unit-diameter smooth sphere.</summary>
        public static Mesh SphereMesh()
        {
            const string key = "sphere";
            if (Cache.TryGetValue(key, out Mesh cached) && cached != null)
            {
                return cached;
            }

            Mesh mesh = BuildUvSphere(SphereSegments, SphereRings, false, 0);
            mesh.name = key;
            Cache[key] = mesh;
            return mesh;
        }

        /// <summary>Adds a lumpy foliage blob. Variants keep trees from looking cloned.</summary>
        public static GameObject Blob(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 scale,
            Color color,
            int variant = 0,
            bool collider = false,
            float smoothness = 0.12f)
        {
            GameObject go = Create(parent, name, position, scale);
            go.AddComponent<MeshFilter>().sharedMesh = BlobMesh(variant);
            AddRenderer(go, color, smoothness, 0f);
            if (collider)
            {
                SphereCollider sphere = go.AddComponent<SphereCollider>();
                sphere.radius = 0.5f;
            }

            return go;
        }

        /// <summary>Builds (and caches) a lumpy unit-diameter blob for foliage.</summary>
        public static Mesh BlobMesh(int variant)
        {
            variant = Mathf.Abs(variant) % 5;
            string key = "blob_" + variant;
            if (Cache.TryGetValue(key, out Mesh cached) && cached != null)
            {
                return cached;
            }

            Mesh mesh = BuildUvSphere(BlobSegments, BlobRings, true, variant);
            mesh.name = key;
            Cache[key] = mesh;
            return mesh;
        }

        /// <summary>
        /// Adds a smooth tapered tube through local-space points. This keeps the
        /// monkey's tail one continuous curl instead of a chain of capsule caps.
        /// </summary>
        public static GameObject Tube(
            Transform parent,
            string name,
            Vector3[] points,
            float[] radii,
            Color color,
            int segments = 8,
            bool collider = false)
        {
            GameObject go = Create(parent, name, Vector3.zero, Vector3.one);
            go.AddComponent<MeshFilter>().sharedMesh = TubeMesh(points, radii, segments);
            AddRenderer(go, color, 0.22f, 0f);
            if (collider)
            {
                MeshFilter filter = go.GetComponent<MeshFilter>();
                Bounds bounds = filter.sharedMesh != null ? filter.sharedMesh.bounds : new Bounds();
                BoxCollider box = go.AddComponent<BoxCollider>();
                box.center = bounds.center;
                box.size = bounds.size;
            }

            return go;
        }

        /// <summary>Builds a capped, tapered tube mesh through the supplied points.</summary>
        public static Mesh TubeMesh(Vector3[] points, float[] radii, int segments = 8)
        {
            if (points == null || radii == null || points.Length < 2 || points.Length != radii.Length)
            {
                return SphereMesh();
            }

            segments = Mathf.Clamp(segments, 3, 16);
            int rings = points.Length;
            List<Vector3> vertices = new List<Vector3>(rings * segments + 2);
            List<Vector3> normals = new List<Vector3>(rings * segments + 2);
            List<int> triangles = new List<int>((rings - 1) * segments * 6 + segments * 6);

            Vector3 previousNormal = Vector3.up;
            for (int i = 0; i < rings; i++)
            {
                Vector3 tangent = points[Mathf.Min(rings - 1, i + 1)] - points[Mathf.Max(0, i - 1)];
                if (tangent.sqrMagnitude < 1e-8f)
                {
                    tangent = Vector3.forward;
                }

                tangent.Normalize();
                Vector3 reference = Mathf.Abs(Vector3.Dot(tangent, Vector3.up)) > 0.9f
                    ? Vector3.right
                    : Vector3.up;
                Vector3 normal = Vector3.ProjectOnPlane(reference, tangent);
                if (normal.sqrMagnitude < 1e-6f)
                {
                    normal = Vector3.ProjectOnPlane(previousNormal, tangent);
                }

                if (normal.sqrMagnitude < 1e-6f)
                {
                    normal = Vector3.right;
                }

                normal.Normalize();
                Vector3 binormal = Vector3.Cross(tangent, normal).normalized;
                previousNormal = normal;

                float radius = Mathf.Max(0.001f, radii[i]);
                for (int s = 0; s < segments; s++)
                {
                    float angle = s * Mathf.PI * 2f / segments;
                    Vector3 offset = (normal * Mathf.Cos(angle) + binormal * Mathf.Sin(angle)) * radius;
                    vertices.Add(points[i] + offset);
                    normals.Add(offset.normalized);
                }
            }

            for (int i = 0; i < rings - 1; i++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    int a = i * segments + s;
                    int b = i * segments + next;
                    int c = (i + 1) * segments + s;
                    int d = (i + 1) * segments + next;
                    triangles.Add(a);
                    triangles.Add(c);
                    triangles.Add(b);
                    triangles.Add(b);
                    triangles.Add(c);
                    triangles.Add(d);
                }
            }

            int startCenter = vertices.Count;
            Vector3 startTangent = points[1] - points[0];
            startTangent = startTangent.sqrMagnitude > 1e-8f ? startTangent.normalized : Vector3.back;
            vertices.Add(points[0]);
            normals.Add(-startTangent);
            for (int s = 0; s < segments; s++)
            {
                int next = (s + 1) % segments;
                triangles.Add(startCenter);
                triangles.Add(s);
                triangles.Add(next);
            }

            int endCenter = vertices.Count;
            Vector3 endTangent = points[rings - 1] - points[rings - 2];
            endTangent = endTangent.sqrMagnitude > 1e-8f ? endTangent.normalized : Vector3.forward;
            vertices.Add(points[rings - 1]);
            normals.Add(endTangent);
            int lastRing = (rings - 1) * segments;
            for (int s = 0; s < segments; s++)
            {
                int next = (s + 1) % segments;
                triangles.Add(endCenter);
                triangles.Add(lastRing + next);
                triangles.Add(lastRing + s);
            }

            FixWinding(vertices, normals, triangles);
            Mesh mesh = new Mesh { name = "tube_" + rings + "_" + segments };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Adds a closed cone, handy for hats, canopies and roofs.</summary>
        public static GameObject Cone(
            Transform parent,
            string name,
            Vector3 position,
            float radius,
            float height,
            Color color,
            int segments = 12,
            bool collider = false,
            float smoothness = 0.2f)
        {
            Vector2[] profile =
            {
                new Vector2(0f, 0f),
                new Vector2(radius, 0f),
                new Vector2(radius, height * 0.08f),
                new Vector2(radius * 0.5f, height * 0.56f),
                new Vector2(0f, height)
            };
            return Lathe(parent, name, position, color, profile, segments, collider, smoothness);
        }

        /// <summary>Adds a flat disc (a very short lathed cylinder).</summary>
        public static GameObject Disc(
            Transform parent,
            string name,
            Vector3 position,
            float radius,
            float thickness,
            Color color,
            int segments = 18,
            bool collider = false,
            float smoothness = 0.28f,
            float metallic = 0f)
        {
            float half = Mathf.Max(0.002f, thickness * 0.5f);
            Vector2[] profile =
            {
                new Vector2(0f, -half),
                new Vector2(radius * 0.92f, -half),
                new Vector2(radius, -half * 0.4f),
                new Vector2(radius, half * 0.4f),
                new Vector2(radius * 0.92f, half),
                new Vector2(0f, half)
            };
            return Lathe(parent, name, position, color, profile, segments, collider, smoothness, metallic);
        }

        /// <summary>Adds a capsule collider sized in local units.</summary>
        public static CapsuleCollider AddCapsuleCollider(GameObject go, float radius, float height, float centerY = 0f)
        {
            CapsuleCollider capsule = go.AddComponent<CapsuleCollider>();
            capsule.radius = Mathf.Max(0.01f, radius);
            capsule.height = Mathf.Max(capsule.radius * 2f, height);
            capsule.center = new Vector3(0f, centerY, 0f);
            return capsule;
        }

        /// <summary>Adds a box collider sized in local units.</summary>
        public static BoxCollider AddBoxCollider(GameObject go, Vector3 size, Vector3 center)
        {
            BoxCollider box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(Mathf.Max(0.01f, size.x), Mathf.Max(0.01f, size.y), Mathf.Max(0.01f, size.z));
            box.center = center;
            return box;
        }

        private static GameObject Create(Transform parent, string name, Vector3 position, Vector3 scale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = scale;
            return go;
        }

        private static void AddRenderer(GameObject go, Color color, float smoothness, float metallic)
        {
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = MaterialLibrary.Instance.Get(color, smoothness, metallic);
        }

        private static Mesh BuildUvSphere(int segments, int rings, bool lumpy, int variant)
        {
            List<Vector3> vertices = new List<Vector3>((rings + 1) * segments);
            List<Vector3> normals = new List<Vector3>((rings + 1) * segments);
            List<int> triangles = new List<int>(rings * segments * 6);

            for (int r = 0; r <= rings; r++)
            {
                float v = r / (float)rings;
                float phi = v * Mathf.PI;
                float y = Mathf.Cos(phi) * 0.5f;
                float ringRadius = Mathf.Sin(phi) * 0.5f;

                for (int s = 0; s < segments; s++)
                {
                    float theta = s * Mathf.PI * 2f / segments;
                    Vector3 point = new Vector3(Mathf.Cos(theta) * ringRadius, y, Mathf.Sin(theta) * ringRadius);
                    if (lumpy)
                    {
                        float wobble = 1f
                                       + 0.13f * Mathf.Sin(theta * 3f + variant * 1.7f) * Mathf.Cos(phi * 4f + variant)
                                       + 0.05f * Mathf.Cos(theta * 5f + variant * 2.3f);
                        point *= wobble;
                    }

                    vertices.Add(point);
                    normals.Add(point.sqrMagnitude < 1e-8f ? Vector3.up : point.normalized);
                }
            }

            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    int a = r * segments + s;
                    int b = r * segments + next;
                    int c = (r + 1) * segments + s;
                    int d = (r + 1) * segments + next;
                    triangles.Add(a);
                    triangles.Add(c);
                    triangles.Add(b);
                    triangles.Add(b);
                    triangles.Add(c);
                    triangles.Add(d);
                }
            }

            FixWinding(vertices, normals, triangles);
            Mesh mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Vector2 ProfileNormal(Vector2[] profile, int index)
        {
            Vector2 previous = profile[Mathf.Max(0, index - 1)];
            Vector2 next = profile[Mathf.Min(profile.Length - 1, index + 1)];
            Vector2 tangent = next - previous;
            Vector2 normal = new Vector2(tangent.y, -tangent.x);
            return normal.sqrMagnitude < 1e-8f ? Vector2.up : normal.normalized;
        }

        private static float MaxRadius(Vector2[] profile)
        {
            float radius = 0f;
            for (int i = 0; i < profile.Length; i++)
            {
                radius = Mathf.Max(radius, profile[i].x);
            }

            return radius;
        }

        private static string ProfileKey(Vector2[] profile, int segments)
        {
            StringBuilder builder = new StringBuilder("lathe_");
            builder.Append(segments);
            for (int i = 0; i < profile.Length; i++)
            {
                builder.Append('_').Append(profile[i].x.ToString("F3"));
                builder.Append(':').Append(profile[i].y.ToString("F3"));
            }

            return builder.ToString();
        }

        private static void FixWinding(List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            for (int i = 0; i < triangles.Count; i += 3)
            {
                int a = triangles[i];
                int b = triangles[i + 1];
                int c = triangles[i + 2];
                Vector3 normal = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
                if (normal.sqrMagnitude < 1e-12f)
                {
                    continue;
                }

                Vector3 outward = normals[a] + normals[b] + normals[c];
                if (Vector3.Dot(normal, outward) < 0f)
                {
                    triangles[i + 1] = c;
                    triangles[i + 2] = b;
                }
            }
        }

        private static float GetAxis(Vector3 value, int axis)
        {
            return axis == 0 ? value.x : axis == 1 ? value.y : value.z;
        }

        private static Vector3 SetAxis(Vector3 value, int axis, float component)
        {
            if (axis == 0)
            {
                value.x = component;
            }
            else if (axis == 1)
            {
                value.y = component;
            }
            else
            {
                value.z = component;
            }

            return value;
        }
    }
}
