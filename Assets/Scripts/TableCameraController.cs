using UnityEngine;

/// <summary>Orbit and zoom controls focused on the centre of the snooker table.</summary>
public sealed class TableCameraController : MonoBehaviour
{
    [SerializeField] private Vector3 focusPoint = new Vector3(0f, 0.78f, 0f);
    [SerializeField, Min(0.1f)] private float orbitSensitivity = 0.22f;
    [SerializeField, Min(0.1f)] private float zoomSensitivity = 0.8f;
    [SerializeField] private float minDistance = 2.6f;
    [SerializeField] private float maxDistance = 7.5f;
    [SerializeField] private float minVerticalAngle = 18f;
    [SerializeField] private float maxVerticalAngle = 72f;

    private float yaw;
    private float pitch = 48f;
    private float distance = 5.2f;
    private Vector2 previousTouchPosition;
    private float previousPinchDistance;

    private void Start()
    {
        Vector3 offset = transform.position - focusPoint;
        distance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
        if (offset.sqrMagnitude > 0.001f)
        {
            yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(Mathf.Asin(offset.y / offset.magnitude) * Mathf.Rad2Deg, minVerticalAngle, maxVerticalAngle);
        }
        ApplyCamera();
    }

    public void SetFocus(Vector3 target) { focusPoint = target; }

    private void LateUpdate()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began) previousTouchPosition = touch.position;
            else if (touch.phase == TouchPhase.Moved)
            {
                Vector2 delta = touch.position - previousTouchPosition;
                Orbit(delta);
                previousTouchPosition = touch.position;
            }
        }
        else if (Input.touchCount >= 2)
        {
            Touch first = Input.GetTouch(0);
            Touch second = Input.GetTouch(1);
            float currentPinch = Vector2.Distance(first.position, second.position);
            if (first.phase == TouchPhase.Began || second.phase == TouchPhase.Began)
                previousPinchDistance = currentPinch;
            else if (previousPinchDistance > 0f)
            {
                Zoom((previousPinchDistance - currentPinch) * 0.01f);
                previousPinchDistance = currentPinch;
            }
        }
        else
        {
            previousPinchDistance = 0f;
            if (Input.GetMouseButton(0)) Orbit(new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 18f);
            Zoom(-Input.mouseScrollDelta.y * zoomSensitivity);
        }
        ApplyCamera();
    }

    private void Orbit(Vector2 delta)
    {
        yaw += delta.x * orbitSensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * orbitSensitivity, minVerticalAngle, maxVerticalAngle);
    }

    private void Zoom(float amount) { distance = Mathf.Clamp(distance + amount, minDistance, maxDistance); }

    private void ApplyCamera()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = focusPoint + rotation * new Vector3(0f, 0f, -distance);
        transform.rotation = rotation;
    }
}
