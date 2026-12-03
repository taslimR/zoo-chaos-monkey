using NUnit.Framework;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the first-run gating and content of the guided tour.
    /// </summary>
    public sealed class GuidedTourTests
    {
        [Test]
        public void NewProfileNeedsTheTour()
        {
            Assert.IsTrue(GuidedTour.ShouldShow(new SaveData()));
        }

        [Test]
        public void CompletedProfileSkipsTheTour()
        {
            SaveData save = new SaveData { tutorialComplete = true };

            Assert.IsFalse(GuidedTour.ShouldShow(save));
        }

        [Test]
        public void MissingProfileSkipsTheTour()
        {
            Assert.IsFalse(GuidedTour.ShouldShow(null));
        }

        [Test]
        public void EveryStepHasTextAndAControlCallout()
        {
            Assert.GreaterOrEqual(GuidedTour.Steps.Length, 4, "The tour should cover the main controls.");

            for (int i = 0; i < GuidedTour.Steps.Length; i++)
            {
                GuidedTour.Step step = GuidedTour.Steps[i];
                Assert.IsFalse(string.IsNullOrWhiteSpace(step.Title), $"Step {i} has no title.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(step.Body), $"Step {i} has no body.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(step.PointerLabel), $"Step {i} has no callout label.");
            }
        }

        [Test]
        public void TourMentionsEveryCoreControl()
        {
            string text = string.Empty;
            for (int i = 0; i < GuidedTour.Steps.Length; i++)
            {
                text += " " + GuidedTour.Steps[i].Title + " " + GuidedTour.Steps[i].Body;
            }

            text = text.ToLowerInvariant();
            StringAssert.Contains("joystick", text);
            StringAssert.Contains("prank", text);
            StringAssert.Contains("sneak", text);
            StringAssert.Contains("jump", text);
            StringAssert.Contains("throw", text);
            StringAssert.Contains("chaos meter", text);
        }

        [Test]
        public void RequestReplayClearsCompletionSoTheTourReturns()
        {
            SaveData save = new SaveData { tutorialComplete = true };
            Assert.IsFalse(GuidedTour.ShouldShow(save));

            GuidedTour.RequestReplay(save);

            Assert.IsFalse(save.tutorialComplete, "Replay did not clear the completion flag.");
            Assert.IsTrue(GuidedTour.ShouldShow(save), "The tour will not return after a replay request.");
        }

        [Test]
        public void RequestReplayIsSafeWithoutAProfile()
        {
            Assert.DoesNotThrow(() => GuidedTour.RequestReplay(null));
        }

        [Test]
        public void TourCopyIsMobileFirst()
        {
            for (int i = 0; i < GuidedTour.Steps.Length; i++)
            {
                string body = GuidedTour.Steps[i].Body.ToLowerInvariant();
                StringAssert.DoesNotContain("desktop", body, $"Step {i} still mentions desktop controls.");
                StringAssert.DoesNotContain("wasd", body, $"Step {i} still mentions WASD.");
                StringAssert.DoesNotContain("keyboard", body, $"Step {i} still mentions a keyboard.");
            }
        }
    }
}
