
using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class FBS_2_Controller : FbsElement, IFbsTaskOrderCallback, IPressuresInputCallback, IMenuManagerMusicControlCallback
{
    [Header("Game background music controller")]
    public GameBackgroundMusicManager BackgroundMusicManager;
    // involoved
    [Header("Next task number (start from 1...)")]
    public int NextTaskNum;
    [Header("Count of tasks")]
    public int TaskTotalNum = 12;
    [Header("Status of the task")]
    public FbsTaskStatus TaskStatus;
    [Header("Status of the game")]
    public FbsGameStatus GameStatus;
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;
    [Header("Time cost of the current task")]
    public float TaskTakedTime = 0.0f;

    public FbsTaskOrderProvider TaskOrderProvider;
    public FbsFeetOrder CurrentTaskOrder;
    public MainGameDataContainer Gamedatacontainer;
    public String GameStartTime = string.Empty;
    public string SavePath = string.Empty;
    public ZeroPressure calibratedBalanceData = new ZeroPressure();

    public Game.PlayerData Playerdata;
    public Game.Level gameLevel;

    [Header("Overall collision time of each task")]
    public float PressureScaleRate = 1.0f;

    private float timeToLastSavedFrame = 0;
    private float timeIntervalOfSaving = 0.1f;                        

    // Use this for initialization
    void Start()
    {
        InitController();
    }

    // Update is called once per frame
    void Update()
    {
        if (!MainApp.MyMenuManager.WasPaused && GameStatus == FbsGameStatus.GAME && TaskStatus != FbsTaskStatus.WELCOME)
        {
            UpdateGame();
        }
    }


    /// <summary>
    /// initialize the fbs application
    /// </summary>
    private void InitController()
    {
        MainApp.MyMenuManager.SetMusicControlCallback(this);

        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            // set model with MainGameDataContainer
            SetModelWithGameDataContainer();
        }
        catch (Exception ex)
        {
            if (Gamedatacontainer == null)
            {
                Debug.LogError(this.gameObject.name + " Donotdestroy(Gamedatacontainer) could not be found here. The model will be set to default mode.");
                // otherwise set default values to model
                SetModelToDefault();
            }
        }

        if (Gamedatacontainer != null && !Gamedatacontainer.GameData.getWithTutorial())
        {
            // start game directly after played the welcome audio ...
            GameStatus = FbsGameStatus.GAME;
            TaskStatus = FbsTaskStatus.WELCOME;
            FBS_2_MainApp.FBS_2_view.SetUpPanel(GameStatus);
            FBS_2_MainApp.FBS_2_view.SetUpLoadGamePanel(true);
            FBS_2_MainApp.FBS_2_view.SetUpGameFinishedPanel(false); 
            Invoke("StartGame", FBS_2_MainApp.FBS_2_view.PlayGameStartAudio());

            if (Gamedatacontainer.GameData.getGameLevel() == Game.Level.shortV)
            {
                timeIntervalOfSaving = 0.1f;
            } else if (Gamedatacontainer.GameData.getGameLevel() == Game.Level.middleV)
            {
                timeIntervalOfSaving = 0.2f;
            } else
            {
                timeIntervalOfSaving = 0.3f;
            }
        }
        else
        {
            // start tutorial firstly ...
            StartTutorial();
        }

        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(0); //normal
    }


    /// <summary>
    /// Start the game directly...
    /// </summary>
    public void StartGame()
    {
        FBS_2_MainApp.FBS_2_model.FbsData = new Score.FBS_Data();

        ZeroPressure zeroPressure = new ZeroPressure();
        zeroPressure.ZeroPressureInit(0.0f, 0.0f, 0.0f, 0.0f);
        TaskOrderProvider = new FbsTaskOrderProvider(zeroPressure, gameLevel);
        NextTaskNum = 0;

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
                //Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false,
                    this,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.CalibrationDataSet,
                    true,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST),
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false,
                    this, null,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.CalibrationDataSet,
                    SoleDataEventMode.BOTH);
                // enable the sensor value smoothing only in the color game ...
                MainApp.MyPressuresManager.InitIeeInsoleSmoothing(true,
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST),
                    FBS_2_MainApp.FBS_2_controller.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            //Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();

        // TODO add a welcome audio before start the first task

        BackgroundMusicManager.PlayBackgroundMusic(true, 0.01f);


        OnTaskStarted();
    }

    public void StartGameAfterTutorial()
    {
        GameStatus = FbsGameStatus.GAME;
        TaskStatus = FbsTaskStatus.WELCOME;
        FBS_2_MainApp.FBS_2_view.SetUpPanel(GameStatus);
        FBS_2_MainApp.FBS_2_view.SetUpLoadGamePanel(true);
        FBS_2_MainApp.FBS_2_view.SetUpGameFinishedPanel(false);
        Invoke("StartGame", FBS_2_MainApp.FBS_2_view.PlayNoWelcomeGameStartAudio());
    }

    /// <summary>
    /// Start the tutorial before the game ...
    /// </summary>
    public void StartTutorial()
    {
        GameStatus = FbsGameStatus.TUTORIAL;
        FBS_2_MainApp.FBS_2_view.SetUpPanel(GameStatus);
    }

    /// <summary>
    /// Submethod of the Update function: the scene elements will be updated per frame
    /// </summary>
    private void UpdateGame()
    {
        SaveFrameSoleData();


        switch (TaskStatus)
        {
            case FbsTaskStatus.REACTION:
                CurrentTaskOrder.WasReacted(NormalizedLeftPre, NormalizedRightPre);
                TaskTakedTime += Time.deltaTime;
                break;
            case FbsTaskStatus.EXECUTION:
                FBS_2_MainApp.FBS_2_view.ShowTimeRestClock(true, CurrentTaskOrder.ExecutionTime + 1);
                FBS_2_MainApp.FBS_2_view.ShowSmiley(true, CurrentTaskOrder);
                CurrentTaskOrder.WasExecuted(NormalizedLeftPre, NormalizedRightPre);
                TaskTakedTime += Time.deltaTime;
                break;
            case FbsTaskStatus.RELEASE:
                CurrentTaskOrder.SkipRelease(); // skip the release part!
                //CurrentTaskOrder.WasReleased(NormalizedLeftPre, NormalizedRightPre);
                TaskTakedTime += Time.deltaTime;
                break;
            case FbsTaskStatus.END:
                break;
            case FbsTaskStatus.SKIP:
                break;
            case FbsTaskStatus.ALL_TASK_FINISHED:
                break;
        }

        if (TaskTakedTime > FbsConsts.TASK_MAX_ALLOWED_DURATION)
        {
            // the task should be skipped
            OnTaskSkipped();
        }
    }

    /// <summary>
    /// Submethod of function: FbsInit()
    /// Initialize model with default setting
    /// </summary>
    private void SetModelToDefault()
    {
        // 1.
        Gamedatacontainer = new MainGameDataContainer();
        Gamedatacontainer.setTestLoaded();

        // 2. set player data
        Playerdata = new Game.PlayerData("P999", "Mustermann", "Max", "Test", "P999D000070T000000");
        GameStartTime = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);

        // 3. calibration values
        //if (Application.platform == RuntimePlatform.Android)
        //{
        //    MainApp.MyPressuresManager.InitPressuresInputByInsole(this, null, false, 0, 0);
        //    Debug.Log(this.gameObject.name + " init pressure input by insole with default thresholds for calibration ...");
        //}
        //else if (Application.platform == RuntimePlatform.WindowsEditor)
        //{
        //    MainApp.MyPressuresManager.InitPressuresInputByKeyboard(this);
        //    Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        //}

        // 4. game level
        Gamedatacontainer.GameData.setGameLevel((int)Game.Level.middleV);
        gameLevel = Game.Level.middleV;
        TaskTotalNum = 16;

        // set data save path
        SavePath = System.IO.Path.Combine(Application.persistentDataPath, Const.FOLDERNAME);
    }

    /// <summary>
    /// Submethod of function: FbsInit()
    /// Initialize model with saved setting in the GameDataContainer
    /// </summary>
    private void SetModelWithGameDataContainer()
    {
        // 1. 
        Gamedatacontainer.setTestLoaded();

        // 2. set player data
        Playerdata = Gamedatacontainer.Userdata;
        GameStartTime = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);

        // 3. calibration values
        //if (Application.platform == RuntimePlatform.Android)
        //{
        //    MainApp.MyPressuresManager.InitPressuresInputByInsole(this, Gamedatacontainer.CalibrationDataSet, true, Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST), Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.COLOR_TEST));
        //    Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
        //}
        //else if (Application.platform == RuntimePlatform.WindowsEditor)
        //{
        //    MainApp.MyPressuresManager.InitPressuresInputByKeyboard(this);
        //    Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        //}

        // 4. game level
        gameLevel = Gamedatacontainer.GameData.getGameLevel();

        switch (gameLevel)
        {
            case Game.Level.shortV:
                TaskTotalNum = 12;
                break;
            case Game.Level.middleV:
                TaskTotalNum = 16;
                break;
            case Game.Level.longV:
                TaskTotalNum = 20;
                break;
            case Game.Level.extraV:
                TaskTotalNum = 24;
                break;
            default: break;
        }

        // set data save path
        SavePath = Gamedatacontainer.Userdata.SavedFolder;
    }

    /// <summary>
    /// Callback function of IPressureSimulatorCallback
    /// </summary>
    /// <param name="leftMtkPre">pressure value of the left forefoot</param>
    /// <param name="rightMtkPre">pressure value of the right forefoot</param>
    /// <param name="leftCalPre">pressure value of the left heel</param>
    /// <param name="rightCalPre">pressure value of the right heel</param>
    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        if (CurrentTaskOrder.LeftFootOrder.FootRegion == FootRegions.lf)
        {
            NormalizedLeftPre = GetScaledPressure(leftMtkPre);
        }
        else if (CurrentTaskOrder.LeftFootOrder.FootRegion == FootRegions.lb)
        {
            NormalizedLeftPre = GetScaledPressure(leftCalPre);
        }
        else
        {
            NormalizedLeftPre = 0.0f;
        }

        if (CurrentTaskOrder.RightFootOrder.FootRegion == FootRegions.rf)
        {
            NormalizedRightPre = GetScaledPressure(rightMtkPre);
        }
        else if (CurrentTaskOrder.RightFootOrder.FootRegion == FootRegions.rb)
        {
            NormalizedRightPre = GetScaledPressure(rightCalPre);
        }
        else
        {
            NormalizedRightPre = 0.0f;
        }

        FBS_2_MainApp.FBS_2_view.MoveArrowBasedOnPressure(NormalizedLeftPre, NormalizedRightPre);
    }

    /// <summary>
    /// This function scales the normalized pressure according to the difficulty level
    /// Therefore, the player won´t have to apply extreme strong pressure at difficult tasks because the pressure values will be zoomed up with this function
    /// </summary>
    /// <param name="original_pre">the original pressure without scaling</param>
    /// <returns>the scaling rate in float</returns>
    private float GetScaledPressure(float original_pre)
    {
        if (CurrentTaskOrder.ReactionTime > 5.0f && IsTaskRequiredPressureScaling())
        {
            PressureScaleRate = 1.4f;
        } else
        {
            PressureScaleRate = 1.0f;
        }
        //if (FBS_2_MainApp.FBS_2_model.DifficultyLevel == -2 && IsTaskRequiredPressureScaling())
        //{
        //    PressureScaleRate = 1.4f;
        //}
        //else if (FBS_2_MainApp.FBS_2_model.DifficultyLevel == -1 && IsTaskRequiredPressureScaling())
        //{
        //    PressureScaleRate = 1.2f;
        //}

        if (PressureScaleRate * original_pre <= 4096.0f)
        {
            //Debug.Log("Sensor pressures were scaled up for" + PressureScaleRate * 100.0f + "%, from " + original_pre + " to " + PressureScaleRate * original_pre);
            return PressureScaleRate * original_pre;
        }
        else
        {
            //Debug.Log("Sensor pressures were scaled up for" + PressureScaleRate * 100.0f + "%, from " + original_pre + " to " + 4096.0f);
            return 4096.0f;
        }

    }

    /// <summary>
    /// A function that checks whether the pressure scaling is necessary in the current task
    /// </summary>
    /// <returns>if yes, returns true</returns>
    private bool IsTaskRequiredPressureScaling()
    {
        if (gameLevel == Game.Level.shortV)
        {
            return (NextTaskNum > 6);
        } else if (gameLevel == Game.Level.middleV)
        {
            // pressure scaling is necessary during tasks 5,11 which have extreme high obstacles
            return (NextTaskNum >8);
        }
        if (gameLevel == Game.Level.longV)
        {
            return (NextTaskNum > 8);
        }
        if (gameLevel == Game.Level.middleV)
        {
            return (NextTaskNum > 8);
        }
        return false;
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

    private void reinitializeTask()
    {
        CurrentTaskOrder = TaskOrderProvider.provideOrder(NextTaskNum, gameLevel);
        CurrentTaskOrder.SetOrderCallback(FBS_2_MainApp.FBS_2_controller);
        TaskStatus = FbsTaskStatus.REACTION;
        TaskTakedTime = 0.0f;

        FBS_2_MainApp.FBS_2_view.ShowTaskNumber(NextTaskNum, TaskTotalNum);
        FBS_2_MainApp.FBS_2_view.ShowTaskRequiredPressureLevelsAndAreas(CurrentTaskOrder);
        FBS_2_MainApp.FBS_2_view.ShowTaskStatusText(true, false, false);
        FBS_2_MainApp.FBS_2_view.ShowTimeRestClock(false, 0);
        FBS_2_MainApp.FBS_2_view.ShowSmiley(false, CurrentTaskOrder);
        FBS_2_MainApp.FBS_2_view.ShowCheckMark(false, false);
        FBS_2_MainApp.FBS_2_view.SetUpLoadGamePanel(false);
    }

    /// <summary>
    /// Start a new task
    /// It could be called from the first start of the game or the end of last task (FbsCheckmark:OnCheckmarkDisappeared())
    /// </summary>
    public void OnTaskStarted()
    {
        if ( NextTaskNum >= TaskTotalNum)
        {
            Debug.Log(" all tasks are finished! ");
            OnAllTasksFinished();
        }
        else
        {           
            NextTaskNum++;
            reinitializeTask();

            //if (NextTaskNum == 4)
            //{
            //    int tasks_1to4_succeed = 0;
            //    for (int n_task = 0; n_task < 4; n_task++)
            //    {
            //        Debug.Log("task: " + n_task + "reaction time: " + TaskOrderProvider.Orders[n_task].ReactionTime + "error time: " + TaskOrderProvider.Orders[n_task].ErrorTime);

            //        if (TaskOrderProvider.Orders[n_task].WasSucceedForDifficultyUpgrade())
            //        {
            //            tasks_1to4_succeed++;
            //            Debug.Log("task: " + n_task + " was succeed for upgrading difficulty level");
            //        }
            //    }
            //    Debug.Log("number of succeed tasks: " + tasks_1to4_succeed);

            //    if (tasks_1to4_succeed < 2)
            //    {
            //        NextTaskNum = 9;
            //        reinitializeTask();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(-1); //easy
            //    }
            //    else
            //    {
            //        NextTaskNum++;
            //        reinitializeTask();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(0); //normal
            //    }
            //}
            //else if (NextTaskNum == 6)
            //{
            //    int tasks_5to6_succeed = 0;
            //    for (int n_task = 4; n_task < 6; n_task++)
            //    {
            //        Debug.Log("task: " + n_task + "reaction time: " + TaskOrderProvider.Orders[n_task].ReactionTime + "error time: " + TaskOrderProvider.Orders[n_task].ErrorTime);

            //        if (TaskOrderProvider.Orders[n_task].WasSucceedForDifficultyUpgrade())
            //        {
            //            tasks_5to6_succeed++;
            //            Debug.Log("task: " + n_task + " was succeed for upgrading difficulty level");
            //        }
            //    }
            //    Debug.Log("number of succeed tasks: " + tasks_5to6_succeed);

            //    if (tasks_5to6_succeed < 2)
            //    {
            //        NextTaskNum = 9;
            //        reinitializeTask();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(-1); //easy
            //    }
            //    else
            //    {
            //        NextTaskNum++;
            //        reinitializeTask();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(1); //hard
            //    }
            //} else if (NextTaskNum == 12)
            //{
            //    int tasks_9to12_succeed = 0;
            //    for (int n_task = 8; n_task < 12; n_task++)
            //    {
            //        Debug.Log("task: " + n_task + "reaction time: " + TaskOrderProvider.Orders[n_task].ReactionTime + "error time: " + TaskOrderProvider.Orders[n_task].ErrorTime);

            //        if (TaskOrderProvider.Orders[n_task].WasSucceedForDifficultyUpgrade())
            //        {
            //            tasks_9to12_succeed++;
            //            Debug.Log("task: " + n_task + " was succeed for upgrading difficulty level");
            //        }
            //    }
            //    Debug.Log("number of succeed tasks: " + tasks_9to12_succeed);

            //    if (tasks_9to12_succeed < 2)
            //    {
            //        NextTaskNum = 16;
            //        Debug.Log(" all tasks are finished! ");
            //        OnAllTasksFinished();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(-1); //easy
            //    }
            //    else
            //    {
            //        NextTaskNum++;
            //        reinitializeTask();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(0); //normal
            //    }
            //}
            //else if (NextTaskNum == 14)
            //{
            //    int tasks_13to14_succeed = 0;
            //    for (int n_task = 12; n_task < 14; n_task++)
            //    {
            //        Debug.Log("task: " + n_task + "reaction time: " + TaskOrderProvider.Orders[n_task].ReactionTime + "error time: " + TaskOrderProvider.Orders[n_task].ErrorTime);

            //        if (TaskOrderProvider.Orders[n_task].WasSucceedForDifficultyUpgrade())
            //        {
            //            tasks_13to14_succeed++;
            //            Debug.Log("task: " + n_task + " was succeed for upgrading difficulty level");
            //        }
            //    }
            //    Debug.Log("number of succeed tasks: " + tasks_13to14_succeed);

            //    if (tasks_13to14_succeed < 2)
            //    {
            //        NextTaskNum = 16;
            //        Debug.Log(" all tasks are finished! ");
            //        OnAllTasksFinished();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(-1); //easy
            //    }
            //    else
            //    {
            //        NextTaskNum++;
            //        reinitializeTask();
            //        FBS_2_MainApp.FBS_2_model.SetupDifficultyLevel(1); //hard
            //    }
            //}
            //else
            //{
            //    NextTaskNum++;
            //    reinitializeTask();
            //}
        }
    }

    /// <summary>
    /// Callback function of IFbsTaskOrderCallback
    /// It will be called when the user reacts to the task requirement and applys suitable pressures in related foot areas
    /// </summary>
    public void OnReactionPhaseFinished()
    {
        TaskStatus = FbsTaskStatus.EXECUTION;
        FBS_2_MainApp.FBS_2_view.ShowTaskStatusText(false, true, false);
        FBS_2_MainApp.FBS_2_view.ShowTimeRestClock(true, 0);
        FBS_2_MainApp.FBS_2_view.ShowSmiley(true, CurrentTaskOrder);
        FBS_2_MainApp.FBS_2_view.ShowCheckMark(false, false);

        //TaskTakedTime = 0.0f;
    }

    /// <summary>
    /// Callback function of IFbsTaskOrderCallback
    /// It will be called when the user has kept the required pressures for 5 seconds
    /// </summary>
    public void OnExecutionPhaseFinished()
    {
        TaskStatus = FbsTaskStatus.RELEASE;
        FBS_2_MainApp.FBS_2_view.ShowTaskStatusText(false, false, true);
        FBS_2_MainApp.FBS_2_view.ShowTimeRestClock(false, 0);
        FBS_2_MainApp.FBS_2_view.ShowSmiley(false, CurrentTaskOrder);
        FBS_2_MainApp.FBS_2_view.ShowCheckMark(true, false);

        //TaskTakedTime = 0.0f;
    }

    /// <summary>
    /// Callback function of IFbsTaskOrderCallback
    /// It will be called when the user releases pressures and navigates to next task
    /// </summary>
    public void OnReleasePhaseFinshed()
    {
        TaskStatus = FbsTaskStatus.END;
        FBS_2_MainApp.FBS_2_view.ShowTaskStatusText(false, false, false);
        // start to disappear the checkmark
        FBS_2_MainApp.FBS_2_view.ShowCheckMark(true, true);

        TaskTakedTime = 0.0f;        
    }


    /// <summary>
    /// If no reaction was detected for 15 seconds, the task will be skipped ...
    /// </summary>
    public void OnTaskSkipped()
    {
        TaskTakedTime = 0.0f;
        TaskStatus = FbsTaskStatus.SKIP;
        Invoke("OnTaskStarted", 1.0f);
    }

    public void OnAllTasksFinished()
    {
        FBS_2_MainApp.FBS_2_view.ShowTaskNumber(NextTaskNum, TaskTotalNum);
        BackgroundMusicManager.StopBackgroundMusic(true, 0.01f);
        FBS_2_MainApp.FBS_2_view.SetUpGameFinishedPanel(true);
        MainApp.MyPressuresManager.StopPressureCollection();
        SaveModel();
        Invoke("LoadNextTest", FBS_2_MainApp.FBS_2_view.PlayGameEndAudio());
    }

    private void LoadNextTest()
    {
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();

        //if (Gamedatacontainer != null)
        //{
        //    Gamedatacontainer.loadNextTest();
        //} else
        //{


        //    MyGUI.instance.loadTest(MyGUI.JUMP_TEST);
        //}
    }


    /// <summary>
    /// an event function to restart the color game
    /// </summary>
    public void RetryColorGame()
    {
        if (GameStatus == FbsGameStatus.GAME)
        {
            //save the score data to GameDataContainer
            SaveModel();

        }
        // user played balloon game only once ...
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    /// <summary>
    /// save sole data by every frame
    /// </summary>
    private void SaveFrameSoleData()
    {
        if (timeToLastSavedFrame < timeIntervalOfSaving)
        {
            timeToLastSavedFrame += Time.deltaTime;
        }
        else
        {
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                // save frame sole data to the FbsData
                Score.FbsFrameRecord2 fbsFrameRecord = new Score.FbsFrameRecord2();
                fbsFrameRecord.Init(Playerdata,
                    NextTaskNum.ToString(),
                    Time.time,
                    TaskStatus.ToString(),
                    MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                    MainApp.MyPressuresManager.NormalizedLeftCalPre,
                    MainApp.MyPressuresManager.NormalizedRightMtkPre,
                    MainApp.MyPressuresManager.NormalizedRightCalPre,
                    MainApp.MyPressuresManager.leftIeeSoleData,
                    MainApp.MyPressuresManager.rightIeeSoleData,
                    this.PressureScaleRate);
                //SaveFrameDataByEveryFrame(SavePath, fbsFrameRecord);
                fbsFrameRecord.updateTaskOrders(CurrentTaskOrder);
                FBS_2_MainApp.FBS_2_model.FbsData.fbsFrameRecords2.Add(fbsFrameRecord);

            } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                // save frame sole data to the FbsData
                Score.FbsFrameRecord3 fbsFrameRecord = new Score.FbsFrameRecord3();
                fbsFrameRecord.Init(Playerdata,
                    NextTaskNum.ToString(),
                    Time.time,
                    TaskStatus.ToString(),
                    MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                    MainApp.MyPressuresManager.NormalizedLeftCalPre,
                    MainApp.MyPressuresManager.NormalizedRightMtkPre,
                    MainApp.MyPressuresManager.NormalizedRightCalPre,
                    MainApp.MyPressuresManager.InsoleDataV2,
                    this.PressureScaleRate);
                //SaveFrameDataByEveryFrame(SavePath, fbsFrameRecord);
                fbsFrameRecord.updateTaskOrders(CurrentTaskOrder);
                FBS_2_MainApp.FBS_2_model.FbsData.fbsFrameRecords3.Add(fbsFrameRecord);
            } else
            {
                // save frame sole data to the FbsData
                Score.FbsFrameRecord1 fbsFrameRecord = new Score.FbsFrameRecord1();
                fbsFrameRecord.Init(Playerdata,
                    NextTaskNum.ToString(),
                    Time.time,
                    TaskStatus.ToString(),
                    MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                    MainApp.MyPressuresManager.NormalizedLeftCalPre,
                    MainApp.MyPressuresManager.NormalizedRightMtkPre,
                    MainApp.MyPressuresManager.NormalizedRightCalPre,
                    MainApp.MyPressuresManager.InsoleDataV1,
                    this.PressureScaleRate);
                //SaveFrameDataByEveryFrame(SavePath, fbsFrameRecord);
                fbsFrameRecord.updateTaskOrders(CurrentTaskOrder);
                FBS_2_MainApp.FBS_2_model.FbsData.fbsFrameRecords1.Add(fbsFrameRecord);
            }                

            // reset timer
            timeToLastSavedFrame = 0.0f;
        }
    }

    /// <summary>
    /// Save data function: save the model data in CSV or JSON files... 
    /// </summary>
    public void SaveModel()
    {
        Thread saveThread = new Thread(calculation);
        saveThread.Start();
    }

    /// <summary>
    /// Submethod of the function: SaveModel
    /// </summary>
    void calculation()
    {
        try
        {
            FBS_2_MainApp.FBS_2_model.FbsData.SetInputType(MainApp.MyPressuresManager.CurrentPressuresInput);
            FBS_2_MainApp.FBS_2_model.FbsData.fbsGameData = new Score.FbsGameData();
            FBS_2_MainApp.FBS_2_model.FbsData.fbsGameData.Init("fbs", this.gameLevel.ToString(), Playerdata, TaskTotalNum, FbsConsts.TASK_EXECUTION_DURATION);
            FBS_2_MainApp.FBS_2_model.FbsData.fbsGameData.initAfsCalibationThresholds(
                MainApp.MyPressuresManager.LeftMtkMaxPre,
                MainApp.MyPressuresManager.LeftMtkMinPre,
                MainApp.MyPressuresManager.LeftHeelMaxPre,
                MainApp.MyPressuresManager.LeftHeelMinPre,
                MainApp.MyPressuresManager.RightMtkMaxPre,
                MainApp.MyPressuresManager.RightMtkMinPre,
                MainApp.MyPressuresManager.RightHeelMaxPre,
                MainApp.MyPressuresManager.RightHeelMinPre);
            FBS_2_MainApp.FBS_2_model.FbsData.fbsTaskSummaries = TaskOrderProvider.provideScoreData(gameLevel, Playerdata.TestId);
            FBS_2_MainApp.FBS_2_model.FbsData.SaveDifficultyLevelPerTask(FBS_2_MainApp.FBS_2_model.AllTasksDifficultyLevels);
            FBS_2_MainApp.FBS_2_model.FbsData.save(SavePath);

            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.fbsData = FBS_2_MainApp.FBS_2_model.FbsData;
                //save the score data to GameDataContainer
                Game.FbsScoreData NewFbsScoreData = new Game.FbsScoreData(gameLevel, FBS_2_MainApp.FBS_2_model.FbsData.GetSucceedTasksNumber(), TaskTotalNum);
                Gamedatacontainer.tTestsScoreData.GetFbsTestsScoreDataList().Add(NewFbsScoreData);
            } 
        }
        catch (Exception ex)
        {
            //Debug.Log(this.name + " : error occurs by saving Fbs model data ... " + ex);
        }
    }


    /// <summary>
    /// save the frame recorded sensor data to file realtimely ...
    /// </summary>
    /// <param name="savedFolder"></param>
    /// <param name="frameRecord"></param>
    /// <returns></returns>
    public bool SaveFrameDataByEveryFrame(string savedFolder, Score.FbsFrameRecord1 frameRecord)
    {
        string _path;
        try
        {
            if (savedFolder == null || savedFolder == "")
            {
                Debug.LogError("Empty savedFolder string by saving single sole data ...");
                return false;
            }
            else
            {
                _path = savedFolder + "/" + "FBS-Ad.csv";
            }

            string str1 = Directory.GetParent(_path).FullName;
            if (!Directory.Exists(str1))
            {
                Debug.Log("the given path " + str1 + " doesn't exist..., create a new folder");
                Directory.CreateDirectory(str1);
            }
            else
            {
                Debug.Log("the given path " + str1 + " exists...");
            }

            if (frameRecord == null)
            {
                Debug.Log("frameRecord is empty...");
                return false;
            }

            if (!File.Exists(_path))
            {
                // add a headline to the table
                System.Text.StringBuilder dataString = new StringBuilder();
                int index = 0;
                for (index = 0; index < frameRecord.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = frameRecord.GetType().GetProperties()[index];
                    dataString.Append(info.Name);
                    index++;
                    if (index < frameRecord.GetType().GetProperties().Length)
                    {
                        dataString.Append(",");
                    }
                    else if (index == frameRecord.GetType().GetProperties().Length)
                    {
                        dataString.AppendLine();
                    }
                }

                //save the value
                for (index = 0; index < frameRecord.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = frameRecord.GetType().GetProperties()[index];
                    object value = info.GetValue(frameRecord, null);
                    dataString.Append(value);
                    index++;
                    if (index < frameRecord.GetType().GetProperties().Length)
                    {
                        dataString.Append(",");
                    }
                    //else
                    //{
                    //    dataString.AppendLine();
                    //}
                }

                Debug.Log("File " + _path + " doesn't exist..., create a new file");
                FileStream filestream = new FileStream(_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.WriteLine(dataString);
                    Stream_writer.Close();
                    filestream.Close();
                    Debug.Log("The given data is successfully saved to :" + _path);
                    return true;
                }
                else
                {
                    Debug.LogError("Could not create a stream writer for saving.");
                    return false;
                }
            }
            else
            {
                // add directly the add to the end
                System.Text.StringBuilder dataString = new StringBuilder();
                int index = 0;
                for (index = 0; index < frameRecord.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = frameRecord.GetType().GetProperties()[index];
                    object value = info.GetValue(frameRecord, null);
                    dataString.Append(value);
                    index++;
                    if (index < frameRecord.GetType().GetProperties().Length)
                    {
                        dataString.Append(",");
                    }
                    //else
                    //{
                    //    dataString.AppendLine();
                    //}
                }

                Debug.Log("File " + _path + " exists...");
                FileStream filestream = new FileStream(_path, FileMode.Append, FileAccess.Write, FileShare.None);
                StreamWriter Stream_writer = new StreamWriter(filestream, Encoding.UTF8);
                if (Stream_writer != null)
                {
                    Stream_writer.WriteLine(dataString);
                    Stream_writer.Close();
                    filestream.Close();
                    Debug.Log("The given data is successfully saved to :" + _path);
                    return true;
                }
                else
                {
                    Debug.LogError("Could not create a stream writer for saving.");
                    return false;
                }
            }
        }
        catch (System.Exception e)
        {
            //Debug.LogError(e);
            return false;
        }
    }

    public bool SaveTaskSummary()
    {
        return true;
    }

    /// <summary>
    /// callback function of the IMenuManagerMusicControlCallback from MenuManger
    /// </summary>
    public void OnVolumeChanged(float volume)
    {
        BackgroundMusicManager.ChangeMusicVolume(volume);
    }
}