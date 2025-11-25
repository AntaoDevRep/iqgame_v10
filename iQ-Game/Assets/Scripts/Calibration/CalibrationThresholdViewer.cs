using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CalibrationThresholdViewer : MonoBehaviour
{
    public Text leftMtkPreRange;
    public Text leftCalPreRange;
    public Text rightMtkPreRange;
    public Text rightCalPreRange;
    public Image checkmark;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowThreshold(CalibrationDataSet calibrationDataSet, PressuresInput CurrentPressuresInput)
    {
        if ( calibrationDataSet == null )
        {
            Debug.LogError("calibrationDataSet is null in CalibrationThresholdViewer in " + SceneManager.GetActiveScene().name);
            return;
        }

        leftMtkPreRange.text = calibrationDataSet.leftMtkMinPre + " ~ " + calibrationDataSet.leftMtkMaxPre;
        leftCalPreRange.text = calibrationDataSet.leftHeelMinPre + " ~ " + calibrationDataSet.leftHeelMaxPre;

        rightMtkPreRange.text = calibrationDataSet.rightMtkMinPre + " ~ " + calibrationDataSet.rightMtkMaxPre;
        rightCalPreRange.text = calibrationDataSet.rightHeelMinPre + " ~ " + calibrationDataSet.rightHeelMaxPre;

        if ( CurrentPressuresInput == PressuresInput.IEE_INSOLE)
        {
            bool thresholdsAreOk = true;
            if (Mathf.Abs(calibrationDataSet.leftMtkMinPre - calibrationDataSet.leftMtkMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_FOREFOOT 
                && Mathf.Abs(calibrationDataSet.leftMtkMinPre - calibrationDataSet.leftMtkMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_IEE_INSOLE)
            {
                leftMtkPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                leftMtkPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.leftHeelMinPre - calibrationDataSet.leftHeelMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_HEEL
                && Mathf.Abs(calibrationDataSet.leftHeelMinPre - calibrationDataSet.leftHeelMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_IEE_INSOLE)
            {
                leftCalPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                leftCalPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.rightMtkMinPre - calibrationDataSet.rightMtkMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_FOREFOOT
                && Mathf.Abs(calibrationDataSet.rightMtkMinPre - calibrationDataSet.rightMtkMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_IEE_INSOLE)
            {
                rightMtkPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                rightMtkPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.rightHeelMinPre - calibrationDataSet.rightHeelMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_HEEL
                && Mathf.Abs(calibrationDataSet.rightHeelMinPre - calibrationDataSet.rightHeelMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_IEE_INSOLE)
            {
                rightCalPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                rightCalPreRange.color = Color.red;
            }

            checkmark.enabled = thresholdsAreOk;
        }
        else if (CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
        {

            bool thresholdsAreOk = true;
            if (Mathf.Abs(calibrationDataSet.leftMtkMinPre - calibrationDataSet.leftMtkMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_FOREFOOT
                && Mathf.Abs(calibrationDataSet.leftMtkMinPre - calibrationDataSet.leftMtkMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2)
            {
                leftMtkPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                leftMtkPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.leftHeelMinPre - calibrationDataSet.leftHeelMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_HEEL
                && Mathf.Abs(calibrationDataSet.leftHeelMinPre - calibrationDataSet.leftHeelMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2)
            {
                leftCalPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                leftCalPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.rightMtkMinPre - calibrationDataSet.rightMtkMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_FOREFOOT
                && Mathf.Abs(calibrationDataSet.rightMtkMinPre - calibrationDataSet.rightMtkMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2)
            {
                rightMtkPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                rightMtkPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.rightHeelMinPre - calibrationDataSet.rightHeelMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_HEEL
                && Mathf.Abs(calibrationDataSet.rightHeelMinPre - calibrationDataSet.rightHeelMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2)
            {
                rightCalPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                rightCalPreRange.color = Color.red;
            }

            checkmark.enabled = thresholdsAreOk;
        }
        else
        {

            bool thresholdsAreOk = true;
            if (Mathf.Abs(calibrationDataSet.leftMtkMinPre - calibrationDataSet.leftMtkMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_FOREFOOT
                && Mathf.Abs(calibrationDataSet.leftMtkMinPre - calibrationDataSet.leftMtkMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE)
            {
                leftMtkPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                leftMtkPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.leftHeelMinPre - calibrationDataSet.leftHeelMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_HEEL
                && Mathf.Abs(calibrationDataSet.leftHeelMinPre - calibrationDataSet.leftHeelMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE)
            {
                leftCalPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                leftCalPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.rightMtkMinPre - calibrationDataSet.rightMtkMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_FOREFOOT
                && Mathf.Abs(calibrationDataSet.rightMtkMinPre - calibrationDataSet.rightMtkMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE)
            {
                rightMtkPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                rightMtkPreRange.color = Color.red;
            }

            if (Mathf.Abs(calibrationDataSet.rightHeelMinPre - calibrationDataSet.rightHeelMaxPre) >= CalibrationDataSet.MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_HEEL
                && Mathf.Abs(calibrationDataSet.rightHeelMinPre - calibrationDataSet.rightHeelMaxPre) <= CalibrationDataSet.MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE)
            {
                rightCalPreRange.color = Color.black;
            }
            else
            {
                thresholdsAreOk = false;
                rightCalPreRange.color = Color.red;
            }

            checkmark.enabled = thresholdsAreOk;
        }
    }

}
