using UnityEngine;

namespace ZooChaos.Player
{
    /// <summary>All monkey movement and camera feel values in one asset.</summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Monkey Prank/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Header("Locomotion")]
        public float walkSpeed = 4.4f;
        public float sprintSpeed = 7f;
        public float crouchSpeed = 2.4f;
        public float acceleration = 18f;
        public float deceleration = 16f;
        public float airControl = 0.6f;
        public float turnSpeed = 16f;
        public float gravity = -24f;
        public float jumpHeight = 1.6f;
        public float coyoteTime = 0.12f;
        public float jumpBuffer = 0.14f;
        public float climbSpeed = 3.2f;
        public float swingDuration = 1.25f;

        [Header("Body")]
        public float height = 1.65f;
        public float radius = 0.34f;
        public float crouchHeight = 1.05f;

        [Header("Interaction")]
        public float interactRange = 2.3f;
        public float coinMagnetRange = 1.35f;
        public float hideRange = 2.1f;
        public float throwForce = 11f;
        public float throwCooldown = 0.35f;

        [Header("Camera")]
        public float cameraDistance = 5.4f;
        public float cameraHeight = 1.55f;
        public float cameraPitch = 16f;
        public float cameraSensitivity = 1f;
        public float touchSensitivity = 0.12f;
        public float cameraCollisionRadius = 0.28f;

        [Header("Respawn")]
        public float stunSeconds = 1.1f;
        public float caughtCooldownSeconds = 2f;
    }
}
