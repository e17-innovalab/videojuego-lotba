using UnityEngine;

namespace Lotba.Game
{
    /// <summary>Clock and controls for the obstacle-free tutorial ride, independent from recorded runs.</summary>
    public sealed class TutorialMotionState
    {
        public float Distance { get; private set; }
        public float Elapsed { get; private set; }
        public float Speed { get; }
        public int Lane { get; private set; } = 1;

        public TutorialMotionState(float speed)
        {
            Speed = Mathf.Max(0f, speed);
        }

        public void Advance(float deltaTime)
        {
            float dt = Mathf.Max(0f, deltaTime);
            Elapsed += dt;
            Distance += Speed * dt;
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
