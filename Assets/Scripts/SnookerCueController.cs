using UnityEngine;

/// <summary>
/// Tiny cue-shot controller for the generated snooker prototype.
/// Attach to the generated SnookerTableGenerator object or any active scene object.
/// </summary>
public class SnookerCueController : MonoBehaviour
{
    [SerializeField] private float maxPower = 5f;
    [SerializeField] private float chargingRate = 4f;
    [SerializeField] private float shotHeight = 0.06f;

    private Rigidbody selectedBall;
    private float shotPower;
    private bool charging;

    private void Start()
    {
        FindCueBall();
    }

    private void Update()
    {
        if (selectedBall == null)
        {
            FindCueBall();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            charging = true;
            shotPower = 0f;
        }

        if (Input.GetMouseButton(0) && charging)
        {
            shotPower = Mathf.PingPong(Time.time * chargingRate, maxPower);
        }

        if (Input.GetMouseButtonUp(0) && charging)
        {
            ShootAtMousePosition();
            charging = false;
        }

        if (selectedBall.velocity.sqrMagnitude < 0.0001f)
            selectedBall.angularVelocity = Vector3.Lerp(selectedBall.angularVelocity, Vector3.zero, Time.deltaTime * 8f);
    }

    private void FindCueBall()
    {
        GameObject cueBall = GameObject.Find("Cue Ball");
        if (cueBall != null)
            selectedBall = cueBall.GetComponent<Rigidbody>();
    }

    private void ShootAtMousePosition()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane tablePlane = new Plane(Vector3.up, new Vector3(0f, 0.78f + shotHeight, 0f));
        if (!tablePlane.Raycast(ray, out float distance))
            return;

        Vector3 aimPoint = ray.GetPoint(distance);
        Vector3 direction = (aimPoint - selectedBall.position);
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.02f)
            return;

        selectedBall.AddForce(direction.normalized * shotPower, ForceMode.V impulse);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(14, 14, 320, 28), "Snooker Prototype — hold left mouse to aim power");
        GUI.Label(new Rect(14, 42, 320, 28), charging ? $"Shot power: {shotPower:0.00}" : "Release to shoot at the mouse target");
    }
}
