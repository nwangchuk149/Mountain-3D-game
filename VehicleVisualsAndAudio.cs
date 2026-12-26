using UnityEngine;

public class VehicleVisualsAndAudio : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider flCollider;
    public WheelCollider frCollider;
    public WheelCollider rlCollider;
    public WheelCollider rrCollider;

    [Header("3D Wheel Meshes")]
    public Transform flMesh;
    public Transform frMesh;
    public Transform rlMesh;
    public Transform rrMesh;

    [Header("Effects & Audio")]
    public ParticleSystem rearLeftDust;
    public ParticleSystem rearRightDust;
    public AudioSource engineAudio;
    public float minPitch = 0.75f;
    public float maxPitch = 2.1f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        UpdateWheelPose(flCollider, flMesh);
        UpdateWheelPose(frCollider, frMesh);
        UpdateWheelPose(rlCollider, rlMesh);
        UpdateWheelPose(rrCollider, rrMesh);

        UpdateDustAndSound();
    }

    void UpdateWheelPose(WheelCollider col, Transform mesh)
    {
        if (col == null || mesh == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }

    void UpdateDustAndSound()
    {
        float speed = rb != null ? rb.linearVelocity.magnitude : 0f;

        if (engineAudio != null)
        {
            float speedRatio = Mathf.Clamp01(speed / 28f);
            engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        }

        bool rlGrounded = rlCollider != null && rlCollider.isGrounded && speed > 2f;
        bool rrGrounded = rrCollider != null && rrCollider.isGrounded && speed > 2f;

        ToggleDust(rearLeftDust, rlGrounded);
        ToggleDust(rearRightDust, rrGrounded);
    }

    void ToggleDust(ParticleSystem ps, bool active)
    {
        if (ps == null) return;
        var emission = ps.emission;
        emission.enabled = active;
    }
}
