using System;
using System.Collections.Generic;

namespace ZooChaos.Core
{
    /// <summary>Top-level screens and flow states for the game.</summary>
    public enum GameState
    {
        Boot,
        MainMenu,
        LevelSelect,
        Loading,
        Playing,
        Paused,
        Won,
        Lost,
        Shop,
        Settings
    }

    /// <summary>
    /// Small, testable state machine. UI and scene flow ask it to move between states;
    /// invalid transitions are rejected instead of throwing, which keeps async scene
    /// loads from putting the game into a half-broken screen.
    /// </summary>
    public sealed class GameStateMachine
    {
        private static readonly Dictionary<GameState, GameState[]> Allowed =
            new Dictionary<GameState, GameState[]>
            {
                { GameState.Boot, new[] { GameState.MainMenu } },
                { GameState.MainMenu, new[] { GameState.LevelSelect, GameState.Loading, GameState.Shop, GameState.Settings } },
                { GameState.LevelSelect, new[] { GameState.MainMenu, GameState.Loading } },
                { GameState.Loading, new[] { GameState.Playing, GameState.MainMenu } },
                { GameState.Playing, new[] { GameState.Paused, GameState.Won, GameState.Lost, GameState.MainMenu } },
                { GameState.Paused, new[] { GameState.Playing, GameState.MainMenu, GameState.Settings } },
                { GameState.Won, new[] { GameState.LevelSelect, GameState.Loading, GameState.MainMenu } },
                { GameState.Lost, new[] { GameState.Playing, GameState.LevelSelect, GameState.MainMenu } },
                { GameState.Shop, new[] { GameState.MainMenu } },
                { GameState.Settings, new[] { GameState.MainMenu, GameState.Paused } }
            };

        /// <summary>Current state. Starts at Boot so the first load has a defined origin.</summary>
        public GameState Current { get; private set; } = GameState.Boot;

        /// <summary>Raised after a successful transition with (from, to).</summary>
        public event Action<GameState, GameState> Changed;

        /// <summary>True when the requested transition is legal from the current state.</summary>
        public bool CanTransition(GameState to)
        {
            if (to == Current)
            {
                return true;
            }

            return Allowed.TryGetValue(Current, out GameState[] targets) &&
                   Array.IndexOf(targets, to) >= 0;
        }

        /// <summary>Attempts a legal transition. Returns false and leaves the state untouched otherwise.</summary>
        public bool TryTransition(GameState to)
        {
            if (to == Current)
            {
                return true;
            }

            if (!CanTransition(to))
            {
                return false;
            }

            GameState from = Current;
            Current = to;
            Changed?.Invoke(from, to);
            return true;
        }

        /// <summary>Used only for recovery paths such as a failed scene load or a deep link.</summary>
        public void Force(GameState to)
        {
            if (to == Current)
            {
                return;
            }

            GameState from = Current;
            Current = to;
            Changed?.Invoke(from, to);
        }
    }
}
