using UnityEngine;
using ZooChaos.AI;
using ZooChaos.Audio;
using ZooChaos.Levels;
using ZooChaos.Utils;

namespace ZooChaos.Pranks
{
    /// <summary>
    /// P1 throwable (banana, water balloon, fruit). Spawns through a pooled
    /// factory-free path because a handful of instances per level is cheap.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public sealed class Throwable : MonoBehaviour
    {
        private const float ImpactSpeed = 2.5f;

        private Rigidbody _body;
        private PrankType _type = PrankType.WaterSplash;
        private float _radius = 5.5f;
        private bool _impacted;
        private float _spawnTime;
        private Color _color = new Color(0.5f, 0.85f, 1f);

        /// <summary>Throws a projectile from the monkey's hand.</summary>
        public static Throwable Spawn(Vector3 origin, Vector3 direction, float force, PrankType type, Color color)
        {
            direction = direction.sqrMagnitude < 0.01f ? Vector3.forward : direction.normalized;
            GameObject go = PropFactory.Sphere(null, "Throwable", origin, Vector3.one * 0.26f, color, true);
            go.AddComponent<TimedDestroy>();

            Rigidbody body = go.AddComponent<Rigidbody>();
            body.mass = 0.35f;
            body.linearDamping = 0.03f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            Throwable throwable = go.AddComponent<Throwable>();
            throwable._body = body;
            throwable._type = type;
            throwable._color = color;
            throwable._spawnTime = Time.time;

            body.AddForce(direction * force + Vector3.up * 1.6f, ForceMode.Impulse);
            AudioManager.Instance?.Play("click", 0.35f, 1.4f);
            return throwable;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_impacted || Time.time - _spawnTime < 0.06f)
            {
                return;
            }

            if (collision.relativeVelocity.magnitude < ImpactSpeed && Time.time - _spawnTime < 0.4f)
            {
                return;
            }

            Impact();
        }

        private void OnDestroy()
        {
            // TimedDestroy may remove the projectile mid-air; still splash if it
            // lasted. Skip the splash while the scene is unloading, because
            // spawning particles from OnDestroy leaves stray objects behind.
            if (_impacted || !gameObject.scene.isLoaded || Time.time - _spawnTime <= 0.15f)
            {
                return;
            }

            Impact();
        }

        private void Impact()
        {
            _impacted = true;
            if (_body != null)
            {
                _body.isKinematic = true;
            }

            PropFactory.Burst(transform.position, _color, 22, 5f, 0.14f);
            PropFactory.Burst(transform.position, Color.white, 10, 3f, 0.08f);
            NpcController.NotifyPrank(transform.position, _radius, NpcReactionType.Soaked, _type);
            NpcController.Distract(transform.position, EliteKeeperRules.DistractRadius,
                EliteKeeperRules.DistractSeconds);
            PrankEvents.Raise(_type, transform.position, 14f);
            AudioManager.Instance?.Play("splash", 0.7f, 1.15f);

            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            Destroy(gameObject, 0.05f);
        }
    }
}
