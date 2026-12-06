using System.Collections;
using UnityEngine;
using ZooChaos.Core;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Shared teardown for the onboarding overlays. Level scenes open the
    /// first-run tour or the pre-level briefing; controller tests drive the
    /// level directly, so they dismiss whichever card owns the pause first.
    /// </summary>
    internal static class LevelTestUtility
    {
        public static IEnumerator DismissLevelOverlays()
        {
            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            if (tour != null)
            {
                tour.SkipAll();
                yield return null;
            }

            LevelBriefing briefing = Object.FindAnyObjectByType<LevelBriefing>();
            if (briefing != null)
            {
                briefing.Play();
                yield return null;
            }

            GameManager manager = GameManager.Instance;
            if (manager != null && manager.State != GameState.Playing)
            {
                manager.States.Force(GameState.Playing);
                Time.timeScale = 1f;
            }

            yield return null;
        }
    }
}
