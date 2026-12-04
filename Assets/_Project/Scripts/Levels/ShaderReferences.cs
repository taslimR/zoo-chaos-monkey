using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Serialized handles for every shader the procedural art uses.
    ///
    /// <para>
    /// Shader.Find only works in a player when the shader survived stripping.
    /// Nothing in a build references URP/Lit or URP/Unlit because all materials
    /// are created at runtime, so the shaders were stripped and the whole menu
    /// failed to build. Keeping this asset in Resources makes the build keep the
    /// shaders and their variants, and gives runtime code a direct reference.
    /// </para>
    /// </summary>
    [CreateAssetMenu(menuName = "Monkey Prank/Shader References", fileName = "ShaderReferences")]
    public sealed class ShaderReferences : ScriptableObject
    {
        /// <summary>Resources path without the extension.</summary>
        public const string ResourcesPath = "ZooChaos/ShaderReferences";

        [Tooltip("Lit shader for props, characters, and the ground.")]
        public Shader lit;

        [Tooltip("Unlit shader for flat UI-ish art in the world.")]
        public Shader unlit;

        [Tooltip("Transparent shader for effect puddles, vision cones, and fades.")]
        public Shader transparent;

        [Tooltip("Particle shader for burst effects.")]
        public Shader particle;

        [Tooltip("Template material (URP/Lit) kept in Resources so its variants survive the build.")]
        public Material litTemplate;

        [Tooltip("Template material (URP/Lit with emission enabled) for glowing props and coins.")]
        public Material emissiveTemplate;

        [Tooltip("Template material (URP/Unlit) kept in Resources.")]
        public Material unlitTemplate;

        [Tooltip("Template material (Sprites/Default) for transparent effects.")]
        public Material transparentTemplate;

        [Tooltip("Template material (URP Particles/Unlit) for burst effects.")]
        public Material particleTemplate;

        private static ShaderReferences _cached;

        /// <summary>True when every required shader reference is assigned.</summary>
        public bool HasShaders => lit != null && unlit != null && transparent != null && particle != null;

        /// <summary>True when every template material is assigned.</summary>
        public bool HasTemplates =>
            litTemplate != null && emissiveTemplate != null && unlitTemplate != null &&
            transparentTemplate != null && particleTemplate != null;

        /// <summary>True when the asset can drive materials in a player build.</summary>
        public bool IsComplete => HasShaders && HasTemplates;

        /// <summary>
        /// Loads the shader table from Resources. Returns null (and logs) when the
        /// asset is missing so callers can fall back to Shader.Find.
        /// </summary>
        public static ShaderReferences Load()
        {
            if (_cached != null)
            {
                return _cached;
            }

            _cached = Resources.Load<ShaderReferences>(ResourcesPath);
            if (_cached == null)
            {
                Debug.LogWarning(
                    "ZooChaos: Resources/" + ResourcesPath + ".asset is missing. " +
                    "Run Tools/Monkey Prank/Build All so player builds keep the URP shaders.");
            }

            return _cached;
        }

        /// <summary>Clears the cached table. Used by tests and after rebuilding assets.</summary>
        public static void ResetCache()
        {
            _cached = null;
        }
    }
}
