using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Clock and controls for the obstacle-free tutorial ride, independent from recorded runs.</summary>
    public sealed class TutorialMotionState
    {
        public float Distance { get; private set; }
        public float Elapsed { get; private set; }
        private readonly float baseSpeed;
        private float boostEndsAt;
        public float Speed { get; private set; }
        public bool BoostActive { get; private set; }
        public int Lane { get; private set; } = 1;

        public TutorialMotionState(float speed)
        {
            baseSpeed = Speed = Mathf.Max(0f, speed);
        }

        public void Advance(float deltaTime)
        {
            float dt = Mathf.Max(0f, deltaTime);
            Elapsed += dt;
            Distance += Speed * dt;
            if (BoostActive && Elapsed >= boostEndsAt)
            {
                BoostActive = false;
                Speed = baseSpeed;
            }
        }

        public bool ActivateBoost(float duration, float speedBonus)
        {
            if (BoostActive) return false;
            BoostActive = true;
            boostEndsAt = Elapsed + Mathf.Max(.05f, duration);
            Speed = baseSpeed + Mathf.Max(0f, speedBonus);
            return true;
        }

        public bool ChangeLane(int direction)
        {
            int nextLane = Mathf.Clamp(Lane + (int)Mathf.Sign(direction), 0, 2);
            if (nextLane == Lane) return false;
            Lane = nextLane;
            return true;
        }
    }
}
