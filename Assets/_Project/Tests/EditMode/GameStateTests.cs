using NUnit.Framework;
using ZooChaos.Core;

namespace ZooChaos.Tests.EditMode
{
    public sealed class GameStateTests
    {
        [Test]
        public void StartsInBoot()
        {
            GameStateMachine machine = new GameStateMachine();
            Assert.AreEqual(GameState.Boot, machine.Current);
        }

        [Test]
        public void BootCanOnlyReachMainMenu()
        {
            GameStateMachine machine = new GameStateMachine();
            Assert.IsTrue(machine.CanTransition(GameState.MainMenu));
            Assert.IsFalse(machine.CanTransition(GameState.Playing));
            Assert.IsFalse(machine.TryTransition(GameState.Playing));
            Assert.AreEqual(GameState.Boot, machine.Current);
        }

        [Test]
        public void PauseRoundTripKeepsStateConsistent()
        {
            GameStateMachine machine = new GameStateMachine();
            Assert.IsTrue(machine.TryTransition(GameState.MainMenu));
            Assert.IsTrue(machine.TryTransition(GameState.Loading));
            Assert.IsTrue(machine.TryTransition(GameState.Playing));
            Assert.IsTrue(machine.TryTransition(GameState.Paused));
            Assert.IsTrue(machine.TryTransition(GameState.Playing));
            Assert.AreEqual(GameState.Playing, machine.Current);
        }

        [Test]
        public void ChangedFiresOncePerTransition()
        {
            GameStateMachine machine = new GameStateMachine();
            int calls = 0;
            GameState from = GameState.Boot;
            GameState to = GameState.Boot;
            machine.Changed += (previous, next) =>
            {
                calls++;
                from = previous;
                to = next;
            };

            machine.TryTransition(GameState.MainMenu);
            Assert.AreEqual(1, calls);
            Assert.AreEqual(GameState.Boot, from);
            Assert.AreEqual(GameState.MainMenu, to);

            machine.TryTransition(GameState.MainMenu);
            Assert.AreEqual(1, calls, "Self-transition should not raise Changed.");
        }

        [Test]
        public void ForceAllowsRecoveryAndRaisesChanged()
        {
            GameStateMachine machine = new GameStateMachine();
            bool fired = false;
            machine.Changed += (_, __) => fired = true;

            machine.Force(GameState.Playing);

            Assert.AreEqual(GameState.Playing, machine.Current);
            Assert.IsTrue(fired);
        }

        [Test]
        public void PausedCanOpenSettingsAndReturn()
        {
            GameStateMachine machine = new GameStateMachine();
            machine.Force(GameState.Paused);

            Assert.IsTrue(machine.TryTransition(GameState.Settings));
            Assert.IsTrue(machine.TryTransition(GameState.Paused));
        }
    }
}
