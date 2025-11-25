using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfsPracticeStepController : AFS_Element
{
    [Header("The controller of practice steps")]
    public AfsPracticeController MyPracticeController;

    public AudioSource StepInfoAudio;

    [Header("A bool flag presents whether practice phase is required in this step except text/audio introductions")]
    public bool WithPractice = false;
    public bool InfoUnderstood = false;

    [Header("Control foot side of this task")]
    public FootSide TaskFootSide;

    // callback that calls methods of the subclass, i.e. FbsPractice4Controller
    public IPracticeStepControllerCallback practiceStepControllerCallback = null;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
