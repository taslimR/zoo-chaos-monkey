using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ZooChaos.UI
{
    /// <summary>
    /// Builds the shared, touch-first HOW TO PLAY guide. The menu and the
    /// in-level pause/help flow both instantiate this view so the instructions
    /// cannot drift apart.
    /// </summary>
    public static class HowToPlayView
    {
        /// <summary>Creates the guide under <paramref name="parent"/> and hides it.</summary>
        public static GameObject Build(Transform parent, Action onBack)
        {
            Image backdrop = UIFactory.ModalBackdrop(parent, "HowToPlayScreen");
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;

            Image card = UIFactory.ChunkyPanel(backdrop.transform, "HowToPlayCard",
                UITheme.Cream, UITheme.Outline, UITheme.RadiusLarge);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1600f, 980f));

            TextMeshProUGUI title = UIFactory.Text(card.transform, "Title", UiStrings.HowToPlayTitle,
                UITheme.FontTitle, UITheme.Ink);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -28f), new Vector2(900f, 70f));

            TextMeshProUGUI subtitle = UIFactory.Text(card.transform, "Subtitle",
                UiStrings.HowToPlaySubtitle, 27f, UITheme.Muted);
            UIFactory.Place(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -98f), new Vector2(900f, 36f));

            GuideRow(card.transform, "MoveRow", "MOVE",
                "Drag the left joystick to walk. Push further from the centre to run.",
                UIIcons.Joystick, UIFactory.Blue, new Vector2(-360f, 210f));
            GuideRow(card.transform, "PrankRow", "PRANK",
                "Tap the sparkle button beside a glowing prop. Chain nearby props for bonus chaos.",
                UIIcons.Sparkle, UIFactory.Orange, new Vector2(-360f, 70f));
            GuideRow(card.transform, "SneakRow", "SNEAK",
                "Hold the eye button to crouch and hide. Break the keeper's line of sight.",
                UIIcons.Sneak, UIFactory.Muted, new Vector2(-360f, -70f));
            GuideRow(card.transform, "JumpRow", "JUMP",
                "Tap the up-arrow button to hop over low props, planters, and benches.",
                UIIcons.Jump, UIFactory.Green, new Vector2(-360f, -210f));

            GuideRow(card.transform, "ThrowRow", "THROW",
                "Tap the ball button to toss a distraction and pull keepers away from you.",
                UIIcons.Throw, UIFactory.Blue, new Vector2(360f, 210f));
            GuideRow(card.transform, "PauseRow", "PAUSE & HELP",
                "Tap pause to restart or change sound. Tap the ? button for this guide.",
                UIIcons.Pause, UIFactory.Muted, new Vector2(360f, 70f));
            GuideRow(card.transform, "CaughtRow", "DON'T GET CAUGHT",
                "Stay out of the keeper's vision cone. Lose three hearts and the run ends.",
                UIIcons.Eye, UIFactory.Red, new Vector2(360f, -70f));
            GuideRow(card.transform, "DailyRow", "DAILY CHALLENGE",
                "Tap the DAILY CHALLENGE card on the menu for a fresh offline run every day.",
                UIIcons.Star, UIFactory.Yellow, new Vector2(360f, -210f));

            Image goal = UIFactory.ChunkyPanel(card.transform, "Goal",
                UITheme.Banana, UITheme.Outline, UITheme.RadiusMedium);
            UIFactory.Place(goal.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 118f), new Vector2(1440f, 86f));

            Image goalIcon = UIFactory.IconImage(goal.transform, "GoalIcon", UIIcons.Star,
                UIFactory.Ink, 32f);
            UIFactory.Place(goalIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(30f, 0f), new Vector2(32f, 32f));

            TextMeshProUGUI goalText = UIFactory.Text(goal.transform, "GoalText",
                "GOAL  ·  Fill the CHAOS METER before the timer runs out. Collect coins and earn three stars!",
                25f, UIFactory.Ink, TextAlignmentOptions.Left);
            goalText.enableAutoSizing = true;
            goalText.fontSizeMin = 20f;
            goalText.fontSizeMax = 25f;
            UIFactory.Place(goalText.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(78f, 0f), new Vector2(1320f, 64f));

            Button back = UIFactory.GlossyButton(card.transform, "Back", UiStrings.Back,
                UITheme.Muted, Color.white, () => onBack?.Invoke(), new Vector2(300f, 72f));
            UIFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 26f), new Vector2(300f, 72f));

            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private static void GuideRow(Transform parent, string name, string title, string body,
            Sprite icon, Color iconColor, Vector2 position)
        {
            Image card = UIFactory.Panel(parent, name, new Color(1f, 0.95f, 0.87f));
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                position, new Vector2(640f, 126f));

            Image chip = UIFactory.Panel(card.transform, "IconChip",
                new Color(iconColor.r, iconColor.g, iconColor.b, 0.15f));
            UIFactory.Place(chip.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(18f, -23f), new Vector2(80f, 80f));

            Image iconImage = UIFactory.IconImage(card.transform, "Icon", icon, iconColor, 48f);
            UIFactory.Place(iconImage.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(34f, -39f), new Vector2(48f, 48f));

            TextMeshProUGUI heading = UIFactory.Text(card.transform, "Title", title, 27f, UIFactory.Ink,
                TextAlignmentOptions.Left);
            heading.fontStyle = FontStyles.Bold;
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(116f, -12f), new Vector2(508f, 36f));

            TextMeshProUGUI detail = UIFactory.Text(card.transform, "Body", body, 22f, UIFactory.Muted,
                TextAlignmentOptions.Left);
            detail.enableAutoSizing = true;
            detail.fontSizeMin = 18f;
            detail.fontSizeMax = 22f;
            UIFactory.Place(detail.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(116f, -52f), new Vector2(508f, 66f));
        }
    }
}
