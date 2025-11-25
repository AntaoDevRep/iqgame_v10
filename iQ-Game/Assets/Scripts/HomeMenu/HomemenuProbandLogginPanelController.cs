using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/**
 * This script controls the elements in the Proband LogginPanel
 */
public class HomemenuProbandLogginPanelController : HomemenuApplicationElement, IWebRequestCallback, IMyDialogCallback, ScrollListViewCallback
{
    private const int PROBAND_DATA_NOT_FOUND = 1;
    private const int PROBAND_ID_IS_EMAPTY = 2;

    [Header("GameObjects in the LogginPanel")]
    public GameObject Panel;
    [Header("---------1--------")]
    public InputField ProbandIdInputField;
    public Button ProbandLogginButton;
    public Text ProbandServerIDText;
    public Text StudyNameText;
    public Text CreatedOnText;
    public Text GroupText;
    public GameObject SuccedCheckMark;
    [Header("---------2--------")]
    public Dropdown GameVersionDropDown;
    [Header("---------3--------")]
    public Toggle WithTutorialToggle;
    public Toggle NoTutorialToggle;
    [Header("---------4--------")]
    public Toggle UseDefaultCaliThresToggle;
    public Toggle RecaliInsoleToggle;
    [Header("---------5--------")]
    public Button NextStepButton;
    //[Header("Patient Data")]
    //public string ProbandId;
    //public string ProbandServerId;
    //public string ProbandStudyName;
    //public string CreatedOnDate;
    //public string ProbandStudyGroup;
    ////public string Study;
    ////public string TesterId;
    //public bool TutorialEnabled;
    //public bool UseDefaultCalibrationThreshold;
    //public int GameVersion;
    [Header("Flag value to track whether the user has clicked on Proband Einloggen button")]
    public bool ProbandLoggedIn;
    [Header("Controller of the list view that shows the registered proband ids")]
    public ScrollListViewController ProbandsListViewController;
    public List<string> pseudonyms;
    public List<string> probandIds;

    private bool UI_initialized = false;

    // Start is called before the first frame update
    void Start()
    {
        //AddEventsToToggles();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {
        probandIds = new List<string>();
        SuccedCheckMark.SetActive(false);

        if (this.HomemenuApp.Model.Gamedatacontainer != null)
        {
            if (this.HomemenuApp.Model.Gamedatacontainer.GameData.getWithTutorial())
            {
                WithTutorialToggle.isOn = true;
                NoTutorialToggle.isOn = false;
            } else
            {
                WithTutorialToggle.isOn = false;
                NoTutorialToggle.isOn = true;
            }

            if (this.HomemenuApp.Model.Gamedatacontainer.GameData.isStandardCalibrationEnabled())
            {
                UseDefaultCaliThresToggle.isOn = true;
                RecaliInsoleToggle.isOn = false;
            }
            else
            {
                UseDefaultCaliThresToggle.isOn = false;
                RecaliInsoleToggle.isOn = true;
            }
            GameVersionDropDown.value = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber() - 1;
        }
        else
        {
            Debug.LogError(this.gameObject.name + "/Init()/" + "HomemenuApp.Model.Gamedatacontainer is null");
        }
        UI_initialized = true;
        ProbandLoggedIn = false;
    }

    public void OnWithTutorialToggleSelected()
    {
        if (UI_initialized && WithTutorialToggle.isOn)
        {
            if (HomemenuApp.Model.Gamedatacontainer.GameData != null)
            {
                HomemenuApp.Model.Gamedatacontainer.GameData.setWithTutorial(true);
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnWithTutorialToggleSelected()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
    }

    public void OnWithoutTutorialToggleSelected()
    {
        if (UI_initialized && NoTutorialToggle.isOn)
        {
            if (HomemenuApp.Model.Gamedatacontainer.GameData != null)
            {
                HomemenuApp.Model.Gamedatacontainer.GameData.setWithTutorial(false);
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnWithoutTutorialToggleSelected()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
    }

    public void OnUseDefaultCalibrationToggleSelected()
    {
        if (UI_initialized && UseDefaultCaliThresToggle.isOn )
        {
            if (HomemenuApp.Model.Gamedatacontainer.GameData != null)
            {
                HomemenuApp.Model.Gamedatacontainer.GameData.setStandardCalibrationEnabled(true);
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnUseDefaultCalibrationToggleSelected()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
    }

    public void OnReCalibrationToggleSelected()
    {
        if (UI_initialized && RecaliInsoleToggle.isOn)
        {
            if (HomemenuApp.Model.Gamedatacontainer.GameData != null)
            {
                HomemenuApp.Model.Gamedatacontainer.GameData.setStandardCalibrationEnabled(false);
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnReCalibrationToggleSelected()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
    }


    // a sub method that will be called if the web request to load the proband data is finished
    private void onLoadProbandsListFromServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            ProbandLoggedIn = true;
            Debug.Log("succeed to get probands list by id: " + downloadText);
            try
            {
                JSONObject jSONObject = new JSONObject(downloadText);
                //jSONObject = jSONObject.GetField("data");
                bool probandFound = false;
                if (jSONObject.IsArray)
                {
                    probandIds = new List<string>();
                    pseudonyms = new List<string>();
                    for (int i = 0; i < jSONObject.list.Count; i++)
                    {
                        JSONObject proband = jSONObject.list[i];
                        if (proband.HasField("pseudonym"))
                        {
                            String pseudonym = proband.GetField("pseudonym").str;
                            pseudonyms.Add(pseudonym);
                            if (proband.HasField("_id"))
                            {
                                JSONObject id = proband.GetField("_id");
                                if (id.IsString)
                                {
                                    probandIds.Add(id.str);
                                }
                                else if (id.IsNumber)
                                {
                                    probandIds.Add(id.n.ToString());
                                }
                            }
                        }
                    }
                    if (ProbandsListViewController != null)
                    {
                        ProbandsListViewController.RemoveAllData();
                        ProbandsListViewController.SetListView(true);
                        ProbandsListViewController.SetCallback(this);
                        ProbandsListViewController.SetListData(pseudonyms);
                        ProbandsListViewController.ShowDataOnList();
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to parse the web response to a instance of the Game.ServerUserData");
            }

        }
        else
        {
            Debug.Log("failed to load data from server with proband id: " + downloadText);
            //show dialog to notice user
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_DATA_NOT_FOUND, "Fehleingabe", "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this);
        }
    }

    private void onProbandSelected(int pos)
    {
        if (pos >= probandIds.Count)
        {
            Debug.LogError("wrong selected item position from the proband list view... ");
        }
        else if (pseudonyms.Count != probandIds.Count)
        {
            Debug.LogError("wrong count of downloaded pseudonyms or probandIds from the server.. ");
        }
        else
        {
            string id = probandIds[pos];
            string probandId = pseudonyms[pos];
            string studyId = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
            //this.HomemenuApp.WebRequestManager.GetProbandDataFromServer(id);
            this.HomemenuApp.WebRequestManager.GetProbandDataFromServer(studyId, probandId);
        }

        if (ProbandsListViewController != null)
        {
            ProbandsListViewController.SetListView(false);
        }
    }
    // a sub method that will be called if the web request to load the proband data is finished
    private void onLoadProbandDataFromServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            ProbandLoggedIn = true;
            Debug.Log("succeed to get proband data by id: " + downloadText);
            try
            {
                JSONObject jSONObject = new JSONObject(downloadText);
                //jSONObject = jSONObject.GetField("data");
                string proband_id="", study_name = "", study_group = "", created_date = "", proband_sever_id = "";
                if (this.HomemenuApp.Model.Gamedatacontainer != null)
                {
                    if (jSONObject.HasField("pseudonym"))
                    {
                        JSONObject id = jSONObject.GetField("pseudonym");
                        if (id.IsString)
                        {
                            proband_id = id.str;
                        }
                        else if (id.IsNumber)
                        {
                            proband_id = id.n.ToString();
                        }
                    }
                    if (jSONObject.HasField("studyId"))
                    {
                        study_name = jSONObject.GetField("studyId").str;
                    }
                    if (jSONObject.HasField("group"))
                    {
                        study_group = jSONObject.GetField("group").str;
                    }
                    if (jSONObject.HasField("registrationDate"))
                    {
                        created_date = jSONObject.GetField("registrationDate").str;
                    }
                    if (jSONObject.HasField("_id"))
                    {
                        proband_sever_id = jSONObject.GetField("_id").str;
                    }

                    this.ProbandIdInputField.text = proband_id;
                    this.ProbandServerIDText.text = proband_sever_id;
                    this.StudyNameText.text = study_name;
                    this.CreatedOnText.text = created_date;
                    this.GroupText.text = study_group;
                    SuccedCheckMark.SetActive(true);

                    //TODO save proband_id="", study_name = "", study_group = "", created_date = "", proband_sever_id = "" to the Gamedatacontainer in the Model
                    if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
                    {
                        HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = proband_id;
                        HomemenuApp.Model.Gamedatacontainer.Userdata.Study = study_name;    
                    }
                    else
                    {
                        Debug.LogError(this.gameObject.name + "/onLoadProbandDataFromServerFinished()/" + "HomemenuApp.Model.Gamedatacontainer.Userdata is null");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to parse the web response to a instance of the Game.ServerUserData");
            }

        }
        else
        {
            Debug.Log("failed to load data from server with proband id: " + downloadText);
            //show dialog to notice user
            //this.HomemenuApp.Dialog.ShowDialog(PROBAND_DATA_NOT_FOUND, "Fehleingabe", "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this);

            // for demo purpose 
            if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
            {
                HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = this.ProbandIdInputField.text;
                HomemenuApp.Model.Gamedatacontainer.Userdata.Study = "demo";
                SuccedCheckMark.SetActive(true);
                ProbandLoggedIn = true;
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/onLoadProbandDataFromServerFinished()/" + "HomemenuApp.Model.Gamedatacontainer.Userdata is null");
            }
        }
    }


    /********************************************/
    /*****     Event handler of view UIs    *****/
    /********************************************/

    // an event handler when the user clicked on "Probandenliste" to request all registered probands from the server
    public void OnGetProbandIdsButtonClicked()
    {
        // load data from IQ-Trial server...
        if (this.HomemenuApp.WebRequestManager == null)
        {
            Debug.LogError("webRequestManager is null...");
            return;
        }
        if (this.HomemenuApp.Model.Gamedatacontainer == null)
        {
            Debug.LogError("Gamedatacontainer is null...");
            return;
        }
        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        string studyId = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
        this.HomemenuApp.WebRequestManager.GetProbandsListFromServer(studyId);
        SuccedCheckMark.SetActive(false);
        this.ProbandIdInputField.text = "";
    }


    // a event handler when the user clicks on the "Proband Einloggen" button
    public void OnProbandLogginButtonClicked()
    {
        string inputedProbandId = this.ProbandIdInputField.text;
        if (inputedProbandId == "" || inputedProbandId == null)
        {
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_ID_IS_EMAPTY, "Fehleingabe", "Bitte geben Sie eine gültige Probanden-ID an.", "Ok", "", this);
            return;
        }

        // load data from IQ-Trial server...
        if (this.HomemenuApp.WebRequestManager == null)
        {
            Debug.LogError("webRequestManager is null...");
            return;
        }

        if (this.HomemenuApp.Model.Gamedatacontainer == null)
        {
            Debug.LogError("Gamedatacontainer is null...");
            return;
        }

        if (HomemenuApp.Model.offlineModusActivated)
        {
            ProbandLoggedIn = true;
            SuccedCheckMark.SetActive(true);

            // save the proband id to the Gamedatacontainer is case of offline mode
            if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
            {
                HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = inputedProbandId;
                HomemenuApp.Model.Gamedatacontainer.Userdata.Study = "Gamification Offline";
                HomemenuApp.Model.Gamedatacontainer.Userdata.TesterId = "Tester Offline";

                HomemenuApp.Model.Gamedatacontainer.Userdata.TestDeviceId = "";
                HomemenuApp.Model.Gamedatacontainer.Userdata.LogininTime = "";
                HomemenuApp.Model.Gamedatacontainer.Userdata.TestId = "";

            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnProbandLogginButtonClicked()/" + "HomemenuApp.Model.Gamedatacontainer.Userdata is null");
            }

            // skip logining to the server and go to next steps directly ... 
            return;
        }

        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        string studyId = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
        this.HomemenuApp.WebRequestManager.GetProbandDataFromServer(studyId, inputedProbandId);
        //this.HomemenuApp.WebRequestManager.GetProbandsListFromServer();
        SuccedCheckMark.SetActive(false);
    }

    // a event handler when the user changes the version of game with "VersionDropDown" 
    public void OnGameVersionDropDownChanged()
    {
        if (UI_initialized)
        {
            if (GameVersionDropDown != null && HomemenuApp.Model.Gamedatacontainer.GameData != null)
            {
                HomemenuApp.Model.Gamedatacontainer.GameData.setGameLevel(GameVersionDropDown.value + 1);
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnGameVersionDropDownChanged()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
    }

    // a event handler when the user clicks on the "Weiter" button
    public void OnNextStepButtonClicked()
    {
        if (ProbandLoggedIn)
        {
            Debug.Log("user clickes the next step button...");
            // save personal data to game data container
            if (HomemenuApp.Model.Gamedatacontainer != null)
            {
                if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
                {
                    Debug.Log(this.gameObject.name + "/OnNextStepButtonClicked()/: " + HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId);
                }
                Debug.Log(this.gameObject.name + "/OnNextStepButtonClicked()/: " + HomemenuApp.Model.Gamedatacontainer.CalibrationDataSet.getThresholds());               
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnNextStepButtonClicked()/" + "HomemenuApp.Model.Gamedatacontainer is null");
            }

            // save user input and test data
            HomemenuApp.Model.SaveUserInputs();
            HomemenuApp.Model.saveTesterData();

            // show the fault calibration thresholds and go to next scene directly
            HomemenuApp.View.EnablePanel(HomemenuView.THIRD_PANEL);


            //HomemenuApp.Model.UseDefaultCalibrationThresholds = UseDefaultCalibrationThreshold;

            //if (UseDefaultCalibrationThreshold)
            //{
            //    // set default value to calibration thresholds
            //    HomemenuApp.Model.SetupDefaultCalibrationThresholds(ProbandId, "FamilyName", "GivenName", ProbandStudyName, HomemenuApp.Model.testerUserId, GameVersion, TutorialEnabled);
            //}
            //else
            //{
            //    HomemenuApp.Model.SaveUserInputsToGameDataContainer(ProbandId, "FamilyName", "GivenName", ProbandStudyName, HomemenuApp.Model.testerUserId, GameVersion, TutorialEnabled);
            //}
            //HomemenuApp.View.EnablePersonalInfoInputerPanelInFristPanel();
        }
        else
        {
            Debug.Log("user has to loggin firstly...");
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_ID_IS_EMAPTY, "Fehleingabe", "Bitte loggen Sie sich zunächst mit Ihrer Probanden-ID an.", "Ok", "", this);
        }
    }


    /// <summary>
    /// event handler of the go to gait analysis button
    /// </summary>
    public void OnStartGaitAnalysisButtonClicked()
    {
        if (ProbandLoggedIn)
        {
            Debug.Log("user clickes the tartGaitAnalysis button...");
            HomemenuApp.Model.SaveUserInputs();
            HomemenuApp.Model.saveTesterData();
            MainApp.MyMenuManager.NextScene = Scenes.GAIT;
            MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        }
        else
        {
            Debug.Log("user has to loggin firstly...");
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_ID_IS_EMAPTY, "Fehleingabe", "Bitte loggen Sie sich zunächst mit Ihrer Probanden-ID an.", "Ok", "", this);
        }
    }

    /********************************************/
    /**** Callbacks of web requests/ dialog  ****/
    /********************************************/
    // callbacks of the web request
    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        if (requestType == WebRequestType.GET_PROBANDS_LIST)
        {
            onLoadProbandsListFromServerFinished(responseCode, error, downloadText);
        }
        else if (requestType == WebRequestType.GET_PROBAND_DATA)
        {
            onLoadProbandDataFromServerFinished(responseCode, error, downloadText);
        }
        else
        {
            Debug.LogError("Wrong call back was set to the " + this.name);
        }
    }

    public void OnServerReachable()
    {

    }

    public void OnServerUnreachable(long responseCode, string error)
    {

    }

    // callbacks of the dialog manager
    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == PROBAND_DATA_NOT_FOUND)
        {
            // write the next step ...
        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == PROBAND_DATA_NOT_FOUND)
        {
            // write the next step ...
        }
    }

    // call back of the proband ids list view
    public void onButtonClicked(int position)
    {
        onProbandSelected(position);

    }
}
