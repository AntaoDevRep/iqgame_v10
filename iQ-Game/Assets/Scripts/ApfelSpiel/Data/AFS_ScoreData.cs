using System.Collections.Generic;
using UnityEngine;

namespace Score
{
    public class AFS_ScoreData
    {
        public int Score_Total_Collected_AppleNum { set; get; }
        public bool Apples_Falling_Finish_Flag = false;
        public bool Score_Calculated_Flag = false;
        public int Score_Total_AppleTasks_Num { set; get; }
        public int Score_Leftfalling_AppleTasks_Num { set; get; }
        public int Score_Rightfalling_AppleTasks_Num { set; get; }


        public List<Score.AFS_MissionData> MissionData_List = new List<AFS_MissionData>();
        public List<Score.AFS_MissionData> Left_MissionData_List = new List<AFS_MissionData>();
        public List<Score.AFS_MissionData> Right_MissionData_List = new List<AFS_MissionData>();

        public AFS_Score_Structure LeftFoot_Score_Reaktion_Struct = new AFS_Score_Structure("LeftFoot");
        public AFS_Score_Structure RightFoot_Score_Reaktion_Struct = new AFS_Score_Structure("RightFoot");
        public AFS_Score_Structure LeftFoot_Score_ApfelGesamlt_Struct = new AFS_Score_Structure("LeftFoot");
        public AFS_Score_Structure RightFoot_Score_ApfelGesamlt_Struct = new AFS_Score_Structure("RightFoot");
        public AFS_Score_Structure LeftFoot_Score_Ergebnis_Struct = new AFS_Score_Structure("LeftFoot");
        public AFS_Score_Structure RightFoot_Score_Ergebnis_Struct = new AFS_Score_Structure("RightFoot");

        public AFS_Score_Structure LefttoRight_Score_Koordination_Struct = new AFS_Score_Structure("LefttoRight");
        public AFS_Score_Structure RighttoLeft_Score_Koordination_Struct = new AFS_Score_Structure("RighttoLeft");

        public Score.AFS_scoreThresholds Afs_scoreThresholds = new Score.AFS_scoreThresholds();

        //public Game.GameData AFS_gamedata = new Game.GameData("AFS", "Anf.", 20, System.DateTime.Now);
        //public Game.PlayerData AFS_playerdata = new Game.PlayerData();
        // Use this for initialization
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void AFS_ScoreData_Clear()
        {
            Apples_Falling_Finish_Flag = false;
            Score_Calculated_Flag = false;
            Score_Total_AppleTasks_Num = 0;
            Score_Leftfalling_AppleTasks_Num = 0;
            Score_Rightfalling_AppleTasks_Num = 0;
            MissionData_List.Clear();
            Left_MissionData_List.Clear();
            Right_MissionData_List.Clear();
            Score_Total_Collected_AppleNum = 0;
        }

        public void AFS_ScoreData_Calculation(Game.Level gameLevel)
        {
            LeftFoot_Score_Reaktion_Struct = new AFS_Score_Structure("LeftFoot");
            RightFoot_Score_Reaktion_Struct = new AFS_Score_Structure("RightFoot");
            LeftFoot_Score_ApfelGesamlt_Struct = new AFS_Score_Structure("LeftFoot");
            RightFoot_Score_ApfelGesamlt_Struct = new AFS_Score_Structure("RightFoot");
            LeftFoot_Score_Ergebnis_Struct = new AFS_Score_Structure("LeftFoot");
            RightFoot_Score_Ergebnis_Struct = new AFS_Score_Structure("RightFoot");
            LefttoRight_Score_Koordination_Struct = new AFS_Score_Structure("LefttoRight");
            RighttoLeft_Score_Koordination_Struct = new AFS_Score_Structure("RighttoLeft");

            Score_Total_AppleTasks_Num = MissionData_List.Count;
            Score_Total_Collected_AppleNum = 0;
            foreach (Score.AFS_MissionData AFSmissiondata in MissionData_List)
            {
                if (AFSmissiondata.Score_bApfelgefangen == true)
                {
                    Score_Total_Collected_AppleNum++;
                }
                if (AFSmissiondata.Score_S_Tasktype == "left")
                {
                    Left_MissionData_List.Add(AFSmissiondata);
                }
                else
                {
                    Right_MissionData_List.Add(AFSmissiondata);
                }
            }

            /****************Koordination****************************/
            for (int index = 0; index < MissionData_List.Count - 1; index++)
            {
                if (MissionData_List[index].Score_S_Tasktype == "left" && MissionData_List[index + 1].Score_S_Tasktype == "right")
                {
                    LefttoRight_Score_Koordination_Struct.ResultStruct_Update(MissionData_List[index]._iDruck, MissionData_List[index].Score_bErgebnis && MissionData_List[index + 1].Score_bErgebnis);
                }

                if (MissionData_List[index].Score_S_Tasktype == "right" && MissionData_List[index + 1].Score_S_Tasktype == "left")
                {
                    RighttoLeft_Score_Koordination_Struct.ResultStruct_Update(MissionData_List[index]._iDruck, MissionData_List[index].Score_bErgebnis && MissionData_List[index + 1].Score_bErgebnis);
                }
            }


            Score_Leftfalling_AppleTasks_Num = Left_MissionData_List.Count;
            foreach (Score.AFS_MissionData Left_AFSmissiondata in Left_MissionData_List)
            {

                LeftFoot_Score_Reaktion_Struct.ResultStruct_Update(Left_AFSmissiondata._iDruck, Left_AFSmissiondata.Score_bReaktionszeit);
                LeftFoot_Score_ApfelGesamlt_Struct.ResultStruct_Update(Left_AFSmissiondata._iDruck, Left_AFSmissiondata.Score_bApfelgefangen);
                LeftFoot_Score_Ergebnis_Struct.ResultStruct_Update(Left_AFSmissiondata._iDruck, Left_AFSmissiondata.Score_bErgebnis);
            }

            //calculate the level

            /////////////////////////////////////////////////////////////////right
            Score_Rightfalling_AppleTasks_Num = Right_MissionData_List.Count;
            foreach (Score.AFS_MissionData Right_AFSmissiondata in Right_MissionData_List)
            {

                RightFoot_Score_Reaktion_Struct.ResultStruct_Update(Right_AFSmissiondata._iDruck, Right_AFSmissiondata.Score_bReaktionszeit);
                RightFoot_Score_ApfelGesamlt_Struct.ResultStruct_Update(Right_AFSmissiondata._iDruck, Right_AFSmissiondata.Score_bApfelgefangen);
                RightFoot_Score_Ergebnis_Struct.ResultStruct_Update(Right_AFSmissiondata._iDruck, Right_AFSmissiondata.Score_bErgebnis);
            }

            if (gameLevel != Game.Level.shortV && gameLevel != Game.Level.middleV && gameLevel != Game.Level.longV && gameLevel != Game.Level.extraV)
            {
                //Debug.LogError("AFS_App.Afs_model.gameLevel is wrong: " + gameLevel);
            }
            else
            {
                Afs_scoreThresholds = new Score.AFS_scoreThresholds(gameLevel);
            }

            LeftFoot_Score_Reaktion_Struct.calculateScoreLevel(Afs_scoreThresholds);
            LeftFoot_Score_ApfelGesamlt_Struct.calculateScoreLevel(Afs_scoreThresholds);
            LeftFoot_Score_Ergebnis_Struct.calculateScoreLevel(Afs_scoreThresholds);
            RightFoot_Score_Reaktion_Struct.calculateScoreLevel(Afs_scoreThresholds);
            RightFoot_Score_ApfelGesamlt_Struct.calculateScoreLevel(Afs_scoreThresholds);
            RightFoot_Score_Ergebnis_Struct.calculateScoreLevel(Afs_scoreThresholds);
            LefttoRight_Score_Koordination_Struct.calculateScoreLevel(Afs_scoreThresholds);
            RighttoLeft_Score_Koordination_Struct.calculateScoreLevel(Afs_scoreThresholds);
        }
    }



    public struct AFS_Score_Structure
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

        public AFS_Score_Structure(string name)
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
        public void calculateScoreLevel(Score.AFS_scoreThresholds thresholds)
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

    public enum ScoreLevel
    {
        green,
        yellow,
        red,
        white //No score in this level
    }
}

