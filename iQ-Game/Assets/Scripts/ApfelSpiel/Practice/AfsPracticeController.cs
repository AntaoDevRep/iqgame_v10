using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AfsPracticeController : AFS_Element, IPressuresInputCallback
{
    [Header("Practice Steps")]
    public List<GameObject> PracticeSteps;
    [Header("Step introductions")]
    public List<GameObject> PracticeStepsTexts;
    [Header("Car controller in practice")]
    public CarMoving MyCarController;
    public GameObject CarInPractice;
    [Header("Practice controller and animator of the current step")]
    public AfsPracticeStepController CurrentStepController;
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;


    public AfsPracticeStep StepOfPractices = AfsPracticeStep.WELCOME_GAME_GOAL;

    // Start is called before the first frame update
    void Start()
    {
        SetUpStep((int)StepOfPractices);

        // recheck the instance of the PressuresManager
        if ( ! MainApp.PressuresManagerInitialized())
        {
            return;
        }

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
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, this, AFS_App.Afs_model.Gamedatacontainer.CalibrationDataSet, false, AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST), AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, this, AFS_App.Afs_model.Gamedatacontainer.CalibrationDataSet, false, AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST), AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, this, null, AFS_App.Afs_model.Gamedatacontainer.CalibrationDataSet, SoleDataEventMode.BOTH);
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
            //Debug.Log("AfsPracticeController update car position with foot side " + CurrentStepController.TaskFootSide.ToString() + NormalizedLeftPre + NormalizedRightPre);
            //MyCarController.UpdateCarPositionsWithJointMotor(CurrentStepController.TaskFootSide, NormalizedLeftPre, NormalizedRightPre);
            MyCarController.UpdateCarPositionWithTransform(CurrentStepController.TaskFootSide, NormalizedLeftPre, NormalizedRightPre);
            
            //MyCarController.Car_Moving_linearwithInputValue(AFS_App.Afs_model.AFS_ControlMode);
        } else
        {
            MyCarController.LockCarPosition();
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

        // disable the car gameobject in the first step...
        if (no == (int)AfsPracticeStep.WELCOME_GAME_GOAL)
        {
            CarInPractice.SetActive(false);
        }
        else
        {
            CarInPractice.SetActive(true);
        }

        // set up the text introduction and controller based on the step number...
        for (int i = 0; i < PracticeSteps.Count; i++)
        {
            if (i == no)
            {
                PracticeSteps[i].SetActive(true);
                PracticeStepsTexts[i].SetActive(true);
                CurrentStepController = PracticeSteps[i].GetComponentInChildren<AfsPracticeStepController>();
                CurrentStepController.GetAudioSource();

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
        MyCarController.Car_Middleposition_Reset2();
        StepOfPractices--;
        SetUpStep((int)StepOfPractices);
    }

    /// <summary>
    /// An event function when user clicked on the start game button
    /// </summary>
    public void OnStartGameButtonClicked()
    {
         MainApp.MyPressuresManager.StopPressureCollection();
        this.AFS_App.Afs_model.AFS_Step = 20;
        this.AFS_App.Afs_viewpresenter.EnableGame();
        this.AFS_App.Afs_controller.GamePanel_Init();
        Time.timeScale = 1.0f;



    }

    /// <summary>
    /// An event function when user clicked on retry practice button
    /// </summary>
    public void OnRetryPracticeButtonClicked()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }


    public void OnEdgeColliderTriggered(string collider)
    {
        Debug.Log("car entered in the " + collider);

        StepOfPractices++;
        SetUpStep((int)StepOfPractices);
    }

    public void OnAllApplesFalled()
    {
        StepOfPractices++;
        SetUpStep((int)StepOfPractices);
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
        //Debug.Log("AfsPracticeController received new pressures: " + leftMtkPre + leftCalPre + rightMtkPre + rightCalPre);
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

public enum AfsPracticeStep
{
    WELCOME_GAME_GOAL = 0,
    CAR_MOVE_TO_RIGHT = 1,
    CAR_MOVE_TO_LEFT = 2,
    CAR_MOVE_TO_APPLE = 3,
    KEEP_PRESSURE = 4,
    CATCH_MORE_APPLES = 5,
    END = 6

}