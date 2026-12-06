using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Covers the clarity pass end to end: the win card's star breakdown and run
    /// summary, the threat cue pause gate, and the banana compass pickup gate.
    /// </summary>
    public sealed class ResultsAndGuidancePlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        private GameManager _manager;
        private int[] _stars;
        private int[] _bestChaos;
        private bool[] _bananas;
        private int _unlocked;
        private int _coins;
        private int _xp;

        [UnitySetUp]
        public IEnumerator LoadFirstLevel()
        {
            GoldenBanana.ClearRegistry();
            NpcController.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("Level_01_Entrance", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null || LevelController.Instance.Player == null) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created by the level scene.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");

            yield return null;

            yield return LevelTestUtility.DismissLevelOverlays();

            _manager = GameManager.Instance;
            Assert.IsNotNull(_manager, "GameManager was not available in the level.");
            _manager.Save.EnsureShape(_manager.Config.totalLevels);

            _stars = (int[])_manager.Save.stars.Clone();
            _bestChaos = (int[])_manager.Save.bestChaos.Clone();
            _bananas = (bool[])_manager.Save.goldenBananas.Clone();
            _unlocked = _manager.Save.unlockedLevels;
            _coins = _manager.Save.coins;
            _xp = _manager.Save.xp;
        }

        [TearDown]
        public void RestoreSave()
        {
            Time.timeScale = 1f;
            GoldenBanana.ClearRegistry();
            NpcController.ClearRegistry();

            if (_manager == null || _manager.Save == null)
            {
                return;
            }

            _stars.CopyTo(_manager.Save.stars, 0);
            _bestChaos.CopyTo(_manager.Save.bestChaos, 0);
            _bananas.CopyTo(_manager.Save.goldenBananas, 0);
            _manager.Save.unlockedLevels = _unlocked;
            _manager.Save.coins = _coins;
            _manager.Save.xp = _xp;
            _manager.SaveNow();
        }

        [UnityTest]
        public IEnumerator WinCardExplainsStarsAndShowsRunSummary()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = _manager;
            SaveData save = manager.Save;
            int index = level.LevelIndex;
            save.bestChaos[index] = 0;
            save.stars[index] = 0;
            save.goldenBananas[index] = true;
            save.unlockedLevels = Mathf.Max(save.unlockedLevels, index + 2);

            SetElapsed(level, 84f);
            for (int i = 0; i < 9; i++)
            {
                level.Objective.RegisterPrank(level.Definition.focusPrank, 0);
            }

            for (int i = 0; i < 4; i++)
            {
                level.Combo.Register();
            }

            level.AddCoins(14);
            int runCoins = level.LevelCoins;
            level.Chaos.Add(level.Definition.star3Chaos + 5f);

            level.Finish(true);
            yield return null;

            Assert.AreEqual(GameState.Won, manager.State, "The level did not finish as a win.");

            GameObject panel = GameObject.Find("WinPanel");
            Assert.IsNotNull(panel, "The win panel did not open.");

            TextMeshProUGUI breakdown = FindText(panel.transform, "StarBreakdown");
            Assert.IsNotNull(breakdown, "The win card has no star breakdown.");
            StringAssert.Contains("2 STARS", breakdown.text);
            StringAssert.Contains("3 STARS", breakdown.text);
            StringAssert.Contains("OK", breakdown.text);

            TextMeshProUGUI tip = FindText(panel.transform, "StarRules");
            Assert.IsNotNull(tip, "The win card has no next-star tip.");
            Assert.AreEqual("Perfect star run.", tip.text);

            TextMeshProUGUI summary = FindText(panel.transform, "RunSummary");
            Assert.IsNotNull(summary, "The win card has no run summary.");
            StringAssert.Contains("TIME 1:24", summary.text);
            StringAssert.Contains("BEST CHAIN x4", summary.text);
            StringAssert.Contains("PRANKS 9", summary.text);
            StringAssert.Contains($"COINS {runCoins}", summary.text);
            StringAssert.Contains("CAUGHT 0", summary.text);

            TextMeshProUGUI banana = FindText(panel.transform, "BananaResult");
            Assert.IsNotNull(banana, "The win card has no Golden Banana line.");
            StringAssert.Contains("FOUND", banana.text);

            TextMeshProUGUI best = FindText(panel.transform, "BestBadge");
            Assert.IsNotNull(best, "The win card has no NEW BEST badge.");
            Assert.IsTrue(best.gameObject.activeSelf, "NEW BEST was hidden on a record run.");

            TextMeshProUGUI mastered = FindText(panel.transform, "MasteredBadge");
            Assert.IsNotNull(mastered, "The win card has no LEVEL MASTERED badge.");
            Assert.IsTrue(mastered.gameObject.activeSelf,
                "LEVEL MASTERED was hidden on a 3-star banana run.");

            HudController hud = level.Hud;
            Assert.IsNotNull(hud, "The level has no HUD result card controller.");
            Assert.AreEqual(3, hud.LastWinStars, "The win card recorded the wrong star count.");
            Assert.IsNotNull(hud.ResultPhotoSprite, "The win card did not capture a polaroid photo.");
            Assert.AreEqual(ResultPhoto.PhotoWidth, hud.ResultPhotoSprite.texture.width,
                "The polaroid photo has the wrong width.");
            Assert.AreEqual(ResultPhoto.PhotoHeight, hud.ResultPhotoSprite.texture.height,
                "The polaroid photo has the wrong height.");
            Assert.IsFalse(hud.DoubleCoinsVisible,
                "The offline ad stub must keep the rewarded button hidden.");
        }

        [UnityTest]
        public IEnumerator ResultPhotoCaptureReturnsAFreshSceneSprite()
        {
            GameObject holder = new GameObject("ResultPhotoTest");
            ResultPhoto photo = holder.AddComponent<ResultPhoto>();
            Camera camera = Camera.main != null ? Camera.main : Object.FindAnyObjectByType<Camera>();
            Assert.IsNotNull(camera, "The level has no camera to photograph.");

            Sprite first = photo.Capture(camera, ResultPhoto.PhotoWidth, ResultPhoto.PhotoHeight);
            Assert.IsNotNull(first, "ResultPhoto.Capture returned no sprite.");
            Assert.AreEqual(ResultPhoto.PhotoWidth, first.texture.width);
            Assert.AreEqual(ResultPhoto.PhotoHeight, first.texture.height);

            Sprite second = photo.Capture(camera, ResultPhoto.PhotoWidth, ResultPhoto.PhotoHeight);
            Assert.IsNotNull(second, "The second capture returned no sprite.");
            Assert.AreNotSame(first, second, "Capture reused the previous sprite.");

            yield return null;
            Assert.IsTrue(first == null, "Capture did not destroy the previous photo.");

            Object.Destroy(holder);
            yield return null;
        }

        [UnityTest]
        public IEnumerator LoseCardShowsBustedAndHidesTheReservedReviveSlot()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = _manager;

            level.Finish(false);
            yield return null;

            Assert.AreEqual(GameState.Lost, manager.State, "The level did not finish as a loss.");
            GameObject panel = GameObject.Find("LosePanel");
            Assert.IsNotNull(panel, "The lose panel did not open.");
            Assert.IsFalse(level.Hud.ReviveVisible,
                "The reserved revive slot must stay hidden until revive gameplay ships.");

            TextMeshProUGUI summary = FindText(panel.transform, "RunSummary");
            Assert.IsNotNull(summary, "The lose card has no run summary.");
            StringAssert.Contains("PRANKS", summary.text);

            TextMeshProUGUI tip = FindText(panel.transform, "TipLine");
            Assert.IsNotNull(tip, "The lose card has no tip line.");
            StringAssert.Contains("TIP", tip.text);
        }

        [UnityTest]
        public IEnumerator ThreatCuesHideWhilePaused()
        {
            NpcController keeper = null;
            for (int i = 0; i < NpcController.Active.Count; i++)
            {
                NpcController npc = NpcController.Active[i];
                if (npc != null && npc.IsKeeper && npc.Brain != null)
                {
                    keeper = npc;
                    break;
                }
            }

            Assert.IsNotNull(keeper, "The level spawned no keeper to threaten the player.");

            GameObject cue = FindInactiveObject("ThreatIndicator0");
            Assert.IsNotNull(cue, "The HUD did not build a keeper threat cue.");

            keeper.Brain.HearNoise();
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(cue.activeSelf, "A suspicious keeper produced no threat cue.");

            _manager.Pause();
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.IsFalse(cue.activeSelf, "A threat cue stayed visible while the game was paused.");

            _manager.Resume();
            yield return new WaitForSeconds(0.25f);
            Assert.IsTrue(cue.activeSelf, "The threat cue did not return after resuming.");
        }

        [UnityTest]
        public IEnumerator BananaCompassHidesAfterPickup()
        {
            LevelController level = LevelController.Instance;
            GoldenBanana banana = level.GoldenBanana;
            Assert.IsNotNull(banana, "The level has no Golden Banana to point at.");

            GameObject hint = FindInactiveObject("BananaHint");
            Assert.IsNotNull(hint, "The HUD did not build the Golden Banana compass.");

            SetElapsed(level, 31f);
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(hint.activeSelf, "The compass did not appear after 30 seconds.");

            Assert.AreEqual(1, GoldenBanana.CollectNear(banana.transform.position),
                "CollectNear did not take the banana.");
            yield return new WaitForSeconds(0.3f);

            Assert.IsFalse(hint.activeSelf, "The compass stayed visible after the banana was collected.");
        }

        private static void SetElapsed(LevelController level, float seconds)
        {
            PropertyInfo property = typeof(LevelController).GetProperty("ElapsedSeconds");
            Assert.IsNotNull(property, "LevelController.ElapsedSeconds is missing.");
            property.SetValue(level, seconds);
        }

        private static TextMeshProUGUI FindText(Transform root, string name)
        {
            TextMeshProUGUI[] texts = root.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i].name == name)
                {
                    return texts[i];
                }
            }

            return null;
        }

        private static GameObject FindInactiveObject(string name)
        {
            RectTransform[] rects = Resources.FindObjectsOfTypeAll<RectTransform>();
            for (int i = 0; i < rects.Length; i++)
            {
                RectTransform rect = rects[i];
                if (rect != null && rect.name == name && rect.gameObject.scene.IsValid())
                {
                    return rect.gameObject;
                }
            }

            return null;
        }
    }
}
