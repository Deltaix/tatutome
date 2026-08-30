using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    private static StatsManager _instance;

    public static StatsManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<StatsManager>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("StatsManager");
                    _instance = singleton.AddComponent<StatsManager>();
                }
            }
            return _instance;
        }
    }

    private List<Stat> stats;
    private Dictionary<string, Stat> statByName;
    private Dictionary<StatType, List<Stat>> statByType;

    void Awake()
    {
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        InitializeVariables();
        InitializeStats();
    }

    private void InitializeVariables()
    {
        stats = new List<Stat>();
        statByName = new Dictionary<string, Stat>();
        statByType = new Dictionary<StatType, List<Stat>>();
    }

    private void InitializeStats()
    {
        stats.Add(new Stat(Utils.PERSONALITY_CHARM, StatType.Personality, 50));
        stats.Add(new Stat(Utils.PERSONALITY_DILIGENCE, StatType.Personality, 50));
        stats.Add(new Stat(Utils.PERSONALITY_GENTLENESS, StatType.Personality, 50));
        stats.Add(new Stat(Utils.PERSONALITY_INNOCENCE, StatType.Personality, 50));
        stats.Add(new Stat(Utils.PERSONALITY_SOCIABILITY, StatType.Personality, 50));

        stats.Add(new Stat(Utils.SKILL_ARTISTRY, StatType.Skill, 0));
        stats.Add(new Stat(Utils.SKILL_BOOKSMART, StatType.Skill, 0));
        stats.Add(new Stat(Utils.SKILL_FITNESS, StatType.Skill, 0));
        stats.Add(new Stat(Utils.SKILL_MUSICALITY, StatType.Skill, 0));
        stats.Add(new Stat(Utils.SKILL_TECH, StatType.Skill, 0));

        stats.Add(new Stat(Utils.ADAM_POINTS, StatType.Attraction, 0));
        stats.Add(new Stat(Utils.BELLAMY_POINTS, StatType.Attraction, 0));
        stats.Add(new Stat(Utils.JESSE_POINTS, StatType.Attraction, 0));
        stats.Add(new Stat(Utils.ROBIN_POINTS, StatType.Attraction, 0));
        stats.Add(new Stat(Utils.YUE_POINTS, StatType.Attraction, 0));

        foreach (Stat stat in stats)
        {
            statByName.Add(stat.Name, stat);

            StatType statType = stat.Type;
            if (!statByType.ContainsKey(statType))
            {
                statByType[statType] = new List<Stat>();
            }
            statByType[statType].Add(stat);
        }
    }

    public void ChangeStatValue(string statName, int increaseAmount)
    {
        Stat foundStat = FindStatByName(statName);
        if (foundStat != null)
        {
            Debug.Log("current value of " + foundStat.Name + " is " + foundStat.CurrentValue);
            foundStat.CurrentValue = foundStat.CurrentValue + increaseAmount;
            Debug.Log("new value of " + foundStat.Name + " is " + foundStat.CurrentValue);
        }
    }

    private Stat FindStatByName(string statName)
    {
        return stats.Find(x => x.Name == statName);
    }

    private class Stat
    {
        private string _name;
        public string Name
        {
            get => _name;
        }
        private StatType _type;
        public StatType Type
        {
            get => _type;
        }
        private int _currentValue;
        public int CurrentValue
        {
            get => _currentValue;
            set
            {
                if (value > _maxValue)
                {
                    _currentValue = _maxValue;
                }
                else if (value < _minValue)
                {
                    _currentValue = _minValue;
                }
                else
                {
                    _currentValue = value;
                }
            }
        }
        private int _minValue;
        private int _maxValue;

        public Stat(string statName, StatType statType, int statValue)
        {
            _name = statName;
            _type = statType;
            _currentValue = statValue;
            _minValue = 0;
            _maxValue = 100;
        }
    }

    public enum StatType
    {
        Personality,
        Skill,
        Attraction,
    }
}
