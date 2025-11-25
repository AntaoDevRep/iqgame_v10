using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FbsPracticeController : FbsElement
{
    [Header("Practice step game objects")]
    public List<GameObject> PracticeSteps;
    [Header("Step introductions")]
    public List<GameObject> PracticeStepsTexts;
    [Header("Practice controller and animator of the current step")]
    public FbsPracticeStepController CurrentStepController;

    public FbsPracticeStep StepOfPractices = FbsPracticeStep.WELCOME_FOOT_AREAS;

    // Start is called before the first frame update
    void Start()
    {
        SetUpStep((int)StepOfPractices);
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// Set up the UI elements according to the step number
    /// </summary>
    /// <param name="no">step number</param>
    public void SetUpStep(int no)
    {
        if (no < 0 || no > PracticeSteps.Count || no > PracticeStepsTexts.Count)
        {
            Debug.LogError(this.name + ": invalid step number !");
            return;
        }

        if (PracticeSteps.Count != PracticeStepsTexts.Count)
        {
            Debug.LogError(this.name + ": invalid count of the PracticeSteps or PracticeStepsTexts !");
            return;
        }

        // set up the text introduction and controller based on the step number...
        for (int i = 0; i < PracticeSteps.Count; i++)
        {
            if (i == no)
            {
                PracticeSteps[i].SetActive(true);
                PracticeStepsTexts[i].SetActive(true);
                CurrentStepController = PracticeSteps[i].GetComponentInChildren<FbsPracticeStepController>();
                CurrentStepController.GetAudioSource();
                // the last step needs the user´s action 
                if ( i != PracticeSteps.Count - 1)
                {
                    Invoke("OnUnderstandPracticeStepButtonClicked", CurrentStepController.StepInfoAudio.clip.length);
                }
            }
            else
            {
                PracticeSteps[i].SetActive(false);
                PracticeStepsTexts[i].SetActive(false);
            }
        }
    }


    /// <summary>
    /// An event function when user clicked on the "Weiter" button
    /// </summary>
    public void OnUnderstandPracticeStepButtonClicked()
    {
        // dismiss the text introduction
        PracticeStepsTexts[(int)StepOfPractices].SetActive(false);

        if (CurrentStepController.WithPractice)
        {
            Debug.Log(this.gameObject.name + " start a practice phase of step " + StepOfPractices.ToString());
            CurrentStepController.EnablePracticePhase();
        }
        else
        {
            StepOfPractices++;
            SetUpStep((int)StepOfPractices);
        }
    }

    /// <summary>
    /// An event function when user clicked on the "Zurück" button
    /// </summary>
    public void OnLastPracticeStepButtonClicked()
    {
        StepOfPractices--;
        SetUpStep((int)StepOfPractices);
        // for back to last step button, the relevant step controller should be initialized again
        CurrentStepController.InitPractice();
    }

    /// <summary>
    /// An event function when user clicked on the start game button
    /// </summary>
    public void OnStartGameButtonClicked()
    {
        FBS_2_MainApp.FBS_2_controller.StartGameAfterTutorial();
    }

    /// <summary>
    /// An event function when user clicked on retry practice button
    /// </summary>
    public void OnRetryPracticeButtonClicked()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// An function which will be called when the practice step was finished
    /// </summary>
    public void OnStepFinished()
    {
        StepOfPractices++;
        SetUpStep((int)StepOfPractices);
    }

}

public enum FbsPracticeStep
{
    WELCOME_FOOT_AREAS = 0,
    TARGET_PRESSURE = 1,
    BLACK_ARROW = 2,
    APPLY_PRESSURE = 3,
    KEEP_PRESSURE = 4,
    RELEASE_PRESSURE = 5,
    FREE_PRACTICE = 6,
    END = 7
}