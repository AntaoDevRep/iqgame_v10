using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class JumpGamePracticeController : JumpAppElement, IPressuresInputCallback
{
    [Header("Practice Steps")]
    public List<GameObject> PracticeSteps;
    [Header("Step introductions")]
    public List<GameObject> PracticeStepsTexts;
    [Header("Practice controller and animator of the current step")]
    public JumpGamePracticeStepController CurrentStepController;
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;
    [Header("Enum indicating the content of the practice step")]
    public JumpGamePracticeStep StepOfPractices = JumpGamePracticeStep.WELCOME_GAME_GOAL;

    // local variables
    private List<int> PracticeStepTakeNumbers = new List<int> { 1, 5, 3, 2, 4 };
    public JumpDirection JumpDirectionInPractice;
    public int StageTaskNumberInPractice = 0;
    public JumpGameStatus JumpGameStatusInPractice;
    private float ProceedPressureInPractice = 0.0f;
    private bool releaseAllowed = false;

    //public Text StatusText;
    //public Text TotalPressureText;

    // Start is called before the first frame update
    void Start()
    {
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
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, this, JumpApp.Model.Gamedatacontainer.CalibrationDataSet, false, JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST), JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, this, JumpApp.Model.Gamedatacontainer.CalibrationDataSet, false, JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST), JumpApp.Model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.JUMP_TEST));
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
    }

    // Update is called once per frame
    void Update()
    {
        PracticeUpdate();
    }

    /// <summary>
    /// a update function in pratice to control the movements of the pressure indicator and Gockel
    /// </summary>
    private void PracticeUpdate()
    {
        if (StepOfPractices == JumpGamePracticeStep.WELCOME_GAME_GOAL
            || StepOfPractices == JumpGamePracticeStep.PRESSURE_INDICATOR
            || StepOfPractices == JumpGamePracticeStep.CONTROL_DIRECTIONS
            || StepOfPractices == JumpGamePracticeStep.END)
        {
            // no movement in the above-mentioned steps ...
            return;
        }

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
    }

    private void playWithInsole()
    {
        if (StepOfPractices == JumpGamePracticeStep.RELEASE_FEET && releaseAllowed)
        {
            this.JumpApp.Model.CalculateSensorData(JumpDirectionInPractice, NormalizedLeftPre, NormalizedRightPre);
            this.JumpGameStatusInPractice = this.JumpApp.Model.GetCurrentStatu(JumpGameStatusInPractice, JumpDirectionInPractice);
            if (this.JumpGameStatusInPractice == JumpGameStatus.END)
            {
                this.JumpApp.PlayerController.OnPressureMatchEnded();
            }
        }
        else if (StepOfPractices == JumpGamePracticeStep.APPLY_RIGHT_PRESSURE)
        {
            this.JumpApp.Model.CalculateSensorData(JumpDirectionInPractice, NormalizedLeftPre, NormalizedRightPre);
            this.JumpGameStatusInPractice = this.JumpApp.Model.GetCurrentStatu(JumpGameStatusInPractice, JumpDirectionInPractice);
            if (JumpGameStatusInPractice == JumpGameStatus.END)
            {
                JumpGameStatusInPractice = JumpGameStatus.PROCESS;
            }
            //Debug.Log("current status " + this.CurrentStatus.ToString());
            this.JumpApp.View.ShowCurrentStatu(JumpGameStatusInPractice);
            switch (JumpGameStatusInPractice)
            {
                case JumpGameStatus.NULL:
                    break;
                case JumpGameStatus.REACTION:
                    break;
                case JumpGameStatus.START:
                    this.JumpApp.PlayerController.OnPressureMatchStarted();
                    break;
                case JumpGameStatus.PROCESS:
                    ProceedPressureInPractice = this.JumpApp.Model.CalculateProceedPressure(JumpDirectionInPractice);
                    this.JumpApp.PlayerController.OnPressureMatchInProcess();
                    if (this.JumpApp.PlayerController.PressuresAreMatched())
                    {
                        StepOfPractices++;
                        SetUpStep((int)StepOfPractices);
                    }
                    break;
                case JumpGameStatus.END:

                    //this.JumpApp.PlayerController.OnPressureMatchEnded();
                    break;
                case JumpGameStatus.JUMP:
                    break;
                default: break;
            }
        }
        else if (StepOfPractices == JumpGamePracticeStep.FREE_PRACTICE)
        {
            this.JumpApp.Model.CalculateSensorData(JumpDirectionInPractice, NormalizedLeftPre, NormalizedRightPre);
            this.JumpGameStatusInPractice = this.JumpApp.Model.GetCurrentStatu(JumpGameStatusInPractice, JumpDirectionInPractice);
            //Debug.Log("current status " + this.CurrentStatus.ToString());
            this.JumpApp.View.ShowCurrentStatu(JumpGameStatusInPractice);
            switch (JumpGameStatusInPractice)
            {
                case JumpGameStatus.NULL:
                    break;
                case JumpGameStatus.REACTION:
                    break;
                case JumpGameStatus.START:
                    this.JumpApp.PlayerController.OnPressureMatchStarted();
                    break;
                case JumpGameStatus.PROCESS:
                    ProceedPressureInPractice = this.JumpApp.Model.CalculateProceedPressure(JumpDirectionInPractice);
                    this.JumpApp.PlayerController.OnPressureMatchInProcess();
                    break;
                case JumpGameStatus.END:
                    this.JumpApp.PlayerController.OnPressureMatchEnded();
                    break;
                case JumpGameStatus.JUMP:
                    break;
                default: break;

            }
        }
    }

    private void playWithTouch()
    {
        this.JumpApp.PlayerController.ControlByTouch();

    }

    /// <summary>
    /// a mode that allows to use QWAS four keys to play the game
    /// </summary>
    private void playWithKeyboard2()
    {
        playWithInsole();
    }

    private void LetGockelJumpInStep4()
    {
        releaseAllowed = true;
    }


    private void FaceGockelToFront()
    {
        this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.FRONT);
        this.JumpApp.PlayerController.SpawnStageForTutorial(JumpDirection.FRONT, 1);
    }

    private void FaceGockelToLeft()
    {
        this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.LEFT);
        this.JumpApp.PlayerController.SpawnStageForTutorial(JumpDirection.LEFT, 1);
    }

    private void FaceGockelToRight()
    {
        this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.RIGHT);
        this.JumpApp.PlayerController.SpawnStageForTutorial(JumpDirection.RIGHT, 1);
    }

    /// <summary>
    /// a function that will be called when Gockel jumps to the next stage 
    /// </summary>
    public void OnGockelJumppedToNextStage()
    {
        JumpGameStatusInPractice = JumpGameStatus.REACTION;
        JumpApp.Model.ProceedPressure = 0.0f;

        if (StepOfPractices == JumpGamePracticeStep.RELEASE_FEET)
        {
            StepOfPractices++;
            SetUpStep((int)StepOfPractices);
        }
        else if (StepOfPractices == JumpGamePracticeStep.FREE_PRACTICE)
        {
            if (PracticeStepTakeNumbers.Count == 0)
            {
                StepOfPractices++;
                SetUpStep((int)StepOfPractices);
            }
            else
            {

            }
        }
    }

    /// <summary>
    /// a function that will be called when Gockel jumps to the same stage
    /// </summary>
    public void OnGockelJumppedToSameStage()
    {
        JumpGameStatusInPractice = JumpGameStatus.REACTION;
        JumpApp.Model.ProceedPressure = 0.0f;
    }

    /// <summary>
    /// a function that will ne called when Gockel falls into water
    /// </summary>
    public void OnGockelFallsIntoWater()
    {
        JumpGameStatusInPractice = JumpGameStatus.REACTION;
        JumpApp.Model.ProceedPressure = 0.0f;

    }

    /// <summary>
    /// reset the status flag if the pressure not reaches the minimal pressure requirement
    /// </summary>
    public void OnPressuresTooSmall()
    {
        JumpGameStatusInPractice = JumpGameStatus.REACTION;
        JumpApp.Model.ProceedPressure = 0.0f;

    }

    /// <summary>
    /// a function to provide next task for the PlayerController in Practice
    /// </summary>
    /// <returns></returns>
    public int GetNextTaskNumber()
    {
        if (PracticeStepTakeNumbers.Count == 0)
        {
            return 0;
        }
        else
        {
            StageTaskNumberInPractice = PracticeStepTakeNumbers[0];
            PracticeStepTakeNumbers.RemoveAt(0);
            Debug.Log("next task number " + StageTaskNumberInPractice + " from the array length of " + PracticeStepTakeNumbers.Count);

            return StageTaskNumberInPractice;
        }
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
                CurrentStepController = PracticeSteps[i].GetComponentInChildren<JumpGamePracticeStepController>();
                CurrentStepController.GetAudioSource();

                if (StepOfPractices == JumpGamePracticeStep.WELCOME_GAME_GOAL)
                {
                    this.JumpApp.PlayerController.EnableGockelsAnimation(GockelAnimation.IDLE);
                    this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.BACK);
                    this.JumpApp.PressureBarController.DisablePressureIndicator();
                }
                else if (StepOfPractices == JumpGamePracticeStep.PRESSURE_INDICATOR)
                {
                    this.JumpApp.PressureBarController.DisablePressureIndicator();
                }
                else if (StepOfPractices == JumpGamePracticeStep.APPLY_RIGHT_PRESSURE)
                {
                    JumpDirectionInPractice = JumpDirection.FRONT;
                    this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.FRONT);
                    this.JumpApp.PressureBarController.EnablePressureIndicator();
                    //this.JumpApp.PressureBarController.SetPressureIndicatorPosition(JumpDirection.FRONT);
                    this.JumpApp.PressureBarController.SetRectToIdealPositionByPressure(0.5f);
                    JumpGameStatusInPractice = JumpGameStatus.REACTION;
                }
                else if (StepOfPractices == JumpGamePracticeStep.RELEASE_FEET)
                {
                    Invoke("LetGockelJumpInStep4", CurrentStepController.StepInfoAudio.clip.length);
                }
                else if (StepOfPractices == JumpGamePracticeStep.CONTROL_DIRECTIONS)
                {
                    this.JumpApp.PressureBarController.DisablePressureIndicator();
                    this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.BACK);
                    Invoke("FaceGockelToFront", 4.5f);
                    Invoke("FaceGockelToLeft", 8.5f);
                    Invoke("FaceGockelToRight", 12.5f);
                }
                else if (StepOfPractices == JumpGamePracticeStep.FREE_PRACTICE)
                {
                    this.JumpApp.PlayerController.SpawnStage(true);
                    //this.JumpApp.PlayerController.DestroyAllDemoStages();
                    //JumpDirectionInPractice = PracticeStepJumpDirections[0];
                    this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.FRONT);
                    this.JumpApp.PressureBarController.EnablePressureIndicator();
                    //this.JumpApp.PressureBarController.SetPressureIndicatorPosition(JumpDirectionInPractice);
                }
                else if (StepOfPractices == JumpGamePracticeStep.END)
                {
                    this.JumpApp.PlayerController.rotatoPlayer(GockelFaceToSide.BACK);
                    this.JumpApp.PressureBarController.DisablePressureIndicator();
                }

                if (i != PracticeSteps.Count - 1)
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
        //MyGockelController.Car_Middleposition_Reset();
        StepOfPractices--;
        SetUpStep((int)StepOfPractices);
    }

    /// <summary>
    /// An event function when user clicked on the start game button
    /// </summary>
    public void OnStartGameButtonClicked()
    {
        // set a flag in data container to load game directly next time  
        MainApp.MyPressuresManager.StopPressureCollection();
        Time.timeScale = 1.0f;
        if (JumpApp.Model.Gamedatacontainer != null)
        {
            if (JumpApp.Model.Gamedatacontainer.GameData.getWithTutorial())
            {
                JumpApp.Model.Gamedatacontainer.GameData.setWithTutorial(false);
            }
        }

        SceneManager.LoadScene("JumpGame");
    }

    /// <summary>
    /// An event function when user clicked on retry practice button
    /// </summary>
    public void OnRetryPracticeButtonClicked()
    {
        SceneManager.LoadScene("JumpGame");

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

public enum JumpGamePracticeStep
{
    WELCOME_GAME_GOAL = 0,
    PRESSURE_INDICATOR = 1,
    APPLY_RIGHT_PRESSURE = 2,
    RELEASE_FEET = 3,
    CONTROL_DIRECTIONS = 4,
    FREE_PRACTICE = 5,
    END = 6

}