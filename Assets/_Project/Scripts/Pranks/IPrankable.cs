namespace ZooChaos.Pranks
{
    /// <summary>Anything the monkey can perform a prank on.</summary>
    public interface IPrankable
    {
        /// <summary>True when the target is not on cooldown or used up.</summary>
        bool CanBePranked { get; }

        /// <summary>Prank family this target triggers.</summary>
        PrankType PrankType { get; }

        /// <summary>Chaos awarded before combo multipliers.</summary>
        float ChaosPoints { get; }

        /// <summary>Short verb phrase shown in the interaction prompt.</summary>
        string Prompt { get; }

        /// <summary>Runs the prank and returns false when it was not available.</summary>
        bool ExecutePrank(UnityEngine.Vector3 from);
    }
}
