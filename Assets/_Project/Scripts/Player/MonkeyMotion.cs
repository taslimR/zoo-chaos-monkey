using UnityEngine;

namespace ZooChaos.Player
{
    /// <summary>
    /// Pure animation curves for <see cref="MonkeyVisual"/>. Keeping the maths
    /// here means the gait, blink and tail secondary motion can be unit tested
    /// without building a hierarchy or entering Play Mode.
    /// </summary>
    public static class MonkeyMotion
    {
        /// <summary>Radians of gait cycle added per metre travelled.</summary>
        public const float GaitRadiansPerMetre = 1.65f;

        /// <summary>Idle breathing speed in radians per second.</summary>
        public const float BreathSpeed = 2.1f;

        /// <summary>Seconds between the start of each blink.</summary>
        public const float BlinkPeriod = 4.6f;

        /// <summary>How long a single blink takes, in seconds.</summary>
        public const float BlinkLength = 0.14f;

        private const float TwoPi = Mathf.PI * 2f;

        /// <summary>
        /// Advances the walk cycle by the distance travelled this frame. Speed is
        /// metres per second, so faster movement produces a faster stride without
        /// the feet sliding when the speed changes.
        /// </summary>
        public static float AdvanceGait(float phase, float speed, float deltaTime)
        {
            phase = Mathf.Repeat(phase, TwoPi);
            if (deltaTime <= 0f || speed <= 0f)
            {
                return phase;
            }

            return Mathf.Repeat(phase + speed * deltaTime * GaitRadiansPerMetre, TwoPi);
        }

        /// <summary>Returns 0 most of the time and a 0..1 pulse during a blink.</summary>
        public static float Blink(float time)
        {
            float cycle = Mathf.Repeat(time + 1.3f, BlinkPeriod);
            if (cycle >= BlinkLength)
            {
                return 0f;
            }

            return Mathf.Sin(cycle / BlinkLength * Mathf.PI);
        }

        /// <summary>
        /// Vertical torso offset for the walk cycle. It is centred around zero so
        /// the hips bob down on footfalls and up between them.
        /// </summary>
        public static float BodyBob(float phase, float gait)
        {
            gait = Mathf.Clamp01(gait);
            return (Mathf.Abs(Mathf.Cos(phase)) - 0.5f) * 0.07f * gait;
        }

        /// <summary>
        /// Secondary tail wave for one joint. Returns degrees; joints nearer the
        /// tip move further so the curl feels loose rather than rigid.
        /// </summary>
        public static float TailSway(float time, int joint, float gait)
        {
            joint = Mathf.Max(0, joint);
            gait = Mathf.Clamp01(gait);
            float amplitude = 4f + joint * 1.8f;
            float speed = 2.1f + gait * 1.9f;
            float looseness = 0.65f + gait * 0.35f;
            return Mathf.Sin(time * speed - joint * 0.45f) * amplitude * looseness;
        }

        /// <summary>Ear twitch in degrees, with a small kick during a blink.</summary>
        public static float EarTwitch(float time, float blink)
        {
            return Mathf.Sin(time * 1.15f) * 2.4f + Mathf.Clamp01(blink) * 6f;
        }
    }
}
