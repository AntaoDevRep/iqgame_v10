using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BfsPracticeController : BFS_Element, IPressuresInputCallback
{
    [Header("Script controller of the balloon movements")]
    public BfsPracticeBalloonController balloonController;
    [Header("Practice Steps")]
    public List<GameObject> PracticeSteps;
    [Header("Step introductions")]
    public List<GameObject> PracticeStepsTexts;
    [Header("Text to show the collected smiley numbers")]
    public GameObject CollectedSmileysPanel;
    public Text CollectedSmileyNumberText;
    public int CollectedSmileys = 0;
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;
    [Header("Practice controller and animator of the current step")]
    public BfsPracticeStepController CurrentStepController;

    public BfsPracticeStep StepOfPractices = BfsPracticeStep.WELCOME;

    public bool BalloonFlyingUpEnabled = true;
    public bool BalloonFlyingDownEnabled = true;
    public bool BalloonFlyingRightEnabled = true;

    //public bool InfoUnderstood = false;
    private float CameraMovingSpeed = 0.04f;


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

        for (int i=0; i < PracticeSteps.Count; i++)
        {
            if (i == no)
            {
                PracticeSteps[i].SetActive(true);
                PracticeStepsTexts[i].SetActive(true);
                CurrentStepController = PracticeSteps[i].GetComponentInChildren<BfsPracticeStepController>();
                CurrentStepController.GetAudioSource();
                // the last step needs the user´s action 
                if (i != PracticeSteps.Count - 1)
                {
                    Invoke("OnUnderstandPracticeStepButtonClicked", CurrentStepController.StepInfoAudio.clip.length);
                }
                balloonController.LockBalloonPosition();
            }
            else
            {
                PracticeSteps[i].SetActive(false);
                PracticeStepsTexts[i].SetActive(false);
            }
        }
    }

    public void OnUnderstandPracticeStepButtonClicked()
    {
        // dismiss the text introduction
        PracticeStepsTexts[(int)StepOfPractices].SetActive(false);

        if (CurrentStepController.WithPractice)
        {
            CurrentStepController.InfoUnderstood = true;
        }
        else
        {
            StepOfPractices++;
            SetUpStep((int)StepOfPractices);
        }
    }


    public void OnLastPracticeStepButtonClicked()
    {
        if (StepOfPractices > 0)
        {
            StepOfPractices--;
            SetUpStep((int)StepOfPractices);
            //CurrentStepController.InfoUnderstood = false;
        }
        else
        {
            Debug.Log(tag + " it is already the first step...");
        }
    }

    public void OnRepeatPracticeButtonClicked()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnBalloonTriggerInEdgeBox(int stepNo)
    {
        Debug.Log(tag + " balloon entered into the trigger area no: " + stepNo);
        if (stepNo < PracticeSteps.Count)
        {
            StepOfPractices++;
            SetUpStep((int)StepOfPractices);
            //CurrentStepController.InfoUnderstood = false;
        } else if ((BfsPracticeStep)stepNo == BfsPracticeStep.END)
        {
            BfsApp.View.EnableChooseFootPanel();
        }
        else
        {
            Debug.Log(tag + " it is already the last step...");
        }
    }

    public void OnBalloonCollisedWithEdgesEntered(string edge)
    {
        Debug.Log(tag + " balloon entered into the collision with " + edge);
        if (edge == "UpEdge")
        {
            BalloonFlyingUpEnabled = false;
        }
        else if (edge == "DownEdge")
        {
            BalloonFlyingDownEnabled = false;
        }

        BalloonFlyingRightEnabled = false;
    }

    public void OnBalloonCollisedWithEdgesExited(string edge)
    {
        Debug.Log(tag + " balloon exited from the collision with " + edge);
        if (edge == "UpEdge")
        {
            BalloonFlyingUpEnabled = true;
        }
        else if (edge == "DownEdge")
        {
            BalloonFlyingDownEnabled = true;
        }

        BalloonFlyingRightEnabled = true;
    }

    public void OnBalloonCollisedWithSmiley()
    {
        Debug.Log(tag + " collects a new smiley...");
        CollectedSmileys++;
        //CollectedSmileysPanel.SetActive(true);
        //CollectedSmileyNumberText.text = CollectedSmileys.ToString();
    }

    public void OnSkipPracticeButtonClicked()
    {
        MainApp.MyPressuresManager.StopPressureCollection();

        BfsApp.Controller.SelectControlFoot();
    }


    // Start is called before the first frame update
    void Start()
    {   
        // 1. set up the practice step
        StepOfPractices = 0;
        SetUpStep((int)StepOfPractices);

        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }

        //// recheck the instance of the PressuresManager
        //if (MainApp.MyPressuresManager == null)
        //{
        //    MainApp.MyPressuresManager = GameObject.Find("Donotdestroy").GetComponentInChildren<PressuresManager>();
        //    if (MainApp.MyPressuresManager == null)
        //    {
        //        Debug.LogError(" SoleDataController could not be found in Donotdestroy");
        //    }
        //}
        // 3. initialize the data collector
        if (Application.platform == RuntimePlatform.Android)
        {
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, this, BfsApp.Controller.Gamedatacontainer.CalibrationDataSet, false, BfsApp.Controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST), BfsApp.Controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, this, BfsApp.Controller.Gamedatacontainer.CalibrationDataSet, false, BfsApp.Controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST), BfsApp.Controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, this, null, BfsApp.Controller.Gamedatacontainer.CalibrationDataSet, SoleDataEventMode.BOTH);
                Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CurrentStepController.WithPractice && CurrentStepController.InfoUnderstood)
        {
            balloonController.UpdateBallonYPosition(BalloonFlyingUpEnabled, BalloonFlyingDownEnabled, NormalizedLeftPre, NormalizedRightPre);

            if (StepOfPractices == BfsPracticeStep.BALLOON_FLYS_RIGHT
                || StepOfPractices == BfsPracticeStep.ADJUST_SUITABLE_PRE
                || StepOfPractices == BfsPracticeStep.COLLECT_SMILEY
                || StepOfPractices == BfsPracticeStep.CORRECTION_AFTER_COLLISION)
            {
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(BalloonFlyingRightEnabled, CameraMovingSpeed);

            }
        }


        //if (!CurrentStepController.InfoUnderstood)
        //{
        //    Time.timeScale = 0.0f;
        //}
        //else
        //{
        //    Time.timeScale = 1.0f;

        //}

        //    if (StepOfPractices == BfsPracticeStep.BALLOON_FLYS_UP    || StepOfPractices == BfsPracticeStep.BALLOON_FLYS_DOWN
        //|| StepOfPractices == BfsPracticeStep.BALLOON_FLYS_RIGHT
        //|| StepOfPractices == BfsPracticeStep.ADJUST_SUITABLE_PRE
        //|| StepOfPractices == BfsPracticeStep.COLLECT_SMILEY
        //|| StepOfPractices == BfsPracticeStep.CORRECTION_AFTER_COLLISION)
        //    {
        //        balloonController.UpdateBallonYPosition(BalloonFlyingUpEnabled, BalloonFlyingDownEnabled, NormalizedLeftPre, NormalizedRightPre);
        //    }

        //    if (StepOfPractices == BfsPracticeStep.BALLOON_FLYS_RIGHT
        //        || StepOfPractices == BfsPracticeStep.ADJUST_SUITABLE_PRE
        //        || StepOfPractices == BfsPracticeStep.COLLECT_SMILEY
        //        || StepOfPractices == BfsPracticeStep.CORRECTION_AFTER_COLLISION)
        //    {
        //        BfsApp.BFS_cameracontroller.Camera_X_Movement_Controller(BalloonFlyingRightEnabled, CameraMovingSpeed);

        //    }
    }


    /// <summary>
    /// Callback function of IPressuresInputCallback
    /// </summary>
    /// <param name="leftMtkPre">pressure value of the left forefoot</param>
    /// <param name="rightMtkPre">pressure value of the right forefoot</param>
    /// <param name="leftCalPre">pressure value of the left heel</param>
    /// <param name="rightCalPre">pressure value of the right heel</param>
    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        NormalizedLeftPre = leftMtkPre;
        NormalizedRightPre = rightMtkPre;
    }

    /// <summary>
    /// callback method of the interface IPressuresInputCallback
    /// that sends the absolute pressures of the insole
    /// </summary>
    /// <param name="leftMtkPre"></param>
    /// <param name="rightMtkPre"></param>
    /// <param name="leftCalPre"></param>
    /// <param name="rightCalPre"></param>
    public void OnAbsolutePressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        // use OnNormalizedPressuresUpdated instead
    }
}

public enum BfsPracticeStep
{
    WELCOME = 0,
    BALLOON_FLYS_UP = 1,
    BALLOON_FLYS_DOWN = 2,
    BALLOON_FLYS_RIGHT = 3,
    ADJUST_SUITABLE_PRE = 4,
    COLLECT_SMILEY = 5,
    CORRECTION_AFTER_COLLISION= 6,
    END = 7

}
