using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;
//using Newtonsoft.Json;

[Serializable]
public class CalibrationDataSet: IJsonInterface
{
    public const float BALANCE_PRESSURE_RANGE_THORSIS_INSOLE = 10.0f;
    public const float BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2 = 10.0f;
    public const float BALANCE_PRESSURE_RANGE_IEE_INSOLE = 1100.0f;

    //public const float MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE = 3.0f;
    public const float MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE = 6.0f;
    public const float MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_HEEL = 3.0f;
    public const float MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_FOREFOOT = 3.0f;
    public const float THORSIS_INSOLE_FOREFOOT_NULL_PRESSURE_LIMIT = 2.0f;
    public const float THORSIS_INSOLE_HEEL_NULL_PRESSURE_LIMIT = 2.0f;

    //public const float MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2 = 3.0f;
    public const float MAX_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2 = 6.0f;
    public const float MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_HEEL = 3.0f;
    public const float MIN_ACTIVE_PRESSURE_RANGE_THORSIS_INSOLE_V2_FOREFOOT = 3.0f;
    public const float THORSIS_INSOLE_V2_FOREFOOT_NULL_PRESSURE_LIMIT = 2.0f;
    public const float THORSIS_INSOLE_V2_HEEL_NULL_PRESSURE_LIMIT = 2.0f;

    //public const float MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE = 400.0f;
    public const float MAX_ACTIVE_PRESSURE_RANGE_IEE_INSOLE = 896.0f;
    public const float MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_HEEL = 500.0f;
    public const float MIN_ACTIVE_PRESSURE_RANGE_IEE_INSOLE_FOREFOOT = 500.0f;
    public const float IEE_INSOLE_FOREFOOT_NULL_PRESSURE_LIMIT = 3800.0f;
    public const float IEE_INSOLE_HEEL_NULL_PRESSURE_LIMIT = 3800.0f;


    public string sUserID { get; set; }
    public DateTime date { get; set; }
    public string firstInsoleID { get; set; }
    public string secondInsoleID { get; set; }
    public string firstInsoleMac { get; set; }
    public string secondInsoleMac { get; set; }
    //public float weight { get; set; }
    public float leftMtkMaxPre { get; set; }
    public float leftMtkMinPre { get; set; }
    public float leftHeelMaxPre { get; set; }
    public float leftHeelMinPre { get; set; }
    public float rightMtkMaxPre { get; set; }
    public float rightMtkMinPre { get; set; }
    public float rightHeelMaxPre { get; set; }
    public float rightHeelMinPre { get; set; }

    public float BothFeetStandPreDeviation { set; get; }
    public float SingleFoottStandPreDeviation { set; get; }
    private float leftFootStandingMeanPre;
    private float rightFootStandingMeanPre;

    private List<CalibrationFrameData1> allCalibrationThorsisSoleData;
    private List<CalibrationFrameData3> allCalibrationThorsisSoleDataV2;
    private List<CalibrationFrameData2> allCalibrationIeeSoleData;
    
    public CalibrationDataSet()
    {
        allCalibrationThorsisSoleData = new List<CalibrationFrameData1>();
        allCalibrationThorsisSoleDataV2 = new List<CalibrationFrameData3>();
        allCalibrationIeeSoleData = new List<CalibrationFrameData2>();
    }

    /// <summary>
    /// generate calibration thresolds according to proband personal info, i.e., age, gender, weight, height, shoesiz ...
    /// </summary>
    /// <param name="mUserdata"></param>
    /// <param name="firstSoleMac"></param>
    /// <param name="secondSoleMac"></param>
    public void SetThresholdsBasedOnPersonalInfo(Game.PlayerData mUserdata, string firstSoleMac, string secondSoleMac)
    {
        sUserID = mUserdata.ProbandId;
        firstInsoleMac = firstSoleMac;
        secondInsoleMac = secondSoleMac;

        if (mUserdata.Gender == "male" )
        {
            leftMtkMaxPre = 3450.0f;
            rightMtkMaxPre = 3450.0f;

            leftHeelMaxPre = 3300.0f;
            rightHeelMaxPre = 3300.0f;

            leftMtkMinPre = 4000.0f;
            leftHeelMinPre = 4000.0f;
            rightMtkMinPre = 4000.0f;
            rightHeelMinPre = 4000.0f;
        } else
        {
            leftMtkMaxPre = 3500.0f;
            rightMtkMaxPre = 3500.0f;

            leftHeelMaxPre = 3300.0f;
            rightHeelMaxPre = 3300.0f;

            leftMtkMinPre = 4000.0f;
            leftHeelMinPre = 4000.0f;
            rightMtkMinPre = 4000.0f;
            rightHeelMinPre = 4000.0f;
        }
        BothFeetStandPreDeviation = 0.08f;
        SingleFoottStandPreDeviation = 0.06f;
        leftFootStandingMeanPre = 3500;
        rightFootStandingMeanPre = 3500;
    }

    public String getThresholds()
    {
        return "Solen: (1) " + firstInsoleID + " (2) " + secondInsoleID + " Pressures thresholds: leftMtkPre " + leftMtkMinPre + " ~ " + leftMtkMaxPre
            + " leftCalPre " + leftHeelMinPre + " ~" + leftHeelMaxPre
            + "rightMtkPre " + rightMtkMinPre + " ~" + rightMtkMaxPre
             + " rightCalPre " + rightHeelMinPre + " ~" + rightHeelMaxPre;

    }

    public void SaveInsoleTestPreRecordings(float preLeftMtkMax, float preLeftMtkMin, float preLeftHeelMax, float preLeftHeelMin,
        float preRightMtkMax, float preRightMtkMin, float preRightHeelMax, float preRightHeelMin,
        List<CalibrationFrameData2> leftFootRecordings, List<CalibrationFrameData2> rightFootRecordings)
    {
        allCalibrationIeeSoleData = new List<CalibrationFrameData2>();
        allCalibrationIeeSoleData.AddRange(leftFootRecordings);
        allCalibrationIeeSoleData.AddRange(rightFootRecordings);

        leftMtkMinPre = preLeftMtkMin;
        leftHeelMinPre = preLeftHeelMin;
        rightMtkMinPre = preRightMtkMin;
        rightHeelMinPre = preRightHeelMin;

        leftMtkMaxPre = preLeftMtkMax;
        leftHeelMaxPre = preLeftHeelMax;
        rightMtkMaxPre = preRightMtkMax;
        rightHeelMaxPre = preRightHeelMax;
    }


    /// <summary>
    /// calculate the difference between the max. pressure of the left and right forefoot
    /// </summary>
    /// <returns>a value indicating the deviation: 1: no deviation; 0: largest deviation</returns>
    public float CalBetwFeetPresDeviation()
    {
        if (allCalibrationIeeSoleData==null|| allCalibrationIeeSoleData.Count == 0)
        {
            Debug.LogError("CalibrationDataSet: CalBetwFeetPresDeviation: allCalibrationIeeSoleData is null/empty");
        } else
        {
            float leftMtkMaxPres = 0.0f;
            float rightMtkMaxPres = 0.0f;
            float leftMtkMaxPresCount = 0;
            float rightMtkMaxPresCount = 0;

            for (int i=0; i < allCalibrationIeeSoleData.Count; i++)
            {
                if (allCalibrationIeeSoleData[i].calibration == CalibrationType.LEFT_FOREFOOT.ToString())
                {
                    leftMtkMaxPres += allCalibrationIeeSoleData[i].leftMtkPre;
                    leftMtkMaxPresCount += 1;
                } else if (allCalibrationIeeSoleData[i].calibration == CalibrationType.RIGHT_FOREFOOT.ToString())
                {
                    rightMtkMaxPres += allCalibrationIeeSoleData[i].rightMtkPre;
                    rightMtkMaxPresCount += 1;
                }
            }
            Debug.Log("CalibrationDataSet: CalBetwFeetPresDeviation: " + leftMtkMaxPresCount + " frames with the right forefoot overall pressures=" + leftMtkMaxPres);
            Debug.Log("CalibrationDataSet: CalBetwFeetPresDeviation: " + rightMtkMaxPresCount + " frames with the right forefoot overall pressures=" + rightMtkMaxPres);
            float dev = Mathf.Abs(leftMtkMaxPres / leftMtkMaxPresCount - rightMtkMaxPres / rightMtkMaxPresCount);
            if (dev > 1000.0f)
            {
                return 0.0f;
            } else
            {
                return 1.0f - dev / 1000.0f;
            }
        }
        return 0.0f;
    }


    /// <summary>
    /// method to calculate the measured pressure deviation between left and right Thorsis Insole 
    /// during the calibration step 6: balance standing
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveBothFeetStandPreDeviation(List<CalibrationFrameData1> frameRecords)
    {
        if ( frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float leftMtkPreMax = frameRecords[startIndex].leftMtkPre;
        float rightMtkPreMax = frameRecords[startIndex].rightMtkPre;
        float leftCalPreMax = frameRecords[startIndex].leftCalPre;
        float rightCalPreMax = frameRecords[startIndex].rightCalPre;

        float leftMtkPreMin = frameRecords[startIndex].leftMtkPre;
        float rightMtkPreMin = frameRecords[startIndex].rightMtkPre;
        float leftCalPreMin = frameRecords[startIndex].leftCalPre;
        float rightCalPreMin = frameRecords[startIndex].rightCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData1 frameData1 = frameRecords[i];

            if (frameData1.leftMtkPre > leftMtkPreMax)
            {
                leftMtkPreMax = frameData1.leftMtkPre;
            }

            if (frameData1.leftMtkPre < leftMtkPreMin)
            {
                leftMtkPreMin = frameData1.leftMtkPre;
            }

            if (frameData1.leftCalPre > leftCalPreMax)
            {
                leftCalPreMax = frameData1.leftCalPre;
            }

            if (frameData1.leftCalPre < leftCalPreMin)
            {
                leftCalPreMin = frameData1.leftCalPre;
            }



            if (frameData1.rightMtkPre > rightMtkPreMax)
            {
                rightMtkPreMax = frameData1.rightMtkPre;
            }

            if (frameData1.rightMtkPre < rightMtkPreMin)
            {
                rightMtkPreMin = frameData1.rightMtkPre;
            }



            if (frameData1.rightCalPre > rightCalPreMax)
            {
                rightCalPreMax = frameData1.rightCalPre;
            }

            if (frameData1.rightCalPre < rightCalPreMin)
            {
                rightCalPreMin = frameData1.rightCalPre;
            }

        }


        float rightMtkPreChangePercent = getPreChangeRate(rightMtkPreMin, rightMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        float rightCalPreChangePercent = getPreChangeRate(rightCalPreMin, rightCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        float leftMtkPreChangePercent = getPreChangeRate(leftMtkPreMin, leftMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        float leftCalPreChangePercent = getPreChangeRate(leftCalPreMin, leftCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        this.BothFeetStandPreDeviation = (leftMtkPreChangePercent + leftCalPreChangePercent + rightMtkPreChangePercent + rightCalPreChangePercent) / 4.0f;
    }

    /// <summary>
    /// method to calculate the mean pressure of the right Thorsis Insole  
    /// during the calibration step 7: standing only on the right foot
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveRightFeetStandingPre(List<CalibrationFrameData1> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float rightMtkPreMax = frameRecords[startIndex].rightMtkPre;
        float rightCalPreMax = frameRecords[startIndex].rightCalPre;

        float rightMtkPreMin = frameRecords[startIndex].rightMtkPre;
        float rightCalPreMin = frameRecords[startIndex].rightCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData1 frameData1 = frameRecords[i];

            if (frameData1.rightMtkPre > rightMtkPreMax)
            {
                rightMtkPreMax = frameData1.rightMtkPre;
            }

            if (frameData1.rightMtkPre < rightMtkPreMin)
            {
                rightMtkPreMin = frameData1.rightMtkPre;
            }


            if (frameData1.rightCalPre > rightCalPreMax)
            {
                rightCalPreMax = frameData1.rightCalPre;
            }

            if (frameData1.rightCalPre < rightCalPreMin)
            {
                rightCalPreMin = frameData1.rightCalPre;
            }

        }

        float rightMtkPreChangePercent = getPreChangeRate(rightMtkPreMin, rightMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        float rightCalPreChangePercent = getPreChangeRate(rightCalPreMin, rightCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        this.rightFootStandingMeanPre = (rightMtkPreChangePercent + rightCalPreChangePercent) / 2.0f;
    }

    /// <summary>
    /// method to calculate the mean pressure of the left Thorsis Insole  
    /// during the calibration step 8: standing only on the left foot
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveLeftFeetStandingPre(List<CalibrationFrameData1> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float leftMtkPreMax = frameRecords[startIndex].leftMtkPre;
        float leftCalPreMax = frameRecords[startIndex].leftCalPre;

        float leftMtkPreMin = frameRecords[startIndex].leftMtkPre;
        float leftCalPreMin = frameRecords[startIndex].leftCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData1 frameData1 = frameRecords[i];

            if (frameData1.leftMtkPre > leftMtkPreMax)
            {
                leftMtkPreMax = frameData1.leftMtkPre;
            }

            if (frameData1.leftMtkPre < leftMtkPreMin)
            {
                leftMtkPreMin = frameData1.leftMtkPre;
            }

            if (frameData1.leftCalPre > leftCalPreMax)
            {
                leftCalPreMax = frameData1.leftCalPre;
            }

            if (frameData1.leftCalPre < leftCalPreMin)
            {
                leftCalPreMin = frameData1.leftCalPre;
            }
        }



        float leftMtkPreChangePercent = getPreChangeRate(leftMtkPreMin, leftMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        float leftCalPreChangePercent = getPreChangeRate(leftCalPreMin, leftCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE);
        this.leftFootStandingMeanPre = (leftMtkPreChangePercent + leftCalPreChangePercent) / 2.0f;
    }

    /// <summary>
    /// method to calculate the measured pressure deviation between left and right Thorsis Insole 
    /// during the calibration step 7&8: single foot standing</summary>
    public void CalculateSingleFoottStandPreDeviation()
    {
        this.SingleFoottStandPreDeviation = (this.leftFootStandingMeanPre + this.rightFootStandingMeanPre) / 2.0f;
    }

    /// <summary>
    /// method to calculate the measured pressure deviation between left and right IEE Insole 
    /// during the calibration step 6: balance standing
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveBothFeetStandPreDeviation(List<CalibrationFrameData2> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float leftMtkPreMax = frameRecords[startIndex].leftMtkPre;
        float rightMtkPreMax = frameRecords[startIndex].rightMtkPre;
        float leftCalPreMax = frameRecords[startIndex].leftCalPre;
        float rightCalPreMax = frameRecords[startIndex].rightCalPre;

        float leftMtkPreMin = frameRecords[startIndex].leftMtkPre;
        float rightMtkPreMin = frameRecords[startIndex].rightMtkPre;
        float leftCalPreMin = frameRecords[startIndex].leftCalPre;
        float rightCalPreMin = frameRecords[startIndex].rightCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData2 frameData1 = frameRecords[i];

            if (frameData1.leftMtkPre > leftMtkPreMax)
            {
                leftMtkPreMax = frameData1.leftMtkPre;
            }

            if (frameData1.leftMtkPre < leftMtkPreMin)
            {
                leftMtkPreMin = frameData1.leftMtkPre;
            }

            if (frameData1.leftCalPre > leftCalPreMax)
            {
                leftCalPreMax = frameData1.leftCalPre;
            }

            if (frameData1.leftCalPre < leftCalPreMin)
            {
                leftCalPreMin = frameData1.leftCalPre;
            }

            if (frameData1.rightMtkPre > rightMtkPreMax)
            {
                rightMtkPreMax = frameData1.rightMtkPre;
            }

            if (frameData1.rightMtkPre < rightMtkPreMin)
            {
                rightMtkPreMin = frameData1.rightMtkPre;
            }

            if (frameData1.rightCalPre > rightCalPreMax)
            {
                rightCalPreMax = frameData1.rightCalPre;
            }

            if (frameData1.rightCalPre < rightCalPreMin)
            {
                rightCalPreMin = frameData1.rightCalPre;
            }
        }

        float rightMtkPreChangePercent = getPreChangeRate(rightMtkPreMin, rightMtkPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        float rightCalPreChangePercent = getPreChangeRate(rightCalPreMin, rightCalPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        float leftMtkPreChangePercent = getPreChangeRate(leftMtkPreMin, leftMtkPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        float leftCalPreChangePercent = getPreChangeRate(leftCalPreMin, leftCalPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        this.BothFeetStandPreDeviation = (leftMtkPreChangePercent + leftCalPreChangePercent + rightMtkPreChangePercent + rightCalPreChangePercent) / 4.0f;
    }

    /// <summary>
    /// method to calculate the mean pressure of the right IEE Insole  
    /// during the calibration step 7: standing only on the right foot
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveRightFeetStandingPre(List<CalibrationFrameData2> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveRightFeetStandingPre startIndex " + startIndex);

        float rightMtkPreMax = frameRecords[startIndex].rightMtkPre;
        float rightCalPreMax = frameRecords[startIndex].rightCalPre;

        float rightMtkPreMin = frameRecords[startIndex].rightMtkPre;
        float rightCalPreMin = frameRecords[startIndex].rightCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData2 frameData1 = frameRecords[i];

            if (frameData1.rightMtkPre > rightMtkPreMax)
            {
                rightMtkPreMax = frameData1.rightMtkPre;
            }

            if (frameData1.rightMtkPre < rightMtkPreMin)
            {
                rightMtkPreMin = frameData1.rightMtkPre;
            }

            if (frameData1.rightCalPre > rightCalPreMax)
            {
                rightCalPreMax = frameData1.rightCalPre;
            }

            if (frameData1.rightCalPre < rightCalPreMin)
            {
                rightCalPreMin = frameData1.rightCalPre;
            }
        }


        float rightMtkPreChangePercent = getPreChangeRate(rightMtkPreMin, rightMtkPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        float rightCalPreChangePercent = getPreChangeRate(rightCalPreMin, rightCalPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        this.rightFootStandingMeanPre = (rightMtkPreChangePercent + rightCalPreChangePercent) / 2.0f;
    }

    /// <summary>
    /// method to calculate the mean pressure of the left IEE Insole  
    /// during the calibration step 8: standing only on the left foot
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveLeftFeetStandingPre(List<CalibrationFrameData2> frameRecords)
    {

        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float leftMtkPreMax = frameRecords[startIndex].leftMtkPre;
        float leftCalPreMax = frameRecords[startIndex].leftCalPre;

        float leftMtkPreMin = frameRecords[startIndex].leftMtkPre;
        float leftCalPreMin = frameRecords[startIndex].leftCalPre;

        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData2 frameData1 = frameRecords[i];

            if (frameData1.leftMtkPre > leftMtkPreMax)
            {
                leftMtkPreMax = frameData1.leftMtkPre;
            }

            if (frameData1.leftMtkPre < leftMtkPreMin)
            {
                leftMtkPreMin = frameData1.leftMtkPre;
            }

            if (frameData1.leftCalPre > leftCalPreMax)
            {
                leftCalPreMax = frameData1.leftCalPre;
            }

            if (frameData1.leftCalPre < leftCalPreMin)
            {
                leftCalPreMin = frameData1.leftCalPre;
            }
        }

        float leftMtkPreChangePercent = getPreChangeRate(leftMtkPreMin, leftMtkPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        float leftCalPreChangePercent = getPreChangeRate(leftCalPreMin, leftCalPreMax, BALANCE_PRESSURE_RANGE_IEE_INSOLE);
        this.leftFootStandingMeanPre = (leftMtkPreChangePercent + leftCalPreChangePercent) / 2.0f;
    }

    /// <summary>
    /// method to calculate the measured pressure deviation between left and right Thorsis Insole V2 
    /// during the calibration step 6: balance standing
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveBothFeetStandPreDeviation(List<CalibrationFrameData3> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float leftMtkPreMax = frameRecords[startIndex].leftMtkPre;
        float rightMtkPreMax = frameRecords[startIndex].rightMtkPre;
        float leftCalPreMax = frameRecords[startIndex].leftCalPre;
        float rightCalPreMax = frameRecords[startIndex].rightCalPre;

        float leftMtkPreMin = frameRecords[startIndex].leftMtkPre;
        float rightMtkPreMin = frameRecords[startIndex].rightMtkPre;
        float leftCalPreMin = frameRecords[startIndex].leftCalPre;
        float rightCalPreMin = frameRecords[startIndex].rightCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData3 frameData1 = frameRecords[i];

            if (frameData1.leftMtkPre > leftMtkPreMax)
            {
                leftMtkPreMax = frameData1.leftMtkPre;
            }

            if (frameData1.leftMtkPre < leftMtkPreMin)
            {
                leftMtkPreMin = frameData1.leftMtkPre;
            }

            if (frameData1.leftCalPre > leftCalPreMax)
            {
                leftCalPreMax = frameData1.leftCalPre;
            }

            if (frameData1.leftCalPre < leftCalPreMin)
            {
                leftCalPreMin = frameData1.leftCalPre;
            }



            if (frameData1.rightMtkPre > rightMtkPreMax)
            {
                rightMtkPreMax = frameData1.rightMtkPre;
            }

            if (frameData1.rightMtkPre < rightMtkPreMin)
            {
                rightMtkPreMin = frameData1.rightMtkPre;
            }



            if (frameData1.rightCalPre > rightCalPreMax)
            {
                rightCalPreMax = frameData1.rightCalPre;
            }

            if (frameData1.rightCalPre < rightCalPreMin)
            {
                rightCalPreMin = frameData1.rightCalPre;
            }

        }


        float rightMtkPreChangePercent = getPreChangeRate(rightMtkPreMin, rightMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        float rightCalPreChangePercent = getPreChangeRate(rightCalPreMin, rightCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        float leftMtkPreChangePercent = getPreChangeRate(leftMtkPreMin, leftMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        float leftCalPreChangePercent = getPreChangeRate(leftCalPreMin, leftCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        this.BothFeetStandPreDeviation = (leftMtkPreChangePercent + leftCalPreChangePercent + rightMtkPreChangePercent + rightCalPreChangePercent)/4.0f;
        
    }

    /// <summary>
    /// method to calculate the mean pressure of the right Thorsis Insole  V2 
    /// during the calibration step 7: standing only on the right foot
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveRightFeetStandingPre(List<CalibrationFrameData3> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float rightMtkPreMax = frameRecords[startIndex].rightMtkPre;
        float rightCalPreMax = frameRecords[startIndex].rightCalPre;

        float rightMtkPreMin = frameRecords[startIndex].rightMtkPre;
        float rightCalPreMin = frameRecords[startIndex].rightCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData3 frameData1 = frameRecords[i];

            if (frameData1.rightMtkPre > rightMtkPreMax)
            {
                rightMtkPreMax = frameData1.rightMtkPre;
            }

            if (frameData1.rightMtkPre < rightMtkPreMin)
            {
                rightMtkPreMin = frameData1.rightMtkPre;
            }


            if (frameData1.rightCalPre > rightCalPreMax)
            {
                rightCalPreMax = frameData1.rightCalPre;
            }

            if (frameData1.rightCalPre < rightCalPreMin)
            {
                rightCalPreMin = frameData1.rightCalPre;
            }

        }

        float rightMtkPreChangePercent = getPreChangeRate(rightMtkPreMin, rightMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        float rightCalPreChangePercent = getPreChangeRate(rightCalPreMin, rightCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        this.rightFootStandingMeanPre = (rightMtkPreChangePercent + rightCalPreChangePercent) / 2.0f;
       
    }

    /// <summary>
    /// method to calculate the mean pressure of the left Thorsis Insole  V2 
    /// during the calibration step 8: standing only on the left foot
    /// </summary>
    /// <param name="frameRecords">recorded frame data</param>
    public void SaveLeftFeetStandingPre(List<CalibrationFrameData3> frameRecords)
    {
        if (frameRecords == null || frameRecords.Count <= 0)
        {
            Debug.LogError("Calibration Error: invalid frame records of the Thorsis insoles ");
            return;
        }

        // calculate the max, min and mean values of the pressure array
        int startIndex = (int)frameRecords.Count / 3;
        Debug.Log("CalibrationDataSet SaveBothFeetStandPreDeviation startIndex " + startIndex);

        float leftMtkPreMax = frameRecords[startIndex].leftMtkPre;
        float leftCalPreMax = frameRecords[startIndex].leftCalPre;

        float leftMtkPreMin = frameRecords[startIndex].leftMtkPre;
        float leftCalPreMin = frameRecords[startIndex].leftCalPre;


        for (int i = startIndex; i < frameRecords.Count; i++)
        {
            CalibrationFrameData3 frameData1 = frameRecords[i];

            if (frameData1.leftMtkPre > leftMtkPreMax)
            {
                leftMtkPreMax = frameData1.leftMtkPre;
            }

            if (frameData1.leftMtkPre < leftMtkPreMin)
            {
                leftMtkPreMin = frameData1.leftMtkPre;
            }

            if (frameData1.leftCalPre > leftCalPreMax)
            {
                leftCalPreMax = frameData1.leftCalPre;
            }

            if (frameData1.leftCalPre < leftCalPreMin)
            {
                leftCalPreMin = frameData1.leftCalPre;
            }
        }

       

        float leftMtkPreChangePercent = getPreChangeRate(leftMtkPreMin, leftMtkPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        float leftCalPreChangePercent = getPreChangeRate(leftCalPreMin, leftCalPreMax, BALANCE_PRESSURE_RANGE_THORSIS_INSOLE_V2);
        this.leftFootStandingMeanPre = ( leftMtkPreChangePercent + leftCalPreChangePercent ) / 2.0f;
    }

    /// <summary>
    /// calculate the change range of the perssure values comparing to the max range of different insoles
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// <param name="maxRange"></param>
    /// <returns></returns>
    private float getPreChangeRate(float min, float max, float maxRange)
    {
        float rate = Mathf.Abs(max - min) / maxRange;
        Debug.Log("CalibrationDataSet getPreChangeRate min " + min + " max " + max + " maxRange " + maxRange + " rate " + rate);
        if (rate > 1.0f)
        {
            return 1.0f;
        }
        return rate;
    }


    ///**
    // * Update the data set according to different calibration steps
    // */
    //public void updateCalibrationDataSet(float timeFrame, Game.PlayerData userData, CalibrationType calType, float weight, Sole.SoleData soleData)
    //{
    //    // allCalibrationData.Add(new CalibrationFrameData(timeFrame, userData, calType, weight, soleData));
    //    switch (calType)
    //    {
    //        case CalibrationType.BALANCE_SITTING:
    //            sittingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.RIGHT_FOREFOOT:
    //            rightForefootPressingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.RIGHT_HEEL:
    //            rightHeelPressingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.LEFT_FOREFOOT:
    //            leftForefootPressingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.LEFT_HEEL:
    //            leftHeelPressingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.BALANCE_STANDING:
    //            standingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.RIGHT_FOOT_STANDING:
    //            rightStandingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.LEFT_FOOT_STANDING:
    //            leftStandingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        case CalibrationType.WALKING:
    //            walkingCalibrationData.Add(new CalibrationFrameData1(timeFrame, userData, calType, weight, soleData));
    //            break;
    //        default:
    //            //Debug.Log("Wrong type of calibration data!");
    //            break;
    //    }
    //}

    /**
     * provide calibrated threshold according to different requirements
     */
    //public float getCalibratedThreshold(CalibratedThresholdTypes requiredThresholdType)
    //{
    //    float threshold = 0.0f;
    //    float sum = 0.0f;
    //    float max = 0.0f;
    //    float min = 0.0f;

    //    //min. threshold during sitting calibration step
    //    if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_RIGHT_FOREFOOT_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in sittingCalibrationData)
    //        {
    //            sum += frameData.rightMtkPre;
    //        }
    //        threshold = sum / sittingCalibrationData.Count;
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_RIGHT_HEEL_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in sittingCalibrationData)
    //        {
    //            sum += frameData.rightCalPre;
    //        }
    //        threshold = sum / sittingCalibrationData.Count;
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_LEFT_FOREFOOT_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in sittingCalibrationData)
    //        {
    //            sum += frameData.leftMtkPre;
    //        }
    //        threshold = sum / sittingCalibrationData.Count;
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_LEFT_HEEL_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in sittingCalibrationData)
    //        {
    //            sum += frameData.leftCalPre;
    //        }
    //        threshold = sum / sittingCalibrationData.Count;
    //    }

    //    //max. threshold during pressing on foot region step
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_RIGHT_FOREFOOT_MAX))
    //    {
    //        //max = 0.0f;
    //        //foreach (CalibrationFrameData frameData in rightForefootPressingCalibrationData)
    //        //{
    //        //    if (max < frameData.DruckMtkRechts)
    //        //    {
    //        //        max = frameData.DruckMtkRechts;
    //        //    }
    //        //}
    //        //threshold = max;
    //        threshold = ArrayCalculator.GetHalfMean(rightForefootPressingCalibrationData, FootRegion.RIGHT_MTK);

    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_RIGHT_HEEL_MAX))
    //    {
    //        //max = 0.0f;
    //        //foreach (CalibrationFrameData frameData in rightHeelPressingCalibrationData)
    //        //{
    //        //    if (max < frameData.DruckCalRechts)
    //        //    {
    //        //        max = frameData.DruckCalRechts;
    //        //    }
    //        //}
    //        //threshold = max;
    //        threshold = ArrayCalculator.GetHalfMean(rightHeelPressingCalibrationData, FootRegion.RIGHT_HEEL);
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_LEFT_FOREFOOT_MAX))
    //    {
    //        //max = 0.0f;
    //        //foreach (CalibrationFrameData frameData in leftForefootPressingCalibrationData)
    //        //{
    //        //    if (max < frameData.DruckMtkLinks)
    //        //    {
    //        //        max = frameData.DruckMtkLinks;
    //        //    }
    //        //}
    //        //threshold = max;
    //        threshold = ArrayCalculator.GetHalfMean(leftForefootPressingCalibrationData, FootRegion.LEFT_MTK);
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.SITTING_LEFT_HEEL_MAX))
    //    {
    //        //max = 0.0f;
    //        //foreach (CalibrationFrameData frameData in leftHeelPressingCalibrationData)
    //        //{
    //        //    if (max < frameData.DruckCalLinks)
    //        //    {
    //        //        max = frameData.DruckCalLinks;
    //        //    }
    //        //}
    //        //threshold = max;
    //        threshold = ArrayCalculator.GetHalfMean(leftHeelPressingCalibrationData, FootRegion.LEFT_HEEL);
    //    }

    //    //min. threshold during standing calibration peroid
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.STANDING_RIGHT_FOREFOOT_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in standingCalibrationData)
    //        {
    //            sum += frameData.rightMtkPre;
    //        }
    //        threshold = sum / standingCalibrationData.Count;
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.STANDING_RIGHT_HEEL_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in standingCalibrationData)
    //        {
    //            sum += frameData.rightCalPre;
    //        }
    //        threshold = sum / standingCalibrationData.Count;
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.STANDING_LEFT_FOREFOOT_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in standingCalibrationData)
    //        {
    //            sum += frameData.leftMtkPre;
    //        }
    //        threshold = sum / standingCalibrationData.Count;
    //    }
    //    else if (requiredThresholdType.Equals(CalibratedThresholdTypes.STANDING_LEFT_HEEL_MIN))
    //    {
    //        sum = 0.0f;
    //        foreach (CalibrationFrameData1 frameData in standingCalibrationData)
    //        {
    //            sum += frameData.leftCalPre;
    //        }
    //        threshold = sum / standingCalibrationData.Count;
    //    }
    //    else
    //    {
    //        //Debug.LogError("no such methods, please add on this function!");
    //    }

    //    return threshold;
    //}

    private string testDataFolder;
    private string testDataId;
    private PressuresInput inputType;
    public void save(string savedFolder, string testId, PressuresInput input)
    {
        try
        {
            testDataFolder = savedFolder;
            testDataId = testId;
            inputType = input;
            Thread saveCalibrationDataThread = new Thread(run);
            saveCalibrationDataThread.Start();

        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    void run()
    {
        saveCalibrationFrameDataList(false);
        saveCalibrationDataInJson();
    }




    void saveCalibrationFrameDataList( bool append)
    {
        if (inputType == PressuresInput.IEE_INSOLE)
        {
            if (allCalibrationIeeSoleData == null)
            {
                Debug.LogError("allCalibrationIeeSoleData is null!");
            }
            else if (allCalibrationIeeSoleData.Count <= 0)
            {
                Debug.LogError("allCalibrationIeeSoleData contains zero data!");
            }
            else
            {
                System.Text.StringBuilder sb = new StringBuilder();
                int index = 0;
                if (!append)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in allCalibrationIeeSoleData[0].GetType().GetProperties())
                    {
                        sb.Append(info.Name);
                        index++;
                        if (index < allCalibrationIeeSoleData[0].GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == allCalibrationIeeSoleData[0].GetType().GetProperties().Length)
                        {
                            sb.AppendLine();
                        }
                    }
                    index = 0;
                    foreach (CalibrationFrameData2 frameData in allCalibrationIeeSoleData)
                    {
                        index = 0;
                        foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                        {
                            object value = info.GetValue(frameData, null);
                            sb.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && allCalibrationIeeSoleData.IndexOf(frameData) < allCalibrationIeeSoleData.Count - 1)
                            {
                                sb.AppendLine();
                            }
                        }
                    }
                }
                else
                {
                    index = 0;
                    foreach (CalibrationFrameData2 frameData in allCalibrationIeeSoleData)
                    {
                        index = 0;
                        foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                        {
                            object value = info.GetValue(frameData, null);
                            sb.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && allCalibrationIeeSoleData.IndexOf(frameData) < allCalibrationIeeSoleData.Count - 1)
                            {
                                sb.AppendLine();
                            }
                        }
                    }
                }
                //then save data to file
                Csv_IO.Save<String>(testDataFolder + Const.CALIBRATIONSFILENAME + Const.CSVFILE, sb.ToString());
            }
        }
        else if (inputType == PressuresInput.THORSIS_INSOLE2)
        {
            if (allCalibrationThorsisSoleDataV2 == null)
            {
                Debug.LogError("allCalibrationThorsisSoleDataV2 is null!");
            }
            else if (allCalibrationThorsisSoleDataV2.Count <= 0)
            {
                Debug.LogError("allCalibrationThorsisSoleDataV2 contains zero data!");
            }
            else
            {
                System.Text.StringBuilder sb = new StringBuilder();
                int index = 0;
                if (!append)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in allCalibrationThorsisSoleDataV2[0].GetType().GetProperties())
                    {
                        sb.Append(info.Name);
                        index++;
                        if (index < allCalibrationThorsisSoleDataV2[0].GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == allCalibrationThorsisSoleDataV2[0].GetType().GetProperties().Length)
                        {
                            sb.AppendLine();
                        }
                    }
                    index = 0;
                    foreach (CalibrationFrameData3 frameData in allCalibrationThorsisSoleDataV2)
                    {
                        index = 0;
                        foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                        {
                            object value = info.GetValue(frameData, null);
                            sb.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && allCalibrationThorsisSoleDataV2.IndexOf(frameData) < allCalibrationThorsisSoleDataV2.Count - 1)
                            {
                                sb.AppendLine();
                            }
                        }
                    }
                }
                else
                {
                    index = 0;
                    foreach (CalibrationFrameData3 frameData in allCalibrationThorsisSoleDataV2)
                    {
                        index = 0;
                        foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                        {
                            object value = info.GetValue(frameData, null);
                            sb.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && allCalibrationThorsisSoleDataV2.IndexOf(frameData) < allCalibrationThorsisSoleDataV2.Count - 1)
                            {
                                sb.AppendLine();
                            }
                        }
                    }
                }
                //then save data to file
                Csv_IO.Save<String>(testDataFolder + Const.CALIBRATIONSFILENAME + Const.CSVFILE, sb.ToString());
            }

        }
        else
        {
            if (allCalibrationThorsisSoleData == null)
            {
                Debug.LogError("allCalibrationThorsisSoleData is null!");
            }
            else if (allCalibrationThorsisSoleData.Count <= 0)
            {
                Debug.LogError("allCalibrationThorsisSoleData contains zero data!");
            }
            else
            {
                System.Text.StringBuilder sb = new StringBuilder();
                int index = 0;
                if (!append)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in allCalibrationThorsisSoleData[0].GetType().GetProperties())
                    {
                        sb.Append(info.Name);
                        index++;
                        if (index < allCalibrationThorsisSoleData[0].GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == allCalibrationThorsisSoleData[0].GetType().GetProperties().Length)
                        {
                            sb.AppendLine();
                        }
                    }
                    index = 0;
                    foreach (CalibrationFrameData1 frameData in allCalibrationThorsisSoleData)
                    {
                        index = 0;
                        foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                        {
                            object value = info.GetValue(frameData, null);
                            sb.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && allCalibrationThorsisSoleData.IndexOf(frameData) < allCalibrationThorsisSoleData.Count - 1)
                            {
                                sb.AppendLine();
                            }
                        }
                    }
                }
                else
                {
                    index = 0;
                    foreach (CalibrationFrameData1 frameData in allCalibrationThorsisSoleData)
                    {
                        index = 0;
                        foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                        {
                            object value = info.GetValue(frameData, null);
                            sb.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && allCalibrationThorsisSoleData.IndexOf(frameData) < allCalibrationThorsisSoleData.Count - 1)
                            {
                                sb.AppendLine();
                            }
                        }
                    }
                }
                //then save data to file
                Csv_IO.Save<String>(testDataFolder + Const.CALIBRATIONSFILENAME + Const.CSVFILE, sb.ToString());
            }

        }

    }

    void saveCalibrationDataInJson()
    {
        //then save data to file
        JsonIO.save(testDataFolder + Const.CALIBRATIONSFILENAME + Const.TXTFILE, this.ToJsonString());

        //ResultData resultData = new ResultData();
        //resultData.calibrationDataSet = this;
        //resultData.testProtocol = new TestProtocol("playerId", "testTime", "sole1", "sole2", "mac1", "mac2", "version", "tutorial", "path");
        //Csv_IO.Save<String>(testDataFolder + fileName, resultData.ToJsonString());

    }

    public void saveCalibrationDataToXml(string userID, float w, string insole_id_1, string insole_id_2, string insole_mac_1, string insole_mac_2, float leftMtkMin, float leftCalMin, float rightMtkMin, float rightCalMin, float leftMtkMax, float leftCalMax, float rightMtkMax, float rightCalMax)
    {
        this.sUserID = userID;
        this.date = System.DateTime.Now;
        this.leftMtkMinPre = leftMtkMin;
        this.rightMtkMinPre = rightMtkMin;
        this.leftHeelMinPre = leftCalMin;
        this.rightHeelMinPre = rightCalMin;

        this.leftMtkMaxPre = leftMtkMax;
        this.rightMtkMaxPre = rightMtkMax;
        this.leftHeelMaxPre = leftCalMax;
        this.rightHeelMaxPre = rightCalMax;

        this.firstInsoleID = insole_id_1;
        this.secondInsoleID = insole_id_2;

        this.firstInsoleMac = insole_mac_1;
        this.secondInsoleMac = insole_mac_2;

        var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserCalibrationData");
        System.DateTime date = System.DateTime.Now;
        string fileName = "/" + userID + ".xml";
        XmlIO.Save<CalibrationDataSet>(path1 + fileName, this);
    }

    //public bool isCalibrationOk()
    //{
    //    float pr_lf = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_FOREFOOT_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_FOREFOOT_MIN);
    //    float pr_lb = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_HEEL_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_HEEL_MIN);
    //    float pr_rf = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_FOREFOOT_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_FOREFOOT_MIN);
    //    float pr_rb = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_HEEL_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_HEEL_MIN);

    //    // the calibration values will only be checked here, not saved yet...

    //    return pr_lf > MIN_ACTIVE_PRESSURE_RANGE && 
    //        pr_lb > MIN_ACTIVE_PRESSURE_RANGE &&
    //        pr_rf > MIN_ACTIVE_PRESSURE_RANGE &&
    //        pr_rb > MIN_ACTIVE_PRESSURE_RANGE;
    //}


    //public bool isCalibrationStepOk(CalibrationType type)
    //{
    //    switch (type)
    //    {
    //        //For the following four cases, the active pressure range needs to be checked...
    //        case CalibrationType.LEFT_FOREFOOT:
    //            float pr_lf = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_FOREFOOT_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_FOREFOOT_MIN);
    //            return pr_lf > MIN_ACTIVE_PRESSURE_RANGE;
    //        case CalibrationType.LEFT_HEEL:
    //            float pr_lb = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_HEEL_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_LEFT_HEEL_MIN);
    //            return pr_lb > MIN_ACTIVE_PRESSURE_RANGE;
    //        case CalibrationType.RIGHT_FOREFOOT:
    //            float pr_rf = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_FOREFOOT_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_FOREFOOT_MIN);
    //            return pr_rf > MIN_ACTIVE_PRESSURE_RANGE;
    //        case CalibrationType.RIGHT_HEEL:
    //            float pr_rb = getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_HEEL_MAX) - getCalibratedThreshold(CalibratedThresholdTypes.SITTING_RIGHT_HEEL_MIN);
    //            return pr_rb > MIN_ACTIVE_PRESSURE_RANGE;

    //        // the calibration values will only be checked here, not saved yet...
    //        // Otherwise, the step result is ok
    //        default: return true;
    //    }
    //}

    //public void AddStepDataToFinalCalibrationArray(CalibrationType type)
    //{
    //    Debug.Log("add a step data to the final array " + type.ToString());
    //    switch (type)
    //    {
    //        case CalibrationType.BALANCE_SITTING:
    //            this.allCalibrationData.AddRange(this.sittingCalibrationData);
    //            break;
    //        case CalibrationType.RIGHT_FOREFOOT:
    //            this.allCalibrationData.AddRange(this.rightForefootPressingCalibrationData);
    //            break;
    //        case CalibrationType.RIGHT_HEEL:
    //            this.allCalibrationData.AddRange(this.rightHeelPressingCalibrationData);
    //            break;
    //        case CalibrationType.LEFT_FOREFOOT:
    //            this.allCalibrationData.AddRange(this.leftForefootPressingCalibrationData);
    //            break;
    //        case CalibrationType.LEFT_HEEL:
    //            this.allCalibrationData.AddRange(this.leftHeelPressingCalibrationData);
    //            break;
    //        case CalibrationType.BALANCE_STANDING:
    //            this.allCalibrationData.AddRange(this.standingCalibrationData);
    //            break;
    //        case CalibrationType.RIGHT_FOOT_STANDING:
    //            this.allCalibrationData.AddRange(this.rightStandingCalibrationData);
    //            break;
    //        case CalibrationType.LEFT_FOOT_STANDING:
    //            this.allCalibrationData.AddRange(this.leftStandingCalibrationData);
    //            break;
    //        case CalibrationType.WALKING:
    //            this.allCalibrationData.AddRange(this.walkingCalibrationData);
    //            break;

    //        default: break;
    //    }
    //}

    public void AddStepDataToFinalCalibrationArray(CalibrationType type, List<CalibrationFrameData1> data)
    {
        allCalibrationThorsisSoleData.AddRange(data);

        // save the balance related parameters in case of steps 6, 7, 8
        if ( type == CalibrationType.BALANCE_STANDING)
        {
            SaveBothFeetStandPreDeviation(data);
        } else if (type == CalibrationType.RIGHT_FOOT_STANDING)
        {
            SaveRightFeetStandingPre(data);
        }
        else if (type == CalibrationType.LEFT_FOOT_STANDING)
        {
            SaveLeftFeetStandingPre(data);
            CalculateSingleFoottStandPreDeviation();
        }
    }

    public void AddStepDataToFinalCalibrationArray(CalibrationType type, List<CalibrationFrameData3> data)
    {
        allCalibrationThorsisSoleDataV2.AddRange(data);

        // save the balance related parameters in case of steps 6, 7, 8
        if (type == CalibrationType.BALANCE_STANDING)
        {
            SaveBothFeetStandPreDeviation(data);
        }
        else if (type == CalibrationType.RIGHT_FOOT_STANDING)
        {
            SaveRightFeetStandingPre(data);
        }
        else if (type == CalibrationType.LEFT_FOOT_STANDING)
        {
            SaveLeftFeetStandingPre(data);
            CalculateSingleFoottStandPreDeviation();
        }
    }

    public void AddStepDataToFinalCalibrationArray(CalibrationType type, List<CalibrationFrameData2> data)
    {
        allCalibrationIeeSoleData.AddRange(data);

        // save the balance related parameters in case of steps 6, 7, 8
        if (type == CalibrationType.BALANCE_STANDING)
        {
            SaveBothFeetStandPreDeviation(data);
        }
        else if (type == CalibrationType.RIGHT_FOOT_STANDING)
        {
            SaveRightFeetStandingPre(data);
        }
        else if (type == CalibrationType.LEFT_FOOT_STANDING)
        {
            SaveLeftFeetStandingPre(data);
            CalculateSingleFoottStandPreDeviation();
        }
    }
    
    public string ToJsonString()
    {
        try
        {
            if (inputType == PressuresInput.IEE_INSOLE)
            {
                if (this.allCalibrationIeeSoleData == null)
                {
                    Debug.LogError("allCalibrationIeeSoleData is null!");
                    return "";
                }
                else if (this.allCalibrationIeeSoleData.Count <= 0)
                {
                    Debug.LogError("allCalibrationIeeSoleData contains zero data!");
                    return "";
                }
                else
                {

                    StringBuilder result = new StringBuilder();
                    result.Append("{");
                    result.Append("\"").Append("testId").Append("\":\"").Append(testDataId).Append("\"").Append(",");
                    result.Append("\"").Append("bodyWeight").Append("\":\"").Append(this.allCalibrationIeeSoleData[0].GetWeight()).Append("\"").Append(",");
                    result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<CalibrationFrameData2>(this.allCalibrationIeeSoleData, "items"));
                    result.Append("}");

                    return result.ToString();
                }
            } else if (inputType == PressuresInput.THORSIS_INSOLE2)
            {
                if (this.allCalibrationThorsisSoleDataV2 == null)
                {
                    Debug.LogError("allCalibrationThorsisSoleDataV2 is null!");
                    return "";
                }
                else if (this.allCalibrationThorsisSoleDataV2.Count <= 0)
                {
                    Debug.LogError("allCalibrationThorsisSoleDataV2 contains zero data!");
                    return "";
                }
                else
                {

                    StringBuilder result = new StringBuilder();
                    result.Append("{");
                    result.Append("\"").Append("testId").Append("\":\"").Append(testDataId).Append("\"").Append(",");
                    result.Append("\"").Append("bodyWeight").Append("\":\"").Append(this.allCalibrationThorsisSoleDataV2[0].GetWeight()).Append("\"").Append(",");
                    result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<CalibrationFrameData3>(this.allCalibrationThorsisSoleDataV2, "items"));
                    result.Append("}");

                    return result.ToString();
                }
            }
            else
            {
                if (this.allCalibrationThorsisSoleData == null)
                {
                    Debug.LogError("allCalibrationThorsisSoleData is null!");
                    return "";
                }
                else if (this.allCalibrationThorsisSoleData.Count <= 0)
                {
                    Debug.LogError("allCalibrationThorsisSoleData contains zero data!");
                    return "";
                }
                else
                {

                    StringBuilder result = new StringBuilder();
                    result.Append("{");
                    result.Append("\"").Append("testId").Append("\":\"").Append(testDataId).Append("\"").Append(",");
                    result.Append("\"").Append("bodyWeight").Append("\":\"").Append(this.allCalibrationThorsisSoleData[0].GetWeight()).Append("\"").Append(",");
                    result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<CalibrationFrameData1>(this.allCalibrationThorsisSoleData, "items"));
                    result.Append("}");

                    return result.ToString();
                }
            }

        }
        catch (Exception ex)
        {
            Debug.Log("Unable to cast allCalibrationData to JSON. " + ex);
            return "";
        }
    }
}


public enum CalibrationType
{
    BALANCE_STANDING,
    BALANCE_SITTING,
    LEFT_FOREFOOT,
    RIGHT_FOREFOOT,
    LEFT_HEEL,
    RIGHT_HEEL,
    LEFT_FOOT_STANDING,
    RIGHT_FOOT_STANDING,
    WALKING,
    GAIT_ANALYSIS
}

public enum CalibratedThresholdTypes
{
    SITTING_RIGHT_FOREFOOT_MIN,
    SITTING_RIGHT_HEEL_MIN,
    SITTING_LEFT_FOREFOOT_MIN,
    SITTING_LEFT_HEEL_MIN,
    SITTING_RIGHT_FOREFOOT_MAX,
    SITTING_RIGHT_HEEL_MAX,
    SITTING_LEFT_FOREFOOT_MAX,
    SITTING_LEFT_HEEL_MAX,

    STANDING_RIGHT_FOREFOOT_MIN,
    STANDING_RIGHT_HEEL_MIN,
    STANDING_LEFT_FOREFOOT_MIN,
    STANDING_LEFT_HEEL_MIN,
    RIGHT_FOOT_MAX,
    LEFT_FOOT_MAX,
    WALKING_MIN,
    WALKING_MAX,
    WALKING_AVERAGE
}