using System.Collections;
using UnityEngine;

public class AudioView : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    private AudioClip clip;
    private float volume;


    public void PlaySound(AudioClip newcClip, float newVolume, bool ignoreTime)
    {
        clip = newcClip;
        volume = newVolume;
        source.PlayOneShot(clip, volume);
        source.ignoreListenerPause = ignoreTime;
        StartCoroutine(CountTime());
    }

    IEnumerator CountTime()
    {
        while (source.isPlaying)
        {

            yield return null;
        }
        Destroy(gameObject);

    }

    void OnDestroy()
    {
        if (SFXManager.instance.views.Contains(this))
            SFXManager.instance.views.Remove(this);
    }


}
