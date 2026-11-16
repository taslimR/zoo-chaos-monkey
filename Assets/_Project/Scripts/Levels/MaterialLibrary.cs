using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Shared material cache. Reusing a handful of tinted URP materials keeps the
    /// SRP batcher effective and avoids a material allocation per prop.
    /// </summary>
    public sealed class MaterialLibrary
    {
        private static MaterialLibrary _instance;

        public static MaterialLibrary Instance => _instance ?? (_instance = new MaterialLibrary());

        private readonly Dictionary<string, Material> _cache = new Dictionary<string, Material>();
        private readonly Shader _lit;
        private readonly Shader _unlit;
        private readonly Shader _transparent;
        private readonly Shader _particle;

        private MaterialLibrary()
        {
            _lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            _unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            _transparent = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit");
            _particle = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                        ?? Shader.Find("Particles/Standard Unlit")
                        ?? _transparent;
        }

        public Material Get(Color color, float smoothness = 0.18f, float metallic = 0f)
        {
            string key = $"lit_{ColorUtility.ToHtmlStringRGBA(color)}_{smoothness:F2}_{metallic:F2}";
            if (_cache.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Material material = new Material(_lit) { name = key, enableInstancing = true };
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

            Material material = new Material(_lit) { name = key, enableInstancing = true };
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

            Material material = new Material(_transparent) { name = key };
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

            Material material = new Material(_particle) { name = key };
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

            Material material = new Material(_unlit) { name = key };
            ApplyColor(material, color);
            _cache[key] = material;
            return material;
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
