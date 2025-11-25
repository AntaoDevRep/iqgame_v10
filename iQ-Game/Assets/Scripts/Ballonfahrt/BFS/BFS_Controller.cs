using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Globalization;

public class BFS_Controller : BFS_Element, IPressuresInputCallback, IMenuManagerMusicControlCallback
{
    [Header("Main data container in case of test")]
    public GameObject MainDataContainerInstance;

    [Header("Game background music controller")]
    public GameBackgroundMusicManager BackgroundMusicManager;

    [Header("Status of the game")]
    public BfsGameStatus GameStatus;
    [Header("Status of the task")]
    public BfsTaskStatus TaskStatus;
    [Header("Count of tasks")]
    public int TaskTotalNum = 12;
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;
    [Header("Order of the control foot")]
    //public List<Score.FootArea> ControlFootOrder;
    public Score.FootArea ControlFootArea;

    [Header("Game setting variables")]
    public MainGameDataContainer Gamedatacontainer;
    public String GameStartTime = string.Empty;
    public string SavePath = string.Empty;
    public Game.PlayerData Playerdata;
    public Game.Level gameLevel;
    [Header("Game status variables")]
    public int SmileyMissionNum = 0;
    public int BalloonResetNum = 0;
    public float BalloonCollisedTime = 0.0f;
    private const float BALLOON_MAX_ALLOWED_COLLISION_TIME = 5.0f;
    private const int BALLOON_MAX_ALLOWED_RESET_NUM = 3;
    [Header("Thresholds to scale the pressures")]
    public float PressureScaleRate = 1.0f;
    [Header("Overall collision time of each task")]
    public float BalloonCollisedTimePerTask;

    void Awake()
    {
        Application.targetFrameRate = 50;
    }

    // Use this for initialization
    void Start()
    {
        InitController();

        //NumberFormatInfo nfi = new NumberFormatInfo();
        //nfi.NumberDecimalSeparator = ".";
        //object test_value3 = "33.45f";
        //float test_value1 = 33.45f;
        //float test_value2 = 54.45f;
        //System.Text.StringBuilder sb_als = new StringBuilder();
        //sb_als.Append("Test1").Append(",").Append("Test2").Append(",").Append("Test3").AppendLine();
        //sb_als.Append(test_value1).Append(",").Append(test_value2).Append(",");
        //sb_als.Append(test_value1.ToString(nfi)).Append(",").Append(test_value2.ToString(nfi)).Append(",");

        //if (test_value3 is float)
        //{
        //    sb_als.Append(((float)test_value3).ToString(nfi)).AppendLine();
        //}
        //else
        //{
        //    sb_als.Append(test_value3).AppendLine();
        //}

        //Csv_IO.Save<String>(BfsApp.Controller.Gamedatacontainer.Userdata.SavedFolder + Const.BALLOONGAMEFILENAME + Const.SETTING_DATA + "test" + Const.CSVFILE, sb_als.ToString());

    }

    // Update is called once per frame
    void Update()
    {
        if (!MainApp.MyMenuManager.WasPaused)
        {
            UpdateBalloonGame();
        }
    }

    /// <summary>
    /// initialize the controller by loading the scene
    /// </summary>
    private void InitController()
    {
        try
        {
            MainApp.MyMenuManager.SetMusicControlCallback(this);

            Gamedatacontainer = GameObject.FindObjectOfType<MainGameDataContainer>();

            if (Gamedatacontainer == null)
            {
                Debug.LogError(this.gameObject.name + " Donotdestroy(Gamedatacontainer) could not be found here. create a new one ...");

                // create a new MainDataContainer
                Instantiate(MainDataContainerInstance);
                Gamedatacontainer = GameObject.FindObjectOfType<MainGameDataContainer>();

                // set default values to MainDataContainer
                SetModelToDefault();
            } else
            {
                // set model with MainGameDataContainer
                SetModelWithGameDataContainer();

                //GameResultEvaluator gameResultEvaluator = new GameResultEvaluator();
                //gameResultEvaluator.saveToXml(Gamedatacontainer.Userdata);

            }
        }
        catch (Exception ex)
        {
            Debug.LogError(this.gameObject.name + " Donotdestroy(Gamedatacontainer) could not be found here. " + ex);
        }

        if (Gamedatacontainer != null)
        {
            if (Gamedatacontainer.GameData.getWithTutorial())
            {
                if (Gamedatacontainer.BalloonGameSetting.GetControlFootOrder() == null)
                {
                    // start tutorial firstly ...
                    StartTutorial();
                }
                else
                {
                    // start game directly after played the welcome audio ...
                    SelectControlFoot();
                }
            } else
            {
                // start game directly after played the welcome audio ...
                SelectControlFoot();
            }

            if (Gamedatacontainer.GameData.getGameLevel() == Game.Level.shortV)
            {
                BfsApp.Model.SetSavingInterval(0.1f);
            }
            else if (Gamedatacontainer.GameData.getGameLevel() == Game.Level.middleV)
            {
                BfsApp.Model.SetSavingInterval(0.2f);
            }
            else
            {
                BfsApp.Model.SetSavingInterval(0.3f);
            }
        }
        else
        {
            // start tutorial firstly ...
            StartTutorial();
            //StartTutorial();
        }
    }

    /// <summary>
    /// Submethod of InitController
    /// set the game model if the Gamedatacontainer is not null
    /// </summary>
    private void SetModelWithGameDataContainer()
    {
        // 1. 
        Gamedatacontainer.setTestLoaded();

        // 2. set player data
        Playerdata = Gamedatacontainer.Userdata;
        GameStartTime = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);

        // 4. game level
        gameLevel = Gamedatacontainer.GameData.getGameLevel();

        switch (gameLevel)
        {
            case Game.Level.shortV:
                TaskTotalNum = Score.BFS_ConstData.SHORT_VERSION_TASKS_NUM;
                break;
            case Game.Level.middleV:
                TaskTotalNum = Score.BFS_ConstData.MIDDLE_VERSION_TASKS_NUM;
                break;
            case Game.Level.longV:
                TaskTotalNum = Score.BFS_ConstData.LONG_VERSION_TASKS_NUM;
                break;
            case Game.Level.extraV:
                TaskTotalNum = Score.BFS_ConstData.EXTRA_VERSION_TASKS_NUM;
                break;
            default: break;
        }

        // set data save path
        SavePath = Gamedatacontainer.Userdata.SavedFolder;
        BalloonCollisedTimePerTask = 0;
    }

    /// <summary>
    /// Submethod of InitController
    /// set the game model with default values if the Gamedatacontainer is recreated by null
    /// </summary>
    private void SetModelToDefault()
    {
        // 1.
        //Gamedatacontainer = new MainGameDataContainer();
        Gamedatacontainer.setTestLoaded();

        // 2. set player data
        Playerdata = new Game.PlayerData("P999", "Mustermann", "Max", "Test", "P999D000070T000000");
        GameStartTime = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);

        // 4. game level
        Gamedatacontainer.GameData.setGameLevel((int)Game.Level.middleV);
        gameLevel = Game.Level.middleV;
        TaskTotalNum = 16;

        // set data save path
        SavePath = System.IO.Path.Combine(Application.persistentDataPath, Const.FOLDERNAME);
    }

    /// <summary>
    /// Method to enable the tutorial part
    /// </summary>
    private void StartTutorial()
    {
        GameStatus = BfsGameStatus.TUTORIAL;
        BfsApp.View.EnablePracticePanel();
    }

    /// <summary>
    /// method to enable the choosing control foot part
    /// </summary>
    public void SelectControlFoot()
    {
        GameStatus = BfsGameStatus.SELECT_FOOT;
        BfsApp.View.EnableChooseFootPanel();
        BfsApp.ControlFootView.Init();
    }

    /// <summary>
    /// method to enable the real game 
    /// </summary>
    public void StartGame()
    {
        GameStatus = BfsGameStatus.GAME;
        BfsApp.View.EnableGamePanel();
        BfsApp.Controller.InitializeBalloonGame();

        // 1. initialize new score data

        // 2. setup new skyline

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
            //Debug.Log(MainApp.MyPressuresManager.CurrentPressuresInput);
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, this, Gamedatacontainer.CalibrationDataSet, false, Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST), Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by Thorsis insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, this, Gamedatacontainer.CalibrationDataSet, false, Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST), Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by Thorsis insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, this, null, Gamedatacontainer.CalibrationDataSet, SoleDataEventMode.BOTH);
                //Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            //Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();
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
        NormalizedLeftPre = GetScaledPressure(leftMtkPre);
        NormalizedRightPre = GetScaledPressure(rightMtkPre);
        //Debug.Log("Normalized Pressures: leftMtkPre " + leftMtkPre + " rightMtkPre " + rightMtkPre + " leftCalPre " + leftCalPre + " rightCalPre " + rightCalPre);
    }

    /// <summary>
    /// This function scales the normalized pressure according to the difficulty level
    /// Therefore, the player won´t have to apply extreme strong pressure at difficult tasks because the pressure values will be zoomed up with this function
    /// </summary>
    /// <param name="original_pre">the original pressure without scaling</param>
    /// <returns>the scaling rate in float</returns>
    private float GetScaledPressure(float original_pre)
    {
        if (TaskStatus == BfsTaskStatus.BOTTOM_COLLISION && IsTaskRequiredPressureScaling())
        {
            if (BalloonCollisedTime > 1.0f)
            {
                PressureScaleRate = 1.4f;
            } else
            {
                PressureScaleRate = 1.0f;
            }
        } else
        {
            PressureScaleRate = 1.0f;
        }

        //if (BfsApp.Model.DifficultyLevel == -2 && IsTaskRequiredPressureScaling())
        //{
        //    pre_scale_rate = 1.4f;
        //}
        //else if (BfsApp.Model.DifficultyLevel == -1 && IsTaskRequiredPressureScaling())
        //{
        //    pre_scale_rate = 1.2f;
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
        if (gameLevel == Game.Level.middleV)
        {
            // pressure scaling is necessary during tasks 5,11 which have extreme high obstacles
            return (SmileyMissionNum == 5 || SmileyMissionNum == 11);
        }
        if (gameLevel == Game.Level.longV)
        {
            return (SmileyMissionNum == 5 || SmileyMissionNum == 11 || SmileyMissionNum == 17 || SmileyMissionNum == 23);
        }
        if (gameLevel == Game.Level.middleV)
        {
            return (SmileyMissionNum == 5 || SmileyMissionNum == 11 || SmileyMissionNum == 17 || SmileyMissionNum == 23
                || SmileyMissionNum == 29 || SmileyMissionNum == 35);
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

    /// <summary>
    /// This function is only used before the start of game, like initialization of skylines, balloon, edge colliders.
    /// which means this function is a event function of "Spiel" button.
    /// </summary>
    public void InitializeBalloonGame()
    {

        BfsApp.Model.InitModelbeforePlayingGame();

        //Start of BFS_ballon
        //BfsApp.Ballon.BFS_Ballon_Start();
        //disable the skylines
        BfsApp.View.SetSkylineWithGameLevel(true, gameLevel);

        //BfsApp.Ballon.BFS_Ballon_Init();
        BfsApp.Model.BFS_settingdata.BFS_Settingdata_Speed_setDefault();

        TaskStatus = BfsTaskStatus.TAKING_OFF;
        BfsApp.View.SetPanel(BfsApp.View.TakeOffPanel, true);
        BfsApp.View.SetPanel(BfsApp.View.LandingPanel, false);
        BfsApp.View.SetPanel(BfsApp.View.FailedAfterCollisionPanel, false);
        BfsApp.View.SetPanel(BfsApp.View.FinishPanel, false);
        BfsApp.View.SetPanel(BfsApp.View.ResetPanel, false);

        BfsApp.View.SetUpCollectedSmileyPanel(false, 0, BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getMax());
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);
        BfsApp.PlayerController.SetBalloonToStartPos();
        BfsApp.BFS_cameracontroller.ResetCameraToStartPosition();

    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon taked off and crossed the start line
    /// </summary>
    public void OnBalloonTakenOff()
    {
        TaskStatus = BfsTaskStatus.FLYING;
        BfsApp.View.SetPanel(BfsApp.View.TakeOffPanel, false);
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);

        BackgroundMusicManager.PlayBackgroundMusic(true, 0.01f);
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon collised with the top edge
    /// </summary>
    public void OnBalloonCollisedWithTopEdge()
    {
        if (TaskStatus != BfsTaskStatus.TAKING_OFF && TaskStatus != BfsTaskStatus.LADNING)
        {
            TaskStatus = BfsTaskStatus.TOP_COLLISION;
            BfsApp.PlayerController.SetUpGuidanceArrows(false, true);

        }
        // else ignore the collision event in taking off phase
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon collised with the bottom edge
    /// </summary>
    public void OnBalloonCollisedWithBottomEdge()
    {
        if (TaskStatus != BfsTaskStatus.TAKING_OFF && TaskStatus != BfsTaskStatus.LADNING && TaskStatus != BfsTaskStatus.RESET)
        {
            TaskStatus = BfsTaskStatus.BOTTOM_COLLISION;
            BfsApp.PlayerController.SetUpGuidanceArrows(true, false);

        }
        else if (TaskStatus == BfsTaskStatus.LADNING)
        {
            OnBalloonLanded();
        }
        // else ignore the collision event in taking off phase

    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon returns to the normal position from a collision
    /// </summary>
    public void OnBalloonCollisionStopped()
    {
        if (TaskStatus != BfsTaskStatus.TAKING_OFF && TaskStatus != BfsTaskStatus.LADNING && TaskStatus != BfsTaskStatus.RESET)
        {
            TaskStatus = BfsTaskStatus.FLYING;
            BfsApp.PlayerController.SetUpGuidanceArrows(false, false);
            BfsApp.Model.bfs_data.BFS_Data_Mission_Korrektur_Update(SmileyMissionNum.ToString(), true);
            BalloonCollisedTime = 0.0f;
        }
        // else ignore the collision event in taking off phase
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon has collised with the edges over five seconds
    /// A reset will be triggered after five seconds collision
    /// </summary>
    public void OnBalloonResetTriggered()
    {
        TaskStatus = BfsTaskStatus.RESET;
        BfsApp.View.SetPanel(BfsApp.View.ResetPanel, true);
        BfsApp.View.ResetPanel.GetComponentInChildren<BfsResetBalloonPanel>().ShowPanel();
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);
        BfsApp.Model.bfs_data.BFS_Data_Mission_Neustart_Update(SmileyMissionNum.ToString());

        BalloonResetNum++;
        BfsApp.View.BallonLifePanel_func(true, BALLOON_MAX_ALLOWED_RESET_NUM - BalloonResetNum);

        BackgroundMusicManager.StopBackgroundMusic(true, 0.02f);
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon has been reset after a collision
    /// </summary>
    public void OnBalloonResetFinished()
    {
        TaskStatus = BfsTaskStatus.FLYING;
        BfsApp.View.SetPanel(BfsApp.View.ResetPanel, false);
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);

        BackgroundMusicManager.PlayBackgroundMusic(true, 0.02f);
    }


    public void OnTaskPassed(int task, string mission)
    {
        Debug.Log("balloon flys through the task " + task + " (" + mission + ")");
        BfsApp.Model.UpdateDifficultyLevel(BfsApp.Model.bfs_data.IsMissionSucceed(mission));

        // save the collision time of this task
        BfsApp.Model.bfs_data.BFS_Data_Mission_Collision_Duration_Update(mission, BalloonCollisedTimePerTask);
        BalloonCollisedTimePerTask = 0;
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon has been reset over 3 times and could not be reset anymore
    /// The game is failed after too many collisions
    /// </summary>
    public void OnBalloonFailed()
    {
        TaskStatus = BfsTaskStatus.FINISHED;
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);
        BfsApp.View.SetPanel(BfsApp.View.FailedAfterCollisionPanel, true);

        SaveGameData();

        AudioSource failedAudip = BfsApp.View.FailedAfterCollisionPanel.GetComponentInChildren<AudioSource>();
        if (failedAudip != null)
        {
            Invoke("LoadNextGame", failedAudip.clip.length);
        }

        BackgroundMusicManager.StopBackgroundMusic(true, 0.02f);
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon arrows to the destination 
    /// deprecated on 02-07-2023
    /// </summary>
    public void OnBalloonArrivesToEnd()
    {
        BfsApp.View.BallonLifePanel_func(false, BALLOON_MAX_ALLOWED_RESET_NUM - BalloonResetNum);
        BfsApp.View.SetUpCollectedSmileyPanel(true, BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getValue(), BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getMax());

        TaskStatus = BfsTaskStatus.LADNING;
        //BfsApp.View.SetPanel(BfsApp.View.LandingPanel, true);
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);

        BackgroundMusicManager.StopBackgroundMusic(true, 0.02f);
    }

    /// <summary>
    /// A new method that skips the landing part when the balloon reaches the end line on 02.07.2023
    /// </summary>
    public void OnBalloonArrivesToEndNew()
    {
        BfsApp.View.BallonLifePanel_func(false, BALLOON_MAX_ALLOWED_RESET_NUM - BalloonResetNum);
        BfsApp.View.SetUpCollectedSmileyPanel(true, BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getValue(), BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getMax());
        BackgroundMusicManager.StopBackgroundMusic(true, 0.02f);
        TaskStatus = BfsTaskStatus.FINISHED;
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);
        BfsApp.View.SetPanel(BfsApp.View.LandingPanel, false);
        BfsApp.View.SetPanel(BfsApp.View.FinishPanel, true);
        SaveGameData();
        AudioSource finishAudio = BfsApp.View.FinishPanel.GetComponentInChildren<AudioSource>();
        if (finishAudio != null)
        {
            Invoke("LoadNextGame", finishAudio.clip.length);
        }
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon landed on the ground successfully
    /// deprecated on 02-07-2023
    /// </summary>
    public void OnBalloonLanded()
    {
        TaskStatus = BfsTaskStatus.FINISHED;
        BfsApp.PlayerController.SetUpGuidanceArrows(false, false);
        BfsApp.View.SetPanel(BfsApp.View.LandingPanel, false);
        BfsApp.View.SetPanel(BfsApp.View.FinishPanel, true);

        SaveGameData();

        AudioSource finishAudio = BfsApp.View.FinishPanel.GetComponentInChildren<AudioSource>();
        if (finishAudio != null)
        {
            Invoke("LoadNextGame", finishAudio.clip.length);
        }
    }

    /// <summary>
    /// Submethod controls the game task status
    /// This method will be called once when the balloon collised with a smiley during flying through the city...
    /// </summary>
    public void OnSmileyCollected(int smileyScore)
    {
        BfsApp.Model.BFS_Scoredata.updateCollectedSmileyScore(smileyScore);
        //BfsApp.View.SetUpCollectedSmileyPanel(true, BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getValue(), BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getMax());
    }

    /// <summary>
    /// save the score data if the game finished, failed or skipped...
    /// </summary>
    private void SaveGameData()
    {
        //save the score to the GameContainer
        if (BfsApp.Controller.Gamedatacontainer != null)
        {
            if (BfsApp.Model.bfs_data.bfsGameData.footArea == Score.FootArea.LM)
            {
                BfsApp.Controller.Gamedatacontainer.bfsDataLeft = BfsApp.Model.bfs_data;
            }
            else if (BfsApp.Model.bfs_data.bfsGameData.footArea == Score.FootArea.RM)
            {
                BfsApp.Controller.Gamedatacontainer.bfsDataRight = BfsApp.Model.bfs_data;
            }

            try
            {
                Game.BfsScoreData NewBfsScoreData = new Game.BfsScoreData(gameLevel, ControlFootArea, BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getValue(), BfsApp.Model.BFS_Scoredata.CollectedScoreProp.getMax());
                //Debug.Log("save bfs test score to Gamedatacontainer. Game level: " + BFS_MainApp.BFS_model.gameLevel + " Control Foot: " + BFS_MainApp.BFS_model.controlFoot + " Get Smileys: " + NewBfsScoreData.GetScore());
                BfsApp.Controller.Gamedatacontainer.tTestsScoreData.GetBfsTestsScoreDataList().Add(NewBfsScoreData);
            }
            catch (Exception e)
            {
                //Debug.LogError(e);
            }
        }

        BfsApp.Model.SaveBfsData(MainApp.MyPressuresManager.CurrentPressuresInput);

    }

    /// <summary>
    /// load the next game when the finished or failed audio has been played...
    /// </summary>
    private void LoadNextGame()
    {
        if (Gamedatacontainer.BalloonGameSetting.OnBalloonGameFinished())
        {
            // user played balloon game already twice ...
            Debug.Log("balloon game is finished ... ");
            MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
            //Gamedatacontainer.loadNextTest();
        }
        else
        {
            // user played balloon game only once ...
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }
    }

    /// <summary>
    /// an event function to restart the balloon game
    /// </summary>
    public void RetryBalloonGame()
    {
        if (GameStatus == BfsGameStatus.GAME)
        {
            SaveGameData();
        }
        // user played balloon game only once ...
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    /// <summary>
    /// a method that will be called in the update() and changed by every frame
    /// </summary>
    public void UpdateBalloonGame()
    {
        switch (TaskStatus)
        {
            case BfsTaskStatus.TAKING_OFF:
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(false, BfsApp.Model.BalloonHorizontalFlyingSpeed);
                BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(true, true, NormalizedLeftPre, NormalizedRightPre);
                BfsApp.PlayerController.RotateBalloonInCollision(false, false);

                break;
            case BfsTaskStatus.FLYING:
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(true, BfsApp.Model.BalloonHorizontalFlyingSpeed);
                BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(true, true, NormalizedLeftPre, NormalizedRightPre);
                BfsApp.PlayerController.RotateBalloonInCollision(false, false);
                BfsApp.View.FlyingProgressBarFunc(true);
                BfsApp.Model.SaveFrameData(PressureScaleRate);
                break;

            case BfsTaskStatus.TOP_COLLISION:
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(false, BfsApp.Model.BalloonHorizontalFlyingSpeed);
                BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(false, true, NormalizedLeftPre, NormalizedRightPre);
                BfsApp.PlayerController.RotateBalloonInCollision(false, true);

                CheckCollisedTime();
                BfsApp.Model.SaveFrameData(PressureScaleRate);
                break;

            case BfsTaskStatus.BOTTOM_COLLISION:
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(false, BfsApp.Model.BalloonHorizontalFlyingSpeed);
                BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(true, false, NormalizedLeftPre, NormalizedRightPre);
                BfsApp.PlayerController.RotateBalloonInCollision(true, false);

                CheckCollisedTime();
                BfsApp.Model.SaveFrameData(PressureScaleRate);
                break;

            case BfsTaskStatus.LADNING:
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(false, BfsApp.Model.BalloonHorizontalFlyingSpeed);
                //BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(true, true, NormalizedLeftPre, NormalizedRightPre);
                BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(false, true, 0, 0); // disable user input, ballon lands automatically
                BfsApp.PlayerController.RotateBalloonInCollision(false, false);

                break;

            case BfsTaskStatus.RESET:
                BfsApp.BFS_cameracontroller.MoveCameraHorizontally(false, BfsApp.Model.BalloonHorizontalFlyingSpeed);
                BfsApp.PlayerController.UpdateBalloonPosWithNormalizedPressures(false, false, NormalizedLeftPre, NormalizedRightPre);

                break;
            default:break;
        }
    }


    /// <summary>
    /// Submethod of UpdateBalloonGame()
    /// check the time since the balloon collised with the obstacle
    /// if over 5 seconds, restart or stop the game ....
    /// </summary>
    private void CheckCollisedTime()
    {
        this.BalloonCollisedTimePerTask += Time.deltaTime;
        if (BalloonCollisedTime < BALLOON_MAX_ALLOWED_COLLISION_TIME)
        {
            BalloonCollisedTime += Time.deltaTime;
        }
        else
        {
            BalloonCollisedTime = 0.0f;
            if (BalloonResetNum < BALLOON_MAX_ALLOWED_RESET_NUM)
            {
                OnBalloonResetTriggered();
            }
            else
            {
                OnBalloonFailed();
            }
        }
    }

    /// <summary>
    /// callback function of the IMenuManagerMusicControlCallback from MenuManger
    /// </summary>
    public void OnVolumeChanged(float volume)
    {
        BackgroundMusicManager.ChangeMusicVolume(volume);
    }
}

public enum BfsGameStatus
{
    INIT,
    TUTORIAL,
    SELECT_FOOT,
    GAME,
    END
}

public enum BfsTaskStatus
{
    NULL,
    TAKING_OFF,
    FLYING,
    TOP_COLLISION,
    BOTTOM_COLLISION,
    RESET,
    LADNING,
    FINISHED
}