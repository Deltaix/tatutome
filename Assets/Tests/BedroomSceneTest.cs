using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class BedroomSceneTest
{
    [SetUp]
    public void SetUp()
    {
        SceneManager.LoadScene("BootScene");
    }

    [UnityTest]
    public IEnumerator BedroomScene_RendersImageCorrectly()
    {
        // Given - When
        yield return null;

        // Then
        GameObject backgroundObject = GameObject.Find("BedroomBackground");
        Assert.IsNotNull(backgroundObject, "BedroomBackground object should not be missing");

        Image imageComponent = backgroundObject.GetComponent<Image>();
        Assert.IsNotNull(imageComponent, "BedroomBackground object should have an Image component");

        string expectedSpriteName = "thumb-1920-1061724_0";
        Assert.AreEqual(expectedSpriteName, imageComponent.sprite.name, "Should be loading " + expectedSpriteName);
    }

    [UnityTest]
    public IEnumerator BedroomScene_RendersDayCounter()
    {
        // Given - When
        yield return null;

        // Then
        GameObject dayCounter = GameObject.Find("DayCounter");
        Assert.IsNotNull(dayCounter, "DayCounter object should not be missing");

        TextMeshProUGUI textComponent = dayCounter.GetComponent<TextMeshProUGUI>();
        Assert.IsNotNull(textComponent, "DayCounter should have a TextMeshProUGUI component");

        string expectedText = "Day 1";
        Assert.AreEqual(expectedText, textComponent.text, "Should display " + expectedText + " as text");
    }

    [UnityTest]
    public IEnumerator BedroomScene_RendersNextDayButton()
    {
        // Given - When
        yield return null;

        // Then
        GameObject nextDayButton = GameObject.Find("NextDayButton");
        Assert.IsNotNull(nextDayButton, "NextDayButton object should not be missing");

        Button button = nextDayButton.GetComponent<Button>();
        Assert.IsNotNull(button, "NextDayButton should have a button component");

        TextMeshProUGUI textComponent = nextDayButton.GetComponentInChildren<TextMeshProUGUI>();
        Assert.IsNotNull(textComponent, "NextDayButton should have a child component with a TextMeshProUGUI");

        string expectedText = "Next day";
        Assert.AreEqual(expectedText, textComponent.text, "Should display " + expectedText + " as text");
    }

    [UnityTest]
    public IEnumerator BedroomScene_WhenClickingNextDayButton_IncrementsDayCounter()
    {
        // Given
        yield return null;
        string defaultText = "Day 1";
        string expectedText = "Day 2";

        GameObject nextDayButton = GameObject.Find("NextDayButton");
        Button button = nextDayButton.GetComponent<Button>();

        GameObject dayCounter = GameObject.Find("DayCounter");
        TextMeshProUGUI dayText = dayCounter.GetComponent<TextMeshProUGUI>();
        Assert.AreEqual(defaultText, dayText.text, "Should be Day 1 by default, but is " + dayText.text);

        // When
        button.onClick.Invoke();
        yield return null;

        // Then
        dayCounter = GameObject.Find("DayCounter");
        dayText = dayCounter.GetComponent<TextMeshProUGUI>();
        Assert.AreEqual(expectedText, dayText.text, "Should have incremented the day counter, instead it shows " + dayText.text);
    }
}
