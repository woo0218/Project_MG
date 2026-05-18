using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TopDownCameraFollow : MonoBehaviour
{
    public Transform followTarget;
    public bool useOrthographic = false;
    public float height = 95f;
    public float orthographicSize = 82f;
    public float fieldOfView = 42f;
    public float smoothSpeed = 6.5f;
    public Vector3 angle = new Vector3(72f, 0f, 0f);
    public bool followRotation;
    public float rotationSmoothSpeed = 5f;
    public Vector3 lookAheadOffset = new Vector3(0f, 0f, 18f);

    private Camera followCamera;

    private void Awake()
    {
        followCamera = GetComponent<Camera>();
        followCamera.orthographic = useOrthographic;
    }

    private void LateUpdate()
    {
        if (!followCamera) followCamera = GetComponent<Camera>();
        followCamera.orthographic = useOrthographic;
        if (useOrthographic) followCamera.orthographicSize = orthographicSize;
        else followCamera.fieldOfView = fieldOfView;

        if (!followTarget) return;

        Quaternion targetRotation = Quaternion.Euler(angle);
        if (followRotation)
        {
            targetRotation = Quaternion.Euler(angle.x, followTarget.eulerAngles.y, angle.z);
        }

        Vector3 ahead = followRotation ? followTarget.TransformDirection(lookAheadOffset) : lookAheadOffset;
        Vector3 targetPosition = followTarget.position + ahead + targetRotation * new Vector3(0f, 0f, -height);
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSmoothSpeed);
    }
}
