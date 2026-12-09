using NUnit.Framework;
using UnityEngine;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>Guards the accessibility text scale and its menu copy.</summary>
    public sealed class UITextScaleTests
    {
        [TearDown]
        public void ResetScale()
        {
            UITextScale.SetLargeText(false);
        }

        [Test]
        public void NormalTextKeepsTheAuthoredScale()
        {
            SaveData save = new SaveData { largeText = false };
            UITextScale.SetFromSave(save);

            Assert.AreEqual(1f, UITextScale.Factor, 0.0001f);
            Assert.AreEqual("TEXT SIZE: NORMAL", UITextScale.Label(false));
        }

        [Test]
        public void LargeTextUsesTheDocumentedMultiplier()
        {
            SaveData save = new SaveData { largeText = true };
            UITextScale.SetFromSave(save);

            Assert.AreEqual(1.15f, UITextScale.Factor, 0.0001f);
            Assert.AreEqual("TEXT SIZE: LARGE", UITextScale.Label(true));
        }

        [Test]
        public void NullProfileFallsBackToNormal()
        {
            UITextScale.SetFromSave(null);
            Assert.AreEqual(1f, UITextScale.Factor, 0.0001f);
        }

        [Test]
        public void MinimumReadableSizeIsDocumented()
        {
            Assert.AreEqual(14f, UITheme.MinReadableFont);
        }
    }
}
