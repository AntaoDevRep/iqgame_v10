using DG.Tweening;
using Sole;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class SolePluginTestView : SolePluginElement, ISoleDataControllerCallback, IBleSoleListViewCallback
{
    private const string TAG = "SolePluginTestView";
    public Button closeTestViewBtn;
    public Button SaveDataButton;

    [Header("UI elements in SearchDeviceView")]
    public GameObject SearchDeviceView;
    public BleSoleListViewController BleSoleListView;
    public GameObject ScanProgressImage;
    [Range(0f, 200f)]
    public float RotateSpeed;

    [Header("UI elements in SoleSensorView")]
    public GameObject SoleSensorView;

    public Text leftSoleName;
    public Text leftSoleMac;
    public Button leftSoleStreamBtn;
    public Button leftSoleRecordBtn;
    public Button leftSoleDisconnectBtn;
    public Button leftSoleShutdownBtn;
    public Button leftSoleSwapSideBtn;
    public Text leftSoleConsole;
    public IeeSoleDataViewer leftSoleDataViewer;

    public Text rightSoleName;
    public Text rightSoleMac;
    public Button rightSoleStreamBtn;
    public Button rightSoleRecordBtn;
    public Button rightSoleDisconnectBtn;
    public Button rightSoleShutdownBtn;
    public Button rightSoleSwapSideBtn;
    public Text   rightSoleConsole;
    public IeeSoleDataViewer rightSoleDataViewer;

    [Header("UI elements in LastPanel")]
    public GameObject lastPanel;
    public GameObject calibrationIsAvailable;
    public GameObject calibrationIsMissing;
    public CalibrationThresholdViewer ThresholdViewer;

    [Header("UI elements in SettingPanel")]
    public GameObject settingPanel;
    public Dropdown soleVersionDropdown;
    public Dropdown soleFrequenceDropdown;

    private List<IeeSole> ieeSoleList;

    private bool isLeftSoleStreaming = false;
    private bool isLeftSoleRecording = false;

    private bool isRightSoleStreaming = false;
    private bool isRightSoleRecording = false;

    public IeeSoleSettingData IeeSoleSetting;

    public Vector3 rotationEuler = new Vector3(0, 0, 0);
    public bool isScanning = false;


    // Start is called before the first frame update
    void Start()
    {
        loadSavedSettings();

        // set the callback of the SoleDataController
        BleSoleListView.SetListView(true);

        if (Dontdestroy.instance.LastScene == 0)
        {
            // enable the SearchDeviceView
            SearchDeviceView.SetActive(true);
            SoleSensorView.SetActive(false);
            lastPanel.SetActive(false);
        }
        else
        {
            // enable the SearchDeviceView
            SearchDeviceView.SetActive(false);
            SoleSensorView.SetActive(true);
            lastPanel.SetActive(false);
        }

        // initialize the BleSoleListView in SearchDeviceView
        BleSoleListView.Init();
        BleSoleListView.SetCallback(this);

        settingPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {


    }



    void FixedUpdate()
    {
        if (isScanning)
        {
            rotateScanProgressImage();
        }
    }

    private void enableScanProgressImage(bool enable)
    {
        ScanProgressImage.SetActive(enable);
    }

    private void rotateScanProgressImage()
    {
        rotationEuler.z += -RotateSpeed * Time.deltaTime;

        ScanProgressImage.transform.rotation = Quaternion.Euler(rotationEuler);

    }


    public void OnScanButtonClicked()
    {

        ieeSoleList = new List<IeeSole>();
        isScanning = false;

        BleSoleListView.Init();

        MainApp.MyPressuresManager.IeeSoleDataReceiver.ScanBleDevices(true);
    }

    public void OnConnectButtonClicked()
    {
        MainApp.MyPressuresManager.IeeSoleDataReceiver.ScanBleDevices(false);
        if (ieeSoleList == null || ieeSoleList.Count == 0)
        {
            Debug.LogError(tag + "  OnConnectButtonClicked: ieeSoleList is null in SolePluginTestView");
            return;
        }
        List<IeeSole> solesForConnect = new List<IeeSole>();
        for (int i = 0; i < ieeSoleList.Count; i++)
        {
            if (ieeSoleList[i].side != FootSide.NULL && ieeSoleList[i].selected )
            {
                solesForConnect.Add(ieeSoleList[i]);
            }
        }
        MainApp.MyPressuresManager.IeeSoleDataReceiver.ConnectBleDevices(solesForConnect);
        ieeSoleList = solesForConnect;

        // enable the SoleSensorView
        SearchDeviceView.SetActive(false);
        SoleSensorView.SetActive(true);
    }

    public void OnStreamButtonClicked(string side)
    {
        if (side == "left")
        {
            if ( ! isLeftSoleStreaming)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.START_STREAM);
                isLeftSoleStreaming = true;
                leftSoleStreamBtn.GetComponentInChildren<Text>().text = "Stop Stream";
            } else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.STOP_STREAM);
                isLeftSoleStreaming = false;
                leftSoleStreamBtn.GetComponentInChildren<Text>().text = "Start Stream";
            }
        }
        else if (side == "right")
        {
            if (!isRightSoleStreaming)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.START_STREAM);
                isRightSoleStreaming = true;
                rightSoleStreamBtn.GetComponentInChildren<Text>().text = "Stop Stream";
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.STOP_STREAM);
                isRightSoleStreaming = false;
                rightSoleStreamBtn.GetComponentInChildren<Text>().text = "Start Stream";
            }
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    public void OnRecordButtonClicked(string side)
    {

        if (side == "left")
        {
            if (!isLeftSoleRecording)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.START_RECORD);
                isLeftSoleRecording = true;
                leftSoleRecordBtn.GetComponentInChildren<Text>().text = "Stop Record";
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.STOP_RECORD);
                isLeftSoleRecording = false;
                leftSoleRecordBtn.GetComponentInChildren<Text>().text = "Start Record";
            }
        }
        else if (side == "right")
        {
            if (!isRightSoleRecording)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.START_RECORD);
                isRightSoleRecording = true;
                rightSoleRecordBtn.GetComponentInChildren<Text>().text = "Stop Record";
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.STOP_RECORD);
                isRightSoleRecording = false;
                rightSoleRecordBtn.GetComponentInChildren<Text>().text = "Start Record";
            }
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    public void OnDisconnectButtonClicked(string side)
    {
        if (side == "left")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.DISCONNECT);
        }
        else if (side == "right")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.DISCONNECT);
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    public void OnShutdownButtonClicked(string side)
    {
        if (side == "left")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.SHUTDOWN);
        }
        else if (side == "right")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.SHUTDOWN);
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    public void OnFlipButtonClicked(string side)
    {
        if (side == "left")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.SWAP_SIDE);
        }
        else if (side == "right")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.SWAP_SIDE);
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    public void OnBackButtonClicked()
    {
        // enable the SearchDeviceView
        SearchDeviceView.SetActive(true);
        SoleSensorView.SetActive(false);

        MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole("", IeeSoleCommand.CLOSE_GATT);

    }

    public void OnNextButtonClicked()
    {
        try
        {
            MainGameDataContainer Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            if (Gamedatacontainer != null)
            {
                Gamedatacontainer.firstInsoleMac = leftSoleMac.text;
                Gamedatacontainer.secondInsoleMac = rightSoleMac.text;
                saveTestData(Gamedatacontainer);

                try
                {
                    // search for related calibration data 
                    string fileName = "/" + Gamedatacontainer.Userdata.ProbandId + ".xml";
                    var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserCalibrationData");
                    CalibrationDataSet loadedCalibrationData = XmlIO.LoadFromPath<CalibrationDataSet>(path1 + fileName);
                    if (loadedCalibrationData == null)
                    {
                        Debug.Log("no calibration data belongs to " + Gamedatacontainer.Userdata.ProbandId);
                        Gamedatacontainer.GameData.setCalibrationDataAvailable(false);
                    }
                    else
                    {
                        if ((loadedCalibrationData.firstInsoleID == Gamedatacontainer.firstInsoleMac)
                            || (loadedCalibrationData.firstInsoleID == Gamedatacontainer.secondInsoleMac ))
                        {
                            Gamedatacontainer.GameData.setCalibrationDataAvailable(true);
                            Gamedatacontainer.CalibrationDataSet = loadedCalibrationData;
                            Debug.Log("found a matched calibration data from " + loadedCalibrationData.sUserID + " on " + loadedCalibrationData.date + " with insoles:  " + Gamedatacontainer.firstInsoleMac + "  " + Gamedatacontainer.secondInsoleMac);
                        }
                        else
                        {
                            Gamedatacontainer.GameData.setCalibrationDataAvailable(false);
                            Debug.Log("found a calibration data from " + loadedCalibrationData.sUserID + " on " + loadedCalibrationData.date + " with DIFFERENT paired insoles:  " + loadedCalibrationData.firstInsoleID + "  " + loadedCalibrationData.secondInsoleID);
                            Debug.Log("the current paired insoles are  " + Gamedatacontainer.firstInsoleMac + "  " + Gamedatacontainer.secondInsoleMac);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.Log(ex);
                }

                SearchDeviceView.SetActive(false);
                SoleSensorView.SetActive(false);
                lastPanel.SetActive(true);

                if (Gamedatacontainer.GameData.isCalibrationDataAvailable())
                {
                    calibrationIsAvailable.SetActive(true);
                    calibrationIsMissing.SetActive(false);

                    if (ThresholdViewer == null)
                    {
                        ThresholdViewer = GameObject.FindObjectOfType<CalibrationThresholdViewer>();
                    }

                    if (ThresholdViewer != null)
                    {
                        ThresholdViewer.ShowThreshold(Gamedatacontainer.CalibrationDataSet, MainApp.MyPressuresManager.CurrentPressuresInput);
                    }
                }
                else
                {
                    calibrationIsAvailable.SetActive(false);
                    calibrationIsMissing.SetActive(true);
                    MainApp.MyMenuManager.NextScene = Scenes.CALIBRATION;
                    MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
                }

                //if (Gamedatacontainer.GameData.isCalibrationDataAvailable())
                //{
                //    MainApp.MyMenuManager.NextScene = Scenes.REACTION;
                //} else
                //{
                //    MainApp.MyMenuManager.NextScene = Scenes.CALIBRATION;
                //}

            }
            else
            {
                Debug.LogError(" no MainGameDataContainer was found in Sole Plugin Test Scene ");
            }
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }

        //MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
    }


    public void OnStartNewCalibrationButtonClicked()
    {
        MainApp.MyMenuManager.NextScene = Scenes.CALIBRATION;
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
    }

    public void OnUseOldCalibrationButtonClicked()
    {
        MainApp.MyMenuManager.NextScene = Scenes.REACTION;
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
    }

    /**
     * save a test protocol to record this test event ...
     */
    private void saveTestData(MainGameDataContainer Gamedatacontainer)
    {
        try
        {
            if (Gamedatacontainer == null)
            {
                //Debug.LogError("Gamedatacontainer is null during saving tester data in the Main Menü");
            }
            else
            {
                String testId = Gamedatacontainer.Userdata.TestId;
                String playerId = Gamedatacontainer.Userdata.ProbandId;
                String loginDate = Gamedatacontainer.Userdata.LogininTime;
                String device = Gamedatacontainer.Userdata.TestDeviceId;


                String insole1_id = leftSoleName.text;

                String insole2_id = rightSoleName.text;


                String insole1_mac = leftSoleMac.text;

                String insole2_mac = rightSoleMac.text;

                String version = Gamedatacontainer.GameData.getGameLevel().ToString();
                String withTutorial = Gamedatacontainer.GameData.getWithTutorial() ? ("mit") : ("ohne");

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                string fileName = "TesterData.csv";
                string applicationFolder = Application.persistentDataPath;
                string folder_name = testId + Const.FOLDERNAME;
                var path1 = System.IO.Path.Combine(applicationFolder, folder_name);
                Gamedatacontainer.Userdata.SavedFolder = path1;
                Debug.Log("Score Path is set to: " + Gamedatacontainer.Userdata.SavedFolder);
                string CSV_filename_1 = "/" + fileName;

                sb.Append("testId");
                sb.Append(",");
                sb.Append("playerId");
                sb.Append(",");
                sb.Append("testTime");
                sb.Append(",");
                sb.Append("testDeviceId");
                sb.Append(",");

                sb.Append("firstSoleId");
                sb.Append(",");
                sb.Append("secondSoleId");
                sb.Append(",");

                sb.Append("firstSoleMac");
                sb.Append(",");
                sb.Append("secondSoleMac");
                sb.Append(",");

                sb.Append("gameVersion");
                sb.Append(",");
                sb.Append("tutorial");
                sb.Append(",");
                sb.Append("dataPath");
                sb.AppendLine();

                sb.Append(testId);
                sb.Append(",");
                sb.Append(playerId);
                sb.Append(",");
                sb.Append(loginDate);
                sb.Append(",");
                sb.Append(device);
                sb.Append(",");

                sb.Append(insole1_id);
                sb.Append(",");
                sb.Append(insole2_id);
                sb.Append(",");

                sb.Append(insole1_mac);
                sb.Append(",");
                sb.Append(insole2_mac);
                sb.Append(",");

                sb.Append(version);
                sb.Append(",");
                sb.Append(withTutorial);
                sb.Append(",");
                sb.Append(path1);
                sb.AppendLine();

                //Debug.Log(path1 + CSV_filename_1 + "saved!");
                Csv_IO.Save<String>(path1 + CSV_filename_1, sb.ToString());

                TestProtocol testProtocol = new TestProtocol(testId, "-", playerId, device, loginDate, insole1_id, insole2_id, insole1_mac, insole2_mac, version, withTutorial, "ja", "gender", "age", "weight", "height", "shoesize", path1);
                JsonIO.save(path1 + Const.TESTPROTOCOLFILENAME + Const.TXTFILE, testProtocol.ToJsonString());


            }
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }
    }


    public void OnSelectToggleStatusChanged(IeeSole sole, bool selected)
    {
        if(ieeSoleList == null || ieeSoleList.Count == 0)
        {
            Debug.LogError(tag + "  OnSelectToggleStatusChanged: ieeSoleList is null in SolePluginTestView");
            return;
        }

        for (int i=0; i<ieeSoleList.Count; i++)
        {
            if (ieeSoleList[i].mac == sole.mac)
            {
                ieeSoleList[i].selected = selected;
                return;
            }
        }
        Debug.LogError(tag + "  OnSelectToggleStatusChanged: no matched sole was found in ieeSoleList of SolePluginTestView");
    }

    public void OnSwapSideButtonClicked(IeeSole sole)
    {
        if (ieeSoleList == null || ieeSoleList.Count == 0)
        {
            Debug.LogError(tag + "  OnSelectToggleStatusChanged: ieeSoleList is null in SolePluginTestView");
            return;
        }

        for (int i = 0; i < ieeSoleList.Count; i++)
        {
            if (ieeSoleList[i].mac == sole.mac)
            {
                switch(ieeSoleList[i].side)
                {
                    case FootSide.LEFT:
                        ieeSoleList[i].side = FootSide.RIGHT;
                        break;
                    case FootSide.RIGHT:
                        ieeSoleList[i].side = FootSide.LEFT;
                        break;
                }
                return;
            }
        }
        Debug.LogError(tag + "  OnSelectToggleStatusChanged: no matched sole was found in ieeSoleList of SolePluginTestView");
    }


    private bool DataSave = false;
    public void OnSaveDataButtonClicked()
    {
        DataSave = ! DataSave;
        if (DataSave)
        {
            SaveDataButton.GetComponentInChildren<Text>().text = "Datenspeicherung stoppen";
            MainApp.MyPressuresManager.IeeSoleDataReceiver.EnableDataSaving();
        } else
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.DisableDataSaving();
            SaveDataButton.GetComponentInChildren<Text>().text = "Datenspeicherung starten";
        }
    }

    /// <summary>
    /// method to initialize the setting variables depending on
    /// the saved sole version and sampling frequence in the local storage
    /// </summary>
    private void loadSavedSettings()
    {
        IeeSoleSetting = IeeSoleSettingData.reload();

        if ( IeeSoleSetting == null)
        {
            IeeSoleSetting = new IeeSoleSettingData();
            IeeSoleSetting.SoleVersion = 0;
            IeeSoleSetting.SoleSamplingRate = 2;
            IeeSoleSetting.save();
            Debug.Log(" initialize IeeSoleSettingData successfully with SoleVersion " + IeeSoleSetting.SoleVersion + "  and SoleSamplingRate " + IeeSoleSetting.SoleSamplingRate);
        }
        else
        {
            Debug.Log(" reload IeeSoleSettingData successfully with SoleVersion " + IeeSoleSetting.SoleVersion + "  and SoleSamplingRate " + IeeSoleSetting.SoleSamplingRate); 
        }
    }

    /// <summary>
    /// event method of the open setting button
    /// </summary>
    public void OnOpenSettingButtonClicked()
    {
        SoleSensorView.SetActive(false);
        settingPanel.SetActive(true);
        soleVersionDropdown.value = IeeSoleSetting.SoleVersion;
        soleFrequenceDropdown.value = IeeSoleSetting.SoleSamplingRate;
    }

    /// <summary>
    /// event method of the soleVersionDropDown
    /// </summary>
    public void OnSoleVersionChanged()
    {
        IeeSoleSetting.SoleVersion = soleVersionDropdown.value;
        Debug.Log("sole version " + IeeSoleSetting.SoleVersion + " has been changed ... ");
    }

    /// <summary>
    /// event method of the soleVersionDropDown
    /// </summary>
    public void OnSampingFrequenceChanged()
    {
        IeeSoleSetting.SoleSamplingRate = soleFrequenceDropdown.value;
        Debug.Log("sole sampling frequence " + IeeSoleSetting.SoleSamplingRate + " has been changed ... ");
    }

    /// <summary>
    /// event method of the save setting button
    /// </summary>
    public void OnSaveSettingButtonClicked()
    {
        // update the setting variables in the local storage
        updateSettingVariables();
        Debug.Log("saved the edited setting variables ...");

        // close the setting panel
        settingPanel.SetActive(false);
        SoleSensorView.SetActive(true);
    }

    /// <summary>
    /// event method of the cancel setting button
    /// </summary>
    public void OnCancelSettingButtonClicked()
    {
        Debug.Log("cancel the edited setting variables ...");

        // close the setting panel
        settingPanel.SetActive(false);
        SoleSensorView.SetActive(true);
    }

    /// <summary>
    /// update the setting variables in the local storage
    /// </summary>
    private void updateSettingVariables()
    {
        //soleVersion
        //samplingFrequence
        IeeSoleSetting.save();
    }

    /************************************************
        Callbacks from the SoleDataController
    ************************************************/
    public void OnBluetoothEnabled()
    {

    }

    public void OnBluetoothDisabled()
    {

    }

    public void OnBleDiscoveryStarted()
    {
        enableScanProgressImage(true);
        isScanning = true;

    }

    public void OnBleDiscoveryStopped()
    {
        enableScanProgressImage(false);
        isScanning = false;


    }

    public void OnBleDeviceFound(IeeSole ieeSole)
    {
        ieeSoleList.Add(ieeSole);

        BleSoleListView.SetListData(ieeSoleList);
        BleSoleListView.ShowDataOnList();
    }

    public void OnBleDeviceConnected(string mac)
    {
        if (ieeSoleList == null || ieeSoleList.Count == 0)
        {
            Debug.Log(TAG + " the ieeSoleList is null/0, copy the IeeSoles from SoleDataController...  ");
            ieeSoleList = MainApp.MyPressuresManager.IeeSoleDataReceiver.IeeSoles;
        }
        foreach (IeeSole sole in ieeSoleList)
        {
            if (sole.mac == mac)
            {
                if (sole.side == FootSide.LEFT)
                {
                    leftSoleName.text = sole.name;
                    leftSoleMac.text = mac;                         
                    leftSoleConsole.text = "verbunden...";
                } else if (sole.side == FootSide.RIGHT)
                {
                    rightSoleMac.text = sole.name;
                    rightSoleMac.text = mac;
                    rightSoleConsole.text = "verbunden...";
                }
                else
                {
                    Debug.LogError("invalid mac was received from Android plugin -> " + mac);
                }
                break;
            }
        }
    }

    public void OnBleDeviceDisconnected(string mac)
    {
        if (mac == leftSoleMac.text)
        {
            leftSoleConsole.text = "unterbrochen...";
        }
        else if (mac == rightSoleMac.text)
        {
            rightSoleConsole.text = "unterbrochen...";
        }
        else
        {
            Debug.LogError("invalid mac was received from Android plugin -> " + mac);
        }
    }

    public void OnBleNotifyEnabled(string mac)
    {
        if (mac == leftSoleMac.text)
        {
            leftSoleConsole.text = "BLE-Notify aktiviert";
        }
        else if (mac == rightSoleMac.text)
        {
            rightSoleConsole.text = "BLE-Notify aktiviert";
        }
        else
        {
            Debug.LogError("invalid mac was received from Android plugin -> " + mac);
        }
    }

    public void OnBleNotifyDisabled(string mac)
    {
        if (mac == leftSoleMac.text)
        {
            leftSoleConsole.text = "BLE-Notify deaktiviert";
        }
        else if (mac == rightSoleMac.text)
        {
            rightSoleConsole.text = "BLE-Notify deaktiviert";
        }
        else
        {
            Debug.LogError("invalid mac was received from Android plugin -> " + mac);
        }
    }

    public void OnCommandSucceed(string mac)
    {
        if (mac == leftSoleMac.text)
        {
            leftSoleConsole.text = "Befehl gesendet";
        }
        else if (mac == rightSoleMac.text)
        {
            rightSoleConsole.text = "Befehl gesendet";
        }
        else
        {
            Debug.LogError("invalid mac was received from Android plugin -> " + mac);
        }
    }

    public void OnCommandFailed(string mac)
    {

    }

    public void OnIeeSoleUpdated(IeeSoleData ieeSoleData)
    {
        if (ieeSoleData.mac == leftSoleMac.text)
        {
            leftSoleDataViewer.VisualizeSoleData(ieeSoleData);
        }
        else if (ieeSoleData.mac == rightSoleMac.text)
        {
            rightSoleDataViewer.VisualizeSoleData(ieeSoleData);
        }
        else if (ieeSoleData.side == (int)FootSide.LEFT)
        {
            leftSoleMac.text = ieeSoleData.mac;
            leftSoleName.text = "inSoles-LEFT";
            leftSoleStreamBtn.GetComponentInChildren<Text>().text = "Stop Stream";
            leftSoleDataViewer.VisualizeSoleData(ieeSoleData);
        }
        else if (ieeSoleData.side == (int)FootSide.RIGHT)
        {
            rightSoleMac.text = ieeSoleData.mac;
            rightSoleName.text = "inSoles-RIGHT";
            rightSoleStreamBtn.GetComponentInChildren<Text>().text = "Stop Stream";
            rightSoleDataViewer.VisualizeSoleData(ieeSoleData);
        }
        else
        {
            Debug.LogError("invalid mac was received from Android plugin -> " + ieeSoleData.mac);
        }
    }

    public void OnBothIeeSolesUpdated(IeeSoleData leftSoleData, IeeSoleData rightSoleData)
    {

    }
}
