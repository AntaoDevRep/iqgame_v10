//using UnityEngine;
//using System.Collections;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//using System.Text;
//using System.IO;
//using System.Xml;
//using System.Xml.Serialization;

//public class FBS_EventHandler : FBS_MainAppElement
//{

//    // Use this for initialization
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }




//    public void NavigationPanel_Buttons_Event(string ButtonInput)
//    {
//        FBS_MainApp.FBS_model.Game_Step = FBS_MainApp.MainApp.Button_Navigation.ButtonNavigation_Fussbelastungsspiel_Event_Fun(ButtonInput, FBS_MainApp.FBS_model.Game_Step);
//        //Debug.Log("Change to " + FBS_MainApp.FBS_model.Game_Step);
//    }
//    public void StartPanel_Buttons_Event(string ButtonInput)
//    {
//        FBS_MainApp.FBS_model.Game_Step = FBS_MainApp.MainApp.Button_Navigation.ButtonNavigation_Fussbelastungsspiel_Event_Fun(ButtonInput, FBS_MainApp.FBS_model.Game_Step);
//        //Debug.Log("Change to " + FBS_MainApp.FBS_model.Game_Step);

//        if (ButtonInput == "Game")
//        {
//            FBS_MainApp.FBS_model.FBS_ScoreData = new Score.CommandData();

//        }
//    }

//    public void Game_Panel_Pause_Butn_Event()
//    {
//        if (FBS_MainApp.FBS_model.Game_Pause_Resume_Flag == false)
//        {
//            // pause
//            FBS_MainApp.FBS_model.Game_Pause_Resume_Flag = true;
//            FBS_MainApp.FBS_viewpresnter.Pause_Resume_Btn.image.sprite = FBS_MainApp.FBS_viewpresnter.Resume_Btn_SourcePic;
//        }
//        else
//        {
//            //resume
//            FBS_MainApp.FBS_model.Game_Pause_Resume_Flag = false;
//            FBS_MainApp.FBS_viewpresnter.Pause_Resume_Btn.image.sprite = FBS_MainApp.FBS_viewpresnter.Pause_Btn_SourcePic;
//        }
//    }




//    public void StartPanel_Homemenu_Button_Eventer()
//    {
//        MyGUI.instance.GameMenuSelectionInput(MyGUI.HM_SceneNum);

//    }









//    /***************************************************************************************************************/
//    //                    Start Panel
//    /***************************************************************************************************************/
//    //public void Homemenu_Btn_Eventer()
//    //{
//    //    FBS_MainApp.FBS_model.Game_Step = -1;
//    //    MyGUI.instance.GameMenuSelectionInput(MyGUI.HM_SceneNum);
//    //}
//    //public void Tutorial_Btn_Eventer()
//    //{
//    //    FBS_MainApp.FBS_model.Game_Step = 1;
//    //    FBS_MainApp.FBS_view.GamePanels_Navigation(FBS_MainApp.FBS_model.Game_Step);
//    //}
//    //public void Game_Btn_Eventer()
//    //{
//    //    FBS_MainApp.FBS_model.Game_Step = 50; //to the city selection panel
//    //    FBS_MainApp.FBS_view.GamePanels_Navigation(FBS_MainApp.FBS_model.Game_Step);
//    //}
//    //public void Result_Btn_Eventer()
//    //{
//    //    FBS_MainApp.FBS_model.Game_Step = 30;
//    //    FBS_MainApp.FBS_view.GamePanels_Navigation(FBS_MainApp.FBS_model.Game_Step);
//    //}
//    //public void Setting_Toggle_Eventer()
//    //{
//    //    FBS_MainApp.FBS_model.Game_Step = 40;
//    //    FBS_MainApp.FBS_view.GamePanels_Navigation(FBS_MainApp.FBS_model.Game_Step);
//    //    //FBS_MainApp.FBS_view.SettingPanel_Init();
//    //}

//    /***************************************************************************************************************/
//    //                   Result Panel
//    /***************************************************************************************************************/
//    public void Quit_withoutSaving_Btn_Eventer()
//    {
//        FBS_MainApp.FBS_model.ScoreData_SavedFlag = true;
//        if (FBS_MainApp.FBS_model.ScoreData_SavedFlag == true)
//        {
//            FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//            FBS_MainApp.FBS_view.ViewPanels_Navigation_Fun(FBS_MainApp.FBS_model.Game_Step);
//        }
//        FBS_MainApp.FBS_view.Scoresaving_Console.SetActive(false);
//        //FBS_MainApp.FBS_model.Model_NewStart();

//    }
//    public void Quit_withSaving_Btn_Eventer()
//    {
//        FBS_MainApp.FBS_model.ScoreData_SavedFlag = FBS_MainApp.FBS_model.Model_Save();
//        if (FBS_MainApp.FBS_model.ScoreData_SavedFlag == true)
//        {
//            FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//        }
//        else
//        {
//            FBS_MainApp.FBS_model.Game_Step = 30;//back to home menu
//        }
//        FBS_MainApp.FBS_view.ViewPanels_Navigation_Fun(FBS_MainApp.FBS_model.Game_Step);
//        FBS_MainApp.FBS_view.Scoresaving_Console.SetActive(false);
//        //FBS_MainApp.FBS_model.Model_NewStart();

//    }

//    /***************************************************************************************************************/
//    //                   Navigation Panel
//    /***************************************************************************************************************/
//    public void Navigation_Next_Btn_Eventer()
//    {
//        if (FBS_MainApp.FBS_model.Game_Step == 0)//StartPanel
//        {
//            //navigation panel is disabled
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step >= 1 && FBS_MainApp.FBS_model.Game_Step < 20)//TutorialPanel
//        {
//            if (FBS_MainApp.FBS_model.Game_Step < FBS_MainApp.FBS_viewpresnter.lTutorialsteps.Count)
//            {
//                FBS_MainApp.FBS_model.Game_Step++;
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.Game_Step = 0; //back to home menu
//            }
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 20)//GamePanel
//        {
//            FBS_MainApp.FBS_model.ScoreData_SavedFlag = false;
//            //FBS_MainApp.FBS_model.FBS_Scoredata.FBS_ScoreData_EndCalculation();
//            ////FBS_MainApp.FBS_controller.GamePanel_Quit_Fun();
//            FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//            FBS_MainApp.FBS_model.FBS_ScoreData.GameTotalScore_Calculation(); //calculate the score....

//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 30)//ResultPanel
//        {
//            if (FBS_MainApp.FBS_model.ScoreData_SavedFlag == false)
//            {
//                FBS_MainApp.FBS_view.Scoresaving_Console.SetActive(true);
//            }
//            else
//            {
//                FBS_MainApp.FBS_view.Scoresaving_Console.SetActive(false);
//                FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//            }
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 40)//SettingPanel
//        {
//            //navigation panel is disabled
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 50) //CitySelectionPanel
//        {
//            FBS_MainApp.FBS_model.Game_Step = 20;//back to home menu
//        }

//        FBS_MainApp.FBS_view.ViewPanels_Navigation_Fun(FBS_MainApp.FBS_model.Game_Step);
//    }
//    public void Navigation_Back_Btn_Eventer()
//    {
//        if (FBS_MainApp.FBS_model.Game_Step == 0)//StartPanel
//        {

//            //navigation panel is disabled
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step >= 1 && FBS_MainApp.FBS_model.Game_Step < 20)//TutorialPanel
//        {
//            if (FBS_MainApp.FBS_model.Game_Step == 1)
//            {
//                FBS_MainApp.FBS_model.Game_Step = 0; //back to home menu
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.Game_Step--;
//            }
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 20)//GamePanel
//        {
//            //FBS_MainApp.FBS_model.FBS_Scoredata.FBS_ScoreData_EndCalculation();
//            FBS_MainApp.FBS_model.ScoreData_SavedFlag = false;
//            //FBS_MainApp.FBS_controller.GamePanel_Quit_Fun();
//            FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//            FBS_MainApp.FBS_model.FBS_ScoreData.GameTotalScore_Calculation(); //calculate the score....
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 30)//ResultPanel
//        {
//            if (FBS_MainApp.FBS_model.ScoreData_SavedFlag == false)
//            {
//                FBS_MainApp.FBS_view.Scoresaving_Console.SetActive(true);
//            }
//            else
//            {
//                FBS_MainApp.FBS_view.Scoresaving_Console.SetActive(false);
//                FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//            }
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 40)//SettingPanel
//        {
//            //navigation panel is disabled
//        }
//        else if (FBS_MainApp.FBS_model.Game_Step == 50) //CitySelectionPanel
//        {
//            FBS_MainApp.FBS_model.Game_Step = 0;//back to home menu
//        }

//        FBS_MainApp.FBS_view.ViewPanels_Navigation_Fun(FBS_MainApp.FBS_model.Game_Step);
//    }









//}
