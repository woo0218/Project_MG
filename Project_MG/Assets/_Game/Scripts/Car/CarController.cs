using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Speed")]
    public float maxSpeed = 52f;
    public float acceleration = 42f;
    public float brakeForce = 58f;
    public float reverseSpeed = 14f;
    public float hardBrakeForce = 92f;

    [Header("Handling")]
    public float turnSpeed = 128f;
    public float grip = 7.5f;
    public float drag = 1.6f;
    public float offTrackMultiplier = 0.46f;

    [Header("Ground Detection")]
    public LayerMask groundMask = ~0;
    public float groundRayHeight = 6f;
    public float groundRayDistance = 12f;
    public bool isOnTrack;
    public string groundName;

    private Rigidbody body;
    private float throttleInput;
    private float steerInput;
    private bool hardBrakeInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.mass = 780f;
        body.linearDamping = 0f;
        body.angularDamping = 4.5f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;
    }

private void Update()
    {
        throttleInput = 0f;
        steerInput = 0f;
        hardBrakeInput = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) throttleInput += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) throttleInput -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) steerInput -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) steerInput += 1f;
            hardBrakeInput = keyboard.spaceKey.isPressed;
        }
#else
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) throttleInput += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) throttleInput -= 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) steerInput -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) steerInput += 1f;
        hardBrakeInput = Input.GetKey(KeyCode.Space);
#endif
    }

    private void FixedUpdate()
    {
        UpdateTrackState();

        Vector3 forward = transform.forward;
        Vector3 velocity = body.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, forward);
        float speedAbs = Mathf.Abs(forwardSpeed);
        float surface = isOnTrack ? 1f : offTrackMultiplier;
        float currentMaxSpeed = maxSpeed * surface;
        float currentReverseSpeed = reverseSpeed * surface;

        if (throttleInput > 0.01f && forwardSpeed < currentMaxSpeed)
        {
            body.AddForce(forward * acceleration * throttleInput * surface, ForceMode.Acceleration);
        }
        else if (throttleInput < -0.01f)
        {
            if (forwardSpeed > 1f)
            {
                body.AddForce(-forward * brakeForce * surface, ForceMode.Acceleration);
            }
            else if (forwardSpeed > -currentReverseSpeed)
            {
                body.AddForce(forward * acceleration * throttleInput * 0.45f * surface, ForceMode.Acceleration);
            }
        }

        if (hardBrakeInput)
        {
            body.linearVelocity = Vector3.MoveTowards(body.linearVelocity, Vector3.zero, hardBrakeForce * Time.fixedDeltaTime);
        }

        ApplyGrip(forward);
        ApplyDrag(surface);
        ApplySteering(speedAbs, forwardSpeed);
        ClampSpeed(currentMaxSpeed, currentReverseSpeed, forward);
    }

private void UpdateTrackState()
    {
        Vector3 origin = transform.position + Vector3.up * groundRayHeight;
        RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, groundRayDistance, groundMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            groundName = hit.collider.name;
            Transform hitTransform = hit.collider.transform;
            string path = hitTransform.name;
            while (hitTransform.parent != null)
            {
                hitTransform = hitTransform.parent;
                path = hitTransform.name + "/" + path;
            }
            isOnTrack = path.Contains("RoadMesh") || path.Contains("Curbs") || path.Contains("FinishLine") || path.Contains("SectorMarkers");
            return;
        }

        groundName = "None";
        isOnTrack = false;
    }

    private void ApplyGrip(Vector3 forward)
    {
        Vector3 velocity = body.linearVelocity;
        Vector3 forwardVelocity = forward * Vector3.Dot(velocity, forward);
        Vector3 sideVelocity = velocity - forwardVelocity;
        float gripFactor = isOnTrack ? grip : grip * 0.55f;
        body.linearVelocity = forwardVelocity + Vector3.Lerp(sideVelocity, Vector3.zero, gripFactor * Time.fixedDeltaTime);
    }

    private void ApplyDrag(float surface)
    {
        float dragFactor = drag * (isOnTrack ? 1f : 2.8f);
        body.linearVelocity = Vector3.MoveTowards(body.linearVelocity, Vector3.zero, dragFactor * Time.fixedDeltaTime);
    }

    private void ApplySteering(float speedAbs, float forwardSpeed)
    {
        if (Mathf.Abs(steerInput) < 0.01f) return;

        float normalizedSpeed = Mathf.InverseLerp(0f, maxSpeed, speedAbs);
        float lowSpeedAssist = Mathf.Lerp(0.25f, 1f, normalizedSpeed);
        float direction = forwardSpeed >= -0.5f ? 1f : -1f;
        float turn = steerInput * turnSpeed * lowSpeedAssist * direction * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, turn, 0f));
    }

    private void ClampSpeed(float currentMaxSpeed, float currentReverseSpeed, Vector3 forward)
    {
        float forwardSpeed = Vector3.Dot(body.linearVelocity, forward);
        if (forwardSpeed > currentMaxSpeed)
        {
            Vector3 sideVelocity = body.linearVelocity - forward * forwardSpeed;
            body.linearVelocity = forward * currentMaxSpeed + sideVelocity;
        }
        else if (forwardSpeed < -currentReverseSpeed)
        {
            Vector3 sideVelocity = body.linearVelocity - forward * forwardSpeed;
            body.linearVelocity = -forward * currentReverseSpeed + sideVelocity;
        }
    }
}
