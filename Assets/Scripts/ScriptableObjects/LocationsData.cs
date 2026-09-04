using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Location", menuName = "Scriptable Objects/LocationsData")]
public class LocationsData : ScriptableObject
{
    [System.Serializable]
    public struct LocationEntry
    {
        public string locationName;
        public bool availableAtDay;
        public bool availableAtNight;
    }

    public LocationEntry[] locationsData;
}
