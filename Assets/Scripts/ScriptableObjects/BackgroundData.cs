using UnityEngine;

[CreateAssetMenu(fileName = "Backgrounds", menuName = "UI/Backgrounds")]
public class BackgroundData : ScriptableObject
{
    [System.Serializable]
    public struct BackgroundEntry
    {
        public string backgroundName;
        public Sprite sprite;
    }

    public BackgroundEntry[] backgrounds;
}
