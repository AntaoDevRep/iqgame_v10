using System;
using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    public class CommandMissionData
    {
        //-----first part of new parameters added on 16.08.2016, which will be written into CSV table
        public int Pnew_Aufgabe { set; get; }//task
        public string Pnew_Fussbereiche { set; get; }//related foot area
        public string Pnew_Ergebnis { set; get; }//result
        public string Pnew_Geforderter_Druckpegel { set; get; }//demanded pressure level

        public float Pnew_Reaktionszeit { set; get; }//reaction time
        public double Pnew_Reaktionsbewertung { set; get; }//reaction assessment
        public float Pnew_Reaktionsanstieg { set; get; }//reaction slope
        public float Soll_Reaktionsanstieg { set; get; }//Ideal reaction slope which is calculated by the statistical human average reaction time

        public float Pnew_Bearbeitungszeit { set; get; }//processing time
        public double Pnew_Praezisionsbewertung { set; get; }//precision assessment

        public float Pnew_Freisetzungszeit { set; get; }//releasing time
        public double Pnew_Freisetzungsbewertung { set; get; }//release assessment
        public float Pnew_Freisetzungsanstieg { set; get; }//release slope
        public float Soll_Freisetzungsanstieg { set; get; }//Ideal release slope which is calculated by the statistical human average reaction time

        public double Pnew_Gesamtbewertung { set; get; }//total assessment
        //------second part of new parameters added on 16.08.2016, which only are used to calculate the above parameters
        public float MissionStartTime = PublicConstance.Float_Null;//record the start time of every mission
        public Vector2 MissionReactedTime = new Vector2(0, 0); //time vector (framenumber,timepiont )
        public Vector2 MissionSolvedTime = new Vector2(0, 0);
        public Vector2 MissionReleasedTime = new Vector2(0, 0);
        public Vector2 MissionFinishedTime = new Vector2(0, 0);
        public double PTI_Reaction1 = PublicConstance.Float_Null;//deviation in reaction phase
        public double PTI_Processing1 = PublicConstance.Float_Null;//deviation in processing phase
        public double PTI_Release1 = PublicConstance.Float_Null;//deviation in releasing phase
        public double PTI_Reaction2 = PublicConstance.Float_Null;//deviation in reaction phase
        public double PTI_Processing2 = PublicConstance.Float_Null;//deviation in processing phase
        public double PTI_Release2 = PublicConstance.Float_Null;//deviation in releasing phase
        public double Mission_Max_Pressure = PublicConstance.Float_Null;
        public double Mission_Min_Pressure = PublicConstance.Float_Null;
        public List<Vector3> MissionInputList = new List<Vector3>();//(frametime, pressure1, pressure2)
                                                                    //release null pressure threshold
        public double Null_pressure_threshold1 = PublicConstance.Float_Null;
        public double Null_pressure_threshold2 = PublicConstance.Float_Null;
        public double MissionSolved_InputPressure1 = PublicConstance.Float_Null;
        public double MissionSolved_InputPressure2 = PublicConstance.Float_Null;
        /**************new parameters added on 16.08.2016*********************************************************************/

        //Spielphase parameters
        public int Ph_SingalNum { set; get; }
        public int Ph_Type { set; get; }
        public bool Ph_Type_DoppleFlag { set; get; }
        public float Ph_Ruhephase { set; get; }
        public float Ph_GetOrder { set; get; }
        public float Ph_Reaktionzeit { set; get; }
        public float Ph_MatchOrder { set; get; } //start time point
        public float Ph_Bearbeitungszeit { set; get; } //excution time peroid
        public float Ph_SloveOrder { set; get; } //end time point
        public float Ph_Match { set; get; } //required time period
        public float Ph_MissmatchÜberschreiten1 { set; get; }
        public float Ph_MissmatchUnterschreiten1 { set; get; }
        public float Ph_MissmatchÜberschreiten2 { set; get; }
        public float Ph_MissmatchUnterschreiten2 { set; get; }


        //Reaktionsteit
        public int Rz_SingalNum { set; get; }
        public float Rz_Linksvorne { set; get; }
        public float Rz_Linkshinten { set; get; }
        public float Rz_Rechtsvorne { set; get; }
        public float Rz_Rechtshinten { set; get; }
        public float Rz_Linksvorne_Rechtshinten { set; get; }
        public float Rz_Linkshinten_Rechtsvorne { set; get; }
        public float Rz_Linksvorne_Rechtsvorne { set; get; }
        public float Rz_Linkshinten_Rechtshinten { set; get; }
        public float Rz_LinkenFuss { set; get; }
        public float Rz_RechtsFuss { set; get; }

        //Ergebnis
        public int Er_SingalNum { set; get; }
        public int Er_Linksvorne { set; get; }
        public int Er_Linkshinten { set; get; }
        public int Er_Rechtsvorne { set; get; }
        public int Er_Rechtshinten { set; get; }
        public int Er_Linksvorne_Rechtshinten { set; get; }
        public int Er_Linkshinten_Rechtsvorne { set; get; }
        public int Er_Linksvorne_Rechtsvorne { set; get; }
        public int Er_Linkshinten_Rechtshinten { set; get; }
        public int Er_LinkenFuss { set; get; }
        public int Er_RechtsFuss { set; get; }

        //other parameters
        private const float PressureLevelDuration = 1366.0f;
        private const float Float_One = 1.0f;
        private const float Float_Hundert = 100.0f;
        public int Required_Pressure_Level = PublicConstance.Int_Null;
        public float ReqiuredTime = PublicConstance.Float_Null;
        public float TrackedTime = PublicConstance.Float_Null;
        public float Duration = PublicConstance.Float_Null;
        public float Time_frame0 = PublicConstance.Float_Null; //the time user see the order
        public float Time_frameS = PublicConstance.Float_Null; //the time user reacts the order
        public float Time_frameT = PublicConstance.Float_Null; //the time user is solving the order (update)
        public float Time_frameE = PublicConstance.Float_Null; //the time user solves the order
        public float Time_Reaction = PublicConstance.Float_Null;
        public int Interruption_Num = PublicConstance.Int_Null;
        private bool Interuption_NumSavedflag = false;


        public double Pressure_1_frame0 = PublicConstance.Float_Null;
        public double Pressure_2_frame0 = PublicConstance.Float_Null;

        public double Pressure_1_frameS = PublicConstance.Float_Null;
        public double Pressure_2_frameS = PublicConstance.Float_Null;

        public double Slope_1_Reaction = PublicConstance.Float_Null;
        public double Slope_2_Reaction = PublicConstance.Float_Null;

        public double PressureTime_Integral_1 = PublicConstance.Float_Null;
        public double PressureTime_Integral_2 = PublicConstance.Float_Null;

        private float S_GoalArea = PublicConstance.Float_Null;
        private float S_UnGoalArea = PublicConstance.Float_Null;

        public int Score = PublicConstance.Int_Null;
        public List<bool> StarScore_List = new List<bool>();
        public int CommandReaction_Starscore = PublicConstance.Int_Null;
        public int CommandExecution_Starscore = PublicConstance.Int_Null;
        public int CommandRelease_Starscore = PublicConstance.Int_Null;

        public List<double> InCommand_PressureValueList1 = new List<double>();
        public List<double> InCommand_PressureValueList2 = new List<double>();
        public List<float> InCommand_TimeFrameList = new List<float>();

        //flag for perfect release after finishing the task
        public bool Perfect_Release_Flag = false; //if user uses less than 5 s to release then is True, if not, then its False
        public float Release_Consumed_Time = PublicConstance.Float_Null;//the time user consumed to release
        public float Release_End_Time = PublicConstance.Float_Null;//the time point when user finish the releasing.

        //frame parameter
        public int MatchOrderFrameNum = PublicConstance.Int_Null;
        public int SolveOrderFrameNum = PublicConstance.Int_Null;
        public int ReleasedFrameNum = PublicConstance.Int_Null;




        public CommandMissionData(int missionnum, int type, int pressurelevel, float requiredtime, double NullinputPressure1, double NullinputPressure2)
        {
            this.Ph_SingalNum = missionnum;
            this.Er_SingalNum = missionnum;
            this.Rz_SingalNum = missionnum;
            this.Ph_Type = type;
            this.Required_Pressure_Level = pressurelevel;
            this.ReqiuredTime = requiredtime;
            this.Ph_Ruhephase = 5.0f;
            if (this.Ph_Type > 0 && this.Ph_Type < 5)
            {
                this.Ph_Type_DoppleFlag = false;
            }
            else if (this.Ph_Type > 4 && this.Ph_Type < 11)
            {
                this.Ph_Type_DoppleFlag = true;
            }
            this.Ph_MissmatchÜberschreiten1 = PublicConstance.Float_Null;
            this.Ph_MissmatchUnterschreiten1 = PublicConstance.Float_Null;
            this.Ph_MissmatchÜberschreiten2 = PublicConstance.Float_Null;
            this.Ph_MissmatchUnterschreiten2 = PublicConstance.Float_Null;
            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.Pnew_Aufgabe = missionnum;
            switch (type)
            {
                case 1:
                    this.Pnew_Fussbereiche = "Lv";
                    break;
                case 2:
                    this.Pnew_Fussbereiche = "Lh";
                    break;
                case 3:
                    this.Pnew_Fussbereiche = "Rv";
                    break;
                case 4:
                    this.Pnew_Fussbereiche = "Rh";
                    break;
                case 5:
                    this.Pnew_Fussbereiche = "Lv+Rv";
                    break;
                case 6:
                    this.Pnew_Fussbereiche = "Lh+Rh";
                    break;
                case 7:
                    this.Pnew_Fussbereiche = "Lv+Rh";
                    break;
                case 8:
                    this.Pnew_Fussbereiche = "Lh+Rv";
                    break;
                case 9:
                    this.Pnew_Fussbereiche = "Lv+Lh";
                    break;
                case 10:
                    this.Pnew_Fussbereiche = "Rv+Rh";
                    break;
                default: break;
            }
            switch (pressurelevel)
            {
                case 1:
                    this.Pnew_Geforderter_Druckpegel = "Grün";
                    this.Mission_Max_Pressure = PublicConstance.Pre_Level1;
                    this.Mission_Min_Pressure = PublicConstance.Pre_Level0;
                    break;
                case 2:
                    this.Pnew_Geforderter_Druckpegel = "Gelb";
                    this.Mission_Max_Pressure = PublicConstance.Pre_Level2;
                    this.Mission_Min_Pressure = PublicConstance.Pre_Level1;
                    break;
                case 3:
                    this.Pnew_Geforderter_Druckpegel = "Blau";
                    this.Mission_Max_Pressure = PublicConstance.Pre_Level3;
                    this.Mission_Min_Pressure = PublicConstance.Pre_Level2;
                    break;
                default:
                    break;
            }

            this.Null_pressure_threshold1 = NullinputPressure1;
            this.Null_pressure_threshold2 = NullinputPressure2;

            /*********************Added new parameter calculating 16.08.2016 **************************/
        }
        public void CommandMissionData_ReactionInit(float T_f0, double P1_f0, double P2_f0, Balance FirstBalance)
        {
            this.Time_frame0 = T_f0;
            this.InCommand_TimeFrameList.Add(T_f0);

            if (this.Ph_Type_DoppleFlag == true)
            {
                this.Pressure_1_frame0 = P1_f0;
                this.Pressure_2_frame0 = P2_f0;
                this.InCommand_PressureValueList1.Add(P1_f0);
                this.InCommand_PressureValueList2.Add(P2_f0);
            }
            else
            {
                this.Pressure_1_frame0 = P1_f0;
                this.Pressure_2_frame0 = PublicConstance.Float_Null;
                this.InCommand_PressureValueList1.Add(P1_f0);
            }
            this.Ph_GetOrder = this.Time_frame0;

            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.MissionStartTime = T_f0;
            this.MissionInputList.Add(new Vector3(T_f0 - this.MissionStartTime, Convert.ToSingle(P1_f0), Convert.ToSingle(P2_f0)));




            /*********************Added new parameter calculating 16.08.2016 **************************/


        }

        public void CommandMissionData_ReactionUpdate(float T_fS, double P1_fS, double P2_fS)
        {
            this.InCommand_TimeFrameList.Add(T_fS);

            if (this.Ph_Type_DoppleFlag == true)
            {
                this.InCommand_PressureValueList1.Add(P1_fS);
                this.InCommand_PressureValueList2.Add(P2_fS);
            }
            else {
                this.InCommand_PressureValueList1.Add(P1_fS);
            }
            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.MissionInputList.Add(new Vector3(T_fS - this.MissionStartTime, Convert.ToSingle(P1_fS), Convert.ToSingle(P2_fS)));

            if (P1_fS <= this.Mission_Min_Pressure)
            {
                this.PTI_Reaction1 += Time.deltaTime * (this.Mission_Min_Pressure - P1_fS);
            }
            else if (P1_fS >= this.Mission_Max_Pressure)
            {
                this.PTI_Reaction1 += Time.deltaTime * (P1_fS - this.Mission_Max_Pressure);
            }

            if (P2_fS <= this.Mission_Min_Pressure)
            {
                this.PTI_Reaction2 += Time.deltaTime * (this.Mission_Min_Pressure - P2_fS);
            }
            else if (P2_fS >= this.Mission_Max_Pressure)
            {
                this.PTI_Reaction2 += Time.deltaTime * (P2_fS - this.Mission_Max_Pressure);
            }
            /*********************Added new parameter calculating 16.08.2016 **************************/
        }


        public void CommandMissionData_ReactionEnd(float T_fS, double P1_fS, double P2_fS)
        {
            this.Time_frameS = T_fS;
            this.Time_Reaction = this.Time_frameS - this.Time_frame0;
            this.InCommand_TimeFrameList.Add(T_fS);
            this.MatchOrderFrameNum = InCommand_TimeFrameList.Count - 1;
            if (this.Ph_Type_DoppleFlag == true)
            {
                this.Pressure_1_frameS = P1_fS;
                this.Pressure_2_frameS = P2_fS;
                this.Slope_1_Reaction = (this.Pressure_1_frameS - this.Pressure_1_frame0) / this.Time_Reaction;
                this.Slope_2_Reaction = (this.Pressure_2_frameS - this.Pressure_2_frame0) / this.Time_Reaction;
                this.InCommand_PressureValueList1.Add(P1_fS);
                this.InCommand_PressureValueList2.Add(P2_fS);
            }
            else
            {
                this.Pressure_1_frameS = P1_fS;
                this.Pressure_2_frameS = PublicConstance.Float_Null;
                this.Slope_1_Reaction = (this.Pressure_1_frameS - this.Pressure_1_frame0) / this.Time_Reaction;
                this.Slope_2_Reaction = PublicConstance.Float_Null;
                this.InCommand_PressureValueList1.Add(P1_fS);
            }
            this.Ph_Reaktionzeit = this.Time_Reaction;
            this.Ph_MatchOrder = this.Time_frameS;
            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.MissionInputList.Add(new Vector3(T_fS - this.MissionStartTime, Convert.ToSingle(P1_fS), Convert.ToSingle(P2_fS)));
            this.MissionReactedTime = new Vector2(this.MissionInputList.Count - 1, T_fS - this.MissionStartTime);
            this.Pnew_Reaktionszeit = this.MissionReactedTime.y;


            if (P1_fS <= this.Mission_Min_Pressure)
            {
                this.PTI_Reaction1 += Time.deltaTime * (this.Mission_Min_Pressure - P1_fS);
            }
            else if (P1_fS >= this.Mission_Max_Pressure)
            {
                this.PTI_Reaction1 += Time.deltaTime * (P1_fS - this.Mission_Max_Pressure);
            }

            if (P2_fS <= this.Mission_Min_Pressure)
            {
                this.PTI_Reaction2 += Time.deltaTime * (this.Mission_Min_Pressure - P2_fS);
            }
            else if (P2_fS >= this.Mission_Max_Pressure)
            {
                this.PTI_Reaction2 += Time.deltaTime * (P2_fS - this.Mission_Max_Pressure);
            }
            /*********************Added new parameter calculating 16.08.2016 **************************/
            if (this.Ph_Type_DoppleFlag == false) //single input
            {
                this.Pnew_Reaktionsbewertung = 100.0f * (1 - this.PTI_Reaction1 / (PublicConstance.Pre_Level3 * this.Pnew_Reaktionszeit));
                this.Pnew_Reaktionsanstieg = (this.MissionInputList[Convert.ToInt32(this.MissionReactedTime.x)].y - this.MissionInputList[0].y) / this.Pnew_Reaktionszeit;
                this.Soll_Reaktionsanstieg = (this.MissionInputList[Convert.ToInt32(this.MissionReactedTime.x)].y - this.MissionInputList[0].y) / PublicConstance.Human_Avr_ReactionTime;
            }
            else// double inputs
            {
                this.Pnew_Reaktionsbewertung = 50.0f * (1 - this.PTI_Reaction1 / (PublicConstance.Pre_Level3 * this.Pnew_Reaktionszeit) + 1 - this.PTI_Reaction2 / (PublicConstance.Pre_Level3 * this.Pnew_Reaktionszeit));
                this.Pnew_Reaktionsanstieg = 0.5f * ((this.MissionInputList[Convert.ToInt32(this.MissionReactedTime.x)].y - this.MissionInputList[0].y) / this.Pnew_Reaktionszeit + (this.MissionInputList[Convert.ToInt32(this.MissionReactedTime.x)].z - this.MissionInputList[0].z) / this.Pnew_Reaktionszeit);
                this.Soll_Reaktionsanstieg = 0.5f * ((this.MissionInputList[Convert.ToInt32(this.MissionReactedTime.x)].y - this.MissionInputList[0].y) / PublicConstance.Human_Avr_ReactionTime + (this.MissionInputList[Convert.ToInt32(this.MissionReactedTime.x)].z - this.MissionInputList[0].z) / PublicConstance.Human_Avr_ReactionTime);
            }
            if (this.Pnew_Reaktionsbewertung < 0.0f)
            {
                this.Pnew_Reaktionsbewertung = 0.0f;
            }
        }

        public void CommandMissionData_ExecutionPhase_Update(float T_frame, double P_1_frame, double P_2_frame)
        {
            this.InCommand_TimeFrameList.Add(T_frame);
            if (this.Ph_Type_DoppleFlag == true)
            {
                this.PressureTime_Integral_1 += P_1_frame * Time.deltaTime;
                this.PressureTime_Integral_2 += P_2_frame * Time.deltaTime;
                this.InCommand_PressureValueList1.Add(P_1_frame);
                this.InCommand_PressureValueList2.Add(P_2_frame);
            }
            else
            {
                this.PressureTime_Integral_1 += P_1_frame * Time.deltaTime;
                this.PressureTime_Integral_2 = PublicConstance.Float_Null;
                this.InCommand_PressureValueList1.Add(P_1_frame);
            }
            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.MissionInputList.Add(new Vector3(T_frame - this.MissionStartTime, Convert.ToSingle(P_1_frame), Convert.ToSingle(P_2_frame)));
            /*********************Added new parameter calculating 16.08.2016 **************************/

        }


        public void CommandMissionData_ExecutionPhase_Finish(float T_frame, double P_1_frame, double P_2_frame)
        {
            this.Time_frameE = T_frame;
            this.SolveOrderFrameNum = this.InCommand_TimeFrameList.Count - 1;
            this.MissionSolvedTime = new Vector2(this.MissionInputList.Count - 1, T_frame - this.MissionStartTime);
            this.Pnew_Bearbeitungszeit = this.ReqiuredTime;
            this.MissionSolved_InputPressure1 = P_1_frame;
            this.MissionSolved_InputPressure2 = P_2_frame;
            //calculate the execution score
            if (this.Ph_Type_DoppleFlag == false) //single input
            {
                this.Pnew_Praezisionsbewertung = 100.0f * (1 - this.PTI_Processing1 / (PublicConstance.Pre_Level3 * this.Pnew_Bearbeitungszeit));
            }
            else// double inputs
            {
                this.Pnew_Praezisionsbewertung = 50.0f * (1 - this.PTI_Processing1 / (PublicConstance.Pre_Level3 * this.Pnew_Bearbeitungszeit) + 1 - this.PTI_Processing2 / (PublicConstance.Pre_Level3 * this.Pnew_Bearbeitungszeit));
            }
            if (this.Pnew_Praezisionsbewertung < 0.0f)
            {
                this.Pnew_Praezisionsbewertung = 0.0f;
            }
        }



        public void CommandMissionData_ReleasePhase_Update(float T_frame, double P_1_frame, double P_2_frame)
        {

            this.InCommand_TimeFrameList.Add(T_frame);

            if (this.Ph_Type_DoppleFlag == true)
            {
                //this.PressureTime_Integral_1 += P_1_frame * Time.deltaTime;
                //this.PressureTime_Integral_2 += P_2_frame * Time.deltaTime;
                this.InCommand_PressureValueList1.Add(P_1_frame);
                this.InCommand_PressureValueList2.Add(P_2_frame);
            }
            else
            {
                //this.PressureTime_Integral_1 += P_1_frame * Time.deltaTime;
                this.PressureTime_Integral_2 = PublicConstance.Float_Null;
                this.InCommand_PressureValueList1.Add(P_1_frame);
            }
            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.MissionInputList.Add(new Vector3(T_frame - this.MissionStartTime, Convert.ToSingle(P_1_frame), Convert.ToSingle(P_2_frame)));
            /*********************Added new parameter calculating 16.08.2016 **************************/

            if (P_1_frame <= this.Mission_Min_Pressure)
            {
                this.PTI_Release1 += Time.deltaTime * (this.Mission_Min_Pressure - P_1_frame);
            }
            else if (P_1_frame >= this.Mission_Max_Pressure)
            {
                this.PTI_Release1 += Time.deltaTime * (P_1_frame - this.Mission_Max_Pressure);
            }

            if (P_2_frame <= this.Mission_Min_Pressure)
            {
                this.PTI_Release2 += Time.deltaTime * (this.Mission_Min_Pressure - P_2_frame);
            }
            else if (P_2_frame >= this.Mission_Max_Pressure)
            {
                this.PTI_Release2 += Time.deltaTime * (P_2_frame - this.Mission_Max_Pressure);
            }
            /*********************Added new parameter calculating 17.08.2016 **************************/

        }
        public void CommandMissionData_ReleasePhase_Finish(float T_frame, double P_1_frame, double P_2_frame)
        {
            this.Release_End_Time = T_frame;
            this.InCommand_TimeFrameList.Add(T_frame);
            this.ReleasedFrameNum = this.InCommand_TimeFrameList.Count - 1;
            if (this.Ph_Type_DoppleFlag == true)
            {
                //this.PressureTime_Integral_1 += P_1_frame * Time.deltaTime;
                //this.PressureTime_Integral_2 += P_2_frame * Time.deltaTime;
                this.InCommand_PressureValueList1.Add(P_1_frame);
                this.InCommand_PressureValueList2.Add(P_2_frame);
            }
            else
            {
                //this.PressureTime_Integral_1 += P_1_frame * Time.deltaTime;
                this.PressureTime_Integral_2 = PublicConstance.Float_Null;
                this.InCommand_PressureValueList1.Add(P_1_frame);
            }
            /*********************Added new parameter calculating 16.08.2016 **************************/
            this.MissionInputList.Add(new Vector3(T_frame - this.MissionStartTime, Convert.ToSingle(P_1_frame), Convert.ToSingle(P_2_frame)));
            this.MissionReleasedTime = new Vector2(this.MissionInputList.Count - 1, T_frame - this.MissionStartTime);
            this.Pnew_Freisetzungszeit = this.MissionReleasedTime.y - this.MissionSolvedTime.y;
            this.MissionFinishedTime = this.MissionReleasedTime;
            /*********************Added new parameter calculating 16.08.2016 **************************/

            if (P_1_frame <= this.Null_pressure_threshold1)
            {
                this.PTI_Release1 += Time.deltaTime * (this.Null_pressure_threshold1 - P_1_frame);
            }
            else if (P_1_frame >= this.Null_pressure_threshold1)
            {
                this.PTI_Release1 += Time.deltaTime * (P_1_frame - this.Null_pressure_threshold1);
            }

            if (P_2_frame <= this.Null_pressure_threshold2)
            {
                this.PTI_Release2 += Time.deltaTime * (this.Null_pressure_threshold2 - P_2_frame);
            }
            else if (P_2_frame >= this.Null_pressure_threshold2)
            {
                this.PTI_Release2 += Time.deltaTime * (P_2_frame - this.Null_pressure_threshold2);
            }
            /*********************Added new parameter calculating 17.08.2016 **************************/
            if (this.Ph_Type_DoppleFlag == false) //single input
            {
                this.Pnew_Freisetzungsbewertung = 100.0f * (1 - this.PTI_Release1 / (PublicConstance.Pre_Level3 * this.Pnew_Freisetzungszeit));
                this.Pnew_Freisetzungsanstieg = (this.MissionInputList[Convert.ToInt32(this.MissionReleasedTime.x)].y - this.MissionInputList[Convert.ToInt32(this.MissionSolvedTime.x)].y) / this.Pnew_Freisetzungszeit;
                this.Soll_Freisetzungsanstieg = (this.MissionInputList[Convert.ToInt32(this.MissionReleasedTime.x)].y - this.MissionInputList[Convert.ToInt32(this.MissionSolvedTime.x)].y) / PublicConstance.Human_Avr_ReactionTime;
            }
            else// double inputs
            {
                this.Pnew_Freisetzungsbewertung = 50.0f * (1 - this.PTI_Release1 / (PublicConstance.Pre_Level3 * this.Pnew_Freisetzungszeit) + 1 - this.PTI_Release2 / (PublicConstance.Pre_Level3 * this.Pnew_Freisetzungszeit));
                this.Pnew_Freisetzungsanstieg = 0.5f * ((this.MissionInputList[Convert.ToInt32(this.MissionReleasedTime.x)].y - this.MissionInputList[Convert.ToInt32(this.MissionSolvedTime.x)].y) / this.Pnew_Freisetzungszeit + (this.MissionInputList[Convert.ToInt32(this.MissionReleasedTime.x)].z - this.MissionInputList[Convert.ToInt32(this.MissionSolvedTime.x)].z) / this.Pnew_Freisetzungszeit);
                this.Soll_Freisetzungsanstieg = 0.5f * ((this.MissionInputList[Convert.ToInt32(this.MissionReleasedTime.x)].y - this.MissionInputList[Convert.ToInt32(this.MissionSolvedTime.x)].y) / PublicConstance.Human_Avr_ReactionTime + (this.MissionInputList[Convert.ToInt32(this.MissionReleasedTime.x)].z - this.MissionInputList[Convert.ToInt32(this.MissionSolvedTime.x)].z) / PublicConstance.Human_Avr_ReactionTime);
            }
            if (this.Pnew_Freisetzungsbewertung < 0.0f)
            {
                this.Pnew_Freisetzungsbewertung = 0.0f;
            }
        }



        public void CommandMissionData_TracktingPhase_Update(float Frametime)
        {
            this.TrackedTime += Time.deltaTime;
            if (this.Time_frameT == PublicConstance.Float_Null)
            {
                this.Time_frameT = Frametime;
            }
            Interuption_NumSavedflag = false;
        }
        public void CommandMissionData_InterruptionPhase_Update(float T_frame, double P_1_frame, double P_2_frame)
        {
            //this.TrackedTime = PublicConstance.Float_Null;
            //this.Time_frameT = PublicConstance.Float_Null;
            //if (Interuption_NumSavedflag == false)
            //{
            //    this.Interruption_Num++;
            //    Interuption_NumSavedflag = true;
            //}

            //if (P_1_frame > this.Required_Pressure_Level * PressureLevelDuration)
            //{
            //    this.Ph_MissmatchÜberschreiten1 += Time.deltaTime;
            //}
            //if (P_1_frame < this.Required_Pressure_Level - 1 * PressureLevelDuration)
            //{
            //    this.Ph_MissmatchUnterschreiten1 += Time.deltaTime;
            //}

            //if (P_2_frame > this.Required_Pressure_Level * PressureLevelDuration)
            //{
            //    this.Ph_MissmatchÜberschreiten2 += Time.deltaTime;
            //}
            //if (P_2_frame < this.Required_Pressure_Level - 1 * PressureLevelDuration)
            //{
            //    this.Ph_MissmatchUnterschreiten2 += Time.deltaTime;
            //}

            /*********************Added new parameter calculating 18.08.2016 **************************/
            if (P_1_frame <= this.Mission_Min_Pressure)
            {
                this.PTI_Processing1 += Time.deltaTime * (this.Mission_Min_Pressure - P_1_frame);
            }
            else if (P_1_frame >= this.Mission_Max_Pressure)
            {
                this.PTI_Processing1 += Time.deltaTime * (P_1_frame - this.Mission_Max_Pressure);
            }

            if (P_2_frame <= this.Mission_Min_Pressure)
            {
                this.PTI_Processing2 += Time.deltaTime * (this.Mission_Min_Pressure - P_2_frame);
            }
            else if (P_2_frame >= this.Mission_Max_Pressure)
            {
                this.PTI_Processing2 += Time.deltaTime * (P_2_frame - this.Mission_Max_Pressure);
            }

            /*********************Added new parameter calculating 18.08.2016 **************************/


        }


        public void CommandMissionData_Score_EndCalculating()
        {



            /*********************Added new parameter calculating 16.08.2016 **************************/


            this.S_GoalArea = PressureLevelDuration * (this.Time_frameE - this.Time_frameS);
            switch (this.Required_Pressure_Level)
            {
                case 1:
                    this.S_UnGoalArea = PublicConstance.Float_Null;
                    break;
                case 2:
                    this.S_UnGoalArea = PressureLevelDuration * (this.Time_frameE - this.Time_frameS);
                    break;
                case 3:
                    this.S_UnGoalArea = 2 * PressureLevelDuration * (this.Time_frameE - this.Time_frameS);
                    break;
                default:
                    break;
            }

            //if(this.Type_DoppleFlag == true)
            //{
            //    this.Score =( (this.PressureTime_Integral_1 - this.S_UnGoalArea) / this.S_GoalArea+ (this.PressureTime_Integral_1 - this.S_UnGoalArea) / this.S_GoalArea)/2;
            //}
            //else
            //{
            //    this.Score = (this.PressureTime_Integral_1 - this.S_UnGoalArea) / this.S_GoalArea;
            //}
            //this.Score = (this.PressureTime_Integral_1 - this.S_UnGoalArea) / this.S_GoalArea;
            //if (this.Score <= PublicConstance.Float_Null)
            //{
            //    this.Score = (this.Score + Float_One) * Float_Hundert;
            //}
            //else if (this.Score >= Float_One)
            //{
            //    this.Score = (this.Score - Float_One) * Float_Hundert;
            //}
            //else {
            //    this.Score = Float_Hundert;
            //}
            this.Ph_Bearbeitungszeit = this.Time_frameE - this.Time_frameS;
            this.Ph_SloveOrder = this.Time_frameE;
            this.Ph_Match = this.ReqiuredTime;

            switch (this.Ph_Type)
            {
                case 1:
                    this.Rz_Linksvorne = this.Ph_Reaktionzeit;
                    this.Er_Linksvorne = 1;
                    break;
                case 2:
                    this.Rz_Linkshinten = this.Ph_Reaktionzeit;
                    this.Er_Linkshinten = 1;
                    break;
                case 3:
                    this.Rz_Rechtsvorne = this.Ph_Reaktionzeit;
                    this.Er_Rechtsvorne = 1;
                    break;
                case 4:
                    this.Rz_Rechtshinten = this.Ph_Reaktionzeit;
                    this.Er_Rechtshinten = 1;
                    break;
                case 5:
                    this.Rz_Linksvorne_Rechtsvorne = this.Ph_Reaktionzeit;
                    this.Er_Linksvorne_Rechtsvorne = 1;
                    break;
                case 6:
                    this.Rz_Linkshinten_Rechtshinten = this.Ph_Reaktionzeit;
                    this.Er_Linkshinten_Rechtshinten = 1;
                    break;
                case 7:
                    this.Rz_Linksvorne_Rechtshinten = this.Ph_Reaktionzeit;
                    this.Er_Linksvorne_Rechtshinten = 1;
                    break;
                case 8:
                    this.Rz_Linkshinten_Rechtsvorne = this.Ph_Reaktionzeit;
                    this.Er_Linkshinten_Rechtsvorne = 1;
                    break;
                case 9:
                    this.Rz_LinkenFuss = this.Ph_Reaktionzeit;
                    this.Er_LinkenFuss = 1;
                    break;
                case 10:
                    this.Rz_RechtsFuss = this.Ph_Reaktionzeit;
                    this.Er_RechtsFuss = 1;
                    break;
            }


            this.Pnew_Gesamtbewertung = 0.3f * this.Pnew_Reaktionsbewertung + 0.4f * this.Pnew_Praezisionsbewertung + 0.3f * this.Pnew_Freisetzungsbewertung;
            if (Perfect_Release_Flag == true)
            {
                this.Pnew_Ergebnis = "Erfolg";

            }
            else
            {
                this.Pnew_Ergebnis = "Misserfolg";
            }
            /*********************Added new parameter calculating 17.08.2016 **************************/

        }

        public void CommandData_StarScoreList_fun(List<bool> boollist, int reactionscore, int executionscore, int releasescore)
        {
            this.StarScore_List = boollist;
            this.CommandReaction_Starscore = reactionscore;
            this.CommandExecution_Starscore = executionscore;
            this.CommandRelease_Starscore = releasescore;
            int starnum = 0;
            foreach (bool flag in boollist)
            {
                if (flag == true)
                {
                    starnum++;
                }
            }
            this.Score = starnum;
        }
    }
}


