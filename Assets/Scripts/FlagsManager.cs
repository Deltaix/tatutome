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
        flags.Add(Utils.Flags.MET_ADAM, false);
        flags.Add(Utils.Flags.MET_BELLAMY, false);
        flags.Add(Utils.Flags.TUTORIAL_READ, false);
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
            if (flagName == Utils.Flags.TUTORIAL_READ)
            {
                GameManager.Instance.SignalTutorialRead();
            }
        }
    }
}
