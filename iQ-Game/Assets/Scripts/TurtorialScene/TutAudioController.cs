using UnityEngine;

public class TutAudioController : MonoBehaviour
{
    public AudioSource audioSource;
    // Use this for initialization
    void Start()
    {
        audioSource = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0.0f)
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                //audioSource.Stop();
                audioSource.Pause();
            }
        }
        else if (Time.timeScale == 1.0f)
        {
            if (audioSource != null && !audioSource.isPlaying)
            {
                //audioSource.Play();
                audioSource.UnPause();
            }
        }
    }
}
