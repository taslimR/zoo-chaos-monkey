using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZooChaos.Core;
using ZooChaos.Player;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Guards the queued touch-button path. EventSystem pointer handlers run
    /// after InputReader.Update, so a press queued then must survive until the
    /// next Update instead of being cleared by the same frame's LateUpdate.
    /// </summary>
    public sealed class TouchInputTests
    {
        private GameObject _host;
        private InputReader _reader;
        private GameManager _manager;
        private GameState _previousState;

        [UnitySetUp]
        public IEnumerator CreateReader()
        {
            _manager = GameManager.Instance;
            if (_manager != null)
            {
                _previousState = _manager.State;
                _manager.States.Force(GameState.Playing);
            }

            _reader = Object.FindAnyObjectByType<InputReader>();
            if (_reader == null)
            {
                _host = new GameObject("TouchInputTests_InputReader");
                _reader = _host.AddComponent<InputReader>();
            }

            yield return null;
        }

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
            if (_host != null)
            {
                Object.Destroy(_host);
            }

            yield return null;

            if (_manager != null)
            {
                _manager.States.Force(_previousState);
            }
        }

        [UnityTest]
        public IEnumerator PrankQueuedAfterUpdateReachesTheNextFrame()
        {
            Assert.IsNotNull(_reader, "No InputReader was available.");
            Assert.IsFalse(_reader.PrankPressed, "A prank was already latched before the test.");

            // Simulate the touch button: the pointer handler runs after Update.
            _reader.QueuePrank();

            // The next Update must fold the queued press into the public
            // property before clearing the latch.
            yield return null;

            Assert.IsTrue(_reader.PrankPressed,
                "A prank queued after Update was cleared before the next frame could read it.");

            yield return null;

            Assert.IsFalse(_reader.PrankPressed, "The prank latch did not reset after one frame.");
        }

        [UnityTest]
        public IEnumerator JumpAndThrowQueuedAfterUpdateReachTheNextFrame()
        {
            Assert.IsNotNull(_reader, "No InputReader was available.");

            _reader.QueueJump();
            _reader.QueueThrow();

            yield return null;

            Assert.IsTrue(_reader.JumpPressed, "A queued jump was lost.");
            Assert.IsTrue(_reader.ThrowPressed, "A queued throw was lost.");

            yield return null;

            Assert.IsFalse(_reader.JumpPressed, "The jump latch did not reset.");
            Assert.IsFalse(_reader.ThrowPressed, "The throw latch did not reset.");
        }
    }
}
