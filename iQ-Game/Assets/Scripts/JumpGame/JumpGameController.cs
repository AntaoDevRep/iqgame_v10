using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class JumpGameController : JumpAppElement, IPressuresInputCallback, IMenuManagerMusicControlCallback {
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;

    public bool isPaused;

    private ForceDistances forceDistances;
    private int taskNo ;
    private float distance;
    private float pressure;

    public JumpGameStatus CurrentStatus;
    private int currentTaskNo;
    public GamePhase gamePhase = GamePhase.START;
    private IEnumerator tutorial;


    // Use this for initialization
    void Start () {
        gamePhase = GamePhase.START;

        // initialize the game model and score
        JumpApp.Model.initGameData();
        JumpApp.Model.InitJumpGameScoreData();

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
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, JumpApp.Controller, JumpApp.Model.Gamedatacontainer.CalibrationDataSet, false, JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST), JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, JumpApp.Controller, JumpApp.Model.Gamedatacontainer.CalibrationDataSet, false, JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST), JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, this, null, JumpApp.Model.Gamedatacontainer.CalibrationDataSet, SoleDataEventMode.BOTH);
                //Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            //Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();

        // set up the initial status of the player
        JumpApp.PlayerController.InitPlayer();

        // initialize the related variables
        CurrentStatus = JumpGameStatus.NULL;
        currentTaskNo = 0;
        isPaused = false;

        // reset model
        this.JumpApp.Model.resetPressureRequirement();

        // start the tutorial or game according to the user configuration
        if (JumpApp.Model.Gamedatacontainer == null )
        {
            gamePhase = GamePhase.TUTORIAL;
            JumpApp.View.EnableTutorialView();

        } else
        {
            if (!JumpApp.Model.Gamedatacontainer.GameData.getWithTutorial())
            {
                gamePhase = GamePhase.GAME;
                JumpApp.View.EnableGameView();
                JumpApp.View.InitializeSetting();
                //CurrentStatus = JumpGameStatus.REACTION;
                playWelcomeAudio();
            }
            else
            {
                gamePhase = GamePhase.TUTORIAL;
                JumpApp.View.EnableTutorialView();
            }
        }
    }

    // Update is called once per frame
    void Update () {
        if (!MainApp.MyMenuManager.WasPaused)
        {
            switch (gamePhase)
            {
                case GamePhase.START:
                    break;
                case GamePhase.TUTORIAL:
                    //tutorialUpdate();
                    break;
                case GamePhase.GAME:
                    gameUpdate();
                    break;
                case GamePhase.END:
                    break;
            }
        }
    }



    private void gameUpdate()
    {
        if (!isPaused)
        {
            if (gamePhase == GamePhase.GAME && CurrentStatus != JumpGameStatus.NULL && CurrentStatus != JumpGameStatus.JUMP)
            {
                JumpApp.Model.SaveFrameData();
            }
            
            if (CurrentStatus != JumpGameStatus.NULL && CurrentStatus != JumpGameStatus.JUMP)
            {
                if (this.JumpApp.Model.SettingData.GetControlModus() == ControlModus.INSOLE)
                {
                    playWithInsole();
                }
                else if (this.JumpApp.Model.SettingData.GetControlModus() == ControlModus.TOUCH)
                {
                    playWithTouch();
                }
                else if (this.JumpApp.Model.SettingData.GetControlModus() == ControlModus.KEYBOARD_SPACE)
                {
                    playWithKeyboard2();
                }
            } else
            {
                Debug.Log(this.gameObject.name + "JumpGameController: gameUpdate is skipped at CurrentStatus: NULL or JUMP");
            }
            //this.JumpApp.Model.SaveSensorDateByFrame();
        }
    }

    private void playWithInsole()
    {
        this.JumpApp.Model.CalculateSensorData(this.JumpApp.PlayerController.GetCurrentJumpDirection(), NormalizedLeftPre, NormalizedRightPre);
        this.CurrentStatus = this.JumpApp.Model.GetCurrentStatu(CurrentStatus, this.JumpApp.PlayerController.GetCurrentJumpDirection());
        //Debug.Log("current status " + this.CurrentStatus.ToString());
        this.JumpApp.View.ShowCurrentStatu(this.CurrentStatus);
        switch (CurrentStatus)
        {
            case JumpGameStatus.NULL:
                JumpApp.View.ControlFootSideIndicator(false, "left");
                break;
            case JumpGameStatus.REACTION:
                JumpApp.View.ControlFootSideIndicator(JumpApp.Model.FootIndicatorActivated, JumpApp.PlayerController.GetFootIndicatorDirection());
                break;
            case JumpGameStatus.START:
                this.JumpApp.PlayerController.OnPressureMatchStarted();
                // always save one frame record by START
                this.JumpApp.Model.SaveFrameRecordData();
                JumpApp.View.ControlFootSideIndicator(JumpApp.Model.FootIndicatorActivated, JumpApp.PlayerController.GetFootIndicatorDirection());
                break;
            case JumpGameStatus.PROCESS:
                this.JumpApp.Model.CalculateProceedPressure(this.JumpApp.PlayerController.GetCurrentJumpDirection());
                this.JumpApp.PlayerController.OnPressureMatchInProcess();
                JumpApp.View.ControlFootSideIndicator(JumpApp.Model.FootIndicatorActivated, JumpApp.PlayerController.GetFootIndicatorDirection());
                break;
            case JumpGameStatus.END:
                this.JumpApp.PlayerController.OnPressureMatchEnded();
                // always save one frame record by END
                this.JumpApp.Model.SaveFrameRecordData();
                JumpApp.View.ControlFootSideIndicator(false, "left");
                break;
            case JumpGameStatus.JUMP:
                break;
            default: break;
        }
    }

    private void playWithTouch()
    {
        this.JumpApp.PlayerController.ControlByTouch();

    }

    /// <summary>
    /// only support space key , deprecated in IQ-Game v6.0.0
    /// </summary>
    private void playWithKeyboard()
    {
        this.JumpApp.PlayerController.ControlElementsWithKeyboard();
    }

    /// <summary>
    /// a mode that allows to use QWAS four keys to play the game
    /// </summary>
    private void playWithKeyboard2()
    {
        playWithInsole();
    }

    /// <summary>
    /// ignore the reset the status flag since it will be always reset in "OnPlayerCollised()"
    /// </summary>
    public void OnPlayerStayedInSamePosition()
    {
        //this.CurrentStatus = JumpGameStatus.REACTION;
        JumpApp.Model.SaveFrameRecordData();
        //Debug.Log(" Gockel stayed on same position because the applied pressure was too small , status changed to " + this.CurrentStatus);
    }


    /// <summary>
    /// record the collision and reset the status flag 
    /// </summary>
    public void OnPlayerCollised()
    {

        //this.CurrentStatus = JumpGameStatus.REACTION;
        JumpApp.Model.SaveFrameRecordData();
        Debug.Log(" Gockel jumpped to stage, status changed to " + this.CurrentStatus);
        StartCoroutine(resetStatus());
    }


    /// <summary>
    /// ignore the reset the status flag since it will be always reset in "OnPlayerCollised()"
    /// </summary>
    public void OnPlayerReset()
    {
        //this.CurrentStatus = JumpGameStatus.REACTION;
        JumpApp.Model.SaveFrameRecordData();
        //Debug.Log(" Gockel falled to water, status changed to " + this.CurrentStatus);
        //StartCoroutine(resetStatus());
    }

    /// <summary>
    /// reset the status flag if the pressure not reaches the minimal pressure requirement
    /// </summary>
    public void OnPressuresTooSmall()
    {
        this.CurrentStatus = JumpGameStatus.REACTION;
    }

    /// <summary>
    /// add a small time interval between tasks in order to let the user prepare for next game
    /// </summary>
    /// <returns></returns>
    private IEnumerator resetStatus()
    {
        yield return new WaitForSeconds(1);

        if (gamePhase==GamePhase.TUTORIAL && (this.JumpApp.PracticeController.StepOfPractices == JumpGamePracticeStep.WELCOME_GAME_GOAL || this.JumpApp.PracticeController.StepOfPractices == JumpGamePracticeStep.CONTROL_DIRECTIONS || this.JumpApp.PracticeController.StepOfPractices == JumpGamePracticeStep.END))
        {
            // skip these steps
        } else if (gamePhase == GamePhase.GAME && CurrentStatus == JumpGameStatus.NULL)
        {
            this.JumpApp.PressureBarController.EnablePressureIndicator();
        } else
        {
            this.CurrentStatus = JumpGameStatus.REACTION;
            this.JumpApp.PressureBarController.EnablePressureIndicator();
            //this.JumpApp.PressureBarController.SetPressureIndicatorPosition(this.JumpApp.PlayerController.GetCurrentJumpDirection());
        }
    }

    public void OnGockelReachedHome()
    {
        this.CurrentStatus = JumpGameStatus.NULL;
        playCongratulationAudio();
        Debug.Log(" Gockel reached home, status changed to " + this.CurrentStatus);
        //this.gamePhase = GamePhase.END;
        StartCoroutine(loadNextScene());
    }
    IEnumerator loadNextScene()
    {
        yield return new WaitForSeconds(6);
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        //this.JumpApp.Model.Gamedatacontainer.loadNextTest();
    }

    public void OnVolumeChanged(float volume)
    {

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


// controller for audios
public partial class JumpGameController : JumpAppElement
{
    private void playWelcomeAudio()
    {
        StartCoroutine(playWelcome());
    }

    IEnumerator playWelcome()
    {
        this.JumpApp.View.enableWelcomeAudio(true);
        this.JumpApp.View.enableCongratulationAudio(false);
        this.JumpApp.View.enableFinishedAudio(false);
        this.JumpApp.View.enableFallToWaterAudio(false);
        yield return new WaitForSeconds(6.0f);
        this.JumpApp.View.enableWelcomeAudio(false);
        Debug.Log("ControllerJumpGameController: playWelcome: set CurrentStatus to: REACTION");
        CurrentStatus = JumpGameStatus.REACTION;
    }


    private void playCongratulationAudio()
    {
        this.gamePhase = GamePhase.END;
        this.JumpApp.View.enableFinishedAudio(true);

        MainApp.MyPressuresManager.StopPressureCollection();

        //StartCoroutine(playCongratulation());
    }

    //IEnumerator playCongratulation()
    //{
    //    //this.JumpApp.View.enableCongratulationAudio(true);
    //    //yield return new WaitForSeconds(5.0f);
    //    //this.JumpApp.View.enableCongratulationAudio(false);
    //    this.gamePhase = GamePhase.END;
    //    this.JumpApp.View.enableFinishedAudio(true);

    //    MainApp.MyPressuresManager.StopPressureCollection();
    //}
}


public enum ControlModus
{
    TOUCH=2,
    KEYBOARD_SPACE=3,
    INSOLE=1
}

public enum GamePhase
{
    START,
    TUTORIAL,
    GAME,
    END
}

interface WaitCallback
{
    void OnWaitFinished();
}