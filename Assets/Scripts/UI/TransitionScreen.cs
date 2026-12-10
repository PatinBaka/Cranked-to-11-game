using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TransitionScreen : MonoBehaviour
{
    public static TransitionScreen instance { get; private set; }
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI blindText;
    [SerializeField] private Sprite blindIcon;

    Coroutine fadeRoutine;

    void Awake()
    {
        instance = this;
    }

    public void StartTransition(string blindName, float duration, Action action = null)
    {
        blindText.text = blindName;

        fadeRoutine = StartCoroutine(fade(duration, action));
    }

    IEnumerator fade(float duration, Action action = null)
    {
        float t1 = duration / 2;
        float t2 = duration / 2;

        group.alpha = 1;
        yield return null;

        group.alpha = 1;
        while (t1 > 0)
        {
            t1 -= Time.deltaTime;
            yield return null;
        }
        while (t2 > 0)
        {
            t2 -= Time.deltaTime;
            group.alpha -= 1 / duration / 2;
            yield return null;
        }

        action?.Invoke();
        fadeRoutine = null;

    }

}
