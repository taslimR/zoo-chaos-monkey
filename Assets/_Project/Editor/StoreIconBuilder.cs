using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// Applies the authored launcher art to every Android icon slot: legacy,
    /// round, and the two-layer adaptive icon used by Android 8+ launchers.
    /// The PNGs sit outside Resources: PlayerSettings references them for the
    /// launcher, but they must not be bundled again as runtime textures.
    /// </summary>
    public static class StoreIconBuilder
    {
        public const string IconFolder = "Assets/_Project/StoreIcons";
        private const string LegacyPattern = "Icon_Legacy_{0}.png";
        private const string RoundPattern = "Icon_Round_{0}.png";
        private const string AdaptiveBackgroundPattern = "Icon_Adaptive_Background_{0}.png";
        private const string AdaptiveForegroundPattern = "Icon_Adaptive_Foreground_{0}.png";

        [MenuItem("Tools/Monkey Prank/Apply Store Icons", priority = 43)]
        public static void ApplyAndroidIcons()
        {
            EnsureImportSettings();
            ApplySingleLayer(FindKind("Legacy"), LegacyPattern);
            ApplySingleLayer(FindKind("Round"), RoundPattern);
            ApplyAdaptive();
            AssetDatabase.SaveAssets();
            Debug.Log("ZooChaos: Android launcher icons applied (legacy, round, adaptive).");
        }

        /// <summary>True when every Android icon slot has a texture for every layer.</summary>
        public static bool HasAndroidIcons()
        {
            return HasTextures(FindKind("Legacy"), 1) &&
                   HasTextures(FindKind("Round"), 1) &&
                   HasTextures(FindKind("Adaptive"), 2);
        }

        /// <summary>
        /// Resolves a supported Android icon kind by its display prefix. Unity
        /// exposes the kinds as instances rather than public static fields.
        /// </summary>
        private static PlatformIconKind FindKind(string prefix)
        {
            PlatformIconKind[] kinds = PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android);
            for (int i = 0; i < kinds.Length; i++)
            {
                if (kinds[i].ToString().StartsWith(prefix, System.StringComparison.Ordinal))
                {
                    return kinds[i];
                }
            }

            throw new System.InvalidOperationException(
                $"Android icon kind '{prefix}' is not supported by this Unity version.");
        }

        private static void ApplySingleLayer(PlatformIconKind kind, string pattern)
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            for (int i = 0; i < icons.Length; i++)
            {
                Texture2D texture = Load(string.Format(pattern, icons[i].width));
                if (texture != null)
                {
                    icons[i].SetTexture(texture, 0);
                }
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        private static void ApplyAdaptive()
        {
            PlatformIconKind adaptive = FindKind("Adaptive");
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, adaptive);
            for (int i = 0; i < icons.Length; i++)
            {
                Texture2D background = Load(string.Format(AdaptiveBackgroundPattern, icons[i].width));
                Texture2D foreground = Load(string.Format(AdaptiveForegroundPattern, icons[i].width));
                if (background == null || foreground == null)
                {
                    continue;
                }

                // Adaptive layer 0 is the full-bleed background; layer 1 is the
                // safe-zone foreground that the launcher masks.
                icons[i].SetTexture(background, 0);
                icons[i].SetTexture(foreground, 1);
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, adaptive, icons);
        }

        private static bool HasTextures(PlatformIconKind kind, int layers)
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            if (icons.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i].layerCount != layers)
                {
                    return false;
                }

                for (int layer = 0; layer < layers; layer++)
                {
                    if (icons[i].GetTexture(layer) == null)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static Texture2D Load(string fileName)
        {
            string path = IconFolder + "/" + fileName;
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                Debug.LogWarning($"ZooChaos: missing launcher icon '{path}'.");
            }

            return texture;
        }

        private static void EnsureImportSettings()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { IconFolder });
            HashSet<string> seen = new HashSet<string>();
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!seen.Add(path))
                {
                    continue;
                }

                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    continue;
                }

                bool dirty = false;
                if (importer.textureType != TextureImporterType.Default)
                {
                    importer.textureType = TextureImporterType.Default;
                    dirty = true;
                }

                if (importer.mipmapEnabled)
                {
                    importer.mipmapEnabled = false;
                    dirty = true;
                }

                if (!importer.alphaIsTransparency)
                {
                    importer.alphaIsTransparency = true;
                    dirty = true;
                }

                if (importer.maxTextureSize < 1024)
                {
                    importer.maxTextureSize = 1024;
                    dirty = true;
                }

                if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    dirty = true;
                }

                if (dirty)
                {
                    importer.SaveAndReimport();
                }
            }
        }
    }
}
