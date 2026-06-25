using UnityEngine;
using Yarn.Unity;

public class StatsReader : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;

    public float GetStat(string statName)
    {
        dialogueRunner.VariableStorage
            .TryGetValue<float>("$" + statName, out float value);

        return value;
    }
}