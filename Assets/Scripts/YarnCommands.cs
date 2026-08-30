using UnityEngine;
using Yarn.Unity;

public class YarnCommands : MonoBehaviour
{
    [YarnCommand("change_background")]
    public static async Awaitable ChangeBackground(string backgroundName)
    {
        await UIManager.Instance.ChangeBackground(backgroundName);
    }

    [YarnCommand("decrease_stat")]
    public static void DecreaseStat(string statName, int decreaseAmount)
    {
        StatsManager.Instance.ChangeStatValue(statName, -decreaseAmount);
    }

    [YarnCommand("enter_character")]
    public static void EnterCharacter(string characterName)
    {
        UIManager.Instance.ShowCharacter(characterName, true);
    }

    [YarnCommand("increase_stat")]
    public static void IncreaseStat(string statName, int increaseAmount)
    {
        StatsManager.Instance.ChangeStatValue(statName, increaseAmount);
    }
}
