using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CalibrationStep0PressureViewer : MonoBehaviour
{
    public Image LeftForefootPressureImage;
    public Image RightForefootPressureImage;
    public Image LeftHeelPressureImage;
    public Image RightHeeelPressureImage;

    public Text LeftForefootPressureText;
    public Text RightForefootPressureText;
    public Text LeftHeelPressureText;
    public Text RightHeelPressureText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void showPressureByColors(PressuresInput pressuresInput, float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        LeftForefootPressureText.text = leftMtkPre.ToString();
        RightForefootPressureText.text = rightMtkPre.ToString();
        LeftHeelPressureText.text = leftCalPre.ToString();
        RightHeelPressureText.text = rightCalPre.ToString();

        if (pressuresInput == PressuresInput.IEE_INSOLE)
        {
            LeftForefootPressureImage.color = convertIeeSoleSensorValueColor(leftMtkPre);
            RightForefootPressureImage.color = convertIeeSoleSensorValueColor(rightMtkPre);
            LeftHeelPressureImage.color = convertIeeSoleSensorValueColor(leftCalPre);
            RightHeeelPressureImage.color = convertIeeSoleSensorValueColor(rightCalPre);
        }
        else if (pressuresInput == PressuresInput.THORSIS_INSOLE1)
        {
            LeftForefootPressureImage.color = convertThorsisSoleV1SensorValueColor(leftMtkPre);
            RightForefootPressureImage.color = convertThorsisSoleV1SensorValueColor(rightMtkPre);
            LeftHeelPressureImage.color = convertThorsisSoleV1SensorValueColor(leftCalPre);
            RightHeeelPressureImage.color = convertThorsisSoleV1SensorValueColor(rightCalPre);
        }
        else if (pressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            LeftForefootPressureImage.color = convertThorsisSoleV2SensorValueColor(leftMtkPre);
            RightForefootPressureImage.color = convertThorsisSoleV2SensorValueColor(rightMtkPre);
            LeftHeelPressureImage.color = convertThorsisSoleV2SensorValueColor(leftCalPre);
            RightHeeelPressureImage.color = convertThorsisSoleV2SensorValueColor(rightCalPre);
        }
        else
        {
            Debug.Log("Error wrong pressures input ...");
        }
    }

    private Color convertIeeSoleSensorValueColor(float pressure)
    {
        float PRESSURE_MAX = 4095.0f;
        if (pressure >= PRESSURE_MAX)
        {
            return new Color(1.0f, 1.0f, 1.0f);
        }
        float PRESSURE_MIN = 3000.0f;
        if (pressure <= PRESSURE_MIN)
        {
            return new Color(1.0f, 0.0f, 0.0f);
        }

        float PRESSURE_MEAN = 3547.0f;
        float PRESSURE_HALF_RANGE = 548.0f;
        if (pressure > PRESSURE_MEAN)
        {
            return new Color(1.0f, 1.0f, (pressure - PRESSURE_MEAN) / PRESSURE_HALF_RANGE);
        }
        else
        {
            return new Color(1.0f, (pressure - PRESSURE_MIN) / PRESSURE_HALF_RANGE, 0.0f);
        }
    }

    private Color convertThorsisSoleV2SensorValueColor(float pressure)
    {
        float PRESSURE_MAX = 4.0f;
        float PRESSURE_MIN = 0.0f;
        if (pressure <= PRESSURE_MIN)
        {
            return new Color(1.0f, 1.0f, 1.0f); // white
        }
        if (pressure >= PRESSURE_MAX)
        {
            return new Color(1.0f, 0.0f, 0.0f); // red
        }

        float PRESSURE_MEAN = 2.0f;
        float PRESSURE_HALF_RANGE = 2.0f;
        if (pressure > PRESSURE_MEAN)
        {
            return new Color(1.0f, 1.0f - (pressure - PRESSURE_MEAN) / PRESSURE_HALF_RANGE, 0.0f);
        }
        else
        {
            return new Color(1.0f, 1.0f, 1.0f - (pressure - PRESSURE_MIN) / PRESSURE_HALF_RANGE);
        }
    }

    private Color convertThorsisSoleV1SensorValueColor(float pressure)
    {
        float PRESSURE_MAX = 4.0f;
        float PRESSURE_MIN = 0.0f;
        if (pressure <= PRESSURE_MIN)
        {
            return new Color(1.0f, 1.0f, 1.0f); // white
        }
        if (pressure >= PRESSURE_MAX)
        {
            return new Color(1.0f, 0.0f, 0.0f); // red
        }

        float PRESSURE_MEAN = 2.0f;
        float PRESSURE_HALF_RANGE = 2.0f;
        if (pressure > PRESSURE_MEAN)
        {
            return new Color(1.0f, 1.0f - (pressure - PRESSURE_MEAN) / PRESSURE_HALF_RANGE, 0.0f);
        }
        else
        {
            return new Color(1.0f, 1.0f, 1.0f - (pressure - PRESSURE_MIN) / PRESSURE_HALF_RANGE);
        }
    }


}
