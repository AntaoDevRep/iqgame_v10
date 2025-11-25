using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
 * This script controls the elements in the Anoym Panel
 */
public class HomemenuAnoymPanelController : HomemenuApplicationElement
{
    private const int PROBAND_DATA_NOT_FOUND = 1;
    private const int PROBAND_ID_IS_EMAPTY = 2;

    [Header("GameObjects in the LogginPanel")]
    public GameObject Panel;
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

    public string ProbandId;
    public string GivenName;
    public string FamilyName;
    public string Study;
    public string TesterId;
    public bool TutorialEnabled;
    public bool UseDefaultCalibrationThreshold;
    public int GameVersion;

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
            GameVersionDropDown.value = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber() - 1;
        }
        else
        {
            Debug.LogError(this.gameObject.name + "/Init()/" + "HomemenuApp.Model.Gamedatacontainer is null");
        }
        UI_initialized = true;

        //if (this.HomemenuApp.Model.Gamedatacontainer != null)
        //{
        //    ProbandId = Const.ANONYMOUS_ID + System.DateTime.Now.ToString(Const.TIME_FORMART);
        //    GivenName = Const.NOT_SET_STRING;
        //    FamilyName = Const.NOT_SET_STRING;
        //    Study = Const.NOT_SET_STRING;
        //    TesterId = Const.NOT_SET_STRING;
        //    TutorialEnabled = this.HomemenuApp.Model.Gamedatacontainer.GameData.getWithTutorial();
        //    GameVersion = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber();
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

    ///********************************************/
    ///***   Functions to change the view UIs   ***/
    ///********************************************/
    //// a method to programmly add event listener to toggles in a Toggle group
    //// in this way, the repeated event of unchecking the toggle will be ignored properly
    //private void AddEventsToToggles()
    //{
    //    if (WithTutorialToggle != null && NoTutorialToggle != null)
    //    {
    //        if (TutorialEnabled)
    //        {
    //            WithTutorialToggle.isOn = true;
    //        }
    //        else
    //        {
    //            NoTutorialToggle.isOn = true;
    //        }

    //        WithTutorialToggle.onValueChanged.AddListener((bool on) => {
    //            if (on)
    //            {
    //                TutorialEnabled = true;
    //                Debug.Log(" enable ");
    //            }
    //            else
    //            {
    //                Debug.Log("ignore");
    //            }
    //        });
    //        NoTutorialToggle.onValueChanged.AddListener((bool on) => {
    //            if (on)
    //            {
    //                TutorialEnabled = false;
    //                Debug.Log(" enable ");
    //            }
    //            else
    //            {
    //                Debug.Log("ignore");
    //            }
    //        });
    //    }


    //    if (UseDefaultCaliThresToggle != null && RecaliInsoleToggle != null)
    //    {
    //        if (UseDefaultCalibrationThreshold)
    //        {
    //            UseDefaultCaliThresToggle.isOn = true;
    //        }
    //        else
    //        {
    //            RecaliInsoleToggle.isOn = true;
    //        }

    //        UseDefaultCaliThresToggle.onValueChanged.AddListener((bool on) => {
    //            if (on)
    //            {
    //                UseDefaultCalibrationThreshold = true;
    //                Debug.Log(" enable ");
    //            }
    //            else
    //            {
    //                Debug.Log("ignore");
    //            }
    //        });
    //        RecaliInsoleToggle.onValueChanged.AddListener((bool on) => {
    //            if (on)
    //            {
    //                UseDefaultCalibrationThreshold = false;
    //                Debug.Log(" enable ");
    //            }
    //            else
    //            {
    //                Debug.Log("ignore");
    //            }
    //        });
    //    }


    //}


    /********************************************/
    /*****     Event handler of view UIs    *****/
    /********************************************/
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
        Debug.Log("user clickes the next step button...");

        // save the proband id to the Gamedatacontainer is case of anonym playing mode
        if (HomemenuApp.Model.Gamedatacontainer.Userdata != null)
        {
            HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId = Const.ANONYMOUS_ID + System.DateTime.Now.ToString(Const.TIME_FORMART);
            HomemenuApp.Model.Gamedatacontainer.Userdata.Study = "Gamification ANONYMOUS";
            HomemenuApp.Model.Gamedatacontainer.Userdata.Gender = "female";
            HomemenuApp.Model.Gamedatacontainer.Userdata.Age = "50";
            HomemenuApp.Model.Gamedatacontainer.Userdata.Weight = "100";
            HomemenuApp.Model.Gamedatacontainer.Userdata.Height = "160";
            HomemenuApp.Model.Gamedatacontainer.Userdata.Shoesize = "39";
            HomemenuApp.Model.SaveUserInputs();
            HomemenuApp.Model.saveTesterData();

            if (HomemenuApp.Model.Gamedatacontainer.GameData != null)
            {
                if (HomemenuApp.Model.Gamedatacontainer.GameData.isStandardCalibrationEnabled())
                {
                    // show the fault calibration thresholds and go to next scene directly
                    HomemenuApp.View.EnablePanel(HomemenuView.THIRD_PANEL);
                }
                else
                {
                    // inform the user to calibrate the insole before playing games
                    HomemenuApp.View.EnablePanel(HomemenuView.SECOND_PANEL);
                }
            }
            else
            {
                Debug.LogError(this.gameObject.name + "/OnNextStepButtonClicked()/" + "HomemenuApp.Model.Gamedatacontainer.GameData is null");
            }
        }
        else
        {
            Debug.LogError(this.gameObject.name + "/OnNextStepButtonClicked()/" + "HomemenuApp.Model.Gamedatacontainer.Userdata is null");
        }
        //HomemenuApp.View.EnablePersonalInfoInputerPanelInFristPanel();
    }

    /// <summary>
    /// event handler of the go to gait analysis button
    /// </summary>
    public void OnStartGaitAnalysisButtonClicked()
    {
        Debug.Log("user clickes the tartGaitAnalysis button...");
        HomemenuApp.Model.SaveUserInputs();
        HomemenuApp.Model.saveTesterData();
        MainApp.MyMenuManager.NextScene = Scenes.GAIT;
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
    }

}
