using System;
using System.Collections.Generic;
using UnityEngine;

// deprecated 
public partial class InsolesManager : MonoBehaviour
{
    public const int NO_TEST = 0;
    public const int BALLOON_TEST = 1;
    public const int APPLE_TEST = 2;
    public const int COLOR_TEST = 3;
    private const int PRESSURESENSORSNUM = 18;

    public const float BatteryAlarmValue = 3.2f;

    public MyReceiver myInsoleDataReceiver;
    public Sole.SoleData insoleData;
    public BFS_Model bfs_model;
    public AFS_Model afs_model;
    public FBS_2_Model fbs_model;

    public int status;

    public bool bInsolesStatusIgnoredFlag;

    public GameObject gInsoleManagerPanel;
    // Use this for initialization
    void Start()
    {
        initVariables();
    }

    // Update is called once per frame
    void Update()
    {

        updateInsoleData(status);
        if (!bInsolesStatusIgnoredFlag)
        {
            checkBatteryLevel(insoleData);
            updateUIElements(insoleData);
        }
    }

    private void initVariables()
    {
        try
        {
            if (gInsoleManagerPanel != null)
            {
                gInsoleManagerPanel.SetActive(false);
            }

            status = NO_TEST;

            bInsolesStatusIgnoredFlag = false;

            bfs_model = GameObject.Find("MainApplication").GetComponentInChildren<BFS_Model>();
            if (bfs_model != null)
            {
                //insoleData = bfs_model.InsoleData;
                status = BALLOON_TEST;
            }

            afs_model = GameObject.Find("MainApplication").GetComponentInChildren<AFS_Model>();
            if (afs_model != null)
            {
                //insoleData = afs_model.InsoleData;
                status = APPLE_TEST;
            }


            fbs_model = GameObject.Find("MainApplication").GetComponentInChildren<FBS_2_Model>();
            if (fbs_model != null)
            {
                //insoleData = fbs_model.InsoleData;
                status = COLOR_TEST;
            }

            if (bfs_model == null && afs_model == null && fbs_model == null)
            {
                status = NO_TEST;
                myInsoleDataReceiver = GameObject.Find("MainApplication").GetComponentInChildren<MyReceiver>();
                if (myInsoleDataReceiver != null)
                {
                    myInsoleDataReceiver.DataReceiver_Initialization();
                }
            }
        }
        catch (Exception ex)
        {
            //Debug.LogError(ex);
        }
    }

    private void updateInsoleData(int testStatus)
    {
        switch (testStatus)
        {
            case NO_TEST:
                if (myInsoleDataReceiver != null)
                {
                    insoleData = myInsoleDataReceiver.GetThorsisSole1Data();
                }
                break;

            case BALLOON_TEST:
                if (bfs_model != null)
                {
                    //insoleData = bfs_model.InsoleData;
                }
                break;

            case APPLE_TEST:
                if (afs_model != null)
                {
                    //insoleData = afs_model.InsoleData;
                }
                break;

            case COLOR_TEST:
                if (fbs_model != null)
                {
                    //insoleData = fbs_model.InsoleData;
                }
                break;
        }
    }

    private void checkBatteryLevel(Sole.SoleData data)
    {
        if (data != null)
        {
            if (data.GetfLeftBatteryPower < BatteryAlarmValue || data.GetfRightBatteryPower < BatteryAlarmValue)
            {
                if (gInsoleManagerPanel != null)
                {
                    gInsoleManagerPanel.SetActive(true);
                    if (tConsole != null)
                    {
                        tConsole.text = "low battery level, please charge the insoles...";
                    }
                }
            }
        }
    }
}


public partial class InsolesManager : MonoBehaviour
{
    //UI elements
    public List<GameObject> lSensorCirclePoints = new List<GameObject>();
    public List<GameObject> lSensorColumns = new List<GameObject>();
    public List<TextMesh> lSensorValues = new List<TextMesh>();
    public TextMesh gLeftBattery;
    public TextMesh gRightBattery;
    public TextMesh tLeftMtkValue;
    public TextMesh tRightMtkValue;
    public TextMesh tLeftHeelValue;
    public TextMesh tRightHeelValue;
    public TextMesh tConsole;


    private void updateUIElements(Sole.SoleData soleData)
    {
        if (soleData != null && soleData.GetlSensorDataList.Count == PRESSURESENSORSNUM)
        {
            if (lSensorCirclePoints != null && lSensorValues.Count == PRESSURESENSORSNUM)
            {
                for (int index = 0; index < soleData.GetlSensorDataList.Count; index++)
                {
                    lSensorValues[index].text = soleData.GetlSensorDataList[index].ToString();
                }
            }

            if (gLeftBattery != null)
            {
                gLeftBattery.text = soleData.GetfLeftBatteryPower.ToString();
            }

            if (gRightBattery != null)
            {
                gRightBattery.text = soleData.GetfRightBatteryPower.ToString();
            }

            if (tConsole != null)
            {
                tConsole.text = "normal insole data";
            }

            if (tLeftMtkValue != null)
            {
                tLeftMtkValue.text = soleData.GetLeftFrontAverageValue.ToString();
            }

            if (tRightMtkValue != null)
            {
                tRightMtkValue.text = soleData.GetRightFrontAverageValue.ToString();
            }

            if (tLeftHeelValue != null)
            {
                tLeftHeelValue.text = soleData.GetLeftBackAverageValue.ToString();
            }

            if (tRightHeelValue != null)
            {
                tRightHeelValue.text = soleData.GetRightBackAverageValue.ToString();
            }
        }
    }
}