using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSetting : MonoBehaviour
{
    private float BackgroundMusicVolume;

    // Start is called before the first frame update
    void Start()
    {
        // this start will only run once since this script is attached to a donotdestroy object
        BackgroundMusicVolume = GameBackgroundMusicManager.MUSIC_DEFAULT_VOLUME;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetBackgroundMusicVolume(float volume)
    {
        BackgroundMusicVolume = volume;
        Debug.Log(this.gameObject.name + " background music volume set to " + volume);
    }

    public float GetBackgroundMusicVolume()
    {
        Debug.Log(this.gameObject.name + " get background music volume " + BackgroundMusicVolume);
        return BackgroundMusicVolume;
    }
}
