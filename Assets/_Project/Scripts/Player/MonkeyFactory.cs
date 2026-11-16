using UnityEngine;

namespace ZooChaos.Player
{
    /// <summary>Builds the placeholder monkey hierarchy at runtime or for prefab export.</summary>
    public static class MonkeyFactory
    {
        /// <summary>Creates a ready-to-use monkey at a world position.</summary>
        public static MonkeyController Create(Transform parent, Vector3 position, PlayerConfig config)
        {
            GameObject root = new GameObject("Monkey");
            root.layer = 9;
            root.transform.SetParent(parent, false);
            root.transform.position = position;

            CharacterController controller = root.AddComponent<CharacterController>();
            controller.height = config != null ? config.height : 1.65f;
            controller.radius = config != null ? config.radius : 0.34f;
            controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

            root.AddComponent<MonkeyVisual>();
            MonkeyController monkey = root.AddComponent<MonkeyController>();
            monkey.Init(config, position);
            return monkey;
        }
    }
}
