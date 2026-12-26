using UnityEngine;

public class MountainVehicleController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Performance Stats")]
    public float motorTorque = 1500f;
    public float maxSteerAngle = 30f;
    public float maxSpeed = 25f;
    public float brakeForce = 3500f;
    public float tireGripMultiplier = 1.0f;

    [Header("Fuel System")]
    public float maxFuel = 100f;
    public float currentFuel = 100f;
    public float fuelBurnRate = 2.5f;

    [HideInInspector] public float touchThrottle = 0f;
    [HideInInspector] public float touchSteer = 0f;
    [HideInInspector] public bool touchBrake = false;

    private Rigidbody rb;
    private float startAltitude;
    private float highestAltitude;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.55f, 0);
        startAltitude = transform.position.y;
        highestAltitude = startAltitude;
        currentFuel = maxFuel;
        ApplyTireGrip();
    }

    public void RefillFuel()
    {
        currentFuel = maxFuel;
    }

    public float GetClimbedMeters()
    {
        return Mathf.Max(0f, transform.position.y - startAltitude);
    }

    public void ApplyTireGrip()
    {
        WheelCollider[] wheels = { frontLeftWheel, frontRightWheel, rearLeftWheel, rearRightWheel };
        foreach (WheelCollider w in wheels)
        {
            if (w == null) continue;
            WheelFrictionCurve fFriction = w.forwardFriction;
            fFriction.stiffness = tireGripMultiplier;
            w.forwardFriction = fFriction;

            WheelFrictionCurve sFriction = w.sidewaysFriction;
            sFriction.stiffness = tireGripMultiplier;
            w.sidewaysFriction = sFriction;
        }
    }

    void FixedUpdate()
    {
        float throttle = Mathf.Clamp(Input.GetAxis("Vertical") + touchThrottle, -1f, 1f);
        float steer = Mathf.Clamp(Input.GetAxis("Horizontal") + touchSteer, -1f, 1f);
        bool braking = Input.GetKey(KeyCode.Space) || touchBrake;

        if (Mathf.Abs(throttle) > 0.05f && currentFuel > 0f)
        {
            currentFuel -= Mathf.Abs(throttle) * fuelBurnRate * Time.fixedDeltaTime;
            currentFuel = Mathf.Max(0f, currentFuel);
        }

        if (currentFuel <= 0f)
        {
            throttle = 0f;
        }

        frontLeftWheel.steerAngle = steer * maxSteerAngle;
        frontRightWheel.steerAngle = steer * maxSteerAngle;

        float speed = rb.linearVelocity.magnitude;
        float currentTorque = (speed < maxSpeed) ? throttle * motorTorque : 0f;
        frontLeftWheel.motorTorque = currentTorque;
        frontRightWheel.motorTorque = currentTorque;
        rearLeftWheel.motorTorque = currentTorque;
        rearRightWheel.motorTorque = currentTorque;

        float currentBrake = braking ? brakeForce : 0f;
        frontLeftWheel.brakeTorque = currentBrake;
        frontRightWheel.brakeTorque = currentBrake;
        rearLeftWheel.brakeTorque = currentBrake;
        rearRightWheel.brakeTorque = currentBrake;

        if (transform.position.y > highestAltitude + 1f)
        {
            float gained = transform.position.y - highestAltitude;
            highestAltitude = transform.position.y;
            if (GameProgressionManager.Instance != null)
            {
                GameProgressionManager.Instance.AddClimbProgress(gained);
            }
        }
    }
}
