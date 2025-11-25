using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BfsPracticeStepController : BFS_Element
{
    [Header("The controller of practice steps")]
    public BfsPracticeController PracticeController;
    [Header("The audio introduction of the current step")]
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
        
    }

    public void GetAudioSource()
    {
        StepInfoAudio = this.gameObject.GetComponentInChildren<AudioSource>();
        if (StepInfoAudio == null)
        {
            Debug.LogWarning("StepInfoAudio is missing on gameobject " + this.gameObject.name);
        }
    }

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
