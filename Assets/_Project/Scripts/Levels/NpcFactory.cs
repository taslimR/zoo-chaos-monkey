using UnityEngine;
using ZooChaos.AI;

namespace ZooChaos.Levels
{
    /// <summary>Creates zookeeper and visitor objects with visuals, collider, and agent.</summary>
    public static class NpcFactory
    {
        public static NpcController Create(
            Transform parent,
            NpcSpawn spawn,
            AIConfig config,
            IDetectable target,
            Transform targetTransform)
        {
            GameObject root = new GameObject(RootName(spawn.Role));
            root.layer = 10;
            root.transform.SetParent(parent, false);
            root.transform.position = spawn.Position;

            CapsuleCollider collider = root.AddComponent<CapsuleCollider>();
            collider.height = 1.8f;
            collider.radius = 0.3f;
            collider.center = new Vector3(0f, 0.9f, 0f);

            root.AddComponent<NpcVisual>();
            root.AddComponent<UnityEngine.AI.NavMeshAgent>();
            NpcController controller = root.AddComponent<NpcController>();
            controller.ConfigureAppearance(spawn.Shirt, spawn.Hair);
            controller.Init(spawn.Role, config, spawn.Route, target, targetTransform);
            return controller;
        }

        private static string RootName(NpcRole role)
        {
            switch (role)
            {
                case NpcRole.HeadKeeper:
                    return "HeadKeeper";
                case NpcRole.Keeper:
                    return "Zookeeper";
                default:
                    return "Visitor";
            }
        }
    }
}
