using System.Collections.Generic;
using UnityEngine;

public class ArrayCalculator
{
    public static float GetMedian(List<CalibrationFrameData1> calibrationDataArray, FootRegion footRegion)
    {
        float mediam = 0.0f;
        if (calibrationDataArray == null)
        {
            //Debug.LogError("array is null in GetMedian() of ArrayCalculator");
        }
        else if (calibrationDataArray.Count == 0)
        {
            //Debug.Log("array is empty in GetMedian() of ArrayCalculator");
        }
        else
        {
            int count = calibrationDataArray.Count;
            int endIndex = calibrationDataArray.Count / 2;

            switch (footRegion)
            {
                case FootRegion.LEFT_MTK:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].leftMtkPre < calibrationDataArray[j].leftMtkPre)
                            {
                                float temp = calibrationDataArray[j + 1].leftMtkPre;
                                calibrationDataArray[j + 1].leftMtkPre = calibrationDataArray[j].leftMtkPre;
                                calibrationDataArray[j].leftMtkPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].leftMtkPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].leftMtkPre + calibrationDataArray[endIndex].leftMtkPre) / 2.0f;
                    }
                    break;

                case FootRegion.RIGHT_MTK:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].rightMtkPre < calibrationDataArray[j].rightMtkPre)
                            {
                                float temp = calibrationDataArray[j + 1].rightMtkPre;
                                calibrationDataArray[j + 1].rightMtkPre = calibrationDataArray[j].rightMtkPre;
                                calibrationDataArray[j].rightMtkPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].rightMtkPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].rightMtkPre + calibrationDataArray[endIndex].rightMtkPre) / 2.0f;
                    }
                    break;

                case FootRegion.LEFT_HEEL:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].leftCalPre < calibrationDataArray[j].leftCalPre)
                            {
                                float temp = calibrationDataArray[j + 1].leftCalPre;
                                calibrationDataArray[j + 1].leftCalPre = calibrationDataArray[j].leftCalPre;
                                calibrationDataArray[j].leftCalPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].leftCalPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].leftCalPre + calibrationDataArray[endIndex].leftCalPre) / 2.0f;
                    }
                    break;

                case FootRegion.RIGHT_HEEL:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].rightCalPre < calibrationDataArray[j].rightCalPre)
                            {
                                float temp = calibrationDataArray[j + 1].rightCalPre;
                                calibrationDataArray[j + 1].rightCalPre = calibrationDataArray[j].rightCalPre;
                                calibrationDataArray[j].rightCalPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].rightCalPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].rightCalPre + calibrationDataArray[endIndex].rightCalPre) / 2.0f;
                    }
                    break;
                case FootRegion.LEFT_FOOT:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].leftMtkPre < calibrationDataArray[j].leftMtkPre)
                            {
                                float temp = calibrationDataArray[j + 1].leftMtkPre;
                                calibrationDataArray[j + 1].leftMtkPre = calibrationDataArray[j].leftMtkPre;
                                calibrationDataArray[j].leftMtkPre = temp;
                            }
                        }
                    }
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].leftCalPre < calibrationDataArray[j].leftCalPre)
                            {
                                float temp = calibrationDataArray[j + 1].leftCalPre;
                                calibrationDataArray[j + 1].leftCalPre = calibrationDataArray[j].leftCalPre;
                                calibrationDataArray[j].leftCalPre = temp;
                            }
                        }
                    }


                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = (calibrationDataArray[endIndex].leftMtkPre + calibrationDataArray[endIndex].leftCalPre) / 2.0f;
                    }
                    else
                    {
                        mediam = ((calibrationDataArray[endIndex - 1].leftMtkPre + calibrationDataArray[endIndex].leftMtkPre) / 2.0f + (calibrationDataArray[endIndex - 1].leftCalPre + calibrationDataArray[endIndex].leftCalPre) / 2.0f) / 2.0f;
                    }


                    break;
                case FootRegion.RIGHT_FOOT:
                    break;

            }
        }
        return mediam;
    }

    public static float GetHalfMean(List<CalibrationFrameData1> calibrationDataArray, FootRegion footRegion)
    {
        float mean = 0.0f;
        if (calibrationDataArray == null)
        {
            //Debug.LogError("array is null in GetMedian() of ArrayCalculator");
        }
        else if (calibrationDataArray.Count == 0)
        {
            //Debug.Log("array is empty in GetMedian() of ArrayCalculator");
        }
        else
        {
            int startIndex = (int)(calibrationDataArray.Count / 2.0f);
            int count = calibrationDataArray.Count;
            float sum = 0.0f;
            int frame = 0;

            switch (footRegion)
            {
                case FootRegion.LEFT_MTK:
                    for (int i = startIndex; i < count; i++)
                    {
                        sum += calibrationDataArray[i].leftMtkPre;
                        frame++;                    
                    }
                    mean = (float)(sum / frame);
                    Debug.Log("LEFT_MTK start from " + startIndex + " to " + count + ". sum = " + sum + "  frame = " + frame + "  so mean is " + mean);
                    break;
                case FootRegion.RIGHT_MTK:
                    for (int i = startIndex; i < count; i++)
                    {
                        sum += calibrationDataArray[i].rightMtkPre;
                        frame++;
                    }
                    mean = (float)(sum / frame);
                    Debug.Log("RIGHT_MTK start from " + startIndex + " to " + count + ". sum = " + sum + "  frame = " + frame + "  so mean is " + mean);
                    break;
                case FootRegion.LEFT_HEEL:
                    for (int i = startIndex; i < count; i++)
                    {
                        sum += calibrationDataArray[i].leftCalPre;
                        frame++;
                    }
                    mean = (float)(sum / frame);
                    Debug.Log("LEFT_HEEL start from " + startIndex + " to " + count + ". sum = " + sum + "  frame = " + frame + "  so mean is " + mean);
                    break;
                case FootRegion.RIGHT_HEEL:
                    for (int i = startIndex; i < count; i++)
                    {
                        sum += calibrationDataArray[i].rightCalPre;
                        frame++;
                    }
                    mean = (float)(sum / frame);
                    Debug.Log("RIGHT_HEEL start from " + startIndex + " to " + count + ". sum = " + sum + "  frame = " + frame + "  so mean is " + mean);
                    break;
                default:break;
            }
        }
        return mean;
    }

    public static float GetMedianOffset(List<CalibrationFrameData1> calibrationDataArray, FootRegion footRegion)
    {
        float mediam = 0.0f;
        float offset = 0.0f;
        if (calibrationDataArray == null)
        {
            //Debug.LogError("array is null in GetMedian() of ArrayCalculator");
        }
        else if (calibrationDataArray.Count == 0)
        {
            //Debug.Log("array is empty in GetMedian() of ArrayCalculator");
        }
        else
        {
            int count = calibrationDataArray.Count;
            int endIndex = calibrationDataArray.Count / 2;

            switch (footRegion)
            {
                case FootRegion.LEFT_MTK:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].leftMtkPre < calibrationDataArray[j].leftMtkPre)
                            {
                                float temp = calibrationDataArray[j + 1].leftMtkPre;
                                calibrationDataArray[j + 1].leftMtkPre = calibrationDataArray[j].leftMtkPre;
                                calibrationDataArray[j].leftMtkPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].leftMtkPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].leftMtkPre + calibrationDataArray[endIndex].leftMtkPre) / 2.0f;
                    }

                    foreach (CalibrationFrameData1 value in calibrationDataArray)
                    {
                        offset += Mathf.Abs(value.leftMtkPre - mediam);
                    }

                    break;

                case FootRegion.RIGHT_MTK:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].rightMtkPre < calibrationDataArray[j].rightMtkPre)
                            {
                                float temp = calibrationDataArray[j + 1].rightMtkPre;
                                calibrationDataArray[j + 1].rightMtkPre = calibrationDataArray[j].rightMtkPre;
                                calibrationDataArray[j].rightMtkPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].rightMtkPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].rightMtkPre + calibrationDataArray[endIndex].rightMtkPre) / 2.0f;
                    }

                    foreach (CalibrationFrameData1 value in calibrationDataArray)
                    {
                        offset += Mathf.Abs(value.rightMtkPre - mediam);
                    }

                    break;

                case FootRegion.LEFT_HEEL:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].leftCalPre < calibrationDataArray[j].leftCalPre)
                            {
                                float temp = calibrationDataArray[j + 1].leftCalPre;
                                calibrationDataArray[j + 1].leftCalPre = calibrationDataArray[j].leftCalPre;
                                calibrationDataArray[j].leftCalPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].leftCalPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].leftCalPre + calibrationDataArray[endIndex].leftCalPre) / 2.0f;
                    }

                    foreach (CalibrationFrameData1 value in calibrationDataArray)
                    {
                        offset += Mathf.Abs(value.leftCalPre - mediam);
                    }

                    break;

                case FootRegion.RIGHT_HEEL:
                    for (int i = 0; i < count - 1; i++)
                    {
                        for (int j = 0; j < count - i - 1; j++)
                        {
                            if (calibrationDataArray[j + 1].rightCalPre < calibrationDataArray[j].rightCalPre)
                            {
                                float temp = calibrationDataArray[j + 1].rightCalPre;
                                calibrationDataArray[j + 1].rightCalPre = calibrationDataArray[j].rightCalPre;
                                calibrationDataArray[j].rightCalPre = temp;
                            }
                        }
                    }
                    if (calibrationDataArray.Count % 2 != 0)
                    {
                        mediam = calibrationDataArray[endIndex].rightCalPre;
                    }
                    else
                    {
                        mediam = (calibrationDataArray[endIndex - 1].rightCalPre + calibrationDataArray[endIndex].rightCalPre) / 2.0f;
                    }

                    foreach (CalibrationFrameData1 value in calibrationDataArray)
                    {
                        offset += Mathf.Abs(value.rightCalPre - mediam);
                    }
                    break;
            }
        }
        return offset;
    }

    private double CalculateStdDev(List<double> values)
    {
        double avg = 0;
        double sum = 0;
        double dev = 0;
        double ret = 0;
        if (values.Count > 0)
        {
            foreach (double value in values)
            {
                sum += value;
            }
            avg = sum / values.Count;
            foreach (double value in values)
            {
                dev += (value - avg) * (value - avg);
            }
            ret = Mathf.Sqrt((float)(dev / values.Count));
        }
        return ret;
    }

    /// <summary>
    /// calculate the standard deviation of of the measured pressures during the calibration phase
    /// </summary>
    /// <param name="calibrationDataArray"></param>
    /// <param name="footRegion"></param>
    /// <returns></returns>
    public static float GetStandardDiviation(List<CalibrationFrameData1> calibrationDataArray, FootRegion footRegion)
    {
        float avg = 0;
        float sum = 0;
        float dev = 0;
        float ret = 0;
        if (calibrationDataArray.Count > 0)
        {
            foreach (CalibrationFrameData1 ca in calibrationDataArray)
            {
                switch (footRegion)
                {
                    case FootRegion.LEFT_MTK:
                        sum += ca.leftMtkPre;
                        break;

                    case FootRegion.LEFT_HEEL:
                        sum += ca.leftCalPre;
                        break;

                    case FootRegion.RIGHT_MTK:
                        sum += ca.rightMtkPre;
                        break;

                    case FootRegion.RIGHT_HEEL:
                        sum += ca.rightCalPre;
                        break;
                    default: break;
                }
            }
            avg = sum / (float)calibrationDataArray.Count;

            foreach (CalibrationFrameData1 ca in calibrationDataArray)
            {
                switch (footRegion)
                {
                    case FootRegion.LEFT_MTK:
                        dev += (ca.leftMtkPre - avg) * (ca.leftMtkPre - avg);
                        break;

                    case FootRegion.LEFT_HEEL:
                        dev += (ca.leftCalPre - avg) * (ca.leftCalPre - avg);
                        break;

                    case FootRegion.RIGHT_MTK:
                        dev += (ca.rightMtkPre - avg) * (ca.rightMtkPre - avg);
                        break;

                    case FootRegion.RIGHT_HEEL:
                        dev += (ca.rightCalPre - avg) * (ca.rightCalPre - avg);
                        break;
                    default: break;
                }
            }
            ret = Mathf.Sqrt((float)(dev / calibrationDataArray.Count));
        }
        return ret;
    }


    /// <summary>
    /// calculate the standard deviation of of the measured pressures during the calibration phase
    /// </summary>
    /// <param name="calibrationDataArray"></param>
    /// <param name="footRegion"></param>
    /// <returns></returns>
    public static float GetStandardDiviation(List<CalibrationFrameData2> calibrationDataArray, FootRegion footRegion)
    {
        float avg = 0;
        float sum = 0;
        float dev = 0;
        float ret = 0;
        if (calibrationDataArray.Count > 0)
        {
            foreach (CalibrationFrameData2 ca in calibrationDataArray)
            {
                switch (footRegion)
                {
                    case FootRegion.LEFT_MTK:
                        sum += ca.leftMtkPre;
                        break;

                    case FootRegion.LEFT_HEEL:
                        sum += ca.leftCalPre;
                        break;

                    case FootRegion.RIGHT_MTK:
                        sum += ca.rightMtkPre;
                        break;

                    case FootRegion.RIGHT_HEEL:
                        sum += ca.rightCalPre;
                        break;
                    default: break;
                }
            }
            avg = sum / (float)calibrationDataArray.Count;

            foreach (CalibrationFrameData2 ca in calibrationDataArray)
            {
                switch (footRegion)
                {
                    case FootRegion.LEFT_MTK:
                        dev += (ca.leftMtkPre - avg) * (ca.leftMtkPre - avg);
                        break;

                    case FootRegion.LEFT_HEEL:
                        dev += (ca.leftCalPre - avg) * (ca.leftCalPre - avg);
                        break;

                    case FootRegion.RIGHT_MTK:
                        dev += (ca.rightMtkPre - avg) * (ca.rightMtkPre - avg);
                        break;

                    case FootRegion.RIGHT_HEEL:
                        dev += (ca.rightCalPre - avg) * (ca.rightCalPre - avg);
                        break;
                    default: break;
                }
            }
            ret = Mathf.Sqrt((float)(dev / calibrationDataArray.Count));
        }
        return ret;
    }

}
