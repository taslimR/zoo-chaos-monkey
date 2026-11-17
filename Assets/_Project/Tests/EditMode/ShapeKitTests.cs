using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Tests.EditMode
{
    public sealed class ShapeKitTests
    {
        [Test]
        public void RoundedBoxMeshMatchesRequestedSize()
        {
            Mesh mesh = ShapeKit.RoundedBoxMesh(new Vector3(2f, 1f, 3f), 0.08f);
            Bounds bounds = mesh.bounds;
            Assert.AreEqual(2f, bounds.size.x, 0.001f);
            Assert.AreEqual(1f, bounds.size.y, 0.001f);
            Assert.AreEqual(3f, bounds.size.z, 0.001f);
            Assert.AreEqual(0f, bounds.center.magnitude, 0.001f);
        }

        [Test]
        public void RoundedBoxClampsOversizedBevel()
        {
            Mesh mesh = ShapeKit.RoundedBoxMesh(new Vector3(1f, 1f, 1f), 4f);
            Assert.AreEqual(1f, mesh.bounds.size.x, 0.001f);
            Assert.Greater(mesh.vertexCount, 0);
        }

        [Test]
        public void RoundedBoxCachesBySizeAndBevel()
        {
            Vector3 size = new Vector3(1.25f, 0.5f, 0.75f);
            Mesh first = ShapeKit.RoundedBoxMesh(size, 0.04f);
            Mesh second = ShapeKit.RoundedBoxMesh(size, 0.04f);
            Assert.AreSame(first, second);

            Mesh different = ShapeKit.RoundedBoxMesh(size, 0.1f);
            Assert.AreNotSame(first, different);
        }

        [Test]
        public void CachedMeshIsRebuiltAfterDestruction()
        {
            Vector3 size = new Vector3(0.4f, 0.4f, 0.4f);
            Mesh first = ShapeKit.RoundedBoxMesh(size, 0.02f);
            Object.DestroyImmediate(first);

            Mesh rebuilt = ShapeKit.RoundedBoxMesh(size, 0.02f);
            Assert.IsNotNull(rebuilt);
            Assert.AreEqual(size.x, rebuilt.bounds.size.x, 0.001f);
        }

        [Test]
        public void LatheMeshHonoursProfileHeightAndRadius()
        {
            Vector2[] profile =
            {
                new Vector2(0f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.25f, 2f),
                new Vector2(0f, 2f)
            };

            Mesh mesh = ShapeKit.LatheMesh(profile, 12);
            Bounds bounds = mesh.bounds;
            Assert.AreEqual(2f, bounds.size.y, 0.001f);
            Assert.AreEqual(0f, bounds.min.y, 0.001f);
            Assert.AreEqual(1f, bounds.size.x, 0.01f);
            Assert.AreEqual(0, mesh.triangles.Length % 3);
        }

        [Test]
        public void LatheMeshFallsBackForMissingProfile()
        {
            Mesh mesh = ShapeKit.LatheMesh(null, 12);
            Assert.IsNotNull(mesh);
            Assert.Greater(mesh.vertexCount, 0);
        }

        [Test]
        public void SphereMeshIsUnitDiameter()
        {
            Mesh mesh = ShapeKit.SphereMesh();
            Assert.AreEqual(1f, mesh.bounds.size.x, 0.001f);
            Assert.AreEqual(1f, mesh.bounds.size.y, 0.001f);
            Assert.AreEqual(1f, mesh.bounds.size.z, 0.001f);
        }

        [Test]
        public void SphereNormalsPointOutward()
        {
            Mesh mesh = ShapeKit.SphereMesh();
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            Assert.AreEqual(vertices.Length, normals.Length);

            for (int i = 0; i < vertices.Length; i++)
            {
                Assert.Greater(Vector3.Dot(normals[i], vertices[i].normalized), 0.2f);
            }
        }

        [Test]
        public void SphereTrianglesUseOutwardWinding()
        {
            Mesh mesh = ShapeKit.SphereMesh();
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 a = vertices[triangles[i]];
                Vector3 b = vertices[triangles[i + 1]];
                Vector3 c = vertices[triangles[i + 2]];
                Vector3 centroid = (a + b + c) / 3f;
                Vector3 normal = Vector3.Cross(b - a, c - a);
                if (normal.sqrMagnitude < 1e-10f)
                {
                    continue;
                }

                Assert.Greater(Vector3.Dot(normal, centroid), 0f);
            }
        }

        [Test]
        public void BlobVariantsDifferAndStayRoughlyUnitSized()
        {
            Mesh first = ShapeKit.BlobMesh(0);
            Mesh same = ShapeKit.BlobMesh(0);
            Mesh other = ShapeKit.BlobMesh(1);

            Assert.AreSame(first, same);
            Assert.AreNotSame(first, other);
            Assert.Greater(first.bounds.size.x, 0.7f);
            Assert.Less(first.bounds.size.x, 1.35f);
        }

        [Test]
        public void BlobVariantWrapsToValidRange()
        {
            Mesh wrapped = ShapeKit.BlobMesh(7);
            Mesh expected = ShapeKit.BlobMesh(2);
            Assert.AreSame(expected, wrapped);
        }

        [Test]
        public void LimbMeshHangsDownFromPivot()
        {
            Mesh mesh = ShapeKit.LimbMesh(1.2f, 0.15f, 0.1f, 9);
            Assert.AreEqual(0f, mesh.bounds.max.y, 0.02f);
            Assert.AreEqual(-1.2f, mesh.bounds.min.y, 0.02f);
            Assert.AreEqual(0.3f, mesh.bounds.size.x, 0.02f);
        }

        [Test]
        public void LimbMeshKeepsCapsInsideShortLength()
        {
            Mesh mesh = ShapeKit.LimbMesh(0.1f, 0.4f, 0.4f, 8);
            Assert.LessOrEqual(mesh.bounds.size.y, 0.11f);
            Assert.Greater(mesh.vertexCount, 0);
        }
    }
}
