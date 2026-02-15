using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleAI : MonoBehaviour
{
    public Transform[] waypoints;
    public float waypointTolerance = 2f;
    public float maxSteer = 1f;
    public float throttle = 0.8f;

    int index = 0;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[index];
        Vector3 dir = (target.position - transform.position).normalized;
        Vector3 localDir = transform.InverseTransformDirection(dir);

        float steer = Mathf.Clamp(localDir.x, -maxSteer, maxSteer);

        // Simple forward force
        rb.AddForce(transform.forward * throttle * 500f * Time.fixedDeltaTime, ForceMode.Force);

        // Simple steering torque
        rb.AddTorque(0f, steer * 2f, 0f, ForceMode.VelocityChange);

        if (Vector3.Distance(transform.position, target.position) < waypointTolerance)
        {
            index = (index + 1) % waypoints.Length;
        }
    }
}