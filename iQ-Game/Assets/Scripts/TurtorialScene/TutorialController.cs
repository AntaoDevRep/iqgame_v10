using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialController : MonoBehaviour
{



    public List<float> stepsDurationSet = new List<float>();
    public List<GameObject> stepsSet = new List<GameObject>();


    public int step = 0;
    public float stepWaitingTime = 0.0f;
    public float totalProgressTime = 0.0f;
    float totalDuration = 0.0f;

    private bool isPaused = false;
    public Sprite pauseSprite;
    public Sprite resumeSprite;
    public Button pauseBtn;
    private Image pauseBtnSprite;

    public Slider progressBar;
    public Image progressBarFillImage;
    public bool progressBarIsTouched = false;
    public List<Color> progressBarFillColors = new List<Color>();

    public ProgressBarTouch prgressBarTouch;
    private bool tutorialIsFinished;
    private MainGameDataContainer Gamedatacontainer = null;

    // Use this for initialization
    void Start()
    {
        initVariables();
        initProgressBar();
        setSteps(step);
    }

    // Update is called once per frame
    void Update()
    {
        stepUpdate();

        if (!progressBarIsTouched)
        {
            updateProgressBar(totalProgressTime, progressBar);
        }
    }

    private void initVariables()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
        }
        catch (System.Exception MyreceiverException)
        {
            //Debug.Log(this.gameObject.name + " user data is missing! ");
            //Debug.Log(MyreceiverException);
        }

        step = 0;
        stepWaitingTime = 0.0f;
        totalProgressTime = 0.0f;
        isPaused = false;
        tutorialIsFinished = false;

        if (pauseBtn != null)
        {
            pauseBtnSprite = pauseBtn.GetComponent<Image>();
        }

        if (step >= 0 && step < stepsDurationSet.Count)
        {
            totalDuration = 0.0f;
            foreach (float duration in stepsDurationSet)
            {
                totalDuration += duration;
            }
        }

        prgressBarTouch = this.gameObject.GetComponentInChildren<ProgressBarTouch>();
    }

    private void initProgressBar()
    {
        totalDuration = 0.0f;
        foreach (float stepDuration in stepsDurationSet)
        {
            totalDuration += stepDuration;
        }

        if (progressBar != null)
        {
            progressBar.maxValue = totalDuration;
            progressBar.minValue = 0.0f;
            progressBar.value = 0.0f;
        }
    }

    private void stepUpdate()
    {
        if (step >= stepsDurationSet.Count && (!tutorialIsFinished))
        {
            //Debug.Log("Tutorial is Finished!");

            if (Gamedatacontainer != null && Gamedatacontainer.GameData.isCalibrationDataAvailable())
            {
                MyGUI.instance.loadTest(MyGUI.REACTION_TEST_SCENE);
            }
            else
            {
                MyGUI.instance.loadTest(MyGUI.CALIBRATION_SCENE);
            }

            tutorialIsFinished = true;
        }
        else
        {
            if (stepWaitingTime < stepsDurationSet[step])
            {
                stepWaitingTime += Time.deltaTime;
                totalProgressTime += Time.deltaTime;
            }
            else
            {
                step++;
                if (step >= 0 && step < stepsDurationSet.Count)
                {
                    stepWaitingTime = 0.0f;
                    setSteps(step);
                }
            }
        }
    }


    private void setSteps(int step)
    {
        if (step >= 0 && step < stepsDurationSet.Count)
        {
            if (stepsSet == null || stepsSet.Count != stepsDurationSet.Count)
            {
                //Debug.LogError("wrong setting of stepsHeadlineSet.");
            }
            else
            {
                foreach (GameObject text in stepsSet)
                {
                    if (stepsSet.IndexOf(text) == step)
                    {
                        text.SetActive(true);
                    }
                    else
                    {
                        text.SetActive(false);
                    }
                }
            }

        }
        else
        {
            //Debug.LogError("wrong input parameter: step->" + step);
        }
    }


    public void pauseButtonEventer()
    {
        if (!isPaused)
        {
            Time.timeScale = 0.0f;
            isPaused = true;
            if (pauseBtnSprite != null)
            {
                pauseBtnSprite.sprite = resumeSprite;
            }
        }
        else
        {
            Time.timeScale = 1.0f;
            isPaused = false;
            if (pauseBtnSprite != null)
            {
                pauseBtnSprite.sprite = pauseSprite;
            }
        }
    }

    public void homeMenuButtonEventer()
    {
        //Debug.Log("Tutorial is Finished!");
        MyGUI.instance.loadTest(MyGUI.MAIN_MENU);
    }

    public void skipTutorialButtonEventer()
    {
        //Debug.Log("Tutorial is Finished!");
        if (Gamedatacontainer != null && Gamedatacontainer.GameData.isCalibrationDataAvailable())
        {
            MyGUI.instance.loadTest(MyGUI.REACTION_TEST_SCENE);
        }
        else
        {
            MyGUI.instance.loadTest(MyGUI.CALIBRATION_SCENE);
        }
    }

    public void nextStepButtonEventer()
    {
        //Debug.Log("Next Step button is clicked!");
        if (step >= 0 && step < stepsDurationSet.Count - 1)
        {
            totalProgressTime = totalProgressTime - stepWaitingTime + stepsDurationSet[step];
            stepWaitingTime = 0.0f;
            step++;
            //Debug.Log("next step " + step + " is loaded!");
        }
        else
        {
            //Debug.Log("It is already the last step!");
        }
    }

    public void lastStepButtonEventer()
    {
        //Debug.Log("Last Step button is clicked!");
        if (step > 0 && step < stepsDurationSet.Count)
        {
            totalProgressTime = totalProgressTime - stepWaitingTime - stepsDurationSet[step - 1];
            stepWaitingTime = 0.0f;
            step--;
            //Debug.Log("last step " + step + " is loaded!");
        }
        else
        {
            //Debug.Log("It is already the first step!");
        }
    }


    public void progressBarEventer()
    {
        progressBarIsTouched = false;

        //Disable the touching function

        //if (prgressBarTouch != null && prgressBarTouch.progressBarIsTouching)
        //{
        //    float currentProgress = progressBar.value;
        //    totalProgressTime = currentProgress;
        //    float stepStartTime = 0.0f, stepEndTime = 0.0f;
        //    for (int index = 0; index < stepsDurationSet.Count; index++)
        //    {
        //        stepEndTime += stepsDurationSet[index];
        //        if (currentProgress >= stepStartTime && currentProgress < stepEndTime)
        //        {
        //            step = index;

        //            setSteps(step);
        //            stepWaitingTime = currentProgress - stepStartTime;
        //            setSubTutorialStep(step, stepWaitingTime);
        //            //Debug.Log("current step is " + step);
        //            break;
        //        }
        //        stepStartTime += stepsDurationSet[index];

        //    }
        //}
        //else
        //{

        //}


    }

    public void progressBarButtonEventer()
    {
        if (!progressBarIsTouched)
        {
            progressBarIsTouched = true;
        }
    }

    private void setSubTutorialStep(int currentStep, float currentSubStepProgress)
    {
        //Debug.Log("set Step " + currentStep + " to " + currentSubStepProgress + " seconds");

        try
        {
            float stepStartTime = 0.0f, stepEndTime = 0.0f;
            int currentSubStep = 0;
            for (int index = 0; index < stepsDurationSet.Count; index++)
            {
                stepEndTime += stepsDurationSet[index];
                if (currentSubStepProgress >= stepStartTime && currentSubStepProgress < stepEndTime)
                {
                    currentSubStep = index;
                    stepWaitingTime = currentSubStepProgress - stepStartTime;
                    if (currentStep == 2)
                    {
                        BfsTutController bfsTutController = stepsSet[currentStep].gameObject.GetComponentInChildren<BfsTutController>();
                        bfsTutController.setSubStep(currentSubStep, stepWaitingTime);
                    }
                    else if (currentStep == 4)
                    {
                        AfsTutController afsTutController = stepsSet[currentStep].gameObject.GetComponentInChildren<AfsTutController>();
                        afsTutController.setSubStep(currentSubStep, stepWaitingTime);
                    }
                    else if (currentStep == 6)
                    {
                        FbsTutController fbsTutController = stepsSet[currentStep].gameObject.GetComponentInChildren<FbsTutController>();
                        fbsTutController.setSubStep(currentSubStep, stepWaitingTime);
                    }
                    else if (currentStep == 8)
                    {
                        MusterTutController muTutController = stepsSet[currentStep].gameObject.GetComponentInChildren<MusterTutController>();
                        muTutController.setSubStep(currentSubStep, stepWaitingTime);
                    }
                    //Debug.Log("current sub step is " + currentSubStep);
                    break;
                }
                stepStartTime += stepsDurationSet[index];
            }
        }
        catch (Exception ex)
        {
            //Debug.LogError(ex);
        }




    }

    private void updateProgressBar(float totalProgressTime, Slider pb)
    {
        if (totalProgressTime >= 0 && totalProgressTime < totalDuration)
        {
            pb.value = totalProgressTime;
        }

        if (progressBarFillColors.Count <= stepsDurationSet.Count)
        {
            progressBarFillImage.color = progressBarFillColors[step];
        }
    }
}
