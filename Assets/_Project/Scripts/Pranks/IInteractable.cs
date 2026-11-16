using UnityEngine;

namespace ZooChaos.Pranks
{
    /// <summary>Generic contextual action used by hide spots, pickups, and props.</summary>
    public interface IInteractable
    {
        bool CanInteract { get; }

        string InteractionPrompt { get; }

        void Interact(GameObject actor);
    }
}
