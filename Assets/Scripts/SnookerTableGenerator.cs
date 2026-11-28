using UnityEngine;

/// <summary>Builds an original, asset-free snooker table prototype from Unity primitives.</summary>
public sealed class SnookerTableGenerator : MonoBehaviour
{
    [Header("Playing area (metres)")]
    [SerializeField, Min(2f)] private float playingLength = 3.56f;
    [SerializeField, Min(1f)] private float playingWidth = 1.78f;
    [SerializeField, Min(0.01f)] private float ballRadius = 0.02625f;
    [SerializeField] private bool createVenue = true;
    [SerializeField] private bool createCamera = true;

    public const float TableTopY = 0.78f;
    public const int PocketCount = 6;
    public const int BallCount = 22;
    private const float RailWidth = 0.14f;
    private const float RailHeight = 0.12f;
    private const float PocketRadius = 0.085f;

    private Material felt, cushion, walnut, walnutTrim, brass, pocket;
    private Material[] ballMaterials;
    private bool built;

    private void Start() { BuildNow(); }

    /// <summary>Builds the table once. Public to allow editor validation and prototype tests.</summary>
    public void BuildNow()
    {
        if (built) return;
        built = true;
        CreateMaterials();
        BuildTable();
        BuildBalls();
        if (createVenue) BuildVenue();
        if (createCamera) SetupCamera();
        ValidatePrototype();
    }

    private void CreateMaterials()
    {
        felt = MakeMaterial("Deep tournament green cloth", new Color(0.025f, 0.28f, 0.105f), 0.02f, 0.12f);
        cushion = MakeMaterial("Green cushion rubber", new Color(0.025f, 0.19f, 0.065f), 0.02f, 0.08f);
        walnut = MakeMaterial("Dark walnut", new Color(0.20f, 0.075f, 0.035f), 0.18f, 0.28f);
        walnutTrim = MakeMaterial("Warm walnut trim", new Color(0.38f, 0.17f, 0.065f), 0.2f, 0.3f);
        brass = MakeMaterial("Brushed brass", new Color(0.64f, 0.43f, 0.16f), 0.65f, 0.34f);
        pocket = MakeMaterial("Pocket shadow", new Color(0.008f, 0.009f, 0.012f), 0.02f, 0.04f);
        Color[] colors =
        {
            Color.white, new Color(0.78f, 0.035f, 0.025f), new Color(0.025f, 0.16f, 0.72f),
            new Color(0.96f, 0.77f, 0.06f), new Color(0.12f, 0.43f, 0.16f),
            new Color(0.36f, 0.14f, 0.075f), new Color(0.88f, 0.27f, 0.48f), new Color(0.025f, 0.025f, 0.03f)
        };
        ballMaterials = new Material[colors.Length];
        string[] names = { "Cue", "Red", "Blue", "Yellow", "Green", "Brown", "Pink", "Black" };
        for (int i = 0; i < colors.Length; i++)
            ballMaterials[i] = MakeMaterial(names[i] + " ball", colors[i], 0.05f, 0.62f);
    }

    private static Material MakeMaterial(string materialName, Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Diffuse");
        Material material = new Material(shader) { name = materialName, color = color };
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        return material;
    }

    private void BuildTable()
    {
        float halfLength = playingLength * 0.5f;
        float halfWidth = playingWidth * 0.5f;
        float outerLength = playingLength + RailWidth * 2f;
        float outerWidth = playingWidth + RailWidth * 2f;

        AddBox("Table cabinet", new Vector3(0, TableTopY - 0.12f, 0), new Vector3(outerLength, 0.24f, outerWidth), walnut);
        AddBox("Lower apron", new Vector3(0, TableTopY - 0.29f, 0), new Vector3(outerLength - 0.12f, 0.13f, outerWidth - 0.12f), walnut);
        AddBox("Brass apron inlay", new Vector3(0, TableTopY - 0.235f, 0), new Vector3(outerLength - 0.13f, 0.012f, outerWidth - 0.13f), brass);
        AddBox("Walnut table edge", new Vector3(0, TableTopY - 0.014f, 0), new Vector3(outerLength + 0.025f, 0.045f, outerWidth + 0.025f), walnutTrim);
        AddBox("Playing bed", new Vector3(0, TableTopY - 0.024f, 0), new Vector3(playingLength, 0.048f, playingWidth), felt);

        BuildLongRails(halfLength, halfWidth);
        BuildEndRails(halfLength, halfWidth);
        BuildPockets(halfLength, halfWidth);
        BuildLegs(outerLength, outerWidth);
        BuildBaulkMarkings(halfLength);
        AddBox("Table underside", new Vector3(0, TableTopY - 0.36f, 0), new Vector3(outerLength - 0.16f, 0.12f, outerWidth - 0.16f), walnut);
    }

    private void BuildLongRails(float halfLength, float halfWidth)
    {
        float endGap = PocketRadius * 2.2f;
        float middleGap = PocketRadius * 2.05f;
        float segmentLength = (playingLength - endGap * 2f - middleGap) * 0.5f;
        float center = (endGap + segmentLength) * 0.5f;
        foreach (int side in new[] { -1, 1 })
        {
            float z = side * (halfWidth + RailWidth * 0.5f);
            foreach (int end in new[] { -1, 1 })
            {
                AddBox("Long wooden rail", new Vector3(end * center, TableTopY + RailHeight * 0.45f, z), new Vector3(segmentLength, RailHeight, RailWidth), walnut);
                AddBox("Long green cushion", new Vector3(end * center, TableTopY + RailHeight * 0.88f, z - side * RailWidth * 0.34f), new Vector3(segmentLength - 0.025f, RailHeight * 0.34f, RailWidth * 0.30f), cushion);
            }
        }
    }

    private void BuildEndRails(float halfLength, float halfWidth)
    {
        float gap = PocketRadius * 2.15f;
        float segment = (playingWidth - gap * 2f) * 0.5f;
        float center = (gap + segment) * 0.5f;
        foreach (int side in new[] { -1, 1 })
        foreach (int end in new[] { -1, 1 })
        {
            float x = side * (halfLength + RailWidth * 0.5f);
            AddBox("End wooden rail", new Vector3(x, TableTopY + RailHeight * 0.45f, end * center), new Vector3(RailWidth, RailHeight, segment), walnut);
            AddBox("End green cushion", new Vector3(x - side * RailWidth * 0.34f, TableTopY + RailHeight * 0.88f, end * center), new Vector3(RailWidth * 0.30f, RailHeight * 0.34f, segment - 0.025f), cushion);
        }
    }

    private void BuildPockets(float halfLength, float halfWidth)
    {
        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
                AddPocket("Corner Pocket", new Vector3(x * (halfLength - 0.035f), TableTopY + 0.001f, z * (halfWidth - 0.035f)), PocketRadius * 1.12f);
            AddPocket("Side Pocket", new Vector3(x * (halfLength - 0.015f), TableTopY + 0.001f, 0), PocketRadius);
        }
    }

    private void AddPocket(string name, Vector3 position, float radius)
    {
        GameObject hole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        hole.name = name;
        hole.transform.SetParent(transform, false);
        hole.transform.localPosition = position;
        hole.transform.localScale = new Vector3(radius * 1.65f, 0.008f, radius * 1.65f);
        hole.GetComponent<Renderer>().sharedMaterial = pocket;
        Destroy(hole.GetComponent<Collider>());
        GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rim.name = name + " brass rim";
        rim.transform.SetParent(transform, false);
        rim.transform.localPosition = position + Vector3.up * 0.007f;
        rim.transform.localScale = new Vector3(radius * 2f, 0.006f, radius * 2f);
        rim.GetComponent<Renderer>().sharedMaterial = brass;
        Destroy(rim.GetComponent<Collider>());
    }

    private void BuildLegs(float outerLength, float outerWidth)
    {
        foreach (int x in new[] { -1, 1 })
        foreach (int z in new[] { -1, 1 })
        {
            Vector3 position = new Vector3(x * outerLength * 0.39f, 0.32f, z * outerWidth * 0.34f);
            AddBox("Walnut table leg", position, new Vector3(0.24f, 0.64f, 0.24f), walnut);
            AddBox("Brass leg band", position + Vector3.up * 0.20f, new Vector3(0.255f, 0.022f, 0.255f), brass);
            AddBox("Walnut foot", position + Vector3.down * 0.30f, new Vector3(0.32f, 0.08f, 0.32f), walnutTrim);
        }
    }

    private void BuildBaulkMarkings(float halfLength)
    {
        Material lineMaterial = MakeMaterial("Baulk line chalk", new Color(0.70f, 0.82f, 0.65f), 0f, 0.1f);
        float lineX = -halfLength + playingLength * 0.20f;
        AddBox("Baulk line", new Vector3(lineX, TableTopY + 0.002f, 0), new Vector3(0.008f, 0.003f, playingWidth * 0.96f), lineMaterial);
        float radius = playingWidth * 0.17f;
        Vector3 previous = new Vector3(lineX, TableTopY + 0.003f, -radius);
        const int pieces = 32;
        for (int i = 1; i <= pieces; i++)
        {
            float angle = Mathf.PI * i / pieces;
            Vector3 next = new Vector3(lineX + radius * Mathf.Sin(angle), TableTopY + 0.003f, -radius * Mathf.Cos(angle));
            Vector3 delta = next - previous;
            GameObject piece = AddBox("D marking", (previous + next) * 0.5f, new Vector3(0.006f, 0.003f, delta.magnitude), lineMaterial);
            piece.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            previous = next;
        }
    }

    private void BuildBalls()
    {
        float y = TableTopY + ballRadius;
        float halfLength = playingLength * 0.5f;
        float baulkX = -halfLength + playingLength * 0.20f;
        AddBall("Cue Ball", new Vector3(-playingLength * 0.30f, y, 0), 0);
        AddBall("Yellow Ball", new Vector3(baulkX, y, -playingWidth * 0.17f), 3);
        AddBall("Green Ball", new Vector3(baulkX, y, playingWidth * 0.17f), 4);
        AddBall("Brown Ball", new Vector3(baulkX, y, 0), 5);
        AddBall("Blue Ball", new Vector3(0, y, 0), 2);
        AddBall("Pink Ball", new Vector3(playingLength * 0.25f, y, 0), 6);
        AddBall("Black Ball", new Vector3(halfLength - playingLength * 0.12f, y, 0), 7);
        float spacing = ballRadius * 2.04f;
        float rackX = playingLength * 0.32f;
        int number = 0;
        for (int row = 0; row < 5; row++)
        for (int col = 0; col <= row; col++)
        {
            Vector3 position = new Vector3(rackX + row * spacing * 0.87f, y, (col - row * 0.5f) * spacing);
            AddBall("Red " + (++number), position, 1);
        }
    }

    private void AddBall(string name, Vector3 position, int materialIndex)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = name;
        ball.transform.SetParent(transform, false);
        ball.transform.localPosition = position;
        ball.transform.localScale = Vector3.one * (ballRadius * 2f);
        ball.GetComponent<Renderer>().sharedMaterial = ballMaterials[materialIndex];
        SphereCollider sphere = ball.GetComponent<SphereCollider>();
        sphere.material = new PhysicMaterial("Snooker ball") { bounciness = 0.88f, bounceCombine = PhysicMaterialCombine.Average, dynamicFriction = 0.08f, staticFriction = 0.08f, frictionCombine = PhysicMaterialCombine.Average };
        Rigidbody body = ball.AddComponent<Rigidbody>();
        body.mass = 0.17f;
        body.drag = 0.08f;
        body.angularDrag = 0.04f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void BuildVenue()
    {
        Material floor = MakeMaterial("Midnight blue venue", new Color(0.025f, 0.04f, 0.09f), 0.05f, 0.18f);
        AddBox("Venue floor", new Vector3(0, -0.12f, 0), new Vector3(16f, 0.2f, 12f), floor);
        AddBox("Venue backdrop", new Vector3(0, 2.4f, 4.1f), new Vector3(12f, 5f, 0.18f), floor);
    }

    private void SetupCamera()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Snooker Table Camera");
            camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
        }
        camera.transform.position = new Vector3(-playingLength * 0.78f, 3.35f, -playingWidth * 1.75f);
        camera.transform.LookAt(new Vector3(0, TableTopY, 0));
        camera.fieldOfView = 42f;
        camera.nearClipPlane = 0.03f;
        camera.backgroundColor = new Color(0.018f, 0.025f, 0.055f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        if (camera.GetComponent<TableCameraController>() == null)
            camera.gameObject.AddComponent<TableCameraController>().SetFocus(new Vector3(0, TableTopY, 0));

        if (FindObjectOfType<Light>() == null)
        {
            GameObject keyObject = new GameObject("Soft venue key light");
            Light key = keyObject.AddComponent<Light>();
            key.type = LightType.Directional;
            key.intensity = 1.0f;
            key.color = new Color(1f, 0.91f, 0.76f);
            keyObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            GameObject fillObject = new GameObject("Soft venue fill light");
            Light fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.35f;
            fill.color = new Color(0.66f, 0.78f, 1f);
            fillObject.transform.rotation = Quaternion.Euler(28f, 145f, 0f);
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

    private void ValidatePrototype()
    {
        int pockets = 0;
        int balls = 0;
        foreach (Transform child in transform)
        {
            if (child.name == "Corner Pocket" || child.name == "Side Pocket") pockets++;
            if (child.GetComponent<Rigidbody>() != null) balls++;
        }
        if (pockets != PocketCount || balls != BallCount)
            Debug.LogError("Snooker prototype validation failed: expected 6 pockets and 22 balls; found " + pockets + " pockets and " + balls + " balls.", this);
        else
            Debug.Log("Snooker prototype ready: table built with 6 pockets and 22 equal-radius Rigidbody balls.", this);
    }
}
