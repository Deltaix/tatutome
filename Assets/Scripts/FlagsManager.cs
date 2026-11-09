using System.Collections.Generic;
using UnityEngine;

public class FlagsManager : MonoBehaviour
{
    private static FlagsManager _instance;

    public static FlagsManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<FlagsManager>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("FlagsManager");
                    _instance = singleton.AddComponent<FlagsManager>();
                }
            }
            return _instance;
        }
    }

    private Dictionary<string, bool> flags;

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
        flags = new Dictionary<string, bool>();
    }

    private void InitializeStats()
    {
        flags.Add("met_adam", false);
        flags.Add("met_bellamy", false);
        flags.Add("tutorial_read", false);
    }

    public bool GetCurrentValue(string flagName)
    {
        return flags.ContainsKey(flagName) ? flags[flagName] : false;
    }

    public void SetFlag(string flagName)
    {
        if (flags.ContainsKey(flagName))
        {
            flags[flagName] = true;
        }
    }
}
