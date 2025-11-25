using System;
using System.Collections.Generic;
using UnityEngine;

public class SoleDataCalculator
{
    private const int iMtkRegionSensorsSelectedNum = 1;
    private const int iHeelRegionSensorsSelectedNum = 1;
    private const float SCALED_PRE_MAX = 4096.0f;
    private const float SCALED_PRE_MIN = 0.0f;

    /**a method to calculate the average value of three selected sensors with order*/
    public static float calculateAverageOfTopSensors(Sole.SoleData soleData, FootRegion footRegion)
    {
        List<float> sensorDataList = new List<float>();
        int selectNum = 0;
        switch (footRegion)
        {
            case FootRegion.LEFT_MTK:
                sensorDataList.Add(soleData.GetLeftMtk1Pres());
                sensorDataList.Add(soleData.GetLeftMtk2Pres());
                sensorDataList.Add(soleData.GetLeftMtk3Pres());
                sensorDataList.Add(soleData.GetLeftMtk4Pres());
                sensorDataList.Add(soleData.GetLeftMtk5Pres());
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_MTK:
                sensorDataList.Add(soleData.GetRightMtk1Pres());
                sensorDataList.Add(soleData.GetRightMtk2Pres());
                sensorDataList.Add(soleData.GetRightMtk3Pres());
                sensorDataList.Add(soleData.GetRightMtk4Pres());
                sensorDataList.Add(soleData.GetRightMtk5Pres());
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.LEFT_HEEL:
                sensorDataList.Add(soleData.GetLeftC1Pres());
                sensorDataList.Add(soleData.GetLeftC2Pres());
                sensorDataList.Add(soleData.GetLeftC3Pres());
                sensorDataList.Add(soleData.GetLeftC4Pres());
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_HEEL:
                sensorDataList.Add(soleData.GetRightC1Pres());
                sensorDataList.Add(soleData.GetRightC2Pres());
                sensorDataList.Add(soleData.GetRightC3Pres());
                sensorDataList.Add(soleData.GetRightC4Pres());
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            default: break;
        }

        //order the list with "Bubble"
        int i, j;
        for (i = 0; i < sensorDataList.Count - 1; i++)
        {//n个数要进行n-1趟比较    
            for (j = 0; j < sensorDataList.Count - 1 - i; j++)          //每趟比较n-i次    
                if (sensorDataList[j] < sensorDataList[j + 1])          //依次比较两个相邻的数，将大数放在前面，小数放在后面    
                {
                    float pres = sensorDataList[j];
                    sensorDataList[j] = sensorDataList[j + 1];
                    sensorDataList[j + 1] = pres;
                }
        }

        float avg = 0.0f;
        for(int index = 0; index < sensorDataList.Count; index++)
        {
            if (index < selectNum)
            {
                avg += sensorDataList[index];
            }
        }
        avg = avg / selectNum;
        ////Debug.Log("SoleDataCalculator average value " + avg);
        return avg;
    }

    /**a method to calculate the average value of three selected sensors with order*/
    public static float calculateAverageOfTopSensors(Sole.SoleData2 soleData, FootRegion footRegion)
    {
        List<float> sensorDataList = new List<float>();
        int selectNum = 0;
        switch (footRegion)
        {
            case FootRegion.LEFT_MTK:
                sensorDataList.Add(soleData.GetLeftMtk1Pres());
                sensorDataList.Add(soleData.GetLeftMtk2Pres());
                sensorDataList.Add(soleData.GetLeftMtk3Pres());
                sensorDataList.Add(soleData.GetLeftMtk4Pres());
                sensorDataList.Add(soleData.GetLeftMtk5Pres());
                sensorDataList.Add(soleData.GetLeftMtk6Pres());
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_MTK:
                sensorDataList.Add(soleData.GetRightMtk1Pres());
                sensorDataList.Add(soleData.GetRightMtk2Pres());
                sensorDataList.Add(soleData.GetRightMtk3Pres());
                sensorDataList.Add(soleData.GetRightMtk4Pres());
                sensorDataList.Add(soleData.GetRightMtk5Pres());
                sensorDataList.Add(soleData.GetRightMtk6Pres());
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.LEFT_HEEL:
                sensorDataList.Add(soleData.GetLeftC1Pres());
                sensorDataList.Add(soleData.GetLeftC2Pres());
                sensorDataList.Add(soleData.GetLeftC3Pres());
                sensorDataList.Add(soleData.GetLeftC4Pres());
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_HEEL:
                sensorDataList.Add(soleData.GetRightC1Pres());
                sensorDataList.Add(soleData.GetRightC2Pres());
                sensorDataList.Add(soleData.GetRightC3Pres());
                sensorDataList.Add(soleData.GetRightC4Pres());
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            default: break;
        }

        //order the list with "Bubble"
        int i, j;
        for (i = 0; i < sensorDataList.Count - 1; i++)
        {//n个数要进行n-1趟比较    
            for (j = 0; j < sensorDataList.Count - 1 - i; j++)          //每趟比较n-i次    
                if (sensorDataList[j] < sensorDataList[j + 1])          //依次比较两个相邻的数，将大数放在前面，小数放在后面    
                {
                    float pres = sensorDataList[j];
                    sensorDataList[j] = sensorDataList[j + 1];
                    sensorDataList[j + 1] = pres;
                }
        }

        float avg = 0.0f;
        for (int index = 0; index < sensorDataList.Count; index++)
        {
            if (index < selectNum)
            {
                avg += sensorDataList[index];
            }
        }
        avg = avg / selectNum;
        ////Debug.Log("SoleDataCalculator average value " + avg);
        return avg;
    }


    public static float calculateAverageOfTopSensorsFromList(List<float> sensorDataList, FootRegion footRegion)
    {
        int selectNum = 0;

        switch (footRegion)
        {
            case FootRegion.LEFT_MTK:
                sensorDataList.Add(sensorDataList[9]);
                sensorDataList.Add(sensorDataList[10]);
                sensorDataList.Add(sensorDataList[11]);
                sensorDataList.Add(sensorDataList[12]);
                sensorDataList.Add(sensorDataList[13]);
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_MTK:
                sensorDataList.Add(sensorDataList[0]);
                sensorDataList.Add(sensorDataList[1]);
                sensorDataList.Add(sensorDataList[2]);
                sensorDataList.Add(sensorDataList[3]);
                sensorDataList.Add(sensorDataList[4]);
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.LEFT_HEEL:
                sensorDataList.Add(sensorDataList[14]);
                sensorDataList.Add(sensorDataList[15]);
                sensorDataList.Add(sensorDataList[16]);
                sensorDataList.Add(sensorDataList[17]);
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_HEEL:
                sensorDataList.Add(sensorDataList[5]);
                sensorDataList.Add(sensorDataList[6]);
                sensorDataList.Add(sensorDataList[7]);
                sensorDataList.Add(sensorDataList[8]);
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            default: break;
        }

        //order the list with "Bubble"
        int i, j;
        for (i = 0; i < sensorDataList.Count - 1; i++)
        {//n个数要进行n-1趟比较    
            for (j = 0; j < sensorDataList.Count - 1 - i; j++)          //每趟比较n-i次    
                if (sensorDataList[j] < sensorDataList[j + 1])          //依次比较两个相邻的数，将大数放在前面，小数放在后面    
                {
                    float pres = sensorDataList[j];
                    sensorDataList[j] = sensorDataList[j + 1];
                    sensorDataList[j + 1] = pres;
                }
        }

        float avg = 0.0f;
        foreach (float pre in sensorDataList)
        {
            if (sensorDataList.IndexOf(pre) < selectNum)
            {
                avg += pre;
                ////Debug.Log("SoleDataCalculator includes " + sensorDataList.IndexOf(pre) + pre);
            }
            else
            {
                ////Debug.Log("SoleDataCalculator excepts " + sensorDataList.IndexOf(pre) + pre);

            }
        }
        avg = avg / selectNum;
        //Debug.Log(footRegion.ToString() + "   SoleDataCalculator average value " + avg);
        return avg;
    }

    /// <summary>
    /// calculate the mean pressure of the N sensors with higher measured values
    /// N is defined by variables iMtkRegionSensorsSelectedNum or iHeelRegionSensorsSelectedNum
    /// i.e. the highest pressure in Mtk areas will be returned if the iMtkRegionSensorsSelectedNum equals to 1 
    /// </summary>
    /// <param name="soleData"></param>   the sensor data packet that was collected from a IEE insole
    /// <param name="footRegion"></param> the target foot area
    /// <returns></returns>
    private static float calculateAverageOfTopSensors(Sole.IeeSoleData soleData, FootRegion footRegion)
    {
        List<float> sensorDataList = new List<float>();
        int selectNum = 0;
        switch (footRegion)
        {
            case FootRegion.LEFT_MTK:
                sensorDataList.Add(soleData.met1Pre);
                sensorDataList.Add(soleData.met3Pre);
                sensorDataList.Add(soleData.met5Pre);
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_MTK:
                sensorDataList.Add(soleData.met1Pre);
                sensorDataList.Add(soleData.met3Pre);
                sensorDataList.Add(soleData.met5Pre);
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.LEFT_HEEL:
                sensorDataList.Add(soleData.heelLPre);
                sensorDataList.Add(soleData.heelRPre);
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_HEEL:
                sensorDataList.Add(soleData.heelLPre);
                sensorDataList.Add(soleData.heelRPre);
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            default: break;
        }

        //order the list with "Bubble"
        int i, j;
        for (i = 0; i < sensorDataList.Count - 1; i++)
        {//n个数要进行n-1趟比较    
            for (j = 0; j < sensorDataList.Count - 1 - i; j++)          //每趟比较n-i次    
                if (sensorDataList[j] > sensorDataList[j + 1])          //依次比较两个相邻的数，将小数放在前面，大数放在后面    
                {
                    float pres = sensorDataList[j];
                    sensorDataList[j] = sensorDataList[j + 1];
                    sensorDataList[j + 1] = pres;
                }
        }

        float avg = 0.0f;
        for (int index = 0; index < sensorDataList.Count; index++)
        {
            if (index < selectNum)
            {
                avg += sensorDataList[index];
            }
        }
        avg = avg / selectNum;
        ////Debug.Log("SoleDataCalculator average value " + avg);
        return avg;
    }

    /// <summary>
    /// scale the calculated area pressure value depending on the target range 
    /// </summary>
    /// <param name="soleData"></param>   the sensor data packet that was collected from a IEE insole
    /// <param name="footRegion"></param> the target foot area
    /// <returns></returns>
    public static float CalculateAndScaleSensorValues(Sole.IeeSoleData soleData, FootRegion footRegion, float originalMaxPre, float originalMinPre)
    {
        List<float> sensorDataList = new List<float>();
        int selectNum = 0;
        switch (footRegion)
        {
            case FootRegion.LEFT_MTK:
                sensorDataList.Add(soleData.met1Pre);
                sensorDataList.Add(soleData.met3Pre);
                sensorDataList.Add(soleData.met5Pre);
                sensorDataList.Add(soleData.halluxPre);
                sensorDataList.Add(soleData.toesPre);
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_MTK:
                sensorDataList.Add(soleData.met1Pre);
                sensorDataList.Add(soleData.met3Pre);
                sensorDataList.Add(soleData.met5Pre);
                sensorDataList.Add(soleData.halluxPre);
                sensorDataList.Add(soleData.toesPre);
                selectNum = iMtkRegionSensorsSelectedNum;
                break;
            case FootRegion.LEFT_HEEL:
                sensorDataList.Add(soleData.heelLPre);
                sensorDataList.Add(soleData.heelRPre);
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            case FootRegion.RIGHT_HEEL:
                sensorDataList.Add(soleData.heelLPre);
                sensorDataList.Add(soleData.heelRPre);
                selectNum = iHeelRegionSensorsSelectedNum;
                break;
            default: break;
        }

        //order the list with "Bubble"
        int i, j;
        for (i = 0; i < sensorDataList.Count - 1; i++)
        {//n个数要进行n-1趟比较    
            for (j = 0; j < sensorDataList.Count - 1 - i; j++)          //每趟比较n-i次    
                if (sensorDataList[j] > sensorDataList[j + 1])          //依次比较两个相邻的数，将!! 小数!! 放在前面，!! 大数!! 放在后面    
                {
                    float pres = sensorDataList[j];
                    sensorDataList[j] = sensorDataList[j + 1];
                    sensorDataList[j + 1] = pres;
                }
        }

        // for the IEE sole, pick up the lowest values that indicates a highest pressure
        float avg = 0.0f;
        for (int index = 0; index < sensorDataList.Count; index++)
        {
            if (index < selectNum)
            {
                avg += sensorDataList[index];
            }
        }
        float calculated = avg / selectNum;

        //Debug.Log(((FootSide)soleData.side).ToString() + " sole: mtk:  " + (Math.Round(calculated, 1)).ToString());

        float range = Mathf.Abs(originalMaxPre - originalMinPre);

        if (originalMaxPre > originalMinPre)
        {
            // positive relationship
            if (calculated > originalMaxPre)
            {
                return SCALED_PRE_MAX;
            }
            else if (calculated < originalMinPre)
            {
                return SCALED_PRE_MIN;
            }
            else
            {
                return (Mathf.Abs(calculated - originalMinPre)) / range * (Mathf.Abs(SCALED_PRE_MAX - SCALED_PRE_MIN)) + SCALED_PRE_MIN;
            }
        }
        else
        {
            if (calculated > originalMinPre)
            {
                return SCALED_PRE_MIN;
            }
            else if (calculated < originalMaxPre)
            {
                return SCALED_PRE_MAX;
            }
            else
            {
                return (Mathf.Abs(calculated - originalMinPre)) / range * (Mathf.Abs(SCALED_PRE_MAX - SCALED_PRE_MIN)) + SCALED_PRE_MIN;
            }
        }
    }

}

public enum FootRegion
{
    LEFT_FOOT,
    RIGHT_FOOT,
    LEFT_MTK,
    RIGHT_MTK,
    LEFT_HEEL,
    RIGHT_HEEL
}
