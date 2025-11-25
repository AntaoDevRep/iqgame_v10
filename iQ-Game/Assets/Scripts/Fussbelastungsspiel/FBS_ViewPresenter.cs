//using UnityEngine;
//using UnityEngine.UI;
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
////save some numbers for the view presenter
//public partial class FBS_ViewPresenter : FBS_MainAppElement
//{
//    private float PressureArray_Position_Min = -330.0f;
//    private float PressureArray_Position_Max = 330.0f;
//    private float PressureArray_Position_Length = 660.0f;
//}

//public partial class FBS_ViewPresenter : FBS_MainAppElement
//{
//    //declaration of all the elements in view.
//    public GameObject gBackground;

//    public GameObject gStartPanel;
//    //Game pressure level setting panel elements
//    public Toggle InputLevelSettingPanel_Toggle;
//    public GameObject InputLevelSettingPanel;
//    public Slider MaxInputValue_Setting_Slider;
//    public Slider MinInputValue_Setting_Slider;
//    public Slider LevelBandSetting_Slider;
//    public Text SettingPanelText;

//    public GameObject gTutorial;
//    public List<GameObject> lTutorialsteps;
//    //Tutorial 1
//    public Slider SitorStandSlider;
//    public Button Sit_Button;
//    public Button Stand_Button;
//    //Tutorial 2
//    public GameObject SitImage;
//    public GameObject StandImage;



//    public GameObject gGamePanel;

//    public Button Pause_Resume_Btn;
//    public Sprite Pause_Btn_SourcePic;
//    public Sprite Resume_Btn_SourcePic;

//    public GameObject gFeet;
//    public GameObject gLeftCircles;
//    public GameObject gRightCircles;
//    public GameObject gLf_green;
//    public GameObject gLf_yellow;
//    public GameObject gLf_red;
//    public GameObject gLb_green;
//    public GameObject gLb_yellow;
//    public GameObject gLb_red;
//    public GameObject gRf_green;
//    public GameObject gRf_yellow;
//    public GameObject gRf_red;
//    public GameObject gRb_green;
//    public GameObject gRb_yellow;
//    public GameObject gRb_red;

//    public GameObject gPressureBar;
//    public GameObject gLeftPressureBar;
//    public GameObject gRightPressureBar;
//    public Image iLeftPressureBar_Array;
//    public Image iRightPressureBar_Array;
//    public Sprite sLeftPressureBar_Array_Black;
//    public Sprite sLeftPressureBar_Array_Green;
//    public Sprite sLeftPressureBar_Array_Yellow;
//    public Sprite sLeftPressureBar_Array_Red;
//    public Sprite sRightPressureBar_Array_Black;
//    public Sprite sRightPressureBar_Array_Green;
//    public Sprite sRightPressureBar_Array_Yellow;
//    public Sprite sRightPressureBar_Array_Red;



//    public GameObject gCheckMark;
//    public Image iCheckMark;
//    public GameObject gPityPic;
//    public Image iClockPic;
//    public GameObject gClockPic;
//    public Sprite ClockSourcePic_1;
//    public Sprite ClockSourcePic_2;
//    public Sprite ClockSourcePic_3;
//    public Sprite ClockSourcePic_4;
//    public Sprite ClockSourcePic_5;

//    public GameObject gTaskPanel;
//    public Text tTaskPanel_Text;

//    public GameObject gResultPanel;


//    public GameObject gConsolePanel;
//    public Text tConsolePanel_Text;


//    public GameObject gNavigationPanel;


//}
//public partial class FBS_ViewPresenter : FBS_MainAppElement
//{
//    /// <summary>
//    /// Contorl the color of circle in the foot areas
//    /// </summary>0. disable three colors, 1: green; 2:yellow; 3: red
//    /// <param name="lf_enablenum"></param>left front foot 
//    /// <param name="lb_enablenum"></param>left back foot
//    /// <param name="rf_enablenum"></param>right front foot
//    /// <param name="rb_enablenum"></param>right back foot
//    /// <returns></returns>
//    public bool FootArea_TargetPressureRelated_Color_Fun(bool enableflag, int lf_enablenum, int lb_enablenum, int rf_enablenum, int rb_enablenum)
//    {
//        FBS_MainApp.FBS_viewpresnter.gFeet.SetActive(enableflag);
//        //left front foot
//        switch (lf_enablenum)
//        {
//            case 0://no target color
//                FBS_MainApp.FBS_viewpresnter.gLf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_red.SetActive(false);
//                break;
//            case 1://green
//                FBS_MainApp.FBS_viewpresnter.gLf_green.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_red.SetActive(false);
//                break;
//            case 2://yellow
//                FBS_MainApp.FBS_viewpresnter.gLf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_yellow.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLf_red.SetActive(false);
//                break;
//            case 3://red
//                FBS_MainApp.FBS_viewpresnter.gLf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_red.SetActive(true);
//                break;
//            default:
//                FBS_MainApp.FBS_viewpresnter.gLf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLf_red.SetActive(false);
//                break;
//        }

//        //left back foot
//        switch (lb_enablenum)
//        {
//            case 0://no target color
//                FBS_MainApp.FBS_viewpresnter.gLb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_red.SetActive(false);
//                break;
//            case 1://green
//                FBS_MainApp.FBS_viewpresnter.gLb_green.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_red.SetActive(false);
//                break;
//            case 2://yellow
//                FBS_MainApp.FBS_viewpresnter.gLb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_yellow.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gLb_red.SetActive(false);
//                break;
//            case 3://red
//                FBS_MainApp.FBS_viewpresnter.gLb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_red.SetActive(true);
//                break;
//            default:
//                FBS_MainApp.FBS_viewpresnter.gLb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gLb_red.SetActive(false);
//                break;
//        }

//        //right front foot
//        switch (rf_enablenum)
//        {
//            case 0://no target color
//                FBS_MainApp.FBS_viewpresnter.gRf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_red.SetActive(false);
//                break;
//            case 1://green
//                FBS_MainApp.FBS_viewpresnter.gRf_green.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gRf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_red.SetActive(false);
//                break;
//            case 2://yellow
//                FBS_MainApp.FBS_viewpresnter.gRf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_yellow.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gRf_red.SetActive(false);
//                break;
//            case 3://red
//                FBS_MainApp.FBS_viewpresnter.gRf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_red.SetActive(true);
//                break;
//            default:
//                FBS_MainApp.FBS_viewpresnter.gRf_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRf_red.SetActive(false);
//                break;
//        }

//        //right back foot
//        switch (rb_enablenum)
//        {
//            case 0://no target color
//                FBS_MainApp.FBS_viewpresnter.gRb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_red.SetActive(false);
//                break;
//            case 1://green
//                FBS_MainApp.FBS_viewpresnter.gRb_green.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gRb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_red.SetActive(false);
//                break;
//            case 2://yellow
//                FBS_MainApp.FBS_viewpresnter.gRb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_yellow.SetActive(true);
//                FBS_MainApp.FBS_viewpresnter.gRb_red.SetActive(false);
//                break;
//            case 3://red
//                FBS_MainApp.FBS_viewpresnter.gRb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_red.SetActive(true);
//                break;
//            default:
//                FBS_MainApp.FBS_viewpresnter.gRb_green.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_yellow.SetActive(false);
//                FBS_MainApp.FBS_viewpresnter.gRb_red.SetActive(false);
//                break;
//        }

//        return true;
//    }
//    /// <summary>
//    /// Control the realtime pressure display
//    /// </summary>
//    /// <param name="Leftbar_Percent"></param>
//    /// <param name="Rightbar_Percent"></param>
//    /// <returns></returns>
//    public bool FootArea_RealtimePressure_Bardisplay_Fun(bool enableflag, float Leftbar_Percent, float Rightbar_Percent)
//    {
//        if (Leftbar_Percent > 1.0f)
//        {
//            Leftbar_Percent = 1.0f;
//        }
//        if (Rightbar_Percent > 1.0f)
//        {
//            Rightbar_Percent = 1.0f;
//        }
//        if (Leftbar_Percent < 0.0f)
//        {
//            Leftbar_Percent = 0.0f;
//        }
//        if (Rightbar_Percent < 0.0f)
//        {
//            Rightbar_Percent = 0.0f;
//        }

//        FBS_MainApp.FBS_viewpresnter.gPressureBar.SetActive(enableflag);
//        ////Debug.Log(FBS_MainApp.FBS_viewpresnter.iLeftPressureBar_Array.transform.localPosition.y);
//        FBS_MainApp.FBS_viewpresnter.iLeftPressureBar_Array.transform.localPosition = new Vector3(-630.0f, PressureArray_Position_Min + Leftbar_Percent * PressureArray_Position_Length, 0.0f);
//        FBS_MainApp.FBS_viewpresnter.iRightPressureBar_Array.transform.localPosition = new Vector3(630.0f, PressureArray_Position_Min + Rightbar_Percent * PressureArray_Position_Length, 0.0f);

//        //if (Leftbar_Percent == 0.0f)
//        //{
//        iLeftPressureBar_Array.sprite = sLeftPressureBar_Array_Black;
//        //}
//        //else if (Leftbar_Percent > 0.0f && Leftbar_Percent <= 1.0f / 3.0f)
//        //{
//        //    iLeftPressureBar_Array.sprite = sLeftPressureBar_Array_Green;
//        //}
//        //else if (Leftbar_Percent >= 1.0f / 3.0f && Leftbar_Percent <= 2.0f / 3.0f)
//        //{
//        //    iLeftPressureBar_Array.sprite = sLeftPressureBar_Array_Yellow;
//        //}
//        //else if (Leftbar_Percent >= 2.0f / 3.0f && Leftbar_Percent <= 1.0f)
//        //{
//        //    iLeftPressureBar_Array.sprite = sLeftPressureBar_Array_Red;
//        //}

//        //if (Rightbar_Percent == 0.0f)
//        //{
//        iRightPressureBar_Array.sprite = sRightPressureBar_Array_Black;
//        //}
//        //else if (Rightbar_Percent > 0.0f && Rightbar_Percent <= 1.0f / 3.0f)
//        //{
//        //    iRightPressureBar_Array.sprite = sRightPressureBar_Array_Green;
//        //}
//        //else if (Rightbar_Percent >= 1.0f / 3.0f && Rightbar_Percent <= 2.0f / 3.0f)
//        //{
//        //    iRightPressureBar_Array.sprite = sRightPressureBar_Array_Yellow;
//        //}
//        //else if (Rightbar_Percent >= 2.0f / 3.0f && Rightbar_Percent <= 1.0f)
//        //{
//        //    iRightPressureBar_Array.sprite = sRightPressureBar_Array_Red;
//        //}

//        return true;
//    }
//    /// <summary>
//    /// Fun to control the checkmark
//    /// </summary>
//    /// <param name="enablepecent"></param> (0~1.0f, 透明度从0 到100%)
//    /// <returns></returns>
//    public bool GamePanel_CheckMark_Fun(bool enableflag, float enablepecent, bool PityPic_Enableflag, bool ClockEnableFlag, int ClockNum)
//    {
//        FBS_MainApp.FBS_viewpresnter.gCheckMark.SetActive(enableflag);
//        Color CheckMarkColor = FBS_MainApp.FBS_viewpresnter.iCheckMark.color;
//        if (enablepecent >= 0.0f && enablepecent <= 1.0f)
//        {
//            CheckMarkColor.a = 1.0f * (1.0f - enablepecent);
//            FBS_MainApp.FBS_viewpresnter.iCheckMark.color = CheckMarkColor;
//        }
//        else
//        {
//            //Debug.Log("Parameter: enablepecent is abnormal! ");
//        }

//        if (PityPic_Enableflag == true)
//        {
//            //this.gPityPic.SetActive(true);
//            this.gPityPic.SetActive(false);
//        }
//        else
//        {
//            this.gPityPic.SetActive(false);
//        }
//        if (ClockEnableFlag == true)
//        {
//            this.gClockPic.SetActive(true);
//            switch (ClockNum)
//            {
//                case 0:
//                    iClockPic.sprite = ClockSourcePic_1;
//                    break;
//                case 1:
//                    iClockPic.sprite = ClockSourcePic_2;
//                    break;
//                case 2:
//                    iClockPic.sprite = ClockSourcePic_3;
//                    break;
//                case 3:
//                    iClockPic.sprite = ClockSourcePic_4;
//                    break;
//                case 4:
//                    iClockPic.sprite = ClockSourcePic_5;
//                    break;
//                case 5:
//                    iClockPic.sprite = ClockSourcePic_5;
//                    break;
//                default:
//                    iClockPic.sprite = ClockSourcePic_1;
//                    break;

//            }
//        }
//        else
//        {
//            this.gClockPic.SetActive(false);
//        }
//        return true;
//    }
//    /// <summary>
//    /// Fun to control the task panel
//    /// </summary>
//    /// <param name="finishedtasknum"></param>
//    /// <param name="totaltasknum"></param>
//    /// <returns></returns>
//    public bool GamePanel_TaskPanel_Fun(bool enableflag, int finishedtasknum, int totaltasknum)
//    {
//        // FBS_MainApp.FBS_viewpresnter.gTaskPanel.SetActive(enableflag);
//        FBS_MainApp.FBS_viewpresnter.tTaskPanel_Text.text = "Aufgabe:  " + finishedtasknum + " / " + totaltasknum;
//        return true;
//    }

//    public bool ConsolePanel_Fun(bool enableflag, string text)
//    {
//        FBS_MainApp.FBS_viewpresnter.gConsolePanel.SetActive(enableflag);
//        FBS_MainApp.FBS_viewpresnter.tConsolePanel_Text.text = text;
//        return true;
//    }

//}


///// <summary>
///// Partical class for the view elements in Result Panel
///// </summary>
//public partial class FBS_ViewPresenter : FBS_MainAppElement
//{
//    public GameObject Taskdetailspanel;
//    public GameObject TotaoResultpanel;


//    //Auswertung Apfelsspiel
//    public GameObject ErgebnisPanel;
//    public GameObject ReaktionsPanel;
//    public GameObject KoordinationsPanel;
//    public GameObject SpielergebnisPanel;

//    public Image Koordination_Pic1;
//    public Image Koordination_Pic2;
//    public Image Koordination_Pic3;
//    public Image Koordination_Pic4;
//    //Source images
//    public Sprite White_SourceImage;
//    public Sprite Grey_SourceImage;
//    public Sprite Black_SourceImage;

//    //--------methods-----------------------------------------------------------------------------------------------------
//    //public void ResultsPanel_Ergebnis_Function(Score.CommandData FBS_Resultdata)
//    //{
//    //    Image[] ErgebnisPanel_RectImages = ErgebnisPanel.GetComponentsInChildren<Image>();
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //lv 1
//    //    if (FBS_Resultdata.lVF_Ergebnis_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[2].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lVF_Ergebnis_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[2].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[2].sprite = Black_SourceImage;

//    //    }
//    //    //lv 2
//    //    if (FBS_Resultdata.lVF_Ergebnis_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[3].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lVF_Ergebnis_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[3].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[3].sprite = Black_SourceImage;

//    //    }
//    //    //lv 3
//    //    if (FBS_Resultdata.lVF_Ergebnis_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[4].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lVF_Ergebnis_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[4].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[4].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //lh 1
//    //    if (FBS_Resultdata.lHF_Ergebnis_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[5].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lHF_Ergebnis_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[5].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[5].sprite = Black_SourceImage;

//    //    }
//    //    //lh 2
//    //    if (FBS_Resultdata.lHF_Ergebnis_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[6].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lHF_Ergebnis_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[6].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[6].sprite = Black_SourceImage;

//    //    }
//    //    //lh 3
//    //    if (FBS_Resultdata.lHF_Ergebnis_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[7].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lHF_Ergebnis_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[7].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[7].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //rv 1
//    //    if (FBS_Resultdata.rVF_Ergebnis_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[9].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rVF_Ergebnis_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[9].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[9].sprite = Black_SourceImage;

//    //    }
//    //    //rv 2
//    //    if (FBS_Resultdata.rVF_Ergebnis_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[10].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rVF_Ergebnis_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[10].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[10].sprite = Black_SourceImage;

//    //    }
//    //    //rv 3
//    //    if (FBS_Resultdata.rVF_Ergebnis_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[11].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rVF_Ergebnis_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[11].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[11].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //rh 1
//    //    if (FBS_Resultdata.rHF_Ergebnis_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[12].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rHF_Ergebnis_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[12].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[12].sprite = Black_SourceImage;

//    //    }
//    //    //rh 2
//    //    if (FBS_Resultdata.rHF_Ergebnis_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[13].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rHF_Ergebnis_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[13].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[13].sprite = Black_SourceImage;

//    //    }
//    //    //rh 3
//    //    if (FBS_Resultdata.rHF_Ergebnis_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ErgebnisPanel_RectImages[14].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rHF_Ergebnis_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ErgebnisPanel_RectImages[14].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ErgebnisPanel_RectImages[14].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////








//    //    Image[] ReaktionPanel_RectImages = ReaktionsPanel.GetComponentsInChildren<Image>();
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //lv 1
//    //    if (FBS_Resultdata.lVF_Reaktion_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[2].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lVF_Reaktion_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[2].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[2].sprite = Black_SourceImage;

//    //    }
//    //    //lv 2
//    //    if (FBS_Resultdata.lVF_Reaktion_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[3].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lVF_Reaktion_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[3].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[3].sprite = Black_SourceImage;

//    //    }
//    //    //lv 3
//    //    if (FBS_Resultdata.lVF_Reaktion_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[4].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lVF_Reaktion_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[4].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[4].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //lh 1
//    //    if (FBS_Resultdata.lHF_Reaktion_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[5].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lHF_Reaktion_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[5].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[5].sprite = Black_SourceImage;

//    //    }
//    //    //lh 2
//    //    if (FBS_Resultdata.lHF_Reaktion_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[6].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lHF_Reaktion_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[6].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[6].sprite = Black_SourceImage;

//    //    }
//    //    //lh 3
//    //    if (FBS_Resultdata.lHF_Reaktion_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[7].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.lHF_Reaktion_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[7].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[7].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //rv 1
//    //    if (FBS_Resultdata.rVF_Reaktion_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[9].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rVF_Reaktion_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[9].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[9].sprite = Black_SourceImage;

//    //    }
//    //    //rv 2
//    //    if (FBS_Resultdata.rVF_Reaktion_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[10].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rVF_Reaktion_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[10].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[10].sprite = Black_SourceImage;

//    //    }
//    //    //rv 3
//    //    if (FBS_Resultdata.rVF_Reaktion_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[11].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rVF_Reaktion_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[11].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[11].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    ///////////////////////////////////////////////////////////////////////////
//    //    //rh 1
//    //    if (FBS_Resultdata.rHF_Reaktion_ResultStruct.bF1_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[12].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rHF_Reaktion_ResultStruct.bF1_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[12].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[12].sprite = Black_SourceImage;

//    //    }
//    //    //rh 2
//    //    if (FBS_Resultdata.rHF_Reaktion_ResultStruct.bF2_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[13].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rHF_Reaktion_ResultStruct.bF2_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[13].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[13].sprite = Black_SourceImage;

//    //    }
//    //    //rh 3
//    //    if (FBS_Resultdata.rHF_Reaktion_ResultStruct.bF3_Result > 0.7f)
//    //    {
//    //        ReaktionPanel_RectImages[14].sprite = White_SourceImage;

//    //    }
//    //    else if (FBS_Resultdata.rHF_Reaktion_ResultStruct.bF3_Result > 0.4f)
//    //    {
//    //        ReaktionPanel_RectImages[14].sprite = Grey_SourceImage;

//    //    }
//    //    else
//    //    {
//    //        ReaktionPanel_RectImages[14].sprite = Black_SourceImage;

//    //    }
//    //    ///////////////////////////////////////////////////////////////////////////



//    //    Text[] ErgebnisPanel_Text = ErgebnisPanel.GetComponentsInChildren<Text>(); //start from 1, contains a headline text
//    //    //lv
//    //    ErgebnisPanel_Text[1].text = FBS_Resultdata.lVF_Ergebnis_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.lVF_Ergebnis_ResultStruct.F1_Max.ToString();
//    //    ErgebnisPanel_Text[2].text = FBS_Resultdata.lVF_Ergebnis_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.lVF_Ergebnis_ResultStruct.F2_Max.ToString();
//    //    ErgebnisPanel_Text[3].text = FBS_Resultdata.lVF_Ergebnis_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.lVF_Ergebnis_ResultStruct.F3_Max.ToString();
//    //    //lh
//    //    ErgebnisPanel_Text[4].text = FBS_Resultdata.lHF_Ergebnis_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.lHF_Ergebnis_ResultStruct.F1_Max.ToString();
//    //    ErgebnisPanel_Text[5].text = FBS_Resultdata.lHF_Ergebnis_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.lHF_Ergebnis_ResultStruct.F2_Max.ToString();
//    //    ErgebnisPanel_Text[6].text = FBS_Resultdata.lHF_Ergebnis_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.lHF_Ergebnis_ResultStruct.F3_Max.ToString();

//    //    //rv
//    //    ErgebnisPanel_Text[7].text = FBS_Resultdata.rVF_Ergebnis_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.rVF_Ergebnis_ResultStruct.F1_Max.ToString();
//    //    ErgebnisPanel_Text[8].text = FBS_Resultdata.rVF_Ergebnis_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.rVF_Ergebnis_ResultStruct.F2_Max.ToString();
//    //    ErgebnisPanel_Text[9].text = FBS_Resultdata.rVF_Ergebnis_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.rVF_Ergebnis_ResultStruct.F3_Max.ToString();
//    //    //rh
//    //    ErgebnisPanel_Text[10].text = FBS_Resultdata.rHF_Ergebnis_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.rHF_Ergebnis_ResultStruct.F1_Max.ToString();
//    //    ErgebnisPanel_Text[11].text = FBS_Resultdata.rHF_Ergebnis_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.rHF_Ergebnis_ResultStruct.F2_Max.ToString();
//    //    ErgebnisPanel_Text[12].text = FBS_Resultdata.rHF_Ergebnis_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.rHF_Ergebnis_ResultStruct.F3_Max.ToString();

//    //    Text[] ReaktionPanel_Text = ReaktionsPanel.GetComponentsInChildren<Text>(); //start from 1, contains a headline text
//    //    //lv
//    //    ReaktionPanel_Text[1].text = FBS_Resultdata.lVF_Reaktion_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.lVF_Reaktion_ResultStruct.F1_Max.ToString();
//    //    ReaktionPanel_Text[2].text = FBS_Resultdata.lVF_Reaktion_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.lVF_Reaktion_ResultStruct.F2_Max.ToString();
//    //    ReaktionPanel_Text[3].text = FBS_Resultdata.lVF_Reaktion_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.lVF_Reaktion_ResultStruct.F3_Max.ToString();
//    //    //lh
//    //    ReaktionPanel_Text[4].text = FBS_Resultdata.lHF_Reaktion_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.lHF_Reaktion_ResultStruct.F1_Max.ToString();
//    //    ReaktionPanel_Text[5].text = FBS_Resultdata.lHF_Reaktion_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.lHF_Reaktion_ResultStruct.F2_Max.ToString();
//    //    ReaktionPanel_Text[6].text = FBS_Resultdata.lHF_Reaktion_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.lHF_Reaktion_ResultStruct.F3_Max.ToString();

//    //    //rv
//    //    ReaktionPanel_Text[7].text = FBS_Resultdata.rVF_Reaktion_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.rVF_Reaktion_ResultStruct.F1_Max.ToString();
//    //    ReaktionPanel_Text[8].text = FBS_Resultdata.rVF_Reaktion_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.rVF_Reaktion_ResultStruct.F2_Max.ToString();
//    //    ReaktionPanel_Text[9].text = FBS_Resultdata.rVF_Reaktion_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.rVF_Reaktion_ResultStruct.F3_Max.ToString();
//    //    //rh
//    //    ReaktionPanel_Text[10].text = FBS_Resultdata.rHF_Reaktion_ResultStruct.F1.ToString() + " / " + FBS_Resultdata.rHF_Reaktion_ResultStruct.F1_Max.ToString();
//    //    ReaktionPanel_Text[11].text = FBS_Resultdata.rHF_Reaktion_ResultStruct.F2.ToString() + " / " + FBS_Resultdata.rHF_Reaktion_ResultStruct.F2_Max.ToString();
//    //    ReaktionPanel_Text[12].text = FBS_Resultdata.rHF_Reaktion_ResultStruct.F3.ToString() + " / " + FBS_Resultdata.rHF_Reaktion_ResultStruct.F3_Max.ToString();



//    //    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//    //    if (FBS_Resultdata.Koordination_ResultStruct.rv_lv_Result > 0.7f)
//    //    {
//    //        Koordination_Pic1.sprite = White_SourceImage;
//    //    }
//    //    else if (FBS_Resultdata.Koordination_ResultStruct.rv_lv_Result > 0.4f)
//    //    {
//    //        Koordination_Pic1.sprite = Grey_SourceImage;
//    //    }
//    //    else
//    //    {
//    //        Koordination_Pic1.sprite = Black_SourceImage;
//    //    }

//    //    if (FBS_Resultdata.Koordination_ResultStruct.rh_lh_Result > 0.7f)
//    //    {
//    //        Koordination_Pic2.sprite = White_SourceImage;
//    //    }
//    //    else if (FBS_Resultdata.Koordination_ResultStruct.rh_lh_Result > 0.4f)
//    //    {
//    //        Koordination_Pic2.sprite = Grey_SourceImage;
//    //    }
//    //    else
//    //    {
//    //        Koordination_Pic2.sprite = Black_SourceImage;
//    //    }


//    //    if (FBS_Resultdata.Koordination_ResultStruct.rh_lv_Result > 0.7f)
//    //    {
//    //        Koordination_Pic3.sprite = White_SourceImage;
//    //    }
//    //    else if (FBS_Resultdata.Koordination_ResultStruct.rh_lv_Result > 0.4f)
//    //    {
//    //        Koordination_Pic3.sprite = Grey_SourceImage;
//    //    }
//    //    else
//    //    {
//    //        Koordination_Pic3.sprite = Black_SourceImage;
//    //    }


//    //    if (FBS_Resultdata.Koordination_ResultStruct.rv_lh_Result > 0.7f)
//    //    {
//    //        Koordination_Pic4.sprite = White_SourceImage;
//    //    }
//    //    else if (FBS_Resultdata.Koordination_ResultStruct.rv_lh_Result > 0.4f)
//    //    {
//    //        Koordination_Pic4.sprite = Grey_SourceImage;
//    //    }
//    //    else
//    //    {
//    //        Koordination_Pic4.sprite = Black_SourceImage;
//    //    }

//    //    Text[] KoordinationPanel_Text = KoordinationsPanel.GetComponentsInChildren<Text>(); //start from 1, contains a headline text
//    //    KoordinationPanel_Text[1].text = FBS_Resultdata.Koordination_ResultStruct.rv_lv.ToString() + " / " + FBS_Resultdata.Koordination_ResultStruct.rv_lv_Max.ToString();
//    //    KoordinationPanel_Text[2].text = FBS_Resultdata.Koordination_ResultStruct.rh_lh.ToString() + " / " + FBS_Resultdata.Koordination_ResultStruct.rh_lh_Max.ToString();
//    //    KoordinationPanel_Text[3].text = FBS_Resultdata.Koordination_ResultStruct.rh_lv.ToString() + " / " + FBS_Resultdata.Koordination_ResultStruct.rh_lv_Max.ToString();
//    //    KoordinationPanel_Text[4].text = FBS_Resultdata.Koordination_ResultStruct.rv_lh.ToString() + " / " + FBS_Resultdata.Koordination_ResultStruct.rv_lh_Max.ToString();


//    //    Image[] SpielergebnisPanel_Stars = SpielergebnisPanel.GetComponentsInChildren<Image>();
//    //    if (FBS_Resultdata.Score_Spielergebnis >= 29)
//    //    {
//    //        for (int i = 1; i < SpielergebnisPanel_Stars.Length; i++)
//    //        {
//    //            if (i < 6)
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(false);
//    //            }

//    //        }
//    //    }
//    //    else if (FBS_Resultdata.Score_Spielergebnis >= 19)
//    //    {
//    //        for (int i = 1; i < SpielergebnisPanel_Stars.Length; i++)
//    //        {
//    //            if (i < 5)
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(false);
//    //            }

//    //        }

//    //    }
//    //    else if (FBS_Resultdata.Score_Spielergebnis >= 9)
//    //    {
//    //        for (int i = 1; i < SpielergebnisPanel_Stars.Length; i++)
//    //        {
//    //            if (i < 4)
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(false);
//    //            }

//    //        }

//    //    }
//    //    else if (FBS_Resultdata.Score_Spielergebnis >= 6)
//    //    {

//    //        for (int i = 1; i < SpielergebnisPanel_Stars.Length; i++)
//    //        {
//    //            if (i < 3)
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(false);
//    //            }

//    //        }
//    //    }
//    //    else if (FBS_Resultdata.Score_Spielergebnis >= 3)
//    //    {

//    //        for (int i = 1; i < SpielergebnisPanel_Stars.Length; i++)
//    //        {
//    //            if (i < 2)
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(false);
//    //            }

//    //        }
//    //    }
//    //    else
//    //    {

//    //        for (int i = 1; i < SpielergebnisPanel_Stars.Length; i++)
//    //        {
//    //            if (i < 1)
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                SpielergebnisPanel_Stars[i].gameObject.SetActive(false);
//    //            }

//    //        }
//    //    }



//    //}

//    //public void ResultsPanel_Toggle_1_Select_Fun()
//    //{
//    //    Taskdetailspanel.SetActive(true);
//    //    TotaoResultpanel.SetActive(false);

//    //}

//    //public void ResultsPanel_Toggle_2_Select_Fun()
//    //{
//    //    Taskdetailspanel.SetActive(false);
//    //    TotaoResultpanel.SetActive(true);

//    //}

//}


///// <summary>
///// Partical class for the view elements in Task result panel
///// </summary>
//public partial class FBS_ViewPresenter : FBS_MainAppElement
//{
//    public Scrollbar Navigation_Scrollbar;
//    public GameObject NumPanel;
//    public GameObject ReactionPanel;
//    public GameObject MatchPanel;
//    public GameObject ReleasePanel;
//    public GameObject TotalPanel;
//    public Text ThresholdText;
//    private int Preview_Start_Mission_Num = 0;

//    public void Task_result_panel_Init()
//    {
//        Text[] NumPanelTexts = NumPanel.GetComponentsInChildren<Text>();
//        Toggle[] ReactionToggles = ReactionPanel.GetComponentsInChildren<Toggle>();
//        Toggle[] MatchToggles = MatchPanel.GetComponentsInChildren<Toggle>();
//        Toggle[] ReleaseToggles = ReleasePanel.GetComponentsInChildren<Toggle>();
//        Toggle[] TotalToggles = TotalPanel.GetComponentsInChildren<Toggle>();

//        if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count == 0 || FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List == null)
//        {


//        }
//        else
//        {
//            Navigation_Scrollbar.size = 10 <= FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count ? 10.0f / FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count : 1.0f;
//            Navigation_Scrollbar.value = 0;
//            //Navigation_Scrollbar.numberOfSteps = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count - 10 + 1;
//            if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count <= 10)
//            {
//                Preview_Start_Mission_Num = 0;
//            }
//            else
//            {
//                Preview_Start_Mission_Num = Convert.ToInt32((FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count - 10) * Navigation_Scrollbar.value);
//            }

//            for (int i = 0; i < 10; i++)
//            {
//                if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count >= 10)
//                {
//                    NumPanelTexts[i].text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Aufgabe.ToString();

//                    ReactionToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Reaction_Result;
//                    Text Togglelable1 = ReactionToggles[i].GetComponentInChildren<Text>();
//                    Togglelable1.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReactedTime.ToString("0.00");

//                    MatchToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Halten_Result;
//                    Text Togglelable2 = MatchToggles[i].GetComponentInChildren<Text>();
//                    Togglelable2.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_KeepTime.ToString("0.00");

//                    ReleaseToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Release_Result;
//                    Text Togglelable3 = ReleaseToggles[i].GetComponentInChildren<Text>();
//                    Togglelable3.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReleasedTime.ToString("0.00");

//                    TotalToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Result;
//                    Text Togglelable4 = TotalToggles[i].GetComponentInChildren<Text>();
//                    Togglelable4.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_totalScore.ToString("0.00");
//                }
//                else
//                {
//                    if (i < FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count)
//                    {
//                        NumPanelTexts[i].text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Aufgabe.ToString();

//                        ReactionToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Reaction_Result;
//                        Text Togglelable1 = ReactionToggles[i].GetComponentInChildren<Text>();
//                        Togglelable1.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReactedTime.ToString("0.00");

//                        MatchToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Halten_Result;
//                        Text Togglelable2 = MatchToggles[i].GetComponentInChildren<Text>();
//                        Togglelable2.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_KeepTime.ToString("0.00");

//                        ReleaseToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Release_Result;
//                        Text Togglelable3 = ReleaseToggles[i].GetComponentInChildren<Text>();
//                        Togglelable3.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReleasedTime.ToString("0.00");

//                        TotalToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Result;
//                        Text Togglelable4 = TotalToggles[i].GetComponentInChildren<Text>();
//                        Togglelable4.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_totalScore.ToString("0.00");
//                    }
//                    else
//                    {
//                        NumPanelTexts[i].text = "";

//                        ReactionToggles[i].isOn = false;
//                        Text Togglelable1 = ReactionToggles[i].GetComponentInChildren<Text>();
//                        Togglelable1.text = "";

//                        MatchToggles[i].isOn = false;
//                        Text Togglelable2 = MatchToggles[i].GetComponentInChildren<Text>();
//                        Togglelable2.text = "";

//                        ReleaseToggles[i].isOn = false;
//                        Text Togglelable3 = ReleaseToggles[i].GetComponentInChildren<Text>();
//                        Togglelable3.text = "";

//                        TotalToggles[i].isOn = false;
//                        Text Togglelable4 = TotalToggles[i].GetComponentInChildren<Text>();
//                        Togglelable4.text = "";
//                    }

//                }
//                Preview_Start_Mission_Num++;
//            }

//            ThresholdText.text = "Aufgaben sind " + FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count.ToString() + ". Thresholds: Reaktionszeit<3s, Haltenszeit>4s, Freitzungszeit<5s, TotalScore=0.4*Reaktion+0.5*Halten+0.1Freitzung, TotalScore>0.7 ";
//        }


//    }


//    public void Navigation_Scrollbar_Valuechange_Eventer()
//    {
//        if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count <= 10)
//        {
//            Preview_Start_Mission_Num = 0;
//        }
//        else
//        {
//            Preview_Start_Mission_Num = Convert.ToInt32((FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count - 10) * Navigation_Scrollbar.value);

//        }
//    }



//    public void Task_result_panel_Update()
//    {
//        //    Text[] NumPanelTexts = NumPanel.GetComponentsInChildren<Text>();
//        //    Image[] NumPanel_Images = NumPanel.GetComponentsInChildren<Image>();
//        //    Toggle[] ReactionToggles = ReactionPanel.GetComponentsInChildren<Toggle>();
//        //    Toggle[] MatchToggles = MatchPanel.GetComponentsInChildren<Toggle>();
//        //    Toggle[] ReleaseToggles = ReleasePanel.GetComponentsInChildren<Toggle>();
//        //    Toggle[] TotalToggles = TotalPanel.GetComponentsInChildren<Toggle>();

//        //    if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count == 0 || FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List == null)
//        //    {
//        //        for (int j = 0; j < 10; j++)
//        //        {
//        //            NumPanelTexts[j].text = "";
//        //            ReactionToggles[j].isOn = false;
//        //            Text Togglelable1 = ReactionToggles[j].GetComponentInChildren<Text>();
//        //            Togglelable1.text = "";

//        //            MatchToggles[j].isOn = false;
//        //            Text Togglelable2 = MatchToggles[j].GetComponentInChildren<Text>();
//        //            Togglelable2.text = "";

//        //            ReleaseToggles[j].isOn = false;
//        //            Text Togglelable3 = ReleaseToggles[j].GetComponentInChildren<Text>();
//        //            Togglelable3.text = "";

//        //            TotalToggles[j].isOn = false;
//        //            Text Togglelable4 = TotalToggles[j].GetComponentInChildren<Text>();
//        //            Togglelable4.text = "";
//        //        }
//        //        ThresholdText.text = "Aufgaben sind 0.  TotalScore=0.4*Reaktion+0.5*Halten+0.1Freitzung." + "\r\n";
//        //        ThresholdText.text += " Thresholds: Reaktionszeit<3s is true, Haltenszeit>4s is true, Freitzungszeit<5s is true,  TotalScore>0.7 is true." + "\r\n";

//        //    }
//        //    else
//        //    {
//        //        Navigation_Scrollbar.size = 10 <= FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count ? 10.0f / FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count : 1.0f;
//        //        //Navigation_Scrollbar.value = 0;
//        //        //Navigation_Scrollbar.numberOfSteps = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count - 10 + 1;
//        //        if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count <= 10)
//        //        {
//        //            Preview_Start_Mission_Num = 0;
//        //        }
//        //        else
//        //        {
//        //            Preview_Start_Mission_Num = Convert.ToInt32((FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count - 10) * Navigation_Scrollbar.value);
//        //        }

//        //        for (int i = 0; i < 10; i++)
//        //        {
//        //            if (FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count >= 10)
//        //            {
//        //                NumPanelTexts[i].text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Aufgabe.ToString();
//        //                ReactionToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Reaction_Result;
//        //                Text Togglelable1 = ReactionToggles[i].GetComponentInChildren<Text>();
//        //                Togglelable1.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReactedTime.ToString("0.00");

//        //                MatchToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Halten_Result;
//        //                Text Togglelable2 = MatchToggles[i].GetComponentInChildren<Text>();
//        //                Togglelable2.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_KeepTime.ToString("0.00");

//        //                ReleaseToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Release_Result;
//        //                Text Togglelable3 = ReleaseToggles[i].GetComponentInChildren<Text>();
//        //                Togglelable3.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReleasedTime.ToString("0.00");

//        //                TotalToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Result;
//        //                Text Togglelable4 = TotalToggles[i].GetComponentInChildren<Text>();
//        //                Togglelable4.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_totalScore.ToString("0.00");
//        //            }
//        //            else
//        //            {
//        //                if (i < FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count)
//        //                {
//        //                    NumPanelTexts[i].text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Aufgabe.ToString();

//        //                    ReactionToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Reaction_Result;
//        //                    Text Togglelable1 = ReactionToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable1.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReactedTime.ToString("0.00");

//        //                    MatchToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Halten_Result;
//        //                    Text Togglelable2 = MatchToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable2.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_KeepTime.ToString("0.00");

//        //                    ReleaseToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Release_Result;
//        //                    Text Togglelable3 = ReleaseToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable3.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_ReleasedTime.ToString("0.00");

//        //                    TotalToggles[i].isOn = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_bMission_Result;
//        //                    Text Togglelable4 = TotalToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable4.text = FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List[Preview_Start_Mission_Num].Score_Mission_totalScore.ToString("0.00");
//        //                }
//        //                else
//        //                {
//        //                    NumPanelTexts[i].text = "";

//        //                    ReactionToggles[i].isOn = false;
//        //                    Text Togglelable1 = ReactionToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable1.text = "";

//        //                    MatchToggles[i].isOn = false;
//        //                    Text Togglelable2 = MatchToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable2.text = "";

//        //                    ReleaseToggles[i].isOn = false;
//        //                    Text Togglelable3 = ReleaseToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable3.text = "";

//        //                    TotalToggles[i].isOn = false;
//        //                    Text Togglelable4 = TotalToggles[i].GetComponentInChildren<Text>();
//        //                    Togglelable4.text = "";
//        //                }

//        //            }
//        //            Preview_Start_Mission_Num++;
//        //        }

//        //        ThresholdText.text = "Aufgaben sind " + FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Count.ToString() + ".TotalScore=0.4*Reaktion+0.5*Halten+0.1Freitzung." + "\r\n";
//        //        ThresholdText.text += " Thresholds: Reaktionszeit<3s is true, Haltenszeit>4s is true, Freitzungszeit<5s is true,  TotalScore>0.7 is true." + "\r\n";
//        //    }


//    }

//}

