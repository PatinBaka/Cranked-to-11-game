using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TransitionScreen : MonoBehaviour
{
    public static TransitionScreen instance { get; private set; }
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI blindText;
    [SerializeField] private Image blindIcon;

    Coroutine fadeRoutine;

    void Awake()
    {
        instance = this;
    }

    public void StartTransition(string blindName, Sprite sprite, float duration, Action action = null)
    {
        blindText.text = blindName;
        blindIcon.sprite = sprite;

        fadeRoutine = StartCoroutine(fade(duration, action));
    }
    public void StartTransition(string blindName, Sprite sprite, float duration, float fadeIn, Action action = null)
    {
        if (blindName == null) return;

        blindText.text = blindName;
        blindIcon.sprite = sprite;
        fadeRoutine = StartCoroutine(fade(duration, fadeIn, action));
    }

    IEnumerator fade(float duration, Action action = null)
    {
        float t1 = duration / 2;
        float t2 = duration / 2;

        group.alpha = 1;
        yield return null;


        while (t1 > 0)
        {
            t1 -= Time.deltaTime;
            yield return null;
        }
        while (t2 > 0)
        {
            t2 -= Time.deltaTime;
            group.alpha -= Time.deltaTime / (duration / 2);
            yield return null;
        }

        action?.Invoke();
        fadeRoutine = null;

    }
    IEnumerator fade(float duration, float fadeIn, Action action = null)
    {
        float t1 = fadeIn;
        float t2 = duration / 2;
        float t3 = duration / 2;
        while (t1 > 0)
        {
            t1 -= Time.deltaTime;
            group.alpha += Time.deltaTime / fadeIn;
            yield return null;
        }
        while (t2 > 0)
        {
            t2 -= Time.deltaTime;
            yield return null;
        }
        while (t3 > 0)
        {
            t3 -= Time.deltaTime;
            group.alpha -= Time.deltaTime / (duration / 2); ;
            yield return null;
        }
        group.alpha = 0;

        action?.Invoke();
        fadeRoutine = null;

    }

}
