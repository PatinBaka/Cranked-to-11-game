using System;
using System.Collections;
using UnityEngine;

public class DelayManager : MonoBehaviour
{
    public static DelayManager instance { get; private set; }


    void Awake()
    {
        instance = this;
    }

    public void Delay(float time, Action action = null)
    {
        StartCoroutine(CountDelay(time, action));
    }
    IEnumerator CountDelay(float time, Action action = null)
    {
        float t = time;
        while (t > 0)
        {
            t -= Time.deltaTime;
            yield return null;
        }
        action?.Invoke();

    }
}
