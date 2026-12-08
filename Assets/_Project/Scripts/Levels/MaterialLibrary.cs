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

        private static Texture2D _particleDot;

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
            ApplyParticleLook(material, ParticleDot());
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

        /// <summary>
        /// Turns the URP particle template into a soft alpha-blended billboard.
        /// The template ships opaque, so without this the radial texture's alpha
        /// is ignored and every sparkle reads as a hard square.
        /// </summary>
        private static void ApplyParticleLook(Material material, Texture2D dot)
        {
            if (dot != null)
            {
                if (material.HasProperty("_BaseMap"))
                {
                    material.SetTexture("_BaseMap", dot);
                }

                if (material.HasProperty("_MainTex"))
                {
                    material.SetTexture("_MainTex", dot);
                }
            }

            material.SetOverrideTag("RenderType", "Transparent");
            if (material.HasProperty("_Surface"))
            {
                material.SetFloat("_Surface", 1f);
            }

            if (material.HasProperty("_Blend"))
            {
                material.SetFloat("_Blend", 0f);
            }

            if (material.HasProperty("_SrcBlend"))
            {
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            }

            if (material.HasProperty("_DstBlend"))
            {
                material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            }

            if (material.HasProperty("_ZWrite"))
            {
                material.SetFloat("_ZWrite", 0f);
            }

            if (material.HasProperty("_AlphaClip"))
            {
                material.SetFloat("_AlphaClip", 0f);
            }

            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHATEST_ON");
            material.renderQueue = 3000;
        }

        /// <summary>
        /// Builds one tiny radial alpha texture reused by every particle material.
        /// A soft dot hides the quad edges of sparkles, dust, and splashes at the
        /// low particle sizes the game uses.
        /// </summary>
        private static Texture2D ParticleDot()
        {
            if (_particleDot != null)
            {
                return _particleDot;
            }

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "ZooChaosParticleDot",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave
            };

            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - distance);
                    alpha = alpha * alpha * (3f - 2f * alpha);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            _particleDot = texture;
            return texture;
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
