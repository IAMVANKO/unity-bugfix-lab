using System;

namespace BugfixLab
{
    public enum Case { Movement, JumpBuffer, Camera, Damage, Pickup }

    public struct Result
    {
        public readonly float Actual;
        public readonly float Expected;
        public readonly string Unit;
        public bool Pass => Math.Abs(Actual - Expected) <= 0.001f;

        public Result(float actual, float expected, string unit)
        {
            Actual = actual;
            Expected = expected;
            Unit = unit;
        }
    }

    public sealed class Pickup
    {
        private bool consumed;

        public int Collect(bool corrected)
        {
            if (corrected && consumed) return 0;
            consumed = true;
            return 1;
        }
    }

    public static class Lab
    {
        public static float Integrate(float speed, float seconds, int frames, bool corrected)
        {
            if (seconds < 0 || frames <= 0) throw new ArgumentOutOfRangeException();
            float step = corrected ? speed * (seconds / frames) : speed;
            float position = 0;
            for (int i = 0; i < frames; i++) position += step;
            return position;
        }

        public static bool JumpOnLanding(float pressTime, float landingTime, float buffer, bool corrected)
        {
            float age = landingTime - pressTime;
            return age >= 0f && age <= (corrected ? buffer : 0f);
        }

        public static float CameraStep(float position, float target, float speed, float delta, bool corrected)
        {
            if (speed < 0 || delta < 0) throw new ArgumentOutOfRangeException();
            float remaining = target - position;
            float step = speed * delta;
            if (corrected) step = Math.Min(step, Math.Abs(remaining));
            return position + Math.Sign(remaining) * step;
        }

        public static float ApplyDamage(float hp, float damage, bool corrected)
        {
            if (hp < 0 || damage < 0) throw new ArgumentOutOfRangeException();
            float remaining = hp - damage;
            return corrected ? Math.Max(0, remaining) : remaining;
        }

        public static Result Run(Case item, bool corrected)
        {
            switch (item)
            {
                case Case.Movement:
                    return new Result(Integrate(5, 1, 120, corrected) -
                        Integrate(5, 1, 30, corrected), 0, "units");
                case Case.JumpBuffer:
                    return new Result(JumpOnLanding(0.92f, 1, 0.12f, corrected) ? 1 : 0, 1, "jump");
                case Case.Camera:
                    return new Result(CameraStep(0.9f, 1, 3, 0.1f, corrected), 1, "position");
                case Case.Damage:
                    return new Result(ApplyDamage(10, 24, corrected), 0, "HP");
                case Case.Pickup:
                    var pickup = new Pickup();
                    return new Result(pickup.Collect(corrected) + pickup.Collect(corrected), 1, "items");
                default:
                    throw new ArgumentOutOfRangeException(nameof(item));
            }
        }
    }
}
