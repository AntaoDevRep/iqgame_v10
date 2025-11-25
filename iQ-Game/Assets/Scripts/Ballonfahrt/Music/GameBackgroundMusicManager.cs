using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameBackgroundMusicManager : MonoBehaviour
{
    public AudioSource MyAudioSource;
    public MusicSetting MyMusicSetting;

    public bool KeepFadingIn;
    public bool KeepFadingOut;

    // a constant value that controls the volume of the background music
    public const float MUSIC_DEFAULT_VOLUME = 0.01f;

    // Start is called before the first frame update
    void Start()
    {
        if (MyMusicSetting == null)
        {
            MyMusicSetting = GameObject.FindObjectOfType<MusicSetting>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init()
    {
        if (MyMusicSetting == null)
        {
            MyMusicSetting = GameObject.FindObjectOfType<MusicSetting>();
        }
    }

    public void PlayBackgroundMusic(bool fadeIn, float speed)
    {
        Debug.Log("play background music ... ");
        if (MyAudioSource == null)
        {
            Debug.LogError("background music is null ");
            return;
        }

        float maxVolume;
        if (MyMusicSetting != null)
        {
            maxVolume = MyMusicSetting.GetBackgroundMusicVolume();
        }
        else
        {
            maxVolume = MUSIC_DEFAULT_VOLUME;
        }

        if (fadeIn)
        {
            StartCoroutine(FadeIn(speed, maxVolume));
        } else
        {
            MyAudioSource.Play();
            MyAudioSource.volume = maxVolume;
        }
    }

    public void StopBackgroundMusic(bool fadeOut, float speed)
    {
        Debug.Log("stop background music ... ");

        if (MyAudioSource == null)
        {
            Debug.LogError("background music is null ");
            return;
        }

        if (fadeOut)
        {
            StartCoroutine(FadeOut(speed));
        } else
        {
            MyAudioSource.Stop();
            MyAudioSource.volume = 0.0f;
        }
    }

    private IEnumerator FadeIn( float speed, float maxVolume)
    {
        KeepFadingIn = true;
        KeepFadingOut = false;

        MyAudioSource.Play();
        MyAudioSource.volume = 0.0f;

        float currentVolume = MyAudioSource.volume;
        while (currentVolume < maxVolume && KeepFadingIn)
        {
            currentVolume += speed;
            MyAudioSource.volume = currentVolume;
            yield return new WaitForSeconds(0.1f);
        }
        KeepFadingIn = false;
    }

    private IEnumerator FadeOut(float speed)
    {
        KeepFadingIn = false;
        KeepFadingOut = true;

        float currentVolume = MyAudioSource.volume;
        while (currentVolume > speed && KeepFadingOut)
        {
            currentVolume -= speed;
            MyAudioSource.volume = currentVolume;
            yield return new WaitForSeconds(0.1f);
        }
        KeepFadingOut = false;

        MyAudioSource.Stop();
        MyAudioSource.volume = speed;
    }

    /// <summary>
    /// TODO DDDDDDD
    /// </summary>
    /// <param name="volume"></param>
    public void ChangeMusicVolume(float volume)
    {
        if (MyMusicSetting != null)
        {
            MyAudioSource.volume = MyMusicSetting.GetBackgroundMusicVolume();
        }
        else
        {
            MyAudioSource.volume = MUSIC_DEFAULT_VOLUME;
        }
    }
}
