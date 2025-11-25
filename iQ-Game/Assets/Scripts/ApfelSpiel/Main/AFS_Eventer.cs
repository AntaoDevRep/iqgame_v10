using System;
using System.IO;
using UnityEngine;

/// <summary>
/// partial class for the event handle fun of Start Panel
/// </summary>
public partial class AFS_Eventer : AFS_Element
{
    void Start()
    {

    }



    public void StartPanel_Tutorial_Btn_Eventer()
    {
        AFS_App.Afs_model.AFS_Step = 3;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
    }

    public void StartPanel_TutorialPhase_Btn_Eventer()
    {
        AFS_App.Afs_model.AFS_Step = -1;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
        AFS_App.Afs_controller.Tutorialphase_Init();
    }

    public void StartPanel_Game_Btn_Eventer()
    {
        AFS_App.Afs_model.AFS_Step = 20;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
        //run the init() of game panel
        AFS_App.Afs_controller.GamePanel_Init();

    }
    public void StartPanel_Result_Btn_Eventer()
    {
        string folder_name = System.IO.Path.Combine(Application.persistentDataPath, "test_folder");
        if (Directory.Exists(folder_name))
        {
            //Debug.Log(folder_name + " is already exsited.");
        }
        else
        {
            Directory.CreateDirectory(folder_name);
        }
        string file_name = System.IO.Path.Combine(folder_name, "GameStars.png");

        if (file_name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            string invalid_chars = string.Empty;
            foreach (char cr in Path.GetInvalidFileNameChars())
            {
                invalid_chars += cr;
            }
            //Debug.Log(file_name + " has invalid file name chars: " + invalid_chars);

        }
        else
        {
            //Debug.Log(file_name + " is valid.");

        }


        if (File.Exists(file_name))
        {
            //Debug.Log(file_name + " is already exsited.");

        }
        else
        {
            //Debug.Log(file_name + " is not exsited.");

        }

        ScreenCapture.CaptureScreenshot(file_name);


        AFS_App.Afs_model.AFS_Step = 30;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
        AFS_App.Afs_viewpresenter.Taskdetailspanel.SetActive(false);
        AFS_App.Afs_viewpresenter.TotalResultpanel.SetActive(true);
    }

    public void StartPanel_Setting_Toggle_Eventer()
    {
        AFS_App.Afs_model.AFS_Step = 40;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
    }

    public void StartPanel_Homemenu_Button_Eventer()
    {
        MyGUI.instance.GameMenuSelectionInput(MyGUI.MAIN_MENU);

    }





    //private string Save_a_Screenshot_Result(string file_name)
    //{
    //    //save the screenshot to root folder
    //    Application.CaptureScreenshot(file_name);
    //    return System.IO.Path.Combine(Application.persistentDataPath, file_name);
    //}

    //private void Move_a_Screenshot_Result(string des_folder_name, string file_name)
    //{
    //    //move the screenshot file to another folder
    //    string new_folder = System.IO.Path.Combine(Application.persistentDataPath, des_folder_name);
    //    if (Directory.Exists(new_folder))
    //    {
    //        //Debug.Log(new_folder + " is already exsited.");
    //    }
    //    else
    //    {
    //        Directory.CreateDirectory(new_folder);
    //        //Debug.Log(new_folder + " is created.");
    //    }

    //    string New_Path = System.IO.Path.Combine(new_folder, file_name);
    //    string Origin_Path = System.IO.Path.Combine(Application.persistentDataPath, file_name);
    //    if (System.IO.File.Exists(Origin_Path))
    //    {
    //        System.IO.File.Move(Origin_Path, New_Path);
    //        //Debug.Log("Path_move save is " + New_Path);
    //    }
    //    else
    //    {
    //        //Debug.Log("Path_move save is not " + New_Path);

    //    }
    //}

}


/// <summary>
/// partial class for the event handle fun of Setting Panel
/// </summary>
public partial class AFS_Eventer : AFS_Element
{
    /// <summary>
    /// Ok button eventer in setting panel to enable all the changes of parameters.and close the setting pancel
    /// </summary>
    public void SettingPanel_OK_Btn_Eventer()
    {
        //if (this.CarSpeed_Inputfield.text.GetType() == System.Decimal)
        AFS_App.Afs_model.Car_Speed_Parameter = Convert.ToSingle(AFS_App.Afs_viewpresenter.CarSpeed_Inputfield.text);
        AFS_App.Afs_model.Apple_Task_TimeInterval = Convert.ToSingle(AFS_App.Afs_viewpresenter.ApplefallingInterval_Inputfield.text);
        AFS_App.Afs_model.EachAppleTaskDurationThreshold = Convert.ToSingle(AFS_App.Afs_viewpresenter.ApplegrowingTime_Inputfield.text);
        AFS_App.Afs_model.Apples_Total_SetNumber = Convert.ToInt32(AFS_App.Afs_viewpresenter.TotalapplesNumber_Inputfield.text);
        //AFS_App.Afs_model.AppleFalling_Speed_Parameter = Convert.ToSingle(AFS_App.Afs_viewpresenter.AppleFallingSpeed_Inputfield.text);
        AFS_App.Afs_model.ReactionPhase1_Percent = Convert.ToSingle(AFS_App.Afs_viewpresenter.ReactionPhase1_Percent_Inputfield.text);
        AFS_App.Afs_model.Threshold_1_ReactionEvaluation = Convert.ToSingle(AFS_App.Afs_viewpresenter.Threshold_1_ReactionEvaluation_Inputfield.text);
        AFS_App.Afs_model.Threshold_2_ReactionEvaluation = Convert.ToSingle(AFS_App.Afs_viewpresenter.Threshold_2_ReactionEvaluation_Inputfield.text);
        AFS_App.Afs_model.Threshold_1_ErrorEvaluation = Convert.ToSingle(AFS_App.Afs_viewpresenter.Threshold_1_ErrorEvaluation_Inputfield.text);
        AFS_App.Afs_model.Threshold_2_ErrorEvaluation = Convert.ToSingle(AFS_App.Afs_viewpresenter.Threshold_2_ErrorEvaluation_Inputfield.text);
        AFS_App.Afs_CarController.CarMoveMaxPressure = Convert.ToSingle(AFS_App.Afs_viewpresenter.SoleMaxvalue_InputField.text);


        //AFS_App.Afs_model.Car_Controldata.Car_Left_Moving_ControlMode = AFS_App.Afs_viewpresenter.Leftfoot_Controller_Dropdown.value + 1;//0 is the first position
        //AFS_App.Afs_model.Car_Controldata.Car_Right_Moving_ControlMode = AFS_App.Afs_viewpresenter.Rightfoot_Controller_Dropdown.value + 1;//0 is the first position
        AFS_App.Afs_model.AFS_Step = 0;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);

        switch (AFS_App.Afs_viewpresenter.ControlMode_Dropdown.value)
        {
            case 0:
                AFS_App.Afs_model.AFS_ControlMode = AfsControlMode.Sole;
                break;

            case 1:
                AFS_App.Afs_model.AFS_ControlMode = AfsControlMode.Keyboard;
                break;
            case 2:
                AFS_App.Afs_model.AFS_ControlMode = AfsControlMode.Touch;
                break;
            case 3:
                AFS_App.Afs_model.AFS_ControlMode = AfsControlMode.Test;
                break;
            default:
                AFS_App.Afs_model.AFS_ControlMode = AfsControlMode.Sole;
                break;
        }


    }
    /// <summary>
    /// Cancel Button eventer to delete all the changes in the setting panel. and close the setting pancel
    /// </summary>
    public void SettingPanel_Cancel_Btn_Eventer()
    {
        AFS_App.Afs_model.AFS_Step = 0;
        //firstly, enable the panel elements
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);

    }

    public void SettingPanel_InputdataDisplay_Toggle_Eventer()
    {

    }


    public void Mode1_Toggle_Event()
    {
        AFS_App.Afs_CarController.Car_Moving_Mode = 1;
    }
    public void Mode2_Toggle_Event()
    {
        AFS_App.Afs_CarController.Car_Moving_Mode = 2;
    }
    public void Mode3_Toggle_Event()
    {
        AFS_App.Afs_CarController.Car_Moving_Mode = 3;
    }
}


/// <summary>
/// partial class for the event handle fun of Tutorial Panel
/// </summary>
public partial class AFS_Eventer : AFS_Element
{
    public void Tutorial_Step1_Event_Func()
    {
        AFS_App.Afs_view.Tutorial_Step1_Toggles_Event_Func();
    }

}

/// <summary>
/// partial class for the event handle fun of Game Panel
/// </summary>
public partial class AFS_Eventer : AFS_Element
{


}


/// <summary>
/// partial class for the event handle fun of Result Panel
/// </summary>
public partial class AFS_Eventer : AFS_Element
{
    /***************************************************************************************************************/
    //                   Result Panel
    /***************************************************************************************************************/
    public void Quit_withoutSaving_Btn_Eventer()
    {
        AFS_App.Afs_model.ScoreData_SavedFlag = true;
        if (AFS_App.Afs_model.ScoreData_SavedFlag == true)
        {
            AFS_App.Afs_model.AFS_Step = 0;//back to home menu
            AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
        }
        AFS_App.Afs_viewpresenter.Scoresaving_Console.SetActive(false);
        //AFS_App.Afs_model.Model_NewStart();

    }
    public void Quit_withSaving_Btn_Eventer()
    {
        // AFS_App.Afs_model.ScoreData_SavedFlag = AFS_App.Afs_model.Model_Save();
        // AFS_App.Afs_model.Model_Afs_data_Save();
        if (AFS_App.Afs_model.ScoreData_SavedFlag == true)
        {
            AFS_App.Afs_model.AFS_Step = 0;//back to home menu
        }
        else
        {
            AFS_App.Afs_model.AFS_Step = 30;//back to home menu
        }
        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
        AFS_App.Afs_viewpresenter.Scoresaving_Console.SetActive(false);
        //AFS_App.Afs_model.Model_NewStart();

    }

}


/// <summary>
/// partial class for the event handle fun of Navigation Panel
/// </summary>
public partial class AFS_Eventer : AFS_Element
{
    public void Navigation_Panel_Next_Btn_Eventer()
    {
        if (AFS_App.Afs_model.AFS_Step == 0)
        {
            //no ...

        }
        else if (AFS_App.Afs_model.AFS_Step == -1)
        {
            AFS_App.Afs_model.AFS_Step = 0;
        }
        else if (AFS_App.Afs_model.AFS_Step >= 3 && AFS_App.Afs_model.AFS_Step < 20)
        {
            if (AFS_App.Afs_CarController.Car_Moving_Mode == 1)
            {
                if (AFS_App.Afs_model.AFS_Step < AFS_App.Afs_viewpresenter.Tutorials_Panel_1_list.Count)
                {
                    AFS_App.Afs_model.AFS_Step++;
                }
                else
                {
                    //AFS_App.Afs_model.AFS_Step = 0;
                    //New version starts automatically Game after Tutorials
                    StartPanel_Game_Btn_Eventer();
                }
            }
            else if (AFS_App.Afs_CarController.Car_Moving_Mode == 2)
            {
                if (AFS_App.Afs_model.AFS_Step < AFS_App.Afs_viewpresenter.Tutorials_Panel_2_list.Count)
                {
                    AFS_App.Afs_model.AFS_Step++;
                }
                else
                {
                    AFS_App.Afs_model.AFS_Step = 0;
                }
            }
            else if (AFS_App.Afs_CarController.Car_Moving_Mode == 3)
            {
                if (AFS_App.Afs_model.AFS_Step < AFS_App.Afs_viewpresenter.Tutorials_Panel_3_list.Count)
                {
                    AFS_App.Afs_model.AFS_Step++;
                }
                else
                {
                    AFS_App.Afs_model.AFS_Step = 0;
                }
            }
        }
        else if (AFS_App.Afs_model.AFS_Step == 20)
        {
            AFS_App.Afs_model.AFS_Step = 30;
            AFS_App.Afs_viewpresenter.Taskdetailspanel.SetActive(false);
            AFS_App.Afs_viewpresenter.TotalResultpanel.SetActive(true);

            if (AFS_App.Afs_model.Apples_List.Count != 0)
            {
                AFS_App.Afs_model.TutorialsApples_Destroy();
            }

            AFS_App.Afs_model.ScoreData_SavedFlag = false;



        }
        else if (AFS_App.Afs_model.AFS_Step == 30)
        {
            if (AFS_App.Afs_model.ScoreData_SavedFlag == false)
            {
                AFS_App.Afs_viewpresenter.Scoresaving_Console.SetActive(true);
            }
            else
            {
                AFS_App.Afs_viewpresenter.Scoresaving_Console.SetActive(false);
            }

            AFS_App.Afs_model.AFS_Step = 0;//back to home menu

            //if (Application.platform == RuntimePlatform.Android)
            //{
            //    Screenshot_IO.Move_a_Screenshot_Result_onAndroid(AFS_App.Afs_model.Result_Output_FilePath, AFS_App.Afs_model.Result_Output_ScreenshotName);

            //}

            //New version, starts next game automatically
            //MyGUI.instance.GameMenuSelectionInput(MyGUI.FBS_SceneNum);
            if (AFS_App.Afs_model.Gamedatacontainer != null)
            {
                AFS_App.Afs_model.Gamedatacontainer.loadNextTest();
            }

        }
        else if (AFS_App.Afs_model.AFS_Step == 40)
        {
            AFS_App.Afs_model.AFS_Step = 0;
        }

        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);

    }

    public void Navigation_Panel_Back_Btn_Eventer()
    {
        if (AFS_App.Afs_model.AFS_Step == 0)
        {
            //no ...

        }
        else if (AFS_App.Afs_model.AFS_Step == -1)
        {
            AFS_App.Afs_model.AFS_Step = 0;
        }
        else if (AFS_App.Afs_model.AFS_Step >= 3 && AFS_App.Afs_model.AFS_Step < 20)
        {
            if (AFS_App.Afs_model.AFS_Step == 3)
            {
                //AFS_App.Afs_model.AFS_Step = 0;
                //New version starts automatically Game after Tutorials
                StartPanel_Game_Btn_Eventer();
            }
            else
            {
                AFS_App.Afs_model.AFS_Step--;
            }
        }
        else if (AFS_App.Afs_model.AFS_Step == 20)
        {
            //AFS_App.Afs_model.AFS_Step = 0;
            AFS_App.Afs_model.AFS_Step = 30;// from game to result directly

            AFS_App.Afs_model.ScoreData_SavedFlag = false;
        }
        else if (AFS_App.Afs_model.AFS_Step == 30)
        {
            //if (AFS_App.Afs_model.ScoreData_SavedFlag == false)
            //{
            //    AFS_App.Afs_viewpresenter.Scoresaving_Console.SetActive(true);
            //}
            //else
            //{
            //    AFS_App.Afs_viewpresenter.Scoresaving_Console.SetActive(false);
            AFS_App.Afs_model.AFS_Step = 0;//back to home menu
            //New version, starts next game automatically
            MyGUI.instance.GameMenuSelectionInput(MyGUI.PRESSURE_LEVEL_TEST);

            //}
        }
        else if (AFS_App.Afs_model.AFS_Step == 40)
        {
            AFS_App.Afs_model.AFS_Step = 0;
        }

        AFS_App.Afs_viewpresenter.AFS_Panels_Navigation(AFS_App.Afs_model.AFS_Step);
    }


}




