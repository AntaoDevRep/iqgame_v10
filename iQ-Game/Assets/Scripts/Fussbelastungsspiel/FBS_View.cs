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

//public partial class FBS_View : FBS_MainAppElement
//{

//    // Use this for initialization
//    void Start()
//    {
//        TutorialPanel_Step1_Slider_Event();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//    }
//}


//public partial class FBS_View : FBS_MainAppElement
//{


//    public void ViewPresenter_Tutorial_Step1_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte wählen Sie, ob Sie im Sitzen oder im Stehen spielen möchten und tippen Sie anschließend auf \"Weiter\".");

//    }

//    public void ViewPresenter_Tutorial_Step2_Fun()
//    {
//        if (FBS_MainApp.FBS_viewpresnter.SitorStandSlider.value == 0.0f)
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte setzen Sie sich bequem hin. Ziehen Sie nun die Schuhe mit den Sohlen an. Tippen Sie auf \"Weiter\", wenn Sie starten wollen!");
//        }
//        else
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte stellen Sie sich hin. Ziehen Sie nun die Schuhe mit den Sohlen an. Tippen Sie auf \"Weiter\", wenn Sie starten wollen!");
//        }
//    }


//    public void ViewPresenter_Tutorial_Step3_Fun()
//    {
//        string Step3Text = "Mit den Füßen soll Druck auf die Sohle ausgeübt werden, der den angezeigten Druckbereichen entspricht. Es gibt drei Druckbereiche: Grün = leichter Druck, gelb = maessiger Druck, rot = hoher Druck." + "\r\n";
//        Step3Text += "Diese sollen entweder mit dem Vorderfuss oder mit dem Hinterfuss eingestellt werden." + "\r\n";
//        Step3Text += "Der angezeigte Druckbereich soll mit dem entsprechenden fussbereich fünf Sekunden gehalten werden. " + "\r\n";
//        //FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Der Spieler soll mit seinen Füßen Druck auf die Sohle ausüben, um die angezeigten Druckbereiche einzustellen. Ziel des Spiels ist es, so schnell wie möglich den richtigen Quadranten im korrekten Druckbereich einzustellen und dem Druck fünf Sekunden zu halten.");
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, Step3Text);


//    }
//    public void ViewPresenter_Tutorial_Step4_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Die Füße werden links und rechts in jeweils Vorderfuss und Hinterfuss unterschieden.");

//    }
//    public void ViewPresenter_Tutorial_Step5_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Die Drucksäulen zeigen an, welcher Druckbereich eingestellt werden soll. Die rechte Säule bezieht sich auf den rechten fuss, die linke Säule auf den linken fuss." + "\r\n" + "Es gibt drei Druckbereiche: Grün = leichter Druck, gelb = maessiger Druck, rot = hoher Druck." + "\r\n");

//    }
//    public void ViewPresenter_Tutorial_Step6_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Im abgebildeten Beispiel soll leichter Druck mit dem linken Vorderfuss ausgeübt werden. " + "\r\n" + "Der leichte Druck wird zusätzlich durch den grünen Rahmen kenntlich gemacht." + "\r\n");

//    }
//    public void ViewPresenter_Tutorial_Step7_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, " Der Pfeil bewegt sich entsprechend der Druckausübung. Erhöhen Sie den Druck auf die Sohle wird sich der schwarze Pfeil nach oben bewegen. Vermindern Sie den Druck auf die Sohle, wird der Pfeil absinken.");

//    }
//    public void ViewPresenter_Tutorial_Step8_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Schwieriger wird es wenn zwei unterschiedliche fussbereiche aufleuchten:" + "\r\n" + "In diesem Beispiel soll der Spieler mit dem linken und dem rechten Vorderfuss leichten Druck ausüben.");

//    }
//    public void ViewPresenter_Tutorial_Step9_Fun()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Wenn die Aufgabe korrekt gelöst wurde erscheint ein grüner Haken. Dann müssen Sie die Füße entspannen und auf die nächste Aufgabe warten.");

//    }


//    public void ViewPresenter_Tutorial_Step10_Fun(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Nun haben Sie die Möglichkeit sich mit der Steuerung vertraut zu machen. Versuchen Sie alle Druckbereiche zu erreichen. Sobald Sie sich mit der Steuerung sicher fühlen, drücken Sie „Weiter“.");
//        //_______________View Elements_______________________________________________________________________________
//        //public string fussbereiche { set; get; } //LV;LH;RV;RH
//        //public string ZielDruck { set; get; }   //Grün,Gelb,Rot
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 2, 0, 2, 0);
//        //___________________________________________________________________________________________________________
//        lf_value = Inputdata.LeftFront_InputValue > Inputdata.LeftBack_InputValue ? Inputdata.LeftFront_InputValue : Inputdata.LeftBack_InputValue;
//        //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//        lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//        rf_value = Inputdata.RightFront_InputValue > Inputdata.RightBack_InputValue ? Inputdata.RightFront_InputValue : Inputdata.RightBack_InputValue;
//        //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//        rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________ 
//        //check mark
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 0.0f, false, false, 0);
//    }

//    public void ViewPresenter_Tutorial_Step11_Balance_Fun(int tasknum)
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        if (tasknum == 0)
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Versuchen Sie die Aufgabe zu lösen, indem Sie den angezeigten Druckbereich einstellen.");
//        }
//        else if (tasknum < 3)
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "");
//        }
//        else
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte tippen Sie auf \"Weiter\", um das eigentliche Spiel zu starten!");
//        }
//        //___________________________________________________________________________________________________________


//    }




//}


///// <summary>
///// class for the control fun. of all the elements in the view 
///// </summary>
//public partial class FBS_View : FBS_MainAppElement
//{
//    public int lf_num = PublicConstance.Int_Null;
//    public int lb_num = PublicConstance.Int_Null;
//    public int rf_num = PublicConstance.Int_Null;
//    public int rb_num = PublicConstance.Int_Null;

//    public float lf_value = PublicConstance.Float_Null;
//    public float rf_value = PublicConstance.Float_Null;

//    public float lf_value_percent = PublicConstance.Float_Null;
//    public float rf_value_percent = PublicConstance.Float_Null;


//    public void ViewPresenter_Init()
//    {
//        //init the elements in the view
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(false, 0, 0, 0, 0);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(false, 0.0f, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(false, 0, 36);
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(false, "Game is Inited");
//        ViewPanels_Navigation_Fun(FBS_MainApp.FBS_model.Game_Step);
//        //GameLevelThreshold_SettingPanel_Init();
//    }
//    public void ViewPresenter_InMission_Init()
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte halte deine Füße in Balance und bereit zum Testen!");
//        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Balance()
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte entspannen Sie Ihre Füße und warten auf die Aufgabe. Viel Spaß!");
//        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Reaction(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        //_______________View Elements_______________________________________________________________________________
//        //public string fussbereiche { set; get; } //LV;LH;RV;RH
//        //public string ZielDruck { set; get; }   //Grün,Gelb,Rot
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        switch (Missiondata.LeftFoot_Command.fussbereiche)
//        {
//            case "LV":
//                lf_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            case "LH":
//                lb_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.fussbereiche)
//        {
//            case "RV":
//                rf_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            case "RH":
//                rb_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, lf_num, lb_num, rf_num, rb_num);
//        //___________________________________________________________________________________________________________
//        switch (Missiondata.LeftFoot_Command.fussbereiche)
//        {
//            case "LV":
//                lf_value = Inputdata.LeftFront_InputValue;
//                //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            case "LH":
//                lf_value = Inputdata.LeftBack_InputValue;
//                //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.fussbereiche)
//        {
//            case "RV":
//                rf_value = Inputdata.RightFront_InputValue;
//                //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            case "RH":
//                rf_value = Inputdata.RightBack_InputValue;
//                //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            default:
//                break;
//        }

//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 0.0f, false, false, 0);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        if (Missiondata.Score_DoubleFeet_Flag == false)
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Belasten Sie den angezeigten fussbereich für 5 Sekunden!");
//        }
//        else
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Belasten Sie die angezeigten fussbereiche für 5 Sekunden!");
//        }        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Execution(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    { //_______________View Elements_______________________________________________________________________________
//        //public string fussbereiche { set; get; } //LV;LH;RV;RH
//        //public string ZielDruck { set; get; }   //Grün,Gelb,Rot
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        switch (Missiondata.LeftFoot_Command.fussbereiche)
//        {
//            case "LV":
//                lf_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            case "LH":
//                lb_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.fussbereiche)
//        {
//            case "RV":
//                rf_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            case "RH":
//                rb_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, lf_num, lb_num, rf_num, rb_num);
//        //___________________________________________________________________________________________________________
//        switch (Missiondata.LeftFoot_Command.fussbereiche)
//        {
//            case "LV":
//                lf_value = Inputdata.LeftFront_InputValue;
//                //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            case "LH":
//                lf_value = Inputdata.LeftBack_InputValue;
//                //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.fussbereiche)
//        {
//            case "RV":
//                rf_value = Inputdata.RightFront_InputValue;
//                //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            case "RH":
//                rf_value = Inputdata.RightBack_InputValue;
//                //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            default:
//                break;
//        }
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 0.0f, false, true, Convert.ToInt32(Missiondata.Score_TrackedTime));
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        if (Missiondata.Score_DoubleFeet_Flag == false)
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Belasten Sie den angezeigten fussbereich für 5 Sekunden!");
//        }
//        else
//        {
//            FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Belasten Sie die angezeigten fussbereiche für 5 Sekunden!");
//        }
//        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Release(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        //_______________View Elements_______________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        //___________________________________________________________________________________________________________
//        switch (Missiondata.LeftFoot_Command.fussbereiche)
//        {
//            case "LV":
//                lf_value = Inputdata.LeftFront_InputValue;
//                //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            case "LH":
//                lf_value = Inputdata.LeftBack_InputValue;
//                //lf_value_percent = (lf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.fussbereiche)
//        {
//            case "RV":
//                rf_value = Inputdata.RightFront_InputValue;
//                //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            case "RH":
//                rf_value = Inputdata.RightBack_InputValue;
//                //rf_value_percent = (rf_value - FBS_MainApp.FBS_model.Get_Min_Input_Value) / (FBS_MainApp.FBS_model.Get_Max_Input_Value - FBS_MainApp.FBS_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            default:
//                break;
//        }
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(true, 0.0f, false, false, 0);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Bitte entspannen Sie ihre Füße und warten auf die nächste Aufgabe.");
//        //___________________________________________________________________________________________________________    }


//    }


//    public void ViewPresenter_InMission_Skip(FootAreas_InputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 1.0f, true, false, 0);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(true, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, /*"Schade!*/ "Sie vervollständigen diese Aufgabe nicht. Bitte entspannen Sie Ihre Füße und warten auf die nächste Aufgabe.");
//        //___________________________________________________________________________________________________________    }


//    }

//    public void ViewPresenter_AllMissionsFinish()
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_MainApp.FBS_viewpresnter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_MainApp.FBS_viewpresnter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_MainApp.FBS_viewpresnter.GamePanel_TaskPanel_Fun(false, FBS_MainApp.FBS_model.Task_Num, FBS_MainApp.FBS_model.Task_TotalNum);
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(true, "Herzlichen Glückwunsch ! Sie haben alle Aufgaben fertig. Bitte klicken Sie auf \"Weiter\", um das Ergebnis zu sehen.");
//        //___________________________________________________________________________________________________________
//    }


//    private float View_Pressurebar_Value_Precent_Transfer(float inputvalue)
//    {
//        return ((inputvalue - FBS_MainApp.FBS_model.Pressurebar_Min_Value) / (FBS_MainApp.FBS_model.Pressurebar_Max_Value - FBS_MainApp.FBS_model.Pressurebar_Min_Value));
//    }

//}


//public partial class FBS_View : FBS_MainAppElement
//{
//    public void ResultsPanel_ViewPresenter()
//    {
//        FBS_MainApp.FBS_viewpresnter.ConsolePanel_Fun(false, "Here is the summary of the game results  according to related foot areas.");
//        FBS_MainApp.FBS_viewpresnter.Task_result_panel_Update();
//        FBS_MainApp.FBS_viewpresnter.ResultsPanel_Ergebnis_Function(FBS_MainApp.FBS_model.FBS_ScoreData);
//    }



//}

//public partial class FBS_View : FBS_MainAppElement
//{
//    public bool ViewPanels_Navigation_Fun(int step)
//    {
//        switch (step)
//        {
//            case 0://Start panel
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(false);
//                break;
//            //Tutorila 1~9 the game panel will be disbaled
//            case 1:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 2:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 3:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 4:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 5:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 6:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 7:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 8:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            case 9:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                break;
//            //step 10 of tutorial the game panel will be enabled for practise, but only pressure bar and its array, also foot profiles
//            case 10:
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                //enable some elements in the game panel
//                FBS_MainApp.FBS_viewpresnter.gFeet.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLeftCircles.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRightCircles.SetActive(false);

//                FBS_MainApp.FBS_viewpresnter.gPressureBar.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gCheckMark.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTaskPanel.SetActive(false);
//                break;
//            case 11:

//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable the related step of tutorials
//                foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//                {
//                    if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//                    {
//                        Step.SetActive(true);
//                    }
//                    else
//                    {
//                        Step.SetActive(false);
//                    }
//                }
//                //enable some elements in the game panel
//                FBS_MainApp.FBS_viewpresnter.gFeet.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLeftCircles.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gRightCircles.SetActive(true);

//                FBS_MainApp.FBS_viewpresnter.gPressureBar.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gCheckMark.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gTaskPanel.SetActive(false);
//                break;


//            case 20://Game Panel
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//                //enable all elements in the game panel
//                FBS_MainApp.FBS_viewpresnter.gFeet.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLeftCircles.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gRightCircles.SetActive(true);

//                FBS_MainApp.FBS_viewpresnter.gPressureBar.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gCheckMark.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gTaskPanel.SetActive(true);
//                break;

//            case 30://Result Panel
//                FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(false);
//                break;
//            default: break;

//        }
//        return true;
//    }

//    public void TutorialPanels_Step1_Event_Fun(string buttoninput)
//    {
//        if (buttoninput == "sit")
//        {
//            FBS_MainApp.FBS_viewpresnter.SitorStandSlider.value = 0.0f;
//            Color buttoncolor = FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color;
//            buttoncolor.a = 0.0f;
//            FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color = buttoncolor;
//            FBS_MainApp.FBS_viewpresnter.SitImage.SetActive(true);
//            FBS_MainApp.FBS_viewpresnter.StandImage.SetActive(false);
//        }
//        else if (buttoninput == "stand")
//        {
//            FBS_MainApp.FBS_viewpresnter.SitorStandSlider.value = 1.0f;
//            Color buttoncolor = FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color;
//            buttoncolor.a = 0.0f;
//            FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color = buttoncolor;
//            FBS_MainApp.FBS_viewpresnter.SitImage.SetActive(false);
//            FBS_MainApp.FBS_viewpresnter.StandImage.SetActive(true);
//        }
//    }

//    public void TutorialPanel_Step1_Slider_Event()
//    {
//        if (FBS_MainApp.FBS_viewpresnter.SitorStandSlider.value == 0.0f)
//        {
//            Color buttoncolor = FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color;
//            buttoncolor.a = 0.2f;
//            FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color = buttoncolor;
//            FBS_MainApp.FBS_viewpresnter.SitImage.SetActive(true);
//            FBS_MainApp.FBS_viewpresnter.StandImage.SetActive(false);
//        }
//        else
//        {
//            Color buttoncolor = FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color;
//            buttoncolor.a = 0.2f;
//            FBS_MainApp.FBS_viewpresnter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_MainApp.FBS_viewpresnter.Stand_Button.image.color = buttoncolor;
//            FBS_MainApp.FBS_viewpresnter.SitImage.SetActive(false);
//            FBS_MainApp.FBS_viewpresnter.StandImage.SetActive(true);
//        }
//    }
//}


//public partial class FBS_View : FBS_MainAppElement
//{

//    private void GameLevelThreshold_SettingPanel_Init()
//    {
//        //FBS_MainApp.FBS_viewpresnter.MaxInputValue_Setting_Slider.maxValue = FBS_MainApp.FBS_model.Get_Max_Input_Value;
//        //FBS_MainApp.FBS_viewpresnter.MaxInputValue_Setting_Slider.minValue = 0;
//        //FBS_MainApp.FBS_viewpresnter.MaxInputValue_Setting_Slider.value = FBS_MainApp.FBS_model.Get_Max_Input_Value;

//        //FBS_MainApp.FBS_viewpresnter.MinInputValue_Setting_Slider.maxValue = FBS_MainApp.FBS_model.Get_Max_Input_Value;
//        //FBS_MainApp.FBS_viewpresnter.MinInputValue_Setting_Slider.minValue = 0;
//        //FBS_MainApp.FBS_viewpresnter.MinInputValue_Setting_Slider.value = FBS_MainApp.FBS_model.Get_Min_Input_Value;

//        //FBS_MainApp.FBS_viewpresnter.LevelBandSetting_Slider.maxValue = 1;
//        //FBS_MainApp.FBS_viewpresnter.LevelBandSetting_Slider.minValue = 0;
//        //FBS_MainApp.FBS_viewpresnter.LevelBandSetting_Slider.value = FBS_MainApp.FBS_model.Get_Band_Level;
//    }
//    private void GameLevelThreshold_SettingPanel_fun()
//    {
//        FBS_MainApp.FBS_model.Set_Max_Input_Value = FBS_MainApp.FBS_viewpresnter.MaxInputValue_Setting_Slider.value;
//        FBS_MainApp.FBS_model.Set_Min_Input_Value = FBS_MainApp.FBS_viewpresnter.MinInputValue_Setting_Slider.value;
//        FBS_MainApp.FBS_model.Set_Band_Level = FBS_MainApp.FBS_viewpresnter.LevelBandSetting_Slider.value;

//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text = "Setting Details:" + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "Whole Range:" + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += FBS_MainApp.FBS_model.Get_Min_Input_Value.ToString() + "~" + FBS_MainApp.FBS_model.Get_Max_Input_Value.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "Band Level:" + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += FBS_MainApp.FBS_model.Get_Band_Level.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "Blue Level:" + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += FBS_MainApp.FBS_model.Get_Min_Redlevel_Value.ToString() + "~" + FBS_MainApp.FBS_model.Get_Max_Redlevel_Value.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "Yellow Level:" + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += FBS_MainApp.FBS_model.Get_Min_Yellowlevel_Value.ToString() + "~" + FBS_MainApp.FBS_model.Get_Max_Yellowlevel_Value.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "Green Level:" + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += FBS_MainApp.FBS_model.Get_Min_Greenlevel_Value.ToString() + "~" + FBS_MainApp.FBS_model.Get_Max_Greenlevel_Value.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "L_F_Value" + FBS_MainApp.FBS_model.FootAreas_InputData.LeftFront_InputValue.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "L_B_Value" + FBS_MainApp.FBS_model.FootAreas_InputData.LeftBack_InputValue.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "R_F_Value" + FBS_MainApp.FBS_model.FootAreas_InputData.RightFront_InputValue.ToString() + "\r\n";
//        FBS_MainApp.FBS_viewpresnter.SettingPanelText.text += "R_B_Value" + FBS_MainApp.FBS_model.FootAreas_InputData.RightBack_InputValue.ToString() + "\r\n";
//    }
//    public void MaxInput_Slider_Event()
//    {
//        //GameLevelThreshold_SettingPanel_fun();
//    }
//    public void MinInput_Slider_Event()
//    {
//        //GameLevelThreshold_SettingPanel_fun();
//    }
//    public void BandWidth_Slider_Event()
//    {
//        //GameLevelThreshold_SettingPanel_fun();
//    }
//    public void InputLevelSettingPanel_Event()
//    {
//        if (FBS_MainApp.FBS_viewpresnter.InputLevelSettingPanel_Toggle.isOn == true)
//        {
//            FBS_MainApp.FBS_viewpresnter.InputLevelSettingPanel.SetActive(false);
//        }
//        else
//        {
//            FBS_MainApp.FBS_viewpresnter.InputLevelSettingPanel.SetActive(true);
//            GameLevelThreshold_SettingPanel_Init();
//            GameLevelThreshold_SettingPanel_fun();
//        }
//    }

//    public void InputLevelSettingPanel_ChangeButton_Event()
//    {
//        GameLevelThreshold_SettingPanel_fun();

//    }



//    public void SettingPanel_OK_Btn()
//    {
//        FBS_MainApp.FBS_viewpresnter.InputLevelSettingPanel.SetActive(false);
//    }

//    public void SettingPanel_Cancel_Btn()
//    {
//        FBS_MainApp.FBS_viewpresnter.InputLevelSettingPanel.SetActive(false);
//    }




//    //public GameObject StartPanel; //0
//    //public GameObject TutorialPanel; //1
//    //public GameObject GamePanel; //20
//    //public GameObject ResultPanel; //30
//    //public GameObject SettingPanel; //40
//    //public GameObject NavigationPanel;
//    //public List<GameObject> Tutorials;//11~19
//    //data saving panel
//    public GameObject Scoresaving_Console;
//    //public void GamePanels_Navigation(int Step)
//    //{
//    //    if (Step == 0)
//    //    {
//    //        FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(true);
//    //        FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(false);
//    //    }
//    //    else if (Step >= 1 && Step < 20)//Tutorial
//    //    {
//    //        FBS_MainApp.FBS_viewpresnter.gStartPanel.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gTutorial.SetActive(true);
//    //        FBS_MainApp.FBS_viewpresnter.gGamePanel.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gResultPanel.SetActive(false);
//    //        FBS_MainApp.FBS_viewpresnter.gNavigationPanel.SetActive(true);
//    //        FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(true);
//    //        //enable the related step of tutorials
//    //        foreach (GameObject Step in FBS_MainApp.FBS_viewpresnter.lTutorialsteps)
//    //        {
//    //            if (FBS_MainApp.FBS_viewpresnter.lTutorialsteps.IndexOf(Step) == step - 1)
//    //            {
//    //                Step.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                Step.SetActive(false);
//    //            }
//    //        }
//    //    }
//    //    else if (Step == 20)
//    //    {
//    //        StartPanel.SetActive(false);
//    //        TutorialPanel.SetActive(false);
//    //        GamePanel.SetActive(true);
//    //        ResultPanel.SetActive(false);
//    //        SettingPanel.SetActive(false);
//    //        NavigationPanel.SetActive(true);
//    //    }
//    //    else if (Step == 30)
//    //    {
//    //        StartPanel.SetActive(false);
//    //        TutorialPanel.SetActive(false);
//    //        GamePanel.SetActive(false);
//    //        ResultPanel.SetActive(true);
//    //        SettingPanel.SetActive(false);
//    //        NavigationPanel.SetActive(true);
//    //    }
//    //    else if (Step == 40)
//    //    {
//    //        StartPanel.SetActive(false);
//    //        TutorialPanel.SetActive(false);
//    //        GamePanel.SetActive(false);
//    //        ResultPanel.SetActive(false);
//    //        SettingPanel.SetActive(true);
//    //        NavigationPanel.SetActive(false);
//    //    }


//    //}

//}

