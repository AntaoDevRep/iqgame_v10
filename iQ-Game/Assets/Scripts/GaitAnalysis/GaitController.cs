using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GaitController : GaitAppElement, IMyDialogCallback, IPressuresInputCallback, IMenuManagerMusicControlCallback
{
    public GaitRouteController ActiveRouteController;

    // Start is called before the first frame update
    void Start()
    {    
        InitPressureManager();
    }

    // Update is called once per frame
    void Update()
    {
        waitForSavingResult();
    }

    private void FixedUpdate()
    {
        checkToSaveData();
    }


    /// <summary>
    /// build the callback functions of the PressuresManager
    /// </summary>
    private void InitPressureManager()
    {
        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }

        // initialize the data collector
        MainApp.MyPressuresManager.InitGaitAnalysisModus();
        MainApp.MyPressuresManager.StartPressureCollection();
    }


    private void checkToSaveData()
    {
        if (this.GaitMainApp.Model.RobotShouldWalk() && this.GaitMainApp.Model.FrameDataShouldSave())
        {
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                this.GaitMainApp.Model.RecordIeeInsoleSensorData(MainApp.MyPressuresManager.leftIeeSoleData, MainApp.MyPressuresManager.rightIeeSoleData);

            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                this.GaitMainApp.Model.RecordInsole1SensorData(MainApp.MyPressuresManager.InsoleDataV1);

            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                this.GaitMainApp.Model.RecordInsole2SensorData(MainApp.MyPressuresManager.InsoleDataV2);
            }
            else
            {
                Sole.SoleData soleData = simulateSoleData(CalibrationType.GAIT_ANALYSIS);
                this.GaitMainApp.Model.RecordInsole1SensorData(soleData);
            }            
        }

    }

    private void waitForSavingResult()
    {
        if (GaitMainApp.Model.saveStatus == SaveStatus.NULL)
        {

        }
        else if (GaitMainApp.Model.saveStatus == SaveStatus.STARTED)
        {
            this.GaitMainApp.Dialog.ShowProgress(DialogRes.GAIT_DATA_IS_SAVING_DIALOG_HEADLINE, DialogRes.GAIT_DATA_IS_SAVING_DIALOG_MESSAGE);

        }
        else if (GaitMainApp.Model.saveStatus == SaveStatus.SUCCESS)
        {
            Debug.Log("data saved...");
            GaitMainApp.Model.saveStatus = SaveStatus.NULL;
            this.GaitMainApp.Dialog.CloseProgress();
            // show dialog to inform the finish of data saving...
            this.GaitMainApp.Dialog.ShowDialog(DialogRes.GAIT_DATA_SAVED_DIALOG,
                DialogRes.GAIT_DATA_SAVED_DIALOG_HEADLINE,
                DialogRes.GAIT_DATA_SAVED_DIALOG_MESSAGE,
                DialogRes.GAIT_DATA_SAVED_DIALOG_POSITIVE_BUTTON,
                DialogRes.GAIT_DATA_SAVED_DIALOG_NEGATIVE_BUTTON,
                this);
        }
        else if (GaitMainApp.Model.saveStatus == SaveStatus.FAILED)
        {
            Debug.Log("data saving failed...");
            GaitMainApp.Model.saveStatus = SaveStatus.NULL;
            this.GaitMainApp.Dialog.CloseProgress();
            // show dialog to inform the finish of data saving...
            this.GaitMainApp.Dialog.ShowDialog(DialogRes.GAIT_DATA_SAVED_FAILED_DIALOG,
                DialogRes.GAIT_DATA_SAVED_FAILED_DIALOG_HEADLINE,
                DialogRes.GAIT_DATA_SAVED_FAILED_DIALOG_MESSAGE,
                DialogRes.GAIT_DATA_SAVED_FAILED_DIALOG_POSITIVE_BUTTON,
                DialogRes.GAIT_DATA_SAVED_FAILED_DIALOG_NEGATIVE_BUTTON,
                this);
        }
    }

    private Sole.SoleData simulateSoleData(CalibrationType type)
    {
        Sole.SoleData simuSoleData = new Sole.SoleData();
        Sole.SoleSensorData oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", 0, 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", 0, 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", 0, 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", 0, 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", 0, 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorC1Right = new Sole.SoleSensorData("C1-Right", 0, 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC2Right = new Sole.SoleSensorData("C2-Right", 0, 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC3Right = new Sole.SoleSensorData("C3-Right", 0, 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC4Right = new Sole.SoleSensorData("C4-Right", 0, 0.0f, 9, 0.0f);

        Sole.SoleSensorData oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", 0, 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", 0, 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", 0, 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", 0, 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", 0, 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorC1Left = new Sole.SoleSensorData("C1-Left", 0, 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC2Left = new Sole.SoleSensorData("C2-Left", 0, 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC3Left = new Sole.SoleSensorData("C3-Left", 0, 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC4Left = new Sole.SoleSensorData("C4-Left", 0, 0.0f, 9, 0.0f);

        oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", generateRandomedValue(type), 0.0f, 1, 0.0f);
        oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", generateRandomedValue(type), 0.0f, 2, 0.0f);
        oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", generateRandomedValue(type), 0.0f, 3, 0.0f);
        oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", generateRandomedValue(type), 0.0f, 4, 0.0f);
        oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", generateRandomedValue(type), 0.0f, 5, 0.0f);
        oSensorC1Right = new Sole.SoleSensorData("C1-Right", generateRandomedValue(type), 0.0f, 6, 0.0f);
        oSensorC2Right = new Sole.SoleSensorData("C2-Right", generateRandomedValue(type), 0.0f, 7, 0.0f);
        oSensorC3Right = new Sole.SoleSensorData("C3-Right", generateRandomedValue(type), 0.0f, 8, 0.0f);
        oSensorC4Right = new Sole.SoleSensorData("C4-Right", generateRandomedValue(type), 0.0f, 9, 0.0f);

        oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", generateRandomedValue(type), 0.0f, 1, 0.0f);
        oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", generateRandomedValue(type), 0.0f, 2, 0.0f);
        oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", generateRandomedValue(type), 0.0f, 3, 0.0f);
        oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", generateRandomedValue(type), 0.0f, 4, 0.0f);
        oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", generateRandomedValue(type), 0.0f, 5, 0.0f);
        oSensorC1Left = new Sole.SoleSensorData("C1-Left", generateRandomedValue(type), 0.0f, 6, 0.0f);
        oSensorC2Left = new Sole.SoleSensorData("C2-Left", generateRandomedValue(type), 0.0f, 7, 0.0f);
        oSensorC3Left = new Sole.SoleSensorData("C3-Left", generateRandomedValue(type), 0.0f, 8, 0.0f);
        oSensorC4Left = new Sole.SoleSensorData("C4-Left", generateRandomedValue(type), 0.0f, 9, 0.0f);


        if (oSensorC1Left != null
            && oSensorC2Left != null
            && oSensorC3Left != null
            && oSensorC4Left != null
            && oSensorMTK1Left != null
            && oSensorMTK2Left != null
            && oSensorMTK3Left != null
            && oSensorMTK4Left != null
            && oSensorMTK5Left != null
            && oSensorC1Right != null
            && oSensorC2Right != null
            && oSensorC3Right != null
            && oSensorC4Right != null
            && oSensorMTK1Right != null
            && oSensorMTK2Right != null
            && oSensorMTK3Right != null
            && oSensorMTK4Right != null
            && oSensorMTK5Right != null)
        {
            List<Sole.SoleSensorData> listSensor = new List<Sole.SoleSensorData>();

            listSensor.Add(oSensorMTK1Right);
            listSensor.Add(oSensorMTK2Right);
            listSensor.Add(oSensorMTK3Right);
            listSensor.Add(oSensorMTK4Right);
            listSensor.Add(oSensorMTK5Right);

            listSensor.Add(oSensorC1Right);
            listSensor.Add(oSensorC2Right);
            listSensor.Add(oSensorC3Right);
            listSensor.Add(oSensorC4Right);

            listSensor.Add(oSensorMTK1Left);
            listSensor.Add(oSensorMTK2Left);
            listSensor.Add(oSensorMTK3Left);
            listSensor.Add(oSensorMTK4Left);
            listSensor.Add(oSensorMTK5Left);

            listSensor.Add(oSensorC1Left);
            listSensor.Add(oSensorC2Left);
            listSensor.Add(oSensorC3Left);
            listSensor.Add(oSensorC4Left);

            simuSoleData = new Sole.SoleData(listSensor, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, "", "", "", "");
        }
        return simuSoleData;
    }


    private float generateRandomedValue(CalibrationType type)
    {
        switch (type)
        {
            case CalibrationType.BALANCE_SITTING:
                return UnityEngine.Random.Range(0.0f, 1.0f);

            case CalibrationType.LEFT_FOREFOOT:
                return UnityEngine.Random.Range(6.0f, 6.5f);
            case CalibrationType.LEFT_HEEL:
                return UnityEngine.Random.Range(10.0f, 11.0f);
            case CalibrationType.RIGHT_FOREFOOT:
                return UnityEngine.Random.Range(6.5f, 7.0f);
            case CalibrationType.RIGHT_HEEL:
                return UnityEngine.Random.Range(11.0f, 12.0f);

            case CalibrationType.BALANCE_STANDING:
                return UnityEngine.Random.Range(3.0f, 4.0f);
            case CalibrationType.LEFT_FOOT_STANDING:
                return UnityEngine.Random.Range(4.0f, 4.5f);
            case CalibrationType.RIGHT_FOOT_STANDING:
                return UnityEngine.Random.Range(4.5f, 5.0f);


            case CalibrationType.WALKING:
                return UnityEngine.Random.Range(1.0f, 12.0f);

            case CalibrationType.GAIT_ANALYSIS:
                return UnityEngine.Random.Range(1.0f, 20.0f);

            default: return 0.0f;
        }
    }

    /// <summary>
    /// callback function of the DialogManager
    /// </summary>
    /// <param name="dialogId"></param>
    public void OnDialogPositiveButtonClicked(int dialogId)
    {

    }

    /// <summary>
    /// callback function of the DialogManager
    /// </summary>
    /// <param name="dialogId"></param>
    public void OnDialogNegativeButtonClicked(int dialogId)
    {

    }

    /// <summary>
    /// callback function of the MenuManager for music control
    /// </summary>
    /// <param name="volume"></param>
    public void OnVolumeChanged(float volume)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Callback of the Pressuresmanager which delivers the normalized pressures depending on calibration data
    /// Here this method will not be used since gait analysis records the absolute sensor data
    /// </summary>
    /// <param name="leftMtkPre"></param>
    /// <param name="rightMtkPre"></param>
    /// <param name="leftCalPre"></param>
    /// <param name="rightCalPre"></param>
    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        Debug.LogError("this method will not be used since gait analysis records the absolute sensor data");
    }

    public void OnAbsolutePressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {

    }
}
