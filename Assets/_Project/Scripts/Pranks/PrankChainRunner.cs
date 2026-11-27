using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.Pranks
{
    /// <summary>
    /// Turns a single prank into a small chain reaction. After a short delay it
    /// picks nearby ready props, pranks them from the original position, awards
    /// a bonus, and lets each of those trigger one more hop. Chain events are
    /// ignored while a burst is resolving so the runner cannot recurse.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PrankChainRunner : MonoBehaviour
    {
        private readonly HashSet<int> _used = new HashSet<int>();
        private readonly List<PrankChainRules.Candidate> _candidates = new List<PrankChainRules.Candidate>();
        private readonly List<int> _selected = new List<int>();
        private readonly Dictionary<int, PrankTarget> _targetsById = new Dictionary<int, PrankTarget>();

        private int _activeResolutions;
        private int _chainCount;
        private float _burstResetAt;

        /// <summary>Number of chained props fired in the current burst.</summary>
        public int ChainCount => _chainCount;

        /// <summary>True while a delayed hop is waiting or firing.</summary>
        public bool IsResolving => _activeResolutions > 0;

        private void OnEnable()
        {
            PrankEvents.PrankExecuted += HandlePrank;
        }

        private void OnDisable()
        {
            PrankEvents.PrankExecuted -= HandlePrank;
            StopAllCoroutines();
            _activeResolutions = 0;
            ResetBurst();
        }

        private void Update()
        {
            if (_used.Count > 0 && Time.unscaledTime >= _burstResetAt)
            {
                ResetBurst();
            }
        }

        private void HandlePrank(PrankType type, Vector3 position, float chaos)
        {
            if (_activeResolutions > 0)
            {
                return;
            }

            LevelController level = LevelController.Instance;
            if (level == null || level.IsOver)
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager != null && manager.State != GameState.Playing)
            {
                return;
            }

            if (Time.unscaledTime >= _burstResetAt)
            {
                ResetBurst();
            }

            int sourceId = FindSourceId(position);
            if (sourceId != 0)
            {
                _used.Add(sourceId);
            }

            _burstResetAt = Time.unscaledTime + PrankChainRules.BurstResetSeconds;
            SpawnHop(position, 1);
        }

        private void SpawnHop(Vector3 origin, int depth)
        {
            _activeResolutions += 1;
            StartCoroutine(ResolveHop(origin, depth));
        }

        private IEnumerator ResolveHop(Vector3 origin, int depth)
        {
            yield return new WaitForSecondsRealtime(PrankChainRules.DelaySeconds);

            if (PrankChainRules.CanChain(depth))
            {
                Resolve(origin, depth);
            }

            _activeResolutions = Mathf.Max(0, _activeResolutions - 1);
        }

        private void Resolve(Vector3 origin, int depth)
        {
            LevelController level = LevelController.Instance;
            if (level == null || level.IsOver)
            {
                return;
            }

            _candidates.Clear();
            _targetsById.Clear();

            IReadOnlyList<PrankTarget> active = PrankTarget.Active;
            for (int i = 0; i < active.Count; i++)
            {
                PrankTarget target = active[i];
                if (target == null)
                {
                    continue;
                }

                int id = target.GetInstanceID();
                _candidates.Add(new PrankChainRules.Candidate(id, target.transform.position, target.CanBePranked));
                _targetsById[id] = target;
            }

            int count = PrankChainRules.SelectTargets(origin, depth, _candidates, _used, _selected);
            if (count == 0)
            {
                return;
            }

            int fired = 0;
            for (int i = 0; i < _selected.Count; i++)
            {
                if (!_targetsById.TryGetValue(_selected[i], out PrankTarget target) || target == null)
                {
                    continue;
                }

                Vector3 targetPosition = target.transform.position;
                if (!target.ExecutePrank(origin))
                {
                    continue;
                }

                fired += 1;
                DrawArc(origin, targetPosition);
                level.Chaos.Add(target.ChaosPoints * PrankChainRules.ChaosBonus);

                if (PrankChainRules.CanChain(depth + 1))
                {
                    SpawnHop(targetPosition, depth + 1);
                }
            }

            if (fired == 0)
            {
                return;
            }

            _chainCount += fired;
            level.Hud?.ShowChain(_chainCount);
        }

        private void ResetBurst()
        {
            _used.Clear();
            _chainCount = 0;
            _burstResetAt = 0f;
        }

        private static int FindSourceId(Vector3 position)
        {
            const float maxDistanceSqr = 0.25f;
            float best = maxDistanceSqr;
            int id = 0;

            IReadOnlyList<PrankTarget> active = PrankTarget.Active;
            for (int i = 0; i < active.Count; i++)
            {
                PrankTarget target = active[i];
                if (target == null)
                {
                    continue;
                }

                float distance = (target.transform.position - position).sqrMagnitude;
                if (distance <= best)
                {
                    best = distance;
                    id = target.GetInstanceID();
                }
            }

            return id;
        }

        private static void DrawArc(Vector3 from, Vector3 to)
        {
            const int segments = 10;
            Color color = new Color(1f, 0.78f, 0.25f);

            GameObject root = new GameObject("PrankChainArc");
            Vector3 start = from + Vector3.up * 0.9f;
            Vector3 end = to + Vector3.up * 0.9f;
            Vector3 control = (start + end) * 0.5f + Vector3.up * 1.1f;

            for (int i = 0; i < segments; i++)
            {
                float t0 = i / (float)segments;
                float t1 = (i + 1) / (float)segments;
                Vector3 a = Bezier(start, control, end, t0);
                Vector3 b = Bezier(start, control, end, t1);
                Vector3 delta = b - a;
                float length = delta.magnitude;
                if (length < 0.001f)
                {
                    continue;
                }

                GameObject segment = PropFactory.Box(root.transform, "ArcSegment" + i,
                    (a + b) * 0.5f, new Vector3(0.075f, 0.075f, length), color, false);
                segment.transform.localRotation = Quaternion.LookRotation(delta, Vector3.up);

                Renderer renderer = segment.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial = MaterialLibrary.Instance.GetEmissive(color, 1.4f);
                }
            }

            Object.Destroy(root, 0.45f);
        }

        private static Vector3 Bezier(Vector3 a, Vector3 control, Vector3 b, float t)
        {
            float inverse = 1f - t;
            return inverse * inverse * a + 2f * inverse * t * control + t * t * b;
        }
    }
}
