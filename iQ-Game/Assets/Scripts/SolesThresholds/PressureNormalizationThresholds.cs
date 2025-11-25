using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressureNormalizationThresholds 
{
    public const float PRE_MAX = 4096.0f;
    public const float PRE_MIN = 0.0f;

    // color pressure game
    public const float LOW_PRE_TASK_MAX = 2548.0f;
    public const float LOW_PRE_TASK_MIN = 1000.0f;
    public const float HIGH_PRE_TASK_MAX = 4096.0f;
    public const float HIGH_PRE_TASK_MIN = 2548.0f;
}
