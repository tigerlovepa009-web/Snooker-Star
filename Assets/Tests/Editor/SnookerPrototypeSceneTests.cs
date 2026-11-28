using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SnookerPrototypeSceneTests
{
    [Test]
    public void PrototypeSceneBuildsSixPocketsAndTwentyTwoEqualPhysicsBalls()
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/SnookerTablePrototype.unity", OpenSceneMode.Single);
        SnookerTableGenerator generator = Object.FindObjectOfType<SnookerTableGenerator>();
        Assert.IsNotNull(generator, "Scene must contain the table generator.");
        generator.BuildNow();

        int pockets = 0;
        Rigidbody[] balls = Object.FindObjectsOfType<Rigidbody>();
        foreach (Transform child in generator.transform)
            if (child.name == "Corner Pocket" || child.name == "Side Pocket") pockets++;

        Assert.AreEqual(SnookerTableGenerator.PocketCount, pockets, "Table should build six pockets.");
        Assert.AreEqual(SnookerTableGenerator.BallCount, balls.Length, "Table should build all 22 balls.");
        Assert.IsNotNull(GameObject.Find("Cue Ball"), "Cue ball should be present.");
        Assert.IsNotNull(GameObject.Find("Red 15"), "The full 15-ball red rack should be present.");
        Assert.IsNotNull(GameObject.Find("Black Ball"), "Black colour ball should be present.");
        float expectedDiameter = 0.02625f * 2f;
        foreach (Rigidbody ball in balls)
        {
            Assert.AreEqual(0.17f, ball.mass, 0.0001f, ball.name + " mass should be consistent.");
            Assert.AreEqual(expectedDiameter, ball.transform.localScale.x, 0.0001f, ball.name + " radius should be consistent.");
            Assert.IsNotNull(ball.GetComponent<SphereCollider>());
        }
        Assert.IsNotNull(Camera.main, "A main camera should be created.");
        Assert.IsNotNull(Camera.main.GetComponent<TableCameraController>(), "Camera should have orbit/zoom controls.");
    }
}
