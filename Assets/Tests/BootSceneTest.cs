using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;

public class BootSceneTest
{
    [SetUp]
    public void SetUp()
    {
        SceneManager.LoadScene("BootScene");
    }

    [UnityTest]
    public IEnumerator BootScene_LoadsBedroomSceneOnPlay()
    {
        // Given - When
        yield return null;

        // Then
        Assert.AreEqual("BedroomScene", SceneManager.GetActiveScene().name, "BootScene should load the BedroomScene on Play");
    }
}
