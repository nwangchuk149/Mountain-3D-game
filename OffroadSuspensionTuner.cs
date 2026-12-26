using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OffroadSuspensionTuner : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Offroad Suspension Settings")]
    public float suspensionDistance = 0.35f;
    public float springStiffness = 38000f;
    public float damperStrength = 4800f;
    public float antiRollForce = 8500f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ConfigureWheel(frontLeft);
        ConfigureWheel(frontRight);
        ConfigureWheel(rearLeft);
        ConfigureWheel(rearRight);
    }

    void ConfigureWheel(WheelCollider wc)
    {
        if (wc == null) return;
        wc.suspensionDistance = suspensionDistance;

        JointSpring spring = wc.suspensionSpring;
        spring.spring = springStiffness;
        spring.damper = damperStrength;
        spring.targetPosition = 0.5f;
        wc.suspensionSpring = spring;
    }

    void FixedUpdate()
    {
        ApplyAntiRoll(frontLeft, frontRight);
        ApplyAntiRoll(rearLeft, rearRight);
    }

    void ApplyAntiRoll(WheelCollider wheelL, WheelCollider wheelR)
    {
        if (wheelL == null || wheelR == null) return;

        WheelHit hit;
        float travelL = 1.0f;
        float travelR = 1.0f;

        bool groundedL = wheelL.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-wheelL.transform.InverseTransformPoint(hit.point).y - wheelL.radius) / wheelL.suspensionDistance;

        bool groundedR = wheelR.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-wheelR.transform.InverseTransformPoint(hit.point).y - wheelR.radius) / wheelR.suspensionDistance;

        float antiRoll = (travelL - travelR) * antiRollForce;

        if (groundedL)
            rb.AddForceAtPosition(wheelL.transform.up * -antiRoll, wheelL.transform.position);
        if (groundedR)
            rb.AddForceAtPosition(wheelR.transform.up * antiRoll, wheelR.transform.position);
    }
}
