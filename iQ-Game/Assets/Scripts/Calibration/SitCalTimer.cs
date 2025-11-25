using UnityEngine;

public class SitCalTimer : MonoBehaviour
{
    public CalibrationTimer calibrationTimer;
    public CalibrationController calCon;
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }



    public void timerAnimationFinishEvent()
    {
        switch (calibrationTimer)
        {
            case CalibrationTimer.SIT_CALIBRATION:
                calCon.sittingCalibrationFinished();
                break;
            case CalibrationTimer.STAND_CALIBRATION:
                calCon.standingCalibrationFinished();
                break;
        }

        calCon.onCalibrationStepFinished();

    }
}

public enum CalibrationTimer
{
    SIT_CALIBRATION,
    STAND_CALIBRATION
}
