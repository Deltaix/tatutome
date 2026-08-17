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
            statByName.Add(stat.GetName(), stat);

            StatType statType = stat.GetStatType();
            if (!statByType.ContainsKey(statType))
            {
                statByType[statType] = new List<Stat>();
            }
            statByType[statType].Add(stat);
        }
    }

    private class Stat
    {
        private string name;
        private StatType type;
        private int currentValue;
        private int minValue;
        private int maxValue;

        public Stat(string statName, StatType statType, int statValue)
        {
            name = statName;
            type = statType;
            currentValue = statValue;
            minValue = 0;
            maxValue = 100;
        }

        public string GetName()
        {
            return name;
        }

        public StatType GetStatType()
        {
            return type;
        }
    }

    public enum StatType
    {
        Personality,
        Skill,
        Attraction,
    }
}
