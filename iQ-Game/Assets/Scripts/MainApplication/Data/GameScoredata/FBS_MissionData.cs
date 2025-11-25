using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    /// <summary>
    /// declearation
    /// </summary>
    public partial class FBS_MissionData
    {
        public int Score_Aufgabe { set; get; }//task num
        public string Score_Type { set; get; } //"LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV"
        public bool Score_DoubleFeet_Flag { set; get; }
        public float Score_TrackedTime { set; get; }
        public float Score_TargetTime { set; get; }
        public float Score_ReleasedTime = 0.0f;
        public float Score_SkippedTime = 0.0f;
        public float ScoreTaskErrorTime = 0.0f;
        public float Score_MaxReleasingTime = 5.0f;
        public Command LeftFoot_Command { set; get; }
        public Command RightFoot_Command { set; get; }
        public int Score_LeftFoot_Level { set; get; }
        public int Score_RightFoot_Level { set; get; }
        public string Ergebnis { set; get; }//result
        public bool Score_SkipFlag = false;

        //time point parameters
        public float OutofMission_StartTime { set; get; }
        public float Score_Mission_ReactedTime { set; get; }
        public float Mission_ReactionStartsTime { set; get; }
        public float Score_Mission_KeepTime { set; get; }
        public float Score_Mission_SolvedTime { set; get; }
        public float Score_Mission_ReleasedTime { set; get; }

        public float Pnew_Reaktionszeit { set; get; }//reaction time
        public float Pnew_Bearbeitungszeit { set; get; }//processing time
        public float Pnew_Freisetzungszeit { set; get; }//releasing time

        public float Pnew_Reaktionsbewertung { set; get; }//reaction assessment
        public float Pnew_Praezisionsbewertung { set; get; }//precision assessment
        public float Pnew_Freisetzungsbewertung { set; get; }//release assessment

        public bool Pnew_ReaktionsErgebnis { set; get; }//reaction assessment
        public bool Pnew_Ergebnis { set; get; }//precision assessment
        public bool Pnew_KoordinationsErgebnis { set; get; }//release assessment

        private float Reaktion_InScore_Weights = 0.4f;
        private float Praezision_InScore_Weights = 0.5f;
        private float Freisetzung_InScore_Weights = 0.1f;

        private float Reaktion_InScore_Threshold = 0.5f;
        private float Ergebnis_InScore_Threshold = 0.5f;
        private float Koordination_InScore_Threshold = 0.5f;
        //public float Pnew_Reaktionsanstieg { set; get; }//reaction slope
        //public float Soll_Reaktionsanstieg { set; get; }//Ideal reaction slope which is calculated by the statistical human average reaction time
        //public float Pnew_Freisetzungsanstieg { set; get; }//release slope
        //public float Soll_Freisetzungsanstieg { set; get; }//Ideal release slope which is calculated by the statistical human average reaction time

        public double Pnew_Gesamtbewertung { set; get; }//total assessment

        //-----------------
        public bool Score_bMission_Reaction_Result { set; get; }
        public bool Score_bMission_Halten_Result { set; get; }
        public bool Score_bMission_Release_Result { set; get; }

        public float Score_Mission_totalScore { set; get; }
        public bool Score_bMission_Result { set; get; }

        private bool Reactionstarts_Flag = false;
        private float frame_value_save_timer = 0.0f;
        private float frame_value_save_interval = 0.1f;

        private List<double> leftFootInputPressureArrary;
        private List<double> rightFootInputPressureArrary;

        public double pressureStandardDiviation;
    }

    /// <summary>
    /// methods
    /// </summary>
    public partial class FBS_MissionData
    {
        public FBS_MissionData()
        {

        }
        public FBS_MissionData(int missionnum, string type, Command leftfootcommand, Command rightfootcommand, float taskDuration)
        {
            this.Score_Aufgabe = missionnum;
            this.Score_Type = type;
            this.LeftFoot_Command = leftfootcommand;
            this.RightFoot_Command = rightfootcommand;
            Score_LeftFoot_Level = this.LeftFoot_Command.ZielDruck;
            Score_RightFoot_Level = this.RightFoot_Command.ZielDruck;

            if (type == "LV" || type == "LH" || type == "RV" || type == "RH")
            {
                this.Score_DoubleFeet_Flag = false;
            }
            else
            {
                this.Score_DoubleFeet_Flag = true;
            }
            this.ScoreTaskErrorTime = 0.0f;
            this.Score_TargetTime = taskDuration;
            this.leftFootInputPressureArrary = new List<double>();
            this.rightFootInputPressureArrary = new List<double>();
            this.pressureStandardDiviation = -1.0f;
        }

        public FBS_MissionData(FbsFeetOrder providedOrder, float taskDuration)
        {
            this.Score_Aufgabe = providedOrder.TaskNum;
            this.Score_Type = providedOrder.provideOrderType();
            this.LeftFoot_Command = new Command();
            this.LeftFoot_Command.Command_Init(providedOrder.LeftFootOrder.provideFootRegionString(), providedOrder.LeftFootOrder.provideFootPressureInt(), providedOrder.LeftFootOrder.ZeroPreThreshold, providedOrder.LeftFootOrder.MaxPreThreshold, providedOrder.LeftFootOrder.MinPreThreshold);
            this.RightFoot_Command = new Command();
            this.RightFoot_Command.Command_Init(providedOrder.RightFootOrder.provideFootRegionString(), providedOrder.RightFootOrder.provideFootPressureInt(), providedOrder.RightFootOrder.ZeroPreThreshold, providedOrder.RightFootOrder.MaxPreThreshold, providedOrder.RightFootOrder.MinPreThreshold);
            Score_LeftFoot_Level = this.LeftFoot_Command.ZielDruck;
            Score_RightFoot_Level = this.RightFoot_Command.ZielDruck;

            if (this.Score_Type == "LV" || this.Score_Type == "LH" || this.Score_Type == "RV" || this.Score_Type == "RH")
            {
                this.Score_DoubleFeet_Flag = false;
            }
            else
            {
                this.Score_DoubleFeet_Flag = true;
            }
            this.ScoreTaskErrorTime = 0.0f;
            this.Score_TargetTime = taskDuration;
            this.leftFootInputPressureArrary = new List<double>();
            this.rightFootInputPressureArrary = new List<double>();
            this.pressureStandardDiviation = -1.0f;
        }


        /**********Reaction*****************************************************************************************************************************/
        public void FBS_MissionData_Reaction_Init(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            this.OutofMission_StartTime = frame;
            frame_value_save_timer = 0.0f;
            this.ScoreTaskErrorTime = 0.0f;

        }
        public void FBS_MissionData_Reaction_Update(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            if (FBS_missiondata.LeftFoot_Command.Fussbereiche == "LV")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.LeftFront_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.LeftFoot_Command.Command_Reaction_Checking_Updating(Inputdata.LeftFront_InputValue, frame);
            }
            else if (FBS_missiondata.LeftFoot_Command.Fussbereiche == "LH")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.LeftBack_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.LeftFoot_Command.Command_Reaction_Checking_Updating(Inputdata.LeftBack_InputValue, frame);
            }
            if (FBS_missiondata.RightFoot_Command.Fussbereiche == "RV")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.RightFront_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.RightFoot_Command.Command_Reaction_Checking_Updating(Inputdata.RightFront_InputValue, frame);
            }
            else if (FBS_missiondata.RightFoot_Command.Fussbereiche == "RH")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.RightBack_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.RightFoot_Command.Command_Reaction_Checking_Updating(Inputdata.RightBack_InputValue, frame);
            }

            this.Score_Mission_ReactedTime += Time.deltaTime;
        }

        public void FBS_MissionData_ReactionStarts(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            if (this.Reactionstarts_Flag == false)
            {
                this.Mission_ReactionStartsTime = frame - this.OutofMission_StartTime;
                //Debug.Log("Mission_ReactionStartsTime" + this.Mission_ReactionStartsTime.ToString());
                this.Reactionstarts_Flag = true;
            }
        }

        public void FBS_MissionData_Reaction_End(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            this.Score_Mission_ReactedTime = frame - this.OutofMission_StartTime;
            //Debug.Log("Mission_ReactedTime" + this.Score_Mission_ReactedTime.ToString());
        }
        /**********Execution*****************************************************************************************************************************/
        public void FBS_MissionData_Execution_Update(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            if (FBS_missiondata.LeftFoot_Command.Fussbereiche == "LV")
            {
                //save the input value in the related foot areas´ pressure value record list
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.LeftFront_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                //check the errors of input value, if wrong, save as error zone
                if (!FBS_missiondata.LeftFoot_Command.Command_Execution_Interruption_Checking_Updating(Inputdata.LeftFront_InputValue))
                {
                    // error 
                    this.ScoreTaskErrorTime += Time.deltaTime;
                }

                leftFootInputPressureArrary.Add(Inputdata.LeftFront_InputValue);
            }
            else if (FBS_missiondata.LeftFoot_Command.Fussbereiche == "LH")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.LeftBack_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                if (!FBS_missiondata.LeftFoot_Command.Command_Execution_Interruption_Checking_Updating(Inputdata.LeftBack_InputValue))
                {
                    // error 
                    this.ScoreTaskErrorTime += Time.deltaTime;
                }

                leftFootInputPressureArrary.Add(Inputdata.LeftBack_InputValue);
            }
            if (FBS_missiondata.RightFoot_Command.Fussbereiche == "RV")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.RightFront_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                if (!FBS_missiondata.RightFoot_Command.Command_Execution_Interruption_Checking_Updating(Inputdata.RightFront_InputValue))
                {
                    // error 
                    this.ScoreTaskErrorTime += Time.deltaTime;
                }
                rightFootInputPressureArrary.Add(Inputdata.RightFront_InputValue);
            }
            else if (FBS_missiondata.RightFoot_Command.Fussbereiche == "RH")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.RightBack_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                if (!FBS_missiondata.RightFoot_Command.Command_Execution_Interruption_Checking_Updating(Inputdata.RightBack_InputValue))
                {
                    // error 
                    this.ScoreTaskErrorTime += Time.deltaTime;
                }
                rightFootInputPressureArrary.Add(Inputdata.RightBack_InputValue);
            }
        }
        public void FBS_MissionData_Execution_End(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            this.Score_Mission_SolvedTime = frame - this.OutofMission_StartTime;

            double leftFootStandardDiviation = CalculateStdDev(leftFootInputPressureArrary);
            double rightFootStandardDiviation = CalculateStdDev(rightFootInputPressureArrary);
            if (leftFootInputPressureArrary.Count > 0 && rightFootInputPressureArrary.Count > 0)
            {
                this.pressureStandardDiviation = 0.5f * (leftFootStandardDiviation + rightFootStandardDiviation);
            }
            else if (leftFootInputPressureArrary.Count > 0)
            {
                this.pressureStandardDiviation = leftFootStandardDiviation;
            }
            else if (rightFootInputPressureArrary.Count > 0)
            {
                this.pressureStandardDiviation = rightFootStandardDiviation;
            }
            else
            {
                this.pressureStandardDiviation = -1.0f;
            }
        }
        /**********Release*****************************************************************************************************************************/
        public void FBS_MissionData_Release_Update(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            if (FBS_missiondata.LeftFoot_Command.Fussbereiche == "LV")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    frame_value_save_timer = 0.0f;
                    FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.LeftFront_InputValue));
                }
                FBS_missiondata.LeftFoot_Command.Command_Release_Checking_Updating(Inputdata.LeftFront_InputValue, frame);
            }
            else if (FBS_missiondata.LeftFoot_Command.Fussbereiche == "LH")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.LeftFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.LeftBack_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.LeftFoot_Command.Command_Release_Checking_Updating(Inputdata.LeftBack_InputValue, frame);
            }
            if (FBS_missiondata.RightFoot_Command.Fussbereiche == "RV")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.RightFront_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.RightFoot_Command.Command_Release_Checking_Updating(Inputdata.RightFront_InputValue, frame);
            }
            else if (FBS_missiondata.RightFoot_Command.Fussbereiche == "RH")
            {
                if (frame_value_save_timer < frame_value_save_interval)
                {
                    frame_value_save_timer += Time.deltaTime;
                }
                else
                {
                    FBS_missiondata.RightFoot_Command.GetSList_PressureValue_List.Add(new Vector2(frame - this.OutofMission_StartTime, Inputdata.RightBack_InputValue));
                    frame_value_save_timer = 0.0f;
                }
                FBS_missiondata.RightFoot_Command.Command_Release_Checking_Updating(Inputdata.RightBack_InputValue, frame);
            }
        }
        public void FBS_MissionData_Release_End(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            this.Score_Mission_ReleasedTime = frame - this.OutofMission_StartTime - this.Score_TargetTime;
        }

        public void FBS_MissionData_Skip_Fun()
        {
            this.Score_Mission_ReactedTime = 0.0f;
            this.Score_Mission_SolvedTime = 0.0f;
            this.Score_Mission_ReleasedTime = 0.0f;
            this.Score_SkipFlag = true;

        }

        /**********End calculation*****************************************************************************************************************************/
        public void FBS_MissionData_End_Calculation(float frame, FootAreasInputData Inputdata, Score.FBS_MissionData FBS_missiondata)
        {
            if (this.Score_SkipFlag == true)
            {
                this.Pnew_Reaktionszeit = this.Score_Mission_ReactedTime;
                this.Pnew_Bearbeitungszeit = this.Score_Mission_SolvedTime;
                this.Pnew_Freisetzungszeit = this.Score_Mission_ReleasedTime;
                this.Pnew_Reaktionsbewertung = 0.0f;
                this.Pnew_Praezisionsbewertung = 0.0f;
                this.Pnew_Freisetzungsbewertung = 0.0f;
                this.Pnew_Gesamtbewertung = 0.0f;
                this.Pnew_Ergebnis = false;
                this.Pnew_ReaktionsErgebnis = false;
                this.Pnew_KoordinationsErgebnis = false;
                //____________________________________________
                this.Score_bMission_Reaction_Result = false;
                this.Score_bMission_Halten_Result = false;
                this.Score_bMission_Release_Result = false;
                this.Score_bMission_Result = false;
            }
            else
            {
                //public float Pnew_Reaktionszeit { set; get; }//reaction time
                this.Pnew_Reaktionszeit = this.Score_Mission_ReactedTime;
                //public float Pnew_Bearbeitungszeit { set; get; }//processing time
                this.Pnew_Bearbeitungszeit = this.Score_Mission_SolvedTime;
                //public float Pnew_Freisetzungszeit { set; get; }//releasing time
                this.Pnew_Freisetzungszeit = this.Score_Mission_ReleasedTime;

                this.Score_Mission_KeepTime = this.Score_TargetTime - ScoreTaskErrorTime;
                //public double Pnew_Reaktionsbewertung { set; get; }//reaction assessment
                //public double Pnew_Praezisionsbewertung { set; get; }//precision assessment
                //public double Pnew_Freisetzungsbewertung { set; get; }//release assessment
                if (this.Score_DoubleFeet_Flag == true)
                {
                    this.LeftFoot_Command.Command_Score_Calculation();
                    this.RightFoot_Command.Command_Score_Calculation();
                    this.Pnew_Reaktionsbewertung = (this.LeftFoot_Command.Reaction_Score + this.RightFoot_Command.Reaction_Score) / 2.0f;
                    this.Pnew_Praezisionsbewertung = (this.LeftFoot_Command.Error_Score + this.RightFoot_Command.Error_Score) / 2.0f;
                    this.Pnew_Freisetzungsbewertung = (this.LeftFoot_Command.Release_Score + this.RightFoot_Command.Release_Score) / 2.0f;

                    //____________________________________________
                    //this.Score_Mission_KeepTime = this.Score_TargetTime - (this.LeftFoot_Command.Onefoot_Errortime + this.RightFoot_Command.Onefoot_Errortime) / 2.0f;
                }
                else
                {
                    if (this.Score_Type == "LV" || this.Score_Type == "LH")
                    {
                        this.LeftFoot_Command.Command_Score_Calculation();
                        this.Pnew_Reaktionsbewertung = this.LeftFoot_Command.Reaction_Score;
                        this.Pnew_Praezisionsbewertung = this.LeftFoot_Command.Error_Score;
                        this.Pnew_Freisetzungsbewertung = this.LeftFoot_Command.Release_Score;
                        //____________________________________________
                        //this.Score_Mission_KeepTime = this.Score_TargetTime - this.LeftFoot_Command.Onefoot_Errortime;
                    }
                    else if (this.Score_Type == "RV" || this.Score_Type == "RH")
                    {
                        this.RightFoot_Command.Command_Score_Calculation();
                        this.Pnew_Reaktionsbewertung = this.RightFoot_Command.Reaction_Score;
                        this.Pnew_Praezisionsbewertung = this.RightFoot_Command.Error_Score;
                        this.Pnew_Freisetzungsbewertung = this.RightFoot_Command.Release_Score;
                        //____________________________________________
                        //this.Score_Mission_KeepTime = this.Score_TargetTime - this.RightFoot_Command.Onefoot_Errortime;
                    }

                }

                this.Score_bMission_Reaction_Result = this.Score_Mission_ReactedTime < 5.0f ? true : false;
                this.Score_bMission_Halten_Result = this.Score_Mission_KeepTime > 2.5f ? true : false;
                this.Score_bMission_Release_Result = this.Score_ReleasedTime < 5.0f ? true : false;
                this.Score_bMission_Result = this.Score_bMission_Reaction_Result && this.Score_bMission_Halten_Result;


                this.Pnew_Gesamtbewertung = this.Reaktion_InScore_Weights * this.Pnew_Reaktionsbewertung + this.Praezision_InScore_Weights * this.Pnew_Praezisionsbewertung + this.Freisetzung_InScore_Weights * this.Pnew_Freisetzungsbewertung;
                //public bool Pnew_ReaktionsErgebnis { set; get; }//reaction assessment
                //public bool Pnew_Ergebnis { set; get; }//precision assessment
                //public bool Pnew_KoordinationsErgebnis { set; get; }//release assessment

                this.Pnew_Ergebnis = this.Pnew_Gesamtbewertung > Ergebnis_InScore_Threshold ? true : false;
                this.Pnew_ReaktionsErgebnis = this.Pnew_Reaktionsbewertung > Reaktion_InScore_Threshold ? true : false;
                if (this.Score_DoubleFeet_Flag == true)
                {
                    this.Pnew_KoordinationsErgebnis = this.Pnew_Gesamtbewertung > Koordination_InScore_Threshold ? true : false;
                }
                else
                {
                    this.Pnew_KoordinationsErgebnis = false;
                }
            }




            //switch (this.Type)//"LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV"
            //{
            //    case "LV":
            //        break;
            //    case "LH":
            //        break;
            //    case "RV":
            //        break;
            //    case "RH":
            //        break;
            //    case "LV_RV":
            //        break;
            //    case "LH_RH":
            //        break;
            //    case "LV_RH":
            //        break;
            //    case "LH_RV":
            //        break;
            //    default: break;
            //}




        }

        private double CalculateStdDev(List<double> values)
        {
            double avg = 0;
            double sum = 0;
            double dev = 0;
            double ret = 0;
            if (values.Count > 0)
            {
                foreach (double value in values)
                {
                    sum += value;
                }
                avg = sum / values.Count;
                foreach (double value in values)
                {
                    dev += (value - avg) * (value - avg);
                }
                ret = Mathf.Sqrt((float)(dev / values.Count));
            }
            return ret;
        }
    }


    public class Command
    {
        public string Fussbereiche { set; get; } //LV;LH;RV;RH
        public int ZielDruck { set; get; }   //Grün,Gelb,Rot
        public float Null_Druck { set; get; }
        public float Ideal_Max_Druck { set; get; }
        public float Ideal_Min_Druck { set; get; }
        public string Geforderter_Druckpegel { set; get; }//demanded pressure level

        public List<Vector2> GetSList_PressureValue_List = new List<Vector2>();


        public float Target_Zone_Size { set; get; }
        public float Reaction_Zone_Size { set; get; }
        public float Error_Zone_Size { set; get; }
        public float Release_Zone_Size { set; get; }

        public float Onefoot_ReactionTime { set; get; }
        public float Onefoot_Errortime { set; get; }
        public float Onefoot_ReleaseTime { set; get; }
        public bool Onefoot_Reacted_flag { set; get; }
        public bool Onefoot_Released_flag { set; get; }

        public float Reaction_Score { set; get; }
        public float Error_Score { set; get; }
        public float Release_Score { set; get; }






        public void Command_Init(string footarea, int pressurelevel, float NullinputPressure, float idealmaxpressure, float idealminpressure)
        {
            this.Fussbereiche = footarea;
            this.ZielDruck = pressurelevel;
            this.Null_Druck = NullinputPressure;
            this.Ideal_Max_Druck = idealmaxpressure;
            this.Ideal_Min_Druck = idealminpressure;
            switch (this.ZielDruck)
            {
                case 1:
                    this.Geforderter_Druckpegel = "grün";
                    break;
                case 2:
                    this.Geforderter_Druckpegel = "gelb";
                    break;
                case 3:
                    this.Geforderter_Druckpegel = "rot";
                    break;
                default:
                    break;
            }

            this.Target_Zone_Size = (this.Ideal_Min_Druck - 0.0f) * 5.0f;
            this.Reaction_Zone_Size = 0.0f;
            this.Error_Zone_Size = 0.0f;
            this.Release_Zone_Size = 0.0f;

            this.Onefoot_ReactionTime = 0.0f;
            this.Onefoot_ReleaseTime = 0.0f;
            this.Onefoot_Reacted_flag = false;
            this.Onefoot_Released_flag = false;

            this.Reaction_Score = 0.0f;
            this.Error_Score = 0.0f;
            this.Release_Score = 0.0f;
            this.Onefoot_Errortime = 0.0f;


        }

        public void Command_Reaction_Checking_Updating(float InputValue, float frametime)
        {
            if (this.Onefoot_Reacted_flag == false)
            {
                if (InputValue >= this.Ideal_Min_Druck && InputValue <= this.Ideal_Max_Druck)
                {
                    //this.Onefoot_ReactionTime = frametime;
                    this.Onefoot_Reacted_flag = true;
                }
                else
                {
                    //keep waiting
                    this.Reaction_Zone_Size += (this.Ideal_Min_Druck - InputValue) * Time.deltaTime;
                    this.Onefoot_ReactionTime += Time.deltaTime;
                }
            }


        }

        public bool Command_Execution_Interruption_Checking_Updating(float InputValue)
        {
            if (InputValue >= this.Ideal_Min_Druck && InputValue <= this.Ideal_Max_Druck)
            {
                //no interruption
                return true;
            }
            else if (InputValue < this.Ideal_Min_Druck)
            {
                this.Error_Zone_Size += (this.Ideal_Min_Druck - InputValue) * Time.deltaTime;
                this.Onefoot_Errortime += Time.deltaTime;
                return false;
            }
            else if (InputValue > this.Ideal_Max_Druck)
            {
                this.Error_Zone_Size += (InputValue - this.Ideal_Max_Druck) * Time.deltaTime;
                this.Onefoot_Errortime += Time.deltaTime;
                return false;
            }
            else
            {
                return false;
            }
        }

        public void Command_Release_Checking_Updating(float InputValue, float frametime)
        {
            if (this.Onefoot_Released_flag == false)
            {
                if (InputValue >= this.Null_Druck)
                {
                    //still needs releasing
                    this.Release_Zone_Size += (InputValue - this.Null_Druck) * Time.deltaTime;
                }
                else
                {
                    //release finishes
                    this.Onefoot_ReleaseTime = frametime;
                    this.Onefoot_Released_flag = true;
                }
            }
        }

        public void Command_Score_Calculation()
        {
            this.Reaction_Score = (1.0f - this.Reaction_Zone_Size / this.Target_Zone_Size) <= 0.0f ? 0.0f : (1.0f - this.Reaction_Zone_Size / this.Target_Zone_Size);
            this.Error_Score = (1.0f - this.Error_Zone_Size / this.Target_Zone_Size) <= 0.0f ? 0.0f : (1.0f - this.Error_Zone_Size / this.Target_Zone_Size);
            this.Release_Score = (1.0f - this.Release_Zone_Size / this.Target_Zone_Size) <= 0.0f ? 0.0f : (1.0f - this.Release_Zone_Size / this.Target_Zone_Size);

        }
    }
}