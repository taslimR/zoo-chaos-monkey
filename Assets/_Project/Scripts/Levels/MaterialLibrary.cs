using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Shared material cache. Reusing a handful of tinted URP materials keeps the
    /// SRP batcher effective and avoids a material allocation per prop.
    ///
    /// <para>
    /// Shaders are resolved from <see cref="ShaderReferences"/> first. The runtime
    /// Shader.Find chain is only a fallback, because shaders that no build asset
    /// references are stripped and Shader.Find returns null in a player build.
    /// </para>
    /// </summary>
    public sealed class MaterialLibrary
    {
        private static MaterialLibrary _instance;
        private static bool _loggedMissingShaders;

        public static MaterialLibrary Instance => _instance ?? (_instance = new MaterialLibrary());

        /// <summary>Drops the cached materials so the next access re-resolves shaders.</summary>
        public static void ResetCache()
        {
            _instance = null;
            _loggedMissingShaders = false;
            ShaderReferences.ResetCache();
        }

        private readonly Dictionary<string, Material> _cache = new Dictionary<string, Material>();
        private readonly Shader _lit;
        private readonly Shader _unlit;
        private readonly Shader _transparent;
        private readonly Shader _particle;
        private readonly Material _litTemplate;
        private readonly Material _emissiveTemplate;
        private readonly Material _unlitTemplate;
        private readonly Material _transparentTemplate;
        private readonly Material _particleTemplate;

        private MaterialLibrary()
        {
            ShaderReferences references = ShaderReferences.Load();

            _lit = Resolve(references != null ? references.lit : null,
                "Universal Render Pipeline/Lit",
                "Universal Render Pipeline/Simple Lit",
                "Standard");
            _unlit = Resolve(references != null ? references.unlit : null,
                "Universal Render Pipeline/Unlit",
                "Unlit/Color",
                "Sprites/Default");
            _transparent = Resolve(references != null ? references.transparent : null,
                "Sprites/Default",
                "Universal Render Pipeline/Unlit");
            _particle = Resolve(references != null ? references.particle : null,
                "Universal Render Pipeline/Particles/Unlit",
                "Particles/Standard Unlit",
                "Universal Render Pipeline/Unlit");

            _litTemplate = references != null ? references.litTemplate : null;
            _emissiveTemplate = references != null ? references.emissiveTemplate : null;
            _unlitTemplate = references != null ? references.unlitTemplate : null;
            _transparentTemplate = references != null ? references.transparentTemplate : null;
            _particleTemplate = references != null ? references.particleTemplate : null;

            if (references == null || !references.HasShaders)
            {
                LogMissingShadersOnce();
            }
        }

        /// <summary>True when a real lit shader (not the internal error shader) was found.</summary>
        public bool HasUsableShaders => _lit != null && _lit.name != "Hidden/InternalErrorShader";

        public Material Get(Color color, float smoothness = 0.18f, float metallic = 0f)
        {
            string key = $"lit_{ColorUtility.ToHtmlStringRGBA(color)}_{smoothness:F2}_{metallic:F2}";
            if (_cache.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Material material = Create(_litTemplate, _lit, key);
            if (material == null)
            {
                return null;
            }

            ApplyColor(material, color);
            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (material.HasProperty("_Glossiness"))
            {
                material.SetFloat("_Glossiness", smoothness);
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            _cache[key] = material;
            return material;
        }

        public Material GetEmissive(Color color, float intensity = 1.1f)
        {
            string key = $"em_{ColorUtility.ToHtmlStringRGBA(color)}_{intensity:F2}";
            if (_cache.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Material material = Create(_emissiveTemplate, _lit, key);
            if (material == null)
            {
                return null;
            }

            ApplyColor(material, color);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * intensity);
            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", 0.4f);
            }

            _cache[key] = material;
            return material;
        }

        public Material GetTransparent(Color color)
        {
            string key = $"tr_{ColorUtility.ToHtmlStringRGBA(color)}";
            if (_cache.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Material material = Create(_transparentTemplate, _transparent, key);
            if (material == null)
            {
                return null;
            }

            ApplyColor(material, color);
            material.renderQueue = 3000;
            _cache[key] = material;
            return material;
        }

        public Material GetParticle(Color color)
        {
            string key = $"fx_{ColorUtility.ToHtmlStringRGBA(color)}";
            if (_cache.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Material material = Create(_particleTemplate, _particle, key);
            if (material == null)
            {
                return null;
            }

            ApplyColor(material, color);
            _cache[key] = material;
            return material;
        }

        public Material GetUnlit(Color color)
        {
            string key = $"un_{ColorUtility.ToHtmlStringRGBA(color)}";
            if (_cache.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Material material = Create(_unlitTemplate, _unlit, key);
            if (material == null)
            {
                return null;
            }

            ApplyColor(material, color);
            _cache[key] = material;
            return material;
        }

        /// <summary>
        /// Clones the serialized template when available so the player uses exactly
        /// the shader variants that were kept in the build. Falls back to a fresh
        /// material and, if no shader exists at all, a null return keeps the
        /// renderer's default material instead of aborting construction.
        /// </summary>
        private static Material Create(Material template, Shader shader, string name)
        {
            if (template != null)
            {
                return new Material(template) { name = name, enableInstancing = true };
            }

            if (shader == null)
            {
                LogMissingShadersOnce();
                return null;
            }

            return new Material(shader) { name = name, enableInstancing = true };
        }

        /// <summary>
        /// First the serialized reference, then Shader.Find for shaders that still
        /// exist in the player, then the always-present internal error shader so
        /// construction keeps going instead of aborting the whole menu.
        /// </summary>
        private static Shader Resolve(Shader preferred, params string[] fallbackNames)
        {
            if (preferred != null)
            {
                return preferred;
            }

            foreach (string name in fallbackNames)
            {
                Shader shader = Shader.Find(name);
                if (shader != null)
                {
                    return shader;
                }
            }

            return Shader.Find("Hidden/InternalErrorShader");
        }

        private static void LogMissingShadersOnce()
        {
            if (_loggedMissingShaders)
            {
                return;
            }

            _loggedMissingShaders = true;
            Debug.LogError(
                "ZooChaos: one or more art shaders are missing from this player build. " +
                "Props may render pink or untextured. Run Tools/Monkey Prank/Build All and rebuild " +
                "so Resources/ZooChaos/ShaderReferences.asset includes URP/Lit and URP/Unlit.");
        }

        private static void ApplyColor(Material material, Color color)
        {
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
        }
    }
}
