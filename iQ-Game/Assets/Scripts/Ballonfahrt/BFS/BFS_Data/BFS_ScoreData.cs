using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Score
{
    public class BFS_ScoreData
    {


        public Proportion LowPreTasksProp;
        public Proportion MiddlePreTasksProp;
        public Proportion HighPreTasksProp;

        public Proportion SucceedMissionsProp;
        public Proportion CollectedScoreProp;


        public Proportion LowPreRestartProp;
        public Proportion MiddlePreRestartProp;
        public Proportion HighPreRestartProp;


        public FootArea ControlFootRegion { set; get; }

        public BFS_scoreThresholds Bfs_scoreThresholds { set; get; }






        //public string Test_time { set; get; }
        //public string Score_BFS_ControlMode { set; get; }
        //public int Score_High_Pressure_Tasks_Num = 2;
        //public int Score_Middle_Pressure_Tasks_Num = 4;
        //public int Score_Low_Pressure_Tasks_Num = 6;

        //public int Score_BFS_ResetNum { set; get; }
        //public int Score_BFS_OtherResetNum { set; get; }
        //public const int Score_BFS_Reset_MaxNum = 3;

        //public int Score_BFS_CollisonNum { set; get; }
        //public int Score_BFS_OtherCollisionNum { set; get; }

        //public int Score_BFS_CollectSmiley_Num { set; get; }
        //public int Score_BFS_Smiley_Max_Num { set; get; }
        //public int Score_BFS_CollectSmiley_Score { set; get; }
        //public int Score_BFS_CollectSmiley_MaxScore { set; get; }

        //public List<Score.BFS_MissionData> BFS_MissionDataList = new List<BFS_MissionData>();
        //public List<Score.BFS_SmileyMissionData> BFS_SmileyMissionDataList = new List<BFS_SmileyMissionData>();
        //public List<Score.BFS_Collision_LearningData> BFS_collision_Learningdatalist = new List<BFS_Collision_LearningData>();

        ////druck
        //public Vector3 L_DruckScore = new Vector3();
        //public Vector3 M_DruckScore = new Vector3();
        //public Vector3 H_DruckScore = new Vector3();
        ////lernerflog
        //public Vector3 L_Lernerflog = new Vector3(0, 3, 0);
        //public Vector3 M_Lernerflog = new Vector3(0, 3, 0);
        //public Vector3 H_Lernerflog = new Vector3(0, 3, 0);

        ////Final starts num
        //public int User_Get_Stars_Num { set; get; }


        //public List<int> collision_correct_list_1 = new List<int>();
        //public List<int> collision_correct_list_2 = new List<int>();
        //public List<int> collision_correct_list_3 = new List<int>();
        //public List<int> Restart_List = new List<int>();



        public BFS_ScoreData(FootArea controlfootregion, Game.Level gameLevel)
        {
            this.ControlFootRegion = controlfootregion;
            //this.Score_BFS_ResetNum = 0;
            //this.Score_BFS_OtherResetNum = 0;
            //this.Score_BFS_CollectSmiley_Num = 0;
            //this.Score_BFS_Smiley_Max_Num = 81;
            //this.Score_BFS_CollisonNum = 0;
            //this.Score_BFS_OtherCollisionNum = 0;
            //BFS_collision_Learningdatalist_Init(12);
            //collision_correct_list_1 = new List<int>();
            //collision_correct_list_2 = new List<int>();
            //collision_correct_list_3 = new List<int>();
            //Restart_List = new List<int>();

            if (gameLevel != Game.Level.shortV && gameLevel != Game.Level.middleV && gameLevel != Game.Level.longV && gameLevel != Game.Level.extraV)
            {
                //Debug.LogError("AFS_App.Afs_model.gameLevel is wrong: " + gameLevel);
            }
            else
            {
                Bfs_scoreThresholds = new Score.BFS_scoreThresholds(gameLevel);
            }

            switch (gameLevel)
            {
                case Game.Level.shortV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_SMILEYS_MAX);
                    break;
                case Game.Level.middleV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_SMILEYS_MAX);
                    break;
                case Game.Level.longV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_SMILEYS_MAX);
                    break;
                case Game.Level.extraV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_SMILEYS_MAX);
                    break;
                default:
                    this.LowPreTasksProp = new Proportion();
                    this.MiddlePreTasksProp = new Proportion();
                    this.HighPreTasksProp = new Proportion();
                    this.SucceedMissionsProp = new Proportion();
                    this.CollectedScoreProp = new Proportion();
                    break;
            }

            LowPreRestartProp = new Proportion(0, Score.BFS_ConstData.RESTART_MAX_NUMBER);
            MiddlePreRestartProp = new Proportion(0, Score.BFS_ConstData.RESTART_MAX_NUMBER);
            HighPreRestartProp = new Proportion(0, Score.BFS_ConstData.RESTART_MAX_NUMBER);


        }



        public void BFS_ScoreData_Reset(FootArea controlfootregion, Game.Level gameLevel)
        {
            this.ControlFootRegion = controlfootregion;

            switch (gameLevel)
            {
                case Game.Level.shortV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.SHORT_VERSION_SMILEYS_MAX);
                    break;
                case Game.Level.middleV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.MIDDLE_VERSION_SMILEYS_MAX);
                    break;
                case Game.Level.longV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.LONG_VERSION_SMILEYS_MAX);
                    break;
                case Game.Level.extraV:
                    this.LowPreTasksProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_LOW_PRE_TASKS_NUM);
                    this.MiddlePreTasksProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_MIDDLE_PRE_TASKS_NUM);
                    this.HighPreTasksProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_HIGH_PRE_TASKS_NUM);
                    this.SucceedMissionsProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_TASKS_NUM);
                    this.CollectedScoreProp = new Proportion(0, Score.BFS_ConstData.EXTRA_VERSION_SMILEYS_MAX);
                    break;
                default:
                    this.LowPreTasksProp = new Proportion();
                    this.MiddlePreTasksProp = new Proportion();
                    this.HighPreTasksProp = new Proportion();
                    this.SucceedMissionsProp = new Proportion();
                    this.CollectedScoreProp = new Proportion();
                    break;
            }


            //this.Score_BFS_CollectSmiley_Num = 0;
            //this.Score_BFS_CollectSmiley_Score = 0;
            //this.Score_BFS_CollisonNum = 0;
            //this.Score_BFS_OtherCollisionNum = 0;
            //this.BFS_MissionDataList.Clear();
            //switch (gameLevel)
            //{
            //    case Game.Level.shortV:
            //        this.Score_BFS_CollectSmiley_MaxScore = SHORT_VERSION_SMILEYS_MAX;
            //        this.BFS_SmileyMissionDataList_Init(SHORT_VERSION_TASKS_NUM);
            //        break;
            //    case Game.Level.middleV:
            //        this.Score_BFS_CollectSmiley_MaxScore = MIDDLE_VERSION_SMILEYS_MAX;
            //        this.BFS_SmileyMissionDataList_Init(MIDDLE_VERSION_TASKS_NUM);
            //        break;
            //    case Game.Level.longV:
            //        this.Score_BFS_CollectSmiley_MaxScore = LONG_VERSION_SMILEYS_MAX;
            //        this.BFS_SmileyMissionDataList_Init(LONG_VERSION_TASKS_NUM);
            //        break;
            //    case Game.Level.extraV:
            //        this.Score_BFS_CollectSmiley_MaxScore = EXTRA_VERSION_SMILEYS_MAX;
            //        this.BFS_SmileyMissionDataList_Init(EXTRA_VERSION_TASKS_NUM);
            //        break;
            //    default:
            //        this.Score_BFS_CollectSmiley_MaxScore = SHORT_VERSION_SMILEYS_MAX;
            //        this.BFS_SmileyMissionDataList_Init(SHORT_VERSION_TASKS_NUM);
            //        break;
            //}

        }





        /// <summary>
        /// Calculate the proportion of successful tasks and restart tasks with different required pressures according to a list of Score.BFS_Zusammenfassung
        /// </summary>
        /// <param name="bfs_zsf_list">the related Score.BFS_Zusammenfassung</param>
        private List<Score.BfsTaskSummary> bfs_zsf_list;
        public void calculateSuccessedandRestartTasks(ref List<Score.BfsTaskSummary> bfsTaskSummaries)
        {
            if (bfs_zsf_list == null || bfs_zsf_list.Count != this.SucceedMissionsProp.getMax())
            {
                //Debug.LogError("list.count of BFS_Zusammenfassung is abnormal: count is " + bfs_zsf_list.Count + "but the SucceedMissionsProp.getMax() is: " + SucceedMissionsProp.getMax());
            }
            else
            {
                bfs_zsf_list = bfsTaskSummaries;
                Thread calculateThread = new Thread(calculateTask);
                calculateThread.Start();
            }
        }

        void calculateTask()
        {
            int succeed_tasks_num = 0;
            int succeed_low_pre_tasks_num = 0;
            int succeed_middle_pre_tasks_num = 0;
            int succeed_high_pre_tasks_num = 0;
            int restart_low_pre_tasks_num = 0;
            int restart_middle_pre_tasks_num = 0;
            int restart_high_pre_tasks_num = 0;

            foreach (Score.BfsTaskSummary zsf in bfs_zsf_list)
            {
                if (zsf.taskIsCompleted)
                {
                    succeed_tasks_num++;
                    switch (zsf.pressureLevel)
                    {
                        case PressureLevel.leicht:
                            succeed_low_pre_tasks_num++;
                            break;
                        case PressureLevel.maessig:
                            succeed_middle_pre_tasks_num++;
                            break;
                        case PressureLevel.hoch:
                            succeed_high_pre_tasks_num++;
                            break;
                        default: break;
                    }
                }

                if (zsf.restart1 != 0 || zsf.restart2 != 0 || zsf.restart3 != 0)
                {
                    int restart_num = zsf.restart1 + zsf.restart2 + zsf.restart3;
                    switch (zsf.pressureLevel)
                    {
                        case PressureLevel.leicht:
                            restart_low_pre_tasks_num += restart_num;
                            break;
                        case PressureLevel.maessig:
                            restart_middle_pre_tasks_num += restart_num;
                            break;
                        case PressureLevel.hoch:
                            restart_high_pre_tasks_num += restart_num;
                            break;
                        default: break;
                    }
                }



            }
            this.SucceedMissionsProp.setValue(succeed_tasks_num);

            this.LowPreTasksProp.setValue(succeed_low_pre_tasks_num);
            this.MiddlePreTasksProp.setValue(succeed_middle_pre_tasks_num);
            this.HighPreTasksProp.setValue(succeed_high_pre_tasks_num);

            this.LowPreRestartProp.setValue(restart_low_pre_tasks_num);
            this.MiddlePreRestartProp.setValue(restart_middle_pre_tasks_num);
            this.HighPreRestartProp.setValue(restart_high_pre_tasks_num);
        }

        /// <summary>
        /// Update the score when the smiley is collected by player...
        /// </summary>
        /// <param name="score"></param>
        public void updateCollectedSmileyScore(int score)
        {
            if (!this.CollectedScoreProp.updatValue(score))
            {
                //Debug.Log("CollectedScoreProp.Value: " + this.CollectedScoreProp.getValue() + " adds Score: " + score + " is larger than Max: " + this.CollectedScoreProp.getMax());
            }
        }


















        //public void BFS_SmileyMissionDataList_Init(int main_smiley_num)
        //{
        //    //this.BFS_SmileyMissionDataList.Clear();
        //    //for (int i = 0; i < main_smiley_num; i++)
        //    //{
        //    //    Score.BFS_SmileyMissionData smiley_mission_data = new BFS_SmileyMissionData();
        //    //    smiley_mission_data.BFS_SmileyMissionData_Init(i);
        //    //    this.BFS_SmileyMissionDataList.Add(smiley_mission_data);
        //    //}
        //}

        //public void BFS_collision_Learningdatalist_Init(int main_smiley_num)
        //{
        //    //this.BFS_collision_Learningdatalist.Clear();
        //    //for (int i = 0; i < main_smiley_num; i++)
        //    //{
        //    //    Score.BFS_Collision_LearningData smiley_learning_data = new BFS_Collision_LearningData();
        //    //    smiley_learning_data.BFS_Collision_LearningData_Init(i);
        //    //    this.BFS_collision_Learningdatalist.Add(smiley_learning_data);
        //    //}
        //}

        //public void BFS_collision_LearningdataList_Update(int mainsmiley_num, bool flag)
        ////{
        ////    if (mainsmiley_num > 0 && mainsmiley_num <= this.BFS_collision_Learningdatalist.Count)
        ////    {
        ////        foreach (Score.BFS_Collision_LearningData smiley_learning_data in this.BFS_collision_Learningdatalist)
        ////        {
        ////            if (this.BFS_collision_Learningdatalist.IndexOf(smiley_learning_data) == mainsmiley_num - 1)
        ////            {
        ////                smiley_learning_data.BFS_SmileyMissionData_Learning_Update(mainsmiley_num, flag);
        ////            }
        ////        }
        ////    }
        //}

        //public void BFS_Mission_Init(int MissionNum, Vector3 ballon_enter_pos, int tasklevel, int smiley_maxnum)
        //{

        ////    Score.BFS_MissionData Missiondata = new BFS_MissionData();
        ////    Missiondata.Mission_Enter_Fun(MissionNum, ballon_enter_pos, tasklevel, smiley_maxnum);
        ////    this.BFS_MissionDataList.Add(Missiondata);
        //}

        //public void BFS_Smiley_CollectUpdate()
        //{
        //    this.Score_BFS_CollectSmiley_Num++;
        //}

        //public void BFS_Smiley_ScoreUpdate(int smileyscore)
        //{
        //    this.Score_BFS_CollectSmiley_Score += smileyscore;
        //}

        //public void BFS_Reset_RecordingUpdate(int mission)
        //{
        //    if (mission != -1 && mission != 9)
        //    {
        //        this.BFS_MissionDataList[mission].Score_iResetNum++;

        //        if (this.BFS_MissionDataList[mission].Score_iPressureLevel == 1)
        //        {
        //            L_Lernerflog.x++;
        //        }
        //        else if (this.BFS_MissionDataList[mission].Score_iPressureLevel == 2)
        //        {
        //            M_Lernerflog.x++;
        //        }
        //        else if (this.BFS_MissionDataList[mission].Score_iPressureLevel == 3)
        //        {
        //            H_Lernerflog.x++;
        //        }
        //        else
        //        {
        //            //Debug.Log("error,BFS_Reset_RecordingUpdate ");
        //        }

        //    }
        //    else
        //    {
        //        this.Score_BFS_OtherResetNum++;

        //    }
        //    this.Score_BFS_ResetNum++;

        //}


        //public void BFS_Smiley_Mission_Reset_Recording(int collised_smiley_num)
        //{
        //    if (collised_smiley_num > 0 && collised_smiley_num < BFS_collision_Learningdatalist.Count)
        //    {
        //        if (this.Restart_List.Count < 4)
        //        {
        //            this.Restart_List.Add(collised_smiley_num);
        //        }
        //        else
        //        {
        //            //Debug.Log("Game stoped, no more lifes.");
        //        }
        //    }

        //}

        //public void BFS_Smiley_Mission_Collision_Recording(int collised_smiley_num)
        //{
        //    if (collised_smiley_num > 0 && collised_smiley_num < BFS_collision_Learningdatalist.Count)
        //    {
        //        if (this.Restart_List.Count == 0)
        //        {
        //            this.collision_correct_list_1.Add(collised_smiley_num);
        //        }
        //        else if (this.Restart_List.Count == 1)
        //        {
        //            this.collision_correct_list_2.Add(collised_smiley_num);
        //        }
        //        else if (this.Restart_List.Count == 2)
        //        {
        //            this.collision_correct_list_3.Add(collised_smiley_num);
        //        }
        //        else
        //        {
        //            //Debug.Log("Game stoped, no more lifes.");
        //        }
        //    }
        //}




        //public void BFS_Collision_Recording_Update(int mission)
        //{
        //    if (mission != -1 && mission != 9)
        //    {
        //        this.BFS_MissionDataList[mission].Score_iCollisionNum++;
        //    }
        //    else
        //    {
        //        this.Score_BFS_OtherCollisionNum++;

        //    }
        //}

        //public void BFS_ScoreData_EndCalculation(Game.Level gameLevel)
        //{
        //    if (gameLevel != Game.Level.shortV && gameLevel != Game.Level.middleV && gameLevel != Game.Level.longV && gameLevel != Game.Level.extraV)
        //    {
        //        //Debug.LogError("AFS_App.Afs_model.gameLevel is wrong: " + gameLevel);
        //    }
        //    else
        //    {
        //        Bfs_scoreThresholds = new Score.BFS_scoreThresholds(gameLevel);
        //    }

        //    this.Score_BFS_ResetNum = 0;
        //    L_DruckScore = new Vector3(0, Score_Low_Pressure_Tasks_Num, 0);
        //    M_DruckScore = new Vector3(0, Score_Middle_Pressure_Tasks_Num, 0);
        //    H_DruckScore = new Vector3(0, Score_High_Pressure_Tasks_Num, 0);




        //    foreach (Score.BFS_SmileyMissionData SmileyMissionData in BFS_SmileyMissionDataList)
        //    {
        //        if (SmileyMissionData.Smiley_Mission_Pressure_Level == 1)
        //        {
        //            if (SmileyMissionData.Smiley_Mission_Success_flag)
        //            {
        //                L_DruckScore.x++;
        //            }
        //        }
        //        else if (SmileyMissionData.Smiley_Mission_Pressure_Level == 2)
        //        {
        //            if (SmileyMissionData.Smiley_Mission_Success_flag)
        //            {
        //                M_DruckScore.x++;
        //            }
        //        }
        //        else if (SmileyMissionData.Smiley_Mission_Pressure_Level == 3)
        //        {
        //            if (SmileyMissionData.Smiley_Mission_Success_flag)
        //            {
        //                H_DruckScore.x++;
        //            }
        //        }
        //    }

        //    foreach (Score.BFS_MissionData Missiondata in BFS_MissionDataList)
        //    {
        //        //if (Missiondata.Score_iPressureLevel == 1)
        //        //{
        //        //    //if (Missiondata.Score_bResult == true)
        //        //    //{
        //        //    //    L_DruckScore.x++;
        //        //    //}
        //        //    L_Lernerflog.x += Missiondata.Score_iResetNum;
        //        //}
        //        //else if (Missiondata.Score_iPressureLevel == 2)
        //        //{
        //        //    //if (Missiondata.Score_bResult == true)
        //        //    //{
        //        //    //    M_DruckScore.x++;
        //        //    //}
        //        //    M_Lernerflog.x += Missiondata.Score_iResetNum;
        //        //}
        //        //else if (Missiondata.Score_iPressureLevel == 3)
        //        //{
        //        //    //if (Missiondata.Score_bResult == true)
        //        //    //{
        //        //    //    H_DruckScore.x++;
        //        //    //}
        //        //    H_Lernerflog.x += Missiondata.Score_iResetNum;
        //        //}


        //        //this.BFS_ResetNum += Missiondata.iResetNum;
        //        this.Score_BFS_CollisonNum += Missiondata.Score_iCollisionNum;
        //    }


        //    L_DruckScore.z = L_DruckScore.y - L_DruckScore.x;
        //    M_DruckScore.z = M_DruckScore.y - M_DruckScore.x;
        //    H_DruckScore.z = H_DruckScore.y - H_DruckScore.x;

        //    L_Lernerflog.z = L_Lernerflog.y - L_Lernerflog.x;
        //    M_Lernerflog.z = M_Lernerflog.y - M_Lernerflog.x;
        //    H_Lernerflog.z = H_Lernerflog.y - H_Lernerflog.x;


        //    //this.BFS_ResetNum += this.BFS_OtherResetNum;
        //    this.Score_BFS_CollisonNum += this.Score_BFS_OtherCollisionNum;
        //}
    }


    //public class BFS_ResultData
    //{
    //    public int LowPre_Tasks_Num { set; get; }
    //    public int MiddlePre_Tasks_Num { set; get; }
    //    public int HighPre_Tasks_Num { set; get; }
    //    public int LowPre_Tasks_Match_Num { set; get; }
    //    public int MiddlePre_Tasks_Match_Num { set; get; }
    //    public int HighPre_Tasks_Match_Num { set; get; }

    //    public int LowPre_Tasks_Restart_Num { set; get; }
    //    public int MiddlePre_Tasks_Restart_Num { set; get; }
    //    public int HighPre_Tasks_Restart_Num { set; get; }

    //    public int Stars_Level { set; get; }

    //    public BFS_ResultData()
    //    {
    //        LowPre_Tasks_Num = 0;
    //        MiddlePre_Tasks_Num = 0;
    //        HighPre_Tasks_Num = 0;

    //        LowPre_Tasks_Match_Num = 0;
    //        MiddlePre_Tasks_Match_Num = 0;
    //        HighPre_Tasks_Match_Num = 0;

    //        LowPre_Tasks_Restart_Num = 0;
    //        MiddlePre_Tasks_Restart_Num = 0;
    //        HighPre_Tasks_Restart_Num = 0;
    //        Stars_Level = 0;
    //    }
    //    public BFS_ResultData(ref List<BFS_Zusammenfassung> bfs_zuf_list)
    //    {
    //        LowPre_Tasks_Num = 0;
    //        MiddlePre_Tasks_Num = 0;
    //        HighPre_Tasks_Num = 0;

    //        LowPre_Tasks_Match_Num = 0;
    //        MiddlePre_Tasks_Match_Num = 0;
    //        HighPre_Tasks_Match_Num = 0;

    //        LowPre_Tasks_Restart_Num = 0;
    //        MiddlePre_Tasks_Restart_Num = 0;
    //        HighPre_Tasks_Restart_Num = 0;

    //        foreach (BFS_Zusammenfassung bfs_zuf in bfs_zuf_list)
    //        {
    //            switch (bfs_zuf.Druck)
    //            {
    //                case Druck.leicht:
    //                    LowPre_Tasks_Num++;
    //                    if (bfs_zuf.Abgeschlossen)
    //                    {
    //                        LowPre_Tasks_Match_Num++;
    //                    }
    //                    LowPre_Tasks_Restart_Num += bfs_zuf.Neustart1 + bfs_zuf.Neustart2 + bfs_zuf.Neustart3;
    //                    break;
    //                case Druck.maessig:
    //                    MiddlePre_Tasks_Num++;
    //                    if (bfs_zuf.Abgeschlossen)
    //                    {
    //                        MiddlePre_Tasks_Match_Num++;
    //                    }
    //                    MiddlePre_Tasks_Restart_Num += bfs_zuf.Neustart1 + bfs_zuf.Neustart2 + bfs_zuf.Neustart3;
    //                    break;
    //                case Druck.hoch:
    //                    HighPre_Tasks_Num++;
    //                    if (bfs_zuf.Abgeschlossen)
    //                    {
    //                        HighPre_Tasks_Match_Num++;
    //                    }
    //                    HighPre_Tasks_Restart_Num += bfs_zuf.Neustart1 + bfs_zuf.Neustart2 + bfs_zuf.Neustart3;
    //                    break;
    //            }
    //        }

    //        //check the right
    //        if (LowPre_Tasks_Num != 6)
    //        {
    //            //Debug.LogError("LowPre_Tasks_Num is wrong " + LowPre_Tasks_Num);
    //        }
    //        if (MiddlePre_Tasks_Num != 4)
    //        {
    //            //Debug.LogError("MiddlePre_Tasks_Num is wrong " + MiddlePre_Tasks_Num);
    //        }
    //        if (HighPre_Tasks_Num != 2)
    //        {
    //            //Debug.LogError("HighPre_Tasks_Num is wrong " + HighPre_Tasks_Num);
    //        }

    //        if (LowPre_Tasks_Match_Num < 0 || LowPre_Tasks_Match_Num > LowPre_Tasks_Num)
    //        {
    //            //Debug.LogError("LowPre_Tasks_Match_Num has wrong number: " + LowPre_Tasks_Match_Num);
    //        }
    //        if (MiddlePre_Tasks_Match_Num < 0 || MiddlePre_Tasks_Match_Num > MiddlePre_Tasks_Num)
    //        {
    //            //Debug.LogError("MiddlePre_Tasks_Match_Num has wrong number: " + MiddlePre_Tasks_Match_Num);
    //        }
    //        if (HighPre_Tasks_Match_Num < 0 || HighPre_Tasks_Match_Num > HighPre_Tasks_Num)
    //        {
    //            //Debug.LogError("HighPre_Tasks_Match_Num has wrong number: " + HighPre_Tasks_Match_Num);
    //        }

    //        if (LowPre_Tasks_Restart_Num < 0 || LowPre_Tasks_Restart_Num > LowPre_Tasks_Num * 3)
    //        {
    //            //Debug.LogError("LowPre_Tasks_Restart_Num has wrong number: " + LowPre_Tasks_Restart_Num);
    //        }
    //        if (MiddlePre_Tasks_Restart_Num < 0 || MiddlePre_Tasks_Restart_Num > MiddlePre_Tasks_Num * 3)
    //        {
    //            //Debug.LogError("MiddlePre_Tasks_Restart_Num has wrong number: " + MiddlePre_Tasks_Restart_Num);
    //        }
    //        if (HighPre_Tasks_Restart_Num < 0 || HighPre_Tasks_Restart_Num > HighPre_Tasks_Num * 3)
    //        {
    //            //Debug.LogError("HighPre_Tasks_Restart_Num has wrong number: " + HighPre_Tasks_Restart_Num);
    //        }


    //        switch (LowPre_Tasks_Match_Num + MiddlePre_Tasks_Match_Num + HighPre_Tasks_Match_Num)
    //        {
    //            case 0:
    //            case 1:
    //                Stars_Level = 1;
    //                break;
    //            case 2:
    //            case 3:
    //                Stars_Level = 2;
    //                break;
    //            case 4:
    //            case 5:
    //                Stars_Level = 3;
    //                break;
    //            case 6:
    //            case 7:
    //                Stars_Level = 4;
    //                break;
    //            case 8:
    //            case 9:
    //            case 10:
    //            case 11:
    //            case 12:
    //                Stars_Level = 5;
    //                break;
    //            default:
    //                break;
    //        }

    //    }
    //}







    public enum FootArea
    {
        //[XmlEnum("RV")]
        RM = 1, //right front foot
                // [XmlEnum("LV")]
        LM, //left front foot
            // [XmlEnum("RH")]
        RC, //right back foot
            // [XmlEnum("LH")]
        LC  //left back foot
    }

    public enum PressureLevel
    {
        // [XmlEnum("leicht")]
        leicht = 1,
        //  [XmlEnum("maessig")]
        maessig,
        //[XmlEnum("hoch")]
        hoch
    }

    public enum WhichInsole
    {
        left_insole = 1,
        right_insole
    }

    public enum Skyline
    {
        //  [XmlEnum("Magdeburg")]
        Magdeburg = 1,
        // [XmlEnum("Berlin")]
        Berlin,
        //[XmlEnum("Muenchen")]
        Muenchen
    }

    public enum Playmode
    {
        //[XmlEnum("INSOLE")]
        insole = 1,
        //[XmlEnum("KEYBOARD")]
        keyboard,
        //[XmlEnum("TOUCH")]
        touch
    }



    /// <summary>
    /// 
    /// </summary>
    public class Proportion
    {
        private int value;
        private int max;

        public Proportion()
        {
            this.value = 0;
            this.max = 1;
        }

        public Proportion(int v, int m)
        {
            this.value = v;
            if (m != 0)
            {
                this.max = m;
            }
            else
            {
                //Debug.Log("Proportion.Max can not be set as 0.");
                this.max = 1;
            }
        }

        public void setValue(int v)
        {
            this.value = v;
        }

        public int getValue()
        {
            return this.value;
        }
        public void setMax(int m)
        {
            this.max = m;
        }

        public int getMax()
        {
            return this.max;
        }

        public bool updatValue(int v)
        {
            if ((this.value + v) <= this.max)
            {
                this.value += v;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}