using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;


public partial class CalibrationController : MainapplicationElement, IPressuresInputCallback
{
    private const float MAX_PRESSURE_CALIBRATION = 20.0f; //The max pressure value that used to calculate the max height of the pressure flag on the pole

    //[Header("Controller that collects the sensor data")]
    //public PressuresManager MyPressuresManager;

    [Header("UI elements")]
    //UI elements
    public GameObject SittingCalibration;
    public GameObject StandingCalibration;
    public GameObject SittingCalibrationTimer;
    public GameObject StandingCalibrationTimer;
    public Button StartSittingCalibrationBtn;
    public Button StartStandingCalibrationBtn;
    public Button StartTestButton;
    public Text sitCalibrationResultText;
    public Text standCalibrationResultText;
    public Slider weightInputSlider;
    public Text weightDisplayText;

    public GameObject InputWeightPanel;
    public GameObject calibrationPanel;
    public GameObject calibrationFinishedPanel;
    public GameObject calibrationRepeatPanel;

    public Text calibrationPanelHeadline;
    public GameObject calibrationPanelTimer;
    public GameObject startButton;
    public GameObject pressureFlagPole;
    public GameObject pressureFlag;
    public GameObject loadingPanel;
    public Text loadingTimeLeftText;
    public Text consoleText;
    public Text stepShortText;
    public Image postureImage;
    public Text timeLeftTimerText;
    public GameObject walkingImage;
    public GameObject beepVoice;
    public GameObject checkmark;
    public List<Sprite> postureImages;
    public List<String> stepConsoleTexts;
    public List<String> stepShortTexts;
    public List<GameObject> stepAudios;

    public GameObject Step0Demo;
    public GameObject Step1Demo;
    public GameObject Step2Demo;
    public GameObject Step3Demo;
    public GameObject Step4Demo;
    private CalibrationStep0PressureViewer pressureViewer;

    [Header("A view to display the pressure thresholds")]
    public CalibrationThresholdViewer ThresholdViewer;

    //Variables
    private List<CalibrationFrameData1> stepCalibrationThorsisSoleData = new List<CalibrationFrameData1>();
    private List<CalibrationFrameData2> stepCalibrationIeeSoleData = new List<CalibrationFrameData2>();
    private List<CalibrationFrameData3> stepCalibrationThorsisSole2Data = new List<CalibrationFrameData3>();

    //private List<Sole.SoleData> stepSoleData = new List<Sole.SoleData>();
    //private List<Score.IeeInsolesData> stepIeeSoleData = new List<Score.IeeInsolesData>();

    //private Sole.SoleData sittingAverageData = new Sole.SoleData();
    //private Sole.SoleData standingAverageData = new Sole.SoleData();
    public bool isRecording = false;
    private float sampledTime = 0.0f;
    public int inputedWeight = 0;
    public bool calibrationStarted = false;
    public int calibrationStep = 0;
    public int calibrationTotalSteps = 9;
    public float stepsWaitedTime = 0.0f;
    public bool calibrationStepLoaded = false;
    public List<float> stepsIntervals;
    public List<float> stepsPressureRecordingDuration;
    public float calibratedTime = 0.0f;
    public int calibrationPeroid;
    private const int CALIBRATION = 1;
    private const int WEIGHT = 2;
    private const int FINISH = 3;
    private const int REAPEAT = 4;
    private float weight = 0.0f;
    private bool calibrationDataSaved = false;
    private bool beepIsPlaying = false;
    MainGameDataContainer Gamedatacontainer;
    //public SensorDataViewer sensorDataViewer;
    //private Sole.SoleData soleData;
    //private Vector3 timerTextStartPos = new Vector3(284, -100, 0);
    //private Vector3 timerTextChangedPos1 = new Vector3(284, -100, 0);

    // thresholds for the calibration
    //private float minRange = 0.0f;
    private float maxRange = 0.0f;
    private float minRangeForefoot = 0.0f;
    private float minRangeHeel = 0.0f;

    // Use this for initialization
    void Start()
    {
        //initUI();
        //MainApp.My_Data_Receiver.DataReceiver_Initialization();
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.CalibrationDataSet = new CalibrationDataSet(); ;
            }
            //sensorDataViewer = GameObject.Find("SensorDataView").GetComponentInChildren<SensorDataViewer>();
        }
        catch (Exception ex)
        {
            //Debug.LogException(ex, this);
        }

        initCalibrationSteps();
        InitPressureManager();
    }

    // Update is called once per frame
    void Update()
    {
        calibrationController();
    }

    /// <summary>
    /// build the callback functions of the data collector
    /// </summary>
    private void InitPressureManager()
    {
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
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(true, this, null, Gamedatacontainer.CalibrationDataSet, SoleDataEventMode.BOTH);
                //Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
            } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(true, this, Gamedatacontainer.CalibrationDataSet, false, Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST), Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST));
            }
            else 
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(true, this, Gamedatacontainer.CalibrationDataSet, false, Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST), Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.BALLOON_TEST));
                //Debug.Log(this.gameObject.name + " init pressure input by Thorsis insole with saved calibration thresholds ...");
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByCalibrationStep(true, this);
            MainApp.MyPressuresManager.CalibrationStep = getCalibrationType(calibrationStep);
            //Debug.Log(this.gameObject.name + " init pressure input by calibrationStep ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();
        // 4. initialize the calibration thresholds
        if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            minRangeForefoot = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_FOREFOOT;
            minRangeHeel = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_HEEL;
            //minRange = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE;
            maxRange = CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_IEE_INSOLE;
        }
        else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            minRangeForefoot = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_FOREFOOT;
            minRangeHeel = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_HEEL;
            //minRange = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2;
            maxRange = CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2;
        }else
        {
            minRangeForefoot = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_FOREFOOT;
            minRangeHeel = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_HEEL;
            //minRange = CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE;
            maxRange = CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE;
        }
    }

    /// <summary>
    /// callback method of the interface IPressuresInputCallback
    /// that sends the normalized pressures of the insole
    /// </summary>
    /// <param name="leftMtkPre"></param>
    /// <param name="rightMtkPre"></param>
    /// <param name="leftCalPre"></param>
    /// <param name="rightCalPre"></param>
    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        //if (calibrationStep == 0)
        //{
        //    rightMtkPres.Add(rightMtkPre);
        //    rightCalPres.Add(rightCalPre);
        //    leftMtkPres.Add(leftMtkPre);
        //    leftCalPres.Add(leftCalPre);
        //} 
        //// show the checkmark according to the measured pressure
        //else if (calibrationStep == 1 || calibrationStep == 2 || calibrationStep == 3 || calibrationStep == 4)
        //{
        //    rightMtkPres.Add(rightMtkPre);
        //    rightCalPres.Add(rightCalPre);
        //    leftMtkPres.Add(leftMtkPre);
        //    leftCalPres.Add(leftCalPre);
        //    checkmark.SetActive(isPressureReached(getCalibrationType(calibrationStep)));
        //}          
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
        if (calibrationStep == 0)
        {
            rightMtkPres.Add(rightMtkPre);
            rightCalPres.Add(rightCalPre);
            leftMtkPres.Add(leftMtkPre);
            leftCalPres.Add(leftCalPre);
            checkmark.SetActive(isBalanceSittingPressuresOk(leftMtkPre, rightMtkPre, leftCalPre, rightCalPre));
        }
        // show the checkmark according to the measured pressure
        else if (calibrationStep == 1 || calibrationStep == 2 || calibrationStep == 3 || calibrationStep == 4)
        {
            rightMtkPres.Add(rightMtkPre);
            rightCalPres.Add(rightCalPre);
            leftMtkPres.Add(leftMtkPre);
            leftCalPres.Add(leftCalPre);
            checkmark.SetActive(isPressureReached(getCalibrationType(calibrationStep), leftMtkPre, rightMtkPre, leftCalPre, rightCalPre));
        }

        if (pressureViewer != null)
        {
            pressureViewer.showPressureByColors(MainApp.MyPressuresManager.CurrentPressuresInput, leftMtkPre, rightMtkPre, leftCalPre, rightCalPre);

        }
    }

    private void initCalibrationSteps()
    {
        beepVoice.SetActive(false);
        calibrationPeroid = CALIBRATION;
        calibrationStep = 1;
        stepsWaitedTime = 0.0f;
        calibrationStepLoaded = false;
        calibrationDataSaved = false;
        if (calibrationPanelTimer != null)
        {
            calibrationPanelTimer.SetActive(false);
        }
        //if (startButton != null)
        //{
        //    startButton.SetActive(true);
        //}
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        if (timeLeftTimerText != null)
        {
            timeLeftTimerText.gameObject.SetActive(false);
            //timeLeftTimerText.transform.localPosition = timerTextStartPos;
        }

        if (walkingImage != null)
        {
            walkingImage.SetActive(false);
        }

        if (InputWeightPanel != null)
        {
            InputWeightPanel.SetActive(false);
        }

        if (calibrationPanel != null)
        {
            calibrationPanel.SetActive(true);
        }

        if (calibrationFinishedPanel != null)
        {
            calibrationFinishedPanel.SetActive(false);
        }

        if (calibrationRepeatPanel != null)
        {
            calibrationRepeatPanel.SetActive(false);
        }        
    }

    private void restartCalibration()
    {
        beepVoice.SetActive(false);
        calibrationPeroid = CALIBRATION;
        stepsWaitedTime = 0.0f;
        calibrationStepLoaded = false;
        calibrationDataSaved = false;
        if (calibrationPanelTimer != null)
        {
            calibrationPanelTimer.SetActive(false);
        }
        //if (startButton != null)
        //{
        //    startButton.SetActive(true);
        //}
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        if (timeLeftTimerText != null)
        {
            timeLeftTimerText.gameObject.SetActive(false);
        }

        if (walkingImage != null)
        {
            walkingImage.SetActive(false);
        }

        if (InputWeightPanel != null)
        {
            InputWeightPanel.SetActive(false);
        }

        if (calibrationPanel != null)
        {
            calibrationPanel.SetActive(true);
        }

        if (calibrationFinishedPanel != null)
        {
            calibrationFinishedPanel.SetActive(false);
        }

        if (calibrationRepeatPanel != null)
        {
            calibrationRepeatPanel.SetActive(false);
        }
    }

    private void showRepeatInfo(int step)
    {
        beepVoice.SetActive(false);
        calibrationPeroid = REAPEAT;
        calibrationStep = step;
        stepsWaitedTime = 0.0f;
        calibrationStepLoaded = false;
        calibrationDataSaved = false;
        if (calibrationPanelTimer != null)
        {
            calibrationPanelTimer.SetActive(false);
        }
        //if (startButton != null)
        //{
        //    startButton.SetActive(true);
        //}
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        if (timeLeftTimerText != null)
        {
            timeLeftTimerText.gameObject.SetActive(false);
        }

        if (walkingImage != null)
        {
            walkingImage.SetActive(false);
        }

        if (InputWeightPanel != null)
        {
            InputWeightPanel.SetActive(false);
        }

        if (calibrationPanel != null)
        {
            calibrationPanel.SetActive(false);
        }

        if (calibrationFinishedPanel != null)
        {
            calibrationFinishedPanel.SetActive(false);
        }

        if (calibrationRepeatPanel != null)
        {
            calibrationRepeatPanel.SetActive(true);
        }
    }

    private void calibrationController()
    {
        switch (calibrationPeroid)
        {
            case CALIBRATION:
                updateCalibrationSteps();
                break;

            case WEIGHT:
                giveWeight();
                break;

            case FINISH:
                showFinishedPanel();
                break;
        }
    }

    private void showFinishedPanel()
    {

    }

    private void giveWeight()
    {
        if (InputWeightPanel != null)
        {
            InputWeightPanel.SetActive(true);
        }
    }

    public void onWeightGiven()
    {
        InputWeightPanel.SetActive(false);
        calibrationPeroid = CALIBRATION;

        calibrationPanel.SetActive(true);
        weight = InputWeightPanel.GetComponentInChildren<Slider>().value;

    }

    private void updateCalibrationSteps()
    {
        //show the "start" button, skip the last step "walking" on 02.10.2019
        //if (calibrationStep < calibrationTotalSteps - 1)
        if (calibrationStep == 2)
        {
            // skip the step for right heel and only perform calibration on the right forefoot and left forefoot...
            calibrationStep++;
            calibrationStepLoaded = false;
            if (timeLeftTimerText != null)
            {
                timeLeftTimerText.gameObject.SetActive(false);
            }
            MainApp.MyPressuresManager.CalibrationStep = getCalibrationType(calibrationStep);
        }

        if (calibrationStep < 4)
        {
            //show the headline text
            if (calibrationPanelHeadline != null)
            {
                calibrationPanelHeadline.text = "Kalibrierung";
            }
            else
            {
                //Debug.LogError("calibrationPanelHeadline is null!");
            }

            //set the posture image according to the step
            if (postureImages == null || postureImages.Count != calibrationTotalSteps)
            {
                //Debug.LogError("wrong setting of source posture images for calibration!");
            }
            else
            {
                if (calibrationStep < calibrationTotalSteps - 1)
                {
                    postureImage.sprite = postureImages[calibrationStep];
                }
                else if (calibrationStep == calibrationTotalSteps - 1)
                {
                    walkingImage.SetActive(true);
                }
                else
                {
                    walkingImage.SetActive(false);
                    postureImage.gameObject.SetActive(false);
                    //Debug.Log("all calibration steps are finished!");
                }
            }

            //set the console texts according to the step
            if (stepConsoleTexts == null || stepConsoleTexts.Count != calibrationTotalSteps)
            {
                //Debug.LogError("wrong setting of console texts for calibration!");
            }
            else
            {
                if (consoleText != null)
                {
                    consoleText.text = stepConsoleTexts[calibrationStep];
                }
                else
                {
                    //Debug.LogError("consoleText is null!");
                }
            }

            //set the short command texts according to the step
            if (stepShortTexts == null || stepShortTexts.Count != calibrationTotalSteps)
            {
                //Debug.LogError("wrong setting of console texts for calibration!");
            }
            else
            {
                if (stepShortText != null)
                {
                    stepShortText.text = stepShortTexts[calibrationStep];
                }
                else
                {
                    //Debug.LogError("stepShortText is null!");
                }
            }

            //set the audios according to the step
            if (stepAudios == null || stepAudios.Count != calibrationTotalSteps)
            {
                //Debug.LogError("wrong setting of stepAudios for calibration!");
            }
            else
            {
                foreach (GameObject audio in stepAudios)
                {
                    if (stepAudios.IndexOf(audio) == calibrationStep)
                    {
                        audio.SetActive(true);
                    }
                    else
                    {
                        audio.SetActive(false);
                    }
                }
            }

                //first show the waiting panel
            if (!calibrationStepLoaded)
            {
                if (stepsWaitedTime == 0)
                {
                    checkmark.SetActive(false);

                    // show the step demo
                    if (calibrationStep == 0)
                    {
                        Step0Demo.SetActive(true);
                        Step1Demo.SetActive(false);
                        Step2Demo.SetActive(false);
                        Step3Demo.SetActive(false);
                        Step4Demo.SetActive(false);
                        pressureViewer = Step0Demo.GetComponentInChildren<CalibrationStep0PressureViewer>();

                        Step1Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", false);
                    } else if (calibrationStep == 1)
                    {
                        Step0Demo.SetActive(false);
                        Step1Demo.SetActive(true);
                        Step2Demo.SetActive(false);
                        Step3Demo.SetActive(false);
                        Step4Demo.SetActive(false);
                        pressureViewer = Step1Demo.GetComponentInChildren<CalibrationStep0PressureViewer>();

                        Step1Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", false);
                    }
                    else if (calibrationStep == 2)
                    {
                        Step0Demo.SetActive(false);
                        Step2Demo.SetActive(true);
                        Step1Demo.SetActive(false);
                        Step3Demo.SetActive(false);
                        Step4Demo.SetActive(false);
                        pressureViewer = Step2Demo.GetComponentInChildren<CalibrationStep0PressureViewer>();

                        Step2Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", false);
                    }
                    else if (calibrationStep == 3)
                    {
                        Step0Demo.SetActive(false);
                        Step3Demo.SetActive(true);
                        Step1Demo.SetActive(false);
                        Step2Demo.SetActive(false);
                        Step4Demo.SetActive(false);
                        pressureViewer = Step3Demo.GetComponentInChildren<CalibrationStep0PressureViewer>();

                        Step3Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", false);
                    }
                    else if (calibrationStep == 4)
                    {
                        Step0Demo.SetActive(false);
                        Step4Demo.SetActive(true);
                        Step1Demo.SetActive(false);
                        Step2Demo.SetActive(false);
                        Step3Demo.SetActive(false);
                        pressureViewer = Step4Demo.GetComponentInChildren<CalibrationStep0PressureViewer>();

                        Step4Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", false);
                    }
                    else
                    {
                        Step0Demo.SetActive(false);
                        Step1Demo.SetActive(false);
                        Step2Demo.SetActive(false);
                        Step3Demo.SetActive(false);
                        Step4Demo.SetActive(false);
                        pressureViewer = Step4Demo.GetComponentInChildren<CalibrationStep0PressureViewer>();
                    }
                }

                if (stepsWaitedTime < stepsIntervals[calibrationStep])
                {
                    //show the loading panel
                    loadingPanel.SetActive(true);
                    stepsWaitedTime += Time.deltaTime;
                    loadingTimeLeftText.text = ((int)(stepsPressureRecordingDuration[calibrationStep] - stepsWaitedTime + 1)).ToString();

                    if (stepsWaitedTime > stepsIntervals[calibrationStep] - 1)
                    {
                        if (!beepIsPlaying && calibrationStep != 8 && calibrationStep != 5 && calibrationStep != 0)
                        {
                            beepVoice.SetActive(true);
                            beepIsPlaying = true;
                        }

                        // show the step demo ignore the stop animation
                        if (calibrationStep == 1)
                        {
                            Step1Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", true);
                        }
                        else if (calibrationStep == 2)
                        {
                            Step2Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", true);
                        }
                        else if (calibrationStep == 3)
                        {
                            Step3Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", true);
                        }
                        else if (calibrationStep == 4)
                        {
                            Step4Demo.GetComponentInChildren<Animator>().SetBool("pressure_detected", true);
                        }
                    }
                }
                else
                {
                    // close the loading panel, start the calibration phase
                    loadingPanel.SetActive(false);
                    calibrationStepLoaded = true;
                    stepsWaitedTime = 0.0f;

                    onCalibrationStepStarted();

                    //disable the start button after first view
                    if (calibrationStep == 0)
                    {
                        if (startButton != null)
                        {
                            startButton.SetActive(false);
                        }
                    }
                    if (timeLeftTimerText != null)
                    {
                        timeLeftTimerText.gameObject.SetActive(true);
                    }
                    calibratedTime = 0.0f;

                    //if (calibrationStep == 1|| calibrationStep == 2 || calibrationStep == 3 || calibrationStep == 4)
                    //{
                    //    timeLeftTimerText.transform.localPosition = timerTextChangedPos1;
                    //}
                    //else
                    //{
                    //    timeLeftTimerText.transform.localPosition = timerTextStartPos;
                    //}
                }
            }
            else
            {
                if (calibratedTime < stepsPressureRecordingDuration[calibrationStep])
                {
                    calibratedTime += Time.deltaTime;

                    //if (calibrationStep != 1 && calibrationStep != 2 && calibrationStep != 3 && calibrationStep != 4)
                    //{
                        //after few seconds interval, start the real calibration
                        if (sampledTime > Const.FRAME_SAVING_INTERVAL)
                        {
                            recordPressures(calibratedTime);
                            sampledTime = 0.0f;
                        }
                        else
                        {
                            sampledTime += Time.deltaTime;
                        }
                    //}
                    //if (calibrationPanelTimer != null)
                    //{
                    //    calibrationPanelTimer.SetActive(true);
                    //}

                    if (timeLeftTimerText != null)
                    {
                        timeLeftTimerText.text = ((int)(stepsPressureRecordingDuration[calibrationStep] - calibratedTime) + 1).ToString();
                    }
                }
                else
                {
                    beepVoice.SetActive(false);
                    beepIsPlaying = false;

                    onCalibrationStepFinished();
                    calibratedTime = 0.0f;
                    // when calibration step is finished, change the related data view
                    //if (sensorDataViewer == null)
                    //{
                    //    sensorDataViewer = GameObject.Find("SensorDataView").GetComponentInChildren<SensorDataViewer>();
                    //}
                    //else
                    //{
                    //    if(calibrationStep == 1 || calibrationStep == 2 || calibrationStep == 3 || calibrationStep == 4)
                    //    {
                    //        sensorDataViewer.startSensorDataView(soleData, getCalibrationType(calibrationStep));
                    //    } else
                    //    {
                    //        sensorDataViewer.finishSensorDataView();
                    //    }
                    //}
                }
            }
        }
        else
        {
            //Debug.Log("Calibration is finished!");
            calibrationPeroid = FINISH;
            calibrationFinishedPanel.SetActive(true);

            // set default values for step 0 (balance sitting), step 2 (right heel maximal pressure), and step 4 (left heel maximal pressure)
            switch (MainApp.MyPressuresManager.CurrentPressuresInput)
            {
                case PressuresInput.IEE_INSOLE:
                    this.leftMtkMinPre = 4000.0f;
                    this.rightMtkMinPre = 4000.0f;
                    this.leftCalMinPre = 4000.0f;
                    this.rightCalMinPre = 4000.0f;
                    this.leftCalMaxPre = 3300.0f;
                    this.rightCalMaxPre = 3300.0f;
                    break;
                default:
                    this.leftMtkMinPre = 0;
                    this.rightMtkMinPre = 0;
                    this.leftCalMinPre = 0;
                    this.rightCalMinPre = 0;
                    this.leftCalMaxPre = 3;
                    this.rightCalMaxPre = 3;
                    break;
            }

            //check the calibration data, if the active pressure range is smaller than 3 N/cm2, then repeat the calibration phase
            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.CalibrationDataSet.save(Gamedatacontainer.Userdata.SavedFolder, Gamedatacontainer.Userdata.TestId, MainApp.MyPressuresManager.CurrentPressuresInput);
                if (Gamedatacontainer.Userdata.ProbandId != MainApplication.Anonym)
                {
                    limitPressureRange();
                    Gamedatacontainer.CalibrationDataSet.saveCalibrationDataToXml(Gamedatacontainer.Userdata.ProbandId, weight, Gamedatacontainer.firstInsoleName, Gamedatacontainer.secondInsoleName, Gamedatacontainer.firstInsoleMac, Gamedatacontainer.secondInsoleMac, leftMtkMinPre, leftCalMinPre, rightMtkMinPre, rightCalMinPre, leftMtkMaxPre, leftCalMaxPre, rightMtkMaxPre, rightCalMaxPre);
                }
                calibrationDataSaved = true;

                if (ThresholdViewer == null)
                {
                    ThresholdViewer = GameObject.FindObjectOfType<CalibrationThresholdViewer>();
                }

                if (ThresholdViewer != null)
                {
                    ThresholdViewer.ShowThreshold(Gamedatacontainer.CalibrationDataSet, MainApp.MyPressuresManager.CurrentPressuresInput);
                }
            }
        }

        //start the first step
        //show 3 seconds waiting time

        //start to record data then, 5 s duration

        //change to next step...
    }


    /// <summary>
    /// reduce the max pre threshold if it is over the max range
    /// </summary>
    private void limitPressureRange()
    {
        

        if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE){
            if (this.leftMtkMaxPre < IeeSoleConsts.DEFAULT_PRE_MAX)
            {
                this.leftMtkMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            }
            if (this.leftCalMaxPre < IeeSoleConsts.DEFAULT_PRE_MAX)
            {
                this.leftCalMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            }
            if (this.rightMtkMaxPre < IeeSoleConsts.DEFAULT_PRE_MAX)
            {
                this.rightMtkMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            }
            if (this.rightCalMaxPre < IeeSoleConsts.DEFAULT_PRE_MAX)
            {
                this.rightCalMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            }
        }
        else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            // for Thorsis insole if the measuring range is over 5 N/cm2, decrease the max perssure
            if (Mathf.Abs(this.leftMtkMaxPre - this.leftMtkMinPre) > maxRange)
            {
                this.leftMtkMaxPre = this.leftMtkMinPre + maxRange;
            }

            if (Mathf.Abs(this.rightMtkMaxPre - this.rightMtkMinPre) > maxRange)
            {
                this.rightMtkMaxPre = this.rightMtkMinPre + maxRange;
            }

            if (Mathf.Abs(this.leftCalMaxPre - this.leftCalMinPre) > maxRange)
            {
                this.leftCalMaxPre = this.leftCalMinPre + maxRange;
            }

            if (Mathf.Abs(this.rightCalMaxPre - this.rightCalMinPre) > maxRange)
            {
                this.rightCalMaxPre = this.rightCalMinPre + maxRange;
            }
        }
        else
        {
            // for Thorsis insole if the measuring range is over 5 N/cm2, decrease the max perssure
            if (Mathf.Abs(this.leftMtkMaxPre - this.leftMtkMinPre) > maxRange)
            {              
                this.leftMtkMaxPre = this.leftMtkMinPre + maxRange;
            }

            if (Mathf.Abs(this.rightMtkMaxPre - this.rightMtkMinPre) > maxRange)
            {
                this.rightMtkMaxPre = this.rightMtkMinPre + maxRange;
            }

            if (Mathf.Abs(this.leftCalMaxPre - this.leftCalMinPre) > maxRange)
            {
                this.leftCalMaxPre = this.leftCalMinPre + maxRange;
            }

            if (Mathf.Abs(this.rightCalMaxPre - this.rightCalMinPre) > maxRange)
            {
                this.rightCalMaxPre = this.rightCalMinPre + maxRange;
            }
        }
    }

    /// <summary>
    /// a method that will be called once when a calibration step is started
    /// </summary>
    private void onCalibrationStepStarted()
    {
        stepCalibrationIeeSoleData.Clear();
        stepCalibrationThorsisSoleData.Clear();
        stepCalibrationThorsisSole2Data.Clear();
        rightMtkPres.Clear();
        rightCalPres.Clear();
        leftMtkPres.Clear();
        leftCalPres.Clear();
    }   

    public Boolean TestFlag = false;

    public void onCalibrationStepFinished()
    {
        //First check the effectiveness of the calibration step
        if (TestFlag && isCalibrationOk())
        {
            // save frame data
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                Gamedatacontainer.CalibrationDataSet.AddStepDataToFinalCalibrationArray(getCalibrationType(calibrationStep), stepCalibrationIeeSoleData);
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                Gamedatacontainer.CalibrationDataSet.AddStepDataToFinalCalibrationArray(getCalibrationType(calibrationStep), stepCalibrationThorsisSole2Data);
            }
            else
            {
                Gamedatacontainer.CalibrationDataSet.AddStepDataToFinalCalibrationArray(getCalibrationType(calibrationStep), stepCalibrationThorsisSoleData);
            }

            //continue to next step
            calibrationStep++;
            calibrationStepLoaded = false;
            if (timeLeftTimerText != null)
            {
                timeLeftTimerText.gameObject.SetActive(false);
            }
            MainApp.MyPressuresManager.CalibrationStep = getCalibrationType(calibrationStep);
        }
        else
        {
            //show the info panel that this step has to be repeat...
            showRepeatInfo(calibrationStep);

            stepCalibrationIeeSoleData.Clear();
            stepCalibrationThorsisSoleData.Clear();
            rightMtkPres.Clear();
            rightCalPres.Clear();
            leftMtkPres.Clear();
            leftCalPres.Clear();
            //Gamedatacontainer.CalibrationDataSet.clearCalibrationStepData(getCalibrationType(calibrationStep));
        }
      
    }

    private CalibrationType getCalibrationType(int step)
    {
        switch (step)
        {
            case 0:
                return CalibrationType.BALANCE_SITTING;
            case 1:
                return CalibrationType.RIGHT_FOREFOOT;
            case 2:
                return CalibrationType.RIGHT_HEEL;
            case 3:
                return CalibrationType.LEFT_FOREFOOT;
            case 4:
                return CalibrationType.LEFT_HEEL;
            case 5:
                return CalibrationType.BALANCE_STANDING;
            case 6:
                return CalibrationType.RIGHT_FOOT_STANDING;
            case 7:
                return CalibrationType.LEFT_FOOT_STANDING;
            case 8:
                return CalibrationType.WALKING;
            default:
                return CalibrationType.BALANCE_SITTING;
        }
    }

}

// data management functions
public partial class CalibrationController : MainapplicationElement
{
    ///// <summary>
    ///// get pressures during calibration steps ...
    ///// </summary>
    //public void readPressures()
    //{
    //    if (Application.platform == RuntimePlatform.Android)
    //    {

    //        Debug.Log(this.gameObject.name + " get sole data from PressuresManager ...");

    //    }
    //    else if (Application.platform == RuntimePlatform.WindowsEditor)
    //    {
    //        soleData = simulateSoleData(getCalibrationType(calibrationStep));
    //        Debug.Log(this.gameObject.name + "  simulate the sole data ...");
    //    }
    //}

    /// <summary>
    /// record the input pressure values during sitting and standing calibration
    /// </summary>
    /// <param name="timeFrame"></param>
    private void recordPressures(float timeFrame)
    {
        if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            stepCalibrationIeeSoleData.Add(new CalibrationFrameData2(
                timeFrame,
                Gamedatacontainer.Userdata,
                getCalibrationType(calibrationStep),
                weight,
                MainApp.MyPressuresManager.AbsoluteLeftMtkPre,
                MainApp.MyPressuresManager.AbsoluteLeftCalPre,
                MainApp.MyPressuresManager.AbsoluteRightMtkPre,
                MainApp.MyPressuresManager.AbsoluteRightCalPre,
                MainApp.MyPressuresManager.leftIeeSoleData,
                MainApp.MyPressuresManager.rightIeeSoleData));
        } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            stepCalibrationThorsisSole2Data.Add(new CalibrationFrameData3(timeFrame, Gamedatacontainer.Userdata, getCalibrationType(calibrationStep), weight,
                MainApp.MyPressuresManager.AbsoluteLeftMtkPre,
                MainApp.MyPressuresManager.AbsoluteLeftCalPre,
                MainApp.MyPressuresManager.AbsoluteRightMtkPre,
                MainApp.MyPressuresManager.AbsoluteRightCalPre,
                MainApp.MyPressuresManager.InsoleDataV2));
        }
        else
        {
            stepCalibrationThorsisSoleData.Add(new CalibrationFrameData1(timeFrame, Gamedatacontainer.Userdata, getCalibrationType(calibrationStep), weight,
                MainApp.MyPressuresManager.AbsoluteLeftMtkPre,
                MainApp.MyPressuresManager.AbsoluteLeftCalPre,
                MainApp.MyPressuresManager.AbsoluteRightMtkPre,
                MainApp.MyPressuresManager.AbsoluteRightCalPre, 
                MainApp.MyPressuresManager.InsoleDataV1));
        }
    }

    /// <summary>
    /// calculate the average pressure of the first step: balance sitting
    /// and save as thresholds in leftMtkZeroPre, leftCalZeroPre ...
    /// </summary>
    private void calculateZeroPressures()
    {


        if (leftMtkPres != null && leftMtkPres.Count > 0)
        {
            float sum = 0.0f;
            foreach(float pre in leftMtkPres)
            {
                sum += pre;
            }
            leftMtkMinPre = sum / leftMtkPres.Count;
        }

        if (leftCalPres != null && leftCalPres.Count > 0)
        {
            float sum = 0.0f;
            foreach (float pre in leftCalPres)
            {
                sum += pre;
            }
            leftCalMinPre = sum / leftCalPres.Count;
        }


        if (rightMtkPres != null && rightMtkPres.Count > 0)
        {
            float sum = 0.0f;
            foreach (float pre in rightMtkPres)
            {
                sum += pre;
            }
            rightMtkMinPre = sum / rightMtkPres.Count;
        }

        if (rightCalPres != null && rightCalPres.Count > 0)
        {
            float sum = 0.0f;
            foreach (float pre in rightCalPres)
            {
                sum += pre;
            }
            rightCalMinPre = sum / rightCalPres.Count;
        }
    }
}

// UI view presenting functions
public partial class CalibrationController : MainapplicationElement
{
    private void initUI()
    {
        SittingCalibration.SetActive(true);
        StandingCalibration.SetActive(false);
        SittingCalibrationTimer.SetActive(false);
        StandingCalibrationTimer.SetActive(false);
        StartSittingCalibrationBtn.gameObject.SetActive(true);
        StartStandingCalibrationBtn.gameObject.SetActive(true);

        isRecording = false;
    }

    //private void showCalibrationResult()
    //{
    //    string resultSitText = "";
    //    if (sittingAverageData != null && sittingAverageData.GetlSensorDataList.Count == 18)
    //    {
    //        resultSitText += "Sit Pressure";
    //        resultSitText += "Right-MTK1: " + sittingAverageData.GetRightMtk1Pres() + "\r\n";
    //        resultSitText += "Right-MTK2: " + sittingAverageData.GetRightMtk2Pres() + "\r\n";
    //        resultSitText += "Right-MTK3: " + sittingAverageData.GetRightMtk3Pres() + "\r\n";
    //        resultSitText += "Right-MTK4: " + sittingAverageData.GetRightMtk4Pres() + "\r\n";
    //        resultSitText += "Right-MTK5: " + sittingAverageData.GetRightMtk5Pres() + "\r\n";
    //        resultSitText += "Right-C1: " + sittingAverageData.GetRightC1Pres() + "\r\n";
    //        resultSitText += "Right-C2: " + sittingAverageData.GetRightC2Pres() + "\r\n";
    //        resultSitText += "Right-C3: " + sittingAverageData.GetRightC3Pres() + "\r\n";
    //        resultSitText += "Right-C4: " + sittingAverageData.GetRightC4Pres() + "\r\n";
    //        resultSitText += "Left-MTK1: " + sittingAverageData.GetLeftMtk1Pres() + "\r\n";
    //        resultSitText += "Left-MTK2: " + sittingAverageData.GetLeftMtk2Pres() + "\r\n";
    //        resultSitText += "Left-MTK3: " + sittingAverageData.GetLeftMtk3Pres() + "\r\n";
    //        resultSitText += "Left-MTK4: " + sittingAverageData.GetLeftMtk4Pres() + "\r\n";
    //        resultSitText += "Left-MTK5: " + sittingAverageData.GetLeftMtk5Pres() + "\r\n";
    //        resultSitText += "Left-C1: " + sittingAverageData.GetLeftC1Pres() + "\r\n";
    //        resultSitText += "Left-C2: " + sittingAverageData.GetLeftC2Pres() + "\r\n";
    //        resultSitText += "Left-C3: " + sittingAverageData.GetLeftC3Pres() + "\r\n";
    //        resultSitText += "Left-C4: " + sittingAverageData.GetLeftC4Pres() + "\r\n";
    //        resultSitText += " " + "\r\n";
    //        resultSitText += "Right-MTK: " + sittingAverageData.GetRightFrontAverageValue + "\r\n";
    //        resultSitText += "Right-C: " + sittingAverageData.GetRightBackAverageValue + "\r\n";
    //        resultSitText += "Left-MTK: " + sittingAverageData.GetLeftFrontAverageValue + "\r\n";
    //        resultSitText += "Left-C: " + sittingAverageData.GetLeftBackAverageValue + "\r\n";
    //        resultSitText += " " + "\r\n";

    //        if (sitCalibrationResultText != null)
    //        {
    //            sitCalibrationResultText.text = resultSitText;
    //        }
    //    }

    //    string resultStandText = "";
    //    if (standingAverageData != null && standingAverageData.GetlSensorDataList.Count == 18)
    //    {
    //        resultStandText += "Standing Pressure";
    //        resultStandText += "Right-MTK1: " + standingAverageData.GetRightMtk1Pres() + "\r\n";
    //        resultStandText += "Right-MTK2: " + standingAverageData.GetRightMtk2Pres() + "\r\n";
    //        resultStandText += "Right-MTK3: " + standingAverageData.GetRightMtk3Pres() + "\r\n";
    //        resultStandText += "Right-MTK4: " + standingAverageData.GetRightMtk4Pres() + "\r\n";
    //        resultStandText += "Right-MTK5: " + standingAverageData.GetRightMtk5Pres() + "\r\n";
    //        resultStandText += "Right-C1: " + standingAverageData.GetRightC1Pres() + "\r\n";
    //        resultStandText += "Right-C2: " + standingAverageData.GetRightC2Pres() + "\r\n";
    //        resultStandText += "Right-C3: " + standingAverageData.GetRightC3Pres() + "\r\n";
    //        resultStandText += "Right-C4: " + standingAverageData.GetRightC4Pres() + "\r\n";
    //        resultStandText += "Left-MTK1: " + standingAverageData.GetLeftMtk1Pres() + "\r\n";
    //        resultStandText += "Left-MTK2: " + standingAverageData.GetLeftMtk2Pres() + "\r\n";
    //        resultStandText += "Left-MTK3: " + standingAverageData.GetLeftMtk3Pres() + "\r\n";
    //        resultStandText += "Left-MTK4: " + standingAverageData.GetLeftMtk4Pres() + "\r\n";
    //        resultStandText += "Left-MTK5: " + standingAverageData.GetLeftMtk5Pres() + "\r\n";
    //        resultStandText += "Left-C1: " + standingAverageData.GetLeftC1Pres() + "\r\n";
    //        resultStandText += "Left-C2: " + standingAverageData.GetLeftC2Pres() + "\r\n";
    //        resultStandText += "Left-C3: " + standingAverageData.GetLeftC3Pres() + "\r\n";
    //        resultStandText += "Left-C4: " + standingAverageData.GetLeftC4Pres() + "\r\n";
    //        resultStandText += " " + "\r\n";
    //        resultStandText += "Right-MTK: " + standingAverageData.GetRightFrontAverageValue + "\r\n";
    //        resultStandText += "Right-C: " + standingAverageData.GetRightBackAverageValue + "\r\n";
    //        resultStandText += "Left-MTK: " + standingAverageData.GetLeftFrontAverageValue + "\r\n";
    //        resultStandText += "Left-C: " + standingAverageData.GetLeftBackAverageValue + "\r\n";
    //        resultSitText += " " + "\r\n";

    //        if (standCalibrationResultText != null)
    //        {
    //            standCalibrationResultText.text = resultStandText;
    //        }
    //    }
    //}

    public void showCalibrationResultBtn()
    {
        SittingCalibration.SetActive(false);
        StandingCalibration.SetActive(false);
        InputWeightPanel.SetActive(false);
        //showCalibrationResult();
    }

    private void startInputingWeight()
    {
        if (InputWeightPanel != null)
        {
            InputWeightPanel.SetActive(true);
        }
    }

    //private void displayPressureFlagpole(int step, Sole.SoleData soleData)
    //{
    //    float pressure = 0.0f;
    //    switch (step)
    //    {
    //        case 0:
    //            pressure = (soleData.GetLeftFrontAverageValue + soleData.GetLeftBackAverageValue + soleData.GetRightFrontAverageValue + soleData.GetRightBackAverageValue) / 4.0f;
    //            break;
    //        case 1:
    //            pressure = soleData.GetRightFrontAverageValue;
    //            break;
    //        case 2:
    //            pressure = soleData.GetRightBackAverageValue;
    //            break;
    //        case 3:
    //            pressure = soleData.GetLeftFrontAverageValue;
    //            break;
    //        case 4:
    //            pressure = soleData.GetLeftBackAverageValue;
    //            break;
    //        case 5:
    //            pressure = (soleData.GetLeftFrontAverageValue + soleData.GetLeftBackAverageValue + soleData.GetRightFrontAverageValue + soleData.GetRightBackAverageValue) / 4.0f;
    //            break;
    //        case 6:
    //            pressure = (soleData.GetRightFrontAverageValue + soleData.GetRightBackAverageValue) / 2.0f;
    //            break;
    //        case 7:
    //            pressure = (soleData.GetLeftFrontAverageValue + soleData.GetLeftBackAverageValue) / 2.0f;
    //            break;
    //        default: break;
    //    }

    //    Vector3 vec3 = pressureFlag.gameObject.transform.localPosition;
    //    vec3.y = -285.0f + 285.0f * 2 * pressure / MAX_PRESSURE_CALIBRATION;
    //    pressureFlag.gameObject.transform.localPosition = vec3;

    //}
}

/// <summary>
/// validate the calibration
/// </summary>
public partial class CalibrationController : MainapplicationElement
{
    private List<float> rightMtkPres = new List<float>();
    private List<float> rightCalPres = new List<float>();
    private List<float> leftMtkPres = new List<float>();
    private List<float> leftCalPres = new List<float>();

    private float rightMtkMinPre = 0.0f;
    private float rightCalMinPre = 0.0f;
    private float leftMtkMinPre = 0.0f;
    private float leftCalMinPre = 0.0f;

    private float rightMtkMaxPre = 0.0f;
    private float rightCalMaxPre = 0.0f;
    private float leftMtkMaxPre = 0.0f;
    private float leftCalMaxPre = 0.0f;

    private bool isCalibrationOk()
    {
        switch (getCalibrationType(calibrationStep))
        {
            case CalibrationType.BALANCE_SITTING:
                // When first step is finished, calculate the average pressure during balanced sitting
                calculateZeroPressures();
                return isBalanceSittingPressuresOk(leftMtkMinPre, rightMtkMinPre, leftCalMinPre, rightCalMinPre);

            case CalibrationType.RIGHT_FOREFOOT:
                rightMtkMaxPre = getMaxPre(rightMtkPres);
                return Mathf.Abs( rightMtkMaxPre - rightMtkMinPre ) > minRangeForefoot;
            case CalibrationType.RIGHT_HEEL:
                rightCalMaxPre = getMaxPre(rightCalPres);
                return Mathf.Abs( rightCalMaxPre - rightCalMinPre ) > minRangeHeel;
            case CalibrationType.LEFT_FOREFOOT:
                leftMtkMaxPre = getMaxPre(leftMtkPres);
                return Mathf.Abs( leftMtkMaxPre - leftMtkMinPre ) > minRangeForefoot;
            case CalibrationType.LEFT_HEEL:
                leftCalMaxPre = getMaxPre(leftCalPres);
                return Mathf.Abs( leftCalMaxPre - leftCalMinPre ) > minRangeHeel;
            default:
                return true;
        }
    }

    private bool isBalanceSittingPressuresOk(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            return leftMtkPre > CalibrationDataSet.IEE_INSOLE_FOREFOOT_NULL_PRESSURE_LIMIT &&
                rightMtkPre > CalibrationDataSet.IEE_INSOLE_FOREFOOT_NULL_PRESSURE_LIMIT &&
                leftCalPre > CalibrationDataSet.IEE_INSOLE_HEEL_NULL_PRESSURE_LIMIT &&
                rightCalPre > CalibrationDataSet.IEE_INSOLE_HEEL_NULL_PRESSURE_LIMIT;

        } else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1)
        {
            return leftMtkPre < CalibrationDataSet.THORSIS_INSOLE_FOREFOOT_NULL_PRESSURE_LIMIT &&
                rightMtkPre < CalibrationDataSet.THORSIS_INSOLE_FOREFOOT_NULL_PRESSURE_LIMIT &&
                leftCalPre < CalibrationDataSet.THORSIS_INSOLE_HEEL_NULL_PRESSURE_LIMIT &&
                rightCalPre < CalibrationDataSet.THORSIS_INSOLE_HEEL_NULL_PRESSURE_LIMIT;
        }
          else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            return leftMtkPre < CalibrationDataSet.THORSIS_INSOLE_V2_FOREFOOT_NULL_PRESSURE_LIMIT &&
                rightMtkPre < CalibrationDataSet.THORSIS_INSOLE_V2_FOREFOOT_NULL_PRESSURE_LIMIT &&
                leftCalPre < CalibrationDataSet.THORSIS_INSOLE_V2_HEEL_NULL_PRESSURE_LIMIT &&
                rightCalPre < CalibrationDataSet.THORSIS_INSOLE_V2_HEEL_NULL_PRESSURE_LIMIT;
        }
        return true;
    }

    private float getMaxPre(List<float> recoredPres)
    {
        float preMax = 0.0f;
        if (recoredPres == null)
        {
            //Debug.LogError("array is null in GetMedian() of ArrayCalculator");
        }
        else if (recoredPres.Count == 0)
        {
            //Debug.Log("array is empty in GetMedian() of ArrayCalculator");
        }
        else
        {
            int startIndex = (int)(recoredPres.Count / 2.0f);
            int count = recoredPres.Count;
            float sum = 0.0f;
            int frame = 0;

            for (int i = startIndex; i < count; i++)
            {
                sum += recoredPres[i];
                frame++;
            }
            preMax = (float)(sum / frame);
        }
        return preMax;
    }

    /// <summary>
    /// check whether the measured pressures reaches the minimal range of the foot area
    /// </summary>
    /// <param name="calibrationType">the foot area</param>
    /// <returns>true: the pressure is over the range; false: the pressure is below the range </returns>
    private bool isPressureReached(CalibrationType calibrationType, float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {

        switch (calibrationType)
        {
            case CalibrationType.RIGHT_FOREFOOT:
                return Mathf.Abs(rightMtkPre - rightMtkMinPre ) > minRangeForefoot;

            case CalibrationType.RIGHT_HEEL:
                return Mathf.Abs(rightCalPre - rightCalMinPre) > minRangeHeel;

            case CalibrationType.LEFT_FOREFOOT:
                return Mathf.Abs(leftMtkPre - leftMtkMinPre) > minRangeForefoot;

            case CalibrationType.LEFT_HEEL:
                return Mathf.Abs(leftCalPre - leftCalMinPre) > minRangeHeel;

            default:
                return true;
        }
    }
}



// UI events handler
public partial class CalibrationController : MainapplicationElement
{
    //Button Event
    public void startSittingCalibrationBtnEvent()
    {
        SittingCalibrationTimer.SetActive(true);
        StartSittingCalibrationBtn.gameObject.SetActive(false);

        //stepSoleData.Clear();

        isRecording = true;
    }

    //Button Event
    public void startStandingCalibrationBtnEvent()
    {
        StandingCalibrationTimer.SetActive(true);
        StartStandingCalibrationBtn.gameObject.SetActive(false);

        //stepSoleData.Clear();

        isRecording = true;
    }

    //Animation Event
    public void sittingCalibrationFinished()
    {
        SittingCalibration.SetActive(false);
        StandingCalibration.SetActive(true);
        InputWeightPanel.SetActive(false);

        isRecording = false;

        calculateZeroPressures();
    }

    //Animation Event
    public void standingCalibrationFinished()
    {
        SittingCalibration.SetActive(false);
        StandingCalibration.SetActive(false);
        InputWeightPanel.SetActive(true);

        isRecording = false;

        //standingAverageData = calculateZeroPressures();

        //saveCalibrationData();
    }

    public void weightInputEventer()
    {
        if (weightInputSlider != null)
        {
            inputedWeight = (int)(weightInputSlider.value);
            if (weightDisplayText != null)
            {
                weightDisplayText.text = inputedWeight.ToString();
            }

        }

    }

    //Button Event
    public void startTestBtnEvent()
    {
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();

        //MyGUI.instance.loadTest(MyGUI.GAIT_ANALYSIS_SCENE);

        //if (Gamedatacontainer != null)
        //{
        //    Gamedatacontainer.loadNextTest();
        //}
    }

    //Button Event
    public void skipCalibrationBtnEvent()
    {

        if (Gamedatacontainer != null)
        {
            if (!calibrationDataSaved)
            {
                Gamedatacontainer.CalibrationDataSet.save(Gamedatacontainer.Userdata.SavedFolder, Gamedatacontainer.Userdata.TestId, MainApp.MyPressuresManager.CurrentPressuresInput);
                if (Gamedatacontainer.Userdata.ProbandId != MainApplication.Anonym)
                {
                    Gamedatacontainer.CalibrationDataSet.saveCalibrationDataToXml(Gamedatacontainer.Userdata.ProbandId, weight, Gamedatacontainer.firstInsoleName, Gamedatacontainer.secondInsoleName, Gamedatacontainer.firstInsoleMac, Gamedatacontainer.secondInsoleMac, leftMtkMinPre, leftCalMinPre, rightMtkMinPre, rightCalMinPre, leftMtkMaxPre, leftCalMaxPre, rightMtkMaxPre, rightCalMaxPre);
                }
                calibrationDataSaved = true;
            }
            //MyGUI.instance.loadTest(MyGUI.GAIT_ANALYSIS_SCENE);
            MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();

            //Gamedatacontainer.loadNextTest();
        }
    }

    //Repeat Calibration Button Event
    public void repeatCalibrationBtnEvent()
    {
        restartCalibration();
    }

    public void onCalibrationStartButtonClicked()
    {
        calibrationStarted = true;
        startButton.SetActive(false);
    }
}
