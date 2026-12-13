using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance { get; private set; }
    public AudioView prefab;
    public List<AudioView> views = new List<AudioView>();

    void Awake()
    {
        instance = this;
    }

    public void PlaySound(AudioClip clip, float volume, bool ignoreTime = false)
    {
        if (clip == null) return;
        AudioView audio = Instantiate
        (prefab, transform.position, Quaternion.identity);

        views.Add(audio);

        audio.PlaySound(clip, volume, ignoreTime);


    }
    public void PlaySound(float delay, AudioClip clip, float volume, bool ignoreTime = false, Action action = null)
    {
        if (clip == null) return;
        StartCoroutine(DelaySound(delay, clip, volume, ignoreTime, action));

    }
    IEnumerator DelaySound(float delay, AudioClip clip, float volume, bool ignoreTime, Action action = null)
    {

        yield return new WaitForSeconds(delay);
        AudioView audio = Instantiate
        (prefab, transform.position, Quaternion.identity);

        views.Add(audio);

        audio.PlaySound(clip, volume, ignoreTime);
        action?.Invoke();

        yield return null;
    }

    public void PauseSounds(bool pause)
    {
        AudioListener.pause = pause;
    }

}
