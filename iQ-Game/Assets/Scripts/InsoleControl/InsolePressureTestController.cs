using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class InsolePressureTestController : Insole_Control_Element
{
    private const int PRE_TEST_IDLE = -1;
    private const int PRE_TEST_START = 0;
    private const int PRE_TEST_LEFT_FOREFOOT = 1;
    private const int PRE_TEST_RIGHT_FOREFOOT = 2;
    private const int PRE_TEST_SAVING = 3;
    private const int PRE_TEST_FINISH = 4;

    private const int PRE_TEST_START_DURATION = 8;
    private const int PRE_TEST_LEFT_FOREFOOT_DURATION = 12;
    private const int PRE_TEST_RIGHT_FOREFOOT_DURATION = 12;

    private const int MTK_PRE_MAX_THRESHOLD = 3700;
    private const int MTK_PRE_MIN_THRESHOLD = 4000;
    private const int CAL_PRE_MAX_THRESHOLD = 3500;
    private const int CAL_PRE_MIN_THRESHOLD = 4000;
    private const float MTK_PRE_OVER_THRESHOLD_MIN_FRAMES = 0.3f; //at least 30% of frames have to reach the maximum pressure threshold

    public int Pre_Test_Step = -1;

    public GameObject PreTestStartAudio;
    public GameObject LeftForefootAudio;
    public GameObject RightForefootAudio;
    public GameObject FinishAudio;

    public GameObject PrePointLeftFoot;
    public GameObject PrePointRightFoot;
    public TMP_Text textContentLeft;
    public TMP_Text textContentRight;
    public GameObject Step1Text;
    public GameObject Step2LeftForefootText;
    public GameObject Step2LeftForefootAgainText;
    public GameObject Step3RightForefootText;
    public GameObject Step3RightForefootAgainText;
    public GameObject Step4FinishText;

    private List<CalibrationFrameData1> leftFootThorsisSoleData;
    private List<CalibrationFrameData3> leftFootThorsisSoleDataV2;
    private List<CalibrationFrameData2> leftFootIeeSoleData;
    private List<CalibrationFrameData1> rightFootThorsisSoleData;
    private List<CalibrationFrameData3> rightFootThorsisSoleDataV2;
    private List<CalibrationFrameData2> rightFootIeeSoleData;

    private Sole.IeeSoleData IeeSoleDataLeft;
    private Sole.IeeSoleData IeeSoleDataRight;
    private float stepTakedTime = 0;
    private float leftMtkPreMaxFinalThres = 0;
    private float rightMtkPreMaxFinalThres = 0;

    // Start is called before the first frame update
    void Start()
    {
        leftFootIeeSoleData = new List<CalibrationFrameData2>();
        leftFootThorsisSoleData = new List<CalibrationFrameData1>();
        leftFootThorsisSoleDataV2 = new List<CalibrationFrameData3>(); 
        rightFootIeeSoleData = new List<CalibrationFrameData2>();
        rightFootThorsisSoleData = new List<CalibrationFrameData1>();
        rightFootThorsisSoleDataV2 = new List<CalibrationFrameData3>();
        Pre_Test_Step = PRE_TEST_IDLE;
        stepTakedTime = 0;
        PreTestStartAudio.gameObject.SetActive(false);
        LeftForefootAudio.gameObject.SetActive(false);
        RightForefootAudio.gameObject.SetActive(false);
        FinishAudio.gameObject.SetActive(false);

        SetupPressureTestStep();

        if (textContentLeft != null)
        {
            textContentLeft.text = "Test test";
        }

        if (textContentRight != null)
        {
            textContentRight.text = "Test R";
        }
    }

    // Update is called once per frame
    void Update()
    {
        SetupPressureTestStep();
        
    }

    // change the step according to status
    public void SetupPressureTestStep()
    {
        switch (Pre_Test_Step)
        {
            case PRE_TEST_IDLE:
                Pre_Test_Step = PRE_TEST_START;
                PreTestStartAudio.gameObject.SetActive(true);
                LeftForefootAudio.gameObject.SetActive(false);
                RightForefootAudio.gameObject.SetActive(false);
                FinishAudio.gameObject.SetActive(false);
                Step1Text.SetActive(true);
                Step2LeftForefootText.SetActive(false);
                Step2LeftForefootAgainText.SetActive(false);
                Step3RightForefootText.SetActive(false);
                Step3RightForefootAgainText.SetActive(false);
                Step4FinishText.SetActive(false);
                break;
            case PRE_TEST_START:
                if (stepTakedTime< PRE_TEST_START_DURATION)
                {
                    stepTakedTime += Time.deltaTime;
                } else
                {
                    Pre_Test_Step = PRE_TEST_LEFT_FOREFOOT;
                    PreTestStartAudio.gameObject.SetActive(false);
                    LeftForefootAudio.gameObject.SetActive(true);
                    RightForefootAudio.gameObject.SetActive(false);
                    FinishAudio.gameObject.SetActive(false);
                    Step1Text.SetActive(false);
                    Step2LeftForefootText.SetActive(true);
                    Step2LeftForefootAgainText.SetActive(false);
                    Step3RightForefootText.SetActive(false);
                    Step3RightForefootAgainText.SetActive(false);
                    Step4FinishText.SetActive(false);
                    stepTakedTime = 0;
                }
                break;
            case PRE_TEST_LEFT_FOREFOOT:
                if (stepTakedTime < PRE_TEST_LEFT_FOREFOOT_DURATION)
                {
                    stepTakedTime += Time.deltaTime;
                }
                else
                {
                    if (isLeftFootPreThresOk())
                    {
                        // pressure threshold is ok, then go to next step...
                        Pre_Test_Step = PRE_TEST_RIGHT_FOREFOOT;
                        PreTestStartAudio.gameObject.SetActive(false);
                        LeftForefootAudio.gameObject.SetActive(false);
                        RightForefootAudio.gameObject.SetActive(true);
                        FinishAudio.gameObject.SetActive(false);
                        Step1Text.SetActive(false);
                        Step2LeftForefootText.SetActive(false);
                        Step2LeftForefootAgainText.SetActive(false);
                        Step3RightForefootText.SetActive(true);
                        Step3RightForefootAgainText.SetActive(false);
                        Step4FinishText.SetActive(false);
                        stepTakedTime = 0;
                    } else
                    {
                        // pressure threshold of the left forefoot is not ok, inform the user to repeat thís step ...
                        PreTestStartAudio.gameObject.SetActive(false);
                        LeftForefootAudio.gameObject.SetActive(false);
                        RightForefootAudio.gameObject.SetActive(false);
                        FinishAudio.gameObject.SetActive(false);
                        Step1Text.SetActive(false);
                        Step2LeftForefootText.SetActive(false);
                        Step2LeftForefootAgainText.SetActive(true);
                        Step3RightForefootText.SetActive(false);
                        Step3RightForefootAgainText.SetActive(false);
                        Step4FinishText.SetActive(false);
                        stepTakedTime = 0;
                        LeftForefootAudio.gameObject.SetActive(true);
                        LeftForefootAudio.GetComponent<AudioSource>().Play();
                        //clear saved sole data and record again
                        leftFootIeeSoleData = new List<CalibrationFrameData2>();
                        leftFootThorsisSoleData = new List<CalibrationFrameData1>();
                        leftFootThorsisSoleDataV2 = new List<CalibrationFrameData3>();
                    }
                }
                RecordPressure();
                visualizePre();
                break;
            case PRE_TEST_RIGHT_FOREFOOT:
                if (stepTakedTime < PRE_TEST_RIGHT_FOREFOOT_DURATION)
                {
                    stepTakedTime += Time.deltaTime;
                }
                else
                {
                    if (isRightFootPreThresOk())
                    {
                        // pressure threshold is ok, then go to next step...
                        Pre_Test_Step = PRE_TEST_SAVING;
                        PreTestStartAudio.gameObject.SetActive(false);
                        LeftForefootAudio.gameObject.SetActive(false);
                        RightForefootAudio.gameObject.SetActive(false);
                        FinishAudio.gameObject.SetActive(true);
                        Step1Text.SetActive(false);
                        Step2LeftForefootText.SetActive(false);
                        Step2LeftForefootAgainText.SetActive(false);
                        Step3RightForefootText.SetActive(false);
                        Step3RightForefootAgainText.SetActive(false);
                        Step4FinishText.SetActive(true);
                        stepTakedTime = 0;
                    }
                    else 
                    {
                        // pressure threshold of the right forefoot is not ok, inform the user to repeat thís step ...
                        PreTestStartAudio.gameObject.SetActive(false);
                        LeftForefootAudio.gameObject.SetActive(false);
                        RightForefootAudio.gameObject.SetActive(false);
                        FinishAudio.gameObject.SetActive(false);
                        Step1Text.SetActive(false);
                        Step2LeftForefootText.SetActive(false);
                        Step2LeftForefootAgainText.SetActive(false);
                        Step3RightForefootText.SetActive(false);
                        Step3RightForefootAgainText.SetActive(true);
                        Step4FinishText.SetActive(false);
                        stepTakedTime = 0;
                        RightForefootAudio.gameObject.SetActive(true);
                        RightForefootAudio.GetComponent<AudioSource>().Play();
                        //clear saved sole data and record again
                        rightFootIeeSoleData = new List<CalibrationFrameData2>();
                        rightFootThorsisSoleData = new List<CalibrationFrameData1>();
                        rightFootThorsisSoleDataV2 = new List<CalibrationFrameData3>();
                    }
                }
                RecordPressure();
                visualizePre();
                break;
            case PRE_TEST_SAVING:
                savePreThresholdsToGameContainer();
                Pre_Test_Step = PRE_TEST_FINISH;
                break;
            case PRE_TEST_FINISH:
                break;
            default:
                PreTestStartAudio.gameObject.SetActive(false);
                LeftForefootAudio.gameObject.SetActive(false);
                RightForefootAudio.gameObject.SetActive(false);
                FinishAudio.gameObject.SetActive(false);
                break;
        }
    }

    // updated the pressure measured by the insole
    public void UpdatePressure(Sole.IeeSoleData ieeSoleData)
    {
        if (ieeSoleData.side == (int)FootSide.LEFT)
        {
            IeeSoleDataLeft = ieeSoleData;
        }
        else if (ieeSoleData.side == (int)FootSide.RIGHT)
        {
            IeeSoleDataRight = ieeSoleData;
        }
    }

    /// <summary>
    /// save the insole data during every frame
    /// </summary>
    public void RecordPressure()
    {
        if (Pre_Test_Step == PRE_TEST_START)
        {

        } else if (Pre_Test_Step == PRE_TEST_LEFT_FOREFOOT)
        {
            float mtkLeftMax = getMtkMaxPre(IeeSoleDataLeft);
            leftFootIeeSoleData.Add(new CalibrationFrameData2(
                stepTakedTime,
                new Game.PlayerData(),
                CalibrationType.LEFT_FOREFOOT,
                0,
                getMtkMaxPre(IeeSoleDataLeft),
                getCalMaxPre(IeeSoleDataLeft),
                getMtkMaxPre(IeeSoleDataRight),
                getCalMaxPre(IeeSoleDataRight),
                IeeSoleDataLeft,
                IeeSoleDataRight));

            if (textContentLeft != null)
            {
                //textContentLeft.text = "t:" + stepTakedTime + " p:" + mtkLeftMax.ToString();
                textContentLeft.text = mtkLeftMax.ToString();
            }
            else
            {
                Debug.LogError("Error: textContentLeft is null!!!");
            }
        }
        else if (Pre_Test_Step == PRE_TEST_RIGHT_FOREFOOT)
        {
            float mtkRightMax = getMtkMaxPre(IeeSoleDataRight);
            rightFootIeeSoleData.Add(new CalibrationFrameData2(
                stepTakedTime,
                new Game.PlayerData(),
                CalibrationType.RIGHT_FOREFOOT,
                0,
                getMtkMaxPre(IeeSoleDataLeft),
                getCalMaxPre(IeeSoleDataLeft),
                getMtkMaxPre(IeeSoleDataRight),
                getCalMaxPre(IeeSoleDataRight),
                IeeSoleDataLeft,
                IeeSoleDataRight));

            if (textContentRight != null)
            {
                //textContentRight.text = "t:" + stepTakedTime + " p:" + mtkRightMax.ToString();
                textContentRight.text = mtkRightMax.ToString();
            }
            else
            {
                Debug.LogError("Error: textContentRight is null!!!");
            }
        }
    }

    /// <summary>
    /// get the highest pressure of the MTK foot area
    /// </summary>
    /// <param name="ieeSoleData"></param>
    /// <returns></returns>
    private float getMtkMaxPre(Sole.IeeSoleData ieeSoleData)
    {
        float max_pre = 4096;
        if (ieeSoleData != null)
        {
            if (max_pre> ieeSoleData.met1Pre)
            {
                max_pre = ieeSoleData.met1Pre;
            }

            if (max_pre > ieeSoleData.met3Pre)
            {
                max_pre = ieeSoleData.met3Pre;
            }

            if (max_pre > ieeSoleData.met5Pre)
            {
                max_pre = ieeSoleData.met5Pre;
            }

            if (max_pre > ieeSoleData.halluxPre)
            {
                max_pre = ieeSoleData.halluxPre;
            }

            if (max_pre > ieeSoleData.toesPre)
            {
                max_pre = ieeSoleData.toesPre;
            }
        }
        return max_pre;
    }

    /// <summary>
    /// get the highest pressure of the calcanues foot area
    /// </summary>
    /// <param name="ieeSoleData"></param>
    /// <returns></returns>
    private float getCalMaxPre(Sole.IeeSoleData ieeSoleData)
    {
        float max_pre = 4096;
        if (ieeSoleData != null)
        {
            if (max_pre > ieeSoleData.heelLPre)
            {
                max_pre = ieeSoleData.heelLPre;
            }

            if (max_pre > ieeSoleData.heelRPre)
            {
                max_pre = ieeSoleData.heelRPre;
            }
        }
        return max_pre;
    }

    /// <summary>
    /// visualize the pressure measured by the insole with a point chart and curve...
    /// </summary>
    private void visualizePre()
    {
        if (Pre_Test_Step == PRE_TEST_LEFT_FOREFOOT)
        {
            Vector3 leftFootPrePos = PrePointLeftFoot.transform.position;
            float mtkLeftMax = getMtkMaxPre(IeeSoleDataLeft);
            if (mtkLeftMax < 2800)
            {
                mtkLeftMax = 2800;
            }
            leftFootPrePos.x = (float)(-6.75 + stepTakedTime * (-3.7 + 6.75) / PRE_TEST_LEFT_FOREFOOT_DURATION);
            leftFootPrePos.y = (float)(-0.28 + (4096-mtkLeftMax) * (2.77 + 1.38) / 1296);
            PrePointLeftFoot.transform.position = leftFootPrePos;
        } else if (Pre_Test_Step == PRE_TEST_RIGHT_FOREFOOT)
        {
            Vector3 rightFootPrePos = PrePointRightFoot.transform.position;
            float mtkRightMax = getMtkMaxPre(IeeSoleDataRight);
            if (mtkRightMax < 2800)
            {
                mtkRightMax = 2800;
            }
            rightFootPrePos.x = (float)(4.77 + stepTakedTime * (7.88-4.77) / PRE_TEST_RIGHT_FOREFOOT_DURATION);
            rightFootPrePos.y = (float)(-0.28 + (4096 - mtkRightMax) * (2.77 + 1.38) / 1296);
            PrePointRightFoot.transform.position = rightFootPrePos;
        }
    }

    /// <summary>
    /// check whether the pressure threshold of the left foot matched the minimum criteria
    /// time period with matched pressures (<MTK_PRE_MAX_THRESHOLD) langer than MTK_PRE_OVER_THRESHOLD_MIN_FRAMES of the whole practice duration (PRE_TEST_LEFT_FOREFOOT_DURATION)
    /// </summary>
    /// <returns></returns>
    private bool isLeftFootPreThresOk()
    {
        if (leftFootIeeSoleData != null && leftFootIeeSoleData.Count > 0)
        {
            int ok_frames_n = 0;
            double thres = 0;
            for (int i = 0; i < leftFootIeeSoleData.Count; i++)
            {
                if (leftFootIeeSoleData[i].leftMtkPre < MTK_PRE_MAX_THRESHOLD)
                {
                    ok_frames_n++;
                    thres += leftFootIeeSoleData[i].leftMtkPre;
                    //Debug.Log("Left MTK Max: timestamp: " + leftFootIeeSoleData[i].timeStamp + " leftMtkPre" + leftFootIeeSoleData[i].leftMtkPre + " ok_frames_n:"+ ok_frames_n + " overall frames " + leftFootIeeSoleData.Count);
                }
            }
            if (ok_frames_n > 0)
            {
                leftMtkPreMaxFinalThres = (float)thres / ok_frames_n;
            }
            return (float)ok_frames_n / (float)leftFootIeeSoleData.Count > MTK_PRE_OVER_THRESHOLD_MIN_FRAMES;
        }
        return false;
    }

    /// <summary>
    /// check whether the pressure threshold of the right foot matched the minimum criteria
    /// time period with matched pressures (<MTK_PRE_MAX_THRESHOLD) langer than MTK_PRE_OVER_THRESHOLD_MIN_FRAMES of the whole practice duration (PRE_TEST_RIGHT_FOREFOOT_DURATION)
    /// </summary>
    /// <returns></returns>
    private bool isRightFootPreThresOk()
    {
        if (rightFootIeeSoleData != null && rightFootIeeSoleData.Count > 0)
        {
            int ok_frames_n = 0;
            double thres = 0;
            for (int i = 0; i < rightFootIeeSoleData.Count; i++)
            {
                if (rightFootIeeSoleData[i].rightMtkPre< MTK_PRE_MAX_THRESHOLD)
                {
                    //Debug.Log("Right MTK Max: timestamp: " + rightFootIeeSoleData[i].timeStamp + " rightMtkPre" + rightFootIeeSoleData[i].rightMtkPre + " ok_frames_n:" + ok_frames_n + " overall frames " + leftFootIeeSoleData.Count);
                    ok_frames_n++;
                    thres += rightFootIeeSoleData[i].rightMtkPre;
                }
            }
            if (ok_frames_n > 0)
            {
                rightMtkPreMaxFinalThres = (float)thres / ok_frames_n;
            }
            return (float)ok_frames_n / (float)rightFootIeeSoleData.Count > MTK_PRE_OVER_THRESHOLD_MIN_FRAMES;
        }
        return false;
    }

    /// <summary>
    /// save the measured pressure thresholds to the game data container
    /// </summary>
    private void savePreThresholdsToGameContainer()
    {
        if (this.MyInsoleControlApp.Controller.GameDataContainer != null)   
        {
            this.MyInsoleControlApp.Controller.GameDataContainer.CalibrationDataSet = new CalibrationDataSet();
            this.MyInsoleControlApp.Controller.GameDataContainer.CalibrationDataSet.SaveInsoleTestPreRecordings(
                leftMtkPreMaxFinalThres, // MTK_PRE_MAX_THRESHOLD, //preLeftMtkMax
                MTK_PRE_MIN_THRESHOLD, //preLeftMtkMin
                CAL_PRE_MAX_THRESHOLD, //preLeftHeelMax
                CAL_PRE_MIN_THRESHOLD, //preLeftHeelMin
                rightMtkPreMaxFinalThres, // MTK_PRE_MAX_THRESHOLD, //preRightMtkMax
                MTK_PRE_MIN_THRESHOLD, //preRightMtkMin
                CAL_PRE_MAX_THRESHOLD, //preRightHeelMax
                CAL_PRE_MIN_THRESHOLD, //preRightHeelMin
                leftFootIeeSoleData, rightFootIeeSoleData);
            Debug.Log(this.gameObject.name + "Insole Pre Recording was saved to the GameDataContainer!");
        } else
        {
            Debug.LogError(this.gameObject.name + " -> savePreThresholdsToGameContainer" + " -> GameDataContainer is null!");
        }
    }

    /// <summary>
    /// in case the player want to skip the pressure test part, then save the default pressure thresholds to the game data container
    /// </summary>
    public void saveDefaultPreThresholdsToGameContainer()
    {
        if (this.MyInsoleControlApp.Controller.GameDataContainer != null)
        {
            this.MyInsoleControlApp.Controller.GameDataContainer.CalibrationDataSet = new CalibrationDataSet();
            this.MyInsoleControlApp.Controller.GameDataContainer.CalibrationDataSet.SaveInsoleTestPreRecordings(
                MTK_PRE_MAX_THRESHOLD, // MTK_PRE_MAX_THRESHOLD, //preLeftMtkMax
                MTK_PRE_MIN_THRESHOLD, //preLeftMtkMin
                CAL_PRE_MAX_THRESHOLD, //preLeftHeelMax
                CAL_PRE_MIN_THRESHOLD, //preLeftHeelMin
                MTK_PRE_MAX_THRESHOLD, // MTK_PRE_MAX_THRESHOLD, //preRightMtkMax
                MTK_PRE_MIN_THRESHOLD, //preRightMtkMin
                CAL_PRE_MAX_THRESHOLD, //preRightHeelMax
                CAL_PRE_MIN_THRESHOLD, //preRightHeelMin
                leftFootIeeSoleData, rightFootIeeSoleData);
            Debug.Log(this.gameObject.name + "Default Insole Pre Thresholds was saved to the GameDataContainer!");
        }
        else
        {
            Debug.LogError(this.gameObject.name + " -> savePreThresholdsToGameContainer" + " -> GameDataContainer is null!");
        }
    }

    /// <summary>
    /// event of the button "Einführung wiederholen"
    /// </summary>
    public void OnRepeatPressurePracticeButtonClicked()
    {    
        leftFootIeeSoleData = new List<CalibrationFrameData2>();
        leftFootThorsisSoleData = new List<CalibrationFrameData1>();
        leftFootThorsisSoleDataV2 = new List<CalibrationFrameData3>();
        rightFootIeeSoleData = new List<CalibrationFrameData2>();
        rightFootThorsisSoleData = new List<CalibrationFrameData1>();
        rightFootThorsisSoleDataV2 = new List<CalibrationFrameData3>();
        Pre_Test_Step = PRE_TEST_IDLE;
        stepTakedTime = 0;
        PreTestStartAudio.gameObject.SetActive(false);
        LeftForefootAudio.gameObject.SetActive(false);
        RightForefootAudio.gameObject.SetActive(false);

        SetupPressureTestStep();

        if (textContentLeft != null)
        {
            textContentLeft.text = "Test test";
        }

        if (textContentRight != null)
        {
            textContentRight.text = "Test R";
        }
    }
}
