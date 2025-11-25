using System;
using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    //variables and methods of result panel
    public partial class FBS_ScoreData
    {
        public int Score_Spielergebnis = 0;
        public List<Score.FBS_MissionData> FBS_MissionData_List = new List<FBS_MissionData>();
        public FBS_Score_Structure rVF_Ergebnis_ResultStruct = new FBS_Score_Structure("rVF_Ergebnis");
        public FBS_Score_Structure lVF_Ergebnis_ResultStruct = new FBS_Score_Structure("lVF_Ergebnis");
        public FBS_Score_Structure rHF_Ergebnis_ResultStruct = new FBS_Score_Structure("rHF_Ergebnis");
        public FBS_Score_Structure lHF_Ergebnis_ResultStruct = new FBS_Score_Structure("lHF_Ergebnis");
        public FBS_Score_Structure rVF_Reaktion_ResultStruct = new FBS_Score_Structure("rVF_Reaktion");
        public FBS_Score_Structure lVF_Reaktion_ResultStruct = new FBS_Score_Structure("lVF_Reaktion");
        public FBS_Score_Structure rHF_Reaktion_ResultStruct = new FBS_Score_Structure("rHF_Reaktion");
        public FBS_Score_Structure lHF_Reaktion_ResultStruct = new FBS_Score_Structure("lHF_Reaktion");
        public CoordinationStruct Koordination_ResultStruct = new CoordinationStruct("Koordination");
        public Score.FBS_scoreThresholds FBS_scoreThresholds = new Score.FBS_scoreThresholds();

        public void GameTotalScore_Calculation(Game.Level gameLevel)
        {
            Score_Spielergebnis = 0;

            //clear all the struts

            rVF_Ergebnis_ResultStruct = new FBS_Score_Structure("rVF_Ergebnis");
            lVF_Ergebnis_ResultStruct = new FBS_Score_Structure("lVF_Ergebnis");
            rHF_Ergebnis_ResultStruct = new FBS_Score_Structure("rHF_Ergebnis");
            lHF_Ergebnis_ResultStruct = new FBS_Score_Structure("lHF_Ergebnis");
            rVF_Reaktion_ResultStruct = new FBS_Score_Structure("rVF_Reaktion");
            lVF_Reaktion_ResultStruct = new FBS_Score_Structure("lVF_Reaktion");
            rHF_Reaktion_ResultStruct = new FBS_Score_Structure("rHF_Reaktion");
            lHF_Reaktion_ResultStruct = new FBS_Score_Structure("lHF_Reaktion");
            Koordination_ResultStruct = new CoordinationStruct("Koordination");


            foreach (Score.FBS_MissionData Missiondata in this.FBS_MissionData_List)
            {
                if (Missiondata.Score_bMission_Result == true)
                {
                    Score_Spielergebnis++;
                }


                switch (Missiondata.Score_Type)//"LV", "LH", "RV", "RH", "LV_RV", "LH_RH", "LV_RH", "LH_RV"
                {
                    case "LV":
                        lVF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        lVF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        break;
                    case "LH":
                        lHF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        lHF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        break;
                    case "RV":
                        rVF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        rVF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        break;
                    case "RH":
                        rHF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        rHF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        break;
                    case "LV_RV":
                        lVF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        rVF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        lVF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        rVF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        Koordination_ResultStruct.coordinationStructUpdate(1, Missiondata.Score_bMission_Result);
                        break;
                    case "LH_RH":
                        lHF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        rHF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        lHF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        rHF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        Koordination_ResultStruct.coordinationStructUpdate(4, Missiondata.Score_bMission_Result);
                        break;
                    case "LV_RH":
                        lVF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        rHF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        lVF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        rHF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        Koordination_ResultStruct.coordinationStructUpdate(3, Missiondata.Score_bMission_Result);
                        break;
                    case "LH_RV":
                        lHF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        rVF_Ergebnis_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Result);
                        lHF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.LeftFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        rVF_Reaktion_ResultStruct.ResultStruct_Update(Missiondata.RightFoot_Command.ZielDruck, Missiondata.Score_bMission_Reaction_Result);
                        Koordination_ResultStruct.coordinationStructUpdate(2, Missiondata.Score_bMission_Result);
                        break;
                    default: break;
                }
            }


            if (gameLevel != Game.Level.shortV && gameLevel != Game.Level.middleV && gameLevel != Game.Level.longV && gameLevel != Game.Level.extraV)
            {
                //Debug.LogError("FBS_App.FBS_model.gameLevel is wrong: " + gameLevel);
            }
            else
            {
                FBS_scoreThresholds = new Score.FBS_scoreThresholds(gameLevel);
            }

            rVF_Ergebnis_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            lVF_Ergebnis_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            rHF_Ergebnis_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            lHF_Ergebnis_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            rVF_Reaktion_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            lVF_Reaktion_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            rHF_Reaktion_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);
            lHF_Reaktion_ResultStruct.calculateScoreLevel(FBS_scoreThresholds);


            Koordination_ResultStruct.coordinationStructCalculation(FBS_scoreThresholds);

        }

    }

    public struct FBS_Score_Structure
    {
        public string Name { set; get; }
        public int LowPreTasksNo { set; get; }
        public int LowPreTasksSumNo { set; get; }

        public int MiddlePreTasksNo { set; get; }
        public int MiddlePreTasksSumNo { set; get; }

        public int HighPreTasksNo { set; get; }
        public int HighPreTasksSumNo { set; get; }


        public Score.ScoreLevel LowPreTasksScoreLevel { set; get; }
        public Score.ScoreLevel MiddlePreTasksScoreLevel { set; get; }
        public Score.ScoreLevel HighPreTasksScoreLevel { set; get; }

        public FBS_Score_Structure(string name)
        {
            this.Name = name;
            this.LowPreTasksNo = 0;
            this.LowPreTasksSumNo = 0;
            this.MiddlePreTasksNo = 0;
            this.MiddlePreTasksSumNo = 0;
            this.HighPreTasksNo = 0;
            this.HighPreTasksSumNo = 0;
            this.LowPreTasksScoreLevel = ScoreLevel.green;
            this.MiddlePreTasksScoreLevel = ScoreLevel.green;
            this.HighPreTasksScoreLevel = ScoreLevel.green;

        }
        public void ResultStruct_Update(int level, bool f)
        {
            if (level == 1)
            {
                if (f == true)
                {
                    this.LowPreTasksNo++;
                }
                this.LowPreTasksSumNo++;
            }
            else if (level == 2)
            {
                if (f == true)
                {
                    this.MiddlePreTasksNo++;
                }
                this.MiddlePreTasksSumNo++;
            }
            else if (level == 3)
            {
                if (f == true)
                {
                    this.HighPreTasksNo++;
                }
                this.HighPreTasksSumNo++;
            }


        }
        public void calculateScoreLevel(Score.FBS_scoreThresholds thresholds)
        {
            //-------------------------------------low pressure tasks------------------------------------------------------//
            if (this.LowPreTasksNo <= thresholds.LowPressureTasksRedThreshold)
            {
                this.LowPreTasksScoreLevel = ScoreLevel.red;
            }
            else if (this.LowPreTasksNo <= thresholds.LowPressureTasksYellowThreshold)
            {
                this.LowPreTasksScoreLevel = ScoreLevel.yellow;
            }
            else if (this.LowPreTasksNo <= thresholds.LowPressureTasksGreenThreshold)
            {
                this.LowPreTasksScoreLevel = ScoreLevel.green;
            }
            else
            {
                //Debug.LogError("this.LowPreTasksNo has wrong value: " + this.LowPreTasksNo);
            }
            //-------------------------------------middle pressure tasks------------------------------------------------------//
            if (this.MiddlePreTasksNo <= thresholds.MiddlePressureTasksRedThreshold)
            {
                this.MiddlePreTasksScoreLevel = ScoreLevel.red;
            }
            else if (this.MiddlePreTasksNo <= thresholds.MiddlePressureTasksYellowThreshold)
            {
                this.MiddlePreTasksScoreLevel = ScoreLevel.yellow;
            }
            else if (this.MiddlePreTasksNo <= thresholds.MiddlePressureTasksGreenThreshold)
            {
                this.MiddlePreTasksScoreLevel = ScoreLevel.green;
            }
            else
            {
                //Debug.LogError("this.MiddlePreTasksNo has wrong value: " + this.MiddlePreTasksNo);
            }
            //-------------------------------------High pressure tasks------------------------------------------------------//
            if (this.HighPreTasksNo <= thresholds.HighPressureTasksRedThreshold)
            {
                this.HighPreTasksScoreLevel = ScoreLevel.red;
            }
            else if (this.HighPreTasksNo <= thresholds.HighPressureTasksYellowThreshold)
            {
                this.HighPreTasksScoreLevel = ScoreLevel.yellow;
            }
            else if (this.HighPreTasksNo <= thresholds.HighPressureTasksGreenThreshold)
            {
                this.HighPreTasksScoreLevel = ScoreLevel.green;
            }
            else
            {
                //Debug.LogError("this.HighPreTasksNo has wrong value: " + this.HighPreTasksNo);
            }
        }
    }

    //Deprecated because of four versions of game.
    public struct ResultStruct
    {
        public string Name { set; get; }
        public int F1 { set; get; }
        public int F1_Max { set; get; }
        public float bF1_Result { set; get; }
        public int F2 { set; get; }
        public int F2_Max { set; get; }
        public float bF2_Result { set; get; }
        public int F3 { set; get; }
        public int F3_Max { set; get; }
        public float bF3_Result { set; get; }

        public ResultStruct(string name)
        {
            this.Name = name;
            this.F1 = 0;
            this.F1_Max = 0;
            this.F2 = 0;
            this.F2_Max = 0;
            this.F3 = 0;
            this.F3_Max = 0;
            this.bF1_Result = 0.0f;
            this.bF2_Result = 0.0f;
            this.bF3_Result = 0.0f;

        }
        public void ResultStruct_Update(int level, bool f)
        {


            if (level == 1)
            {
                if (f == true)
                {
                    this.F1++;
                }
                this.F1_Max++;
                this.bF1_Result = Convert.ToSingle(this.F1) / Convert.ToSingle(this.F1_Max);
            }
            else if (level == 2)
            {
                if (f == true)
                {
                    this.F2++;
                }
                this.F2_Max++;
                this.bF2_Result = Convert.ToSingle(this.F2) / Convert.ToSingle(this.F2_Max);
            }
            else if (level == 3)
            {
                if (f == true)
                {
                    this.F3++;
                }
                this.F3_Max++;
                this.bF3_Result = Convert.ToSingle(this.F3) / Convert.ToSingle(this.F3_Max);
            }


        }
    }
    public struct CoordinationStruct
    {
        public string Name { set; get; }
        public int rf_lf { set; get; }
        public int rf_lf_Max { set; get; }
        public ScoreLevel rf_lf_Result { set; get; }
        public int rf_lb { set; get; }
        public int rf_lb_Max { set; get; }
        public ScoreLevel rf_lb_Result { set; get; }
        public int rb_lf { set; get; }
        public int rb_lf_Max { set; get; }
        public ScoreLevel rb_lf_Result { set; get; }
        public int rb_lb { set; get; }
        public int rb_lb_Max { set; get; }
        public ScoreLevel rb_lb_Result { set; get; }

        public CoordinationStruct(string name)
        {
            this.Name = name;
            this.rf_lf = 0;
            this.rf_lf_Max = 0;
            this.rf_lf_Result = ScoreLevel.white;
            this.rf_lb = 0;
            this.rf_lb_Max = 0;
            this.rf_lb_Result = ScoreLevel.white;
            this.rb_lf = 0;
            this.rb_lf_Max = 0;
            this.rb_lf_Result = ScoreLevel.white;
            this.rb_lb = 0;
            this.rb_lb_Max = 0;
            this.rb_lb_Result = ScoreLevel.white;
        }
        public void coordinationStructUpdate(int footarea, bool f)
        {
            if (footarea == 1)
            {
                if (f == true)
                {
                    this.rf_lf++;
                }
                this.rf_lf_Max++;
                //this.rv_lv_Result = Convert.ToSingle(this.rv_lv) / Convert.ToSingle(this.rv_lv_Max);
            }
            else if (footarea == 2)
            {
                if (f == true)
                {
                    this.rf_lb++;
                }
                this.rf_lb_Max++;
                //this.rv_lh_Result = Convert.ToSingle(this.rv_lh) / Convert.ToSingle(this.rv_lh_Max);
            }
            else if (footarea == 3)
            {
                if (f == true)
                {
                    this.rb_lf++;
                }
                this.rb_lf_Max++;
                //this.rh_lv_Result = Convert.ToSingle(this.rh_lv) / Convert.ToSingle(this.rh_lv_Max);
            }
            else if (footarea == 4)
            {
                if (f == true)
                {
                    this.rb_lb++;
                }
                this.rb_lb_Max++;
                //this.rb_lb_Result = Convert.ToSingle(this.rb_lb) / Convert.ToSingle(this.rb_lb_Max);
            }
        }

        public void coordinationStructCalculation(Score.FBS_scoreThresholds thresholds)
        {
            if (this.rf_lf <= thresholds.lFrFCoordinationRedThreshold)
            {
                this.rf_lf_Result = ScoreLevel.red;
            }
            else if (this.rf_lf <= thresholds.lFrFCoordinationYellowThreshold)
            {
                this.rf_lf_Result = ScoreLevel.yellow;
            }
            else if (this.rf_lf <= thresholds.lFrFCoordinationGreenThreshold)
            {
                this.rf_lf_Result = ScoreLevel.green;
            }
            else
            {
                this.rf_lf_Result = ScoreLevel.white;
            }

            if (this.rb_lb <= thresholds.lBrBCoordinationRedThreshold)
            {
                this.rb_lb_Result = ScoreLevel.red;
            }
            else if (this.rb_lb <= thresholds.lBrBCoordinationYellowThreshold)
            {
                this.rb_lb_Result = ScoreLevel.yellow;
            }
            else if (this.rb_lb <= thresholds.lBrBCoordinationGreenThreshold)
            {
                this.rb_lb_Result = ScoreLevel.green;
            }
            else
            {
                this.rb_lb_Result = ScoreLevel.white;
            }

            if (this.rb_lf <= thresholds.lFrBCoordinationRedThreshold)
            {
                this.rb_lf_Result = ScoreLevel.red;
            }
            else if (this.rb_lf <= thresholds.lFrBCoordinationYellowThreshold)
            {
                this.rb_lf_Result = ScoreLevel.yellow;
            }
            else if (this.rb_lf <= thresholds.lFrBCoordinationGreenThreshold)
            {
                this.rb_lf_Result = ScoreLevel.green;
            }
            else
            {
                this.rb_lf_Result = ScoreLevel.white;
            }

            if (this.rf_lb <= thresholds.lBrFCoordinationRedThreshold)
            {
                this.rf_lb_Result = ScoreLevel.red;
            }
            else if (this.rf_lb <= thresholds.lBrFCoordinationYellowThreshold)
            {
                this.rf_lb_Result = ScoreLevel.yellow;
            }
            else if (this.rf_lb <= thresholds.lBrFCoordinationGreenThreshold)
            {
                this.rf_lb_Result = ScoreLevel.green;
            }
            else
            {
                this.rf_lb_Result = ScoreLevel.white;
            }
        }
    }
}