using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController_Tuned : MonoBehaviour
{
    public enum TunePreset { Arcade, DriftFocused, GripFocused }

    [Header("Tuning")]
    public TunePreset preset = TunePreset.Arcade;
    public float acceleration = 2000f;
    public float maxSpeed = 45f;
    public float steering = 5f;
    public float gripFactor = 0.9f;      // lateral velocity multiplier when not drifting
    public float driftFactor = 0.6f;     // lateral velocity multiplier when drifting
    public float brakeForce = 3000f;
    public Vector3 centerOfMass = Vector3.zero;
    public KeyCode driftKey = KeyCode.LeftShift;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (centerOfMass != Vector3.zero) rb.centerOfMass = centerOfMass;
        ApplyPreset(preset);
    }

    void OnValidate()
    {
        ApplyPreset(preset);
    }

    void ApplyPreset(TunePreset p)
    {
        switch (p)
        {
            case TunePreset.Arcade:
                acceleration = 2000f;
                maxSpeed = 45f;
                steering = 5f;
                gripFactor = 0.9f;
                driftFactor = 0.6f;
                brakeForce = 3000f;
                break;
            case TunePreset.DriftFocused:
                acceleration = 1700f;
                maxSpeed = 50f;
                steering = 6f;
                gripFactor = 0.75f;
                driftFactor = 0.45f;
                brakeForce = 2200f;
                break;
            case TunePreset.GripFocused:
                acceleration = 2400f;
                maxSpeed = 60f;
                steering = 4.5f;
                gripFactor = 0.98f;
                driftFactor = 0.8f;
                brakeForce = 4200f;
                break;
        }
    }

    void FixedUpdate()
    {
        float accelInput = Input.GetAxis("Vertical");
        float steerInput = Input.GetAxis("Horizontal");
        bool drifting = Input.GetKey(driftKey);

        // Forward/backward force
        Vector3 force = transform.forward * accelInput * acceleration * Time.fixedDeltaTime;
        rb.AddForce(force, ForceMode.Force);

        // Simple braking (holds when pressing opposite direction)
        if (accelInput < -0.1f)
        {
            rb.AddForce(-transform.forward * brakeForce * Time.fixedDeltaTime, ForceMode.Force);
        }

        // Steering: apply yaw torque proportional to speed
        float speedFactor = Mathf.Clamp01(rb.velocity.magnitude / maxSpeed);
        float steerTorque = steerInput * steering * (0.5f + speedFactor);
        rb.AddTorque(0f, steerTorque, 0f, ForceMode.VelocityChange);

        // Lateral friction/drift behaviour
        Vector3 localVel = transform.InverseTransformDirection(rb.velocity);
        localVel.x *= drifting ? driftFactor : gripFactor;
        rb.velocity = transform.TransformDirection(localVel);

        // Clamp max speed
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 clamped = flatVel.normalized * maxSpeed;
            rb.velocity = new Vector3(clamped.x, rb.velocity.y, clamped.z);
        }
    }
}
