using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DelayedEventSequence : MonoBehaviour
{
    [System.Serializable]
    public class DelayedEvent
    {
        [Min(0)]
        public float delay;

        public UnityEvent action;
    }

    [SerializeField]
    private List<DelayedEvent> events = new();

    public void Execute()
    {
        StartCoroutine(ExecuteSequence());
    }

    private IEnumerator ExecuteSequence()
    {
        foreach (var e in events)
        {
            if (e.delay > 0)
                yield return new WaitForSeconds(e.delay);

            e.action?.Invoke();
        }
    }
}