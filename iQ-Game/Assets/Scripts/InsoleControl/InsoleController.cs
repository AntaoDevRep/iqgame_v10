using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InsoleController: Insole_Control_Element, IPressuresInputCallback, IMyDialogCallback
{
    [Header("Game data container")]
    public MainGameDataContainer GameDataContainer;
    [Header("Panel to choose the insoles")]
    public GameObject InsoleSelectorObject;
    public ChooseInsolePanel InsoleSelector;
    [Header("Panel to show sensor data of the Thorsis Insole V1")]
    public GameObject ThorsisInsole1ViewerObject;
    public ThorsisInsole1Viewer MyThorsisInsole1Viewer;
    [Header("Panel to show sensor data of the Thorsis Insole V2")]
    public GameObject ThorsisInsole2ViewerObject;
    public ThorsisInsole2Viewer MyThorsisInsole2Viewer;
    [Header("Panel to show sensor data of the IEE Insole V1")]
    public GameObject IeeInsole1ViewerObject;
    public IeeInsole1Viewer MyIeeInsole1Viewer;
    public IeeInsole1Controller MyIeeInsole1Controller;
    [Header("Global object alive among scenes")]
    Dontdestroy dontdestroy = null;
    int LastScene = 0;

    private const int KEEP_OR_DELETE_GAME_DATA_DIAGLOG = 1012;

    private string insole1NameValue;
    private string insole2NameValue;
    private string insole1MacValue;
    private string insole2MacValue;

    // Startinsole2Mac; is called before the first frame update
    void Start()
    {
        try
        {
            GameDataContainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            // recheck the instance of the PressuresManager
            if (!MainApp.PressuresManagerInitialized())
            {
                return;
            }
        }
        catch (Exception ex)
        {
            if (GameDataContainer == null)
            {
                Debug.LogError(this.gameObject.name + " Donotdestroy(Gamedatacontainer) could not be found here. The model will be set to default mode.");
            }

            Debug.LogError(this.gameObject.name + " error by getting instance, " + ex);
        }

        try
        {
            dontdestroy = GameObject.Find("Donotdestroy").GetComponentInChildren<Dontdestroy>();
        }
        catch (Exception e)
        {
            Debug.LogError("unable to find object Donotdestroy: " + e);
            return;
        }

        // if the app is initially started, then enable the insole selecting page
        // otherwise show the sensor data of the already connected insoles ...
        if (dontdestroy != null)
        {
            Debug.Log("Last Scene was " + dontdestroy.LastScene);
            if (dontdestroy.LastScene != 0)
            {
                if (Application.platform == RuntimePlatform.Android)
                {
                    ConnectToInsole(PressuresInput.IEE_INSOLE);
                } else
                {
                    ConnectToInsole(MainApp.MyPressuresManager.CurrentPressuresInput);
                }
            } else
            {
                InsoleSelectorObject.SetActive(true);
                ThorsisInsole1ViewerObject.SetActive(false);
                ThorsisInsole2ViewerObject.SetActive(false);
                IeeInsole1ViewerObject.SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Navigate to the related connection manager after the user selected the applied insoles
    /// </summary>
    /// <param name="pressuresInput"></param>
    public void ConnectToInsole(PressuresInput  pressuresInput)
    {
        Debug.Log("start the connection manager to " + pressuresInput.ToString());
        MainApp.MyPressuresManager.CurrentPressuresInput = pressuresInput;

        if (Application.platform == RuntimePlatform.Android)
        {
            if (pressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                InsoleSelectorObject.SetActive(false);
                ThorsisInsole1ViewerObject.SetActive(true);
                ThorsisInsole2ViewerObject.SetActive(false);
                IeeInsole1ViewerObject.SetActive(false);

                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, this, null, false, 0, 0);
                MainApp.MyPressuresManager.StartPressureCollection();
                MyThorsisInsole1Viewer.StartDisplay();
            }
            else if (pressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                InsoleSelectorObject.SetActive(false);
                ThorsisInsole1ViewerObject.SetActive(false);
                ThorsisInsole2ViewerObject.SetActive(true);
                IeeInsole1ViewerObject.SetActive(false);

                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, this, null, false, 0, 0);
                MainApp.MyPressuresManager.StartPressureCollection();
                MyThorsisInsole2Viewer.StartDisplay();
            }
            else if (pressuresInput == PressuresInput.IEE_INSOLE)
            {
                InsoleSelectorObject.SetActive(false);
                ThorsisInsole1ViewerObject.SetActive(false);
                ThorsisInsole2ViewerObject.SetActive(false);
                IeeInsole1ViewerObject.SetActive(true);
                InsoleSelectorObject.SetActive(false);

                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, null, MyIeeInsole1Controller, null, SoleDataEventMode.SINGLE);
                MainApp.MyPressuresManager.StartPressureCollection();
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            MainApp.MyPressuresManager.StartPressureCollection();
            if (pressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                InsoleSelectorObject.SetActive(false);
                ThorsisInsole1ViewerObject.SetActive(true);
                ThorsisInsole2ViewerObject.SetActive(false);
                IeeInsole1ViewerObject.SetActive(false);

                MyThorsisInsole1Viewer.StartDisplay();
            }
            else if (pressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                InsoleSelectorObject.SetActive(false);
                ThorsisInsole1ViewerObject.SetActive(false);
                ThorsisInsole2ViewerObject.SetActive(true);
                IeeInsole1ViewerObject.SetActive(false);

                MyThorsisInsole2Viewer.StartDisplay();
            }
            else if (pressuresInput == PressuresInput.IEE_INSOLE)
            {
                InsoleSelectorObject.SetActive(false);
                ThorsisInsole1ViewerObject.SetActive(false);
                ThorsisInsole2ViewerObject.SetActive(false);
                IeeInsole1ViewerObject.SetActive(true);
                InsoleSelectorObject.SetActive(false);
            }
        }

    }

    /// <summary>
    /// stop all connections to insoles and go back to Choose Insole Panel
    /// </summary>
    public void StopConnectionsAndEnableSoleSelection()
    {
        MyThorsisInsole1Viewer.StopDisplay();
        MyThorsisInsole2Viewer.StopDisplay();
        MainApp.MyPressuresManager.StopPressureCollection();

        InsoleSelectorObject.SetActive(true);
        ThorsisInsole1ViewerObject.SetActive(false);
        ThorsisInsole2ViewerObject.SetActive(false);
        IeeInsole1ViewerObject.SetActive(false);
    }

    public void InsolesConnectedAndLoadMainMenu(String insole1Name, String insole2Name, String insole1Mac, String insole2Mac)
    {
        MainApp.MyPressuresManager.StopPressureCollection();

        GameDataContainer.firstInsoleName = insole1Name;
        GameDataContainer.secondInsoleName = insole2Name;
        GameDataContainer.firstInsoleMac =  insole1Mac;
        GameDataContainer.secondInsoleMac = insole2Mac;

        this.insole1NameValue = insole1Name;
        this.insole2NameValue = insole2Name;

        this.insole1MacValue = insole1Mac;
        this.insole2MacValue = insole2Mac;

        // if the app is initially started, then go to main menu
        // otherwise return to the last scene with the already existed insole connections ...
        if (dontdestroy != null)
        {
            Debug.Log("Last Scene was " + dontdestroy.LastScene);
            if (dontdestroy.LastScene != 0)
            {
                MainApp.MyDialogManager.ShowDialog(KEEP_OR_DELETE_GAME_DATA_DIAGLOG, "Hinweise", "Möchten Sie die bereits gespeicherten Spieldaten behalten?\n Wenn ja, könnten Sie an der unterbrochenen Stelle fortfahren. Wenn nein, müssen Sie im Hauptmenü ein neues Spielprofil erstellen. ", "Ja", "Nein", this);
            }
            else
            {
                MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
            }
        }

    }

    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {

    }

    public void OnAbsolutePressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {

    }

    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == KEEP_OR_DELETE_GAME_DATA_DIAGLOG)
        {
            //load last scene directly to resume the test process
            MainApp.MyMenuManager.StartScene(dontdestroy.LastScene);
        }

    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == KEEP_OR_DELETE_GAME_DATA_DIAGLOG)
        {
            //clear the data and restart main menu
            if (GameDataContainer != null)
            {
                GameDataContainer.restartMainGameDataContainer();
                GameDataContainer.firstInsoleName = insole1NameValue;
                GameDataContainer.secondInsoleName = insole2NameValue;
                GameDataContainer.firstInsoleMac = insole1MacValue;
                GameDataContainer.secondInsoleMac = insole2MacValue;
            }
            MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        }
    }
}
