using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

//public class Car_Control_Data
//{
//    public int Car_Left_Moving_ControlMode = 1;
//    public int Car_Right_Moving_ControlMode = 1;

//    public float Car_Left_Moving_Value = 0.0f;
//    public float Car_Right_Moving_Value = 0.0f;

//    public Car_Control_Data()
//    {
//        Car_Left_Moving_Value = 0.0f;
//        Car_Right_Moving_Value = 0.0f;
//    }

//    public void Car_Control_Data_Update(FootAreasInputData FootAreas_InputData)
//    {
//        switch (Car_Left_Moving_ControlMode)
//        {
//            case 1:
//                Car_Left_Moving_Value = FootAreas_InputData.LeftFront_InputValue;
//                break;
//            case 2:
//                Car_Left_Moving_Value = FootAreas_InputData.LeftBack_InputValue;
//                break;
//            case 3:
//                Car_Left_Moving_Value = (FootAreas_InputData.LeftFront_InputValue + FootAreas_InputData.LeftBack_InputValue) / 2;
//                break;
//        }
//        switch (Car_Right_Moving_ControlMode)
//        {
//            case 1:
//                Car_Right_Moving_Value = FootAreas_InputData.RightFront_InputValue;
//                break;
//            case 2:
//                Car_Right_Moving_Value = FootAreas_InputData.RightBack_InputValue;
//                break;
//            case 3:
//                Car_Right_Moving_Value = (FootAreas_InputData.RightFront_InputValue + FootAreas_InputData.RightBack_InputValue) / 2;
//                break;
//        }
//        ////Debug.Log("Car_Right_Moving_Value" + Car_Right_Moving_Value);
//        ////Debug.Log("Car_Left_Moving_Value" + Car_Left_Moving_Value);

//    }


//}

public partial class AFS_Model : AFS_Element
{
    //Game Status
    public int AFS_Step = 0;
    public AfsControlMode AFS_ControlMode = AfsControlMode.Sole;
    //Score data
    public Score.AFS_ScoreData AFS_Scoredata = new Score.AFS_ScoreData();
    public Setting.AFS_Settingdata Afs_settingdata = new Setting.AFS_Settingdata();
    public Score.AFS_Data Afs_data = new Score.AFS_Data();
    public Score.AFS_MissionData AFS_Present_AppleMissiondata = new Score.AFS_MissionData();
    public Score.AFS_MissionData AFS_Nxet_AppleMissiondata = new Score.AFS_MissionData();

    //parameters for controller
    public float Apple_Task_TimeInterval /*= 1.0f(06,12,2016)*/;//parameter to control the time interval between two apples´ falling
    //not use now
    public float EachAppleTaskDurationThreshold /*= 5.0f*/;//parameter to control the time interval of apple´ growing(Growing)
    //public float EachAppleGrowingDuration /*= 3.0f*/;//parameter to control the time duration of apple´ growing(Growing)
    public int Apples_Total_SetNumber /*= 18*/;
    //public float AppleFalling_Speed_Parameter /*= 0.5f*/; // replaced by AFS_App.Afs_model.AppleFallingSpeed on 10.07.2022
    public float Car_Speed_Parameter /*= 1.0f*/;
    public float ReactionPhase1_Percent; //0.1 = 10%
    public float Threshold_1_ReactionEvaluation; //0.8
    public float Threshold_2_ReactionEvaluation; //not use by now
    public float Threshold_1_ErrorEvaluation; //2  if error_num<2 is good
    public float Threshold_2_ErrorEvaluation;

    public string GameStatus = string.Empty;


    public MainGameDataContainer Gamedatacontainer = null;

    public Vector2 Car_Moving_Vector2;
    //parameters for control mode of input data



    public float Start_Wait_Time = 0.0f;
    public float Start_Wait_Time_Threshold;
    public float Apple_Wait_Time = 0.0f;
    public GameObject Mother_Apple;
    public GameObject Carriage_plane;
    public List<GameObject> Apples_List;
    public List<Vector3> Apples_List_Positions;
    public List<Vector3> Apples_List_Tutorialphase_Positions;
    public bool Apples_reset_flag = false;

    public int Falled_Apple_Num = 0;
    public int Falling_Apple_Number = 0;
    public int Collect_Apples_Num = 0;

    public bool ScoreData_SavedFlag = false;

    //the FootAreas_InputData
    //public FootAreasInputData FootAreas_InputData = new FootAreasInputData();
    //public Car_Control_Data Car_Controldata = new Car_Control_Data();

    public GameObject ApplesLocations_short;
    public GameObject ApplesLocations_middle;
    public GameObject ApplesLocations_long;
    public GameObject ApplesLocations_extra;
    public GameObject AppleLocationTutorialPhase;

    [Header("Difficulty related parameter 1: a float value impacts the size of the apple")]
    public float AppleFinalSize = 1.0f; // range: 0.8 ~ 1.2 (small ~ large)
    [Header("Difficulty related parameter 2: a float value impacts the falling speed of the apple")]
    public float AppleFallingSpeed = 0.3f; // range: 0.1 ~ 0.5 (slow ~ fast)
    [Header("Difficulty related parameter 3: a float value impacts the growing time duration of the apple")]
    public float AppleGrowingTimeDuration = 3.0f; // range: 1 ~ 5 (short ~ long)
    [Header("Difficulty related parameter 4: make apple blinking to remind the player where the next apple falls")]
    public bool AppleBlinkingActivated = false; // 
    [Header("Difficulty related parameter 5: show an arrow to indicate which foot is needed for the next task")]
    public bool FootIndicatorActivated = false; // 
    [Header("A value indicating the current difficulty level")]
    public int DifficultyLevel = 0; // -2: easiest, -1: easy, 0: normal, 1: hard, and 2:hardest
    [Header("Values impact when the difficulty level will be changed")]
    public int SwitchDifficultyLevelSucceedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously succeed, then increase the difficuly level
    public int SwitchDifficultyLevelFailedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously failed, then decrease the difficuly level
    public int NumberConsecutiveSuccesses = 0; // number of consecutive successes
    public int NumberConsecutiveFailures = 0; // number of consecutive failures
    [Header("A bool value that indicates whether too long time has been taken to bring the car to the ideal area after the first reaction")]
    public bool ReactionTimeOverLimit = false;
    public List<int> AllTasksDifficultyLevels = new List<int>();

    // Use this for initialization
    void Start()
    {


        //Debug.Log("start of AFS_Model");

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// change the difficulty level according to player's performance in the last task
    /// </summary>
    /// <param name="currentTaskSucceed">whether last apple was caught or not?</param>
    public void UpdateDifficultyLevel(int mission_no, bool currentTaskSucceed)
    {
        // save the difficuly level of current mission
        this.AllTasksDifficultyLevels.Add(DifficultyLevel);

        // update the difficuly level for the next coming mission
        if (currentTaskSucceed)
        {
            NumberConsecutiveSuccesses++;
            NumberConsecutiveFailures = 0;
            if (NumberConsecutiveSuccesses>= SwitchDifficultyLevelSucceedTimes && DifficultyLevel<2)
            {
                DifficultyLevel++;
                NumberConsecutiveSuccesses = 0;
                UpdateDifficultyRelatedParameters();
                AFS_App.Afs_viewpresenter.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
        else
        {
            NumberConsecutiveFailures++;
            NumberConsecutiveSuccesses = 0;
            if (NumberConsecutiveFailures >= SwitchDifficultyLevelFailedTimes && DifficultyLevel > -2)
            {
                DifficultyLevel--;
                NumberConsecutiveFailures = 0;
                UpdateDifficultyRelatedParameters();
                AFS_App.Afs_viewpresenter.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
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
            case -2:
                AppleFinalSize = 1.2f; // range: 0.8 ~ 1.2 (small ~ large)
                AppleFallingSpeed = 0.1f; // range: 0.1 ~ 0.5 (slow ~ fast)
                AppleGrowingTimeDuration = 5.0f; // range: 1 ~ 5 (short ~ long)
                AppleBlinkingActivated = true; // if true, make apple blinking to remind the player where the next apple falls
                FootIndicatorActivated = true; // if true, show an arrow to indicate which foot is needed for the next task
                break;
            case -1:
                AppleFinalSize = 1.1f; // range: 0.8 ~ 1.2 (small ~ large)
                AppleFallingSpeed = 0.2f; // range: 0.1 ~ 0.5 (slow ~ fast)
                AppleGrowingTimeDuration = 4.0f; // range: 1 ~ 5 (short ~ long)
                AppleBlinkingActivated = true; // if true, make apple blinking to remind the player where the next apple falls
                FootIndicatorActivated = true; // if true, show an arrow to indicate which foot is needed for the next task
                break;
            case 0:
                AppleFinalSize = 1.0f; // range: 0.8 ~ 1.2 (small ~ large)
                AppleFallingSpeed = 0.3f; // range: 0.1 ~ 0.5 (slow ~ fast)
                AppleGrowingTimeDuration = 3.0f; // range: 1 ~ 5 (short ~ long)
                AppleBlinkingActivated = false; // if true, make apple blinking to remind the player where the next apple falls
                FootIndicatorActivated = false; // if true, show an arrow to indicate which foot is needed for the next task
                break;
            case 1:
                AppleFinalSize = 0.9f; // range: 0.8 ~ 1.2 (small ~ large)
                AppleFallingSpeed = 0.4f; // range: 0.1 ~ 0.5 (slow ~ fast)
                AppleGrowingTimeDuration = 2.0f; // range: 1 ~ 5 (short ~ long)
                AppleBlinkingActivated = false; // if true, make apple blinking to remind the player where the next apple falls
                FootIndicatorActivated = false; // if true, show an arrow to indicate which foot is needed for the next task
                break;
            case 2:
                AppleFinalSize = 0.8f; // range: 0.8 ~ 1.2 (small ~ large)
                AppleFallingSpeed = 0.5f; // range: 0.1 ~ 0.5 (slow ~ fast)
                AppleGrowingTimeDuration = 1.0f; // range: 1 ~ 5 (short ~ long)
                AppleBlinkingActivated = false; // if true, make apple blinking to remind the player where the next apple falls
                FootIndicatorActivated = false; // if true, show an arrow to indicate which foot is needed for the next task
                break;
            default:
                Debug.LogError("Invalid Difficulty Level: "+ DifficultyLevel);
                break;
        }
    }

    public void Apples_Positions_Init()
    {
        Apples_List_Positions.Clear();
        Apple[] applelocations;
        switch (this.gameLevel)
        {
            case Game.Level.shortV:
                applelocations = ApplesLocations_short.GetComponentsInChildren<Apple>();
                ApplesLocations_middle.SetActive(false);
                ApplesLocations_long.SetActive(false);
                ApplesLocations_extra.SetActive(false);
                break;
            case Game.Level.middleV:
                applelocations = ApplesLocations_middle.GetComponentsInChildren<Apple>();
                ApplesLocations_short.SetActive(false);
                ApplesLocations_long.SetActive(false);
                ApplesLocations_extra.SetActive(false);
                break;
            case Game.Level.longV:
                applelocations = ApplesLocations_long.GetComponentsInChildren<Apple>();
                ApplesLocations_short.SetActive(false);
                ApplesLocations_middle.SetActive(false);
                ApplesLocations_extra.SetActive(false);
                break;
            case Game.Level.extraV:
                applelocations = ApplesLocations_extra.GetComponentsInChildren<Apple>();
                ApplesLocations_short.SetActive(false);
                ApplesLocations_middle.SetActive(false);
                ApplesLocations_long.SetActive(false);
                break;
            default:
                applelocations = ApplesLocations_short.GetComponentsInChildren<Apple>();
                ApplesLocations_middle.SetActive(false);
                ApplesLocations_long.SetActive(false);
                ApplesLocations_extra.SetActive(false);
                break;
        }
        //set the total apple number in the setting data...
        this.Afs_settingdata.AFS_Settingdata_setTasksnum(applelocations.Length);

        for (int i = 0; i < applelocations.Length; i++)
        {
            Apples_List_Positions.Add(applelocations[i].transform.position);
            applelocations[i].gameObject.SetActive(false);
        }
        this.Apples_Total_SetNumber = applelocations.Length;
        //Debug.Log("Apples total number is set as " + this.Apples_Total_SetNumber);

    }
    public void Apples_Positions_TutorialPhase_Init()
    {
        Apples_List_Tutorialphase_Positions.Clear();
        Apple[] applelocations = AppleLocationTutorialPhase.GetComponentsInChildren<Apple>();
        for (int i = 0; i < applelocations.Length; i++)
        {
            Apples_List_Tutorialphase_Positions.Add(applelocations[i].transform.position);
            applelocations[i].gameObject.SetActive(false);
        }

    }

    public void Apples_Destroy()
    {
        foreach (GameObject apple in this.Apples_List)
        {
            Destroy(apple);
        }
        this.Apples_List.Clear();
        //Debug.Log("All apples are destroyed!");
    }

    public void TutorialsApples_Destroy()
    {
        foreach (GameObject apple in this.Apples_List)
        {
            Destroy(apple);
        }
        this.Apples_List.Clear();
        //Debug.Log("All apples are destroyed!");
    }

    public void Apples_List_Init()
    {
        //Create apples in the scene with the number defined by the variable: "Apples_Total_SetNumber"

        this.AFS_Scoredata.AFS_ScoreData_Clear();
        Falled_Apple_Num = 0;
        Falling_Apple_Number = 0;
        Collect_Apples_Num = 0;
        Apple_Wait_Time = 0.0f;
        this.GameStatus = "Counting";
        foreach (Vector3 Apple_Position in Apples_List_Positions)
        {
            //create apples until reaching the setting number (Apples_Total_SetNumber)
            if (Apples_List_Positions.IndexOf(Apple_Position) < this.Apples_Total_SetNumber)
            {
                GameObject NewApple = (GameObject)Instantiate(Mother_Apple, Apple_Position, Quaternion.identity);
                Apple Apple_Scripts = NewApple.GetComponent<Apple>();
                Apple_Scripts.Apple_Status = "Disable"; //disapple all the apples, new start
                Apple_Scripts.isActive = false;
                NewApple.transform.localScale = new Vector3(0.20f, 0.20f, 1.0f);
                this.Apples_List.Add(NewApple);
            }
            else
            {
                if (this.Apples_List.Count == this.Apples_Total_SetNumber)
                {
                    //Debug.Log("Apples are successfully setted!");
                }
                else
                {
                    //Debug.Log("Apples objects num and setting num are different, please check the setting!");
                }
                break;
            }
        }
        //GameObject[] Apples = GameObject.FindGameObjectsWithTag("Apple");

    }

    public void IsReactionTimeOverLimit(int apple_no, float apple_life_time)
    {
        this.ReactionTimeOverLimit = AFS_Scoredata.MissionData_List[apple_no].IsReactionTimeOverLimit(apple_no, apple_life_time);
    }

    public void Apples_List_TutorialPhase_Init()
    {
        //Create apples in the scene with the number defined by the variable: "Apples_Total_SetNumber"

        this.AFS_Scoredata.AFS_ScoreData_Clear();
        Falled_Apple_Num = 0;
        Falling_Apple_Number = 0;
        Collect_Apples_Num = 0;
        Apple_Wait_Time = 0.0f;
        this.GameStatus = "Counting";
        foreach (Vector3 Apple_Position in Apples_List_Tutorialphase_Positions)
        {
            //create apples until reaching the setting number (Apples_Total_SetNumber)
            if (Apples_List_Positions.IndexOf(Apple_Position) < this.Apples_Total_SetNumber)
            {
                GameObject NewApple = (GameObject)Instantiate(Mother_Apple, Apple_Position, Quaternion.identity);
                Apple Apple_Scripts = NewApple.GetComponent<Apple>();
                Apple_Scripts.Apple_Status = "Disable"; //disapple all the apples, new start
                NewApple.transform.localScale = new Vector3(0.20f, 0.20f, 1.0f);
                this.Apples_List.Add(NewApple);
            }
            else
            {
                if (this.Apples_List.Count == this.Apples_Total_SetNumber)
                {
                    //Debug.Log("Apples are successfully setted!");
                }
                else
                {
                    //Debug.Log("Apples objects num and setting num are different, please check the setting!");
                }
                break;
            }
        }
        //GameObject[] Apples = GameObject.FindGameObjectsWithTag("Apple");

    }

    public void AFS_model_Init()
    {
#if UNITY_EDITOR
        this.AFS_ControlMode = AfsControlMode.Keyboard;
#elif UNITY_ANDROID
        this.AFS_ControlMode = AfsControlMode.Sole;
#else
        this.AFS_ControlMode = AfsControlMode.Sole;
#endif
        try
        {
            // try to get the instance of Gamedatacontainer
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            // If Gamedatacontainer is available in this scene, the following code will be run...
            // then load the game data from Gamedatacontainer
            LoadGameData();
        }
        catch (System.Exception MyreceiverException)
        {
            Debug.Log(this.gameObject.name + " Gamedatacontainer is missing! ");
            // otherwise, create new game data will default values...
            CreateNewGameData();
        }

        AFS_App.Afs_model.AFS_Step = 3;
        this.Apple_Wait_Time = 0.0f;
        //AFS_App.MainApp.My_Data_Receiver.DataReceiver_Initialization();
    }

    /// <summary>
    /// Load game data from the founded Gamedatacontainer...
    /// </summary>
    private void LoadGameData()
    {
        if (Gamedatacontainer.Userdata != null)
        {
            Playerdata = Gamedatacontainer.Userdata;
            Game_Start_Time = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);
            Result_Output_FilePath = this.Playerdata.ProbandId + "-" + this.Game_Start_Time;
            Result_Output_ScreenshotName = "AFS-Ergebnis.png";
        }

        if (Gamedatacontainer.GameData != null)
        {
            this.gameLevel = Gamedatacontainer.GameData.getGameLevel();

            if (this.gameLevel == Game.Level.shortV)
            {
                SetSavingInterval(0.1f);
            }
            else if (this.gameLevel == Game.Level.middleV)
            {
                SetSavingInterval(0.2f);
            }
            else
            {
                SetSavingInterval(0.3f);
            }
        }

        Gamedatacontainer.setTestLoaded();
    }

    /// <summary>
    /// create new game data with some default values...
    /// </summary>
    private void CreateNewGameData()
    {
        Playerdata = new Game.PlayerData("testId", "", "", "", "testerId");
        Game_Start_Time = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);
        Result_Output_FilePath = this.Playerdata.ProbandId + "-" + this.Game_Start_Time;
        Result_Output_ScreenshotName = "AFS-Ergebnis.png";
        gameLevel = Game.Level.shortV;
    }


    public void Model_Afs_data_Save()
    {
        Thread saveThread = new Thread(saveAfsData);
        saveThread.Start();
    }

    void saveAfsData()
    {
        try
        {
            AFS_App.Afs_model.Afs_data.SetInputType(MainApp.MyPressuresManager.CurrentPressuresInput);
            AFS_App.Afs_model.Afs_data.AFS_Data_Init(Playerdata, this.gameLevel, this.Afs_settingdata, this.AFS_Scoredata, this.Apples_Total_SetNumber, this.EachAppleTaskDurationThreshold);
            AFS_App.Afs_model.Afs_data.afsGameData.initAfsCalibationThresholds(
                MainApp.MyPressuresManager.LeftMtkMaxPre,
                MainApp.MyPressuresManager.LeftMtkMinPre,
                MainApp.MyPressuresManager.LeftHeelMaxPre,
                MainApp.MyPressuresManager.LeftHeelMinPre,
                MainApp.MyPressuresManager.RightMtkMaxPre,
                MainApp.MyPressuresManager.RightMtkMinPre,
                MainApp.MyPressuresManager.RightHeelMaxPre, 
                MainApp.MyPressuresManager.RightHeelMinPre);
            AFS_App.Afs_model.Afs_data.afsGameData.initAfsCarMovingThreshold(AFS_App.Afs_CarController.CarMoveMaxPressure, AFS_App.Afs_CarController.CarMoveMinPressure, CarMoving.FARTEST_LEFT_POSITION, CarMoving.FARTEST_RIGHT_POSITION);
            AFS_App.Afs_model.Afs_data.SaveDifficultyLevelPerTask(this.AllTasksDifficultyLevels);
            if (Gamedatacontainer != null)
            {
                AFS_App.Afs_model.Afs_data.save(Gamedatacontainer.Userdata.SavedFolder);
                Gamedatacontainer.afsData = Afs_data;
            }
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }

    public FootSide GetControlFootSide()
    {
        if ( AFS_Scoredata.MissionData_List[Falling_Apple_Number].Score_S_Tasktype == "right")
        {
            return FootSide.RIGHT;
        }
        else 
        {
            return FootSide.LEFT;
        }
    }

}

public partial class AFS_Model : AFS_Element
{
    //public bool Framesoledata_Saving_Flag = false;
    public float LastFrameTime = 0.0f;
    public string Realtime_Task_Name = string.Empty;

    public Game.PlayerData Playerdata = new Game.PlayerData();
    public string Game_Start_Time = string.Empty;
    public string Result_Output_FilePath = string.Empty;
    public string Result_Output_ScreenshotName = string.Empty;
    public Game.Level gameLevel = Game.Level.shortV;

    public float navigationWaitTime = 0.0f;
    public float navigationWaitTimeThreshold;

    public bool appleTestFinished = false;

    //public bool FrameDataShouldSave(float deltaTime)
    //{
    //    this.CurrentFrameTime += deltaTime;
    //    if (this.CurrentFrameTime == 0 && this.LastFrameTime == 0)
    //    {
    //        return true;
    //    }
    //    else if (this.CurrentFrameTime - this.LastFrameTime < Const.FRAME_SAVING_INTERVAL)
    //    {
    //        return false;
    //    }
    //    else
    //    {
    //        this.LastFrameTime = this.CurrentFrameTime;
    //        return true;
    //    }
    //}

    private float timeToLastSavedFrame = 0;
    private float timeIntervalOfSaving = 0.1f;

    public void SetSavingInterval(float freq)
    {
        this.timeIntervalOfSaving = freq;
    }

    public void SaveFrameData()
    {
        if (timeToLastSavedFrame < timeIntervalOfSaving)
        {
            timeToLastSavedFrame += Time.deltaTime;
        }
        else
        {
            // save frame data once
            Vector3 Carposition = new Vector3();
            Vector3 Applepositon = new Vector3();
            string appleStatus = "Reset";
            string carStatus = "Reset";
            if (AFS_App.Afs_model.Falled_Apple_Num >= 1 && AFS_App.Afs_model.Falled_Apple_Num <= AFS_App.Afs_model.Apples_Total_SetNumber)
            {
                if (AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number] != null)
                {
                    Apple Applescript = AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number].GetComponent<Apple>();
                    Carposition = AFS_App.Afs_CarController.Car.gameObject.transform.position;
                    Applepositon = Applescript.gameObject.transform.position;
                    appleStatus = Applescript.Apple_Status;
                    carStatus = Applescript.Car_Status;
                }
            }

            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                Score.AfsFrameRecord2 Afs_analysisdata = new Score.AfsFrameRecord2();
                Afs_analysisdata.AFS_Analysedaten_Init(AFS_App.Afs_model.Playerdata,
                    AFS_App.Afs_model.Falled_Apple_Num.ToString(),
                    Time.time,
                    appleStatus,
                    carStatus,
                    MainApp.MyPressuresManager.leftIeeSoleData,
                    MainApp.MyPressuresManager.rightIeeSoleData,
                    Carposition, Applepositon,
                    MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                    MainApp.MyPressuresManager.NormalizedLeftCalPre,
                    MainApp.MyPressuresManager.NormalizedRightMtkPre,
                    MainApp.MyPressuresManager.NormalizedRightCalPre,
                    AFS_App.Afs_controller.PressureScaleRate
                    );
                AFS_App.Afs_model.Afs_data.afsFrameRecords2.Add(Afs_analysisdata);

            } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                Score.AfsFrameRecord3 Afs_analysisdata = new Score.AfsFrameRecord3();
                Afs_analysisdata.AFS_Analysedaten_Init(AFS_App.Afs_model.Playerdata,
                    AFS_App.Afs_model.Falled_Apple_Num.ToString(),
                    Time.time,
                    appleStatus,
                    carStatus,
                    MainApp.MyPressuresManager.InsoleDataV2,
                    Carposition, Applepositon,
                    MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                    MainApp.MyPressuresManager.NormalizedLeftCalPre,
                    MainApp.MyPressuresManager.NormalizedRightMtkPre,
                    MainApp.MyPressuresManager.NormalizedRightCalPre,
                    AFS_App.Afs_controller.PressureScaleRate);
                AFS_App.Afs_model.Afs_data.afsFrameRecords3.Add(Afs_analysisdata);
            }                   
            else
            {
                Score.AfsFrameRecord1 Afs_analysisdata = new Score.AfsFrameRecord1();
                Afs_analysisdata.AFS_Analysedaten_Init(AFS_App.Afs_model.Playerdata,
                    AFS_App.Afs_model.Falled_Apple_Num.ToString(),
                    Time.time,
                    appleStatus,
                    carStatus,
                    MainApp.MyPressuresManager.InsoleDataV1,
                    Carposition, Applepositon,
                    MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                    MainApp.MyPressuresManager.NormalizedLeftCalPre,
                    MainApp.MyPressuresManager.NormalizedRightMtkPre,
                    MainApp.MyPressuresManager.NormalizedRightCalPre,
                    AFS_App.Afs_controller.PressureScaleRate);
                AFS_App.Afs_model.Afs_data.afsFrameRecords1.Add(Afs_analysisdata);
            }                   

            // reset timer
            timeToLastSavedFrame = 0.0f;
        }
    }
}

public enum AfsControlMode
{
    Sole,
    Keyboard,
    Touch,
    Test
}