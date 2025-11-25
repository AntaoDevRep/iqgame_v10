using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IeeSoleConsts 
{
    public const int INSOLE_PACKET_LENGTH = 44;
    public const int BATTERY_FREQEUNCY_INDEX = 1;
    public const int SAMPLE_NO_INDEX = 2;
    public const int SOLE_SIDE = 3;
    public const int SENSORS_COUNT = 8;
    public const int SOLE_DATA_LENGTH = 41;

    public const float DEFAULT_PRE_MAX = 3200.0f;
    public const float DEFAULT_PRE_MIN = 4095.0f;

    public const int INT_DEFAULT_PRE_MAX = 3200;
    public const int INT_DEFAULT_PRE_MIN = 4095;


    public const int FBS_MTK_PRESSURE_SMOOTHING_INDEX = 4;
    public const int FBS_CAL_PRESSURE_SMOOTHING_INDEX = 4;

    public const int SPS_MTK_PRESSURE_SMOOTHING_INDEX = 4;
    public const int SPS_CAL_PRESSURE_SMOOTHING_INDEX = 4;
}
