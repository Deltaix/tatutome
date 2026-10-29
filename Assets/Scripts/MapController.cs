using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapController : MonoBehaviour
{
    [SerializeField]
    private LocationsData locationsDatabase;

    [SerializeField]
    private List<Button> locationsButtons;
    private List<Location> locations;

    void Start()
    {
        InitializeLocations();
    }

    private void InitializeLocations()
    {
        locations = new List<Location>();
        foreach (LocationsData.LocationEntry location in locationsDatabase.locationsData)
        {
            locations.Add(
                new Location(
                    location.locationName,
                    FindButtonByName(location.locationName),
                    location.availableAtDay,
                    location.availableAtNight
                )
            );
        }
    }

    public void Unlock(string name)
    {
        Location locationFound = FindByName(Utils.FirstCharacterToUpper(name));
        locationFound.Unlocked = true;
        RefreshMap();
    }

    public void RefreshMap()
    {
        bool isDaytime = GameManager.Instance.IsDay();

        foreach (Location location in locations)
        {
            if (location.Unlocked)
            {
                bool isCorrectTime =
                    (isDaytime && location.AvailableAtDay)
                    || (!isDaytime && location.AvailableAtNight);

                location.MapButton.gameObject.SetActive(isCorrectTime);
            }
            else
            {
                location.MapButton.gameObject.SetActive(false);
            }
        }
    }

    public void ToggleTime(string name, bool isDay)
    {
        Location locationFound = FindByName(Utils.FirstCharacterToUpper(name));
        if (isDay)
        {
            locationFound.AvailableAtDay = !locationFound.AvailableAtDay;
        }
        else
        {
            locationFound.AvailableAtNight = !locationFound.AvailableAtNight;
        }
    }

    private Location FindByName(string name)
    {
        return locations.Find(x => x.Name == name);
    }

    private Button FindButtonByName(string name)
    {
        return locationsButtons.Find(x => x.name == name);
    }

    public class Location
    {
        private string _name;
        public string Name
        {
            get => _name;
        }
        private Button _mapButton;
        public Button MapButton
        {
            get => _mapButton;
            set => _mapButton = value;
        }
        private bool _availableAtDay;
        public bool AvailableAtDay
        {
            get => _availableAtDay;
            set => _availableAtDay = value;
        }
        private bool _availableAtNight;
        public bool AvailableAtNight
        {
            get => _availableAtNight;
            set => _availableAtNight = value;
        }
        private bool _unlocked;
        public bool Unlocked
        {
            get => _unlocked;
            set => _unlocked = value;
        }

        public Location(string name, Button button, bool availableAtDay, bool availableAtNight)
        {
            _name = name;
            _mapButton = button;
            _availableAtDay = availableAtDay;
            _availableAtNight = availableAtNight;
            _unlocked = false;
        }
    }
}
