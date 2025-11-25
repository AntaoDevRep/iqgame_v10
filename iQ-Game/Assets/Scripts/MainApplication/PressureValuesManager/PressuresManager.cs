using Sole;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PressuresManager : MonoBehaviour
{
    private const string TAG = "PressuresManager:  ";

    public PressuresInput CurrentPressuresInput;
    [Header("Whether the SoleDataManager is active or not")]
    public bool PressuresInputActivated = false;
    [Header("Whether the current scene is Calibration or not")]
    public bool InCalibration = false;
    [Header("Whether the current scene is Gait Analysis or not")]
    public bool InGaitAnalysis = false;
    [Header("Absolute pressure values of different foot areas")]
    public float AbsoluteLeftMtkPre;
    public float AbsoluteRightMtkPre;
    public float AbsoluteLeftCalPre;
    public float AbsoluteRightCalPre;
    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftMtkPre;
    public float NormalizedRightMtkPre;
    public float NormalizedLeftCalPre;
    public float NormalizedRightCalPre;
    // the callback that delivers the pressure values to the game scene
    private IPressuresInputCallback MyPressuresInputCallback;


    // Start is called before the first frame update
    void Start()
    {
        // check platform
        //#if UNITY_EDITOR
        //        CurrentPressuresInput = PressuresInput.KEYBOARD;
        //#elif UNITY_ANDROID
        //        CurrentPressuresInput = PressuresInput.INSOLE;
        //#else
        //        CurrentPressuresInput = PressuresInput.KEYBOARD;
        //#endif

        AbsoluteLeftMtkPre = 0.0f;
        AbsoluteRightMtkPre = 0.0f;
        AbsoluteLeftCalPre = 0.0f;
        AbsoluteRightCalPre = 0.0f;

        NormalizedLeftMtkPre = 0.0f;
        NormalizedRightMtkPre = 0.0f;
        NormalizedLeftCalPre = 0.0f;
        NormalizedRightCalPre = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (PressuresInputActivated)
        {
            if (CurrentPressuresInput == PressuresInput.KEYBOARD)
            {
                UpdatePressuresInputByKeyboard();
            }
            else if (CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                UpdatePressuresInputByThorsisInsoleV1();
            }
            else if (CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                UpdatePressuresInputByThorsisInsoleV2();
            }
            else if (CurrentPressuresInput == PressuresInput.CALIBRATION_SIMULATION)
            {
                GenerateSimulatedPressuresByCalibration();
            }
            //else if (CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            //{
            //    // no need to update by connecting to the IEE insoles because the pressures will be delivered through callback
            //}
        }
    }

    /// <summary>
    /// init the connection to the Thorsis Insole V1
    /// </summary>
    /// <param name="calibration">current scene is Calibration?</param>
    /// <param name="pressuresInputCallback">the callback that will receive the absoluted/normalized pressure values</param>
    /// <param name="CalibrationDataSet">the calibration data set for the pressures normalization, which was generated from the Calibration scene </param>
    /// <param name="SmoothingEnabled">pressure values smoothing (mean) is enabled? </param>
    /// <param name="mtkIndex">the length of the mean smoothing in the forefoot area </param>
    /// <param name="calIndex">the length of the mean smoothing in the heel area </param>
    public void InitPressuresInputByThorsisInsoleV1(bool calibration, IPressuresInputCallback pressuresInputCallback, CalibrationDataSet CalibrationDataSet, bool SmoothingEnabled, int mtkIndex, int calIndex)
    {
        // initialize MyReceiver
        if (MySoleDataReceiver != null)
        {
            MySoleDataReceiver.DataReceiver_Initialization();
        }

        InCalibration = calibration;

        //CurrentPressuresInput = PressuresInput.THORSIS_INSOLE;

        MyPressuresInputCallback = pressuresInputCallback;

        // initialize variables
        PressuresInputActivated = false;
        ThorsisInsoleSmoothEnabled = false;

        if (CalibrationDataSet != null)
        {
            Debug.Log("InitPressuresInputByThorsisInsole " + " calibration: " + calibration + " pressuresInputCallback " + pressuresInputCallback +
    " CalibrationDataSet: " + CalibrationDataSet.getThresholds() + CurrentPressuresInput);

            LeftMtkMaxPre = CalibrationDataSet.leftMtkMaxPre;
            LeftMtkMinPre = CalibrationDataSet.leftMtkMinPre;

            RightMtkMaxPre = CalibrationDataSet.rightMtkMaxPre;
            RightMtkMinPre = CalibrationDataSet.rightMtkMinPre;

            LeftHeelMaxPre = CalibrationDataSet.leftHeelMaxPre;
            LeftHeelMinPre = CalibrationDataSet.leftHeelMinPre;

            RightHeelMaxPre = CalibrationDataSet.rightHeelMaxPre;
            RightHeelMinPre = CalibrationDataSet.rightHeelMinPre;
        }
        else
        {
            LeftMtkMaxPre = ThorsisSoleThresholds.leftMtkMaxPre;
            LeftMtkMinPre = ThorsisSoleThresholds.leftMtkMinPre;

            RightMtkMaxPre = ThorsisSoleThresholds.rightMtkMaxPre;
            RightMtkMinPre = ThorsisSoleThresholds.rightMtkMinPre;

            LeftHeelMaxPre = ThorsisSoleThresholds.leftHeelMaxPre;
            LeftHeelMinPre = ThorsisSoleThresholds.leftHeelMinPre;

            RightHeelMaxPre = ThorsisSoleThresholds.rightHeelMaxPre;
            RightHeelMinPre = ThorsisSoleThresholds.rightHeelMinPre;
        }

        // set smoothing property
        ThorsisInsoleSmoothEnabled = SmoothingEnabled;
        if (ThorsisInsoleSmoothEnabled)
        {
            pressureSmoothingIndexMtk = mtkIndex;
            pressureSmoothingIndexCal = calIndex;
            Debug.Log(this.gameObject.name + "sensor value smoothing is enabled, index mtk: " + pressureSmoothingIndexMtk + " index cal: " + pressureSmoothingIndexCal);
        }
        else
        {
            Debug.Log(this.gameObject.name + "sensor value smoothing is disabled ...");
        }

        InGaitAnalysis = false;
    }

    /// <summary>
    /// init the connection to the Thorsis Insole V1
    /// </summary>
    /// <param name="calibration">current scene is Calibration?</param>
    /// <param name="pressuresInputCallback">the callback that will receive the absoluted/normalized pressure values</param>
    /// <param name="CalibrationDataSet">the calibration data set for the pressures normalization, which was generated from the Calibration scene </param>
    /// <param name="SmoothingEnabled">pressure values smoothing (mean) is enabled? </param>
    /// <param name="mtkIndex">the length of the mean smoothing in the forefoot area </param>
    /// <param name="calIndex">the length of the mean smoothing in the heel area </param>
    public void InitPressuresInputByThorsisInsoleV2(bool calibration, IPressuresInputCallback pressuresInputCallback, CalibrationDataSet CalibrationDataSet, bool SmoothingEnabled, int mtkIndex, int calIndex)
    {
        // initialize MyReceiver
        if (MySoleDataReceiver != null)
        {
            MySoleDataReceiver.DataReceiver_Initialization();
        }

        InCalibration = calibration;

        //CurrentPressuresInput = PressuresInput.THORSIS_INSOLE;

        MyPressuresInputCallback = pressuresInputCallback;


        // initialize variables
        PressuresInputActivated = false;
        ThorsisInsoleSmoothEnabled = false;

        if (CalibrationDataSet != null)
        {
            Debug.Log("InitPressuresInputByThorsisInsoleV2 " + " calibration: " + calibration + " pressuresInputCallback " + pressuresInputCallback +
    " CalibrationDataSet: " + CalibrationDataSet.getThresholds() + CurrentPressuresInput);

            LeftMtkMaxPre = CalibrationDataSet.leftMtkMaxPre;
            LeftMtkMinPre = CalibrationDataSet.leftMtkMinPre;

            RightMtkMaxPre = CalibrationDataSet.rightMtkMaxPre;
            RightMtkMinPre = CalibrationDataSet.rightMtkMinPre;

            LeftHeelMaxPre = CalibrationDataSet.leftHeelMaxPre;
            LeftHeelMinPre = CalibrationDataSet.leftHeelMinPre;

            RightHeelMaxPre = CalibrationDataSet.rightHeelMaxPre;
            RightHeelMinPre = CalibrationDataSet.rightHeelMinPre;
        }
        else
        {
            LeftMtkMaxPre = ThorsisSoleThresholds.leftMtkMaxPre;
            LeftMtkMinPre = ThorsisSoleThresholds.leftMtkMinPre;

            RightMtkMaxPre = ThorsisSoleThresholds.rightMtkMaxPre;
            RightMtkMinPre = ThorsisSoleThresholds.rightMtkMinPre;

            LeftHeelMaxPre = ThorsisSoleThresholds.leftHeelMaxPre;
            LeftHeelMinPre = ThorsisSoleThresholds.leftHeelMinPre;

            RightHeelMaxPre = ThorsisSoleThresholds.rightHeelMaxPre;
            RightHeelMinPre = ThorsisSoleThresholds.rightHeelMinPre;
        }

        // set smoothing property
        ThorsisInsoleSmoothEnabled = SmoothingEnabled;
        if (ThorsisInsoleSmoothEnabled)
        {
            pressureSmoothingIndexMtk = mtkIndex;
            pressureSmoothingIndexCal = calIndex;
            Debug.Log(this.gameObject.name + "sensor value smoothing is enabled, index mtk: " + pressureSmoothingIndexMtk + " index cal: " + pressureSmoothingIndexCal);
        }
        else
        {
            Debug.Log(this.gameObject.name + "sensor value smoothing is disabled ...");
        }

        InGaitAnalysis = false;

    }


    public void InitPressuresInputByKeyboard(bool calibration, IPressuresInputCallback pressuresInputCallback)
    {
        InCalibration = calibration;
        CurrentPressuresInput = PressuresInput.KEYBOARD;
        MyPressuresInputCallback = pressuresInputCallback;

        Debug.Log("InitPressuresInputByKeyboard " + " calibration: " + calibration + " pressuresInputCallback " + pressuresInputCallback +
            CurrentPressuresInput);

        InGaitAnalysis = false;
    }

    public void InitPressuresInputByCalibrationStep(bool calibration, IPressuresInputCallback pressuresInputCallback)
    {
        InCalibration = calibration;
        CurrentPressuresInput = PressuresInput.CALIBRATION_SIMULATION;
        FrequenceInterval = 0.5f;
        MyPressuresInputCallback = pressuresInputCallback;

        Debug.Log("InitPressuresInputByThorsisInsole " + " calibration: " + calibration + " pressuresInputCallback " + pressuresInputCallback +
     CurrentPressuresInput);

        InGaitAnalysis = false;

    }

    /// <summary>
    /// public method to initialize the pressures manager with a data connection to the IEE insoles
    /// </summary>
    /// <param name="pressuresInputCallback">callback that receives the NORMALIZED pressure values </param>
    /// <param name="ieeSoleControllerCallback">callback that receives original pressure data of all sensors and the status changes of the IEE insoles, i.e. connected, disconnected ... </param>
    /// <param name="dataEventMode">data receiver mode: single (send the pressure value when a insole sends a new value) 
    /// or both insoles (send the pressures values when both insoles send new values) </param>
    public void InitPressuresInputByIeeInsole(bool calibration, IPressuresInputCallback pressuresInputCallback, ISoleDataControllerCallback ieeSoleControllerCallback, CalibrationDataSet CalibrationDataSet, SoleDataEventMode dataEventMode)
    {
        IeeInsoleSmoothEnabled = false;
        InCalibration = calibration;
        //CurrentPressuresInput = PressuresInput.IEE_INSOLE;
        if ( pressuresInputCallback != null && ieeSoleControllerCallback == null)
        {
            Debug.Log(TAG + "Set the IEE insoles to only send the normalized pressure data to the game scenes...");
            MyPressuresInputCallback = pressuresInputCallback;
            IeeSoleDataReceiver.SetCallback(this, null);
        } else if ( pressuresInputCallback == null && ieeSoleControllerCallback != null )
        {
            Debug.Log(TAG + "Set the IEE insoles to send the original pressure data of all sensors to the game scenes...");
            IeeSoleDataReceiver.SetCallback(null, ieeSoleControllerCallback);
        }

        if (CalibrationDataSet != null)
        {
            LeftMtkMaxPre = CalibrationDataSet.leftMtkMaxPre;
            LeftMtkMinPre = CalibrationDataSet.leftMtkMinPre;

            RightMtkMaxPre = CalibrationDataSet.rightMtkMaxPre;
            RightMtkMinPre = CalibrationDataSet.rightMtkMinPre;

            LeftHeelMaxPre = CalibrationDataSet.leftHeelMaxPre;
            LeftHeelMinPre = CalibrationDataSet.leftHeelMinPre;

            RightHeelMaxPre = CalibrationDataSet.rightHeelMaxPre;
            RightHeelMinPre = CalibrationDataSet.rightHeelMinPre;
        }
        else
        {
            LeftMtkMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            LeftMtkMinPre = IeeSoleConsts.DEFAULT_PRE_MIN;

            RightMtkMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            RightMtkMinPre = IeeSoleConsts.DEFAULT_PRE_MIN;

            LeftHeelMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            LeftHeelMinPre = IeeSoleConsts.DEFAULT_PRE_MIN;

            RightHeelMaxPre = IeeSoleConsts.DEFAULT_PRE_MAX;
            RightHeelMinPre = IeeSoleConsts.DEFAULT_PRE_MIN;
        }

        IeeSoleDataReceiver.SoleDataEventMode = dataEventMode;

        InGaitAnalysis = false;
    }

    /// <summary>
    /// set up the sensor value smoothing
    /// </summary>
    /// <param name="SmoothingEnabled"></param>
    /// <param name="mtkIndex"></param>
    /// <param name="calIndex"></param>
    public void InitIeeInsoleSmoothing(bool SmoothingEnabled, int mtkIndex, int calIndex)
    {
        IeeInsoleSmoothEnabled = SmoothingEnabled;
        if (IeeInsoleSmoothEnabled)
        {
            pressureSmoothingIndexMtk = mtkIndex;
            pressureSmoothingIndexCal = calIndex;
            Debug.Log(this.gameObject.name + "sensor value smoothing is enabled, index mtk: " + pressureSmoothingIndexMtk + " index cal: " + pressureSmoothingIndexCal);
        }
        else
        {
            Debug.Log(this.gameObject.name + "sensor value smoothing is disabled ...");
        }
    }

    public void InitGaitAnalysisModus()
    {
        if (CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1 || CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            // initialize MyReceiver
            if (MySoleDataReceiver != null)
            {
                MySoleDataReceiver.DataReceiver_Initialization();
            }
            Debug.Log(TAG + "initialize the Thorsis insole for gait analysis ...");
        }
        else if (CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            IeeSoleDataReceiver.SetCallback(this, null);
            IeeSoleDataReceiver.SoleDataEventMode = SoleDataEventMode.SINGLE;
            Debug.Log(TAG + "initialize the IEE insole for gait analysis ...");

        }
        InGaitAnalysis = true;
        PressuresInputActivated = false;

    }

    public void StartPressureCollection()
    {
        if ( CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            IeeSoleDataReceiver.EnableDataCollection();
        }
        PressuresInputActivated = true;
    }

    public void StopPressureCollection()
    {
        if (CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            IeeSoleDataReceiver.DisableDataCollection();
        }
        PressuresInputActivated = false;
    }
}


/// <summary>
/// partial class that collects pressures from the Thorsis insoles V1.0
/// </summary>
public partial class PressuresManager : MonoBehaviour
{
    [Header("Sole Data Receiver that collects sensor data from Thorsis insoles")]
    public MyReceiver MySoleDataReceiver;
    [Header("Whether the smoothing of the normalized pressures is active or not")]
    public bool ThorsisInsoleSmoothEnabled = false;

    // local variables
    public Sole.SoleData InsoleDataV1;
    public float LeftMtkMaxPre;
    public float LeftMtkMinPre;
    public float LeftHeelMaxPre;
    public float LeftHeelMinPre;
    public float RightMtkMaxPre;
    public float RightMtkMinPre;
    public float RightHeelMaxPre;
    public float RightHeelMinPre;
    private int pressureSmoothingIndexMtk;
    private int pressureSmoothingIndexCal;
    private List<float> LeftFrontHistoryInputValue = new List<float>();
    private List<float> LeftBackHistoryInputValue = new List<float>();
    private List<float> RightFrontHistoryInputValue = new List<float>();
    private List<float> RightBackHistoryInputValue = new List<float>();


    /// <summary>
    /// update the pressures using the collected sole data
    /// </summary>
    private void UpdatePressuresInputByThorsisInsoleV1()
    {
        // get a sole data
        InsoleDataV1 = MySoleDataReceiver.GetThorsisSole1Data();

        if (InsoleDataV1 == null)
        {
            Debug.Log(this.gameObject.name + " InsoleDataV2 is null by UpdatePressuresInputByThorsisInsoleV1 ");
            return;
        }

        if (InGaitAnalysis)
        {
            Debug.Log("Gait analysis with thorsis insole 1");
            return;
        }

        // calculate the area pressure from the sole data
        AbsoluteLeftMtkPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV1, FootRegion.LEFT_MTK);
        AbsoluteRightMtkPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV1, FootRegion.RIGHT_MTK);
        AbsoluteLeftCalPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV1, FootRegion.LEFT_HEEL);
        AbsoluteRightCalPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV1, FootRegion.RIGHT_HEEL);
        //Debug.Log("Absolute Pressures: leftMtkPre " + AbsoluteLeftMtkPre + " rightMtkPre " + AbsoluteRightMtkPre + " leftCalPre " + AbsoluteLeftCalPre + " rightCalPre " + AbsoluteRightCalPre);

        if (InCalibration)
        {
            if (MyPressuresInputCallback != null)
            {
                MyPressuresInputCallback.OnAbsolutePressuresUpdated(AbsoluteLeftMtkPre, AbsoluteRightMtkPre, AbsoluteLeftCalPre, AbsoluteRightCalPre);
            }
            return; // only send the absolute pressures in Calibration
        }

        // normalize the area pressures with thresholds from calibration phase or pre-defined values
        NormalizedLeftMtkPre = NormalizePressure(AbsoluteLeftMtkPre, LeftMtkMaxPre, LeftMtkMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);
        NormalizedRightMtkPre = NormalizePressure(AbsoluteRightMtkPre, RightMtkMaxPre, RightMtkMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);
        NormalizedLeftCalPre = NormalizePressure(AbsoluteLeftCalPre, LeftHeelMaxPre, LeftHeelMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);
        NormalizedRightCalPre = NormalizePressure(AbsoluteRightCalPre, RightHeelMaxPre, RightHeelMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);

        // smooth the values with average methods to filter noises
        if (ThorsisInsoleSmoothEnabled)
        {
            SmoothPressure();
        }

        if (MyPressuresInputCallback != null)
        {
            MyPressuresInputCallback.OnNormalizedPressuresUpdated(NormalizedLeftMtkPre, NormalizedRightMtkPre, NormalizedLeftCalPre, NormalizedRightCalPre);

        }

        //Debug.Log("Normalized Pressures: leftMtkPre " + NormalizedLeftMtkPre + " rightMtkPre " + NormalizedRightMtkPre + " NormalizedLeftCalPre " + NormalizedLeftCalPre + " rightCalPre " + NormalizedRightCalPre);

    }

    /// <summary>
    /// Normalize the absolute pressures to another range (0 ~ 4096.0f)
    /// This normalized pressure range will be used to change the status of the UI elements
    /// </summary>
    /// <param name="absoluteValue">the absolute pressure value to normalize</param>
    /// <param name="absoluteMax">the maximal value the absolute pressure range</param>
    /// <param name="absoluteMin">the minimal value the absolute pressure range</param>
    /// <param name="normalizedMax">the maximal value the normalized pressure range: 0.0f</param>
    /// <param name="normalizedMin">the minimal value the normalized pressure range: 4096.0f</param>
    /// <returns></returns>
    private float NormalizePressure(float absoluteValue, float absoluteMax, float absoluteMin, float normalizedMax, float normalizedMin)
    {
        if (absoluteValue > absoluteMax)
        {
            return normalizedMax;
        }
        else if (absoluteValue < absoluteMin)
        {
            return normalizedMin;
        }
        else
        {
            return normalizedMin + (normalizedMax - normalizedMin) * (absoluteValue - absoluteMin) / (absoluteMax - absoluteMin);
        }
    }

    /// <summary>
    /// smooth the normalized pressure values using the average method
    /// the average length is determined by two parameters: pressureSmoothingIndexMtk and pressureSmoothingIndexCal
    /// </summary>
    private void SmoothPressure()
    {
        //left mtk
        if (LeftFrontHistoryInputValue.Count < pressureSmoothingIndexMtk)
        {
            LeftFrontHistoryInputValue.Add(NormalizedLeftMtkPre);
            //Debug.Log("LeftFront_InputValue start saving history data....");
        }
        else if (LeftFrontHistoryInputValue.Count == pressureSmoothingIndexMtk)
        {
            for (int index = 0; index < LeftFrontHistoryInputValue.Count - 1; index++)
            {
                LeftFrontHistoryInputValue[index] = LeftFrontHistoryInputValue[index + 1];
            }

            LeftFrontHistoryInputValue[LeftFrontHistoryInputValue.Count - 1] = NormalizedLeftMtkPre;

            float sum = 0.0f;
            foreach (float value in LeftFrontHistoryInputValue)
            {
                sum += value;
            }
            NormalizedLeftMtkPre = sum / pressureSmoothingIndexMtk;
        }
        else
        {
            Debug.Log("LeftFrontHistoryInputValue list over : " + pressureSmoothingIndexMtk + "elements");
        }

        //left heel
        if (LeftBackHistoryInputValue.Count < pressureSmoothingIndexCal)
        {
            LeftBackHistoryInputValue.Add(NormalizedLeftCalPre);
        }
        else if (LeftBackHistoryInputValue.Count == pressureSmoothingIndexCal)
        {
            for (int index = 0; index < LeftBackHistoryInputValue.Count - 1; index++)
            {
                LeftBackHistoryInputValue[index] = LeftBackHistoryInputValue[index + 1];
            }

            LeftBackHistoryInputValue[LeftBackHistoryInputValue.Count - 1] = NormalizedLeftCalPre;

            float sum = 0.0f;
            foreach (float value in LeftBackHistoryInputValue)
            {
                sum += value;
            }
            NormalizedLeftCalPre = sum / pressureSmoothingIndexCal;
        }
        else
        {
            Debug.Log("LeftBackHistoryInputValue list over : " + pressureSmoothingIndexCal + "elements");
        }

        //right mtk
        if (RightFrontHistoryInputValue.Count < pressureSmoothingIndexMtk)
        {
            RightFrontHistoryInputValue.Add(NormalizedRightMtkPre);
        }
        else if (RightFrontHistoryInputValue.Count == pressureSmoothingIndexMtk)
        {
            for (int index = 0; index < RightFrontHistoryInputValue.Count - 1; index++)
            {
                RightFrontHistoryInputValue[index] = RightFrontHistoryInputValue[index + 1];
            }

            RightFrontHistoryInputValue[RightFrontHistoryInputValue.Count - 1] = NormalizedRightMtkPre;

            float sum = 0.0f;
            foreach (float value in RightFrontHistoryInputValue)
            {
                sum += value;
            }
            NormalizedRightMtkPre = sum / pressureSmoothingIndexMtk;
        }
        else
        {
            Debug.Log("RightFrontHistoryInputValue list over : " + pressureSmoothingIndexMtk + "elements");
        }

        //right heel
        if (RightBackHistoryInputValue.Count < pressureSmoothingIndexCal)
        {
            RightBackHistoryInputValue.Add(NormalizedRightCalPre);
        }
        else if (RightBackHistoryInputValue.Count == pressureSmoothingIndexCal)
        {
            for (int index = 0; index < RightBackHistoryInputValue.Count - 1; index++)
            {
                RightBackHistoryInputValue[index] = RightBackHistoryInputValue[index + 1];
            }

            RightBackHistoryInputValue[RightBackHistoryInputValue.Count - 1] = NormalizedRightCalPre;

            float sum = 0.0f;
            foreach (float value in RightBackHistoryInputValue)
            {
                sum += value;
            }
            NormalizedRightCalPre = sum / pressureSmoothingIndexCal;
        }
        else
        {
            Debug.Log("RightBackHistoryInputValue list over : " + pressureSmoothingIndexCal + "elements");
        }
    }

}

/// <summary>
/// partial class that collects pressures from the new Thorsis insoles v2.0
/// </summary>
public partial class PressuresManager : MonoBehaviour
{
    public Sole.SoleData2 InsoleDataV2;

    /// <summary>
    /// update the pressures using the collected sole data
    /// </summary>
    private void UpdatePressuresInputByThorsisInsoleV2()
    {
        // get a sole data
        InsoleDataV2 = MySoleDataReceiver.GetThorsisSole2Data();

        if ( InsoleDataV2 == null)
        {
            Debug.Log(this.gameObject.name + " InsoleDataV2 is null by UpdatePressuresInputByThorsisInsoleV2 ");
            return;
        }

        if (InGaitAnalysis)
        {
            Debug.Log("Gait analysis with thorsis insole 2");
            return;
        }

        // calculate the area pressure from the sole data
        AbsoluteLeftMtkPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV2, FootRegion.LEFT_MTK);
        AbsoluteRightMtkPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV2, FootRegion.RIGHT_MTK);
        AbsoluteLeftCalPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV2, FootRegion.LEFT_HEEL);
        AbsoluteRightCalPre = SoleDataCalculator.calculateAverageOfTopSensors(InsoleDataV2, FootRegion.RIGHT_HEEL);
        //Debug.Log("Absolute Pressures: leftMtkPre " + AbsoluteLeftMtkPre + " rightMtkPre " + AbsoluteRightMtkPre + " leftCalPre " + AbsoluteLeftCalPre + " rightCalPre " + AbsoluteRightCalPre);

        if (InCalibration)
        {
            if (MyPressuresInputCallback != null)
            {
                MyPressuresInputCallback.OnAbsolutePressuresUpdated(AbsoluteLeftMtkPre, AbsoluteRightMtkPre, AbsoluteLeftCalPre, AbsoluteRightCalPre);
            }
            return; // only send the absolute pressures in Calibration
        }

        // normalize the area pressures with thresholds from calibration phase or pre-defined values
        NormalizedLeftMtkPre = NormalizePressure(AbsoluteLeftMtkPre, LeftMtkMaxPre, LeftMtkMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);
        NormalizedRightMtkPre = NormalizePressure(AbsoluteRightMtkPre, RightMtkMaxPre, RightMtkMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);
        NormalizedLeftCalPre = NormalizePressure(AbsoluteLeftCalPre, LeftHeelMaxPre, LeftHeelMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);
        NormalizedRightCalPre = NormalizePressure(AbsoluteRightCalPre, RightHeelMaxPre, RightHeelMinPre, PressureNormalizationThresholds.PRE_MAX, PressureNormalizationThresholds.PRE_MIN);

        // smooth the values with average methods to filter noises
        if (ThorsisInsoleSmoothEnabled)
        {
            SmoothPressure();
        }

        if (MyPressuresInputCallback != null)
        {
            MyPressuresInputCallback.OnNormalizedPressuresUpdated(NormalizedLeftMtkPre, NormalizedRightMtkPre, NormalizedLeftCalPre, NormalizedRightCalPre);

        }

        //Debug.Log("Normalized Pressures: leftMtkPre " + NormalizedLeftMtkPre + " rightMtkPre " + NormalizedRightMtkPre + " NormalizedLeftCalPre " + NormalizedLeftCalPre + " rightCalPre " + NormalizedRightCalPre);

    }
}


/// <summary>
/// partial class that simulates pressures from the keyboard
/// </summary>
public partial class PressuresManager : MonoBehaviour
{
    [Header("A slider to give the changing speed per frame of the pressure")]
    [Range(0, 200.0f)]
    public float PressureChangeSpeed;

    // local variables
    private bool upArrowPressed;
    private bool downArrowPressed;

    /// <summary>
    /// produce pressures according to keyboard inputs
    /// </summary>
    private void UpdatePressuresInputByKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            //print("upArrow was pressed ");
            upArrowPressed = true;

        }
        else if (Input.GetKeyUp(KeyCode.UpArrow))
        {
            //print("upArrow was released ");
            upArrowPressed = false;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            //print("downArrow was pressed ");
            downArrowPressed = true;

        }
        else if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            //print("downArrow was released ");
            downArrowPressed = false;
        }

        if (upArrowPressed)
        {
            if (Input.GetKey(KeyCode.Keypad4) || Input.GetKey(KeyCode.Q))
            {
                NormalizedLeftMtkPre = ChangePre(true, NormalizedLeftMtkPre);
            }

            if (Input.GetKey(KeyCode.Keypad5) || Input.GetKey(KeyCode.W))
            {
                NormalizedRightMtkPre = ChangePre(true, NormalizedRightMtkPre);
            }

            if (Input.GetKey(KeyCode.Keypad1) || Input.GetKey(KeyCode.A))
            {
                NormalizedLeftCalPre = ChangePre(true, NormalizedLeftCalPre);
            }

            if (Input.GetKey(KeyCode.Keypad2) || Input.GetKey(KeyCode.S))
            {
                NormalizedRightCalPre = ChangePre(true, NormalizedRightCalPre);
            }
        }

        if (downArrowPressed)
        {
            if (Input.GetKey(KeyCode.Keypad4) || Input.GetKey(KeyCode.Q))
            {
                NormalizedLeftMtkPre = ChangePre(false, NormalizedLeftMtkPre);
            }

            if (Input.GetKey(KeyCode.Keypad5) || Input.GetKey(KeyCode.W))
            {
                NormalizedRightMtkPre = ChangePre(false, NormalizedRightMtkPre);
            }

            if (Input.GetKey(KeyCode.Keypad1) || Input.GetKey(KeyCode.A))
            {
                NormalizedLeftCalPre = ChangePre(false, NormalizedLeftCalPre);
            }

            if (Input.GetKey(KeyCode.Keypad2) || Input.GetKey(KeyCode.S))
            {
                NormalizedRightCalPre = ChangePre(false, NormalizedRightCalPre);
            }
        }

        InsoleDataV1 = GenerateSimulatedThorsisSole1Data();
        InsoleDataV2 = GenerateSimulatedThorsisSole2Data();

        if (MyPressuresInputCallback != null)
        {
            MyPressuresInputCallback.OnNormalizedPressuresUpdated(NormalizedLeftMtkPre, NormalizedRightMtkPre, NormalizedLeftCalPre, NormalizedRightCalPre);
        }
    }

    /// <summary>
    /// produce a pressure value according to keyboard inputs
    /// </summary>
    /// <param name="increase">increase or decrease the pressure value</param>
    /// <param name="pre">the current value</param>
    /// <returns></returns>
    private float ChangePre(bool increase, float pre)
    {
        if (increase)
        {
            pre += PressureChangeSpeed;
        }
        else
        {
            pre -= PressureChangeSpeed;
        }

        if (pre > PressureNormalizationThresholds.PRE_MAX)
        {
            return PressureNormalizationThresholds.PRE_MAX;
        }
        else if (pre < PressureNormalizationThresholds.PRE_MIN)
        {
            return PressureNormalizationThresholds.PRE_MIN;
        }
        else
        {
            return pre;
        }
    }

    /// <summary>
    /// generate a sole data according to the normalized area pressures by the keyboard
    /// </summary>
    /// <returns></returns>
    private Sole.SoleData GenerateSimulatedThorsisSole1Data()
    {
        Sole.SoleData simuSoleData;
        Sole.SoleSensorData oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorC1Right = new Sole.SoleSensorData("C1-Right", RandomValue(NormalizedRightCalPre), 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC2Right = new Sole.SoleSensorData("C2-Right", RandomValue(NormalizedRightCalPre), 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC3Right = new Sole.SoleSensorData("C3-Right", RandomValue(NormalizedRightCalPre), 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC4Right = new Sole.SoleSensorData("C4-Right", RandomValue(NormalizedRightCalPre), 0.0f, 9, 0.0f);

        Sole.SoleSensorData oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorC1Left = new Sole.SoleSensorData("C1-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC2Left = new Sole.SoleSensorData("C2-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC3Left = new Sole.SoleSensorData("C3-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC4Left = new Sole.SoleSensorData("C4-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 9, 0.0f);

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
        return simuSoleData;
    }


    /// <summary>
    /// generate a sole data according to the normalized area pressures by the keyboard
    /// </summary>
    /// <returns></returns>
    private Sole.SoleData2 GenerateSimulatedThorsisSole2Data()
    {
        Sole.SoleData2 simuSoleData;
        Sole.SoleSensorData oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorMTK6Right = new Sole.SoleSensorData("MTK6-Right", RandomValue(NormalizedRightMtkPre), 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC1Right = new Sole.SoleSensorData("C1-Right", RandomValue(NormalizedRightCalPre), 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC2Right = new Sole.SoleSensorData("C2-Right", RandomValue(NormalizedRightCalPre), 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC3Right = new Sole.SoleSensorData("C3-Right", RandomValue(NormalizedRightCalPre), 0.0f, 9, 0.0f);
        Sole.SoleSensorData oSensorC4Right = new Sole.SoleSensorData("C4-Right", RandomValue(NormalizedRightCalPre), 0.0f, 10, 0.0f);

        Sole.SoleSensorData oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 1, 0.0f);
        Sole.SoleSensorData oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 2, 0.0f);
        Sole.SoleSensorData oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 3, 0.0f);
        Sole.SoleSensorData oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 4, 0.0f);
        Sole.SoleSensorData oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 5, 0.0f);
        Sole.SoleSensorData oSensorMTK6Left = new Sole.SoleSensorData("MTK6-Left", RandomValue(NormalizedLeftMtkPre), 0.0f, 6, 0.0f);
        Sole.SoleSensorData oSensorC1Left = new Sole.SoleSensorData("C1-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 7, 0.0f);
        Sole.SoleSensorData oSensorC2Left = new Sole.SoleSensorData("C2-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 8, 0.0f);
        Sole.SoleSensorData oSensorC3Left = new Sole.SoleSensorData("C3-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 9, 0.0f);
        Sole.SoleSensorData oSensorC4Left = new Sole.SoleSensorData("C4-Left", RandomValue(NormalizedLeftCalPre), 0.0f, 10, 0.0f);

        List<Sole.SoleSensorData> listSensor = new List<Sole.SoleSensorData>();

        listSensor.Add(oSensorMTK1Right);
        listSensor.Add(oSensorMTK2Right);
        listSensor.Add(oSensorMTK3Right);
        listSensor.Add(oSensorMTK4Right);
        listSensor.Add(oSensorMTK5Right);
        listSensor.Add(oSensorMTK6Right);

        listSensor.Add(oSensorC1Right);
        listSensor.Add(oSensorC2Right);
        listSensor.Add(oSensorC3Right);
        listSensor.Add(oSensorC4Right);

        listSensor.Add(oSensorMTK1Left);
        listSensor.Add(oSensorMTK2Left);
        listSensor.Add(oSensorMTK3Left);
        listSensor.Add(oSensorMTK4Left);
        listSensor.Add(oSensorMTK5Left);
        listSensor.Add(oSensorMTK6Left);

        listSensor.Add(oSensorC1Left);
        listSensor.Add(oSensorC2Left);
        listSensor.Add(oSensorC3Left);
        listSensor.Add(oSensorC4Left);

        simuSoleData = new Sole.SoleData2(listSensor, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, "", "", "", "");
        return simuSoleData;
    }


    /// <summary>
    /// get a randomized value according to a provided target value
    /// </summary>
    /// <param name="targetValue">provided target value</param>
    /// <returns>randomized value</returns>
    private float RandomValue(float targetValue)
    {
        return UnityEngine.Random.Range(targetValue, targetValue + 0.5f);
    }
}

/// <summary>
/// partial class that simulates pressures according to the provided calibration step
/// </summary>
public partial class PressuresManager : MonoBehaviour
{
    [Header("Frequence to generate the pressure values")]
    public float FrequenceInterval;
    [Header("CalibrationType")]
    public CalibrationType CalibrationStep;

    private float frameWaitedTime;

    private void GenerateSimulatedPressuresByCalibration()
    {
        if (frameWaitedTime < FrequenceInterval)
        {
            frameWaitedTime += Time.deltaTime;
            return;
        }

        // else
        frameWaitedTime = 0.0f;


        if (CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            switch (CalibrationStep)
            {
                case CalibrationType.BALANCE_SITTING:
                    AbsoluteLeftMtkPre = 4000.0f;
                    AbsoluteLeftCalPre = 4000.0f;
                    AbsoluteRightMtkPre = 4000.0f;
                    AbsoluteRightCalPre = 4000.0f;
                    break;
                case CalibrationType.LEFT_FOREFOOT:
                    AbsoluteLeftMtkPre = 3300.0f;
                    AbsoluteLeftCalPre = 4000.0f;
                    AbsoluteRightMtkPre = 4000.0f;
                    AbsoluteRightCalPre = 4000.0f;
                    break;
                case CalibrationType.LEFT_HEEL:
                    AbsoluteLeftMtkPre = 4000.0f;
                    AbsoluteLeftCalPre = 3300.0f;
                    AbsoluteRightMtkPre = 4000.0f;
                    AbsoluteRightCalPre = 4000.0f;
                    break;
                case CalibrationType.RIGHT_FOREFOOT:
                    AbsoluteLeftMtkPre = 4000.0f;
                    AbsoluteLeftCalPre = 4000.0f;
                    AbsoluteRightMtkPre = 3300.0f;
                    AbsoluteRightCalPre = 4000.0f;
                    break;
                case CalibrationType.RIGHT_HEEL:
                    AbsoluteLeftMtkPre = 4000.0f;
                    AbsoluteLeftCalPre = 4000.0f;
                    AbsoluteRightMtkPre = 4000.0f;
                    AbsoluteRightCalPre = 3300.0f;
                    break;
                case CalibrationType.BALANCE_STANDING:
                    AbsoluteLeftMtkPre = 3600.0f;
                    AbsoluteLeftCalPre = 3600.0f;
                    AbsoluteRightMtkPre = 3600.0f;
                    AbsoluteRightCalPre = 3600.0f;
                    break;
                case CalibrationType.LEFT_FOOT_STANDING:
                    AbsoluteLeftMtkPre = 3400.0f;
                    AbsoluteLeftCalPre = 3400.0f;
                    AbsoluteRightMtkPre = 4000.0f;
                    AbsoluteRightCalPre = 4000.0f;
                    break;
                case CalibrationType.RIGHT_FOOT_STANDING:
                    AbsoluteLeftMtkPre = 4000.0f;
                    AbsoluteLeftCalPre = 4000.0f;
                    AbsoluteRightMtkPre = 3400.0f;
                    AbsoluteRightCalPre = 3400.0f;
                    break;
                case CalibrationType.WALKING:
                    AbsoluteLeftMtkPre = 3200.0f;
                    AbsoluteLeftCalPre = 3200.0f;
                    AbsoluteRightMtkPre = 3200.0f;
                    AbsoluteRightCalPre = 3200.0f;
                    break;
                default: break;
            }

            leftIeeSoleData = new IeeSoleData();
            leftIeeSoleData.Simulate(FootSide.LEFT, (int)AbsoluteLeftMtkPre, (int)AbsoluteLeftCalPre);
            rightIeeSoleData = new IeeSoleData();
            rightIeeSoleData.Simulate(FootSide.RIGHT, (int)AbsoluteRightMtkPre, (int)AbsoluteRightCalPre);
        }
        else
        {
            switch (CalibrationStep)
            {
                case CalibrationType.BALANCE_SITTING:
                    AbsoluteLeftMtkPre = 1.0f;
                    AbsoluteLeftCalPre = 1.0f;
                    AbsoluteRightMtkPre = 1.0f;
                    AbsoluteRightCalPre = 1.0f;
                    break;
                case CalibrationType.LEFT_FOREFOOT:
                    AbsoluteLeftMtkPre = 6.0f;
                    AbsoluteLeftCalPre = 1.0f;
                    AbsoluteRightMtkPre = 1.0f;
                    AbsoluteRightCalPre = 1.0f;
                    break;
                case CalibrationType.LEFT_HEEL:
                    AbsoluteLeftMtkPre = 1.0f;
                    AbsoluteLeftCalPre = 6.5f;
                    AbsoluteRightMtkPre = 1.0f;
                    AbsoluteRightCalPre = 1.0f;
                    break;
                case CalibrationType.RIGHT_FOREFOOT:
                    AbsoluteLeftMtkPre = 1.0f;
                    AbsoluteLeftCalPre = 1.0f;
                    AbsoluteRightMtkPre = 6.0f;
                    AbsoluteRightCalPre = 1.0f;
                    break;
                case CalibrationType.RIGHT_HEEL:
                    AbsoluteLeftMtkPre = 1.0f;
                    AbsoluteLeftCalPre = 1.0f;
                    AbsoluteRightMtkPre = 1.0f;
                    AbsoluteRightCalPre = 6.5f;
                    break;
                case CalibrationType.BALANCE_STANDING:
                    AbsoluteLeftMtkPre = 3.0f;
                    AbsoluteLeftCalPre = 4.0f;
                    AbsoluteRightMtkPre = 3.0f;
                    AbsoluteRightCalPre = 4.0f;
                    break;
                case CalibrationType.LEFT_FOOT_STANDING:
                    AbsoluteLeftMtkPre = 3.0f;
                    AbsoluteLeftCalPre = 4.0f;
                    AbsoluteRightMtkPre = 1.0f;
                    AbsoluteRightCalPre = 1.0f;
                    break;
                case CalibrationType.RIGHT_FOOT_STANDING:
                    AbsoluteLeftMtkPre = 1.0f;
                    AbsoluteLeftCalPre = 1.0f;
                    AbsoluteRightMtkPre = 3.0f;
                    AbsoluteRightCalPre = 4.0f;
                    break;
                case CalibrationType.WALKING:
                    AbsoluteLeftMtkPre = 12.0f;
                    AbsoluteLeftCalPre = 13.0f;
                    AbsoluteRightMtkPre = 12.0f;
                    AbsoluteRightCalPre = 13.0f;
                    break;
                default: break;
            }

            Sole.SoleSensorData oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", RandomValue(AbsoluteRightMtkPre), 0.0f, 1, 0.0f);
            Sole.SoleSensorData oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", RandomValue(AbsoluteRightMtkPre), 0.0f, 2, 0.0f);
            Sole.SoleSensorData oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", RandomValue(AbsoluteRightMtkPre), 0.0f, 3, 0.0f);
            Sole.SoleSensorData oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", RandomValue(AbsoluteRightMtkPre), 0.0f, 4, 0.0f);
            Sole.SoleSensorData oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", RandomValue(AbsoluteRightMtkPre), 0.0f, 5, 0.0f);
            Sole.SoleSensorData oSensorC1Right = new Sole.SoleSensorData("C1-Right", RandomValue(AbsoluteRightCalPre), 0.0f, 6, 0.0f);
            Sole.SoleSensorData oSensorC2Right = new Sole.SoleSensorData("C2-Right", RandomValue(AbsoluteRightCalPre), 0.0f, 7, 0.0f);
            Sole.SoleSensorData oSensorC3Right = new Sole.SoleSensorData("C3-Right", RandomValue(AbsoluteRightCalPre), 0.0f, 8, 0.0f);
            Sole.SoleSensorData oSensorC4Right = new Sole.SoleSensorData("C4-Right", RandomValue(AbsoluteRightCalPre), 0.0f, 9, 0.0f);

            Sole.SoleSensorData oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", RandomValue(AbsoluteLeftMtkPre), 0.0f, 1, 0.0f);
            Sole.SoleSensorData oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", RandomValue(AbsoluteLeftMtkPre), 0.0f, 2, 0.0f);
            Sole.SoleSensorData oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", RandomValue(AbsoluteLeftMtkPre), 0.0f, 3, 0.0f);
            Sole.SoleSensorData oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", RandomValue(AbsoluteLeftMtkPre), 0.0f, 4, 0.0f);
            Sole.SoleSensorData oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", RandomValue(AbsoluteLeftMtkPre), 0.0f, 5, 0.0f);
            Sole.SoleSensorData oSensorC1Left = new Sole.SoleSensorData("C1-Left", RandomValue(AbsoluteLeftCalPre), 0.0f, 6, 0.0f);
            Sole.SoleSensorData oSensorC2Left = new Sole.SoleSensorData("C2-Left", RandomValue(AbsoluteLeftCalPre), 0.0f, 7, 0.0f);
            Sole.SoleSensorData oSensorC3Left = new Sole.SoleSensorData("C3-Left", RandomValue(AbsoluteLeftCalPre), 0.0f, 8, 0.0f);
            Sole.SoleSensorData oSensorC4Left = new Sole.SoleSensorData("C4-Left", RandomValue(AbsoluteLeftCalPre), 0.0f, 9, 0.0f);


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

            InsoleDataV1 = new Sole.SoleData(listSensor, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, "", "", "", "");
        }


        if (MyPressuresInputCallback != null)
        {
            MyPressuresInputCallback.OnAbsolutePressuresUpdated(AbsoluteLeftMtkPre, AbsoluteRightMtkPre, AbsoluteLeftCalPre, AbsoluteRightCalPre);
        }
    }
}



/// <summary>
/// partial class that collects pressures from the IEE insoles
/// </summary>
public partial class PressuresManager: ISoleDataCallback
{
    [Header("Sole Data Receiver that collects sensor data from IEE insoles")]
    public SoleDataController IeeSoleDataReceiver;
    [Header("Whether the smoothing of the normalized pressures is active or not")]
    public bool IeeInsoleSmoothEnabled = false;
    [Header("Collected sole data from the IEE insole")]
    public IeeSoleData leftIeeSoleData;
    public IeeSoleData rightIeeSoleData;

    /// <summary>
    /// this method will be called if the SoleDataEventMode in SoleDataController is set to BOTH
    /// which means the SoleDataController always send the sensor data of two sides of soles together
    /// </summary>
    /// <param name="leftSoleData"></param>
    /// <param name="rightSoleData"></param>
    public void OnBothIeeSolesUpdated(IeeSoleData leftSoleData, IeeSoleData rightSoleData)
    {
        leftIeeSoleData = leftSoleData;
        rightIeeSoleData = rightSoleData;


        if (leftIeeSoleData == null || rightIeeSoleData == null)
        {
            Debug.Log(this.gameObject.name + " leftIeeSoleData/rightIeeSoleData is null by OnBothIeeSolesUpdated ");
            return;
        }

        if (InGaitAnalysis)
        {
            Debug.Log("Gait analysis with IEE insole");
            return;
        }

        AbsoluteLeftMtkPre = getFootAreaPre(leftSoleData.met1Pre, leftSoleData.met3Pre, leftSoleData.met5Pre, leftSoleData.halluxPre, leftSoleData.toesPre);
        
        AbsoluteLeftCalPre = getFootAreaPre(leftSoleData.heelLPre, leftSoleData.heelRPre);

        AbsoluteRightMtkPre = getFootAreaPre(rightSoleData.met1Pre, rightSoleData.met3Pre, rightSoleData.met5Pre, rightSoleData.halluxPre, rightSoleData.toesPre);

        AbsoluteRightCalPre = getFootAreaPre(rightSoleData.heelLPre, rightSoleData.heelRPre);

        if (InCalibration)
        {
            if (MyPressuresInputCallback != null)
            {
                MyPressuresInputCallback.OnAbsolutePressuresUpdated(AbsoluteLeftMtkPre, AbsoluteRightMtkPre, AbsoluteLeftCalPre, AbsoluteRightCalPre);
            }
            return; // only send the absolute pressures in Calibration
        }

        NormalizedLeftMtkPre = SoleDataCalculator.CalculateAndScaleSensorValues(leftSoleData, FootRegion.LEFT_MTK, LeftMtkMaxPre, LeftMtkMinPre);
        NormalizedLeftCalPre = SoleDataCalculator.CalculateAndScaleSensorValues(leftSoleData, FootRegion.LEFT_HEEL, LeftHeelMaxPre, LeftHeelMinPre);

        NormalizedRightMtkPre = SoleDataCalculator.CalculateAndScaleSensorValues(rightSoleData, FootRegion.RIGHT_MTK, RightMtkMaxPre, RightMtkMinPre);
        NormalizedRightCalPre = SoleDataCalculator.CalculateAndScaleSensorValues(rightSoleData, FootRegion.RIGHT_HEEL, RightHeelMaxPre, RightHeelMinPre);

        //Debug.Log(TAG + "received a frame data from both IEE insole -> " + " leftMtk: " + NormalizedLeftMtkPre +
        //    " leftCal: " + NormalizedLeftCalPre +
        //    " rightMtk: " + NormalizedRightMtkPre +
        //    " rightCal: " + NormalizedRightCalPre);

        if (IeeInsoleSmoothEnabled)
        {
            SmoothPressure();
        }

        if (MyPressuresInputCallback != null)
        {
            MyPressuresInputCallback.OnNormalizedPressuresUpdated(NormalizedLeftMtkPre, NormalizedRightMtkPre, NormalizedLeftCalPre, NormalizedRightCalPre);
        }

        //Debug.Log("Absolute Pressures: leftMtkPre " + AbsoluteLeftMtkPre + " rightMtkPre " + AbsoluteRightMtkPre + " leftCalPre " + AbsoluteLeftCalPre + " rightCalPre " + AbsoluteRightCalPre);
        //Debug.Log("Normalized Pressures: leftMtkPre " + NormalizedLeftMtkPre + " rightMtkPre " + NormalizedRightMtkPre + " NormalizedLeftCalPre " + NormalizedLeftCalPre + " rightCalPre " + NormalizedRightCalPre);

    }


    /// <summary>
    /// this method will be called if the SoleDataEventMode in SoleDataController is set to SINGLE
    /// which means the SoleDataController sends the sensor data seperately, not two sides of soles together
    /// </summary>
    /// <param name="ieeSoleData"> the sensor data of one sole </param>
    public void OnIeeSoleUpdated(IeeSoleData ieeSoleData)
    {
        FootSide footSide = (FootSide)ieeSoleData.side;
        if (footSide == FootSide.LEFT)
        {
            leftIeeSoleData = ieeSoleData;

            if (leftIeeSoleData == null )
            {
                Debug.Log(this.gameObject.name + " leftIeeSoleData is null by OnBothIeeSolesUpdated ");
                return;
            }

            if (InGaitAnalysis)
            {
                Debug.Log("Gait analysis with IEE insole");
                return;
            }

            AbsoluteLeftMtkPre = getFootAreaPre(ieeSoleData.met1Pre, ieeSoleData.met3Pre, ieeSoleData.met5Pre, ieeSoleData.halluxPre, ieeSoleData.toesPre);
            AbsoluteLeftCalPre = getFootAreaPre(ieeSoleData.heelLPre, ieeSoleData.heelRPre);

            if (InCalibration)
            {
                if (MyPressuresInputCallback != null)
                {
                    MyPressuresInputCallback.OnAbsolutePressuresUpdated(AbsoluteLeftMtkPre, AbsoluteRightMtkPre, AbsoluteLeftCalPre, AbsoluteRightCalPre);
                }
                return; // only send the absolute pressures in Calibration
            }

            NormalizedLeftMtkPre = SoleDataCalculator.CalculateAndScaleSensorValues(ieeSoleData, FootRegion.LEFT_MTK, LeftMtkMaxPre, LeftMtkMinPre);
            NormalizedLeftCalPre = SoleDataCalculator.CalculateAndScaleSensorValues(ieeSoleData, FootRegion.LEFT_HEEL, LeftHeelMaxPre, LeftHeelMinPre);

            if (IeeInsoleSmoothEnabled)
            {
                SmoothPressure();
            }

            if (MyPressuresInputCallback != null)
            {
                MyPressuresInputCallback.OnNormalizedPressuresUpdated(NormalizedLeftMtkPre, NormalizedRightMtkPre, NormalizedLeftCalPre, NormalizedRightCalPre);
            }
        }
        else if (footSide == FootSide.RIGHT)
        {
            rightIeeSoleData = ieeSoleData;

            if (rightIeeSoleData == null)
            {
                Debug.Log(this.gameObject.name + " rightIeeSoleData is null by OnBothIeeSolesUpdated ");
                return;
            }

            if (InGaitAnalysis)
            {
                Debug.Log("Gait analysis with IEE insole");
                return;
            }

            AbsoluteRightMtkPre = getFootAreaPre(ieeSoleData.met1Pre, ieeSoleData.met3Pre, ieeSoleData.met5Pre, ieeSoleData.halluxPre, ieeSoleData.toesPre);

            AbsoluteRightCalPre = getFootAreaPre(ieeSoleData.heelLPre, ieeSoleData.heelRPre);

            if (InCalibration)
            {
                if (MyPressuresInputCallback != null)
                {
                    MyPressuresInputCallback.OnAbsolutePressuresUpdated(AbsoluteLeftMtkPre, AbsoluteRightMtkPre, AbsoluteLeftCalPre, AbsoluteRightCalPre);
                }
                return; // only send the absolute pressures in Calibration
            }

            NormalizedRightMtkPre = SoleDataCalculator.CalculateAndScaleSensorValues(ieeSoleData, FootRegion.RIGHT_MTK, RightMtkMaxPre, RightMtkMinPre);
            NormalizedRightCalPre = SoleDataCalculator.CalculateAndScaleSensorValues(ieeSoleData, FootRegion.RIGHT_HEEL, RightHeelMaxPre, RightHeelMinPre);

            if (IeeInsoleSmoothEnabled)
            {
                SmoothPressure();
            }

            if (MyPressuresInputCallback != null)
            {
                MyPressuresInputCallback.OnNormalizedPressuresUpdated(NormalizedLeftMtkPre, NormalizedRightMtkPre, NormalizedLeftCalPre, NormalizedRightCalPre);
            }
        }

        //Debug.Log("Absolute Pressures: leftMtkPre " + AbsoluteLeftMtkPre + " rightMtkPre " + AbsoluteRightMtkPre + " leftCalPre " + AbsoluteLeftCalPre + " rightCalPre " + AbsoluteRightCalPre);
        //Debug.Log("Normalized Pressures: leftMtkPre " + NormalizedLeftMtkPre + " rightMtkPre " + NormalizedRightMtkPre + " NormalizedLeftCalPre " + NormalizedLeftCalPre + " rightCalPre " + NormalizedRightCalPre);

    }

    private int getFootAreaPre(int pre1, int pre2, int pre3, int pre4, int pre5)
    {
        int max = pre1;
        if (pre2 < max)
        {
            max = pre2;
        }
        if (pre3 < max)
        {
            max = pre3;
        }
        if (pre4 < max)
        {
            max = pre4;
        }
        if (pre4 < max)
        {
            max = pre4;
        }
        return max;
    }

    private int getFootAreaPre(int pre1, int pre2, int pre3)
    {
        int max = pre1;
        if (pre2 < max)
        {
            max = pre2;
        }
        if (pre3 < max)
        {
            max = pre3;
        }
        return max;
    }
    private int getFootAreaPre(int pre1, int pre2)
    {
        int max = pre1;
        if (pre2 < max)
        {
            max = pre2;
        }
        return max;
    }
}

public enum PressuresInput
{
    KEYBOARD,
    THORSIS_INSOLE1,
    THORSIS_INSOLE2,
    IEE_INSOLE,
    TOUCH,
    CALIBRATION_SIMULATION
}

public interface IPressuresInputCallback
{
    void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre);
    void OnAbsolutePressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre);
}
