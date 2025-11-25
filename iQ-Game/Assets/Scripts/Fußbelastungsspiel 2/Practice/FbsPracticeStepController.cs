using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FbsPracticeStepController : FbsElement
{
    [Header("The controller of practice steps")]
    public FbsPracticeController MyPracticeController;

    public AudioSource StepInfoAudio;

    [Header("A bool flag presents whether practice phase is required in this step except text/audio introductions")]
    public bool WithPractice = false;
    public bool InfoUnderstood = false;

    // callback that calls methods of the subclass, i.e. FbsPractice4Controller
    public IPracticeStepControllerCallback practiceStepControllerCallback = null;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //if (StepInfoAudio != null)
        //{
        //    if (StepInfoAudio.isPlaying)
        //    {
        //        Debug.Log("playing....");
        //    }
        //    else
        //    {
        //        Debug.Log("playing stopped...");
        //    }
        //}
    }

    /// <summary>
    /// get the instance of the step audio source
    /// </summary>
    public void GetAudioSource()
    {
        StepInfoAudio = this.gameObject.GetComponentInChildren<AudioSource>();
        if (StepInfoAudio == null)
        {
            Debug.LogWarning("StepInfoAudio is missing on gameobject " + this.gameObject.name);
        }
    }

    /// <summary>
    /// describe the step requirement before practice
    /// </summary>
    public void InitPractice()
    {
        Debug.Log("InitPractice in the basic class...");
        if (InfoUnderstood)
        {
            InfoUnderstood = false;
        }

        if (practiceStepControllerCallback != null)
        {
            practiceStepControllerCallback.OnPracticeStarted();
        }
    }

    /// <summary>
    /// allow the user to practice in the step
    /// </summary>
    public void EnablePracticePhase()
    {
        Debug.Log("StartPractice in the basic class...");
        InfoUnderstood = true;
        if (practiceStepControllerCallback != null)
        {
            practiceStepControllerCallback.OnPracticeInfoUnderstood();
        }
    }
}

public interface IPracticeStepControllerCallback
{
    void OnPracticeStarted();

    void OnPracticeInfoUnderstood();
}
