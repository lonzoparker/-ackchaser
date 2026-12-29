
using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public float Steering { get; private set; }
    public float Throttle { get; private set; }
    public bool Brake { get; private set; }

    public void SteerLeftDown() => Steering = -1f;
    public void SteerRightDown() => Steering = 1f;
    public void SteerRelease() => Steering = 0f;

    public void ThrottleDown() => Throttle = 1f;
    public void ThrottleRelease() => Throttle = 0f;

    public void BrakeDown() => Brake = true;
    public void BrakeRelease() => Brake = false;
}
