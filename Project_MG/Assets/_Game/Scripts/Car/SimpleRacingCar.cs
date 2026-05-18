using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleRacingCar : MonoBehaviour
{
    public float maxSpeed = 18f;
    public float acceleration = 22f;
    public float deceleration = 18f;
    public float friction = 5f;
    public float turnSpeed = 135f;
    public float offTrackFriction = 0.38f;

    private Rigidbody body;
    private int trackZoneContacts;

    public bool IsOnTrack => trackZoneContacts > 0;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;
    }

    private void FixedUpdate()
    {
        if (RaceManager.Instance != null && !RaceManager.Instance.CanDrive)
        {
            body.linearVelocity = Vector3.Lerp(body.linearVelocity, Vector3.zero, Time.fixedDeltaTime * deceleration);
            return;
        }

        float throttle = Input.GetAxisRaw("Vertical");
        float steering = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.W)) throttle = 1f;
        if (Input.GetKey(KeyCode.S)) throttle = -1f;
        if (Input.GetKey(KeyCode.A)) steering = -1f;
        if (Input.GetKey(KeyCode.D)) steering = 1f;

        Vector3 forward = transform.forward;
        Vector3 velocity = body.linearVelocity;
        float speed = velocity.magnitude;
        float surfaceMultiplier = IsOnTrack ? 1f : offTrackFriction;

        if (Mathf.Abs(throttle) > 0.01f)
        {
            body.AddForce(forward * throttle * acceleration * surfaceMultiplier, ForceMode.Acceleration);
        }
        else
        {
            body.linearVelocity = Vector3.Lerp(velocity, Vector3.zero, Time.fixedDeltaTime * friction);
        }

        if (speed > 0.5f && Mathf.Abs(steering) > 0.01f)
        {
            float direction = Vector3.Dot(velocity.normalized, forward) >= 0f ? 1f : -1f;
            float turn = steering * turnSpeed * direction * Time.fixedDeltaTime;
            body.MoveRotation(body.rotation * Quaternion.Euler(0f, turn, 0f));
        }

        float cappedSpeed = maxSpeed * surfaceMultiplier;
        if (body.linearVelocity.magnitude > cappedSpeed)
        {
            body.linearVelocity = body.linearVelocity.normalized * cappedSpeed;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TrackZone")) trackZoneContacts++;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("TrackZone")) trackZoneContacts = Mathf.Max(0, trackZoneContacts - 1);
    }
}
