using UnityEngine;

/// <summary>
/// Builds an original, realistic-style snooker table prototype at runtime.
/// Add this component to an empty GameObject in a Unity scene and press Play.
/// No third-party assets are required.
/// </summary>
public class SnookerTableGenerator : MonoBehaviour
{
    [Header("Table dimensions (meters)")]
    [SerializeField] private float playingLength = 3.56f;
    [SerializeField] private float playingWidth = 1.78f;
    [SerializeField] private float ballRadius = 0.02625f;
    [SerializeField] private bool createBalls = true;
    [SerializeField] private bool createRoom = true;
    [SerializeField] private bool createCamera = true;

    private const float TableTopY = 0.78f;
    private const float RailWidth = 0.14f;
    private const float RailHeight = 0.12f;
    private const float PocketRadius = 0.075f;

    private Material feltMat, cushionMat, woodMat, woodLightMat, brassMat, pocketMat;
    private Material[] ballMats;

    private void Start()
    {
        CreateMaterials();
        BuildTable();
        if (createBalls) BuildBalls();
        if (createRoom) BuildRoom();
        if (createCamera) SetupCamera();
    }

    private void CreateMaterials()
    {
        feltMat = MakeMaterial("Tournament Green Cloth", new Color(0.025f, 0.34f, 0.075f), 0.05f, 0.05f);
        cushionMat = MakeMaterial("Green Cushion Rubber", new Color(0.018f, 0.22f, 0.045f), 0.08f, 0.08f);
        woodMat = MakeMaterial("Dark Polished Walnut", new Color(0.19f, 0.065f, 0.025f), 0.45f, 0.22f);
        woodLightMat = MakeMaterial("Walnut Edge Detail", new Color(0.34f, 0.14f, 0.045f), 0.4f, 0.18f);
        brassMat = MakeMaterial("Warm Brass Fittings", new Color(0.58f, 0.36f, 0.12f), 0.72f, 0.3f);
        pocketMat = MakeMaterial("Pocket Interior", new Color(0.012f, 0.009f, 0.008f), 0.05f, 0.02f);

        Color[] colors = {
            Color.white, new Color(0.92f, 0.035f, 0.025f), new Color(0.02f, 0.12f, 0.72f),
            new Color(0.94f, 0.78f, 0.025f), new Color(0.22f, 0.48f, 0.12f),
            new Color(0.42f, 0.08f, 0.48f), new Color(0.95f, 0.34f, 0.035f),
            new Color(0.06f, 0.06f, 0.065f)
        };
        ballMats = new Material[colors.Length];
        string[] names = { "Cue Ball", "Red", "Blue", "Yellow", "Green", "Brown", "Pink", "Black" };
        for (int i = 0; i < colors.Length; i++) ballMats[i] = MakeMaterial(names[i], colors[i], 0.12f, 0.42f);
    }

    private Material MakeMaterial(string materialName, Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        Material mat = new Material(shader) { name = materialName, color = color };
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    private void BuildTable()
    {
        float halfL = playingLength * 0.5f;
        float halfW = playingWidth * 0.5f;
        float outerL = playingLength + RailWidth * 2f;
        float outerW = playingWidth + RailWidth * 2f;

        // Solid cabinet and layered apron.
        AddBox("Table Cabinet", new Vector3(0, TableTopY - 0.12f, 0), new Vector3(outerL, 0.24f, outerW), woodMat);
        AddBox("Upper Walnut Moulding", new Vector3(0, TableTopY - 0.015f, 0), new Vector3(outerL + 0.035f, 0.055f, outerW + 0.035f), woodLightMat);
        AddBox("Lower Apron", new Vector3(0, TableTopY - 0.29f, 0), new Vector3(outerL - 0.12f, 0.13f, outerW - 0.12f), woodMat);
        AddBox("Apron Inlay", new Vector3(0, TableTopY - 0.24f, 0), new Vector3(outerL - 0.10f, 0.018f, outerW - 0.10f), brassMat);

        // Playing bed.
        AddBox("Green Playing Surface", new Vector3(0, TableTopY, 0), new Vector3(playingLength, 0.035f, playingWidth), feltMat);

        // Rails are split into sections to leave six open pockets.
        BuildLongRails(halfL, halfW);
        BuildEndRails(halfL, halfW);
        BuildPockets(halfL, halfW);
        BuildLegs(outerL, outerW);
        BuildBaulkMarkings(halfL, halfW);
    }

    private void BuildLongRails(float halfL, float halfW)
    {
        float zOffset = halfW + RailWidth * 0.5f;
        float endPocketGap = PocketRadius * 2.15f;
        float middleGap = PocketRadius * 2.0f;
        float segmentLength = (playingLength - endPocketGap * 2f - middleGap) * 0.5f;
        float centerOffset = (endPocketGap + segmentLength) * 0.5f;

        foreach (float side in new float[] { -1f, 1f })
        {
            float z = side * zOffset;
            AddBox("Side Rail - Left", new Vector3(-centerOffset, TableTopY + RailHeight * 0.48f, z), new Vector3(segmentLength, RailHeight, RailWidth), woodMat);
            AddBox("Side Rail - Right", new Vector3(centerOffset, TableTopY + RailHeight * 0.48f, z), new Vector3(segmentLength, RailHeight, RailWidth), woodMat);

            float cushionLength = segmentLength - 0.035f;
            AddBox("Side Cushion - Left", new Vector3(-centerOffset, TableTopY + RailHeight * 0.93f, z - side * (RailWidth * 0.34f)), new Vector3(cushionLength, RailHeight * 0.42f, RailWidth * 0.34f), cushionMat);
            AddBox("Side Cushion - Right", new Vector3(centerOffset, TableTopY + RailHeight * 0.93f, z - side * (RailWidth * 0.34f)), new Vector3(cushionLength, RailHeight * 0.42f, RailWidth * 0.34f), cushionMat);
        }
    }

    private void BuildEndRails(float halfL, float halfW)
    {
        float xOffset = halfL + RailWidth * 0.5f;
        float gap = PocketRadius * 2.1f;
        float segment = (playingWidth - gap * 2f) * 0.5f;
        float zCenter = (gap + segment) * 0.5f;

        foreach (float side in new float[] { -1f, 1f })
        {
            float x = side * xOffset;
            AddBox("End Rail - Near", new Vector3(x, TableTopY + RailHeight * 0.48f, -zCenter), new Vector3(RailWidth, RailHeight, segment), woodMat);
            AddBox("End Rail - Far", new Vector3(x, TableTopY + RailHeight * 0.48f, zCenter), new Vector3(RailWidth, RailHeight, segment), woodMat);
            AddBox("End Cushion - Near", new Vector3(x - side * RailWidth * 0.34f, TableTopY + RailHeight * 0.93f, -zCenter), new Vector3(RailWidth * 0.34f, RailHeight * 0.42f, segment - 0.035f), cushionMat);
            AddBox("End Cushion - Far", new Vector3(x - side * RailWidth * 0.34f, TableTopY + RailHeight * 0.93f, zCenter), new Vector3(RailWidth * 0.34f, RailHeight * 0.42f, segment - 0.035f), cushionMat);
        }
    }

    private void BuildPockets(float halfL, float halfW)
    {
        float dropY = TableTopY - 0.055f;
        float inset = 0.045f;
        for (int xSide = -1; xSide <= 1; xSide += 2)
        {
            for (int zSide = -1; zSide <= 1; zSide += 2)
                AddPocket("Corner Pocket", new Vector3(xSide * (halfL - inset), dropY, zSide * (halfW - inset)), PocketRadius * 1.08f);
            AddPocket("Middle Pocket", new Vector3(xSide * (halfL - 0.01f), dropY, 0), PocketRadius);
        }
    }

    private void AddPocket(string name, Vector3 position, float radius)
    {
        GameObject pocket = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pocket.name = name;
        pocket.transform.SetParent(transform, false);
        pocket.transform.position = position;
        pocket.transform.localScale = new Vector3(radius * 2f, 0.025f, radius * 2f);
        pocket.GetComponent<Renderer>().sharedMaterial = pocketMat;
        Destroy(pocket.GetComponent<Collider>());
        // Brass pocket rim gives the table a crafted tournament-table finish.
        GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rim.name = name + " Brass Rim";
        rim.transform.SetParent(transform, false);
        rim.transform.position = position + Vector3.up * 0.018f;
        rim.transform.localScale = new Vector3(radius * 2.28f, 0.012f, radius * 2.28f);
        rim.GetComponent<Renderer>().sharedMaterial = brassMat;
        Destroy(rim.GetComponent<Collider>());
    }

    private void BuildLegs(float outerL, float outerW)
    {
        float x = outerL * 0.39f;
        float z = outerW * 0.34f;
        foreach (float xs in new float[] { -1f, 1f })
        foreach (float zs in new float[] { -1f, 1f })
        {
            Vector3 p = new Vector3(xs * x, TableTopY - 0.54f, zs * z);
            AddBox("Carved Table Leg", p, new Vector3(0.25f, 0.82f, 0.25f), woodMat);
            AddBox("Leg Foot", p + Vector3.down * 0.39f, new Vector3(0.34f, 0.10f, 0.34f), woodLightMat);
            AddBox("Leg Brass Band", p + Vector3.up * 0.26f, new Vector3(0.27f, 0.025f, 0.27f), brassMat);
        }
    }

    private void BuildBaulkMarkings(float halfL, float halfW)
    {
        // Simple baulk line and D curve are subtle, flat markings on the cloth.
        float lineX = -halfL + playingLength * 0.20f;
        AddBox("Baulk Line", new Vector3(lineX, TableTopY + 0.019f, 0), new Vector3(0.008f, 0.002f, playingWidth * 0.96f), MakeMaterial("Baulk Line Cloth", new Color(0.60f, 0.76f, 0.58f), 0, 0.05f));
        int pieces = 24;
        float radius = playingWidth * 0.17f;
        Vector3 previous = new Vector3(lineX, TableTopY + 0.021f, -radius);
        for (int i = 1; i <= pieces; i++)
        {
            float angle = Mathf.PI * i / pieces;
            Vector3 next = new Vector3(lineX + radius * Mathf.Sin(angle), TableTopY + 0.021f, -radius * Mathf.Cos(angle));
            Vector3 mid = (previous + next) * 0.5f;
            Vector3 delta = next - previous;
            GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "D Marking Segment";
            mark.transform.SetParent(transform, false);
            mark.transform.position = mid;
            mark.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            mark.transform.localScale = new Vector3(0.006f, 0.002f, delta.magnitude);
            mark.GetComponent<Renderer>().sharedMaterial = feltMat;
            Destroy(mark.GetComponent<Collider>());
            previous = next;
        }
    }

    private void BuildBalls()
    {
        float y = TableTopY + ballRadius + 0.035f;
        float halfL = playingLength * 0.5f;
        float halfW = playingWidth * 0.5f;
        Vector3 cue = new Vector3(-playingLength * 0.30f, y, 0);
        AddBall("Cue Ball", cue, 0);

        float baulkX = -halfL + playingLength * 0.20f;
        AddBall("Yellow Ball", new Vector3(baulkX, y, -playingWidth * 0.17f), 3);
        AddBall("Green Ball", new Vector3(baulkX, y, playingWidth * 0.17f), 4);
        AddBall("Brown Ball", new Vector3(baulkX, y, 0), 5);
        AddBall("Blue Ball", new Vector3(0, y, 0), 2);
        AddBall("Pink Ball", new Vector3(playingLength * 0.25f, y, 0), 6);
        AddBall("Black Ball", new Vector3(halfL - playingLength * 0.12f, y, 0), 7);

        // Fifteen reds in a compact triangular rack.
        float rackX = playingLength * 0.32f;
        int redCount = 0;
        float spacing = ballRadius * 2.04f;
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col <= row; col++)
            {
                float z = (col - row * 0.5f) * spacing;
                AddBall("Red " + (++redCount), new Vector3(rackX + row * spacing * 0.86f, y, z), 1);
            }
        }
    }

    private void AddBall(string name, Vector3 position, int materialIndex)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = name;
        ball.transform.SetParent(transform, false);
        ball.transform.position = position;
        ball.transform.localScale = Vector3.one * ballRadius * 2f;
        ball.GetComponent<Renderer>().sharedMaterial = ballMats[materialIndex];
        SphereCollider collider = ball.GetComponent<SphereCollider>();
        collider.material = new PhysicMaterial(name + " Physics") { bounciness = 0.88f, dynamicFriction = 0.08f, staticFriction = 0.08f };
        Rigidbody body = ball.AddComponent<Rigidbody>();
        body.mass = 0.17f;
        body.drag = 0.12f;
        body.angularDrag = 0.08f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void BuildRoom()
    {
        Material floorMat = MakeMaterial("Midnight Blue Venue Floor", new Color(0.018f, 0.035f, 0.12f), 0.18f, 0.24f);
        Material wallMat = MakeMaterial("Deep Navy Backdrop", new Color(0.025f, 0.025f, 0.085f), 0.12f, 0.18f);
        AddBox("Venue Floor", new Vector3(0, -0.02f, 0), new Vector3(14f, 0.08f, 10f), floorMat);
        AddBox("Back Wall", new Vector3(0, 1.8f, playingWidth * 0.5f + 2.4f), new Vector3(10f, 3.8f, 0.16f), wallMat);
        AddBox("Back Wall Brass Accent", new Vector3(0, 1.35f, playingWidth * 0.5f + 2.29f), new Vector3(9.5f, 0.035f, 0.035f), brassMat);
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Snooker Table Camera");
            cam = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
        }
        cam.transform.position = new Vector3(-playingLength * 0.72f, 3.7f, -playingWidth * 1.85f);
        cam.transform.LookAt(new Vector3(0, TableTopY, 0));
        cam.fieldOfView = 42f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.012f, 0.018f, 0.045f);

        if (FindObjectOfType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Soft Table Lighting");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
        }
    }

    private GameObject AddBox(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(transform, false);
        box.transform.localPosition = position;
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }
}
