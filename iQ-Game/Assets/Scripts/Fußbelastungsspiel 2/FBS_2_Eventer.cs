
using UnityEngine;


public class FBS_2_Eventer : FbsElement
{

    // Use this for initialization
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }


    

























    //public void NavigationPanel_Buttons_Event(string ButtonInput)
    //{
    //    FBS_2_MainApp.FBS_2_model.Game_Step = FBS_2_MainApp.MainApp.Button_Navigation.ButtonNavigation_Fussbelastungsspiel_Event_Fun(ButtonInput, FBS_2_MainApp.FBS_2_model.Game_Step);
    //    //Debug.Log("Change to " + FBS_2_MainApp.FBS_2_model.Game_Step);
    //    FBS_2_MainApp.FBS_2_view.ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);

    //}
    //public void StartPanel_Buttons_Event(string ButtonInput)
    //{
    //    FBS_2_MainApp.FBS_2_model.Game_Step = FBS_2_MainApp.MainApp.Button_Navigation.ButtonNavigation_Fussbelastungsspiel_Event_Fun(ButtonInput, FBS_2_MainApp.FBS_2_model.Game_Step);
    //    //Debug.Log("Change to " + FBS_2_MainApp.FBS_2_model.Game_Step);

    //    if (ButtonInput == "Game")
    //    {
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 20;
    //        FBS_2_MainApp.FBS_2_model.FBS_Missions_ReStart_Init();

    //    }
    //    FBS_2_MainApp.FBS_2_view.ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);

    //}

    //public void Game_Panel_Pause_Butn_Event()
    //{
    //    if (FBS_2_MainApp.FBS_2_model.Game_Pause_Resume_Flag == false)
    //    {
    //        // pause
    //        FBS_2_MainApp.FBS_2_model.Game_Pause_Resume_Flag = true;
    //        FBS_2_MainApp.FBS_2_viewpresenter.Pause_Resume_Btn.image.sprite = FBS_2_MainApp.FBS_2_viewpresenter.Resume_Btn_SourcePic;
    //    }
    //    else
    //    {
    //        //resume
    //        FBS_2_MainApp.FBS_2_model.Game_Pause_Resume_Flag = false;
    //        FBS_2_MainApp.FBS_2_viewpresenter.Pause_Resume_Btn.image.sprite = FBS_2_MainApp.FBS_2_viewpresenter.Pause_Btn_SourcePic;
    //    }
    //}




    //public void StartPanel_Homemenu_Button_Eventer()
    //{
    //    MyGUI.instance.GameMenuSelectionInput(MyGUI.MAIN_MENU);

    //}









    ///***************************************************************************************************************/
    ////                    Start Panel
    ///***************************************************************************************************************/
    ////public void Homemenu_Btn_Eventer()
    ////{
    ////     FBS_2_MainApp.FBS_2_model.Game_Step = -1;
    ////    MyGUI.instance.GameMenuSelectionInput(MyGUI.HM_SceneNum);
    ////}
    ////public void Tutorial_Btn_Eventer()
    ////{
    ////     FBS_2_MainApp.FBS_2_model.Game_Step = 1;
    ////    FBS_2_MainApp.FBS_2_view.GamePanels_Navigation( FBS_2_MainApp.FBS_2_model.Game_Step);
    ////}
    ////public void Game_Btn_Eventer()
    ////{
    ////     FBS_2_MainApp.FBS_2_model.Game_Step = 50; //to the city selection panel
    ////    FBS_2_MainApp.FBS_2_view.GamePanels_Navigation( FBS_2_MainApp.FBS_2_model.Game_Step);
    ////}
    ////public void Result_Btn_Eventer()
    ////{
    ////     FBS_2_MainApp.FBS_2_model.Game_Step = 30;
    ////    FBS_2_MainApp.FBS_2_view.GamePanels_Navigation( FBS_2_MainApp.FBS_2_model.Game_Step);
    ////}
    ////public void Setting_Toggle_Eventer()
    ////{
    ////     FBS_2_MainApp.FBS_2_model.Game_Step = 40;
    ////    FBS_2_MainApp.FBS_2_view.GamePanels_Navigation( FBS_2_MainApp.FBS_2_model.Game_Step);
    ////    //FBS_2_MainApp.FBS_2_view.SettingPanel_Init();
    ////}

    ///***************************************************************************************************************/
    ////                   Result Panel
    ///***************************************************************************************************************/
    //public void Quit_withoutSaving_Btn_Eventer()
    //{
    //    FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag = true;
    //    if (FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag == true)
    //    {
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu
    //        FBS_2_MainApp.FBS_2_view.ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);
    //    }
    //    FBS_2_MainApp.FBS_2_view.Scoresaving_Console.SetActive(false);
    //    // FBS_2_MainApp.FBS_2_model.Model_NewStart();

    //}
    //public void Quit_withSaving_Btn_Eventer()
    //{
    //    FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag = FBS_2_MainApp.FBS_2_model.Model_Save();
    //    //12-01-2017
    //    // FBS_2_MainApp.FBS_2_model.Model_FBS_Data_Save();        //12-01-2017


    //    if (FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag == true)
    //    {
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu
    //    }
    //    else
    //    {
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 30;//back to home menu
    //    }
    //    FBS_2_MainApp.FBS_2_view.ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);
    //    FBS_2_MainApp.FBS_2_view.Scoresaving_Console.SetActive(false);
    //    // FBS_2_MainApp.FBS_2_model.Model_NewStart();

    //}

    ///***************************************************************************************************************/
    ////                   Navigation Panel
    ///***************************************************************************************************************/
    //public void Navigation_Next_Btn_Eventer()
    //{
    //    if (FBS_2_MainApp.FBS_2_model.Game_Step == 0)//StartPanel
    //    {
    //        //navigation panel is disabled
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step >= 3 && FBS_2_MainApp.FBS_2_model.Game_Step < 20)//TutorialPanel
    //    {//change the tutorials starts from third steps on 12.04.2017
    //        if (FBS_2_MainApp.FBS_2_model.Game_Step < FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.Count)
    //        {
    //            FBS_2_MainApp.FBS_2_model.Game_Step++;
    //        }
    //        else
    //        {
    //            //  FBS_2_MainApp.FBS_2_model.Game_Step = 0; //back to home menu
    //            this.StartPanel_Buttons_Event("Game");
    //        }
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 20)//GamePanel
    //    {
    //        FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag = false;
    //        // FBS_2_MainApp.FBS_2_model.FBS_Scoredata.FBS_ScoreData_EndCalculation();
    //        ////FBS_2_MainApp.FBS_controller.GamePanel_Quit_Fun();
    //        //FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 30;//directly go to result panel


    //        FBS_2_MainApp.FBS_2_model.FBS_ScoreData.GameTotalScore_Calculation(FBS_2_MainApp.FBS_2_model.gameLevel); //calculate the score....

    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 30)//ResultPanel
    //    {
    //        if (FBS_2_MainApp.FBS_2_model.Gamedatacontainer != null)
    //        {
    //            FBS_2_MainApp.FBS_2_model.Gamedatacontainer.loadNextTest();
    //        }
    //        //if (FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag == false)
    //        //{
    //        //    FBS_2_MainApp.FBS_2_view.Scoresaving_Console.SetActive(true);
    //        //}
    //        //else
    //        //{
    //        //    FBS_2_MainApp.FBS_2_view.Scoresaving_Console.SetActive(false);
    //        //FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu

    //        //if (Application.platform == RuntimePlatform.Android)
    //        //{
    //        //    Screenshot_IO.Move_a_Screenshot_Result_onAndroid(FBS_2_MainApp.FBS_2_model.Result_Output_FilePath, FBS_2_MainApp.FBS_2_model.Result_Output_ScreenshotName);
    //        //}

    //        //MyGUI.instance.GameMenuSelectionInput(MyGUI.HM_SceneNum);



    //        //}
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 40)//SettingPanel
    //    {
    //        //navigation panel is disabled
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 50) //CitySelectionPanel
    //    {
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 20;//back to home menu
    //    }

    //    FBS_2_MainApp.FBS_2_view.ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);
    //}
    //public void Navigation_Back_Btn_Eventer()
    //{
    //    if (FBS_2_MainApp.FBS_2_model.Game_Step == 0)//StartPanel
    //    {

    //        //navigation panel is disabled
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step >= 3 && FBS_2_MainApp.FBS_2_model.Game_Step < 20)//TutorialPanel
    //    {//change the tutorials starts from third steps on 12.04.2017
    //        if (FBS_2_MainApp.FBS_2_model.Game_Step == 3)
    //        {
    //            //  FBS_2_MainApp.FBS_2_model.Game_Step = 0; //back to home menu
    //            this.StartPanel_Buttons_Event("Game");

    //        }
    //        else
    //        {
    //            FBS_2_MainApp.FBS_2_model.Game_Step--;
    //        }
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 20)//GamePanel
    //    {
    //        // FBS_2_MainApp.FBS_2_model.FBS_Scoredata.FBS_ScoreData_EndCalculation();
    //        FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag = false;
    //        //FBS_2_MainApp.FBS_controller.GamePanel_Quit_Fun();
    //        //  FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 30;//directly go to result panel

    //        FBS_2_MainApp.FBS_2_model.FBS_ScoreData.GameTotalScore_Calculation(FBS_2_MainApp.FBS_2_model.gameLevel); //calculate the score....
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 30)//ResultPanel
    //    {
    //        //if (FBS_2_MainApp.FBS_2_model.ScoreData_SavedFlag == false)
    //        //{
    //        //    FBS_2_MainApp.FBS_2_view.Scoresaving_Console.SetActive(true);
    //        //}
    //        //else
    //        //{
    //        //    FBS_2_MainApp.FBS_2_view.Scoresaving_Console.SetActive(false);
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu
    //        //}
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 40)//SettingPanel
    //    {
    //        //navigation panel is disabled
    //    }
    //    else if (FBS_2_MainApp.FBS_2_model.Game_Step == 50) //CitySelectionPanel
    //    {
    //        FBS_2_MainApp.FBS_2_model.Game_Step = 0;//back to home menu
    //    }

    //    FBS_2_MainApp.FBS_2_view.ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);
    //}



    ///***************************************************************************************************************/
    ////                   Tutorial Panel
    ///***************************************************************************************************************/
    //public void Tutorial_Step1_Toggles_Event_Func()
    //{
    //    FBS_2_MainApp.FBS_2_view.Tutorial_Step1_Toggles_Event_Func();
    //}





}
