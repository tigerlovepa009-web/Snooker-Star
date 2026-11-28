using UnityEngine;

/// <summary>Simple prototype cue control: hold the left mouse button to charge, then release to shoot.</summary>
public sealed class SnookerCueController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float maxPower = 5f;
    [SerializeField, Min(0.1f)] private float chargingRate = 4f;
    [SerializeField] private float tableTopY = SnookerTableGenerator.TableTopY;
    private Rigidbody cueBall;
    private float power;
    private bool charging;

    private void Update()
    {
        if (cueBall == null)
        {
            GameObject cueObject = GameObject.Find("Cue Ball");
            if (cueObject != null) cueBall = cueObject.GetComponent<Rigidbody>();
        }
        if (cueBall == null) return;
        if (Input.GetMouseButtonDown(0)) { charging = true; power = 0f; }
        if (charging && Input.GetMouseButton(0)) power = Mathf.PingPong(Time.time * chargingRate, maxPower);
        if (charging && Input.GetMouseButtonUp(0)) { ShootAtPointer(); charging = false; }
    }

    private void ShootAtPointer()
    {
        Camera camera = Camera.main;
        if (camera == null) return;
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        Plane tablePlane = new Plane(Vector3.up, new Vector3(0f, tableTopY + 0.08f, 0f));
        if (!tablePlane.Raycast(ray, out float distance)) return;
        Vector3 direction = ray.GetPoint(distance) - cueBall.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
            cueBall.AddForce(direction.normalized * power, ForceMode.Impulse);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(12, 12, 360, 24), "Snooker prototype | Drag to orbit, wheel to zoom");
        GUI.Label(new Rect(12, 36, 360, 24), charging ? "Shot power: " + power.ToString("0.0") : "Hold and release left mouse to shoot");
    }
}
