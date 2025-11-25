using System;
using System.Collections;
using System.Collections.Generic;
using Sole;
using UnityEngine;

public partial class JumpGameModel : JumpAppElement
{

	// Use this for initialization
	void Start () {
        //Debug.Log("JumpGameModel Start");
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.JumpApp = GameObject.FindObjectOfType<JumpGameApp>();
        
    }

    // Update is called once per frame
    void Update () {
		
	}
}

/** Partial class that manages the global game settings**/
public partial class JumpGameModel : JumpAppElement
{
    public MainGameDataContainer Gamedatacontainer = null;
    public Game.PlayerData Playerdata = new Game.PlayerData();
    public String Game_Start_Time = string.Empty;
    public string Result_Output_FilePath = string.Empty;
    public string Result_Output_ScreenshotName = string.Empty;
    public Game.Level gameLevel = Game.Level.shortV;//A variable to save the level of game
    public int TotalTasksNumber = 0;

    public void initGameData()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();

            //Debug.Log("...................");
            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.setTestLoaded();
            }

            if (Gamedatacontainer.Userdata == null)
            {
                //there is no user data which was transfered from start scene!
                Debug.Log("there is no user data which was transfered from start scene!");
            }
            else
            {
                Playerdata = Gamedatacontainer.Userdata;
                Game_Start_Time = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);
                Result_Output_FilePath = this.Playerdata.ProbandId + "-" + this.Game_Start_Time;
                Result_Output_ScreenshotName = "Jump-Ergebnis.png";

                //FBS_2_MainApp.FBS_2_viewpresenter.setTestName(Gamedatacontainer.GameData);
            }

            if (Gamedatacontainer.GameData == null)
            {
                //Debug.LogError("No game data in Gamedatacontainer.");
            }
            else
            {
                this.gameLevel = Gamedatacontainer.GameData.getGameLevel();
                //Debug.Log("Fbs game level is " + this.gameLevel);

                this.pressureSmoothingIndexMtk = Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST);
                this.pressureSmoothingIndexCal = Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST);
                //Debug.Log("get PressureSmoothingIndex of Fbs: " + this.pressureSmoothingIndexMtk + this.pressureSmoothingIndexCal);

                switch (this.gameLevel)
                {
                    case Game.Level.shortV:
                        this.TotalTasksNumber = 7;
                        this.timeIntervalOfSaving = 0.1f;
                        break;
                    case Game.Level.middleV:
                        this.TotalTasksNumber = 15;
                        this.timeIntervalOfSaving = 0.2f;
                        break;
                    case Game.Level.longV:
                        this.TotalTasksNumber = 23;
                        this.timeIntervalOfSaving = 0.3f;
                        break;
                    case Game.Level.extraV:
                        this.TotalTasksNumber = 31;
                        this.timeIntervalOfSaving = 0.3f;
                        break;
                    default: break;
                }
            }

            // load setting data from file depending on the provided user id
            SettingData = JumpGameSettingData.reload(Gamedatacontainer.Userdata.ProbandId);
            if (SettingData == null)
            {
                SettingData = new JumpGameSettingData();
                SettingData.save(Gamedatacontainer.Userdata.ProbandId);
            }

            FootIndicatorActivated = true; // 
            AllJumpDirectionsActivated = true; //

            UpdateDifficultyRelatedParameters();
            JumpApp.View.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
        }
        catch (Exception ex)
        {
            Debug.LogError(ErrorMessage.NO_GAME_CONTAINER_FOUND, this);

            // load setting data from file without providng a user id
            SettingData = JumpGameSettingData.reload(null);
            if (SettingData == null)
            {
                SettingData = new JumpGameSettingData();
                SettingData.save(null);
            }
            //this.TotalTasksNumber = 7;
            this.TotalTasksNumber = 15;
            //this.JumpApp.Controller.gamePhase = GamePhase.GAME;
        }
    }
}

/** Partial class that updates the sensor data and calculate to control parameters**/
public partial class JumpGameModel: JumpAppElement
{
    // functional variables to smooth the pressure values and filter instantaneous noise
    private const int DEFAULT_SMOOTHING_INDEX = 1;
    private const float ENERGY_COLLECTION_SPEED_PRESSURE = 0.02f;
    private const float ENERGY_COLLECTION_SPEED_TOUCH = 0.1f;
    private const float ENERGY_COLLECTION_SPEED_KEYBOARD = 1.0f;

    private int pressureSmoothingIndexMtk;
    private int pressureSmoothingIndexCal;
    private List<float> LeftFrontHistoryInputValue = new List<float>();
    private List<float> LeftBackHistoryInputValue = new List<float>();
    private List<float> RightFrontHistoryInputValue = new List<float>();
    private List<float> RightBackHistoryInputValue = new List<float>();

    private const float PRESSURE_MATCH_THRESHOLD = 0.25f;
    private float matchedNumber = 0;
    private float currentPressurePercentLeft = 0.0f;
    private float currentPressurePercentRight = 0.0f;

    public float ProceedPressure = 0.0f;
    public JumpGameSettingData SettingData;

    public const int MAX_RETRIES = 100;
    public int RetriesNumber = 0;

    public void CalculateSensorData(JumpDirection jump, float preLeft, float preRight)
    {

        //if (jump == JumpDirection.LEFT)
        //{
        //    currentPressurePercentRight = 1.0f;
        //    currentPressurePercentLeft = preLeft / PressureNormalizationThresholds.PRE_MAX;        
        //}
        //  else if (jump == JumpDirection.RIGHT)
        //{
        //    currentPressurePercentLeft = 1.0f;
        //    currentPressurePercentRight = preRight / PressureNormalizationThresholds.PRE_MAX;
        //}
        //  else if (jump == JumpDirection.FRONT)
        //{
        //    currentPressurePercentLeft = preLeft / PressureNormalizationThresholds.PRE_MAX;
        //    currentPressurePercentRight = preRight / PressureNormalizationThresholds.PRE_MAX;
        //}

        currentPressurePercentLeft = preLeft / PressureNormalizationThresholds.PRE_MAX;
        currentPressurePercentRight = preRight / PressureNormalizationThresholds.PRE_MAX;
    }

    private bool isRequesetedPressureMatched(JumpDirection jump)
    {
        if (jump == JumpDirection.LEFT)
        {
            return currentPressurePercentLeft >= PRESSURE_MATCH_THRESHOLD && currentPressurePercentRight <= PRESSURE_MATCH_THRESHOLD;
        }
        else if (jump == JumpDirection.RIGHT)
        {
            return currentPressurePercentLeft <= PRESSURE_MATCH_THRESHOLD && currentPressurePercentRight >= PRESSURE_MATCH_THRESHOLD;
        }
        else 
        {
            return currentPressurePercentLeft >= PRESSURE_MATCH_THRESHOLD && currentPressurePercentRight >= PRESSURE_MATCH_THRESHOLD;
        }
    }


    public JumpGameStatus GetCurrentStatu(JumpGameStatus lastStatu, JumpDirection jump)
    {
        switch (lastStatu)
        {
            case JumpGameStatus.REACTION:
                this.ProceedPressure = 0.0f;
                if (isRequesetedPressureMatched(jump))
                {
                    return JumpGameStatus.START;
                } else
                {
                    return JumpGameStatus.REACTION;
                }           
            case JumpGameStatus.START:
                this.ProceedPressure = 0.0f;
                if (isRequesetedPressureMatched(jump))
                {
                    return JumpGameStatus.PROCESS;
                }
                else
                {
                    return JumpGameStatus.END;
                }
            case JumpGameStatus.PROCESS:
                if (isRequesetedPressureMatched(jump))
                {
                    return JumpGameStatus.PROCESS;
                }
                else
                {
                    return JumpGameStatus.END;
                }
            case JumpGameStatus.END:
                return JumpGameStatus.JUMP;
            case JumpGameStatus.JUMP:
                return JumpGameStatus.JUMP;
            default:
                return JumpGameStatus.NULL;
        }
    }

    public float CalculateProceedPressure(JumpDirection jump)
    {
        if (jump == JumpDirection.LEFT)
        {
            ProceedPressure += currentPressurePercentLeft * SettingData.GetEnergyCollectionSpeed(ControlModus.INSOLE); ;
        }
        else if (jump == JumpDirection.RIGHT)
        {
            ProceedPressure += currentPressurePercentRight * SettingData.GetEnergyCollectionSpeed(ControlModus.INSOLE); ;
        }
        else if (jump == JumpDirection.FRONT)
        {
            ProceedPressure += 0.5f * ( currentPressurePercentRight + currentPressurePercentLeft ) * SettingData.GetEnergyCollectionSpeed(ControlModus.INSOLE); 
        }

        return ProceedPressure;
    }

    public float GetProceedPressure(float idealPressure)
    {
        Debug.Log("IdealPressure " + idealPressure + "  ProceedPressure  " + ProceedPressure);
        if (ProceedPressure > idealPressure)
        {
            return 1.0f;
        }
        else
        {
            return ProceedPressure / idealPressure;
        }
    }

    public void resetPressureRequirement()
    {
        ProceedPressure = 0.0f;
        matchedNumber = 0;
    }

    public void UpdateSetting(ControlModus modus, float factor)
    {
        try
        {
            this.JumpApp.Model.SettingData.SetControlModus(modus);
            this.SettingData.SetEnergyCollectionSpeed(modus, factor);
            this.SettingData.save(Gamedatacontainer.Userdata.ProbandId);
        }
        catch(Exception e)
        {
            Debug.LogError(ErrorMessage.NO_GAME_CONTAINER_FOUND, this);
            SettingData.save(null);
        }
    }
}

/** Partial class that records the frame score data**/
public partial class JumpGameModel : JumpAppElement
{
    public Score.JumpScoreData JumpScoreData = new Score.JumpScoreData();
    private bool ScoreWasSaved = false;
    public Score.JumpTaskSummary JumpTaskData;

    private float timeToLastSavedFrame = 0;
    private float timeIntervalOfSaving = 0.1f;

    public void SaveFrameData()
    {
        if (timeToLastSavedFrame < timeIntervalOfSaving)
        {
            timeToLastSavedFrame += Time.deltaTime;
        }
        else
        {
            SaveFrameRecordData();
        }
    }

    public void SaveFrameRecordData()
    {
        if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            Score.JumpFrameRecord2 analyzeData = new Score.JumpFrameRecord2();
            analyzeData.InitJumpGameData(Playerdata);
            analyzeData.JumpAnalyzeDataInit(
                this.JumpApp.PlayerController.jumpNo,
                JumpApp.PlayerController.CurrentTaskNo,
                Time.time,
                this.JumpApp.Controller.CurrentStatus.ToString(),
                MainApp.MyPressuresManager.leftIeeSoleData,
                MainApp.MyPressuresManager.rightIeeSoleData,
                MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                MainApp.MyPressuresManager.NormalizedLeftCalPre,
                MainApp.MyPressuresManager.NormalizedRightMtkPre,
                MainApp.MyPressuresManager.NormalizedRightCalPre,
                1.0f
                );
            this.JumpScoreData.jumpFrameRecords2.Add(analyzeData);
        } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            Score.JumpFrameRecord3 analyzeData = new Score.JumpFrameRecord3();
            analyzeData.InitJumpGameData(Playerdata);
            analyzeData.JumpAnalyzeDataInit(
                this.JumpApp.PlayerController.jumpNo,
                JumpApp.PlayerController.CurrentTaskNo,
                Time.time,
                this.JumpApp.Controller.CurrentStatus.ToString(),
                MainApp.MyPressuresManager.InsoleDataV2,
                MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                MainApp.MyPressuresManager.NormalizedLeftCalPre,
                MainApp.MyPressuresManager.NormalizedRightMtkPre,
                MainApp.MyPressuresManager.NormalizedRightCalPre,
                1.0f);
            this.JumpScoreData.jumpFrameRecords3.Add(analyzeData);
        } else
        {
            Score.JumpFrameRecord1 analyzeData = new Score.JumpFrameRecord1();
            analyzeData.InitJumpGameData(Playerdata);
            analyzeData.JumpAnalyzeDataInit(
                this.JumpApp.PlayerController.jumpNo,
                JumpApp.PlayerController.CurrentTaskNo,
                Time.time,
                this.JumpApp.Controller.CurrentStatus.ToString(),
                MainApp.MyPressuresManager.InsoleDataV1,
                MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                MainApp.MyPressuresManager.NormalizedLeftCalPre,
                MainApp.MyPressuresManager.NormalizedRightMtkPre,
                MainApp.MyPressuresManager.NormalizedRightCalPre,
                1.0f);
            this.JumpScoreData.jumpFrameRecords1.Add(analyzeData);
        }
        
        // reset timer
        timeToLastSavedFrame = 0.0f;
    }

    public void InitJumpGameScoreData()
    {
        this.JumpScoreData.jumpGameData = new Score.JumpGameData();
        this.JumpScoreData.jumpGameData.InitJumpGameData(Playerdata, this.gameLevel);
        this.JumpScoreData.jumpGameData.InitJumpGameData(TotalTasksNumber, this.SettingData);
        this.JumpScoreData.jumpGameData.InitCalibationThresholds(
            MainApp.MyPressuresManager.LeftMtkMaxPre, 
            MainApp.MyPressuresManager.LeftMtkMinPre, 
            MainApp.MyPressuresManager.LeftHeelMaxPre, 
            MainApp.MyPressuresManager.LeftHeelMinPre, 
            MainApp.MyPressuresManager.RightMtkMaxPre,
            MainApp.MyPressuresManager.RightMtkMinPre,
            MainApp.MyPressuresManager.RightHeelMaxPre, 
            MainApp.MyPressuresManager.RightHeelMinPre);
        this.ScoreWasSaved = false;
    }

    public void InitJumpTaskData()
    {
        this.JumpTaskData = new Score.JumpTaskSummary(Playerdata);
    }

    public void InitJumpTaskData(int jump)
    {
        this.JumpTaskData = new Score.JumpTaskSummary(Playerdata);
        this.JumpTaskData.jumpNo = jump;
    }

    //public void SaveSensorDateByFrame()
    //{
    //    //if (this.SettingData.GetControlModus() != ControlModus.INSOLE)
    //    //{
    //    //    return; // ignore the saving part
    //    //}
    //    if ( FrameDataShouldSave( Time.deltaTime ) )
    //    {
    //        if (this.JumpApp.Controller.CurrentStatu != JumpGameStatus.STAND_BY)
    //        {
    //            Score.JumpFrameRecord analyzeData = new Score.JumpFrameRecord();
    //            analyzeData.InitJumpGameData(Playerdata);
    //            analyzeData.JumpAnalyzeDataInit(this.JumpApp.PlayerController.jumpNo, CurrentFrameTime, this.JumpApp.Controller.CurrentStatu.ToString(), this.InsoleData);
    //            this.JumpScoreData.jumpFrameRecords.Add(analyzeData);
    //        }
    //    }
    //}


    public void SaveScoreData()
    {
        if (ScoreWasSaved)
        {
            Debug.Log("score has been saved!");
            return;
        }

        this.JumpScoreData.SaveDifficultyLevelPerTask(this.AllTasksDifficultyLevels);
        if (this.Playerdata == null)
        {
            string applicationFolder = Application.persistentDataPath;
            string path1 = System.IO.Path.Combine(applicationFolder, "JumpGameScore");
            this.JumpScoreData.SetInputType(MainApp.MyPressuresManager.CurrentPressuresInput);
            this.JumpScoreData.save(path1);
        }
        else
        {
            this.JumpScoreData.SetInputType(MainApp.MyPressuresManager.CurrentPressuresInput);
            this.JumpScoreData.save(Playerdata.SavedFolder);
        }


        if (Gamedatacontainer != null)
        {
            Gamedatacontainer.jpsData = this.JumpScoreData;
            //save the score data to GameDataContainer
            Game.JpsScoreData newData = new Game.JpsScoreData(gameLevel, JumpApp.PlayerController.jumpNo, JumpApp.PlayerController.CurrentTaskNo);
            Gamedatacontainer.tTestsScoreData.GetJpsTestsScoreDataList().Add(newData);
        }

        ScoreWasSaved = true;
    }


}

/** Partial class that controls the difficulty level**/
public partial class JumpGameModel
{
    [Header("Difficulty related parameter 1: show an arrow to indicate which foot is needed for the next task")]
    public bool FootIndicatorActivated = true; // 
    [Header("Difficulty related parameter 2: if false, only tasks with the forward jumping direction are activated")]
    public bool AllJumpDirectionsActivated = true; // 
    [Header("A value indicating the current difficulty level")]
    public int DifficultyLevel = -1; // -1: easy, 0: normal, 1: hard
    [Header("Values impact when the difficulty level will be changed")]
    public int SwitchDifficultyLevelSucceedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously succeed, then increase the difficuly level
    public int SwitchDifficultyLevelFailedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously failed, then decrease the difficuly level
    public int NumberConsecutiveSuccesses = 0; // number of consecutive successes
    public int NumberConsecutiveFailures = 0; // number of consecutive failures
    public List<int> AllTasksDifficultyLevels = new List<int>();
    [Header("The maximal attempts that are allowed by each stage")]
    public int ConsecutiveFailuresTimes = 0; // number of consecutive successes
    public const int MAX_ALLOWED_ATTEMPT_TIMES = 1; // number of consecutive failure

    /// <summary>
    /// change the difficulty level according to player's performance in the last task
    /// </summary>
    /// <param name="currentTaskSucceed">whether last apple was caught or not?</param>
    public void UpdateDifficultyLevel(bool currentTaskSucceed)
    {
        // save the difficuly level of current mission
        this.AllTasksDifficultyLevels.Add(DifficultyLevel);

        // update the difficuly level for the next coming mission
        if (currentTaskSucceed)
        {
            ConsecutiveFailuresTimes = 0;
            NumberConsecutiveSuccesses++;
            NumberConsecutiveFailures = 0;
            if (NumberConsecutiveSuccesses >= SwitchDifficultyLevelSucceedTimes && DifficultyLevel < 1)
            {
                DifficultyLevel++;
                NumberConsecutiveSuccesses = 0;
                UpdateDifficultyRelatedParameters();
                JumpApp.View.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
        else
        {
            ConsecutiveFailuresTimes++;
            NumberConsecutiveFailures++;
            NumberConsecutiveSuccesses = 0;
            if (NumberConsecutiveFailures >= SwitchDifficultyLevelFailedTimes && DifficultyLevel > -1)
            {
                DifficultyLevel--;
                NumberConsecutiveFailures = 0;
                UpdateDifficultyRelatedParameters();
                JumpApp.View.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
    }

    /// <summary>
    /// change the parameters relating to the difficulty level
    /// </summary>
    private void UpdateDifficultyRelatedParameters()
    {
        switch (DifficultyLevel)
        {
            case -1:
                FootIndicatorActivated = true;
                AllJumpDirectionsActivated = false;
                SettingData.EnergyCollectionSpeedByKeyboard = 0.005f;
                SettingData.EnergyCollectionSpeedByTouch = 0.005f;
                SettingData.EnergyCollectionSpeedByPressure = 0.005f;
                this.JumpApp.View.saveSetting();
                break;
            case 0:
                FootIndicatorActivated = true;
                AllJumpDirectionsActivated = true;
                SettingData.EnergyCollectionSpeedByKeyboard = 0.01f;
                SettingData.EnergyCollectionSpeedByTouch = 0.01f;
                SettingData.EnergyCollectionSpeedByPressure = 0.01f;
                this.JumpApp.View.saveSetting();
                break;
            case 1:
                FootIndicatorActivated = false;
                AllJumpDirectionsActivated = true;
                SettingData.EnergyCollectionSpeedByKeyboard = 0.015f;
                SettingData.EnergyCollectionSpeedByTouch = 0.015f;
                SettingData.EnergyCollectionSpeedByPressure = 0.015f;
                this.JumpApp.View.saveSetting();
                break;
            default:
                Debug.LogError("Invalid Difficulty Level: " + DifficultyLevel);
                break;
        }
    }

    public bool ShouldSkipCurrentStage()
    {
        if (ConsecutiveFailuresTimes>= MAX_ALLOWED_ATTEMPT_TIMES)
        {
            ConsecutiveFailuresTimes = 0;

            // always reduce the difficulty level once by skipping the next stage
            NumberConsecutiveSuccesses = 0;
            NumberConsecutiveFailures = 0;
            if (DifficultyLevel > -1)
            {
                DifficultyLevel--;
                UpdateDifficultyRelatedParameters();
                JumpApp.View.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }

            return true;
        }
        return false;
    }
}

public enum JumpGameStatus
{
    NULL,
    REACTION,
    START,
    PROCESS,
    END,
    JUMP
}