using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// home class for panels navigation
/// </summary>
public partial class AFS_ViewPresenter : AFS_Element
{
    public GameObject Home_Panel;
    public GameObject Practice_Panel;
    public GameObject Game_Panel;
    public GameObject Result_Panel;
    public GameObject Setting_Panel;
    public GameObject Tutorial_Panel1;
    public GameObject Tutorial_Panel2;
    public GameObject Tutorial_Panel3;
    public List<GameObject> Tutorials_Panel_1_list;
    public List<GameObject> Tutorials_Panel_2_list;
    public List<GameObject> Tutorials_Panel_3_list;

    [Header("A foot image showing which foot is needed for the next task")]
    public GameObject LeftFootIndicator;
    public GameObject RightFootIndicator;

    [Header("Difficulty Level Indicator in the Game Panel")]
    public DifficultyLevelIndicator MyDifficultyLevelIndicator;


    // Use this for initialization
    void Start()
    {


    }

    public void EnablePractice()
    {
        Home_Panel.SetActive(false);
        Practice_Panel.SetActive(true);
        Game_Panel.SetActive(false);
        Result_Panel.SetActive(false);
        Setting_Panel.SetActive(false);
        Tutorial_Panel1.SetActive(false);
        Tutorial_Panel2.SetActive(false);
        Tutorial_Panel3.SetActive(false);
    }

    public void EnableGame()
    {
        Home_Panel.SetActive(false);
        Practice_Panel.SetActive(false);
        Game_Panel.SetActive(true);
        Result_Panel.SetActive(false);
        Setting_Panel.SetActive(false);
        Tutorial_Panel1.SetActive(false);
        Tutorial_Panel2.SetActive(false);
        Tutorial_Panel3.SetActive(false);
    }

    public void AFS_Panels_Navigation(int enablepanel)
    {
        if (enablepanel == 0)
        {
            Home_Panel.SetActive(true);
            Game_Panel.SetActive(false);
            Result_Panel.SetActive(false);
            Setting_Panel.SetActive(false);
            Tutorial_Panel1.SetActive(false);
            Tutorial_Panel2.SetActive(false);
            Tutorial_Panel3.SetActive(false);

        }
        else if (enablepanel >= 1 && enablepanel < 20) //Tutorial
        {
            if (enablepanel == 1)
            {
                AFS_App.Afs_view.Tutorial_Step1_Toggles_Event_Func();
            }


            Home_Panel.SetActive(false);
            Game_Panel.SetActive(false);
            Result_Panel.SetActive(false);
            Setting_Panel.SetActive(false);

            if (AFS_App.Afs_CarController.Car_Moving_Mode == 1)
            {
                Tutorial_Panel1.SetActive(true);
                Tutorial_Panel2.SetActive(false);
                Tutorial_Panel3.SetActive(false);
                //foreach (GameObject Tutorial in Tutorials_Panel_1_list)
                //{
                //    if (Tutorials_Panel_1_list.IndexOf(Tutorial) == (enablepanel - 1))
                //    {
                //        Tutorial.SetActive(true);
                //    }
                //    else
                //    {
                //        Tutorial.SetActive(false);
                //    }
                //}
            }
            else if (AFS_App.Afs_CarController.Car_Moving_Mode == 2)
            {
                Tutorial_Panel1.SetActive(false);
                Tutorial_Panel2.SetActive(true);
                Tutorial_Panel3.SetActive(false);
                //foreach (GameObject Tutorial in Tutorials_Panel_2_list)
                //{
                //    if (Tutorials_Panel_2_list.IndexOf(Tutorial) == (enablepanel - 1))
                //    {
                //        Tutorial.SetActive(true);
                //    }
                //    else
                //    {
                //        Tutorial.SetActive(false);
                //    }
                //}
            }
            else if (AFS_App.Afs_CarController.Car_Moving_Mode == 3)
            {
                Tutorial_Panel1.SetActive(false);
                Tutorial_Panel2.SetActive(false);
                Tutorial_Panel3.SetActive(true);
                //foreach (GameObject Tutorial in Tutorials_Panel_3_list)
                //{
                //    if (Tutorials_Panel_3_list.IndexOf(Tutorial) == (enablepanel - 1))
                //    {
                //        Tutorial.SetActive(true);
                //    }
                //    else
                //    {
                //        Tutorial.SetActive(false);
                //    }
                //}
            }
        }
        else if (enablepanel == 20) //Game
        {
            Home_Panel.SetActive(false);
            Game_Panel.SetActive(true);
            Result_Panel.SetActive(false);
            Setting_Panel.SetActive(false);

            Tutorial_Panel1.SetActive(false);
            Tutorial_Panel2.SetActive(false);
            Tutorial_Panel3.SetActive(false);

        }
        else if (enablepanel == 30)//Result
        {
            Home_Panel.SetActive(false);
            Game_Panel.SetActive(false);
            Result_Panel.SetActive(true);
            Setting_Panel.SetActive(false);

            Tutorial_Panel1.SetActive(false);
            Tutorial_Panel2.SetActive(false);
            Tutorial_Panel3.SetActive(false);

        }
        else if (enablepanel == 40)//Setting
        {
            Home_Panel.SetActive(false);
            Game_Panel.SetActive(false);
            Result_Panel.SetActive(false);
            Setting_Panel.SetActive(true);

            Tutorial_Panel1.SetActive(false);
            Tutorial_Panel2.SetActive(false);
            Tutorial_Panel3.SetActive(false);
        }
        else if (enablepanel == -1)//Setting
        {
            Home_Panel.SetActive(false);
            Game_Panel.SetActive(true);
            Result_Panel.SetActive(false);
            Setting_Panel.SetActive(false);
            Tutorial_Panel1.SetActive(false);
            Tutorial_Panel2.SetActive(false);
            Tutorial_Panel3.SetActive(false);
        }

    }

    /// <summary>
    /// set up the foot side indicator that shows which foot is needed for the next task
    /// </summary>
    /// <param name="activate">true or false</param>
    /// <param name="side">left or right</param>
    public void ControlFootSideIndicator(bool activate, string side)
    {
        if (activate)
        {
            if (side == "left")
            {
                LeftFootIndicator.SetActive(true);
                RightFootIndicator.SetActive(false);
            } else if (side == "right")
            {
                LeftFootIndicator.SetActive(false);
                RightFootIndicator.SetActive(true);
            }
        } else
        {
            LeftFootIndicator.SetActive(false);
            RightFootIndicator.SetActive(false);
        }
    }

}

/// <summary>
/// Part class for the control functions of setting panel
/// </summary>
public partial class AFS_ViewPresenter : AFS_Element
{
    //parameters panel
    public InputField CarSpeed_Inputfield;
    public InputField ApplefallingInterval_Inputfield;
    public InputField ApplegrowingTime_Inputfield;
    public InputField TotalapplesNumber_Inputfield;
    public InputField AppleFallingSpeed_Inputfield;
    public InputField ReactionPhase1_Percent_Inputfield;
    public InputField Threshold_1_ReactionEvaluation_Inputfield;
    public InputField Threshold_2_ReactionEvaluation_Inputfield;
    public InputField Threshold_1_ErrorEvaluation_Inputfield;
    public InputField Threshold_2_ErrorEvaluation_Inputfield;

    //control mode panel 
    public Dropdown Leftfoot_Controller_Dropdown;
    public Dropdown Rightfoot_Controller_Dropdown;

    public Dropdown ControlMode_Dropdown;

    //input data panel
    public Toggle Inputdata_DisplayToggle;
    public Text LF_InputValue;
    public Text LB_InputValue;
    public Text RF_InputValue;
    public Text RB_InputValue;
    public InputField SoleMaxvalue_InputField;
    //navigation panel
    public Button SettingPanel_OK_Btn;
    public Button SettingPanel_Cancel_Btn;

    public void SettingPanel_Init()
    {
        this.Inputdata_DisplayToggle.isOn = true;
        //this.Leftfoot_Controller_Dropdown.value = AFS_App.Afs_model.Car_Controldata.Car_Left_Moving_ControlMode - 1;
        //this.Rightfoot_Controller_Dropdown.value = AFS_App.Afs_model.Car_Controldata.Car_Right_Moving_ControlMode - 1;
        this.CarSpeed_Inputfield.text = AFS_App.Afs_model.Car_Speed_Parameter.ToString();
        this.ApplefallingInterval_Inputfield.text = AFS_App.Afs_model.Apple_Task_TimeInterval.ToString();
        this.ApplegrowingTime_Inputfield.text = AFS_App.Afs_model.EachAppleTaskDurationThreshold.ToString();
        this.TotalapplesNumber_Inputfield.text = AFS_App.Afs_model.Apples_Total_SetNumber.ToString();
        //this.AppleFallingSpeed_Inputfield.text = AFS_App.Afs_model.AppleFalling_Speed_Parameter.ToString();
        this.ReactionPhase1_Percent_Inputfield.text = AFS_App.Afs_model.ReactionPhase1_Percent.ToString();
        this.Threshold_1_ReactionEvaluation_Inputfield.text = AFS_App.Afs_model.Threshold_1_ReactionEvaluation.ToString();
        this.Threshold_2_ReactionEvaluation_Inputfield.text = AFS_App.Afs_model.Threshold_2_ReactionEvaluation.ToString();
        this.Threshold_1_ErrorEvaluation_Inputfield.text = AFS_App.Afs_model.Threshold_1_ErrorEvaluation.ToString();
        this.Threshold_2_ErrorEvaluation_Inputfield.text = AFS_App.Afs_model.Threshold_2_ErrorEvaluation.ToString();
        this.SoleMaxvalue_InputField.text = AFS_App.Afs_CarController.CarMoveMaxPressure.ToString();
    }

    public void SettingPanel_Viewpresenter_Update()
    {
        Inputdata_Display();
    }



    public void Inputdata_Display()
    {
        //if (this.Inputdata_DisplayToggle.isOn == true)
        //{
        //    this.LF_InputValue.text = AFS_App.Afs_model.FootAreas_InputData.LeftFront_InputValue.ToString();
        //    this.LB_InputValue.text = AFS_App.Afs_model.FootAreas_InputData.LeftBack_InputValue.ToString();
        //    this.RF_InputValue.text = AFS_App.Afs_model.FootAreas_InputData.RightFront_InputValue.ToString();
        //    this.RB_InputValue.text = AFS_App.Afs_model.FootAreas_InputData.RightBack_InputValue.ToString();

        //}
        //else
        //{
        //    this.LF_InputValue.text = "";
        //    this.LB_InputValue.text = "";
        //    this.RF_InputValue.text = "";
        //    this.RB_InputValue.text = "";
        //}
    }





}

/// <summary>
/// Part class for the control functions of Game panel
/// </summary>
public partial class AFS_ViewPresenter : AFS_Element
{
    public Sprite WhiteRect;
    public Sprite GreyRect;
    public Sprite BlackRect;
    public Text TestName;
    public GameObject startCoundDownPanel;
    public Text startCountDownText;

    public GameObject CollectAppleDisplayPanel;
    public void CollectAppleDisplayPanel_func(bool enableflag, int apples)
    {
        CollectAppleDisplayPanel.SetActive(enableflag);
        Text text = CollectAppleDisplayPanel.GetComponentInChildren<Text>();
        text.text = apples.ToString() + " / " + AFS_App.Afs_model.Apples_Total_SetNumber.ToString();
    }

    public void CollectAppleDisplayPanel_Tutorialphase_func(bool enableflag, int apples)
    {
        CollectAppleDisplayPanel.SetActive(enableflag);
        Text text = CollectAppleDisplayPanel.GetComponentInChildren<Text>();
        text.text = apples.ToString() + " / " + "6";
    }

    public GameObject Bottom_Pressurebar;
    public void Bottom_PressureBar(int Mode)
    {
        if (Mode == 1)
        {
            Bottom_Pressurebar.SetActive(true);
        }
        else
        {
            Bottom_Pressurebar.SetActive(false);
        }
    }

    public GameObject Finish_Panel;
    public void Finish_Congratulation_Panel(bool Enableflag)
    {
        Finish_Panel.SetActive(Enableflag);

    }

    public void setTestName(Game.GameData gamedata)
    {
        if (gamedata != null && TestName != null)
        {
            switch (gamedata.getGameLevel())
            {
                case Game.Level.shortV:
                    TestName.text = "Apfelspiel (kurz)";
                    break;
                case Game.Level.middleV:
                    TestName.text = "Apfelspiel (mittel)";
                    break;
                case Game.Level.longV:
                    TestName.text = "Apfelspiel (lange)";
                    break;
                case Game.Level.extraV:
                    TestName.text = "Apfelspiel (ultra)";
                    break;
                default: break;
            }
        }
    }

    public void showStartCountDown(float timeLeft)
    {
        if (timeLeft > 0.0f)
        {
            this.startCoundDownPanel.SetActive(true);
            this.startCountDownText.text = ((int)timeLeft).ToString();
        }
        else
        {
            this.startCoundDownPanel.SetActive(false);
        }
    }
}



/// <summary>
/// Particle class for UI elements in Tutorials Panel
/// </summary>
public partial class AFS_ViewPresenter : AFS_Element
{
    //Step 1 of Tutorials
    public Toggle Sitting_Option_Toggle;
    public Toggle Standing_Option_Toggle;
    public GameObject SittingPanel;
    public GameObject StandingPanel;
    public Color Panel_Enable_Color;
    public Color Panel_Disable_Color;

    //Step 2 of Tutorials
    public GameObject SittingPanel_Step2;
    public GameObject StandingPanel_Step2;

}


/// <summary>
/// Particle class for UI elements in Result  Panel
/// </summary>
public partial class AFS_ViewPresenter : AFS_Element
{
    public GameObject Scoresaving_Console;

    public GameObject Taskdetailspanel;
    public GameObject TotalResultpanel;

    //Auswertung Apfelsspiel
    public GameObject ErgebnisPanel;
    public GameObject ReaktionsPanel;
    public GameObject KoordinationsPanel;
    public GameObject SpilergebnisPanel;
    //Source images
    public Sprite Green_SourceImage;
    public Sprite Yellow_SourceImage;
    public Sprite Red_SourceImage;

    //----------------Auswertung----------------//
    private void CaptureScreenshot_ResultPanel(string file_name)
    {
        if (file_name == null || file_name == "")
        {
            //Debug.LogError("The file_name is empty.");
        }
        if (File.Exists(file_name))
        {
            //Debug.Log(file_name + "is already existed.");
        }
        else
        {
            //Debug.Log(file_name);
            ScreenCapture.CaptureScreenshot(file_name);
            if (File.Exists(file_name))
            {
                //Debug.Log(file_name + " is successfully created!");
            }
            else
            {
                //Debug.Log(file_name + " is failed to create!");
            }
            // Application.CaptureScreenshot("test.png");
        }
    }
    //--------methods-----------------------------------------------------------------------------------------------------
    public void ResultsPanel_Ergebnis_Function(Score.AFS_ScoreData AFS_scoredata)
    {
        Image[] ErgebnisPanel_RectImages = ErgebnisPanel.GetComponentsInChildren<Image>();
        ///////////////////////////////////////////////////////////////////////////
        //l 1
        if (AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ErgebnisPanel_RectImages[2].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ErgebnisPanel_RectImages[2].sprite = Yellow_SourceImage;

        }
        else
        {
            ErgebnisPanel_RectImages[2].sprite = Red_SourceImage;

        }
        //l 2
        if (AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ErgebnisPanel_RectImages[3].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ErgebnisPanel_RectImages[3].sprite = Yellow_SourceImage;

        }
        else
        {
            ErgebnisPanel_RectImages[3].sprite = Red_SourceImage;

        }
        //l 3
        if (AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ErgebnisPanel_RectImages[4].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ErgebnisPanel_RectImages[4].sprite = Yellow_SourceImage;

        }
        else
        {
            ErgebnisPanel_RectImages[4].sprite = Red_SourceImage;

        }
        ///////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////


        ///////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////
        //rv 1
        if (AFS_scoredata.RightFoot_Score_Ergebnis_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ErgebnisPanel_RectImages[6].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RightFoot_Score_Ergebnis_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ErgebnisPanel_RectImages[6].sprite = Yellow_SourceImage;

        }
        else
        {
            ErgebnisPanel_RectImages[6].sprite = Red_SourceImage;

        }
        //rv 2
        if (AFS_scoredata.RightFoot_Score_Ergebnis_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ErgebnisPanel_RectImages[7].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RightFoot_Score_Ergebnis_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ErgebnisPanel_RectImages[7].sprite = Yellow_SourceImage;

        }
        else
        {
            ErgebnisPanel_RectImages[7].sprite = Red_SourceImage;

        }
        //rv 3
        if (AFS_scoredata.RightFoot_Score_Ergebnis_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ErgebnisPanel_RectImages[8].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RightFoot_Score_Ergebnis_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ErgebnisPanel_RectImages[8].sprite = Yellow_SourceImage;

        }
        else
        {
            ErgebnisPanel_RectImages[8].sprite = Red_SourceImage;

        }
        ///////////////////////////////////////////////////////////////////////////

        Image[] ReaktionPanel_RectImages = ReaktionsPanel.GetComponentsInChildren<Image>();
        ///////////////////////////////////////////////////////////////////////////
        //l 1
        if (AFS_scoredata.LeftFoot_Score_Reaktion_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ReaktionPanel_RectImages[2].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LeftFoot_Score_Reaktion_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ReaktionPanel_RectImages[2].sprite = Yellow_SourceImage;

        }
        else
        {
            ReaktionPanel_RectImages[2].sprite = Red_SourceImage;

        }
        //l 2
        if (AFS_scoredata.LeftFoot_Score_Reaktion_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ReaktionPanel_RectImages[3].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LeftFoot_Score_Reaktion_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ReaktionPanel_RectImages[3].sprite = Yellow_SourceImage;

        }
        else
        {
            ReaktionPanel_RectImages[3].sprite = Red_SourceImage;

        }
        //l 3
        if (AFS_scoredata.LeftFoot_Score_Reaktion_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ReaktionPanel_RectImages[4].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LeftFoot_Score_Reaktion_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ReaktionPanel_RectImages[4].sprite = Yellow_SourceImage;

        }
        else
        {
            ReaktionPanel_RectImages[4].sprite = Red_SourceImage;

        }
        ///////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////


        ///////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////
        //rv 1
        if (AFS_scoredata.RightFoot_Score_Reaktion_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ReaktionPanel_RectImages[6].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RightFoot_Score_Reaktion_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ReaktionPanel_RectImages[6].sprite = Yellow_SourceImage;

        }
        else
        {
            ReaktionPanel_RectImages[6].sprite = Red_SourceImage;

        }
        //rv 2
        if (AFS_scoredata.RightFoot_Score_Reaktion_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ReaktionPanel_RectImages[7].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RightFoot_Score_Reaktion_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ReaktionPanel_RectImages[7].sprite = Yellow_SourceImage;

        }
        else
        {
            ReaktionPanel_RectImages[7].sprite = Red_SourceImage;

        }
        //rv 3
        if (AFS_scoredata.RightFoot_Score_Reaktion_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            ReaktionPanel_RectImages[8].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RightFoot_Score_Reaktion_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            ReaktionPanel_RectImages[8].sprite = Yellow_SourceImage;

        }
        else
        {
            ReaktionPanel_RectImages[8].sprite = Red_SourceImage;

        }
        ///////////////////////////////////////////////////////////////////////////
        Image[] KoordinationPanel_RectImages = KoordinationsPanel.GetComponentsInChildren<Image>();
        ///////////////////////////////////////////////////////////////////////////
        //l 1
        if (AFS_scoredata.LefttoRight_Score_Koordination_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            KoordinationPanel_RectImages[2].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LefttoRight_Score_Koordination_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            KoordinationPanel_RectImages[2].sprite = Yellow_SourceImage;

        }
        else
        {
            KoordinationPanel_RectImages[2].sprite = Red_SourceImage;

        }
        //l 2
        if (AFS_scoredata.LefttoRight_Score_Koordination_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.green)
        {
            KoordinationPanel_RectImages[3].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LefttoRight_Score_Koordination_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            KoordinationPanel_RectImages[3].sprite = Yellow_SourceImage;

        }
        else
        {
            KoordinationPanel_RectImages[3].sprite = Red_SourceImage;

        }
        //l 3
        if (AFS_scoredata.LefttoRight_Score_Koordination_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            KoordinationPanel_RectImages[4].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.LefttoRight_Score_Koordination_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            KoordinationPanel_RectImages[4].sprite = Yellow_SourceImage;

        }
        else
        {
            KoordinationPanel_RectImages[4].sprite = Red_SourceImage;

        }
        ///////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////


        ///////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////
        //rv 1
        if (AFS_scoredata.RighttoLeft_Score_Koordination_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            KoordinationPanel_RectImages[6].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RighttoLeft_Score_Koordination_Struct.LowPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            KoordinationPanel_RectImages[6].sprite = Yellow_SourceImage;

        }
        else
        {
            KoordinationPanel_RectImages[6].sprite = Red_SourceImage;

        }
        //rv 2
        if (AFS_scoredata.RighttoLeft_Score_Koordination_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.green)
        {
            KoordinationPanel_RectImages[7].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RighttoLeft_Score_Koordination_Struct.MiddlePreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            KoordinationPanel_RectImages[7].sprite = Yellow_SourceImage;

        }
        else
        {
            KoordinationPanel_RectImages[7].sprite = Red_SourceImage;

        }
        //rv 3
        if (AFS_scoredata.RighttoLeft_Score_Koordination_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.green)
        {
            KoordinationPanel_RectImages[8].sprite = Green_SourceImage;

        }
        else if (AFS_scoredata.RighttoLeft_Score_Koordination_Struct.HighPreTasksScoreLevel == Score.ScoreLevel.yellow)
        {
            KoordinationPanel_RectImages[8].sprite = Yellow_SourceImage;

        }
        else
        {
            KoordinationPanel_RectImages[8].sprite = Red_SourceImage;

        }
        ///////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////
        //rh 1
        ///////////////////////////////////////////////////////////////////////////

        Text[] ErgebnisPanel_Text = ErgebnisPanel.GetComponentsInChildren<Text>(); //start from 1, contains a headline text
        //lv
        ErgebnisPanel_Text[1].text = AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.LowPreTasksNo.ToString() + " / " + AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.LowPreTasksSumNo.ToString();
        ErgebnisPanel_Text[2].text = AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.MiddlePreTasksNo.ToString() + " / " + AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.MiddlePreTasksSumNo.ToString();
        ErgebnisPanel_Text[3].text = AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.HighPreTasksNo.ToString() + " / " + AFS_scoredata.LeftFoot_Score_Ergebnis_Struct.HighPreTasksSumNo.ToString();
        //rv
        ErgebnisPanel_Text[4].text = AFS_scoredata.RightFoot_Score_Ergebnis_Struct.LowPreTasksNo.ToString() + " / " + AFS_scoredata.RightFoot_Score_Ergebnis_Struct.LowPreTasksSumNo.ToString();
        ErgebnisPanel_Text[5].text = AFS_scoredata.RightFoot_Score_Ergebnis_Struct.MiddlePreTasksNo.ToString() + " / " + AFS_scoredata.RightFoot_Score_Ergebnis_Struct.MiddlePreTasksSumNo.ToString();
        ErgebnisPanel_Text[6].text = AFS_scoredata.RightFoot_Score_Ergebnis_Struct.HighPreTasksNo.ToString() + " / " + AFS_scoredata.RightFoot_Score_Ergebnis_Struct.HighPreTasksSumNo.ToString();

        Text[] ReaktionPanel_Text = ReaktionsPanel.GetComponentsInChildren<Text>(); //start from 1, contains a headline text
        //lv
        ReaktionPanel_Text[1].text = AFS_scoredata.LeftFoot_Score_Reaktion_Struct.LowPreTasksNo.ToString() + " / " + AFS_scoredata.LeftFoot_Score_Reaktion_Struct.LowPreTasksSumNo.ToString();
        ReaktionPanel_Text[2].text = AFS_scoredata.LeftFoot_Score_Reaktion_Struct.MiddlePreTasksNo.ToString() + " / " + AFS_scoredata.LeftFoot_Score_Reaktion_Struct.MiddlePreTasksSumNo.ToString();
        ReaktionPanel_Text[3].text = AFS_scoredata.LeftFoot_Score_Reaktion_Struct.HighPreTasksNo.ToString() + " / " + AFS_scoredata.LeftFoot_Score_Reaktion_Struct.HighPreTasksSumNo.ToString();

        //rv
        ReaktionPanel_Text[4].text = AFS_scoredata.RightFoot_Score_Reaktion_Struct.LowPreTasksNo.ToString() + " / " + AFS_scoredata.RightFoot_Score_Reaktion_Struct.LowPreTasksSumNo.ToString();
        ReaktionPanel_Text[5].text = AFS_scoredata.RightFoot_Score_Reaktion_Struct.MiddlePreTasksNo.ToString() + " / " + AFS_scoredata.RightFoot_Score_Reaktion_Struct.MiddlePreTasksSumNo.ToString();
        ReaktionPanel_Text[6].text = AFS_scoredata.RightFoot_Score_Reaktion_Struct.HighPreTasksNo.ToString() + " / " + AFS_scoredata.RightFoot_Score_Reaktion_Struct.HighPreTasksSumNo.ToString();

        Text[] KoordinationPanel_Text = KoordinationsPanel.GetComponentsInChildren<Text>(); //start from 1, contains a headline text
        KoordinationPanel_Text[1].text = AFS_scoredata.LefttoRight_Score_Koordination_Struct.LowPreTasksNo.ToString() + " / " + AFS_scoredata.LefttoRight_Score_Koordination_Struct.LowPreTasksSumNo.ToString();
        KoordinationPanel_Text[2].text = AFS_scoredata.LefttoRight_Score_Koordination_Struct.MiddlePreTasksNo.ToString() + " / " + AFS_scoredata.LefttoRight_Score_Koordination_Struct.MiddlePreTasksSumNo.ToString();
        KoordinationPanel_Text[3].text = AFS_scoredata.LefttoRight_Score_Koordination_Struct.HighPreTasksNo.ToString() + " / " + AFS_scoredata.LefttoRight_Score_Koordination_Struct.HighPreTasksSumNo.ToString();

        KoordinationPanel_Text[4].text = AFS_scoredata.RighttoLeft_Score_Koordination_Struct.LowPreTasksNo.ToString() + " / " + AFS_scoredata.RighttoLeft_Score_Koordination_Struct.LowPreTasksSumNo.ToString();
        KoordinationPanel_Text[5].text = AFS_scoredata.RighttoLeft_Score_Koordination_Struct.MiddlePreTasksNo.ToString() + " / " + AFS_scoredata.RighttoLeft_Score_Koordination_Struct.MiddlePreTasksSumNo.ToString();
        KoordinationPanel_Text[6].text = AFS_scoredata.RighttoLeft_Score_Koordination_Struct.HighPreTasksNo.ToString() + " / " + AFS_scoredata.RighttoLeft_Score_Koordination_Struct.HighPreTasksSumNo.ToString();

        //////////////////////////////////
        Image[] Stars = SpilergebnisPanel.GetComponentsInChildren<Image>();
        if (AFS_scoredata.Score_Total_Collected_AppleNum <= 0)
        {
            Stars[1].enabled = false;
            Stars[2].enabled = false;
            Stars[3].enabled = false;
            Stars[4].enabled = false;
            Stars[5].enabled = false;
        }
        else if (AFS_scoredata.Score_Total_Collected_AppleNum <= AFS_scoredata.Afs_scoreThresholds.OneStarThreshold)
        {
            Stars[1].enabled = false;
            Stars[2].enabled = false;
            Stars[3].enabled = false;
            Stars[4].enabled = false;
            Stars[5].enabled = true;
        }
        else if (AFS_scoredata.Score_Total_Collected_AppleNum <= AFS_scoredata.Afs_scoreThresholds.TwoStarsThreshold)
        {
            Stars[1].enabled = false;
            Stars[2].enabled = false;
            Stars[3].enabled = false;
            Stars[4].enabled = true;
            Stars[5].enabled = true;
        }
        else if (AFS_scoredata.Score_Total_Collected_AppleNum <= AFS_scoredata.Afs_scoreThresholds.ThreeStarsThreshold)
        {
            Stars[1].enabled = false;
            Stars[2].enabled = false;
            Stars[3].enabled = true;
            Stars[4].enabled = true;
            Stars[5].enabled = true;
        }
        else if (AFS_scoredata.Score_Total_Collected_AppleNum <= AFS_scoredata.Afs_scoreThresholds.FourStarsThreshold)
        {
            Stars[1].enabled = false;
            Stars[2].enabled = true;
            Stars[3].enabled = true;
            Stars[4].enabled = true;
            Stars[5].enabled = true;
        }
        else if (AFS_scoredata.Score_Total_Collected_AppleNum <= AFS_scoredata.Afs_scoreThresholds.FiveStarsThreshold)
        {
            Stars[1].enabled = true;
            Stars[2].enabled = true;
            Stars[3].enabled = true;
            Stars[4].enabled = true;
            Stars[5].enabled = true;
        }
        else
        {
            Stars[1].enabled = true;
            Stars[2].enabled = true;
            Stars[3].enabled = true;
            Stars[4].enabled = true;
            Stars[5].enabled = true;
        }

    }

    public void ResultsPanel_Toggle_1_Select_Fun()
    {
        Taskdetailspanel.SetActive(true);
        TotalResultpanel.SetActive(false);
        Zusammenfassung_Panel.SetActive(false);

    }

    public void ResultsPanel_Toggle_2_Select_Fun()
    {
        Taskdetailspanel.SetActive(false);
        Zusammenfassung_Panel.SetActive(true);
        TotalResultpanel.SetActive(false);

    }
    public void ResultsPanel_Toggle_3_Select_Fun()
    {
        Taskdetailspanel.SetActive(false);
        Zusammenfassung_Panel.SetActive(false);
        TotalResultpanel.SetActive(true);

    }

    //----------------Ergebnis----------------//
    public Scrollbar Navigation_Scrollbar;
    public GameObject NumPanel;
    public GameObject DruckPanel;
    public GameObject RichtungPanel;
    public GameObject ReaktionPanel;
    public GameObject ApfelgesamltPanel;
    public Sprite Rect_Red;
    public Sprite Rect_Yellow;
    public Sprite Rect_Green;
    public Text ThresholdText;
    private int Preview_Start_Mission_Num = 0;

    public void Navigation_Scrollbar_Valuechange_Eventer()
    {
        if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count <= 10)
        {
            Preview_Start_Mission_Num = 0;
        }
        else
        {
            Preview_Start_Mission_Num = Convert.ToInt32((AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count - 10) * Navigation_Scrollbar.value);

        }
    }



    public void Task_result_panel_Update()
    {
        Text[] NumPanelTexts = NumPanel.GetComponentsInChildren<Text>();
        Toggle[] DruckToggles = DruckPanel.GetComponentsInChildren<Toggle>();
        Toggle[] RichtungToggles = RichtungPanel.GetComponentsInChildren<Toggle>();
        Toggle[] ReaktionToggles = ReaktionPanel.GetComponentsInChildren<Toggle>();
        Toggle[] ApfelgesamltToggles = ApfelgesamltPanel.GetComponentsInChildren<Toggle>();

        if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count == 0 || AFS_App.Afs_model.AFS_Scoredata.MissionData_List == null)
        {
            for (int j = 0; j < 10; j++)
            {
                NumPanelTexts[j].text = "";

                DruckToggles[j].isOn = false;
                Text Togglelable1 = DruckToggles[j].GetComponentInChildren<Text>();
                Togglelable1.text = "";

                RichtungToggles[j].isOn = false;
                Text Togglelable2 = RichtungToggles[j].GetComponentInChildren<Text>();
                Togglelable2.text = "";

                ReaktionToggles[j].isOn = false;
                Text Togglelable3 = ReaktionToggles[j].GetComponentInChildren<Text>();
                Togglelable3.text = "";

                ApfelgesamltToggles[j].isOn = false;
                Text Togglelable4 = ApfelgesamltToggles[j].GetComponentInChildren<Text>();
                Togglelable4.text = "";
            }
            ThresholdText.text = "Apple_Numn sind 0." + "\r\n";

        }
        else
        {
            Navigation_Scrollbar.size = 10 <= AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count ? 10.0f / AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count : 1.0f;
            //Navigation_Scrollbar.value = 0;
            //Navigation_Scrollbar.numberOfSteps = AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count - 10 + 1;
            if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count <= 10)
            {
                Preview_Start_Mission_Num = 0;
            }
            else
            {
                Preview_Start_Mission_Num = Convert.ToInt32((AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count - 10) * Navigation_Scrollbar.value);
            }

            for (int i = 0; i < 10; i++)
            {
                if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count >= 10)
                {
                    NumPanelTexts[i].text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_Apple_Num.ToString();

                    Image[] DruckToggles_Images = DruckToggles[i].GetComponentsInChildren<Image>();

                    switch (AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num]._iDruck)
                    {
                        case 1:
                            DruckToggles_Images[0].sprite = Rect_Green;
                            break;
                        case 2:
                            DruckToggles_Images[0].sprite = Rect_Yellow;
                            break;
                        case 3:
                            DruckToggles_Images[0].sprite = Rect_Red;
                            break;
                        default:
                            break;
                    }
                    DruckToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bDruckHalten;

                    Text Togglelable1 = DruckToggles[i].GetComponentInChildren<Text>();
                    Togglelable1.text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_fDruckHaltenspercent.ToString("0.00") + " %";

                    RichtungToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bRichtung;
                    Text Togglelable2 = RichtungToggles[i].GetComponentInChildren<Text>();
                    Togglelable2.text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_fRichtung.ToString("0.00") + " s";

                    ReaktionToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bReaktionszeit;
                    Text Togglelable3 = ReaktionToggles[i].GetComponentInChildren<Text>();
                    Togglelable3.text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_fReaktionszeit.ToString("0.00") + " s";

                    ApfelgesamltToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bApfelgefangen;
                    Text Togglelable4 = ApfelgesamltToggles[i].GetComponentInChildren<Text>();
                    if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bApfelgefangen)
                    {
                        Togglelable4.text = "Erfolg";
                    }
                    else
                    {
                        Togglelable4.text = "Misserfolg";
                    }
                }
                else
                {
                    if (i < AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count)
                    {
                        NumPanelTexts[i].text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_Apple_Num.ToString();

                        Image[] DruckToggles_Images = DruckToggles[i].GetComponentsInChildren<Image>();

                        switch (AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num]._iDruck)
                        {
                            case 1:
                                DruckToggles_Images[0].sprite = Rect_Green;
                                break;
                            case 2:
                                DruckToggles_Images[0].sprite = Rect_Yellow;
                                break;
                            case 3:
                                DruckToggles_Images[0].sprite = Rect_Red;
                                break;
                            default:
                                break;
                        }
                        DruckToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bDruckHalten;

                        Text Togglelable1 = DruckToggles[i].GetComponentInChildren<Text>();
                        Togglelable1.text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_fDruckHaltenspercent.ToString("0.00") + " %";

                        RichtungToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bRichtung;
                        Text Togglelable2 = RichtungToggles[i].GetComponentInChildren<Text>();
                        Togglelable2.text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_fRichtung.ToString("0.00") + " s";

                        ReaktionToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bReaktionszeit;
                        Text Togglelable3 = ReaktionToggles[i].GetComponentInChildren<Text>();
                        Togglelable3.text = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_fReaktionszeit.ToString("0.00") + " s";

                        ApfelgesamltToggles[i].isOn = AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bApfelgefangen;
                        Text Togglelable4 = ApfelgesamltToggles[i].GetComponentInChildren<Text>();
                        if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List[Preview_Start_Mission_Num].Score_bApfelgefangen)
                        {
                            Togglelable4.text = "Erfolg";
                        }
                        else
                        {
                            Togglelable4.text = "Misserfolg";
                        }
                    }
                    else
                    {
                        NumPanelTexts[i].text = "";

                        DruckToggles[i].isOn = false;
                        Text Togglelable1 = DruckToggles[i].GetComponentInChildren<Text>();
                        Togglelable1.text = "";

                        RichtungToggles[i].isOn = false;
                        Text Togglelable2 = RichtungToggles[i].GetComponentInChildren<Text>();
                        Togglelable2.text = "";

                        ReaktionToggles[i].isOn = false;
                        Text Togglelable3 = ReaktionToggles[i].GetComponentInChildren<Text>();
                        Togglelable3.text = "";

                        ApfelgesamltToggles[i].isOn = false;
                        Text Togglelable4 = ApfelgesamltToggles[i].GetComponentInChildren<Text>();
                        Togglelable4.text = "";
                    }

                }
                Preview_Start_Mission_Num++;
            }

            ThresholdText.text = "Apple_Numn sind " + AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Count.ToString() /*+ ".TotalScore=0.3*Reaktion+0.2*Koordination+0.5*Apfelgesamlt." + "  "*/;
            //ThresholdText.text += " Thresholds: Reaktionszeit/MaxTime<0.8 is true, (ErrorNum)Koordination<3 is true, Apfel gesamlt is true,  TotalScore >= 0.7 is true." + "\r\n";
        }


    }


    //----------------Zusammenfassung----------------//
    public GameObject Zusammenfassung_Panel;
    public GameObject Zusammenfassung_Leftpanel;
    public GameObject Zusammenfassung_Rightpanel;

    public void Zusammenfassung_Panel_func(Score.AFS_ScoreData AFS_scoredata)
    {
        //0-9 Reaktion, 10-19 Richtung, 20- 29 Druck halten, 30-39 Apfel gefangen.
        Toggle[] Lefttoggles = Zusammenfassung_Leftpanel.GetComponentsInChildren<Toggle>();
        Toggle[] Righttoggles = Zusammenfassung_Rightpanel.GetComponentsInChildren<Toggle>();

        //left tasks
        for (int index = 0; index < AFS_scoredata.Left_MissionData_List.Count; index++)
        {
            Lefttoggles[index].isOn = AFS_scoredata.Left_MissionData_List[index].Score_bReaktionszeit;
            //Text Toggletext_Reaktion = Lefttoggles[index].GetComponentInChildren<Text>();
            //Toggletext_Reaktion.text = AFS_scoredata.Left_MissionData_List[index].Score_fReaktionszeit.ToString("0.00")+" s";

            Lefttoggles[index + 10].isOn = AFS_scoredata.Left_MissionData_List[index].Score_bRichtung;
            //Text Toggletext_Richtung = Lefttoggles[index + 10].GetComponentInChildren<Text>();
            //Toggletext_Richtung.text = AFS_scoredata.Left_MissionData_List[index].Score_fRichtung.ToString("0.00") + " s";

            Lefttoggles[index + 20].isOn = AFS_scoredata.Left_MissionData_List[index].Score_bDruckHalten;
            //Text Toggletext_Druck = Lefttoggles[index + 20].GetComponentInChildren<Text>();
            //Toggletext_Druck.text = AFS_scoredata.Left_MissionData_List[index].Score_fDruckHaltenspercent.ToString("0.00")+" %";

            Lefttoggles[index + 30].isOn = AFS_scoredata.Left_MissionData_List[index].Score_bApfelgefangen;
            //Text Toggletext_Apfelgefangen= Lefttoggles[index + 30].GetComponentInChildren<Text>();
            //if (AFS_scoredata.Left_MissionData_List[index].Score_bApfelgefangen == true)
            //{
            //    Toggletext_Apfelgefangen.text = "Erfolg";
            //}
            //else
            //{
            //    Toggletext_Apfelgefangen.text = "Misserfolg";
            //}
        }
        //right tasks
        for (int index = 0; index < AFS_scoredata.Right_MissionData_List.Count; index++)
        {
            Righttoggles[index].isOn = AFS_scoredata.Right_MissionData_List[index].Score_bReaktionszeit;
            //Text Toggletext_Reaktion = Righttoggles[index].GetComponentInChildren<Text>();
            //Toggletext_Reaktion.text = AFS_scoredata.Right_MissionData_List[index].Score_fReaktionszeit.ToString("0.00") + " s";

            Righttoggles[index + 10].isOn = AFS_scoredata.Right_MissionData_List[index].Score_bRichtung;
            //Text Toggletext_Richtung = Righttoggles[index + 10].GetComponentInChildren<Text>();
            //Toggletext_Richtung.text = AFS_scoredata.Right_MissionData_List[index].Score_fRichtung.ToString("0.00") + " s";

            Righttoggles[index + 20].isOn = AFS_scoredata.Right_MissionData_List[index].Score_bDruckHalten;
            //Text Toggletext_Druck = Righttoggles[index + 20].GetComponentInChildren<Text>();
            //Toggletext_Druck.text = AFS_scoredata.Right_MissionData_List[index].Score_fDruckHaltenspercent.ToString("0.00") + " %";

            Righttoggles[index + 30].isOn = AFS_scoredata.Right_MissionData_List[index].Score_bApfelgefangen;
            //Text Toggletext_Apfelgefangen = Righttoggles[index + 30].GetComponentInChildren<Text>();
            //if (AFS_scoredata.Right_MissionData_List[index].Score_bApfelgefangen == true)
            //{
            //    Toggletext_Apfelgefangen.text = "Erfolg";
            //}
            //else
            //{
            //    Toggletext_Apfelgefangen.text = "Misserfolg";
            //}
        }
    }

}