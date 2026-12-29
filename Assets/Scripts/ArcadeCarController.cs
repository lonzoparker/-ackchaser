
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ArcadeCarController : MonoBehaviour
{
    public float acceleration = 9000f;
    public float maxSpeedKph = 180f;
    public float steeringPower = 95f;
    public float brakeStrength = 12f;
    public float grip = 5f;

    public MobileInput mobileInput;

    private Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1200f;
        body.centerOfMass = new Vector3(0f, -0.45f, 0.1f);
    }

    void FixedUpdate()
    {
        float throttle = mobileInput
            ? mobileInput.Throttle : Input.GetAxis("Vertical");

        float steer = mobileInput
            ? mobileInput.Steering : Input.GetAxis("Horizontal");

        bool braking = mobileInput
            ? mobileInput.Brake : Input.GetKey(KeyCode.Space);

        float speed = body.velocity.magnitude * 3.6f;

        if (throttle > 0 && speed < maxSpeedKph)
            body.AddForce(transform.forward * throttle * acceleration);

        if (throttle < 0)
            body.AddForce(transform.forward * throttle * acceleration * 0.5f);

        if (braking)
            body.velocity = Vector3.Lerp(
                body.velocity, Vector3.zero,
                brakeStrength * Time.fixedDeltaTime);

        float factor = Mathf.Clamp01(body.velocity.magnitude / 4f);

        if (body.velocity.sqrMagnitude > 0.5f)
            body.MoveRotation(body.rotation *
                Quaternion.Euler(0, steer * steeringPower *
                factor * Time.fixedDeltaTime, 0));

        Vector3 local = transform.InverseTransformDirection(body.velocity);
        local.x = Mathf.Lerp(local.x, 0,
            grip * Time.fixedDeltaTime);
        body.velocity = transform.TransformDirection(local);
    }
}
