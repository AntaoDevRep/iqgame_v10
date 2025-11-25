using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IeeInsole1Viewer : Insole_Control_Element
{
    [Header("Other panels except pressure sensor mapping")]
    public GameObject OtherPanels;

    [Header("Pressure Sensor Sprites of the left insole")]
    public List<Image> SensorsL;
    [Header("Pressure Sensor Value Text Meshes of the left insole")]
    public List<Text> SensorValueTextsL;

    [Header("Pressure Sensor Sprites of the right insole")]
    public List<Image> SensorsR;
    [Header("Pressure Sensor Value Text Meshes of the right insole")]
    public List<Text> SensorValueTextsR;

    [Header("Sample value texts of the left insole")]
    public Text LeftSampleValue;
    [Header("Temp Sensor value texts of the left insole")]
    public Text LeftSoleEnTempSensorValue;
    [Header("Accelermetor value texts of the left insole")]
    public Text LeftSoleAcceSensorValue;
    [Header("Gyroskop value texts of the left insole")]
    public Text LeftSoleGyroSensorValue;
    [Header("Magnetometer value texts of the left insole")]
    public Text LeftSoleMagSensorValue;
    [Header("Battery value texts of the left insole")]
    public Text LeftSoleBatteryValue;
    [Header("Frequency texts of the left insole")]
    public Text LeftSoleFrequencyValue;

    [Header("Sample value texts of the right insole")]
    public Text RightSampleValue;
    [Header("Temp Sensor value texts of the right insole")]
    public Text RightSoleEnTempSensorValue;
    [Header("Accelermetor value texts of the right insole")]
    public Text RightSoleAcceSensorValue;
    [Header("Gyroskop value texts of the right insole")]
    public Text RightSoleGyroSensorValue;
    [Header("Magnetometer value texts of the right insole")]
    public Text RightSoleMagSensorValue;
    [Header("Battery value texts of the right insole")]
    public Text RightSoleBatteryValue;
    [Header("Frequency texts of the right insole")]
    public Text RightSoleFrequencyValue;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }


    /// <summary>
    /// show the IEE sole data in the view
    /// </summary>
    /// <param name="ieeSoleData"></param>
    public void VisualizeSoleData(Sole.IeeSoleData ieeSoleData)
    {
        if (ieeSoleData.side == (int)FootSide.LEFT)
        {
            if (SensorsL == null || SensorValueTextsL == null || SensorsL.Count != IeeSoleConsts.SENSORS_COUNT || SensorValueTextsL.Count != IeeSoleConsts.SENSORS_COUNT)
            {
                Debug.LogError("Invalid SensorsL or SensorValueTextsL, please check ... ");
            }

            SensorsL[0].color = convertColor(ieeSoleData.halluxPre);
            SensorsL[1].color = convertColor(ieeSoleData.toesPre);
            SensorsL[2].color = convertColor(ieeSoleData.met1Pre);
            SensorsL[3].color = convertColor(ieeSoleData.met3Pre);
            SensorsL[4].color = convertColor(ieeSoleData.met5Pre);
            SensorsL[5].color = convertColor(ieeSoleData.archPre);
            SensorsL[6].color = convertColor(ieeSoleData.heelLPre);
            SensorsL[7].color = convertColor(ieeSoleData.heelRPre);

            SensorValueTextsL[0].text = ieeSoleData.halluxPre.ToString();
            SensorValueTextsL[1].text = ieeSoleData.toesPre.ToString();
            SensorValueTextsL[2].text = ieeSoleData.met1Pre.ToString();
            SensorValueTextsL[3].text = ieeSoleData.met3Pre.ToString();
            SensorValueTextsL[4].text = ieeSoleData.met5Pre.ToString();
            SensorValueTextsL[5].text = ieeSoleData.archPre.ToString();
            SensorValueTextsL[6].text = ieeSoleData.heelLPre.ToString();
            SensorValueTextsL[7].text = ieeSoleData.heelRPre.ToString();

            LeftSampleValue.text = ieeSoleData.timeStamp.ToString();
            LeftSoleEnTempSensorValue.text = ieeSoleData.temp.ToString();
            LeftSoleAcceSensorValue.text = "(" + ieeSoleData.accX.ToString() + ", " + ieeSoleData.accY.ToString() + ", " + ieeSoleData.accZ.ToString() + ")";
            LeftSoleGyroSensorValue.text = "(" + ieeSoleData.gyroX.ToString() + ", " + ieeSoleData.gyroY.ToString() + ", " + ieeSoleData.gyroZ.ToString() + ")";
            LeftSoleMagSensorValue.text = "(" + ieeSoleData.magX.ToString() + ", " + ieeSoleData.magY.ToString() + ", " + ieeSoleData.magZ.ToString() + ")";

            //String acce = "";
            //acce += "(" + (Math.Round(ieeSoleData.convertAccelerationToGravity(ieeSoleData.accX), 0)).ToString() + ", ";
            //acce += (Math.Round(ieeSoleData.convertAccelerationToGravity(ieeSoleData.accY), 0)).ToString() + ", ";
            //acce += (Math.Round(ieeSoleData.convertAccelerationToGravity(ieeSoleData.accZ), 0)).ToString() + ")";
            //LeftSoleAcceSensorValue.text = acce;

            //String gyro = "";
            //gyro += "(" + (Math.Round(ieeSoleData.convertGyroscopeToAngularRate(ieeSoleData.gyroX), 0)).ToString() + ", ";
            //gyro += (Math.Round(ieeSoleData.convertGyroscopeToAngularRate(ieeSoleData.gyroY), 0)).ToString() + ", ";
            //gyro += (Math.Round(ieeSoleData.convertGyroscopeToAngularRate(ieeSoleData.gyroZ), 0)).ToString() + ")";
            //LeftSoleGyroSensorValue.text = gyro;

            //String mag = "";
            //mag += "(" + (Math.Round(ieeSoleData.convertMagneticFluxDensity(ieeSoleData.magX), 0)).ToString() + ", ";
            //mag += (Math.Round(ieeSoleData.convertMagneticFluxDensity(ieeSoleData.magY), 0)).ToString() + ", ";
            //mag += (Math.Round(ieeSoleData.convertMagneticFluxDensity(ieeSoleData.magZ), 0)).ToString() + ")";
            //LeftSoleMagSensorValue.text = mag;

            LeftSoleBatteryValue.text = MainApp.MyPressuresManager.IeeSoleDataReceiver.LeftSoleBattery.ToString();
            LeftSoleFrequencyValue.text = getFrequencyStr( MainApp.MyPressuresManager.IeeSoleDataReceiver.LeftFrequency);
        }
        else if (ieeSoleData.side == (int)FootSide.RIGHT)
        {
            if (SensorsR == null || SensorValueTextsR == null || SensorsR.Count != IeeSoleConsts.SENSORS_COUNT || SensorValueTextsR.Count != IeeSoleConsts.SENSORS_COUNT)
            {
                Debug.LogError("Invalid SensorsR or SensorValueTextsR, please check ... ");
            }

            SensorsR[0].color = convertColor(ieeSoleData.halluxPre);
            SensorsR[1].color = convertColor(ieeSoleData.toesPre);
            SensorsR[2].color = convertColor(ieeSoleData.met1Pre);
            SensorsR[3].color = convertColor(ieeSoleData.met3Pre);
            SensorsR[4].color = convertColor(ieeSoleData.met5Pre);
            SensorsR[5].color = convertColor(ieeSoleData.archPre);
            SensorsR[6].color = convertColor(ieeSoleData.heelLPre);
            SensorsR[7].color = convertColor(ieeSoleData.heelRPre);

            SensorValueTextsR[0].text = ieeSoleData.halluxPre.ToString();
            SensorValueTextsR[1].text = ieeSoleData.toesPre.ToString();
            SensorValueTextsR[2].text = ieeSoleData.met1Pre.ToString();
            SensorValueTextsR[3].text = ieeSoleData.met3Pre.ToString();
            SensorValueTextsR[4].text = ieeSoleData.met5Pre.ToString();
            SensorValueTextsR[5].text = ieeSoleData.archPre.ToString();
            SensorValueTextsR[6].text = ieeSoleData.heelLPre.ToString();
            SensorValueTextsR[7].text = ieeSoleData.heelRPre.ToString();

            RightSampleValue.text = ieeSoleData.timeStamp.ToString();
            RightSoleEnTempSensorValue.text = ieeSoleData.temp.ToString();
            RightSoleAcceSensorValue.text = "(" + ieeSoleData.accX.ToString() + ", " + ieeSoleData.accY.ToString() + ", " + ieeSoleData.accZ.ToString() + ")";
            RightSoleGyroSensorValue.text = "(" + ieeSoleData.gyroX.ToString() + ", " + ieeSoleData.gyroY.ToString() + ", " + ieeSoleData.gyroZ.ToString() + ")";
            RightSoleMagSensorValue.text = "(" + ieeSoleData.magX.ToString() + ", " + ieeSoleData.magY.ToString() + ", " + ieeSoleData.magZ.ToString() + ")";

            RightSoleBatteryValue.text = MainApp.MyPressuresManager.IeeSoleDataReceiver.RightSoleBattery.ToString();
            RightSoleFrequencyValue.text = getFrequencyStr( MainApp.MyPressuresManager.IeeSoleDataReceiver.RightFrequency);
        }
        else
        {
            Debug.LogError(this.gameObject.name + " invalid IEE sole side " + ieeSoleData.side);
        }
    }

    private Color convertColor(int pressure)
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

    private String getFrequencyStr(int value)
    {
        if (value == 0)
        {
            return "25";
        } else if (value == 1)
        {
            return "100";
        }
        else if (value == 2)
        {
            return "200";
        }
        else if (value == 3)
        {
            return "500";
        }
        else
        {
            return "-";
        }
    }
}
