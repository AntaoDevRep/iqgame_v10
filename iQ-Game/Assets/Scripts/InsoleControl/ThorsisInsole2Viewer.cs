using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThorsisInsole2Viewer : Insole_Control_Element
{
    [Header("Sensor value texts of the left insole")]
    public Text LeftSoleMtk1SensorValue;
    public Text LeftSoleMtk2SensorValue;
    public Text LeftSoleMtk3SensorValue;
    public Text LeftSoleMtk4SensorValue;
    public Text LeftSoleMtk5SensorValue;
    public Text LeftSoleMtk6SensorValue;
    public Text LeftSoleCal1SensorValue;
    public Text LeftSoleCal2SensorValue;
    public Text LeftSoleCal3SensorValue;
    public Text LeftSoleCal4SensorValue;
    public Text LeftSoleEnTempSensorValue;
    public Text LeftSoleAcceSensorValue;
    public Text LeftSoleBatteryValue;

    [Header("Sensor value texts of the right insole")]
    public Text RightSoleMtk1SensorValue;
    public Text RightSoleMtk2SensorValue;
    public Text RightSoleMtk3SensorValue;
    public Text RightSoleMtk4SensorValue;
    public Text RightSoleMtk5SensorValue;
    public Text RightSoleMtk6SensorValue;
    public Text RightSoleCal1SensorValue;
    public Text RightSoleCal2SensorValue;
    public Text RightSoleCal3SensorValue;
    public Text RightSoleCal4SensorValue;
    public Text RightSoleEnTempSensorValue;
    public Text RightSoleAcceSensorValue;
    public Text RightSoleBatteryValue;

    [Header("Sensor symbols of the left insole")]
    public Image LeftSoleMtk1SensorImage;
    public Image LeftSoleMtk2SensorImage;
    public Image LeftSoleMtk3SensorImage;
    public Image LeftSoleMtk4SensorImage;
    public Image LeftSoleMtk5SensorImage;
    public Image LeftSoleMtk6SensorImage;
    public Image LeftSoleCal1SensorImage;
    public Image LeftSoleCal2SensorImage;
    public Image LeftSoleCal3SensorImage;
    public Image LeftSoleCal4SensorImage;

    [Header("Sensor symbols of the right insole")]
    public Image RightSoleMtk1SensorImage;
    public Image RightSoleMtk2SensorImage;
    public Image RightSoleMtk3SensorImage;
    public Image RightSoleMtk4SensorImage;
    public Image RightSoleMtk5SensorImage;
    public Image RightSoleMtk6SensorImage;
    public Image RightSoleCal1SensorImage;
    public Image RightSoleCal2SensorImage;
    public Image RightSoleCal3SensorImage;
    public Image RightSoleCal4SensorImage;

    private bool Enabled = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Enabled)
        {
            ShowSoleData(MainApp.MyPressuresManager.InsoleDataV2);
        }
    }

    public void StartDisplay()
    {
        Enabled = true;
    }

    public void StopDisplay()
    {
        Enabled = false;
    }

    /// <summary>
    /// show the sensor data based on the given sole data
    /// </summary>
    /// <param name="soleData"></param>
    public void ShowSoleData(Sole.SoleData2 soleData)
    {
        if (soleData == null)
        {
            Debug.LogError(this.gameObject.name + " sole data is null ");
            return;
        }

        if (soleData.GetlSensorDataList == null || soleData.GetlSensorDataList.Count == 0)
        {
            Debug.LogError(this.gameObject.name + " sensor data list is empty ");
            return;
        }

        LeftSoleMtk1SensorValue.text = (Math.Round(soleData.GetLeftMtk1Pres(), 1)).ToString();
        LeftSoleMtk2SensorValue.text = (Math.Round(soleData.GetLeftMtk2Pres(), 1)).ToString();
        LeftSoleMtk3SensorValue.text = (Math.Round(soleData.GetLeftMtk3Pres(), 1)).ToString();
        LeftSoleMtk4SensorValue.text = (Math.Round(soleData.GetLeftMtk4Pres(), 1)).ToString();
        LeftSoleMtk5SensorValue.text = (Math.Round(soleData.GetLeftMtk5Pres(), 1)).ToString();
        LeftSoleMtk6SensorValue.text = (Math.Round(soleData.GetLeftMtk6Pres(), 1)).ToString();
        LeftSoleCal1SensorValue.text = (Math.Round(soleData.GetLeftC1Pres(), 1)).ToString();
        LeftSoleCal2SensorValue.text = (Math.Round(soleData.GetLeftC2Pres(), 1)).ToString();
        LeftSoleCal3SensorValue.text = (Math.Round(soleData.GetLeftC3Pres(), 1)).ToString();
        LeftSoleCal4SensorValue.text = (Math.Round(soleData.GetLeftC4Pres(), 1)).ToString();
        LeftSoleEnTempSensorValue.text = (Math.Round(soleData.GetfLeftInsoleEnvironmentTemperature, 1)).ToString();
        LeftSoleAcceSensorValue.text = "(" + (Math.Round(soleData.GetLeftInsoleAcceX, 1)).ToString() + ", " + (Math.Round(soleData.GetLeftInsoleAcceY, 1)).ToString() + ", " + (Math.Round(soleData.GetLeftInsoleAcceZ, 1)).ToString() + ")";
        LeftSoleBatteryValue.text = (Math.Round(soleData.GetLeftBattery(), 1)).ToString();

        RightSoleMtk1SensorValue.text = (Math.Round(soleData.GetRightMtk1Pres(), 1)).ToString();
        RightSoleMtk2SensorValue.text = (Math.Round(soleData.GetRightMtk2Pres(), 1)).ToString();
        RightSoleMtk3SensorValue.text = (Math.Round(soleData.GetRightMtk3Pres(), 1)).ToString();
        RightSoleMtk4SensorValue.text = (Math.Round(soleData.GetRightMtk4Pres(), 1)).ToString();
        RightSoleMtk5SensorValue.text = (Math.Round(soleData.GetRightMtk5Pres(), 1)).ToString();
        RightSoleMtk6SensorValue.text = (Math.Round(soleData.GetRightMtk6Pres(), 1)).ToString();
        RightSoleCal1SensorValue.text = (Math.Round(soleData.GetRightC1Pres(), 1)).ToString();
        RightSoleCal2SensorValue.text = (Math.Round(soleData.GetRightC2Pres(), 1)).ToString();
        RightSoleCal3SensorValue.text = (Math.Round(soleData.GetRightC3Pres(), 1)).ToString();
        RightSoleCal4SensorValue.text = (Math.Round(soleData.GetRightC4Pres(), 1)).ToString();
        RightSoleEnTempSensorValue.text = (Math.Round(soleData.GetfRightInsoleEnvironmentTemperature, 1)).ToString();
        RightSoleAcceSensorValue.text = "(" + (Math.Round(soleData.GetRightInsoleAcceX, 1)).ToString() + ", " + (Math.Round(soleData.GetRightInsoleAcceY, 1)).ToString() + ", " + (Math.Round(soleData.GetRightInsoleAcceZ, 1)).ToString() + ")";
        RightSoleBatteryValue.text = (Math.Round(soleData.GetRightBattery(), 1)).ToString();

        LeftSoleMtk1SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftMtk1Pres());
        LeftSoleMtk2SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftMtk2Pres());
        LeftSoleMtk3SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftMtk3Pres());
        LeftSoleMtk4SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftMtk4Pres());
        LeftSoleMtk5SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftMtk5Pres());
        LeftSoleMtk6SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftMtk6Pres());
        LeftSoleCal1SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftC1Pres());
        LeftSoleCal2SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftC2Pres());
        LeftSoleCal3SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftC3Pres());
        LeftSoleCal4SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetLeftC4Pres());

        RightSoleMtk1SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightMtk1Pres());
        RightSoleMtk2SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightMtk2Pres());
        RightSoleMtk3SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightMtk3Pres());
        RightSoleMtk4SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightMtk4Pres());
        RightSoleMtk5SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightMtk5Pres());
        RightSoleMtk6SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightMtk6Pres());
        RightSoleCal1SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightC1Pres());
        RightSoleCal2SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightC2Pres());
        RightSoleCal3SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightC3Pres());
        RightSoleCal4SensorImage.color = convertThorsisSoleV2SensorValueColor(soleData.GetRightC4Pres());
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

    /// <summary>
    /// Event function of the next button, which loads the Main Manu after all soles are connected
    /// </summary>
    public void OnNextButtonClicked()
    {
        if (MainApp.MyPluginHelper == null)
        {
            MainApp.MyPluginHelper = FindObjectOfType<PluginHelper>();
        }

        String insole1_name = MainApp.MyPluginHelper.getPairedInsoleIds(0);
        String insole2_name = MainApp.MyPluginHelper.getPairedInsoleIds(1);

        String insole1_mac = MainApp.MyPluginHelper.getPairedInsoleInfo(0);
        String insole2_mac = MainApp.MyPluginHelper.getPairedInsoleInfo(1);
        Debug.Log(this.gameObject.name + " connected to Thorsis insole (V2) : " + insole1_name + " (" + insole1_mac + ")  and " + insole2_name + " (" + insole2_mac + ")");
        MyInsoleControlApp.Controller.InsolesConnectedAndLoadMainMenu(insole1_name, insole2_name, insole1_mac, insole2_mac);
    }
}
