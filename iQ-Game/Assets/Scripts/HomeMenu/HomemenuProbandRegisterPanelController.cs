using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
 * This script controls the elements in the Proband Register Panel
 */
public class HomemenuProbandRegisterPanelController : HomemenuApplicationElement, IWebRequestCallback, IMyDialogCallback
{
    private const int PROBAND_DATA_NOT_FOUND = 1;
    private const int NEED_TO_REGISTER_FIRSTLY = 20;
    private const int GIVEN_NAME_IS_EMAPTY = 2;
    private const int Family_NAME_IS_EMAPTY = 3;
    private const int TESTER_IS_EMAPTY = 4;
    private const int STUDY_IS_EMAPTY = 5;

    [Header("GameObjects in the Register")]
    public GameObject Panel;
    [Header("---------1--------")]
    public InputField GivenNameInputField;
    public InputField FamilyNameInputField;
    public InputField TesterInputField;
    public Dropdown StudyDropdown;
    public Button ProbandRegisterButton;
    public Text ProbandIdText;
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
    //public string GivenName;
    //public string FamilyName;
    //public string Study;
    //public string TesterId;
    //public bool TutorialEnabled;
    //public bool UseDefaultCalibrationThreshold;
    //public int GameVersion;
    [Header("Flag value to track whether the user has clicked on Proband Registieren button")]
    public bool ProbandRegistered;

    private bool UI_initialized = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init()
    {
        if (this.HomemenuApp.Model.Gamedatacontainer != null)
        {
            if (this.HomemenuApp.Model.Gamedatacontainer.GameData.getWithTutorial())
            {
                WithTutorialToggle.isOn = true;
                NoTutorialToggle.isOn = false;
            }
            else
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

            GameVersionDropDown.value = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber()-1;
        }
        else
        {
            Debug.LogError(this.gameObject.name + "/Init()/" + "HomemenuApp.Model.Gamedatacontainer is null");
        }
        UI_initialized = true;
        ProbandRegistered = false;

        //if (this.HomemenuApp.Model.Gamedatacontainer != null)
        //{
        //    ProbandId = Const.NOT_SET_STRING;
        //    GivenName = Const.NOT_SET_STRING;
        //    FamilyName = Const.NOT_SET_STRING;
        //    Study = Const.NOT_SET_STRING;
        //    TesterId = Const.NOT_SET_STRING;
        //    TutorialEnabled = this.HomemenuApp.Model.Gamedatacontainer.GameData.getWithTutorial();
        //    GameVersion = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber();
        //    ProbandRegistered = false;
        //    UseDefaultCalibrationThreshold = true;
        //    UseDefaultCaliThresToggle.isOn = true;
        //}
        //AddEventsToToggles();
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
        if (UI_initialized && UseDefaultCaliThresToggle.isOn)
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

    //    /********************************************/
    //    /***   Functions to change the view UIs   ***/
    //    /********************************************/
    //    // a method to programmly add event listener to toggles in a Toggle group
    //    // in this way, the repeated event of unchecking the toggle will be ignored properly
    //    private void AddEventsToToggles()
    //    {
    //        if (WithTutorialToggle != null && NoTutorialToggle != null)
    //        {
    //            if (TutorialEnabled)
    //            {
    //                WithTutorialToggle.isOn = true;
    //            }
    //            else
    //            {
    //                NoTutorialToggle.isOn = true;
    //            }

    //            WithTutorialToggle.onValueChanged.AddListener((bool on) => {
    //                if (on)
    //                {
    //                    TutorialEnabled = true;
    //                    Debug.Log(" enable ");
    //                }
    //                else
    //                {
    //                    Debug.Log("ignore");
    //                }
    //            });
    //            NoTutorialToggle.onValueChanged.AddListener((bool on) => {
    //                if (on)
    //                {
    //                    TutorialEnabled = false;
    //                    Debug.Log(" enable ");
    //                }
    //                else
    //                {
    //                    Debug.Log("ignore");
    //                }
    //            });
    //        }


    //        if (UseDefaultCaliThresToggle != null && RecaliInsoleToggle != null)
    //        {
    //            if (UseDefaultCalibrationThreshold)
    //            {
    //                UseDefaultCaliThresToggle.isOn = true;
    //            }
    //            else
    //            {
    //                RecaliInsoleToggle.isOn = true;
    //            }

    //            UseDefaultCaliThresToggle.onValueChanged.AddListener((bool on) => {
    //                if (on)
    //                {
    //                    UseDefaultCalibrationThreshold = true;
    //                    Debug.Log(" enable ");
    //                }
    //                else
    //                {
    //                    Debug.Log("ignore");
    //                }
    //            });
    //            RecaliInsoleToggle.onValueChanged.AddListener((bool on) => {
    //                if (on)
    //                {
    //                    UseDefaultCalibrationThreshold = false;
    //                    Debug.Log(" enable ");
    //                }
    //                else
    //                {
    //                    Debug.Log("ignore");
    //                }
    //            });
    //        }


    //}

    //// a method to display the load proband data that is received from the server
    //private void showCreatedProbandId(string id)
    //{
    //    ProbandId = id;
    //    ProbandIdText.text = id;
    //}

    // a sub method that will be called if the web request to create a new proband is finished
    private void onCreateNewProbandOnServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            ProbandRegistered = true;

            Debug.Log("succeed to create a new proband with id: " + downloadText);

            JSONObject jSONObject = new JSONObject(downloadText);

            if (jSONObject != null)
            {
                string idStr = "";
                if (jSONObject.HasField("pseudonym"))
                {
                    idStr = jSONObject.GetField("pseudonym").str;
                }

                Debug.Log("pseudonym: -> " + idStr);
                ProbandIdText.text = idStr;

                if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
                {
                    HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = idStr;
                }
                else
                {
                    Debug.LogError(this.gameObject.name + "/onCreateNewProbandOnServerFinished()/" + "HomemenuApp.Model.Gamedatacontainer.Userdata is null");
                }
            }
            //TODO show this id on the view...
            //If this ID is not ok, it should be able to change as well...
        }
        else
        {
            Debug.Log("failed to create a new proband with id: " + downloadText);
            this.HomemenuApp.Dialog.ShowDialog(HomemenuEventer.NOT_ABLE_TO_CREATE_NEW_PROBAND_BY_SERVER, "Serverfehler", "Es ist nicht möglich, einen neuen Probanden auf dem IQ-Trial-Server anzulegen. Bitte geben Sie eine temporäre ID an.", "OK", "", this.HomemenuApp.Eventer);
            //TODO activate the proband id field to allow the user to input a temporary id 
        }
    }

    /********************************************/
    /*****     Event handler of view UIs    *****/
    /********************************************/
    // a event handler when the user clicks on the "Proband Einloggen" button
    public void OnProbandRegisterButtonClicked()
    {
        //string inputedGivenName = this.GivenNameInputField.text;
        //if (inputedGivenName == "" || inputedGivenName == null)
        //{
        //    this.HomemenuApp.Dialog.ShowDialog(GIVEN_NAME_IS_EMAPTY, "Fehleingabe", "Bitte geben Sie eine gültige Vorname an.", "Ok", "", this);
        //    return;
        //}

        //string inputedFamilyName = this.FamilyNameInputField.text;
        //if (inputedFamilyName == "" || inputedFamilyName == null)
        //{
        //    this.HomemenuApp.Dialog.ShowDialog(Family_NAME_IS_EMAPTY, "Fehleingabe", "Bitte geben Sie eine gültige Name an.", "Ok", "", this);
        //    return;
        //}

        //string inputedStudy = this.HomemenuApp.ViewPresenter.SelectStudyDropdown.options[this.HomemenuApp.ViewPresenter.SelectStudyDropdown.value].text;
        //if (inputedStudy == "" || inputedStudy == null)
        //{
        //    this.HomemenuApp.Dialog.ShowDialog(STUDY_IS_EMAPTY, "Fehleingabe", "Bitte geben Sie eine gültige Studie an.", "Ok", "", this);
        //    return;
        //}

        //string inputedTetser = this.TesterInputField.text;
        //if (inputedTetser == "" || inputedTetser == null)
        //{
        //    this.HomemenuApp.Dialog.ShowDialog(TESTER_IS_EMAPTY, "Fehleingabe", "Bitte geben Sie eine gültige Untersucher an.", "Ok", "", this);
        //    return;
        //}

        //if (this.HomemenuApp.WebRequestManager == null)
        //{
        //    Debug.LogError("webRequestManager is null...");
        //    return;
        //}

        //if (this.HomemenuApp.Model.Gamedatacontainer == null)
        //{
        //    Debug.LogError("Gamedatacontainer is null...");
        //    return;
        //}
        //GivenName = inputedGivenName;
        //FamilyName = inputedFamilyName;
        //Study = inputedStudy;
        //TesterId = inputedTetser;

        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        this.HomemenuApp.WebRequestManager.CreateNewProbandData(this.HomemenuApp.Model.Gamedatacontainer.Userdata);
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
        if (ProbandRegistered)
        {
            Debug.Log("user clickes the next step button...");
            //HomemenuApp.Model.UseDefaultCalibrationThresholds = UseDefaultCalibrationThreshold;

            //if (UseDefaultCalibrationThreshold)
            //{
            //    // set default value to calibration thresholds
            //    HomemenuApp.Model.SetupDefaultCalibrationThresholds(ProbandId, FamilyName, GivenName, Study, TesterId, GameVersion, TutorialEnabled);
            //}
            //else
            //{
            //    HomemenuApp.Model.SaveUserInputsToGameDataContainer(ProbandId, FamilyName, GivenName, Study, TesterId, GameVersion, TutorialEnabled);
            //}
            HomemenuApp.View.EnablePersonalInfoInputerPanelInFristPanel();
        }
        else
        {
            Debug.Log("user has to register firstly...");
            this.HomemenuApp.Dialog.ShowDialog(NEED_TO_REGISTER_FIRSTLY, "Fehleingabe", "Bitte registrieren Sie sich zunächst mit Ihrer Probanden-ID.", "Ok", "", this);
        }
    }


    ///// <summary>
    ///// event handler of the go to gait analysis button
    ///// </summary>
    public void OnStartGaitAnalysisButtonClicked()
    {
        if (ProbandRegistered)
        {
            Debug.Log("user clickes the tartGaitAnalysis button...");
            HomemenuApp.Model.SaveUserInputs();
            HomemenuApp.Model.saveTesterData();
            MainApp.MyMenuManager.NextScene = Scenes.GAIT;
            MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        }
        else
        {
            Debug.Log("user has to register firstly...");
            this.HomemenuApp.Dialog.ShowDialog(NEED_TO_REGISTER_FIRSTLY, "Fehleingabe", "Bitte registrieren Sie sich zunächst mit Ihrer Probanden-ID.", "Ok", "", this);
        }
    }

    /********************************************/
    /**** Callbacks of web requests/ dialog  ****/
    /********************************************/
    // callbacks of the web request
    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        if (requestType != WebRequestType.CREATE_NEW_PROBAND)
        {
            Debug.LogError("Wrong call back was set to the " + this.name);
        }
        else
        {
            onCreateNewProbandOnServerFinished(responseCode, error, downloadText);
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
}
