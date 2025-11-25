using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A class that controls the elements in the reset balloon game panel
/// </summary>
public class BfsResetBalloonPanel : BFS_Element
{
    [Header("Audios in reset balloon panel")]
    public GameObject ResetAfterCollisionAudio;
    public GameObject ResetAfterCollisionText;
    [Header("Animation controler of the reset balloon panel")]
    public Animator ResetBalloonPanelAnimator;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// show panel when the balloon has been collised longer than 5 seconds
    /// </summary>
    public void ShowPanel()
    {
        // get the instance of the panel animator
        if (ResetBalloonPanelAnimator == null)
        {
            ResetBalloonPanelAnimator = this.gameObject.GetComponentInChildren<Animator>();
        }
        ResetBalloonPanelAnimator.SetInteger("status", 0);
        Invoke("DisappearPanel", ResetAfterCollisionAudio.GetComponentInChildren<AudioSource>().clip.length);
    }

    /// <summary>
    /// dismiss panel when the audio (reset balloon after too long collision) has been played
    /// </summary>
    public void DisappearPanel()
    {
        if (ResetBalloonPanelAnimator == null)
        {
            ResetBalloonPanelAnimator = this.gameObject.GetComponentInChildren<Animator>();
        }

        ResetBalloonPanelAnimator.SetInteger("status", 1);
        Vector3 resetPos = BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().GetBalloonResetPos(BfsApp.PlayerController.gameObject.transform.position);
        BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().DestroySmileysAfterReset(resetPos);
        BfsApp.PlayerController.ResetBalloonInCollision(resetPos);
        BfsApp.BFS_cameracontroller.ResetCameraInCollision(resetPos);

    }

    /// <summary>
    /// an event function that will be called when the reset balloon panel is disappeared ... 
    /// </summary>
    public void OnPanelDisappeared()
    {
        Debug.Log("BfsResetBalloonPanel disappeared ... ");

        BfsApp.Controller.OnBalloonResetFinished();

    }
}
