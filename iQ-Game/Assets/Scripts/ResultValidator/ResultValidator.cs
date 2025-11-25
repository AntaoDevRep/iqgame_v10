using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResultValidator 
{
    public static bool IsDataValid(WebRequestType webRequestType, string json)
    {
        if (json == null)
        {
            return false;
        } else if (json == "")
        {
            return false;
        }

        switch (webRequestType)
        {
            case WebRequestType.UPLOAD_TEST_PROTOCOL:
                return isTestProtocolValid(json);

            case WebRequestType.UPLOAD_CALIBRATION:
                return isCalibrationDataValid(json);

            case WebRequestType.UPLOAD_GAIT_ANALYSIS:
                return isGaitAnalysisDataValid(json);

            case WebRequestType.UPLOAD_REACTION:
                return isReactionDataValid(json);

            case WebRequestType.UPLOAD_BALLOON_GAME:
                return isBalloonGameDataValid(json);

            case WebRequestType.UPLOAD_APPLE_GAME:
                return isAppleGameDataValid(json);

            case WebRequestType.UPLOAD_COLOR_GAME:
                return isColorGameDataValid(json);

            case WebRequestType.UPLOAD_JUMP_GAME:
                return isJumpGameDataValid(json);

            case WebRequestType.UPLOAD_RESULT_CERTIFICATE:
                return isResultCertificateValid(json);
        }

        return false;
    }

    private static bool isTestProtocolValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                var obj = JsonUtility.FromJson<TestProtocol>(json);
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isCalibrationDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isGaitAnalysisDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isReactionDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isBalloonGameDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isAppleGameDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isColorGameDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isJumpGameDataValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    private static bool isResultCertificateValid(string json)
    {
        try
        {
            if ((json.StartsWith("{") && json.EndsWith("}")) || //For object
                (json.StartsWith("[") && json.EndsWith("]"))) //For array
            {
                var obj = JsonUtility.FromJson<GameResultContainer>(json);
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            return false;
        }
    }
}
