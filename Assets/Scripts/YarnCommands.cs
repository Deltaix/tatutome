using UnityEngine;
using Yarn.Unity;

public class YarnCommands : MonoBehaviour
{
    [YarnCommand("change_background")]
    public static async Awaitable ChangeBackground(string backgroundName)
    {
        await UIManager.Instance.ChangeBackground(backgroundName);
    }

    [YarnCommand("enter_character")]
    public static void EnterCharacter(string characterName)
    {
        UIManager.Instance.ShowCharacter(characterName, true);
    }
}
