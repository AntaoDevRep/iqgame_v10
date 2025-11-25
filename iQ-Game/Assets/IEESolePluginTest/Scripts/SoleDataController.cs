using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

public partial class SoleDataController : MonoBehaviour
{
    private const string TAG = "SoleDataController";

    public const string PLUGIN_CLASS_NAME = "com.example.gamesoleplugin.MyPluginClass";

    [Header("Sampling frequency of the insole")]
    [Range(10f, 500f)]
    public float SamplingFrequency = 200f;

    private AndroidJavaObject pluginObject = null;
    public bool ignoreClass = false;

    private byte[] soleDataPacket;

    private ISoleDataControllerCallback SoleDataControllerCallback;

    private ISoleDataCallback SoleDataCallback;

    public List<IeeSole> IeeSoles;
    public float LeftSoleBattery;
    public float RightSoleBattery;
    public int LeftFrequency;
    public int RightFrequency;

    private Sole.IeeSoleData leftSoleData = null;
    private Sole.IeeSoleData rightSoleData = null;

    private bool DataCollectionEnabled = false;  

    public SoleDataEventMode SoleDataEventMode = SoleDataEventMode.BOTH;

    // Start is called before the first frame update
    void Start()
    {
        ResetIeeSoleList();
        initPlugin();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetIeeSoleList()
    {
        IeeSoles = new List<IeeSole>();
    }

    private void initPlugin()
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
                pluginObject = new AndroidJavaClass(PLUGIN_CLASS_NAME).CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
            }
            else
            {
                Debug.LogWarning("Data Receiver is ignored on this platform: " + Application.platform);
            }
        }
        catch (Exception e)
        {
            Debug.LogError(" Error by initializing the insole data receiver -> " + e);
        }
    }


    /// <summary>
    /// Set the callback from the Sole Manager or Game Scene
    /// </summary>
    /// <param name="callbackInScene"> the callback from the Game Scene with few functions </param>
    /// <param name="controllerCallback"> the callback from the Sole Manager with full funcations </param>
    public void SetCallback(ISoleDataCallback callbackInScene, ISoleDataControllerCallback controllerCallback)
    {
        this.SoleDataCallback = callbackInScene;
        this.SoleDataControllerCallback = controllerCallback;
    }

    /***
     * A methods to start or stop discovering ble devices in Android plugin
     */
    public void ScanBleDevices(bool enable)
    {
        if (pluginObject == null)
        {
            Debug.LogError("pluginObject is null by scaning devices in Unity ... ");
            return;
        }

        try
        {
            if (enable)
            {
                pluginObject.Call("StartScanBleDevices",  10);
            }
            else
            {
                pluginObject.Call("StopScanBleDevices");
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

    }

    /***
    * A methods to connect ble devices in Android plugin
    */
    public void ConnectBleDevices(List<IeeSole> ieeSoles)
    {
        if (pluginObject == null)
        {
            Debug.LogError(TAG + " pluginObject is null by connecting devices in Unity ... ");
            return;
        }

        if (ieeSoles == null || ieeSoles.Count == 0)
        {
            Debug.LogError(TAG + " ieeSoles is null by connecting devices in Unity ... ");
            return;
        }

        this.IeeSoles = ieeSoles;

        foreach (IeeSole sole in ieeSoles)
        {
            Debug.Log(TAG + "  AddOrRemoveBleDevice to plugin " + sole.mac + "  " + sole.GetSideValue());
            pluginObject.Call("AddOrRemoveBleDevice", sole.mac, sole.GetSideValue());
        }
        Debug.Log(TAG + "  ConnectBleDevices to plugin ");
        pluginObject.Call<bool>("ConnectBleDevices");
    }

    /***
     * A methods to send command to the sole via Android plugin
     */
    public bool SendCommandsToSole(string mac, IeeSoleCommand command)
    {
        if (  mac == "" || mac.Length != 17 )
        {
            Debug.LogError(TAG + " : invalid mac format -> " + mac);
            return false;
        }

        switch (command)
        {
            case IeeSoleCommand.CONNECT:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("ReconnectDevice", mac);
                }
                break;
            case IeeSoleCommand.DISCONNECT:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("DisconnectDevice", mac);
                }
                break;
            case IeeSoleCommand.START_STREAM:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("StartStream", mac);
                }
                break;
            case IeeSoleCommand.STOP_STREAM:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("StopStream", mac);
                }
                break;
            case IeeSoleCommand.START_RECORD:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("StartRecord", mac);
                }
                break;
            case IeeSoleCommand.STOP_RECORD:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("StopRecord", mac);
                }
                break;
            case IeeSoleCommand.SWAP_SIDE:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("SwapFootSide", mac);
                }
                break;
            case IeeSoleCommand.SHUTDOWN:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("Shutdown", mac);
                }
                break;
            case IeeSoleCommand.CLOSE_GATT:
                if (pluginObject != null)
                {
                    return pluginObject.Call<bool>("CloseSoleBle");
                }
                break;
            default:
                return false;
        }
        return false;
    }

    /***
 * A methods to send command to the sole via Android plugin
 */
    public bool StartSoleStream(string mac, int frequency)
    {
        if (mac == "" || mac.Length != 17)
        {
            Debug.LogError(TAG + " : invalid mac format -> " + mac);
            return false;
        }
        if (pluginObject != null)
        {
            return pluginObject.Call<bool>("StartStream", mac, frequency);
        }
        return false;
    }


    /// <summary>
    /// Close the BLE connection to the insoles and release the resources in Android Plugin
    /// </summary>
    public void CloseSoleBle()
    {
        if (pluginObject != null)
        {
            pluginObject.Call("CloseSoleBle");
        }
    }


    public void EnableDataCollection()
    {
        Debug.Log("SoleDataController: EnableDataCollection: data collected enabled!");
        DataCollectionEnabled = true;
    }

    public void DisableDataCollection()
    {
        Debug.Log("SoleDataController: EnableDataCollection: data collected disable!");
        DataCollectionEnabled = false;
    }

    /***
     * A methods to request data from Android plugin when the new sole data was received
     */
    private void GetSoleDataFromPlugin(string mac)
    {
        if (mac == "" || mac.Length != 17)
        {
            Debug.LogError(TAG + " : invalide mac format -> " + mac);
            return;
        }

        if (pluginObject == null)
        {
            Debug.LogError("pluginObject is null by reading sole data packet from plugin ... ");
        }

        try
        {
            soleDataPacket = pluginObject.Call<byte[]>("GetSoleDataPacket", mac);

            if (soleDataPacket.Length < IeeSoleConsts.INSOLE_PACKET_LENGTH)
            {
                Debug.LogError(TAG + " data packet is invalid, too short");
                return;
            }
            if (soleDataPacket.Length % IeeSoleConsts.INSOLE_PACKET_LENGTH != 0)
            {
                Debug.LogError(TAG + " data packet is incomplete");
                return;
            }
            int packetSamples = soleDataPacket.Length / IeeSoleConsts.INSOLE_PACKET_LENGTH;
            int samplesNo = soleDataPacket[IeeSoleConsts.SAMPLE_NO_INDEX];
            if ( packetSamples != samplesNo)
            {
                Debug.LogError(TAG + " wrong samples no in the data packet ... ");
            }

            //Debug.Log(string.Join(", ", soleDataPacket));

            byte frequencyBattery = soleDataPacket[IeeSoleConsts.BATTERY_FREQEUNCY_INDEX];
            int soleSide = soleDataPacket[IeeSoleConsts.SOLE_SIDE];
            //Debug.Log("side " + soleSide + " frequency " + frequencyBattery);
            if (soleSide == 0)
            {
                LeftFrequency = frequencyBattery & 0x0f;
                LeftSoleBattery = ((frequencyBattery & 0xf0) >> 4) * 10.0f;
            }
            else if (soleSide == 1)
            {
                RightFrequency = frequencyBattery & 0x0f;
                RightSoleBattery = ((frequencyBattery & 0xf0) >> 4) * 10.0f;
            } else
            {
                Debug.LogError(TAG + " wrong sole side in the data packet ... " + soleSide);
            }       

            Sole.IeeSoleData soleData = null;
            byte[] data = new byte[IeeSoleConsts.SOLE_DATA_LENGTH];
            //Sole.IeeSoleData soleData = null;
            for (int i = samplesNo - 1; i < samplesNo; i++)
            {
                for (int j = 3; j < IeeSoleConsts.INSOLE_PACKET_LENGTH; j++)
                {
                    data[j - 3] = soleDataPacket[i * IeeSoleConsts.INSOLE_PACKET_LENGTH + j];
                }

                soleData = new Sole.IeeSoleData(data, mac);
                //Debug.Log(TAG + " Device: " + mac + " -> UpdateSoleData (" + i + ") from a packet with " + samplesNo + " bytes. ");

                if (SoleDataControllerCallback != null)
                {
                    // update the sole data in connection manager view
                    SoleDataControllerCallback.OnIeeSoleUpdated(soleData);

                    //if (DataSave)
                    //{
                    //    string path = Application.persistentDataPath + "/IeeSoleData/soledata.csv";
                    //    SoleDataIOHandler.SaveSingleSoleData(path, soleData);

                    //    //NewSoleData = soleData;
                    //    //saveSoleData();
                    //}
                }
                else
                {
                    Debug.LogError(TAG + "GetSoleDataFromPlugin: ->  SoleDataControllerCallback is null ");
                }

                if (SoleDataCallback != null)
                {
                    if (SoleDataEventMode == SoleDataEventMode.SINGLE)
                    {
                        // update one side sole data in game scenes
                        SoleDataCallback.OnIeeSoleUpdated(soleData);
                    } else if (SoleDataEventMode == SoleDataEventMode.BOTH)
                    {
                        FootSide side = (FootSide) soleData.side;
                        if (leftSoleData != null && rightSoleData != null)
                        {
                            SoleDataCallback.OnBothIeeSolesUpdated(leftSoleData, rightSoleData);
                            leftSoleData = null;
                            rightSoleData = null;
                            //Debug.Log(TAG + " both sides of soles updated data once at ->  " + DateTime.Now.ToShortTimeString());
                        }
                        else {
                            if (side == FootSide.LEFT)
                            {
                                leftSoleData = soleData;
                            } else if (side == FootSide.RIGHT)
                            {
                                rightSoleData = soleData;
                            }
                        }
                    }



                }
                else
                {
                    Debug.LogError(TAG + "GetSoleDataFromPlugin: ->  SoleDataCallback is null ");
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    private FootSide getSideFromMac(string mac)
    {
        if (this.IeeSoles == null || this.IeeSoles.Count == 0)
        {
            return FootSide.NULL;
        }

        foreach ( IeeSole sole in this.IeeSoles)
        {
            if (sole.mac == mac)
            {
                return sole.side;
            }
        }
        return FootSide.NULL;
    }


    /**
     * This is a call back function that receives the message from the Android plugin
     * @paras: statusAndMac is a pasted string that contains the status and mac address of the device
     */
    public void OnSolePluginStatusChanged(string data)
    {
        //Debug.Log(TAG + "  " + data);
        string statusStr = "";
        string mac = "";
        string additional = "";
        if (data.Length >= 3)
        {
            statusStr = data.Substring(0, 3);
        }
        if (data.Length >= 20)
        {
            mac = data.Substring(3, 17);
        }
        if (data.Length > 20)
        {
            additional = data.Substring(20);
        }

        string message = TAG + "  Device " + mac + " updated status: ";

        switch (statusStr)
        {
            case SolePluginMessageConst.BT_ENABLED:
                message += "BT_ENABLED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBluetoothEnabled();
                }
                break;

            case SolePluginMessageConst.BT_DISABLED:
                message += "BT_DISABLED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBluetoothDisabled();
                }
                break;

            case SolePluginMessageConst.BLE_DISCOVERY_STARTED:
                message += "BLE_DISCOVERY_STARTED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBleDiscoveryStarted();
                }
                break;
            case SolePluginMessageConst.BLE_DISCOVERY_STOPPED:
                message += "BLE_DISCOVERY_STOPPED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBleDiscoveryStopped();
                }
                break;

            case SolePluginMessageConst.BLE_DEVICE_FOUND:
                message += "BLE_DEVICE_FOUND  ";
                onBleDeviceFound(mac, additional);
                break;

            case SolePluginMessageConst.BLE_DEVICE_CONNECTED:
                message += "BLE_DEVICE_CONNECTED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBleDeviceConnected(mac);
                }
                break;

            case SolePluginMessageConst.BLE_DEVICE_DISCONNECTED:
                message += "BLE_DEVICE_DISCONNECTED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBleDeviceDisconnected(mac);
                }
                break;

            case SolePluginMessageConst.BLE_NOTIFY_ENABLED:
                message += "BLE_NOTIFY_ENABLED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnBleNotifyEnabled(mac);
                }
                break;

            case SolePluginMessageConst.BLE_NOTIFY_DISABLED:
                message += "BLE_NOTIFY_DISABLED  ";
                break;

            case SolePluginMessageConst.BLE_COMMAND_SUCCEED:
                message += "BLE_COMMAND_SUCCEED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnCommandSucceed(mac);
                }
                break;

            case SolePluginMessageConst.BLE_COMMAND_FAILED:
                message += "BLE_COMMAND_FAILED  ";
                if (SoleDataControllerCallback != null)
                {
                    SoleDataControllerCallback.OnCommandFailed(mac);
                }
                break;

            case SolePluginMessageConst.BLE_DATA_RECEIVED:
                message += "BLE_DATA_RECEIVED  ";
                if ( DataCollectionEnabled)
                {
                    GetSoleDataFromPlugin(mac);
                }
                else
                {
                    message += "BLE_DATA_RECEIVED but is ignored ... ";
                }
                break;

            case SolePluginMessageConst.SOLE_SIDE_IDENTIFIED:
                message += "SOLE_SIDE_IDENTIFIED  ";
                break;
            default: break;
        }

        message += additional;
        Debug.Log(message);
    }

    /// <summary>
    /// Get the side of the sole according to the name
    /// then inform the sole manager that a new device was found
    /// </summary>
    /// <param name="mac"> MAC address of the BLE device </param>
    /// <param name="name"> Name of the BLE device </param>
    private void onBleDeviceFound(string mac, string name)
    {
        IeeSole ieeSole;
        if (name.Contains("RIGHT") || name.Contains("Right") || name.Contains("right"))
        {
            ieeSole = new IeeSole(name, mac, false, FootSide.RIGHT);
            Debug.Log(TAG + "  found a new left sole " + name + mac);
        }
        else if (name.Contains("LEFT") || name.Contains("Left") || name.Contains("left"))
        {
            ieeSole = new IeeSole(name, mac, false, FootSide.LEFT);
            Debug.Log(TAG + "  found a new right sole " + name + mac);
        }
        else
        {
            ieeSole = new IeeSole(name, mac, false, FootSide.NULL);
            Debug.Log(TAG + "  found a unknown device " + name + mac);
        }
        if (SoleDataControllerCallback != null)
        {
            SoleDataControllerCallback.OnBleDeviceFound(ieeSole);
        }
    }
}

public partial class SoleDataController : MonoBehaviour
{
    private bool DataSave = false;
    private Sole.IeeSoleData NewSoleData; 
    private void saveSoleData()
    {
        Thread saveThread = new Thread(save);
        saveThread.Start();
    }

    void save()
    {
        string path = Application.persistentDataPath + "/IeeSoleData/soledata.csv";
        SoleDataIOHandler.SaveSingleSoleData(path, NewSoleData);
    }

    public void EnableDataSaving()
    {
        if (pluginObject != null)
        {
            pluginObject.Call<bool>("EnableDataSaving");
        }
        //DataSave = true;
    }

    public void DisableDataSaving()
    {
        if (pluginObject != null)
        {
            pluginObject.Call<bool>("DisableDataSaving");
        }
        //DataSave = false;
    }
}

public enum SoleDataEventMode
{
    SINGLE,
    BOTH
}
