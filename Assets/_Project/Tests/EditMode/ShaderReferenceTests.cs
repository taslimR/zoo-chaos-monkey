using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the release-only failure where runtime-created materials were fine
    /// in the Editor but the URP shaders were stripped from the player build.
    /// </summary>
    public sealed class ShaderReferenceTests
    {
        private const string ReferencesPath = "Assets/_Project/Resources/ZooChaos/ShaderReferences.asset";

        [Test]
        public void ShaderReferencesAssetExistsAndAssignsEverySlot()
        {
            ShaderReferences references = AssetDatabase.LoadAssetAtPath<ShaderReferences>(ReferencesPath);

            Assert.IsNotNull(references, "Run Tools/Monkey Prank/Build All to regenerate ShaderReferences.");
            Assert.IsNotNull(references.lit, "lit shader is not assigned");
            Assert.IsNotNull(references.unlit, "unlit shader is not assigned");
            Assert.IsNotNull(references.transparent, "transparent shader is not assigned");
            Assert.IsNotNull(references.particle, "particle shader is not assigned");
            Assert.IsNotNull(references.litTemplate, "lit template material is not assigned");
            Assert.IsNotNull(references.emissiveTemplate, "emissive template material is not assigned");
            Assert.IsNotNull(references.unlitTemplate, "unlit template material is not assigned");
            Assert.IsNotNull(references.transparentTemplate, "transparent template material is not assigned");
            Assert.IsNotNull(references.particleTemplate, "particle template material is not assigned");
            Assert.AreEqual("Universal Render Pipeline/Lit", references.lit.name);
            Assert.AreEqual("Universal Render Pipeline/Unlit", references.unlit.name);
            Assert.IsTrue(references.emissiveTemplate.IsKeywordEnabled("_EMISSION"),
                "emissive template must keep the emission variant in the build");
        }

        [Test]
        public void MaterialLibraryResolvesUsableShadersAndBuildsMaterials()
        {
            MaterialLibrary.ResetCache();

            Material lit = MaterialLibrary.Instance.Get(new Color(0.8f, 0.4f, 0.2f));
            Material transparent = MaterialLibrary.Instance.GetTransparent(new Color(1f, 1f, 1f, 0.4f));

            Assert.IsTrue(MaterialLibrary.Instance.HasUsableShaders,
                "MaterialLibrary fell back to the internal error shader.");
            Assert.IsNotNull(lit);
            Assert.IsNotNull(lit.shader);
            Assert.AreEqual("Universal Render Pipeline/Lit", lit.shader.name);
            Assert.IsNotNull(transparent);
            Assert.GreaterOrEqual(transparent.renderQueue, 3000);

            MaterialLibrary.ResetCache();
        }
    }
}
