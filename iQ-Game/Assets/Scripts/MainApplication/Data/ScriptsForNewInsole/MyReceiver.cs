using System;
using System.Collections.Generic;
using UnityEngine;

public partial class MyReceiver : MonoBehaviour, IMyDialogCallback
{
    public MyDialogManager MyDialogManager;
    public const int LEFT = 1;
    public const int RIGHT = 2;
    public const int PRES_SENSORS_NUM = 9;
    public const int ACCE_SENSORS_NUM = 3;


    public string className = "com.Kenp.MyPlugin.MyPluginClass";
    //public Text callbackText = null;
    //public Text resultText = null;
    private AndroidJavaObject pluginObject = null;

    //public Text leftInsoleText = null;
    //public Text rightInsoleText = null;


    public Sole.SoleData Sole1DataSaver = new Sole.SoleData();
    public Sole.SoleData2 Sole2DataSaver = new Sole.SoleData2();
    public bool ignoreClass = false;
    //for the new version, every insole has 9 pressure sensors, one temperature sensor, and a three-g acceleration sensor
    private Sole.SoleSensorData oSensorMTK1Right = null;
    private Sole.SoleSensorData oSensorMTK2Right = null;
    private Sole.SoleSensorData oSensorMTK3Right = null;
    private Sole.SoleSensorData oSensorMTK4Right = null;
    private Sole.SoleSensorData oSensorMTK5Right = null;
    private Sole.SoleSensorData oSensorMTK6Right = null;
    private Sole.SoleSensorData oSensorC1Right = null;
    private Sole.SoleSensorData oSensorC2Right = null;
    private Sole.SoleSensorData oSensorC3Right = null;
    private Sole.SoleSensorData oSensorC4Right = null;

    private Sole.SoleSensorData oSensorMTK1Left = null;
    private Sole.SoleSensorData oSensorMTK2Left = null;
    private Sole.SoleSensorData oSensorMTK3Left = null;
    private Sole.SoleSensorData oSensorMTK4Left = null;
    private Sole.SoleSensorData oSensorMTK5Left = null;
    private Sole.SoleSensorData oSensorMTK6Left = null;
    private Sole.SoleSensorData oSensorC1Left = null;
    private Sole.SoleSensorData oSensorC2Left = null;
    private Sole.SoleSensorData oSensorC3Left = null;
    private Sole.SoleSensorData oSensorC4Left = null;
    /************Insole data variables***********/
    private float[] aPressuresLeft;
    private float[] aAccelerationsLeft;
    private float temp1Left = 0.0f;
    private float tempELeft = 0.0f;
    private float batteryLeft = 0.0f;

    private float[] aPressuresRight;
    private float[] aAccelerationsRight;
    private float temp1Right = 0.0f;
    private float tempERight = 0.0f;
    private float batteryRight = 0.0f;

    private long insoleDataFame = 0;
    private long lastInsoleDataFame = -11;
    private float dataRepeatedTime = 0.0f;
    public float iTimeInGame = 0;
    public int Received_Insoledata_Num = 0;
    /*******************Insole Battery Check*******************/
    public InsoleDialogHandler insoleDialogHandler;
    public int testResumeFlag;

    int s = 0;
    void Awake()
    {
        if (MyDialogManager == null)
        {
            MyDialogManager = GameObject.Find("DialogManager").GetComponent<MyDialogManager>();
        }
    }

    void Start()
    {
        testResumeFlag = 0;
        if (Sole1DataSaver == null)
        {
            Sole1DataSaver = new Sole.SoleData();
        }
        DataReceiver_Initialization();

        try
        {
            insoleDialogHandler = GameObject.Find("InsoleDialogPanel").GetComponentInChildren<InsoleDialogHandler>();
        }
        catch (Exception ex)
        {
            //Debug.LogException(ex, this);
        }
    }

    private void Update()
    {
        //FootAreas_InputData_Receiver_fun();
        iTimeInGame = Time.time;

        if (testResumeFlag == 1)
        {
            PluginCallBack(INTERRUPTED_CONNECTION);
            testResumeFlag = 0;
        }
        else if (testResumeFlag == 2)
        {
            PluginCallBack(CONNECTION_STARTED);
            testResumeFlag = 0;
        }

    }


    public void DataReceiver_Initialization()
    {
        ignoreClass = false;
#if UNITY_EDITOR
        ignoreClass = true;
#endif
        try
        {
            if (!ignoreClass)
            {
                // Access the android java receiver we made
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
                //pluginObject.Call<bool>("registerInsoleDataBR");
                //pluginObject.Call("SayHello");
                //resultText.text = pluginObject.Call<int>("CalculateAdd", 22, 33).ToString();  // We call our java class function to create our MyReceiver java object
            }
            else
            {
                Debug.LogError("Data Receiver is ignored on this platform: " + Application.platform);
            }

            Debug.Log( this.gameObject.name + "Thorsis insole plugin was initialized successfully ...");
        } catch (Exception e)
        {
            Debug.LogError(" Error by initializing the insole data receiver -> " + e);
        }
    }

    public void StopReceiver()
    {
        if (!ignoreClass)
        {
            if (pluginObject != null)
            {
                //pluginObject.Call<bool>("unregisterInsoleDataBR");
                pluginObject.Call("DestroyInstance");
            }
        }
    }


    /************Plugin Supported Methods*****************/
    //public long getInsoleDataFame()

    //public int[] getaPressuresLeft()

    //public int[] getaAccelerationsLeft()

    //public float getTemp1Left()

    //public float getTempELeft()

    //public float getBatteryLeft()

    //public int[] getaPressuresRight()

    //public int[] getaAccelerationsRight()

    //public float getTemp1Right()

    //public float getTempERight()

    //public float getBatteryRight()

    /// <summary>
    /// method for PressuresManager to update the sensor values from the Thorsis Insole Plugin
    /// </summary>
    /// <returns> a data packet from the Thorsis Insole V1.0 </returns>
    public Sole.SoleData GetThorsisSole1Data()
    {
        try
        {
            if (ignoreClass)
            {
                // the MyReceiver is ignore since the current platform is not android ...
                return null;
            }

            //create the new instance of JavaClass to avoid the old data storing when new data does not be received

            // Access the android java receiver we made
            pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            //Debug.Log("pluginObject was created.");

            if (pluginObject == null)
            {
                Debug.LogError(this.gameObject.name + ": GetThorsisSole1Data -> Plugin Object is null !");
                return null;
            }

            //then check the new data
            if (pluginObject != null)
            {

                insoleDataFame = pluginObject.Call<long>("getInsoleDataFame");
                //Debug.Log("last frame: " + lastInsoleDataFame + "  new frame" + insoleDataFame + "repeated for " + dataRepeatedTime + "  s");
                if (insoleDataFame == lastInsoleDataFame)
                {
                    dataRepeatedTime += Time.deltaTime;
                    if (dataRepeatedTime > 3.0f)
                    {
                        if (MyDialogManager != null)
                        {
                            MyDialogManager.ShowDialog(DialogRes.SOLE_CONNECTION_STOPPED_DIALOG,
                                DialogRes.SOLE_CONNECTION_STOPPED_HEADLINE,
                                DialogRes.SOLE_CONNECTION_STOPPED_MESSAGE,
                                DialogRes.SOLE_CONNECTION_STOPPED_POSITIVE_BUTTON,
                                DialogRes.SOLE_CONNECTION_STOPPED_NEGATIVE_BUTTON,
                                this);
                        }
                        Debug.LogError("no more data was received after + insoleDataFame: " + insoleDataFame);
                    }
                }
                else
                {
                    //Debug.Log("get new fame data : " + insoleDataFame);
                    lastInsoleDataFame = insoleDataFame;
                    dataRepeatedTime = 0.0f;
                }


                ////Debug.Log("NEW FRAME INSOLE DATA: " + insoleDataFame);

                //aPressuresLeft = pluginObject.Call<int[]>("getaPressuresLeft");
                aPressuresLeft = pluginObject.Call<float[]>("getaPressuresLeft");
                aAccelerationsLeft = pluginObject.Call<float[]>("getaAccelerationsLeft");
                temp1Left = pluginObject.Call<float>("getTemp1Left");
                tempELeft = pluginObject.Call<float>("getTempELeft");
                batteryLeft = pluginObject.Call<float>("getBatteryLeft");

                //aPressuresRight = pluginObject.Call<int[]>("getaPressuresRight");
                aPressuresRight = pluginObject.Call<float[]>("getaPressuresRight");
                aAccelerationsRight = pluginObject.Call<float[]>("getaAccelerationsRight");
                temp1Right = pluginObject.Call<float>("getTemp1Right");
                tempERight = pluginObject.Call<float>("getTempERight");
                batteryRight = pluginObject.Call<float>("getBatteryRight");

                //if (insoleDialogHandler != null)
                //{
                //    insoleDialogHandler.checkBatteryLevel(batteryLeft, batteryRight);
                //}

                oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", aPressuresRight[0], temp1Right, 1, iTimeInGame);
                oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", aPressuresRight[1], temp1Right, 2, iTimeInGame);
                oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", aPressuresRight[2], temp1Right, 3, iTimeInGame);
                oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", aPressuresRight[3], temp1Right, 4, iTimeInGame);
                oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", aPressuresRight[4], temp1Right, 5, iTimeInGame);
                oSensorC1Right = new Sole.SoleSensorData("C1-Right", aPressuresRight[5], temp1Right, 6, iTimeInGame);
                oSensorC2Right = new Sole.SoleSensorData("C2-Right", aPressuresRight[6], temp1Right, 7, iTimeInGame);
                oSensorC3Right = new Sole.SoleSensorData("C3-Right", aPressuresRight[7], temp1Right, 8, iTimeInGame);
                oSensorC4Right = new Sole.SoleSensorData("C4-Right", aPressuresRight[8], temp1Right, 9, iTimeInGame);

                oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", aPressuresLeft[0], temp1Left, 1, iTimeInGame);
                oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", aPressuresLeft[1], temp1Left, 2, iTimeInGame);
                oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", aPressuresLeft[2], temp1Left, 3, iTimeInGame);
                oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", aPressuresLeft[3], temp1Left, 4, iTimeInGame);
                oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", aPressuresLeft[4], temp1Left, 5, iTimeInGame);
                oSensorC1Left = new Sole.SoleSensorData("C1-Left", aPressuresLeft[5], temp1Left, 6, iTimeInGame);
                oSensorC2Left = new Sole.SoleSensorData("C2-Left", aPressuresLeft[6], temp1Left, 7, iTimeInGame);
                oSensorC3Left = new Sole.SoleSensorData("C3-Left", aPressuresLeft[7], temp1Left, 8, iTimeInGame);
                oSensorC4Left = new Sole.SoleSensorData("C4-Left", aPressuresLeft[8], temp1Left, 9, iTimeInGame);

                if (oSensorC1Left != null
                    && oSensorC2Left != null
                    && oSensorC3Left != null
                    && oSensorC4Left != null
                    && oSensorMTK1Left != null
                    && oSensorMTK2Left != null
                    && oSensorMTK3Left != null
                    && oSensorMTK4Left != null
                    && oSensorMTK5Left != null
                    && oSensorC1Right != null
                    && oSensorC2Right != null
                    && oSensorC3Right != null
                    && oSensorC4Right != null
                    && oSensorMTK1Right != null
                    && oSensorMTK2Right != null
                    && oSensorMTK3Right != null
                    && oSensorMTK4Right != null
                    && oSensorMTK5Right != null)
                {
                    List<Sole.SoleSensorData> listSensor = new List<Sole.SoleSensorData>();

                    listSensor.Add(oSensorMTK1Right);
                    listSensor.Add(oSensorMTK2Right);
                    listSensor.Add(oSensorMTK3Right);
                    listSensor.Add(oSensorMTK4Right);
                    listSensor.Add(oSensorMTK5Right);

                    listSensor.Add(oSensorC1Right);
                    listSensor.Add(oSensorC2Right);
                    listSensor.Add(oSensorC3Right);
                    listSensor.Add(oSensorC4Right);

                    listSensor.Add(oSensorMTK1Left);
                    listSensor.Add(oSensorMTK2Left);
                    listSensor.Add(oSensorMTK3Left);
                    listSensor.Add(oSensorMTK4Left);
                    listSensor.Add(oSensorMTK5Left);

                    listSensor.Add(oSensorC1Left);
                    listSensor.Add(oSensorC2Left);
                    listSensor.Add(oSensorC3Left);
                    listSensor.Add(oSensorC4Left);

                    Sole1DataSaver = new Sole.SoleData(listSensor, tempELeft, temp1Left, batteryLeft, tempERight, temp1Right, batteryRight);
                    Sole1DataSaver.updateSoleDataAcceleration(aAccelerationsLeft[0], aAccelerationsLeft[1], aAccelerationsLeft[2], aAccelerationsRight[0], aAccelerationsRight[1], aAccelerationsRight[2]);
                    //rightInsoleText.text = displayInsoleDataToView(insoleDataFame, RIGHT, batteryRight, aPressuresRight, aAccelerationsRight, temp1Right, tempERight);
                    //leftInsoleText.text = displayInsoleDataToView(insoleDataFame, LEFT, batteryLeft, aPressuresLeft, aAccelerationsLeft, temp1Left, tempELeft);
                    ////Debug.Log("right insole-> " + displayInsoleDataToView(insoleDataFame, RIGHT, batteryRight, aPressuresRight, aAccelerationsRight, temp1Right, tempERight));
                    ////Debug.Log("left insole-> " + displayInsoleDataToView(insoleDataFame, LEFT, batteryLeft, aPressuresLeft, aAccelerationsLeft, temp1Left, tempELeft));


                }

                oSensorC1Left = null;
                oSensorC2Left = null;
                oSensorC3Left = null;
                oSensorC4Left = null;
                oSensorMTK1Left = null;
                oSensorMTK2Left = null;
                oSensorMTK3Left = null;
                oSensorMTK4Left = null;
                oSensorMTK5Left = null;
                oSensorC1Right = null;
                oSensorC2Right = null;
                oSensorC3Right = null;
                oSensorC4Right = null;
                oSensorMTK1Right = null;
                oSensorMTK2Right = null;
                oSensorMTK3Right = null;
                oSensorMTK4Right = null;
                oSensorMTK5Right = null;

            }
            return Sole1DataSaver;
        }
        catch (System.Exception MyreceiverException)
        {
            Debug.LogError("sole data receiver could not get an instance of my plugin, assume that the InsoleManager is offline! -> " + MyreceiverException);
            return null;
        }
    }

    /// <summary>
    /// method for PressuresManager to update the sensor values from the Thorsis Insole Plugin
    /// </summary>
    /// <returns> a data packet from the Thorsis Insole V2.0 </returns>
    public Sole.SoleData2 GetThorsisSole2Data()
    {
        try
        {
            if (ignoreClass)
            {
                // the MyReceiver is ignore since the current platform is not android ...
                return null;
            }

            //create the new instance of JavaClass to avoid the old data storing when new data does not be received

            // Access the android java receiver we made
            pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            //Debug.Log("pluginObject was created.");

            if ( pluginObject == null)
            {
                Debug.LogError(this.gameObject.name + ": GetThorsisSole2Data -> Plugin Object is null !");
                return null;
            }

            //then check the new data
            if (pluginObject != null)
            {

                insoleDataFame = pluginObject.Call<long>("getInsoleDataFame");
                //Debug.Log("last frame: " + lastInsoleDataFame + "  new frame" + insoleDataFame + "repeated for " + dataRepeatedTime + "  s");
                if (insoleDataFame == lastInsoleDataFame)
                {
                    dataRepeatedTime += Time.deltaTime;
                    if (dataRepeatedTime > 3.0f)
                    {
                        if (MyDialogManager != null)
                        {
                            MyDialogManager.ShowDialog(DialogRes.SOLE_CONNECTION_STOPPED_DIALOG,
                                DialogRes.SOLE_CONNECTION_STOPPED_HEADLINE,
                                DialogRes.SOLE_CONNECTION_STOPPED_MESSAGE,
                                DialogRes.SOLE_CONNECTION_STOPPED_POSITIVE_BUTTON,
                                DialogRes.SOLE_CONNECTION_STOPPED_NEGATIVE_BUTTON,
                                this);
                        }
                        Debug.LogError("no more data was received after + insoleDataFame: " + insoleDataFame);
                    }
                }
                else
                {
                    //Debug.Log("get new fame data : " + insoleDataFame);
                    lastInsoleDataFame = insoleDataFame;
                    dataRepeatedTime = 0.0f;
                }

                ////Debug.Log("NEW FRAME INSOLE DATA: " + insoleDataFame);

                //aPressuresLeft = pluginObject.Call<int[]>("getaPressuresLeft");
                aPressuresLeft = pluginObject.Call<float[]>("getaPressuresLeft");
                aAccelerationsLeft = pluginObject.Call<float[]>("getaAccelerationsLeft");
                temp1Left = pluginObject.Call<float>("getTemp1Left");
                tempELeft = pluginObject.Call<float>("getTempELeft");
                batteryLeft = pluginObject.Call<float>("getBatteryLeft");

                //aPressuresRight = pluginObject.Call<int[]>("getaPressuresRight");
                aPressuresRight = pluginObject.Call<float[]>("getaPressuresRight");
                aAccelerationsRight = pluginObject.Call<float[]>("getaAccelerationsRight");
                temp1Right = pluginObject.Call<float>("getTemp1Right");
                tempERight = pluginObject.Call<float>("getTempERight");
                batteryRight = pluginObject.Call<float>("getBatteryRight");



                oSensorMTK1Right = new Sole.SoleSensorData("MTK1-Right", aPressuresRight[0], temp1Right, 1, iTimeInGame);
                oSensorMTK2Right = new Sole.SoleSensorData("MTK2-Right", aPressuresRight[1], temp1Right, 2, iTimeInGame);
                oSensorMTK3Right = new Sole.SoleSensorData("MTK3-Right", aPressuresRight[2], temp1Right, 3, iTimeInGame);
                oSensorMTK4Right = new Sole.SoleSensorData("MTK4-Right", aPressuresRight[3], temp1Right, 4, iTimeInGame);
                oSensorMTK5Right = new Sole.SoleSensorData("MTK5-Right", aPressuresRight[4], temp1Right, 5, iTimeInGame);
                oSensorMTK6Right = new Sole.SoleSensorData("MTK6-Right", aPressuresRight[5], temp1Right, 6, iTimeInGame);
                oSensorC1Right = new Sole.SoleSensorData("C1-Right", aPressuresRight[6], temp1Right, 7, iTimeInGame);
                oSensorC2Right = new Sole.SoleSensorData("C2-Right", aPressuresRight[7], temp1Right, 8, iTimeInGame);
                oSensorC3Right = new Sole.SoleSensorData("C3-Right", aPressuresRight[8], temp1Right, 9, iTimeInGame);
                oSensorC4Right = new Sole.SoleSensorData("C4-Right", aPressuresRight[9], temp1Right, 10, iTimeInGame);

                oSensorMTK1Left = new Sole.SoleSensorData("MTK1-Left", aPressuresLeft[0], temp1Left, 1, iTimeInGame);
                oSensorMTK2Left = new Sole.SoleSensorData("MTK2-Left", aPressuresLeft[1], temp1Left, 2, iTimeInGame);
                oSensorMTK3Left = new Sole.SoleSensorData("MTK3-Left", aPressuresLeft[2], temp1Left, 3, iTimeInGame);
                oSensorMTK4Left = new Sole.SoleSensorData("MTK4-Left", aPressuresLeft[3], temp1Left, 4, iTimeInGame);
                oSensorMTK5Left = new Sole.SoleSensorData("MTK5-Left", aPressuresLeft[4], temp1Left, 5, iTimeInGame);
                oSensorMTK6Left = new Sole.SoleSensorData("MTK6-Left", aPressuresLeft[5], temp1Left, 6, iTimeInGame);
                oSensorC1Left = new Sole.SoleSensorData("C1-Left", aPressuresLeft[6], temp1Left, 7, iTimeInGame);
                oSensorC2Left = new Sole.SoleSensorData("C2-Left", aPressuresLeft[7], temp1Left, 8, iTimeInGame);
                oSensorC3Left = new Sole.SoleSensorData("C3-Left", aPressuresLeft[8], temp1Left, 9, iTimeInGame);
                oSensorC4Left = new Sole.SoleSensorData("C4-Left", aPressuresLeft[9], temp1Left, 10, iTimeInGame);

                if (oSensorC1Left != null
                    && oSensorC2Left != null
                    && oSensorC3Left != null
                    && oSensorC4Left != null
                    && oSensorMTK1Left != null
                    && oSensorMTK2Left != null
                    && oSensorMTK3Left != null
                    && oSensorMTK4Left != null
                    && oSensorMTK5Left != null
                    && oSensorMTK6Left != null
                    && oSensorC1Right != null
                    && oSensorC2Right != null
                    && oSensorC3Right != null
                    && oSensorC4Right != null
                    && oSensorMTK1Right != null
                    && oSensorMTK2Right != null
                    && oSensorMTK3Right != null
                    && oSensorMTK4Right != null
                    && oSensorMTK5Right != null
                    && oSensorMTK6Right != null)
                {
                    List<Sole.SoleSensorData> listSensor = new List<Sole.SoleSensorData>();

                    listSensor.Add(oSensorMTK1Right);
                    listSensor.Add(oSensorMTK2Right);
                    listSensor.Add(oSensorMTK3Right);
                    listSensor.Add(oSensorMTK4Right);
                    listSensor.Add(oSensorMTK5Right);
                    listSensor.Add(oSensorMTK6Right);

                    listSensor.Add(oSensorC1Right);
                    listSensor.Add(oSensorC2Right);
                    listSensor.Add(oSensorC3Right);
                    listSensor.Add(oSensorC4Right);

                    listSensor.Add(oSensorMTK1Left);
                    listSensor.Add(oSensorMTK2Left);
                    listSensor.Add(oSensorMTK3Left);
                    listSensor.Add(oSensorMTK4Left);
                    listSensor.Add(oSensorMTK5Left);
                    listSensor.Add(oSensorMTK6Left);

                    listSensor.Add(oSensorC1Left);
                    listSensor.Add(oSensorC2Left);
                    listSensor.Add(oSensorC3Left);
                    listSensor.Add(oSensorC4Left);

                    Sole2DataSaver = new Sole.SoleData2(listSensor, tempELeft, batteryLeft, tempERight, batteryRight);
                    Sole2DataSaver.updateSoleDataAcceleration(aAccelerationsLeft[0], aAccelerationsLeft[1], aAccelerationsLeft[2], aAccelerationsRight[0], aAccelerationsRight[1], aAccelerationsRight[2]);
                }

                oSensorC1Left = null;
                oSensorC2Left = null;
                oSensorC3Left = null;
                oSensorC4Left = null;
                oSensorMTK1Left = null;
                oSensorMTK2Left = null;
                oSensorMTK3Left = null;
                oSensorMTK4Left = null;
                oSensorMTK5Left = null;
                oSensorC1Right = null;
                oSensorC2Right = null;
                oSensorC3Right = null;
                oSensorC4Right = null;
                oSensorMTK1Right = null;
                oSensorMTK2Right = null;
                oSensorMTK3Right = null;
                oSensorMTK4Right = null;
                oSensorMTK5Right = null;

            }
            return Sole2DataSaver;
        }
        catch (System.Exception MyreceiverException)
        {
            Debug.LogError("sole data receiver could not get an instance of my plugin, assume that the InsoleManager is offline! -> " + MyreceiverException);
            return null;
        }
    }


    private string displayInsoleDataToView(long frame, int footSide, float battery, float[] pressures, int[] accelerations, float temp_1, float temp_E)
    {
        string str = "";
        str += "frame: " + frame + "\r\n";
        if (footSide == LEFT)
        {
            str += "footSide: " + "LEFT" + "\r\n";
        }
        else if (footSide == RIGHT)
        {
            str += "footSide: " + "RIGHT" + "\r\n";
        }
        str += "battery: " + battery.ToString("00.00") + "\r\n";
        str += "pressure 1: " + pressures[0].ToString("00.00") + "\r\n";
        str += "pressure 2: " + pressures[1].ToString("00.00") + "\r\n";
        str += "pressure 3: " + pressures[2].ToString("00.00") + "\r\n";
        str += "pressure 4: " + pressures[3].ToString("00.00") + "\r\n";
        str += "pressure 5: " + pressures[4].ToString("00.00") + "\r\n";
        str += "pressure 6: " + pressures[5].ToString("00.00") + "\r\n";
        str += "pressure 7: " + pressures[6].ToString("00.00") + "\r\n";
        str += "pressure 8: " + pressures[7].ToString("00.00") + "\r\n";
        str += "pressure 9: " + pressures[8].ToString("00.00") + "\r\n";
        str += "acceleration x: " + accelerations[0] + "\r\n";
        str += "acceleration y: " + accelerations[1] + "\r\n";
        str += "acceleration z: " + accelerations[2] + "\r\n";
        str += "temp1: " + temp_1.ToString("00.00") + "\r\n";
        str += "tempE: " + temp_E.ToString("00.00") + "\r\n";
        return str;

    }


    private const String INTERRUPTED_CONNECTION = "interrupted connection";
    private const String CONNECTION_STARTED = "connection started";
    private const String LOW_BATTERY_LEFT = "low battery left";
    private const String LOW_BATTERY_RIGHT = "low battery right";

    /**
     * A callback function of the plugin supported method: SayHello()/UnityPlayer.UnitySendMessage
     * It receives a string from the plugin
     */
    public void PluginCallBack(String callBack)
    {
        Debug.Log(callBack);
        switch (callBack)
        {
            case INTERRUPTED_CONNECTION:
                Time.timeScale = 0.0f;
                break;
            case CONNECTION_STARTED:
                Time.timeScale = 1.0f;
                if (insoleDialogHandler != null)
                {
                    insoleDialogHandler.gameResumeAfterSeconds(4);
                }
                break;
            case LOW_BATTERY_LEFT:
                Time.timeScale = 0.0f;
                break;
            case LOW_BATTERY_RIGHT:
                Time.timeScale = 0.0f;
                break;
            default:break;       
        }
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        dataRepeatedTime = 0.0f;
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
    }
}


public partial class MyReceiver : MonoBehaviour, IMyDialogCallback
{
    public void showToastByPlugin(string message, int length)
    {
        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            }
            if (pluginObject == null)
            {
                Debug.LogError("pluginObject is null");
                return;
            }
        }
        catch(Exception e)
        {
            Debug.LogError("pluginObject is null");
            return;
        }
       
        //Method: public void ShowToast(String message, int length)
        //It toasts the provided message with two displaying duration ( the third argu. ->  1: LONG or 0: SHORT)
        pluginObject.Call("ShowToast", message, length);
        pluginObject.Call("PushCustomizedDialog", "This is a test title", "This a test message from Unity...", "positive text", "negative text", false, "customizedDialogCallback");

    }


    private void supportedMethods()
    {
        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            }
            if (pluginObject == null)
            {
                Debug.LogError("pluginObject is null");
                return;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("pluginObject is null");
            return;
        }

        /**
         * Method: public void SayHello()
         * It will transfer a string "Hello Unity!" by calling the function "PluginCallBack" below
         */
        pluginObject.Call("SayHello");

        /**
         * Method: public int CalculateAdd(int one, int another)
         * It will display the sum of two values in a dialog
         */
        pluginObject.Call<int>("CalculateAdd", 4, 5);

        /** 
         * Method: public void ShowToast(String message, int length)
         * It toasts the provided message with two displaying duration ( the third argu. ->  1: LONG or 0: SHORT)
         */
        pluginObject.Call("ShowToast", "This a test message from Unity...", 1);

        /**
         * Method: public void PushCustomizedDialog(String title, String message, final String positiveBtn, String negativeBtn, boolean cancelable, final String dialogCallback)
         * It shows a dialog with the provided title, message, positive/negative buttons, and calls the function "customizedDialogCallback" when the positive or negative button is clicked...
         */
        pluginObject.Call("PushCustomizedDialog", "This is a test title", "This a test message from Unity...", "positive text", "negative text", false, "customizedDialogCallback");

    }

    /**
     * A callback function of the plugin supported method: PushCustomizedDialog
     * It receives a string "positive" if the positive button is clicked by the user,
     * Otherwise, a string "negative"...
     */
    public void customizedDialogCallback(string clickedButton)
    {
        Debug.Log(clickedButton + " was clicked by the user! ");
    }
}


