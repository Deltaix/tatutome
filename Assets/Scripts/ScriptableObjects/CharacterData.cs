using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "UI/Characters")]
public class CharacterData : ScriptableObject
{
    [System.Serializable]
    public struct CharacterEntry
    {
        public string characterName;
        public Sprite sprite;
    }

    public CharacterEntry[] characters;
}
