using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Panels management
/// </summary>
public partial class HomeMenuViewPresenter : HomemenuApplicationElement
{
    public MainGameDataContainer Gamedatacontainer = null;
    [Header("A list that contains all the step panels")]
    public List<GameObject> HomemenuPanels;

    [Header("InformationCollectionPanel")]
    public InputField ProbandIdInputField;

    [Header("CheckProbandPanel")]
    public InputField ProbandIdText;
    public InputField FamilynameInputField;
    public InputField GivennameInputField;
    public Dropdown SelectStudyDropdown;
    public InputField OtherStudyInputField;
    public InputField TesterInputField;
    
    [Header("OptionalPanel")]
    public Dropdown GameVersionDropDown;
    public Text ProbandIdText2;
    public Text StudyText;
    public Text TesterIdText;

    [Header("CalibrationDataPanel")]
    public Text CalibrationDataAvailabe;
    public Text CalibrationDataUnavailabe;


    private bool waitForShowingCalibrationReuslt = false;

    void Start()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();

        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }

        //withTutorialToggleEventer();
        waitForShowingCalibrationReuslt = false;
    }

    public void HomeMenuViewPresenterUpdate()
    {
        if (waitForShowingCalibrationReuslt)
        {
            waitForShowingCalibrationDataResult();
        }
    }


    public bool HomeMenu_Panels_Init()
    {
        if (HomemenuPanels == null || HomemenuPanels.Count == 0)
        {
            //Debug.Log("HomemenuPanels list is empty! it´s not possible to init");
            return false;
        }
        else
        {
            foreach (GameObject Panel in HomemenuPanels)
            {
                Panel.SetActive(false);
            }
            return true;
        }
    }

    public bool HomeMenu_Panels_ControlFun(int EnablePanelNum)
    {
        if (HomemenuPanels == null || HomemenuPanels.Count == 0)
        {
            //Debug.Log("HomemenuPanels list is empty! it´s not possible to init");
            return false;
        }
        else
        {
            foreach (GameObject Panel in HomemenuPanels)
            {
                if (HomemenuPanels.IndexOf(Panel) == EnablePanelNum)
                {
                    Panel.SetActive(true);
                }
                else
                {
                    Panel.SetActive(false);
                }
            }
            return true;
        }
    }
}

/// <summary>
/// User information panel
/// </summary>
public partial class HomeMenuViewPresenter : HomemenuApplicationElement
{


    public InputField Birthday_IF;
    public InputField Email_IF;
    public InputField Telefon_IF;
    public InputField Patient_ID_IF;

    /// <summary>
    /// Event fun of "Weiter" Button in Information Collection Panel of Main Menu Scenes
    /// It will save the input Proband_ID in the MainGameDataContainer Userdata
    /// </summary>
    //public void Information_Collection_Panel_WeiterBtn_Event_Handler()
    //{
    //    //User ID is changed to associated with Patient ID on 15.03.2017
    //    //Game.PlayerData Userdata = new Game.PlayerData(Givenname_IF.text, Familyname_IF.text, Birthday_IF.text, Email_IF.text, Telefon_IF.text);
    //    if (Patient_ID_IF.text == null || Patient_ID_IF.text == "")
    //    {
    //        //Debug.Log("No input of Patient_ID.");
    //    }
    //    else
    //    {
    //        //Game.PlayerData Userdata = new Game.PlayerData(Patient_ID_IF.text);
    //        //HomemenuApp.HM_ViewModel.Userdata = new Game.PlayerData(Patient_ID_IF.text);
    //        try
    //        {
    //            String insole1_id = MainApp.MyPluginHelper.getPairedInsoleIds(0);
    //            //Debug.Log("get insole 1 id infomation from plugin -> " + insole1_id);
    //            String insole2_id = MainApp.MyPluginHelper.getPairedInsoleIds(1);
    //            //Debug.Log("get insole 2 id infomation from plugin -> " + insole2_id);

    //            Gamedatacontainer.Userdata = new Game.PlayerData(Patient_ID_IF.text);
    //            // search for related calibration data 
    //            string fileName = "/" + Gamedatacontainer.Userdata.ProbandId + ".xml";
    //            var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserCalibrationData");
    //            CalibrationDataSet loadedCalibrationData = XmlIO.LoadFromPath<CalibrationDataSet>(path1 + fileName);
    //            if (loadedCalibrationData == null)
    //            {
    //                //Debug.Log("no calibration data belongs to " + Gamedatacontainer.Userdata.ID);
    //                Gamedatacontainer.GameData.setCalibrationDataAvailable(false);
    //            }
    //            else
    //            {
    //                if ((loadedCalibrationData.firstInsoleID == insole1_id && loadedCalibrationData.secondInsoleID == insole2_id)
    //                    || (loadedCalibrationData.firstInsoleID == insole2_id && loadedCalibrationData.secondInsoleID == insole1_id))
    //                {
    //                    Gamedatacontainer.GameData.setCalibrationDataAvailable(true);

    //                    Gamedatacontainer.CalibrationDataSet = loadedCalibrationData;
    //                    //Debug.Log("found a matched calibration data from " + loadedCalibrationData.sUserID + " on " + loadedCalibrationData.date + " with insoles:  " + insole1_id + "  " + insole2_id);
    //                }
    //                else
    //                {
    //                    //Debug.Log("found a calibration data from " + loadedCalibrationData.sUserID + " on " + loadedCalibrationData.date + " with DIFFERENT paired insoles:  " + loadedCalibrationData.firstInsoleID + "  " + loadedCalibrationData.secondInsoleID);
    //                    //Debug.Log("the current paired insoles are  " + insole1_id + "  " + insole2_id);
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            //Debug.Log(ex);
    //        }
    //        //Gamedatacontainer.UserData_List.Add(Userdata);
    //        //  HomemenuApp.HM_ViewModel.HomemenuStep = 2;


    //        //Gamedatacontainer.loadNextTest();

    //        HomemenuApp.Model.HomemenuStep++;

    //    }

    //}

    /// <summary>
    /// Event fun of "Anonymous" Button in Information Collection Panel of Main Menu Scenes
    /// It will create a Anonymous Proband ID  and save it in the MainGameDataContainer Userdata
    /// </summary>
    //public void Information_Collection_Panel_AnonymousBtn_Event_Handler()
    //{
    //    //User ID is changed to associated with Patient ID on 15.03.2017
    //    //Givenname_IF.text = "Max";
    //    //Familyname_IF.text = "Mustermann";
    //    //Birthday_IF.text = "01.01.1970";
    //    //Email_IF.text = "test@test.com";
    //    //Telefon_IF.text = "012345678901";
    //    //Patient_ID_IF.text = MainApplication.Anonym;
    //    //Game.PlayerData Userdata = new Game.PlayerData(Patient_ID_IF.text);

    //    //HomemenuApp.HM_ViewModel.Userdata = new Game.PlayerData(Patient_ID_IF.text);
    //    try
    //    {
    //        Gamedatacontainer.Userdata = new Game.PlayerData(MainApplication.Anonym);
    //        Gamedatacontainer.GameData.setCalibrationDataAvailable(false);
    //    }
    //    catch (Exception ex)
    //    {
    //        //Debug.Log(ex);
    //    }
    //    //Gamedatacontainer.UserData_List.Add(Userdata);
    //    //HomemenuApp.HM_ViewModel.HomemenuStep = 2;

    //    //Gamedatacontainer.loadNextTest();

    //    HomemenuApp.Model.HomemenuStep++;


    //}

    public void GameVersionDropDownEventer()
    {
        if (GameVersionDropDown != null)
        {
            Gamedatacontainer.GameData.setGameLevel(GameVersionDropDown.value + 1); // the first option is 0
            Gamedatacontainer.initTestOrderList(GameVersionDropDown.value + 1);
        }
    }


    public void Optinal_Panel_Start_With_Tutorial_Handler()
    {
        waitForShowingCalibrationReuslt = true;
        HomemenuApp.Model.HomemenuStep++;
        HomemenuApp.ViewPresenter.HomeMenu_Panels_ControlFun(HomemenuApp.Model.HomemenuStep);
        try
        {
            Gamedatacontainer.GameData.setWithTutorial(true);
            if (Gamedatacontainer.GameData.isCalibrationDataAvailable())
            {
                CalibrationDataAvailabe.enabled = true;
                CalibrationDataUnavailabe.enabled = false;
            }
            else
            {
                CalibrationDataAvailabe.enabled = false;
                CalibrationDataUnavailabe.enabled = true;
            }
            HomemenuApp.Model.saveTesterData();
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }

    private float waitTime = 0.0f;

    public void Optinal_Panel_Start_Without_Tutorial_Handler()
    {
        waitForShowingCalibrationReuslt = true;
        HomemenuApp.Model.HomemenuStep++;
        HomemenuApp.ViewPresenter.HomeMenu_Panels_ControlFun(HomemenuApp.Model.HomemenuStep);
        try
        {
            Gamedatacontainer.GameData.setWithTutorial(false);
            if (Gamedatacontainer.GameData.isCalibrationDataAvailable())
            {
                CalibrationDataAvailabe.enabled = true;
                CalibrationDataUnavailabe.enabled = false;
            }
            else
            {
                CalibrationDataAvailabe.enabled = false;
                CalibrationDataUnavailabe.enabled = true;
            }
            HomemenuApp.Model.saveTesterData();
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }


    private void waitForShowingCalibrationDataResult()
    {
        if (waitTime < 4.0f)
        {
            waitTime += Time.deltaTime;
        }
        else
        {
            if (Gamedatacontainer.GameData.isCalibrationDataAvailable())
            {
                MainApp.MyMenuManager.NextScene = Scenes.BALLOON_TEST;
                MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
                //MyGUI.instance.loadTest(MyGUI.GAIT_ANALYSIS_SCENE);
            }
            else
            {
                MainApp.MyMenuManager.NextScene = Scenes.BALLOON_TEST;
                MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
                //MyGUI.instance.loadTest(MyGUI.CALIBRATION_SCENE);
            }
            waitTime = 0.0f;

        }

    }



    /// <summary>
    /// Event fun of "version choose buttons in Main Menu Scenes "
    /// </summary>
    /// It will save the input game level in the MainGameDataContainer GameData
    /// <param name="versionNum"></param>
    public void versionChooseButtonEventFunc(int versionNum)
    {
        try
        {
            if (versionNum > 0 && versionNum <= 4)
            {
                Gamedatacontainer.GameData.setGameLevel(versionNum);
                //New version starts automatically 
                MyGUI.instance.GameMenuSelectionInput(MyGUI.BALLOON_TEST);

            }
            else
            {
                //Debug.LogError("versionChooseButtonEventFunc got a wrong versionNum: " + versionNum + ". The game level will be set as default value: 1. ");
                Gamedatacontainer.GameData.setGameLevel(1);
            }
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }
}

/// <summary>
/// FBA panel
/// </summary>
public partial class HomeMenuViewPresenter : HomemenuApplicationElement
{
    public void FBA_Panel_F_Btn_Event()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.PRESSURE_LEVEL_TEST);
    }
    public void FBA_Panel_B_Btn_Event()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.BALLOON_TEST);
    }
    public void FBA_Panel_A_Btn_Event()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.APPLE_TEST);
    }
}

//for enable & disable the tutorial of the test
public partial class HomeMenuViewPresenter : HomemenuApplicationElement
{

    //public void withTutorialToggleEventer()
    //{
    //    if (withTutorialToggle != null)
    //    {
    //        try
    //        {
    //            Gamedatacontainer.GameData.setWithTutorial(withTutorialToggle.isOn);
    //            //Debug.Log("start test " + (Gamedatacontainer.GameData.getWithTutorial() == true ? "-with-" : "-without-") + " tutorial from Homemenu...INFO");
    //            if (withTutorialToggle.isOn)
    //            {
    //                withTutorialToggle.GetComponentInChildren<Text>().text = "mit Tutorial";
    //            }
    //            else
    //            {
    //                withTutorialToggle.GetComponentInChildren<Text>().text = "ohne Tutorial";
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            //Debug.Log(ex);
    //        }


    //    }
    //}


}

