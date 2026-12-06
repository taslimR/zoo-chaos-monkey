using NUnit.Framework;
using ZooChaos.Levels;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the pure gates and copy helpers behind the pre-level briefing.
    /// </summary>
    public sealed class LevelBriefingTests
    {
        [TestCase(false, false, true)]
        [TestCase(true, false, false)]
        [TestCase(false, true, false)]
        [TestCase(true, true, false)]
        public void ShouldShowSkipsTheTourAndRepeatEntries(
            bool guidedTourWillShow, bool alreadyShownThisEntry, bool expected)
        {
            Assert.AreEqual(expected,
                LevelBriefing.ShouldShow(guidedTourWillShow, alreadyShownThisEntry));
        }

        [Test]
        public void FormatTimeUsesMinutesAndSeconds()
        {
            Assert.AreEqual("2:30", LevelBriefing.FormatTime(150f));
            Assert.AreEqual("0:45", LevelBriefing.FormatTime(44.1f));
            Assert.AreEqual("0:00", LevelBriefing.FormatTime(-10f));
        }

        [Test]
        public void EveryZoneHasATip()
        {
            foreach (ZoneTheme zone in System.Enum.GetValues(typeof(ZoneTheme)))
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(LevelBriefing.ZoneTip(zone)),
                    $"Zone {zone} has no fallback tip.");
            }
        }
    }
}
