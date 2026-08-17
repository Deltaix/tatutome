using UnityEngine;
using Yarn.Unity;

public class YarnCommands : MonoBehaviour
{
    [YarnCommand("change_background")]
    public static async Awaitable ChangeBackground(string backgroundName)
    {
        await UIManager.Instance.ChangeBackground(backgroundName);
    }
}
