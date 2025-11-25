using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PluginManager : MonoBehaviour
{
    public const int LEFT = 1;
    public const int RIGHT = 2;
    public const int PRES_SENSORS_NUM = 9;
    public const int ACCE_SENSORS_NUM = 3;


    public string className = "com.Kenp.MyPlugin.MyPluginClass";
    public Text callbackText = null;
    public Text resultText = null;
    private AndroidJavaObject pluginObject = null;

    public Text leftInsoleText = null;
    public Text rightInsoleText = null;


    public Sole.SoleData SoledataSaver = new Sole.SoleData();
    public bool ignoreClass = false;
    //variables from the insole
    private float fBattery;
    private float fTemp1;
    private float fTempE;
    private long lFrame;
    private int iFootSide; //left=1, right=2
    private int[] aPressure;
    private int[] aAccelerations; //x,y,z
    //for the new version, every insole has 9 pressure sensors, one temperature sensor, and a three-g acceleration sensor
    private Sole.SoleSensorData oSensorMTK1Right = null;
    private Sole.SoleSensorData oSensorMTK2Right = null;
    private Sole.SoleSensorData oSensorMTK3Right = null;
    private Sole.SoleSensorData oSensorMTK4Right = null;
    private Sole.SoleSensorData oSensorMTK5Right = null;
    private Sole.SoleSensorData oSensorC1Right = null;
    private Sole.SoleSensorData oSensorC2Right = null;
    private Sole.SoleSensorData oSensorC3Right = null;
    private Sole.SoleSensorData oSensorC4Right = null;

    private Sole.SoleSensorData oSensorMTK1Left = null;
    private Sole.SoleSensorData oSensorMTK2Left = null;
    private Sole.SoleSensorData oSensorMTK3Left = null;
    private Sole.SoleSensorData oSensorMTK4Left = null;
    private Sole.SoleSensorData oSensorMTK5Left = null;
    private Sole.SoleSensorData oSensorC1Left = null;
    private Sole.SoleSensorData oSensorC2Left = null;
    private Sole.SoleSensorData oSensorC3Left = null;
    private Sole.SoleSensorData oSensorC4Left = null;
    /************Insole data variables***********/
    private float[] aPressuresLeft;
    private int[] aAccelerationsLeft;
    private float temp1Left = 0.0f;
    private float tempELeft = 0.0f;
    private float batteryLeft = 0.0f;

    private float[] aPressuresRight;
    private int[] aAccelerationsRight;
    private float temp1Right = 0.0f;
    private float tempERight = 0.0f;
    private float batteryRight = 0.0f;

    private long insoleDataFame = 0;

    private int sb = 0;


    public float iTimeInGame = 0;
    public int Received_Insoledata_Num = 0; //a plag variable to show how many insole data is received. changes form 0->1->2--->0

    void Start()
    {
        try
        {
            DataReceiver_Initialization();
        }
        catch (System.Exception MyreceiverException)
        {
            //Debug.LogError(MyreceiverException);
        }
    }

    private void Update()
    {
        rightInsoleText.text = "insole data fram " + insoleDataFame + "   sb " + sb++;


        FootAreas_InputData_Receiver_fun();
        try
        {
            if (pluginObject == null)
            {
                pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
                //Debug.Log("pluginObject is null");
            }

            //Debug.Log("try  to call plugin method in Unity");
            pluginObject.Call("SayHello");
        }
        catch (System.Exception ex)
        {
            //pluginObject.Call("pushDialog", "SayHello can't be called from Unity");
            //Debug.LogError(ex);
        }
    }


    public void DataReceiver_Initialization()
    {
        //#if UNITY_ANDROID && !UNITY_EDITOR
        //        pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);  
        //        pluginObject.Call("SayHello");                                                                                 
        //        resultText.text = pluginObject.Call<int>("CalculateAdd", 22, 33).ToString();   
        //#endif
        ignoreClass = false;
#if UNITY_EDITOR
        ignoreClass = true;
#endif


        if (!ignoreClass)
        {
            // Access the android java receiver we made
            //pluginObject = new AndroidJavaClass("com.test.sendintent.MyReceiver");
            pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            pluginObject.Call("SayHello");
            resultText.text = pluginObject.Call<int>("CalculateAdd", 22, 33).ToString();  // We call our java class function to create our MyReceiver java object
            //pluginObject.CallStatic("createInstance");
            rightInsoleText.text = pluginObject.Call<string>("getPairedInsoleMacAddress", 0).ToString();
        }
        else
        {
            //Debug.LogError("Data Receiver is ignored on this platform: " + Application.platform);
        }
    }

    //explicitly implementation of I_DataInterface_Farbspiel.DataReceiver_fun
    public Sole.SoleData FootAreas_InputData_Receiver_fun()
    {
        //create the new instance of JavaClass to avoid the old data storing when new data does not be received
        if (!ignoreClass)
        {
            // Access the android java receiver we made
            pluginObject = new AndroidJavaClass(className).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            //Debug.Log("pluginObject was created.");
        }
        else
        {
            ////Debug.Log("pluginObject is ignored.");

        }
        //then check the new data
        if (pluginObject != null)
        {
            try
            {
                insoleDataFame = pluginObject.Call<long>("getInsoleDataFame");
                ////Debug.Log("NEW FRAME INSOLE DATA: " + insoleDataFame);

                //aPressuresLeft = pluginObject.Call<int[]>("getaPressuresLeft");
                aPressuresLeft = pluginObject.Call<float[]>("getaPressuresLeft");
                aAccelerationsLeft = pluginObject.Call<int[]>("getaAccelerationsLeft");
                temp1Left = pluginObject.Call<float>("getTemp1Left");
                tempELeft = pluginObject.Call<float>("getTempELeft");
                batteryLeft = pluginObject.Call<float>("getBatteryLeft");

                //aPressuresRight = pluginObject.Call<int[]>("getaPressuresRight");
                aPressuresRight = pluginObject.Call<float[]>("getaPressuresRight");
                aAccelerationsRight = pluginObject.Call<int[]>("getaAccelerationsRight");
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

                    SoledataSaver = new Sole.SoleData(listSensor, tempELeft, temp1Left, batteryLeft, tempERight, temp1Right, batteryRight);
                    SoledataSaver.updateSoleDataAcceleration(aAccelerationsLeft[0], aAccelerationsLeft[1], aAccelerationsLeft[2], aAccelerationsRight[0], aAccelerationsRight[1], aAccelerationsRight[2]);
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
            catch (System.Exception MyreceiverException)
            {
                //Debug.LogError(MyreceiverException);
            }
        }
        return SoledataSaver;

    }

    private string displayInsoleDataToView(long frame, int footSide, float battery, int[] pressures, int[] accelerations, float temp_1, float temp_E)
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
        str += "pressure 1: " + pressures[0] + "\r\n";
        str += "pressure 2: " + pressures[1] + "\r\n";
        str += "pressure 3: " + pressures[2] + "\r\n";
        str += "pressure 4: " + pressures[3] + "\r\n";
        str += "pressure 5: " + pressures[4] + "\r\n";
        str += "pressure 6: " + pressures[5] + "\r\n";
        str += "pressure 7: " + pressures[6] + "\r\n";
        str += "pressure 8: " + pressures[7] + "\r\n";
        str += "pressure 9: " + pressures[8] + "\r\n";
        str += "pressure 1: " + pressures[0] + "\r\n";
        str += "acceleration x: " + accelerations[0] + "\r\n";
        str += "acceleration y: " + accelerations[1] + "\r\n";
        str += "acceleration z: " + accelerations[2] + "\r\n";
        str += "temp1: " + temp_1.ToString("00.00") + "\r\n";
        str += "tempE: " + temp_E.ToString("00.00") + "\r\n";
        return str;

    }

    public void PluginCallBack(string text)
    {
        callbackText.text = text;
    }

    public void PluginCallBackReturnFrame(long frame)
    {
        //Debug.Log("call back method");
    }

    public void PluginCallBackReturnBattery(float battery)
    {

    }

    public void PluginCallBackReturnFootSide(int footSide)
    {

    }

    public void PluginCallBackReturnPressure(int[] pressures)
    {

    }

    public void PluginCallBackReturnAcceleration(int[] acceleration)
    {

    }

    public void PluginCallBackReturnTemp1(float temp_1)
    {

    }

    public void PluginCallBackReturnTempE(float temp_E)
    {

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
}
