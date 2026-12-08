using System.Collections;
using UnityEngine;
using ZooChaos.Audio;
using ZooChaos.Levels;
using ZooChaos.UI;
using ZooChaos.Utils;

namespace ZooChaos.Pranks
{
    /// <summary>
    /// Plays the short cartoon beat for each prank: peel drops, cart tips, water
    /// sprays, and so on. All effects are procedural primitives and particles so
    /// no art assets are required for placeholder builds.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PrankEffectsRunner : MonoBehaviour
    {
        /// <summary>Starts a fire-and-forget prank effect at a world position.</summary>
        public static void Play(
            PrankType type,
            Vector3 position,
            Vector3 forward,
            Color color,
            Transform target,
            float radius)
        {
            if (forward.sqrMagnitude < 0.01f)
            {
                forward = Vector3.forward;
            }

            GameObject root = new GameObject("PrankFx_" + type);
            root.transform.position = position;
            root.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            PrankEffectsRunner runner = root.AddComponent<PrankEffectsRunner>();
            runner.StartCoroutine(runner.Run(type, color, target, radius));
        }

        private IEnumerator Run(PrankType type, Color color, Transform target, float radius)
        {
            switch (type)
            {
                case PrankType.BananaPeel:
                    yield return BananaPeel(color);
                    break;
                case PrankType.SignSwap:
                    yield return SignSwap(color, target);
                    break;
                case PrankType.WaterSplash:
                    yield return WaterSplash(color, radius);
                    break;
                case PrankType.FakeSnake:
                    yield return FakeSnake(color);
                    break;
                case PrankType.NoiseMaker:
                    yield return NoiseMaker(color, radius);
                    break;
                case PrankType.BucketDrop:
                    yield return BucketDrop(color);
                    break;
                case PrankType.WhoopeeCushion:
                    yield return WhoopeeCushion(color);
                    break;
                case PrankType.FoodCartTip:
                    yield return FoodCartTip(color, target);
                    break;
                case PrankType.Sprinkler:
                    yield return Sprinkler(color, radius);
                    break;
                default:
                    yield return BalloonPop(color);
                    break;
            }

            Destroy(gameObject, 0.1f);
        }

        private IEnumerator BananaPeel(Color color)
        {
            // Peels live in world space: the effect root destroys itself right
            // after this coroutine, so parenting them here made them vanish in
            // the same frame they appeared.
            for (int i = 0; i < 3; i++)
            {
                Vector3 local = new Vector3(0f, 0.03f, 0.6f + i * 0.16f);
                GameObject peel = PropFactory.Sphere(null, "BananaPeel" + i,
                    transform.TransformPoint(local),
                    new Vector3(0.18f, 0.05f, 0.36f), color, false);
                peel.transform.rotation = transform.rotation * Quaternion.Euler(0f, i * 40f - 30f, 0f);
                peel.AddComponent<TimedDestroy>().seconds = 10f;
            }

            for (int i = 0; i < 3; i++)
            {
                Vector3 local = new Vector3(Random.Range(-0.45f, 0.45f), 0.18f, Random.Range(0.3f, 1.1f));
                GameObject bit = PropFactory.Sphere(null, "PeelBit" + i,
                    transform.TransformPoint(local), Vector3.one * 0.1f, color, true);
                Rigidbody body = bit.AddComponent<Rigidbody>();
                body.mass = 0.05f;
                bit.AddComponent<TimedDestroy>().seconds = 10f;
            }

            PropFactory.Burst(transform.position + Vector3.up * 0.2f, color, 12, 2.6f, 0.12f);
            AudioManager.Instance?.Play("slip", 0.5f, 1.2f);
            yield return null;
        }

        private IEnumerator SignSwap(Color color, Transform target)
        {
            Transform board = FindChild(target, "Board");
            if (board != null)
            {
                Quaternion from = board.localRotation;
                Quaternion to = from * Quaternion.Euler(0f, 180f, 0f);
                float time = 0f;
                while (time < 0.4f)
                {
                    time += Time.deltaTime;
                    board.localRotation = Quaternion.Slerp(from, to, time / 0.4f);
                    yield return null;
                }

                board.localRotation = to;
            }

            PropFactory.Burst(transform.position + Vector3.up * 2f, color, 26, 5f, 0.14f);
            AudioManager.Instance?.Play("click", 0.7f, 1.35f);
            yield return null;
        }

        private IEnumerator WaterSplash(Color color, float radius)
        {
            Vector3 center = transform.position + Vector3.up * 0.35f;
            WorldVfx.Splash(transform.position + Vector3.up * 0.08f, color);
            PropFactory.Burst(center, color, 34, 7f, 0.18f);
            PropFactory.Burst(center, Color.white, 18, 5f, 0.1f);

            GameObject puddle = PropFactory.Cylinder(null, "Puddle", transform.position + Vector3.up * 0.02f,
                new Vector3(radius * 0.55f, 0.01f, radius * 0.55f), color, false);
            Renderer renderer = puddle.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(color);
            }

            puddle.AddComponent<TimedDestroy>().seconds = 9f;
            AudioManager.Instance?.Play("splash", 0.75f);
            yield return null;
        }

        private IEnumerator FakeSnake(Color color)
        {
            GameObject snake = new GameObject("FakeSnake");
            snake.transform.SetPositionAndRotation(
                transform.TransformPoint(new Vector3(0f, 0.12f, 0.7f)), transform.rotation);

            for (int i = 0; i < 5; i++)
            {
                GameObject segment = PropFactory.Sphere(snake.transform, "SnakeSegment" + i,
                    new Vector3(Mathf.Sin(i * 1.2f) * 0.28f, 0.06f, i * 0.22f),
                    new Vector3(0.16f, 0.13f, 0.2f), color, false);
                segment.transform.localRotation = Quaternion.Euler(0f, Mathf.Sin(i) * 22f, 0f);
            }

            GameObject head = PropFactory.Sphere(snake.transform, "SnakeHead",
                new Vector3(Mathf.Sin(5.6f) * 0.28f, 0.12f, 1.16f),
                new Vector3(0.22f, 0.17f, 0.26f), color * 1.1f, false);
            PropFactory.Box(head.transform, "Tongue", new Vector3(0f, 0f, 0.7f),
                new Vector3(0.05f, 0.03f, 0.3f), new Color(0.95f, 0.2f, 0.3f), false);

            GameObject root = snake;
            root.AddComponent<TimedDestroy>().seconds = 16f;

            float time = 0f;
            while (time < 0.9f)
            {
                time += Time.deltaTime;
                snake.transform.localScale = Vector3.one * (1f + Mathf.Sin(time * 16f) * 0.09f);
                yield return null;
            }

            PropFactory.Burst(snake.transform.position + Vector3.up * 0.3f, color, 14, 3f, 0.1f);
            AudioManager.Instance?.Play("scream", 0.55f, 1.25f);
        }

        private IEnumerator NoiseMaker(Color color, float radius)
        {
            GameObject ring = PropFactory.Cylinder(transform, "NoiseRing",
                new Vector3(0f, 0.15f, 0f), new Vector3(0.4f, 0.02f, 0.4f), color, false);
            Renderer renderer = ring.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(color);
            }

            float time = 0f;
            while (time < 0.75f)
            {
                time += Time.deltaTime;
                float t = time / 0.75f;
                float scale = Mathf.Lerp(0.4f, radius * 0.65f, t);
                ring.transform.localScale = new Vector3(scale, 0.02f, scale);
                Color faded = color;
                faded.a = 1f - t;
                if (renderer != null)
                {
                    renderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(faded);
                }

                yield return null;
            }

            Destroy(ring);
            PropFactory.Burst(transform.position + Vector3.up * 0.4f, color, 20, 5f, 0.12f);
            AudioManager.Instance?.Play("whoopee", 0.85f, 1.1f);
        }

        private IEnumerator BucketDrop(Color color)
        {
            GameObject bucket = PropFactory.Cylinder(null, "Bucket",
                transform.position + Vector3.up * 3.4f,
                new Vector3(0.55f, 0.4f, 0.55f), color, true);
            Rigidbody body = bucket.AddComponent<Rigidbody>();
            body.mass = 1.4f;
            body.linearDamping = 0.02f;
            bucket.AddComponent<TimedDestroy>().seconds = 14f;

            float time = 0f;
            while (time < 1.1f)
            {
                time += Time.deltaTime;
                yield return null;
            }

            if (bucket != null)
            {
                PropFactory.Burst(bucket.transform.position + Vector3.up * 0.2f, new Color(0.55f, 0.85f, 1f), 30, 6f, 0.16f);
            }

            AudioManager.Instance?.Play("splash", 0.85f, 0.9f);
        }

        private IEnumerator WhoopeeCushion(Color color)
        {
            GameObject cushion = PropFactory.Sphere(null, "WhoopeeCushion",
                transform.TransformPoint(new Vector3(0f, 0.02f, 0.55f)),
                new Vector3(0.5f, 0.08f, 0.42f), color, false);
            cushion.transform.rotation = transform.rotation;
            cushion.AddComponent<TimedDestroy>().seconds = 4f;

            float time = 0f;
            while (time < 0.6f)
            {
                time += Time.deltaTime;
                float squash = 1f - Mathf.Abs(Mathf.Sin(time * 22f)) * 0.55f;
                cushion.transform.localScale = new Vector3(0.5f * (1.2f - squash * 0.2f), 0.08f * squash, 0.42f * (1.2f - squash * 0.2f));
                yield return null;
            }

            AudioManager.Instance?.Play("whoopee", 0.9f);
            PropFactory.Burst(transform.position + Vector3.up * 0.2f, color, 16, 4f, 0.1f);
        }

        private IEnumerator FoodCartTip(Color color, Transform target)
        {
            Transform cart = target != null ? target : transform;
            Quaternion start = cart.localRotation;
            Quaternion tipped = start * Quaternion.Euler(0f, 0f, 74f);

            float time = 0f;
            while (time < 0.5f)
            {
                time += Time.deltaTime;
                cart.localRotation = Quaternion.Slerp(start, tipped, time / 0.5f);
                yield return null;
            }

            cart.localRotation = tipped;

            for (int i = 0; i < 5; i++)
            {
                GameObject fruit = PropFactory.Sphere(null, "SpilledFruit",
                    cart.position + Vector3.up * 1.1f + new Vector3(Random.Range(-0.6f, 0.6f), 0f, Random.Range(-0.6f, 0.6f)),
                    Vector3.one * 0.22f, i % 2 == 0 ? color : new Color(1f, 0.82f, 0.2f), true);
                Rigidbody body = fruit.AddComponent<Rigidbody>();
                body.mass = 0.2f;
                body.AddForce(new Vector3(Random.Range(-1.5f, 1.5f), 2.2f, Random.Range(-1.5f, 1.5f)), ForceMode.Impulse);
                fruit.AddComponent<TimedDestroy>().seconds = 12f;
            }

            AudioManager.Instance?.Play("slip", 0.6f, 0.8f);
            PropFactory.Burst(cart.position + Vector3.up, color, 22, 4f, 0.12f);
        }

        private IEnumerator Sprinkler(Color color, float radius)
        {
            GameObject spray = new GameObject("SprinklerSpray");
            spray.transform.SetParent(transform, false);
            spray.transform.localPosition = new Vector3(0f, 0.8f, 0f);

            ParticleSystem particles = spray.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
            main.startColor = color;
            main.maxParticles = 240;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 140f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 22f;
            shape.radius = 0.05f;

            ParticleSystemRenderer renderer = spray.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = MaterialLibrary.Instance.GetParticle(color);

            AudioManager.Instance?.Play("splash", 0.8f, 1f);

            GameObject puddle = PropFactory.Cylinder(null, "SprinklerPuddle",
                transform.position + Vector3.up * 0.02f,
                new Vector3(radius * 0.6f, 0.01f, radius * 0.6f), color, false);
            Renderer puddleRenderer = puddle.GetComponent<Renderer>();
            if (puddleRenderer != null)
            {
                puddleRenderer.sharedMaterial = MaterialLibrary.Instance.GetTransparent(color);
            }

            puddle.AddComponent<TimedDestroy>().seconds = 9f;

            float time = 0f;
            while (time < 3.2f)
            {
                time += Time.deltaTime;
                yield return null;
            }

            if (spray != null)
            {
                Destroy(spray);
            }
        }

        private IEnumerator BalloonPop(Color color)
        {
            Color[] colors =
            {
                color,
                new Color(0.95f, 0.35f, 0.45f),
                new Color(0.35f, 0.7f, 0.95f),
                new Color(0.55f, 0.9f, 0.5f)
            };

            for (int i = 0; i < 6; i++)
            {
                GameObject balloon = PropFactory.Sphere(transform, "Balloon" + i,
                    new Vector3(Random.Range(-0.8f, 0.8f), 1.2f + i * 0.22f, Random.Range(-0.5f, 0.5f)),
                    Vector3.one * 0.32f, colors[i % colors.Length], false);
                PropFactory.Cylinder(balloon.transform, "String", new Vector3(0f, -1.4f, 0f),
                    new Vector3(0.015f, 1.2f, 0.015f), Color.gray, false);
                float delay = i * 0.09f;
                StartCoroutine(PopLater(balloon, delay, colors[i % colors.Length]));
            }

            yield return new WaitForSeconds(0.75f);
            AudioManager.Instance?.Play("pop", 0.85f, 1.1f);
        }

        private IEnumerator PopLater(GameObject balloon, float delay, Color color)
        {
            yield return new WaitForSeconds(delay);
            if (balloon == null)
            {
                yield break;
            }

            PropFactory.Burst(balloon.transform.position, color, 14, 3.5f, 0.1f);
            Destroy(balloon);
        }

        private static Transform FindChild(Transform root, string name)
        {
            if (root == null)
            {
                return null;
            }

            Transform[] children = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].name == name)
                {
                    return children[i];
                }
            }

            return null;
        }
    }
}
