using UnityEditor;
using UnityEngine;
using Yarn.Unity;

public class YarnCommands : MonoBehaviour
{
    [YarnCommand("add_notification")]
    public static void AddNotification(string notificationNode)
    {
        PhoneManager.Instance.AddNotification(notificationNode);
    }

    [YarnCommand("change_background")]
    public static async Awaitable ChangeBackground(string backgroundName)
    {
        await UIManager.Instance.ChangeBackground(backgroundName);
    }

    [YarnCommand("close_game")]
    public static void CloseGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    [YarnCommand("decrease_stat")]
    public static void DecreaseStat(string statName, int decreaseAmount)
    {
        StatsManager.Instance.ChangeStatValue(statName, -decreaseAmount);
    }

    [YarnCommand("end_day")]
    public static void EndDay()
    {
        GameManager.Instance.EndDay();
    }

    [YarnCommand("enter_character")]
    public static void EnterCharacter(string characterName)
    {
        UIManager.Instance.ShowCharacter(characterName, true);
    }

    [YarnCommand("exit_character")]
    public static void ExitCharacter(string characterName)
    {
        UIManager.Instance.ShowCharacter(characterName, false);
    }

    [YarnCommand("increase_stat")]
    public static void IncreaseStat(string statName, int increaseAmount)
    {
        StatsManager.Instance.ChangeStatValue(statName, increaseAmount);
    }

    [YarnCommand("start_night")]
    public static void StartNight()
    {
        GameManager.Instance.StartNight();
    }

    [YarnCommand("unlock")]
    public static void Unlock(string location)
    {
        GameManager.Instance.Unlock(location);
    }
}
