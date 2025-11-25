using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Score
{
    public class BFS_Data
    {
        public BfsGameData bfsGameData = new BfsGameData();
        public List<BfsTaskSummary> bfsTaskSummaries = new List<BfsTaskSummary>();
        //public List<BfsFrameRecord> bfsFrameRecords = new List<BfsFrameRecord>();
        public List<BfsFrameRecord1> bfsFrameRecords1 = new List<BfsFrameRecord1>();
        public List<BfsFrameRecord2> bfsFrameRecords2 = new List<BfsFrameRecord2>();
        public List<BfsFrameRecord3> bfsFrameRecords3 = new List<BfsFrameRecord3>();
        private string testDataFolder;
        private bool appendSaving;
        private PressuresInput pressuresInputType;

        public BFS_Data()
        {
            testDataFolder = "";
            appendSaving = false;
        }

        public void SetInputType(PressuresInput input)
        {
            pressuresInputType = input;
        }

        public void BFS_Data_Init(Game.PlayerData userdata, Score.FootArea foot, float balloonVerSpeed, float balloonHorSpeed, Game.Level gamelevel)
        {
            //1. initialize the "BFS_spieldaten"
            bfsGameData = new BfsGameData();
            bfsGameData.BFS_SpielDaten_Init(Setting.BFS_Setting_Parameters.Game_Name, userdata, foot, balloonHorSpeed, balloonVerSpeed, gamelevel);

            //2. initialize the "BFS_Zusammenfassung_List"
            bfsTaskSummaries = new List<BfsTaskSummary>();

            ////3. initialize the "BFS_Analysedaten_List"
            //BFS_Analysedaten_List = new List<BFS_Analysedaten>();

            //initialize and add the BFS_Zusammenfassung data into the ist
            for (int index = 0; index < bfsGameData.totalTasks; index++)
            {
                //string mission_name = "V1B1A" + (index + 1).ToString();
                string mission_name = (index + 1).ToString();
                PressureLevel mission_druck = PressureLevel.leicht;
                int mission_num = index + 1;//1,2.....24
                                            //the  mission level is different according to the related mission number.
                if (mission_num > 0 && mission_num <= 6)
                {
                    //when the version is short, the fifth task requires middle pressure; but in the other three versions, it needs high pressure.
                    if (gamelevel == Game.Level.shortV)
                    {
                        if (mission_num == 2 || mission_num == 4 || mission_num == 6)
                        {
                            mission_druck = PressureLevel.leicht;
                        }
                        else if (mission_num == 1 || mission_num == 3 || mission_num == 5)
                        {
                            mission_druck = PressureLevel.maessig;
                        }
                        else
                        {
                            //Debug.LogError("Wrong Mission Number: is" + mission_num);
                        }
                    }
                    else
                    {
                        if (mission_num == 2 || mission_num == 4 || mission_num == 6)
                        {
                            mission_druck = PressureLevel.leicht;
                        }
                        else if (mission_num == 1 || mission_num == 3)
                        {
                            mission_druck = PressureLevel.maessig;
                        }
                        else if (mission_num == 5)
                        {
                            mission_druck = PressureLevel.hoch;
                        }
                        else
                        {
                            //Debug.LogError("Wrong Mission Number: is" + mission_num);
                        }
                    }



                }
                else if (mission_num > 6 && mission_num <= 12)
                {
                    if (mission_num == 2 || mission_num == 4 || mission_num == 6 || mission_num == 8 || mission_num == 10 || mission_num == 12)
                    {
                        mission_druck = PressureLevel.leicht;
                    }
                    else if (mission_num == 1 || mission_num == 3 || mission_num == 7 || mission_num == 9)
                    {
                        mission_druck = PressureLevel.maessig;
                    }
                    else if (mission_num == 5 || mission_num == 11)
                    {
                        mission_druck = PressureLevel.hoch;
                    }
                    else
                    {
                        //Debug.LogError("Wrong Mission Number: is" + mission_num);
                    }
                }
                else if (mission_num > 12 && mission_num <= 24)
                {
                    if (mission_num - 12 == 2 || mission_num - 12 == 4 || mission_num - 12 == 6 || mission_num - 12 == 8 || mission_num - 12 == 10 || mission_num - 12 == 12)
                    {
                        mission_druck = PressureLevel.leicht;
                    }
                    else if (mission_num - 12 == 1 || mission_num - 12 == 3 || mission_num - 12 == 7 || mission_num - 12 == 9)
                    {
                        mission_druck = PressureLevel.maessig;
                    }
                    else if (mission_num - 12 == 5 || mission_num - 12 == 11)
                    {
                        mission_druck = PressureLevel.hoch;
                    }
                    else
                    {
                        //Debug.LogError("Wrong Mission Number: is" + mission_num);
                    }
                }
                else if (mission_num > 24 && mission_num <= 36)
                {
                    if (mission_num - 24 == 2 || mission_num - 24 == 4 || mission_num - 24 == 6 || mission_num - 24 == 8 || mission_num - 24 == 10 || mission_num - 24 == 12)
                    {
                        mission_druck = PressureLevel.leicht;
                    }
                    else if (mission_num - 24 == 1 || mission_num - 24 == 3 || mission_num - 24 == 7 || mission_num - 24 == 9)
                    {
                        mission_druck = PressureLevel.maessig;
                    }
                    else if (mission_num - 24 == 5 || mission_num - 24 == 11)
                    {
                        mission_druck = PressureLevel.hoch;
                    }
                    else
                    {
                        //Debug.LogError("Wrong Mission Number: is" + mission_num);
                    }
                }
                //add new BFS_Zusammenfassung to list
                BfsTaskSummary Bfs_zsf = new BfsTaskSummary();
                Bfs_zsf.BFS_Zusammenfassung_Init(userdata, mission_name, foot, mission_druck);
                bfsTaskSummaries.Add(Bfs_zsf);

                ////add new BFS_Mission_Analysedaten to list
                //BFS_Analysedaten Bfs_ayd = new BFS_Analysedaten();
                //Bfs_ayd.BFS_Analysedaten_Init(mission_name);
                //BFS_Analysedaten_List.Add(Bfs_ayd);
            }








        }


        private Vector3[] perfectlinePos;
        private Vector2[] upedgePos;
        private Vector2[] downedgePos;
        public void SaveBfsSkylineAndData(string savedFolder, bool append, ref Vector3[] perfectline_pos, ref Vector2[] upedge_pos, ref Vector2[] downedge_pos)
        {
            perfectlinePos = perfectline_pos;
            upedgePos = upedge_pos;
            downedgePos = downedge_pos;
            //finishCallback = callback;

            testDataFolder = savedFolder;
            appendSaving = append;

            Thread thread = new Thread(saveBfsData);
            thread.Start();
        }

        /// <summary>
        /// save the difficulty level of the current task
        /// </summary>
        /// <param name="df_levels">difficulty levels of all tasks</param>
        public void SaveDifficultyLevelPerTask(List<int> df_levels)
        {
            if (bfsTaskSummaries == null)
            {
                Debug.LogError("Error:  BFS_Data -> SaveDifficultyLevelPerTask -> bfsTaskSummaries is null");
            }
            else if (bfsTaskSummaries.Count != df_levels.Count)
            {
                Debug.LogError("Error:  BFS_Data -> SaveDifficultyLevelPerTask -> length of difficulty levels is invalid");
            }
            else
            {
                for (int i = 0; i < df_levels.Count; i++)
                {
                    bfsTaskSummaries[i].difficultyLevel = df_levels[i];
                }
            }
        }

        void saveBfsData()
        {
            //try
            //{
                formatBalloonRoute();
                dataSaveToCsvFiles();
                dataSaveInJsonForm();
            //}
            //catch(Exception e)
            //{
            //    //Error System.InvalidOperationException: Collection was modified; enumeration operation may not execute.

            //    Debug.LogError(e);
            //}

        }

        //public bool IsGameDataOk()
        //{
        //    if (this.bfsGameData != null)
        //    {
        //        if (this.bfsGameData.leftMtkMaxPre == 0 &&
        //            this.bfsGameData.leftMtkMinPre == 0 &&
        //            this.bfsGameData.leftCalMaxPre == 0 &&
        //            this.bfsGameData.leftCalMinPre == 0 &&
        //            this.bfsGameData.rightMtkMaxPre == 0 &&
        //            this.bfsGameData.rightMtkMinPre == 0 &&
        //            this.bfsGameData.rightCalMaxPre == 0 &&
        //            this.bfsGameData.rightCalMinPre == 0)
        //        {
        //            return false;
        //        }
        //    }
        //    return true;
        //}

        void formatBalloonRoute()
        {
            if (this.pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                if (this.bfsFrameRecords2 == null || this.bfsFrameRecords2.Count == 0)
                {
                    //Debug.LogError("this.BFS_Analysedaten_List is BFS_Data is empty!");
                }
                else
                {
                    for (int index = 0; index < this.bfsFrameRecords2.Count; index++)
                    {
                        BfsFrameRecord2 bfs_analysedaten = this.bfsFrameRecords2[index];
                        //Debug.Log("handle frame " + index);
                        //calculate the ideal position
                        for (int i = 0; i < perfectlinePos.Length - 1; i++)
                        {
                            if (bfs_analysedaten.balloonPositionX <= perfectlinePos[0].x)
                            {
                                bfs_analysedaten.balloonIdealPositionY = perfectlinePos[0].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > perfectlinePos[perfectlinePos.Length - 1].x)
                            {
                                bfs_analysedaten.balloonIdealPositionY = perfectlinePos[perfectlinePos.Length - 1].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > perfectlinePos[i].x && bfs_analysedaten.balloonPositionX <= perfectlinePos[i + 1].x)
                            {
                                bfs_analysedaten.balloonIdealPositionY = (perfectlinePos[i + 1].y - perfectlinePos[i].y) / (perfectlinePos[i + 1].x - perfectlinePos[i].x) * (bfs_analysedaten.balloonPositionX - perfectlinePos[i].x) + perfectlinePos[i].y;
                                break;
                            }
                        }
                        //reformat the upedge
                        for (int i = 0; i < upedgePos.Length - 1; i++)
                        {
                            if (bfs_analysedaten.balloonPositionX <= upedgePos[0].x)
                            {
                                bfs_analysedaten.upperBoundary = upedgePos[0].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > upedgePos[upedgePos.Length - 1].x)
                            {
                                bfs_analysedaten.upperBoundary = upedgePos[upedgePos.Length - 1].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > upedgePos[i].x && bfs_analysedaten.balloonPositionX <= upedgePos[i + 1].x)
                            {
                                bfs_analysedaten.upperBoundary = (upedgePos[i + 1].y - upedgePos[i].y) / (upedgePos[i + 1].x - upedgePos[i].x) * (bfs_analysedaten.balloonPositionX - upedgePos[i].x) + upedgePos[i].y;
                                break;
                            }
                        }
                        //reformat the downedge
                        for (int i = 0; i < downedgePos.Length - 1; i++)
                        {
                            if (bfs_analysedaten.balloonPositionX <= downedgePos[0].x)
                            {
                                bfs_analysedaten.lowerBoundary = downedgePos[0].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > downedgePos[downedgePos.Length - 1].x)
                            {
                                bfs_analysedaten.lowerBoundary = downedgePos[downedgePos.Length - 1].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > downedgePos[i].x && bfs_analysedaten.balloonPositionX <= downedgePos[i + 1].x)
                            {
                                bfs_analysedaten.lowerBoundary = (downedgePos[i + 1].y - downedgePos[i].y) / (downedgePos[i + 1].x - downedgePos[i].x) * (bfs_analysedaten.balloonPositionX - downedgePos[i].x) + downedgePos[i].y;
                                break;
                            }
                        }
                    }
                }
            } else
            {
                if (this.bfsFrameRecords1 == null || this.bfsFrameRecords1.Count == 0)
                {
                    //Debug.LogError("this.BFS_Analysedaten_List is BFS_Data is empty!");
                }
                else
                {
                    for (int index = 0; index < this.bfsFrameRecords1.Count; index++)
                    {
                        BfsFrameRecord1 bfs_analysedaten = this.bfsFrameRecords1[index];
                        //Debug.Log("handle frame " + index);
                        //calculate the ideal position
                        for (int i = 0; i < perfectlinePos.Length - 1; i++)
                        {
                            if (bfs_analysedaten.balloonPositionX <= perfectlinePos[0].x)
                            {
                                bfs_analysedaten.balloonIdealPositionY = perfectlinePos[0].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > perfectlinePos[perfectlinePos.Length - 1].x)
                            {
                                bfs_analysedaten.balloonIdealPositionY = perfectlinePos[perfectlinePos.Length - 1].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > perfectlinePos[i].x && bfs_analysedaten.balloonPositionX <= perfectlinePos[i + 1].x)
                            {
                                bfs_analysedaten.balloonIdealPositionY = (perfectlinePos[i + 1].y - perfectlinePos[i].y) / (perfectlinePos[i + 1].x - perfectlinePos[i].x) * (bfs_analysedaten.balloonPositionX - perfectlinePos[i].x) + perfectlinePos[i].y;
                                break;
                            }
                        }
                        //reformat the upedge
                        for (int i = 0; i < upedgePos.Length - 1; i++)
                        {
                            if (bfs_analysedaten.balloonPositionX <= upedgePos[0].x)
                            {
                                bfs_analysedaten.upperBoundary = upedgePos[0].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > upedgePos[upedgePos.Length - 1].x)
                            {
                                bfs_analysedaten.upperBoundary = upedgePos[upedgePos.Length - 1].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > upedgePos[i].x && bfs_analysedaten.balloonPositionX <= upedgePos[i + 1].x)
                            {
                                bfs_analysedaten.upperBoundary = (upedgePos[i + 1].y - upedgePos[i].y) / (upedgePos[i + 1].x - upedgePos[i].x) * (bfs_analysedaten.balloonPositionX - upedgePos[i].x) + upedgePos[i].y;
                                break;
                            }
                        }
                        //reformat the downedge
                        for (int i = 0; i < downedgePos.Length - 1; i++)
                        {
                            if (bfs_analysedaten.balloonPositionX <= downedgePos[0].x)
                            {
                                bfs_analysedaten.lowerBoundary = downedgePos[0].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > downedgePos[downedgePos.Length - 1].x)
                            {
                                bfs_analysedaten.lowerBoundary = downedgePos[downedgePos.Length - 1].y;
                                break;
                            }
                            else if (bfs_analysedaten.balloonPositionX > downedgePos[i].x && bfs_analysedaten.balloonPositionX <= downedgePos[i + 1].x)
                            {
                                bfs_analysedaten.lowerBoundary = (downedgePos[i + 1].y - downedgePos[i].y) / (downedgePos[i + 1].x - downedgePos[i].x) * (bfs_analysedaten.balloonPositionX - downedgePos[i].x) + downedgePos[i].y;
                                break;
                            }
                        }
                    }
                }
            }
            Debug.Log("skyline was saved...");
        }


        /// <summary>
        /// The following method is realized to update the parameters in BFS_SpielDaten, BFS_Zusammenfassung or even Analysedaten during Newstart
        /// </summary>
        //public void BFS_Data_Reset()
        //{
        //    bfsGameData.BFS_SpielDaten_Newstart_Update();

        //    foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
        //    {
        //        bfs_zsf.BFS_Zusammenfassung_Reset();
        //    }
        //    //foreach (BFS_Analysedaten Bfs_ayd in BFS_Analysedaten_List)
        //    //{
        //    //    Bfs_ayd.BFS_Analysedaten_Reset();
        //    //}
        //}


        /// <summary>
        /// This method is used to save the result of every smiley task. 
        /// </summary>
        /// <param name="Mission">the mission name</param>
        /// <param name="result_flag">the result</param>
        /// <returns></returns>
        public void BFS_Data_Mission_Result_Update(string Mission, bool result_flag)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    bfs_zsf.taskIsCompleted = result_flag;
                }
            }

        }

        public void BFS_Data_Mission_Collision_Duration_Update(string Mission, float collsion_duration)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    bfs_zsf.CollisionDuration = collsion_duration;
                }
            }

        }

        /// <summary>
        /// check whether a mission was succeed or failed
        /// </summary>
        /// <param name="Mission">the string of mission name</param>
        /// <returns></returns>
        public bool IsMissionSucceed(string Mission)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    Debug.Log(bfs_zsf.taskId + "?=" + Mission+ "  points: " + bfs_zsf.SmileyPoints);
                    return bfs_zsf.SmileyPoints>=12;
                }
            }
            return false;
        }


        public void BFS_Data_Mission_Main_Smiley_Collected(string Mission, float smileyDistanceX, float smileyDistanceY)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    bfs_zsf.MainSmileyCollectedDistanceX = smileyDistanceX;
                    bfs_zsf.MainSmileyCollectedDistanceY = smileyDistanceY;
                    bfs_zsf.SmileyPoints += 10;
                }
            }
        }

        public void BFS_Data_Mission_Sub_Smiley_Collected(string Mission, int smileyNo, float smileyDistanceX, float smileyDistanceY)
        {
            Debug.Log("Mission: " + Mission + " smileyNo: " + smileyNo);
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    bfs_zsf.SmileyPoints += 1;
                    switch (smileyNo)
                    {
                        case 1:
                            bfs_zsf.SubSmiley1CollectedDistanceX = smileyDistanceX;
                            bfs_zsf.SubSmiley1CollectedDistanceY = smileyDistanceY;
                            break;

                        case 2:
                            bfs_zsf.SubSmiley2CollectedDistanceX = smileyDistanceX;
                            bfs_zsf.SubSmiley2CollectedDistanceY = smileyDistanceY;
                            break;

                        case 3:
                            bfs_zsf.SubSmiley3CollectedDistanceX = smileyDistanceX;
                            bfs_zsf.SubSmiley3CollectedDistanceY = smileyDistanceY;
                            break;

                        default:
                            //Debug.LogError("wrong order no of sub smiley...");
                            break;
                    }

                }
            }
        }


        /// <summary>
        /// When the user collects the smiley, this mission will be registered as solved. BFS_Zusammenfassung.Abgeschlossen=true
        /// </summary>
        /// <param name="Mission"></param>
        /// <returns>if the user continuely solved two tasks, return a true flag to increase the speed of balloon; if not, return a false flag to decrease the speed</returns>
        public bool BFS_Data_Mission_Result_Checking(string Mission, int newstart_num)
        {
            int record_mission_num = 0;
            bool speed_increase_flag = false;
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    record_mission_num = bfsTaskSummaries.IndexOf(bfs_zsf);
                }
            }

            if (record_mission_num < 2)
            {
                speed_increase_flag = false;
            }
            else if (record_mission_num >= 2 && record_mission_num < bfsTaskSummaries.Count)
            {
                if (bfsTaskSummaries[record_mission_num].taskIsCompleted && bfsTaskSummaries[record_mission_num - 1].taskIsCompleted)
                {
                    //if the user continuely solved two tasks, and there were no collisions during these tasks, then increase the speed
                    switch (newstart_num)
                    {
                        case 0:
                            if (bfsTaskSummaries[record_mission_num].restart1 == 0 && bfsTaskSummaries[record_mission_num].trajectoryCorrection1 == 0 && bfsTaskSummaries[record_mission_num - 1].restart1 == 0 && bfsTaskSummaries[record_mission_num - 1].trajectoryCorrection1 == 0)
                            {
                                speed_increase_flag = true;
                            }
                            else
                            {
                                speed_increase_flag = false;
                            }
                            break;
                        case 1:
                            if (bfsTaskSummaries[record_mission_num].restart2 == 0 && bfsTaskSummaries[record_mission_num].trajectoryCorrection2 == 0 && bfsTaskSummaries[record_mission_num - 1].restart2 == 0 && bfsTaskSummaries[record_mission_num - 1].trajectoryCorrection2 == 0)
                            {
                                speed_increase_flag = true;
                            }
                            else
                            {
                                speed_increase_flag = false;
                            }
                            break;
                        case 2:
                            speed_increase_flag = false;
                            break;
                        case 3:
                            speed_increase_flag = false;
                            break;
                        default:
                            speed_increase_flag = false;
                            break;
                    }
                }
                else
                {
                    speed_increase_flag = false;

                }
            }
            else
            {
                speed_increase_flag = false;

            }

            return speed_increase_flag;
        }

        /// <summary>
        /// A method to record the corrections during game.
        /// when the new starting time is 0, then save the correction number in Korrektur1;
        /// when the new starting time is 1, then save the correction number in Korrektur2;
        /// ...
        /// </summary>
        /// <param name="Mission"></param>
        /// <param name="Korrektur_flag"></param>
        public void BFS_Data_Mission_Korrektur_Update(string Mission, bool Korrektur_flag)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    if (this.bfsGameData.totalRestarts == 0)
                    {
                        if (Korrektur_flag)
                        {
                            bfs_zsf.trajectoryCorrection1++;
                        }
                    }
                    else if (this.bfsGameData.totalRestarts == 1)
                    {
                        if (Korrektur_flag)
                        {
                            bfs_zsf.trajectoryCorrection2++;
                        }
                    }
                    else if (this.bfsGameData.totalRestarts == 2)
                    {
                        if (Korrektur_flag)
                        {
                            bfs_zsf.trajectoryCorrection3++;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// A method to record the restarting during game.
        /// when the new starting time is 0, then save the restarting number in Neustart1;
        /// when the new starting time is 1, then save the restarting number in Neustart2;
        /// ...
        /// </summary>
        /// <param name="Mission"></param>
        public void BFS_Data_Mission_Neustart_Update(string Mission)
        {
            this.bfsGameData.totalRestarts++;

            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    if (this.bfsGameData.totalRestarts == 1)
                    {
                        bfs_zsf.restart1++;
                    }
                    else if (this.bfsGameData.totalRestarts == 2)
                    {
                        bfs_zsf.restart2++;
                    }
                    else if (this.bfsGameData.totalRestarts == 3)
                    {
                        bfs_zsf.restart3++;
                    }
                }
            }
        }



        public void updateMissionMainSmileyData(string Mission, Vector3 mainSmileyPos)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    bfs_zsf.updateMissionMainSmileyData(mainSmileyPos);
                }
            }
        }

        public void updateMissionSubSmileyData(string Mission, Vector3 subSmileyPos)
        {
            foreach (BfsTaskSummary bfs_zsf in bfsTaskSummaries)
            {
                if (bfs_zsf.taskId == Mission)
                {
                    bfs_zsf.updateMissionSubSmileyData(subSmileyPos);
                }
            }
        }

        //public void BFS_Data_Mission_Framedata_Update(string Mission, float frame_time, float x, float ideal_y, float real_y)
        //{
        //    foreach (BFS_Analysedaten Bfs_ayd in BFS_Analysedaten_List)
        //    {
        //        if (Bfs_ayd.Aufgabe == Mission)
        //        {
        //            BFS_Frame_Analysedaten Bfs_frame_ayd = new BFS_Frame_Analysedaten();
        //            Bfs_frame_ayd.BFS_Frame_Analysedaten_Init(frame_time, x, ideal_y, real_y);
        //            Bfs_ayd.BFS_Frame_Analysedaten_List.Add(Bfs_frame_ayd);
        //        }
        //    }

        //}

        //save fbs data in a thread
        public bool save(string savedFolder, bool append)
        {
            try
            {
                testDataFolder = savedFolder;
                appendSaving = append;
                Thread saveThread = new Thread(dataSaveToCsvFiles);
                saveThread.Start();

                Thread saveJsonThread = new Thread(dataSaveInJsonForm);
                saveJsonThread.Start();

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                return false;
            }
        }

        //runnable method
        void dataSaveToCsvFiles()
        {
            Debug.Log("save data to csv files...");
            string footSide = bfsGameData.footArea.ToString();
            System.Text.StringBuilder sb_spieldaten = new StringBuilder();
            System.Text.StringBuilder sb_zaf = new StringBuilder();
            Score.BfsTaskSummary BFS_zsf = new BfsTaskSummary();
            System.Text.StringBuilder sb_als = new StringBuilder();

            //Spiel daten
            int index = 0;
            for (index = 0; index < bfsGameData.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = bfsGameData.GetType().GetProperties()[index];
                sb_spieldaten.Append(info.Name);
                index++;
                if (index < bfsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                else if (index == bfsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.AppendLine();
                }
            }
            //save the value
            
            for (index = 0; index < bfsGameData.GetType().GetProperties().Length; )
            {
                System.Reflection.PropertyInfo info = bfsGameData.GetType().GetProperties()[index];
                object value = info.GetValue(bfsGameData, null);
                sb_spieldaten.Append(value.ToString());
                index++;
                if (index < bfsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                //avoid to add a blank row in the end of the bfsGameData.csv
                //else if (index == BFS_spieldaten.GetType().GetProperties().Length)
                //{
                //    sb_spieldaten.AppendLine();
                //}
            }

            //zusammenfassung           
            for (index = 0; index < BFS_zsf.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = BFS_zsf.GetType().GetProperties()[index];
                sb_zaf.Append(info.Name);
                index++;
                if (index < BFS_zsf.GetType().GetProperties().Length)
                {
                    sb_zaf.Append(",");
                }
                else if (index == BFS_zsf.GetType().GetProperties().Length)
                {
                    sb_zaf.AppendLine();
                }
            }
            //save the value
            index = 0;
            for (int taskindex = 0; taskindex < bfsTaskSummaries.Count; taskindex ++)
            {
                Score.BfsTaskSummary BFS_zaf = bfsTaskSummaries[taskindex];
                for (index = 0; index < BFS_zaf.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = BFS_zaf.GetType().GetProperties()[index];
                    object value = info.GetValue(BFS_zaf, null);
                    sb_zaf.Append(value);
                    index++;
                    if (index < BFS_zaf.GetType().GetProperties().Length)
                    {
                        sb_zaf.Append(",");
                    }
                    else if (index == BFS_zaf.GetType().GetProperties().Length && taskindex < bfsTaskSummaries.Count - 1)
                    {
                        sb_zaf.AppendLine();
                    }
                }
            }

            if (this.pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                //analysedaten
                if (bfsFrameRecords2 == null || bfsFrameRecords2.Count == 0)
                {
                    Debug.LogError("BFS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < bfsFrameRecords2[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = bfsFrameRecords2[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < bfsFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == bfsFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }

                    for (int frameIndex = 0; frameIndex < bfsFrameRecords2.Count; frameIndex++)
                    {
                        Score.BfsFrameRecord2 Bfs_frame_als_data = bfsFrameRecords2[frameIndex];
                        for (index = 0; index < Bfs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Bfs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Bfs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Bfs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == Bfs_frame_als_data.GetType().GetProperties().Length && frameIndex < bfsFrameRecords2.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }
                }
            } else if (this.pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                //analysedaten
                if (bfsFrameRecords3 == null || bfsFrameRecords3.Count == 0)
                {
                    Debug.LogError("BFS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < bfsFrameRecords3[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = bfsFrameRecords3[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < bfsFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == bfsFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }

                    for (int frameIndex = 0; frameIndex < bfsFrameRecords3.Count; frameIndex++)
                    {
                        Score.BfsFrameRecord3 Bfs_frame_als_data = bfsFrameRecords3[frameIndex];
                        for (index = 0; index < Bfs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Bfs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Bfs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Bfs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == Bfs_frame_als_data.GetType().GetProperties().Length && frameIndex < bfsFrameRecords3.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }
                }
            }
            else
            {
                //analysedaten
                if (bfsFrameRecords1 == null || bfsFrameRecords1.Count == 0)
                {
                    Debug.LogError("BFS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < bfsFrameRecords1[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = bfsFrameRecords1[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < bfsFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == bfsFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }

                    for (int frameIndex = 0; frameIndex < bfsFrameRecords1.Count; frameIndex++)
                    {
                        Score.BfsFrameRecord1 Bfs_frame_als_data = bfsFrameRecords1[frameIndex];
                        for (index = 0; index < Bfs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Bfs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Bfs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Bfs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == Bfs_frame_als_data.GetType().GetProperties().Length && frameIndex < bfsFrameRecords1.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }
                }
            }

            /******************************************************************************************************************/
            //---------last part, save the string builder into file
            /******************************************************************************************************************/

            string foot = this.bfsGameData.footArea.ToString();
            Csv_IO.Save<String>(testDataFolder + Const.BALLOONGAMEFILENAME + Const.SETTING_DATA  + foot + Const.CSVFILE, sb_spieldaten.ToString());

            Csv_IO.Save<String>(testDataFolder + Const.BALLOONGAMEFILENAME + Const.TASK_SUMMARY + foot + Const.CSVFILE, sb_zaf.ToString());

            Csv_IO.Save<String>(testDataFolder + Const.BALLOONGAMEFILENAME + Const.FRAME_RECORD + foot + Const.CSVFILE, sb_als.ToString());
        }

        void dataSaveInJsonForm()
        {
            StringBuilder result = new StringBuilder();
            result.Append("{");
            result.Append("\"").Append("testId").Append("\":\"").Append(this.bfsGameData.GetTestId()).Append("\"").Append(",");
            result.Append("\"").Append("gameData").Append("\":").Append(JsonHelper.OneObjectToJSON<BfsGameData>(this.bfsGameData)).Append(",");
            result.Append("\"").Append("taskSummaries").Append("\":").Append(JsonHelper.ListToJSON<BfsTaskSummary>(this.bfsTaskSummaries, "items")).Append(",");

            if (this.pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<BfsFrameRecord2>(this.bfsFrameRecords2, "items"));
            } 
            else if (this.pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<BfsFrameRecord3>(this.bfsFrameRecords3, "items"));
            }
            else
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<BfsFrameRecord1>(this.bfsFrameRecords1, "items"));
            }
            result.Append("}");
            string foot = this.bfsGameData.footArea.ToString();
            JsonIO.save(testDataFolder + Const.BALLOONGAMEFILENAME + foot + Const.TXTFILE, result.ToString());
        }

    }

}

