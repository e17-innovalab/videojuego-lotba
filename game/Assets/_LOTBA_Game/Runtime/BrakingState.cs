using System;

namespace Lotba.Game
{
    public enum BrakingMode { Immediate, HoldToStop }

    public readonly struct BrakingParameters
    {
        public readonly BrakingMode Mode;
        public readonly float HoldDurationSeconds, ReleaseAcceleration;
        // Legacy configuration carried for the existing v20 report.
        public readonly float Deceleration;
        public BrakingParameters(BrakingMode mode, float holdDurationSeconds, float releaseAcceleration, float deceleration)
        {
            Mode = mode;
            HoldDurationSeconds = Math.Max(.1f, holdDurationSeconds);
            ReleaseAcceleration = Math.Max(.1f, releaseAcceleration);
            Deceleration = Math.Max(.1f, deceleration);
        }
    }

    /// <summary>Independent speed limiter. No input devices, Unity clock, session, rewards or visuals.</summary>
    public sealed class BrakingState
    {
        private readonly BrakingParameters parameters;
        private float initialSpeed;
        private float heldElapsed;
        public bool IsHeld { get; private set; }
        public bool IsRestricting { get; private set; }
        public bool Complete => Progress >= 1f;
        public float SpeedLimit { get; private set; }
        public float Progress => !IsHeld ? 0f :
            parameters.Mode == BrakingMode.Immediate ? 1f : heldElapsed / parameters.HoldDurationSeconds;

        public BrakingState(BrakingParameters parameters) => this.parameters = parameters;

        public void Step(bool held, float currentSpeed, float freeSpeed, float deltaTime)
        {
            float dt = Math.Max(0f, deltaTime);
            if (held && !IsHeld)
            {
                initialSpeed = SpeedLimit = Math.Max(0f, currentSpeed);
                heldElapsed = 0f;
                IsRestricting = true;
            }
            IsHeld = held;
            if (held)
            {
                heldElapsed = Math.Min(parameters.HoldDurationSeconds, heldElapsed + dt);
                SpeedLimit = initialSpeed * (1f - Progress);
            }
            else if (IsRestricting)
            {
                SpeedLimit = Math.Min(Math.Max(0f, freeSpeed), SpeedLimit + parameters.ReleaseAcceleration * dt);
                if (SpeedLimit >= freeSpeed) IsRestricting = false;
            }
        }
    }
}
