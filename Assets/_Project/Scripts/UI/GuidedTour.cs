using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZooChaos.Core;
using ZooChaos.SaveSystem;

namespace ZooChaos.UI
{
    /// <summary>
    /// First-run onboarding overlay. It walks through the touch controls one
    /// step at a time, pauses the level while it is open, and can be skipped in
    /// one tap. Finishing or skipping records <see cref="SaveData.tutorialComplete"/>
    /// so it only appears once.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GuidedTour : MonoBehaviour
    {
        /// <summary>One page of the tour, plus where its control callout points.</summary>
        public readonly struct Step
        {
            public Step(string title, string body, Vector2 pointerAnchor, Vector2 pointerPosition,
                string pointerLabel)
            {
                Title = title;
                Body = body;
                PointerAnchor = pointerAnchor;
                PointerPosition = pointerPosition;
                PointerLabel = pointerLabel;
            }

            public string Title { get; }
            public string Body { get; }
            public Vector2 PointerAnchor { get; }
            public Vector2 PointerPosition { get; }
            public string PointerLabel { get; }
        }

        public static readonly Step[] Steps =
        {
            new Step("MOVE",
                "Drag the left joystick to walk. Push further from the centre to run.",
                new Vector2(0f, 0f), new Vector2(213f, 400f), "JOYSTICK"),
            new Step("PRANK",
                "Stand beside a glowing prop and tap the sparkle button. Chain nearby props for bonus chaos!",
                new Vector2(1f, 0f), new Vector2(-320f, 385f), "PRANK"),
            new Step("SNEAK",
                "Hold the eye button to crouch and hide. Keepers lose sight of you behind cover.",
                new Vector2(1f, 0f), new Vector2(-492f, 455f), "SNEAK"),
            new Step("JUMP & THROW",
                "Tap the up-arrow button to hop over low props. Tap the ball button to distract keepers.",
                new Vector2(1f, 0f), new Vector2(-150f, 480f), "JUMP / THROW"),
            new Step("FILL THE CHAOS METER",
                "Prank before the timer runs out. Fill the chaos meter, grab coins, and stay out of sight!",
                new Vector2(1f, 1f), new Vector2(-170f, -170f), "PAUSE")
        };

        /// <summary>True when this profile has never finished or skipped the tour.</summary>
        public static bool ShouldShow(SaveData save)
        {
            return save != null && !save.tutorialComplete;
        }

        /// <summary>Clears the completion flag so the next level opens the tour.</summary>
        public static void RequestReplay(SaveData save)
        {
            if (save != null)
            {
                save.tutorialComplete = false;
            }
        }

        public event Action Finished;

        public int StepIndex { get; private set; }

        public bool IsActive { get; private set; }

        private SaveData _save;
        private GameManager _manager;
        private bool _paused;
        private TextMeshProUGUI _title;
        private TextMeshProUGUI _body;
        private TextMeshProUGUI _counter;
        private TextMeshProUGUI _nextLabel;
        private Image _pointer;
        private TextMeshProUGUI _pointerLabel;

        public void Build(SaveData save)
        {
            _save = save;
            IsActive = true;

            RectTransform root = GetComponent<RectTransform>();
            if (root == null)
            {
                root = gameObject.AddComponent<RectTransform>();
            }

            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            UIFactory.ModalBackdrop(transform, "TourBackdrop");

            Image card = UIFactory.Panel(transform, "TourCard", UIFactory.Card);
            UIFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 230f), new Vector2(1200f, 380f));

            TextMeshProUGUI heading = UIFactory.Text(card.transform, "Heading", "HOW TO PLAY",
                24f, UIFactory.Muted, TextAlignmentOptions.Left);
            UIFactory.Place(heading.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(32f, -18f), new Vector2(400f, 30f));

            _counter = UIFactory.Text(card.transform, "Counter", string.Empty, 24f, UIFactory.Muted,
                TextAlignmentOptions.Right);
            UIFactory.Place(_counter.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-32f, -18f), new Vector2(300f, 30f));

            _title = UIFactory.Text(card.transform, "Title", string.Empty, 44f, UIFactory.Ink,
                TextAlignmentOptions.Left);
            UIFactory.Place(_title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(32f, -54f), new Vector2(900f, 54f));

            _body = UIFactory.Text(card.transform, "Body", string.Empty, 28f, UIFactory.Muted,
                TextAlignmentOptions.Left);
            UIFactory.Place(_body.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(32f, -112f), new Vector2(1130f, 116f));

            Button skip = UIFactory.Button(card.transform, "SkipAll", "SKIP ALL", UIFactory.Muted,
                Color.white, SkipAll, 28f);
            UIFactory.Place(skip.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(32f, 28f), new Vector2(240f, 72f));

            Button next = UIFactory.Button(card.transform, "Next", "NEXT", UIFactory.Green,
                Color.white, Advance, 30f);
            UIFactory.Place(next.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-32f, 28f), new Vector2(280f, 72f));
            _nextLabel = next.GetComponentInChildren<TextMeshProUGUI>();

            _pointer = UIFactory.Panel(transform, "TourPointer", UIFactory.Yellow);
            _pointer.raycastTarget = false;
            _pointerLabel = UIFactory.Text(_pointer.transform, "Label", string.Empty, 24f, UIFactory.Ink);
            _pointerLabel.fontStyle = FontStyles.Bold;
            _pointerLabel.rectTransform.offsetMin = new Vector2(8f, 4f);
            _pointerLabel.rectTransform.offsetMax = new Vector2(-8f, -4f);

            _manager = GameManager.Instance;
            if (_manager != null && _manager.State == GameState.Playing)
            {
                _manager.Pause();
                _paused = true;
            }

            ShowStep(0);
        }

        /// <summary>Moves to the next page, or finishes after the last one.</summary>
        public void Advance()
        {
            if (!IsActive)
            {
                return;
            }

            if (StepIndex + 1 >= Steps.Length)
            {
                Complete();
                return;
            }

            ShowStep(StepIndex + 1);
        }

        /// <summary>Closes the tour immediately and records it as seen.</summary>
        public void SkipAll()
        {
            if (IsActive)
            {
                Complete();
            }
        }

        private void ShowStep(int index)
        {
            StepIndex = Mathf.Clamp(index, 0, Steps.Length - 1);
            Step step = Steps[StepIndex];

            _title.text = step.Title;
            _body.text = step.Body;
            _counter.text = $"STEP {StepIndex + 1} OF {Steps.Length}";
            _nextLabel.text = StepIndex == Steps.Length - 1 ? "LET'S GO" : "NEXT";

            UIFactory.Place(_pointer.rectTransform, step.PointerAnchor, new Vector2(0.5f, 0.5f),
                step.PointerPosition, new Vector2(240f, 54f));
            _pointerLabel.text = step.PointerLabel;
        }

        private void Complete()
        {
            IsActive = false;

            if (_save != null && !_save.tutorialComplete)
            {
                _save.tutorialComplete = true;
                _manager?.SaveNow();
            }

            if (_paused && _manager != null && _manager.State == GameState.Paused)
            {
                _manager.Resume();
            }

            _paused = false;
            Finished?.Invoke();
            Destroy(gameObject);
        }
    }
}
