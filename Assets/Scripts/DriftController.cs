using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DriftController : MonoBehaviour
{
    public float driftScoreMultiplier = 10f;
    public float driftBeginThreshold = 1.5f; // lateral speed magnitude to consider a drift

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // compute lateral velocity (world -> local)
        Vector3 localVel = transform.InverseTransformDirection(rb.velocity);
        float lateralSpeed = Mathf.Abs(localVel.x);

        // Minimal hook: you can read this value to add score, VFX, or camera changes
        bool isDrifting = lateralSpeed > driftBeginThreshold && Input.GetKey(KeyCode.LeftShift);

        if (isDrifting)
        {
            float scoreDelta = lateralSpeed * driftScoreMultiplier * Time.deltaTime;
            // TODO: hook into scoring system
        }
    }
}