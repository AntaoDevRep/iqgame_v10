using Sole;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IeeInsole1Controller : Insole_Control_Element, ISoleDataControllerCallback, IBleSoleListViewCallback, IMyDialogCallback
{
    private const string TAG = "SolePluginTestView";

    private const string START_STREAM = "Datenübertragung starten";
    private const string STOP_STREAM = "Datenübertragung stoppen";

    private const string START_RECORD = "Aufzeichung starten";
    private const string STOP_RECORD = "Aufzeichung stoppen";

    public IeeInsole1Viewer MyIeeInsole1Viewer;
    public InsolePressureTestController PressureTestController;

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

    public Text rightSoleName;
    public Text rightSoleMac;
    public Button rightSoleStreamBtn;
    public Button rightSoleRecordBtn;
    public Button rightSoleDisconnectBtn;
    public Button rightSoleShutdownBtn;
    public Button rightSoleSwapSideBtn;
    public Text rightSoleConsole;

    public Button SaveDataButton;

    [Header("UI elements in SettingPanel")]
    public GameObject settingPanel;
    public Dropdown soleVersionDropdown;
    public Dropdown soleFrequenceDropdown;
    public Toggle autoConnectActivatedToggle;

    [Header("UI elements in SelectConnectModelPanel")]
    public GameObject SelectConnectModelPanel;

    [Header("UI elements in AutoConnectPanel")]
    public GameObject AutoConnectPanel;
    public Text rightSoleAutoConnectConsole;
    public Text leftSoleAutoConnectConsole;
    public Text AutoConnectConsole;


    private List<IeeSole> ieeSoleList;

    private bool isLeftSoleStreaming = false;
    private bool isLeftSoleRecording = false;

    private bool isRightSoleStreaming = false;
    private bool isRightSoleRecording = false;

    public IeeSoleSettingData IeeSoleSetting;

    public Vector3 rotationEuler = new Vector3(0, 0, 0);
    public bool isScanning = false;
    private bool DataSave = false;
    private bool leftSoleReady = false;
    private bool rightSoleReady = false;


    // Start is called before the first frame update
    void Start()
    {

        loadSavedSettings();

        // set the callback of the SoleDataController
        BleSoleListView.SetListView(true);

        if (Dontdestroy.instance.LastScene == 0)
        {
            SelectConnectModelPanel.SetActive(true);
            AutoConnectPanel.SetActive(false);

            // enable the SearchDeviceView
            SearchDeviceView.SetActive(true);
            SoleSensorView.SetActive(false);            
        }
        else
        {
            SelectConnectModelPanel.SetActive(false);
            AutoConnectPanel.SetActive(false);
            // disable the SearchDeviceView
            SearchDeviceView.SetActive(false);
            SoleSensorView.SetActive(true);
        }

        // initialize the BleSoleListView in SearchDeviceView
        BleSoleListView.Init();
        BleSoleListView.SetCallback(this);

        settingPanel.SetActive(false);
        MyIeeInsole1Viewer.OtherPanels.SetActive(true);

        if (PressureTestController != null)
        {
            PressureTestController.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Error: PressureTestController is null!!");
        }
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

    public void SetConnectionMode()
    {

    }


    public void OnAutoConnectModeSelected()
    {
        IeeSoleSetting.SoleAutoConnectActivated = true;
        // start to scan for insoles under automatic mode
        SelectConnectModelPanel.SetActive(false);
        AutoConnectPanel.SetActive(true);
        OnScanButtonClicked();
        rightSoleAutoConnectConsole.text = "Rechtesohle suchen...\n";
        leftSoleAutoConnectConsole.text = "Linkesohle suchen...\n";
        AutoConnectConsole.text = "Bitte warten Sie, denn die Verbindung zur Einlegesohle wird automatisch hergestellt...";
    }

    public void OnManuallConnectModeSelected()
    {
        IeeSoleSetting.SoleAutoConnectActivated = false;
        SelectConnectModelPanel.SetActive(false);
        AutoConnectPanel.SetActive(false);
    }





    /// <summary>
    /// Event function of the button "Suchen" (search for BLE devices)
    /// </summary>
    public void OnScanButtonClicked()
    {

        ieeSoleList = new List<IeeSole>();
        isScanning = false;

        BleSoleListView.Init();

        MainApp.MyPressuresManager.IeeSoleDataReceiver.ScanBleDevices(true);
    }

    /// <summary>
    /// Event function of the button "Verbinden" (connect to selected insoles)
    /// </summary>
    public void OnConnectButtonClicked()
    {
        MainApp.MyPressuresManager.StartPressureCollection();
        MainApp.MyPressuresManager.IeeSoleDataReceiver.ScanBleDevices(false);
        if (ieeSoleList == null || ieeSoleList.Count == 0)
        {
            Debug.LogError(tag + "  OnConnectButtonClicked: ieeSoleList is null in SolePluginTestView");
            return;
        }
        List<IeeSole> solesForConnect = new List<IeeSole>();
        for (int i = 0; i < ieeSoleList.Count; i++)
        {
            if (ieeSoleList[i].side != FootSide.NULL && ieeSoleList[i].selected)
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

    /// <summary>
    /// Event function of the button START_STREAM (start data streaming to the insole)
    /// </summary>
    /// <param name="side">side of the insole, left or right</param>
    public void OnStreamButtonClicked(string side)
    {
        if (side == "left")
        {
            if (!isLeftSoleStreaming)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.StartSoleStream(leftSoleMac.text, IeeSoleSetting.SoleSamplingRate);
                isLeftSoleStreaming = true;
                leftSoleStreamBtn.GetComponentInChildren<Text>().text = STOP_STREAM;
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.STOP_STREAM);
                isLeftSoleStreaming = false;
                leftSoleStreamBtn.GetComponentInChildren<Text>().text = START_STREAM;
            }
        }
        else if (side == "right")
        {
            if (!isRightSoleStreaming)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.StartSoleStream(rightSoleMac.text, IeeSoleSetting.SoleSamplingRate);
                isRightSoleStreaming = true;
                rightSoleStreamBtn.GetComponentInChildren<Text>().text = STOP_STREAM;
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.STOP_STREAM);
                isRightSoleStreaming = false;
                rightSoleStreamBtn.GetComponentInChildren<Text>().text = START_STREAM;
            }
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    /// <summary>
    /// Event function of the START_RECORD button, which enables sensor data recording while streaming
    /// </summary>
    /// <param name="side">side of the insole, left or right</param>
    public void OnRecordButtonClicked(string side)
    {

        if (side == "left")
        {
            if (!isLeftSoleRecording)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.START_RECORD);
                isLeftSoleRecording = true;
                leftSoleRecordBtn.GetComponentInChildren<Text>().text = STOP_RECORD;
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.STOP_RECORD);
                isLeftSoleRecording = false;
                leftSoleRecordBtn.GetComponentInChildren<Text>().text = START_RECORD;
            }
        }
        else if (side == "right")
        {
            if (!isRightSoleRecording)
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.START_RECORD);
                isRightSoleRecording = true;
                rightSoleRecordBtn.GetComponentInChildren<Text>().text = STOP_RECORD;
            }
            else
            {
                MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.STOP_RECORD);
                isRightSoleRecording = false;
                rightSoleRecordBtn.GetComponentInChildren<Text>().text = START_RECORD;
            }
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    /// <summary>
    /// Event function of the "Disconnect" button, which close the connection to the insole
    /// </summary>
    /// <param name="side">side of the insole, left or right</param>
    public void OnDisconnectButtonClicked(string side)
    {
        if (side == "left")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.DISCONNECT);
            isLeftSoleStreaming = false;
        }
        else if (side == "right")
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.DISCONNECT);
            isRightSoleStreaming = false;
        }
        else
        {
            Debug.LogError(" OnStreamButtonClicked: side is missing! ");
        }
    }

    /// <summary>
    /// Event function of the "Shutdown" button, which close the electronics
    /// </summary>
    /// <param name="side">side of the insole, left or right</param>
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

    /// <summary>
    /// Event function of the "Swap Side" button, which flips the side of the insole
    /// </summary>
    /// <param name="side">side of the insole, left or right</param>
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

    /// <summary>
    /// Event function of the "Zurück" button, which close connections to the insole and go back to
    /// the page searching for BLE devices
    /// </summary>
    public void OnBackButtonClicked()
    {
        MainApp.MyPressuresManager.StopPressureCollection();
        //MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.STOP_STREAM);
        //MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.STOP_STREAM);

        // set the callback of the SoleDataController
        BleSoleListView.SetListView(true);
        // initialize the BleSoleListView in SearchDeviceView
        BleSoleListView.Init();
        BleSoleListView.SetCallback(this);

        settingPanel.SetActive(false);
        // reset t
        rightSoleRecordBtn.GetComponentInChildren<Text>().text = START_RECORD;
        leftSoleRecordBtn.GetComponentInChildren<Text>().text = START_RECORD;

        rightSoleStreamBtn.GetComponentInChildren<Text>().text = START_STREAM;
        leftSoleStreamBtn.GetComponentInChildren<Text>().text = START_STREAM;

        isLeftSoleStreaming = false;
        isRightSoleStreaming = false;

        isLeftSoleRecording = false;
        isRightSoleRecording = false;

        // enable the SearchDeviceView again
        SearchDeviceView.SetActive(true);
        SoleSensorView.SetActive(false);


        // close the connections
        MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(leftSoleMac.text, IeeSoleCommand.DISCONNECT);
        MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.DISCONNECT);
        //MainApp.MyPressuresManager.IeeSoleDataReceiver.SendCommandsToSole(rightSoleMac.text, IeeSoleCommand.CLOSE_GATT);


    }

    /// <summary>
    /// Event function of the next button, which loads the Main Manu after all soles are connected
    /// </summary>
    public void OnPressurePracticeFinishedButtonClicked()
    {
        Debug.Log(this.gameObject.name + " connected to Thorsis insole (V1) : " + leftSoleName.text + " (" + leftSoleMac.text + ")  and " + rightSoleName.text + " (" + rightSoleMac.text + ")");
        MyInsoleControlApp.Controller.InsolesConnectedAndLoadMainMenu(leftSoleName.text, rightSoleName.text, leftSoleMac.text, rightSoleMac.text);
    }

    private const int SKIP_PRE_TEST_DIALOG_ID = 123;
    public void OnSkipPressurePracticeFinishedButtonClicked()
    {
        this.MainApp.MyDialogManager.ShowDialog(SKIP_PRE_TEST_DIALOG_ID, "Hinweis", "Sind Sie sicher, dass Sie die Einführung überspringen und mit der Standardeinstellung des Spiels fortfahren wollen? Dies könnte zu einer abweichenden Reaktion der Sensoren auf den ausgeübten Druck führen.",
            "Trotzdem weiter", "Einführung fortsetzen", this);
    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId== SKIP_PRE_TEST_DIALOG_ID)
        {
            Debug.Log(this.gameObject.name + " connected to Thorsis insole (V1) : " + leftSoleName.text + " (" + leftSoleMac.text + ")  and " + rightSoleName.text + " (" + rightSoleMac.text + ")");
            this.PressureTestController.saveDefaultPreThresholdsToGameContainer();
            MyInsoleControlApp.Controller.InsolesConnectedAndLoadMainMenu(leftSoleName.text, rightSoleName.text, leftSoleMac.text, rightSoleMac.text);
        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == SKIP_PRE_TEST_DIALOG_ID)
        {

        }
    }

    /// <summary>
    /// Event function of the "Daten Speichern" button, which saves the sensor data in 
    /// the external storage in file "/sole_data_log/IeeSoleData.txt"
    /// </summary>
    public void OnSaveDataButtonClicked()
    {
        DataSave = !DataSave;
        if (DataSave)
        {
            SaveDataButton.GetComponentInChildren<Text>().text = "Datenspeicherung stoppen";
            MainApp.MyPressuresManager.IeeSoleDataReceiver.EnableDataSaving();
        }
        else
        {
            MainApp.MyPressuresManager.IeeSoleDataReceiver.DisableDataSaving();
            SaveDataButton.GetComponentInChildren<Text>().text = "Datenspeicherung starten";
        }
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

    /// <summary>
    /// method to initialize the setting variables depending on
    /// the saved sole version and sampling frequence in the local storage
    /// </summary>
    private void loadSavedSettings()
    {
        IeeSoleSetting = IeeSoleSettingData.reload();

        if (IeeSoleSetting == null)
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
        autoConnectActivatedToggle.isOn = IeeSoleSetting.SoleAutoConnectActivated;
    }

    /// <summary>
    /// event method of the soleVersionDropDown
    /// </summary>
    public void OnSoleVersionChanged()
    {
        //IeeSoleSetting.SoleVersion = soleVersionDropdown.value;
        //Debug.Log("sole version " + IeeSoleSetting.SoleVersion + " has been changed ... ");
    }

    /// <summary>
    /// event method of the soleVersionDropDown
    /// </summary>
    public void OnSampingFrequenceChanged()
    {
        //IeeSoleSetting.SoleSamplingRate = soleFrequenceDropdown.value;
        //Debug.Log("sole sampling frequence " + IeeSoleSetting.SoleSamplingRate + " has been changed ... ");
    }

    /// <summary>
    /// event method of the save setting button
    /// </summary>
    public void OnSaveSettingButtonClicked()
    {
        IeeSoleSetting.SoleVersion = soleVersionDropdown.value;
        Debug.Log("sole version " + IeeSoleSetting.SoleVersion + " has been changed ... ");

        IeeSoleSetting.SoleSamplingRate = soleFrequenceDropdown.value;
        Debug.Log("sole sampling frequence " + IeeSoleSetting.SoleSamplingRate + " has been changed ... ");

        IeeSoleSetting.SoleAutoConnectActivated = autoConnectActivatedToggle.isOn;
        Debug.Log("sole auto connect " + (IeeSoleSetting.SoleAutoConnectActivated? " activated ... ": "deactivated"));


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
        Callbacks from the BleSoleListItemController
    ************************************************/
    /// <summary>
    /// callback function from the BleSoleListItemController, which sends the info
    /// of the selected insole in the "SearchDeviceView"
    /// </summary>
    /// <param name="sole"></param>
    /// <param name="selected"></param>
    public void OnSelectToggleStatusChanged(IeeSole sole, bool selected)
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
                ieeSoleList[i].selected = selected;
                return;
            }
        }
        Debug.LogError(tag + "  OnSelectToggleStatusChanged: no matched sole was found in ieeSoleList of SolePluginTestView");
    }

    /// <summary>
    /// callback function from the BleSoleListItemController, which flip the side 
    /// of the insole manually ...
    /// </summary>
    /// <param name="sole"></param>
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
                switch (ieeSoleList[i].side)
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

    public void OnManuallConnectButtonClicked()
    {
        AutoConnectPanel.SetActive(false);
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
        if (!ieeSole.name.Contains("inSole"))
        {
            Debug.Log("ignore device " + ieeSole.name + ieeSole.mac);
            return;
        }

        // select the insole automatically under automatic mode
        if (IeeSoleSetting.SoleAutoConnectActivated)
        {
            ieeSole.selected = true;
            if (ieeSole.side == FootSide.LEFT)
            {
                leftSoleAutoConnectConsole.text += "Verbindung zur Linkesohle gestartet...\n";
            } 
            else if (ieeSole.side == FootSide.RIGHT)
            {
                rightSoleAutoConnectConsole.text += "Verbindung zur Rechtesohle gestartet...\n";
            }
        }

        ieeSoleList.Add(ieeSole);

        BleSoleListView.SetListData(ieeSoleList);
        BleSoleListView.ShowDataOnList();

        // connect to insoles under automatic mode if both sides were found
        if (IeeSoleSetting.SoleAutoConnectActivated)
        {
            if (ieeSoleList.Count == 2)
            {
                if ((ieeSoleList[0].side==FootSide.LEFT && ieeSoleList[1].side == FootSide.RIGHT)||
                    (ieeSoleList[0].side == FootSide.RIGHT && ieeSoleList[1].side == FootSide.LEFT))
                {
                    Debug.Log("Detected two sides of insoles, auto connection started ...");
                    OnConnectButtonClicked();
                }
            }
        }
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
                }
                else if (sole.side == FootSide.RIGHT)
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
            leftSoleConsole.text = "verbindung beendet...";
        }
        else if (mac == rightSoleMac.text)
        {
            rightSoleConsole.text = "verbindung beendet...";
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
            leftSoleConsole.text = "bereit zur Datenübertragung";

            // start streaming to the left insole automatically under automatic mode
            if (IeeSoleSetting.SoleAutoConnectActivated)
            {
                OnStreamButtonClicked("left");
                leftSoleReady = false;
                Debug.Log("start streaming to the left insole automatically under automatic mode...");
                leftSoleAutoConnectConsole.text += "Streaming zur Linkesohle gestartet...\n";
            }
        }
        else if (mac == rightSoleMac.text)
        {
            rightSoleConsole.text = "bereit zur Datenübertragung";

            // start streaming to the left insole automatically under automatic mode
            if (IeeSoleSetting.SoleAutoConnectActivated)
            {
                OnStreamButtonClicked("right");
                rightSoleReady = false;
                Debug.Log("start streaming to the right insole automatically under automatic mode...");
                rightSoleAutoConnectConsole.text += "Streaming zur Rechtesohle gestartet...\n";
            }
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
        MyIeeInsole1Viewer.VisualizeSoleData(ieeSoleData);

        if (ieeSoleData.side == (int)FootSide.LEFT)
        {
            leftSoleMac.text = ieeSoleData.mac;
            leftSoleName.text = "inSoles-LEFT";
            //leftSoleStreamBtn.GetComponentInChildren<Text>().text = STOP_STREAM;

            if (!leftSoleReady)
            {
                leftSoleReady = true;
                if (leftSoleReady & rightSoleReady)
                {
                    //show the sensor data view
                    SelectConnectModelPanel.SetActive(false);
                    AutoConnectPanel.SetActive(false);
                    if (PressureTestController != null)
                    {
                        PressureTestController.gameObject.SetActive(true);
                        MyIeeInsole1Viewer.OtherPanels.SetActive(false);
                    } else
                    {
                        Debug.LogError("Error: PressureTestController is null!!");
                    }
                }
            }
        }
        else if (ieeSoleData.side == (int)FootSide.RIGHT)
        {
            rightSoleMac.text = ieeSoleData.mac;
            rightSoleName.text = "inSoles-RIGHT";
            //rightSoleStreamBtn.GetComponentInChildren<Text>().text = STOP_STREAM;

            if (!rightSoleReady)
            {
                rightSoleReady = true;
                if (leftSoleReady & rightSoleReady)
                {
                    //show the sensor data view
                    SelectConnectModelPanel.SetActive(false);
                    AutoConnectPanel.SetActive(false);
                    if (PressureTestController != null)
                    {
                        PressureTestController.gameObject.SetActive(true);
                        MyIeeInsole1Viewer.OtherPanels.SetActive(false);
                    }
                    else
                    {
                        Debug.LogError("Error: PressureTestController is null!!");
                    }
                }
            }
        }
        else
        {
            Debug.LogError("invalid mac was received from Android plugin -> " + ieeSoleData.mac);
        }

        if (PressureTestController != null)
        {
            PressureTestController.UpdatePressure(ieeSoleData);
        }
        else
        {
            Debug.LogError("Error: PressureTestController is null!!");
        }

    }

    public void OnBothIeeSolesUpdated(IeeSoleData leftSoleData, IeeSoleData rightSoleData)
    {

    }


}
