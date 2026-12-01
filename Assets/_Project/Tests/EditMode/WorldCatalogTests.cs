using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure coverage for the per-level world table: every level has a distinct
    /// authored world, and auto resolution stays deterministic for custom levels.
    /// </summary>
    public sealed class WorldCatalogTests
    {
        [Test]
        public void EveryAuthoredLevelHasADistinctWorld()
        {
            HashSet<WorldTheme> themes = new HashSet<WorldTheme>();
            HashSet<string> names = new HashSet<string>();
            int authoredLevels = 12;

            for (int i = 1; i <= authoredLevels; i++)
            {
                WorldSpec spec = WorldCatalog.Get(WorldCatalog.ForLevel(i, ZoneTheme.Entrance));
                Assert.IsTrue(themes.Add(spec.Theme), $"Level {i} reuses world {spec.Theme}.");
                Assert.IsTrue(names.Add(spec.DisplayName), $"Level {i} reuses world name {spec.DisplayName}.");
                Assert.AreEqual(spec.Theme, WorldCatalog.GetAt(i - 1).Theme);
            }

            Assert.AreEqual(authoredLevels, themes.Count);
        }

        [Test]
        public void AutoResolvesByLevelNumberAndExplicitSelectionWins()
        {
            Assert.AreEqual(WorldTheme.EntrancePlaza,
                WorldCatalog.Resolve(WorldTheme.Auto, 1, ZoneTheme.Entrance));
            Assert.AreEqual(WorldTheme.CarnivalGate,
                WorldCatalog.Resolve(WorldTheme.Auto, 2, ZoneTheme.Entrance));
            Assert.AreEqual(WorldTheme.ReptileSwamp,
                WorldCatalog.Resolve(WorldTheme.Auto, 7, ZoneTheme.ReptileHouse));
            Assert.AreEqual(WorldTheme.VolcanoBasin,
                WorldCatalog.Resolve(WorldTheme.Auto, 12, ZoneTheme.Safari));

            Assert.AreEqual(WorldTheme.CoralReef,
                WorldCatalog.Resolve(WorldTheme.CoralReef, 1, ZoneTheme.Entrance),
                "An explicit world should override the level-order fallback.");
        }

        [Test]
        public void CustomLevelFallbackStaysInTheSameZoneFamily()
        {
            Assert.AreEqual(WorldTheme.Farmyard,
                WorldCatalog.ForLevel(0, ZoneTheme.PettingZoo));
            Assert.AreEqual(WorldTheme.GardenCafe,
                WorldCatalog.ForLevel(0, ZoneTheme.Cafe));
            Assert.AreEqual(WorldTheme.CoralReef,
                WorldCatalog.ForLevel(0, ZoneTheme.Aquarium));
            Assert.AreEqual(WorldTheme.Savannah,
                WorldCatalog.ForLevel(0, ZoneTheme.Safari));
        }

        [Test]
        public void EveryWorldAuthorsLayoutLightingAndPalette()
        {
            HashSet<string> groundPalettes = new HashSet<string>();

            for (int i = 0; i < WorldCatalog.Count; i++)
            {
                WorldSpec spec = WorldCatalog.GetAt(i);
                Assert.IsFalse(string.IsNullOrWhiteSpace(spec.DisplayName));
                Assert.IsFalse(string.IsNullOrWhiteSpace(spec.BannerText));
                Assert.Greater(spec.SunIntensity, 0f);
                Assert.Greater(spec.FogEnd, spec.FogStart);
                Assert.IsTrue(groundPalettes.Add(ColorKey(spec.Palette)),
                    $"{spec.DisplayName} reuses another world's ground palette.");
            }
        }

        [Test]
        public void LevelDefinitionUsesTheAuthoredWorldAndExposesItsName()
        {
            LevelDefinition definition = ScriptableObject.CreateInstance<LevelDefinition>();
            try
            {
                definition.levelNumber = 8;
                definition.zone = ZoneTheme.ReptileHouse;
                definition.world = WorldTheme.Auto;

                Assert.AreEqual(WorldTheme.SerpentTemple, definition.ResolvedWorld);
                Assert.AreEqual("Serpent Temple", definition.WorldName);

                definition.world = WorldTheme.Savannah;
                Assert.AreEqual(WorldTheme.Savannah, definition.ResolvedWorld);
                Assert.AreEqual("Savannah", definition.WorldName);
            }
            finally
            {
                Object.DestroyImmediate(definition);
            }
        }

        private static string ColorKey(ZonePalette palette)
        {
            return $"{palette.Sky}:{palette.Fog}:{palette.Ground}:{palette.Path}:" +
                $"{palette.Accent}:{palette.Secondary}:{palette.Foliage}:{palette.Structure}";
        }
    }
}
