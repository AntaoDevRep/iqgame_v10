using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class HomemenuView : HomemenuApplicationElement
{
    public const int LOAD_PANEL = 0;
    public const int LOGIN_IN_PANEL = 1;
    public const int FIRST_PANEL = 2;
    public const int SECOND_PANEL = 3;
    public const int THIRD_PANEL = 4;

    [Header("The panel that shows the load animation")]
    public GameObject LoadPanel;
    [Header("The panel that allows the user to login in IQ-Trial server")]
    public GameObject LoginInPanel;
    public HomemenuUserLoginInManager loginInManager;
    [Header("The panel that manages the proband data and game setting")]
    public GameObject FirstPanel;
    public HomemenuProbandLogginPanelController LogginPanel;
    public HomemenuProbandRegisterPanelController RegisterPanel;
    public HomemenuAnoymPanelController AnoymPanel;
    public HomemenuPersonalInfoInputer PersonalInfoInputerPanel;
    [Header("The panel that informs the user whether calibration data is available or not")]
    public GameObject SecondPanel;
    public GameObject CalibrationDataAvailabe;
    public GameObject CalibrationDataUnavailabe;
    public GameObject OpenIeeSoleConnection;
    public CalibrationThresholdViewer ThresholdViewer;
    [Header("The panel shows the default calibration thresholds")]
    public GameObject ThirdPanel;
    public CalibrationThresholdViewer ThresholdViewer2;
    [Header("Buttons in the bottom panel of the first Panel")]
    public Button ProbandsLogginInButton;
    public Button ProbandsRegisterButton;
    public Button ProbandsAnonymButton;
    public Button LogoutButton;
    public Button ProbandListButton;

    [Header("Elements to start gait analysis")]
    public Toggle EnableGaitAnalysisToggle;
    public GameObject StartGaitAnalysisPanel1;
    public GameObject StartGaitAnalysisPanel2;
    public GameObject StartGaitAnalysisPanel3;


    // Start is called before the first frame update
    void Start()
    {
        EnablePanel(LOAD_PANEL);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnablePanel(int Panel)
    {
        switch (Panel)
        {
            case LOAD_PANEL:
                LoadPanel.SetActive(true);
                LoginInPanel.SetActive(false);
                FirstPanel.SetActive(false);
                SecondPanel.SetActive(false);
                ThirdPanel.SetActive(false);
                break;
            case LOGIN_IN_PANEL:
                LoadPanel.SetActive(false);
                LoginInPanel.SetActive(true);
                FirstPanel.SetActive(false);
                SecondPanel.SetActive(false);
                ThirdPanel.SetActive(false);
                loginInManager.Init();
                break;
            case FIRST_PANEL:
                LoadPanel.SetActive(false);
                LoginInPanel.SetActive(false);
                FirstPanel.SetActive(true);
                SecondPanel.SetActive(false);
                ThirdPanel.SetActive(false);
                //init the first panel
                EnableLogginOptionInFristPanel();
                break;
            case SECOND_PANEL:
                LoadPanel.SetActive(false);
                LoginInPanel.SetActive(false);
                FirstPanel.SetActive(false);
                SecondPanel.SetActive(true);
                ThirdPanel.SetActive(false);
                initSecondPanel();
                break;

            case THIRD_PANEL:
                LoadPanel.SetActive(false);
                LoginInPanel.SetActive(false);
                FirstPanel.SetActive(false);
                SecondPanel.SetActive(false);
                ThirdPanel.SetActive(true);
                initThirdPanel();
                break;
        }
    }

    public void EnableAnoymOptionInFristPanel()
    {
        EnableGaitAnalysisToggle.gameObject.SetActive(false);
        LogginPanel.Panel.SetActive(false);
        RegisterPanel.Panel.SetActive(false);
        AnoymPanel.Panel.SetActive(true);
        PersonalInfoInputerPanel.gameObject.SetActive(false);
        AnoymPanel.Init();
    }

    public void EnableLogginOptionInFristPanel()
    {
        EnableGaitAnalysisToggle.gameObject.SetActive(false);
        switch (HomemenuApp.Model.IqTrialUserRole)
        {
            case IqTrialUserRole.ADMIN:
            case IqTrialUserRole.TESTER:
                LogginPanel.Panel.SetActive(true);
                RegisterPanel.Panel.SetActive(false);
                AnoymPanel.Panel.SetActive(false);
                PersonalInfoInputerPanel.gameObject.SetActive(false);
                LogginPanel.Init();
                ProbandsLogginInButton.gameObject.SetActive(true);
                ProbandsRegisterButton.gameObject.SetActive(true);
                ProbandsAnonymButton.gameObject.SetActive(true);
                break;
            case IqTrialUserRole.PROBANDS:
                LogginPanel.Panel.SetActive(true);
                RegisterPanel.Panel.SetActive(false);
                AnoymPanel.Panel.SetActive(false);
                PersonalInfoInputerPanel.gameObject.SetActive(false);
                LogginPanel.Init();
                ProbandsLogginInButton.gameObject.SetActive(true);
                ProbandsRegisterButton.gameObject.SetActive(false);
                ProbandsAnonymButton.gameObject.SetActive(true);
                break;
            case IqTrialUserRole.MONITOR:
            case IqTrialUserRole.OTHERS:
                LogginPanel.Panel.SetActive(false);
                RegisterPanel.Panel.SetActive(false);
                AnoymPanel.Panel.SetActive(true);
                PersonalInfoInputerPanel.gameObject.SetActive(false);
                AnoymPanel.Init();
                ProbandsLogginInButton.gameObject.SetActive(false);
                ProbandsRegisterButton.gameObject.SetActive(false);
                ProbandsAnonymButton.gameObject.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// By offline modus, the register and logout buttons will be deactivated
    /// </summary>
    public void EnableOfflinePanels()
    {
        EnableGaitAnalysisToggle.gameObject.SetActive(false);
        ProbandsLogginInButton.gameObject.SetActive(true);
        ProbandsRegisterButton.gameObject.SetActive(false);
        ProbandsAnonymButton.gameObject.SetActive(true);
        PersonalInfoInputerPanel.gameObject.SetActive(false);
        LogoutButton.gameObject.SetActive(false);
        ProbandListButton.gameObject.SetActive(false);
    }

    public void EnableRegisterOptionInFristPanel()
    {
        EnableGaitAnalysisToggle.gameObject.SetActive(false);
        LogginPanel.Panel.SetActive(false);
        RegisterPanel.Panel.SetActive(true);
        AnoymPanel.Panel.SetActive(false);
        PersonalInfoInputerPanel.gameObject.SetActive(false);
        RegisterPanel.Init();

    }
    public void EnablePersonalInfoInputerPanelInFristPanel()
    {
        LogginPanel.Panel.SetActive(false);
        RegisterPanel.Panel.SetActive(false);
        AnoymPanel.Panel.SetActive(false);
        PersonalInfoInputerPanel.gameObject.SetActive(true);
        PersonalInfoInputerPanel.Init();
        EnableGaitAnalysisToggle.gameObject.SetActive(true);
    }

    private void initSecondPanel()
    {
        try
        {
            if (this.HomemenuApp.Model.Gamedatacontainer.GameData.isCalibrationDataAvailable())
            {
                CalibrationDataAvailabe.SetActive(true);
                CalibrationDataUnavailabe.SetActive(false);
                OpenIeeSoleConnection.SetActive(false);
                MainApp.MyMenuManager.NextScene = Scenes.REACTION;

                if (ThresholdViewer == null)
                {
                    ThresholdViewer = GameObject.FindObjectOfType<CalibrationThresholdViewer>();
                }

                if (ThresholdViewer != null)
                {
                    ThresholdViewer.ShowThreshold(this.HomemenuApp.Model.Gamedatacontainer.CalibrationDataSet, MainApp.MyPressuresManager.CurrentPressuresInput);
                }
            }
            else
            {
                CalibrationDataAvailabe.SetActive(false);
                CalibrationDataUnavailabe.SetActive(true);
                OpenIeeSoleConnection.SetActive(false);
                MainApp.MyMenuManager.NextScene = Scenes.CALIBRATION;
                loadNextSceneInSeconds(3);
            }
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }

    private void initThirdPanel()
    {
        try
        {

            if (ThresholdViewer2 == null)
            {
                ThresholdViewer2 = GameObject.FindObjectOfType<CalibrationThresholdViewer>();
            }

            if (ThresholdViewer2 != null)
            {
                ThresholdViewer2.ShowThreshold(this.HomemenuApp.Model.Gamedatacontainer.CalibrationDataSet, MainApp.MyPressuresManager.CurrentPressuresInput);
            }
            MainApp.MyMenuManager.NextScene = Scenes.BALLOON_TEST;
            loadNextSceneInSeconds(4);
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }

    private void loadNextSceneInSeconds(int seconds)
    {
        StartCoroutine(wait(seconds));
    }

    IEnumerator wait(int seconds)
    {
        yield return new WaitForSeconds(seconds);
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
    }


    public void SetUpGaitAnalysisPanels()
    {
        StartGaitAnalysisPanel1.SetActive(EnableGaitAnalysisToggle.isOn);
        StartGaitAnalysisPanel2.SetActive(EnableGaitAnalysisToggle.isOn);
        StartGaitAnalysisPanel3.SetActive(EnableGaitAnalysisToggle.isOn);
    }








    //---------------------------- Delete codes below --------------------- //





    // deactivate all steps of home menu
    public void DisableAllMenuSteps()
    {
        if (this.HomemenuApp.ViewPresenter.HomemenuPanels == null || this.HomemenuApp.ViewPresenter.HomemenuPanels.Count == 0)
        {
            Debug.LogError("HomemenuPanels is null in HM_ViewPresenter.");
        }
        else
        {
            foreach (GameObject Panel in this.HomemenuApp.ViewPresenter.HomemenuPanels)
            {
                Panel.SetActive(false);
            }
        }
    }

    // activate a step panel based on the HomemenuStep in Model
    public void SetHomemenuStep()
    {
        if ( this.HomemenuApp.ViewPresenter.HomemenuPanels == null || this.HomemenuApp.ViewPresenter.HomemenuPanels.Count != this.HomemenuApp.Model.HomemenuStepsTotalNum )
        {
            Debug.LogError("HomemenuPanels is null in HM_ViewPresenter.");
        } else if (this.HomemenuApp.Model.HomemenuStep >= this.HomemenuApp.ViewPresenter.HomemenuPanels.Count )
        {
            Debug.LogError("Invalid step number by SetHomemenuStep: " + this.HomemenuApp.Model.HomemenuStep);
        } else
        {
            foreach (GameObject stepPanel in this.HomemenuApp.ViewPresenter.HomemenuPanels)
            {
                stepPanel.SetActive(this.HomemenuApp.ViewPresenter.HomemenuPanels.IndexOf(stepPanel) == this.HomemenuApp.Model.HomemenuStep);
            }

            SetUpMenuStep(this.HomemenuApp.Model.HomemenuStep);
        }
    }

    private void SetUpMenuStep(int step)
    {
        //if (step == 2)
        //{
        //    this.HomemenuApp.ViewPresenter.ProbandIdText.text = this.HomemenuApp.Model.GetNextProbandId();
        //}
    }

    // search for proband data that matches the provided proband Id
    public void ShowProbandData()
    {
        if (this.HomemenuApp.Model.Gamedatacontainer.Userdata != null)
        {
            this.HomemenuApp.ViewPresenter.ProbandIdText.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId;
            this.HomemenuApp.ViewPresenter.FamilynameInputField.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.FamilyName;
            this.HomemenuApp.ViewPresenter.GivennameInputField.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.GivenName;
            foreach(Dropdown.OptionData study in this.HomemenuApp.ViewPresenter.SelectStudyDropdown.options)
            {
                if ( study.text == this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study)
                {
                    this.HomemenuApp.ViewPresenter.SelectStudyDropdown.value = this.HomemenuApp.ViewPresenter.SelectStudyDropdown.options.IndexOf(study);
                }
            }
            this.HomemenuApp.ViewPresenter.TesterInputField.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.TesterId;
        }
    }

    public void PrepareToCreateNewProband()
    {
        //this.HomemenuApp.ViewPresenter.ProbandIdText.text = this.HomemenuApp.Model.GetNextProbandId();
        this.HomemenuApp.ViewPresenter.FamilynameInputField.text = "";
        this.HomemenuApp.ViewPresenter.GivennameInputField.text = "";
        this.HomemenuApp.ViewPresenter.SelectStudyDropdown.value = 0;
        this.HomemenuApp.ViewPresenter.TesterInputField.text = "";
        this.HomemenuApp.ViewPresenter.ProbandIdText.text = "";

    }

    public void SetNewProbandId(string id)
    {
        this.HomemenuApp.ViewPresenter.ProbandIdText.text = id;
    }

    // parse the input data from view to the user data model
    public void SaveViewInputToModel()
    {
        string probandId = this.HomemenuApp.ViewPresenter.ProbandIdText.text;
        string name = this.HomemenuApp.ViewPresenter.FamilynameInputField.text;
        string givenName = this.HomemenuApp.ViewPresenter.GivennameInputField.text;
        string study = this.HomemenuApp.ViewPresenter.SelectStudyDropdown.options[this.HomemenuApp.ViewPresenter.SelectStudyDropdown.value].text;
        string tester = this.HomemenuApp.ViewPresenter.TesterInputField.text;

        if (this.HomemenuApp.Model.Gamedatacontainer.Userdata != null)
        {
            this.HomemenuApp.Model.Gamedatacontainer.Userdata = new Game.PlayerData(probandId, name, givenName, study, tester);
        }
    }

    public void ShowProbandInfo()
    {
        if(this.HomemenuApp.Model.Gamedatacontainer.Userdata != null)
        {
            this.HomemenuApp.ViewPresenter.ProbandIdText2.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.ProbandId;
            this.HomemenuApp.ViewPresenter.StudyText.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
            this.HomemenuApp.ViewPresenter.TesterIdText.text = this.HomemenuApp.Model.Gamedatacontainer.Userdata.TesterId;
        }
    }

    // check whether the proband id is valid or not, in InformationCollectionPanel 
    public bool IsInputtedProbandIdValid()
    {
        if (this.HomemenuApp.ViewPresenter.ProbandIdInputField == null)
        {
            return false;
        }

        if (this.HomemenuApp.ViewPresenter.ProbandIdInputField.text == "")
        {
            return false;
        }

        return true;
    }

    // check whether the proband data is valid or not in CheckProbandPanel
    public bool IsProbandDataValid()
    {
        if (this.HomemenuApp.ViewPresenter.FamilynameInputField == null
            || this.HomemenuApp.ViewPresenter.GivennameInputField == null
            || this.HomemenuApp.ViewPresenter.TesterInputField == null
            || this.HomemenuApp.ViewPresenter.FamilynameInputField.text == ""
            || this.HomemenuApp.ViewPresenter.GivennameInputField.text == ""
            || this.HomemenuApp.ViewPresenter.TesterInputField.text == "")
        {
            return false;
        }

        return true;
    }

    

}

public partial class HomemenuView : HomemenuApplicationElement
{
    [Header("GameObjects in the ")]
    public List<GameObject> HomemenuPanels;

}
