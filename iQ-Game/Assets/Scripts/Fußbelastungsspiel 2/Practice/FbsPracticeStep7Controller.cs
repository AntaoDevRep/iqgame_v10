using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FbsPracticeStep7Controller : FbsPracticeStepController, IPressuresInputCallback, IFbsTaskOrderCallback, IPracticeStepControllerCallback
{
    private const float ARROW_MAX_Y = 360.0f;
    private const float ARROW_MIN_Y = -330.0f;
    private const float ARROW_Y_CHANGE_SPEED = 3.0f;
    private const float TASK_DURATION = 4.5f;
    [Header("Black arrows indicating the realtime pressures")]
    public GameObject LeftArrow;
    public GameObject RightArrow;
    [Header("Colorful circles and black rectangles presenting the task requirements")]
    public GameObject LeftMtkGreen;
    public GameObject LeftCalGreen;
    public GameObject LeftMtkYellow;
    public GameObject LeftCalYellow;
    public GameObject RightMtkGreen;
    public GameObject RightCalGreen;
    public GameObject RightMtkYellow;
    public GameObject RightCalYellow;
    [Header("Texts describing the task phases")]
    public GameObject ReactionPhaseText;
    public GameObject ExecutionPhaseText;
    public GameObject ReleasePhaseText;
    [Header("Countdown showing the rest time of execution phase")]
    public GameObject CountdownTimer;
    public Text CountdownText;
    [Header("Countdown showing the correct pressure during the execution phase")]
    public GameObject Smiley;
    [Header("Countdown showing the success of the task")]
    public GameObject Checkmark;
    public Animator CheckmarkAnimator;

    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;

    // local variables
    private List<FbsFeetOrder> TaskOrderList;
    private FbsFeetOrder CurrentTaskOrder;

    // Start is called before the first frame update
    void Start()
    {
        OnPracticeStarted();
    }

    // Update is called once per frame
    void Update()
    {
        if (!InfoUnderstood)
        {
            // wait for the user to read and understand the text
            // freezen the UI elements
        }
        else
        {
            if (!CurrentTaskOrder.WasReacted(NormalizedLeftPre, NormalizedRightPre))
            {
                Debug.Log(this.gameObject.name + "  wait for the reaction ... ");
            }
            else
            {
                if (!CurrentTaskOrder.WasExecuted(NormalizedLeftPre, NormalizedRightPre))
                {
                    Debug.Log(this.gameObject.name + "  wait for the execution ... ");
                    ShowSmiley(true, CurrentTaskOrder);
                    ShowTimeRestClock(true, CurrentTaskOrder.ExecutionTime + 1);
                }
                else
                {
                    CurrentTaskOrder.SkipRelease(); // skip the release part!
                    //Invoke("skipRelease", 6.0f);


                    //if (!CurrentTaskOrder.WasReleased(NormalizedLeftPre, NormalizedRightPre))
                    //{
                    //    Debug.Log(this.gameObject.name + "  wait for the execution ... ");
                    //}
                }
            }
        }
    }

    private void skipRelease()
    {
        CurrentTaskOrder.SkipRelease(); // skip the release part!
    }

    /// <summary>
    /// Callback method of the interface IPressuresInputCallback that delivers pressure values 
    /// </summary>
    /// <param name="leftMtkPre">pressure of left forefoot</param>
    /// <param name="rightMtkPre">pressure of right forefoot</param>
    /// <param name="leftCalPre">pressure of left heel</param>
    /// <param name="rightCalPre">pressure of right heel</param>
    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        if (!InfoUnderstood)
        {
            // pressure update is deactivated while the user reads the introduction
            return;
        }

        if (CurrentTaskOrder.LeftFootOrder.FootRegion == FootRegions.lf)
        {
            NormalizedLeftPre = leftMtkPre;
        }
        else if (CurrentTaskOrder.LeftFootOrder.FootRegion == FootRegions.lb)
        {
            NormalizedLeftPre = leftCalPre;
        }
        else
        {
            NormalizedLeftPre = 0.0f;
        }

        if (CurrentTaskOrder.RightFootOrder.FootRegion == FootRegions.rf)
        {
            NormalizedRightPre = rightMtkPre;
        }
        else if (CurrentTaskOrder.RightFootOrder.FootRegion == FootRegions.rb)
        {
            NormalizedRightPre = rightCalPre;
        }
        else
        {
            NormalizedRightPre = 0.0f;
        }

        // update positions of the arrows according to the pressure
        MoveArrowBasedOnPressure(NormalizedLeftPre, NormalizedRightPre);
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

    /// <summary>
    /// UI functions: set up the status of colorful circles and black rectangles presenting the task requirements
    /// </summary>
    /// <param name="order"></param>
    private void ShowTaskRequiredPressureLevelsAndAreas(FbsFeetOrder order)
    {
        if (order.LeftFootOrder.FootRegion == FootRegions.empty || order.LeftFootOrder.FootPressure == PressureLevels.empty)
        {
            LeftMtkGreen.SetActive(false);
            LeftCalGreen.SetActive(false);
            LeftMtkYellow.SetActive(false);
            LeftCalYellow.SetActive(false);
        }
        else
        {
            if (order.LeftFootOrder.FootRegion == FootRegions.lf && order.LeftFootOrder.FootPressure == PressureLevels.low)
            {
                LeftMtkGreen.SetActive(true);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            } else if (order.LeftFootOrder.FootRegion == FootRegions.lf && order.LeftFootOrder.FootPressure == PressureLevels.middle)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(true);
                LeftCalYellow.SetActive(false);
            } else if (order.LeftFootOrder.FootRegion == FootRegions.lb && order.LeftFootOrder.FootPressure == PressureLevels.low)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(true);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lb && order.LeftFootOrder.FootPressure == PressureLevels.middle)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(true);
            }
            else
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
        }

        if (order.RightFootOrder.FootRegion == FootRegions.empty || order.RightFootOrder.FootPressure == PressureLevels.empty)
        {
            RightMtkGreen.SetActive(false);
            RightCalGreen.SetActive(false);
            RightMtkYellow.SetActive(false);
            RightCalYellow.SetActive(false);
        }
        else
        {
            if (order.RightFootOrder.FootRegion == FootRegions.rf && order.RightFootOrder.FootPressure == PressureLevels.low)
            {
                RightMtkGreen.SetActive(true);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rf && order.RightFootOrder.FootPressure == PressureLevels.middle)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(true);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rb && order.RightFootOrder.FootPressure == PressureLevels.low)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(true);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rb && order.RightFootOrder.FootPressure == PressureLevels.middle)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(true);
            }
            else
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
        }
    }

    /// <summary>
    /// UI functions: change the staus of the text describing the task phases
    /// </summary>
    /// <param name="order"></param>
    private void ShowTaskStatusText(bool reaction, bool execution, bool release)
    {
        ReactionPhaseText.SetActive(reaction);
        ExecutionPhaseText.SetActive(execution);
        ReleasePhaseText.SetActive(release);
    }

    /// <summary>
    /// UI functions: update the positions of the left and right arrows according to the measured pressure values
    /// </summary>
    /// <param name="leftPre"></param>
    /// <param name="rightPre"></param>
    private void MoveArrowBasedOnPressure(float leftPre, float rightPre)
    {
        Vector3 leftArrowPos = LeftArrow.gameObject.transform.localPosition;
        if (leftPre > PressureNormalizationThresholds.PRE_MAX)
        {
            leftArrowPos.y = ARROW_MAX_Y;
        }
        else if (leftPre < PressureNormalizationThresholds.PRE_MIN)
        {
            leftArrowPos.y = ARROW_MIN_Y;
        }
        else
        {
            leftArrowPos.y = ARROW_MIN_Y + (leftPre - PressureNormalizationThresholds.PRE_MIN) / (PressureNormalizationThresholds.PRE_MAX - PressureNormalizationThresholds.PRE_MIN) * (ARROW_MAX_Y - ARROW_MIN_Y);
        }
        LeftArrow.gameObject.transform.localPosition = leftArrowPos;


        Vector3 rightArrowPos = RightArrow.gameObject.transform.localPosition;
        if (rightPre > PressureNormalizationThresholds.PRE_MAX)
        {
            rightArrowPos.y = ARROW_MAX_Y;
        }
        else if (rightPre < PressureNormalizationThresholds.PRE_MIN)
        {
            rightArrowPos.y = ARROW_MIN_Y;
        }
        else
        {
            rightArrowPos.y = ARROW_MIN_Y + (rightPre - PressureNormalizationThresholds.PRE_MIN) / (PressureNormalizationThresholds.PRE_MAX - PressureNormalizationThresholds.PRE_MIN) * (ARROW_MAX_Y - ARROW_MIN_Y);
        }
        RightArrow.gameObject.transform.localPosition = rightArrowPos;
    }

    /// <summary>
    /// UI function: show the rest time of the required execution phase
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="executedTime"></param>
    private void ShowTimeRestClock(bool enable, float executedTime)
    {
        if (enable)
        {
            this.CountdownTimer.gameObject.SetActive(true);
            this.CountdownText.text = ((int)executedTime).ToString();
        }
        else
        {
            this.CountdownTimer.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// UI function: show a smiley that indicating the correct applied pressures
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="taskOrder"></param>
    private void ShowSmiley(bool enable, FbsFeetOrder taskOrder)
    {
        if (enable)
        {
            if (taskOrder.OutOfRange)
            {
                this.Smiley.SetActive(false);
            }
            else
            {
                float scale = (taskOrder.ExecutionTime - taskOrder.ErrorTime) / FbsConsts.TASK_EXECUTION_DURATION;
                this.Smiley.transform.localScale = new Vector3(scale, scale, 1.0f);
                this.Smiley.SetActive(true);
            }
        }
        else
        {
            this.Smiley.SetActive(false);
            this.Smiley.transform.localScale = new Vector3(0, 0, 0);
        }
    }

    /// <summary>
    /// UI function: show a check mark if the task is finished
    /// </summary>
    /// <param name="enable"></param>
    private void ShowCheckMark(bool enable)
    {
        this.Checkmark.SetActive(enable);
    }


    /// <summary>
    /// Callback function of IFbsTaskOrderCallback
    /// It will be called when the user reacts to the task requirement and applys suitable pressures in related foot areas
    /// </summary>
    public void OnReactionPhaseFinished()
    {
        ShowSmiley(true, CurrentTaskOrder);
        ShowTimeRestClock(true, CurrentTaskOrder.ExecutionTime + 1);
        ShowTaskStatusText(false, true, false);
    }

    /// <summary>
    /// Callback function of IFbsTaskOrderCallback
    /// It will be called when the user has kept the required pressures for 5 seconds
    /// </summary>
    public void OnExecutionPhaseFinished()
    {
        ShowCheckMark(true);
        ShowSmiley(false, CurrentTaskOrder);
        ShowTimeRestClock(false, CurrentTaskOrder.ExecutionTime + 1);
        ShowTaskStatusText(false, false, true);
    }

    /// <summary>
    /// Callback function of IFbsTaskOrderCallback
    /// It will be called when the user releases pressures and navigates to next task
    /// </summary>
    public void OnReleasePhaseFinshed()
    {
        CheckmarkAnimator.SetBool("disappear", true);
    }

    /// <summary>
    /// Callback function of FbsPractice6CheckmarkEvent
    /// It will be called when the green checkmark disappeared 
    /// </summary>
    public void OnCheckmarkDisappeared()
    {
        TaskOrderList.RemoveAt(0);

        if (TaskOrderList.Count > 0)
        {
            // init a new task
            CurrentTaskOrder = TaskOrderList[0];
            ShowTaskRequiredPressureLevelsAndAreas(CurrentTaskOrder);
            ShowTaskStatusText(true, false, false);
            ShowCheckMark(false);
            ShowSmiley(false, CurrentTaskOrder);
            ShowTimeRestClock(false, CurrentTaskOrder.ExecutionTime + 1);
        }
        else
        {
            // stop data collection
            MainApp.MyPressuresManager.StopPressureCollection();

            // move to next step
            Debug.Log("practice step 7 is finished!");
            MyPracticeController.OnStepFinished();
        }
    }

    /// <summary>
    /// callback function of FbsPracticeStepControllerCallback
    /// It will be called when a new step should be initialized...
    /// </summary>
    public void OnPracticeStarted()
    {
        // set callback of basic class
        practiceStepControllerCallback = this;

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
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false,
                    this,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.CalibrationDataSet,
                    true,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST),
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false,
                    this,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.CalibrationDataSet,
                    true,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST),
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false,
                    this, null,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.CalibrationDataSet,
                    SoleDataEventMode.BOTH);
                Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
                // enable the sensor value smoothing only in the color game ...
                MainApp.MyPressuresManager.InitIeeInsoleSmoothing(true,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST),
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();

        // get first value
        NormalizedLeftPre = MainApp.MyPressuresManager.NormalizedLeftMtkPre;
        NormalizedRightPre = MainApp.MyPressuresManager.NormalizedRightMtkPre;

        // update positions of the arrows according to the pressure
        MoveArrowBasedOnPressure(NormalizedLeftPre, NormalizedRightPre);

        // create the task order
        TaskOrderList = new List<FbsFeetOrder>();
        FbsFeetOrder TaskOrder = new FbsFeetOrder(1,
            new FbsFootOrder(FootRegions.lb, PressureLevels.low, PressureNormalizationThresholds.PRE_MIN, PressureNormalizationThresholds.LOW_PRE_TASK_MIN, PressureNormalizationThresholds.LOW_PRE_TASK_MAX),
            new FbsFootOrder(FootRegions.rb, PressureLevels.low, PressureNormalizationThresholds.PRE_MIN, PressureNormalizationThresholds.LOW_PRE_TASK_MIN, PressureNormalizationThresholds.LOW_PRE_TASK_MAX));
        TaskOrder.SetOrderCallback(this);
        TaskOrderList.Add(TaskOrder);

        //TaskOrder = new FbsFeetOrder(2,
        //    new FbsFootOrder(FootRegions.empty, PressureLevels.empty, 0f, 0f, 0f),
        //    new FbsFootOrder(FootRegions.rf, PressureLevels.middle, PressureNormalizationThresholds.PRE_MIN, PressureNormalizationThresholds.HIGH_PRE_TASK_MIN, PressureNormalizationThresholds.HIGH_PRE_TASK_MAX));
        //TaskOrder.SetOrderCallback(this);
        //TaskOrderList.Add(TaskOrder);

        //TaskOrder = new FbsFeetOrder(3,
        //    new FbsFootOrder(FootRegions.lf, PressureLevels.middle, PressureNormalizationThresholds.PRE_MIN, PressureNormalizationThresholds.HIGH_PRE_TASK_MIN, PressureNormalizationThresholds.HIGH_PRE_TASK_MAX),
        //    new FbsFootOrder(FootRegions.rf, PressureLevels.middle, PressureNormalizationThresholds.PRE_MIN, PressureNormalizationThresholds.HIGH_PRE_TASK_MIN, PressureNormalizationThresholds.HIGH_PRE_TASK_MAX));
        //TaskOrder.SetOrderCallback(this);
        //TaskOrderList.Add(TaskOrder);
        CurrentTaskOrder = TaskOrderList[0];

        // initialize the game elements
        ShowCheckMark(false);
        ShowSmiley(false, CurrentTaskOrder);
        ShowTimeRestClock(false, 0.0f);
    }

    /// <summary>
    /// callback function of FbsPracticeStepControllerCallback
    /// It will be called when the user confirms that he has read and understood the introduction,
    /// and a practice phase starts now
    /// </summary>
    public void OnPracticeInfoUnderstood()
    {
        Debug.Log("New OnPracticePhaseStart in inherited class ...");
        CurrentTaskOrder = TaskOrderList[0];
        ShowTaskRequiredPressureLevelsAndAreas(CurrentTaskOrder);
        ShowTaskStatusText(true, false, false);
        ShowCheckMark(false);
        ShowSmiley(false, CurrentTaskOrder);
        ShowTimeRestClock(false, CurrentTaskOrder.ExecutionTime + 1);
    }
}

