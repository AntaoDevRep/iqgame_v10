using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Score
{
    public class FBS_Data
    {
        public FbsGameData fbsGameData = new FbsGameData();
        public List<FbsTaskSummary> fbsTaskSummaries = new List<FbsTaskSummary>();
        public List<FbsFrameRecord1> fbsFrameRecords1 = new List<FbsFrameRecord1>();
        public List<FbsFrameRecord2> fbsFrameRecords2 = new List<FbsFrameRecord2>();
        public List<FbsFrameRecord3> fbsFrameRecords3 = new List<FbsFrameRecord3>();
        private string saveFolderPath;
        private PressuresInput pressuresInputType;

        public FBS_Data()
        {
            saveFolderPath = "";
        }

        /// <summary>
        /// save the difficulty level of the current task
        /// </summary>
        /// <param name="df_levels">difficulty levels of all tasks</param>
        public void SaveDifficultyLevelPerTask(List<int> df_levels)
        {
            if (fbsTaskSummaries == null)
            {
                Debug.LogError("Error:  FBS_Data -> SaveDifficultyLevelPerTask -> fbsTaskSummaries is null");
            }
            else if (fbsTaskSummaries.Count != df_levels.Count)
            {
                Debug.LogError("Error:  FBS_Data -> SaveDifficultyLevelPerTask -> length of difficulty levels is invalid");
            }
            else
            {
                for (int i = 0; i < df_levels.Count; i++)
                {
                    fbsTaskSummaries[i].difficultyLevel = df_levels[i];
                }
            }
        }

        public void SetInputType(PressuresInput input)
        {
            pressuresInputType = input;
        }

        //save fbs data in a thread
        public bool save(string savedFolder)
        {
            try
            {
                saveFolderPath = savedFolder;
                Thread saveThread = new Thread(dataSave);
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
        void dataSave()
        {
            //Spiel daten
            System.Text.StringBuilder sb_spieldaten = new StringBuilder();
            int index = 0;
            for (index = 0; index < fbsGameData.GetType().GetProperties().Length;  )
            {
                System.Reflection.PropertyInfo info = fbsGameData.GetType().GetProperties()[index];
                sb_spieldaten.Append(info.Name);
                index++;
                if (index < fbsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                else if (index == fbsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.AppendLine();
                }
            }
            //save the value
            for (index = 0; index < fbsGameData.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = fbsGameData.GetType().GetProperties()[index];
                object value = info.GetValue(fbsGameData, null);
                sb_spieldaten.Append(value);
                index++;
                if (index < fbsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                // avoid to add a blank row in the end of the afsGameData.csv
                //else if (index == fbsGameData.GetType().GetProperties().Length)
                //{
                //    sb_spieldaten.AppendLine();
                //}
            }

            //zusammenfassung
            System.Text.StringBuilder sb_zaf = new StringBuilder();
            Score.FbsTaskSummary Fbs_zsf = new FbsTaskSummary();
            
            for (index = 0; index < Fbs_zsf.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = Fbs_zsf.GetType().GetProperties()[index];
                sb_zaf.Append(info.Name);
                index++;
                if (index < Fbs_zsf.GetType().GetProperties().Length)
                {
                    sb_zaf.Append(",");
                } else if (index == Fbs_zsf.GetType().GetProperties().Length)
                {
                    sb_zaf.AppendLine();
                }
            }
            //save the value
            for (int taskindex = 0; taskindex < fbsTaskSummaries.Count; taskindex++)
            {
                Score.FbsTaskSummary Fbs_zaf = fbsTaskSummaries[taskindex];
                for (index = 0; index < Fbs_zaf.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = Fbs_zaf.GetType().GetProperties()[index];
                    object value = info.GetValue(Fbs_zaf, null);
                    sb_zaf.Append(value);
                    index++;
                    if (index < Fbs_zaf.GetType().GetProperties().Length)
                    {
                        sb_zaf.Append(",");
                    }                     
                    // avoid to add a blank row in the end of the afsTaskSummaries.csv
                    else if (index == Fbs_zaf.GetType().GetProperties().Length && taskindex < fbsTaskSummaries.Count - 1)
                    {
                        sb_zaf.AppendLine();
                    }
                }
            }

            //analysedaten
            System.Text.StringBuilder sb_als = new StringBuilder();

            if (pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                if (fbsFrameRecords2 == null || fbsFrameRecords2.Count == 0)
                {
                    sb_als.Append("FBS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < fbsFrameRecords2[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = fbsFrameRecords2[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < fbsFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == fbsFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    index = 0;
                    for (int frameindex = 0; frameindex < fbsFrameRecords2.Count; frameindex++)
                    {
                        Score.FbsFrameRecord2 Fbs_frame_als_data = fbsFrameRecords2[frameindex];
                        for (index = 0; index < Fbs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Fbs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Fbs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Fbs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == Fbs_frame_als_data.GetType().GetProperties().Length && frameindex < fbsFrameRecords2.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }
                }
            }
            else if (pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                if (fbsFrameRecords3 == null || fbsFrameRecords3.Count == 0)
                {
                    sb_als.Append("FBS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < fbsFrameRecords3[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = fbsFrameRecords3[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < fbsFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == fbsFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    index = 0;
                    for (int frameindex = 0; frameindex < fbsFrameRecords3.Count; frameindex++)
                    {
                        Score.FbsFrameRecord3 Fbs_frame_als_data = fbsFrameRecords3[frameindex];
                        for (index = 0; index < Fbs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Fbs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Fbs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Fbs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == Fbs_frame_als_data.GetType().GetProperties().Length && frameindex < fbsFrameRecords3.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }
                }
            }
            else
            {
                if (fbsFrameRecords1 == null || fbsFrameRecords1.Count == 0)
                {
                    sb_als.Append("FBS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < fbsFrameRecords1[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = fbsFrameRecords1[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < fbsFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == fbsFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    index = 0;
                    for (int frameindex = 0; frameindex < fbsFrameRecords1.Count; frameindex++)
                    {
                        Score.FbsFrameRecord1 Fbs_frame_als_data = fbsFrameRecords1[frameindex];
                        for (index = 0; index < Fbs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Fbs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Fbs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Fbs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == Fbs_frame_als_data.GetType().GetProperties().Length && frameindex < fbsFrameRecords1.Count - 1)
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
            string CSV_filename_1 = "/" + "FBS-Sd.csv";
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_spieldaten.ToString());
            CSV_filename_1 = "/" + "FBS-Zf.csv";
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_zaf.ToString());
            CSV_filename_1 = "/" + "FBS-Ad.csv";
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_als.ToString());
        }

        void dataSaveInJsonForm()
        {
            StringBuilder result = new StringBuilder();
            result.Append("{");
            result.Append("\"").Append("testId").Append("\":\"").Append(this.fbsGameData.GetTestId()).Append("\"").Append(",");
            result.Append("\"").Append("gameData").Append("\":").Append(JsonHelper.OneObjectToJSON<FbsGameData>(this.fbsGameData)).Append(",");
            result.Append("\"").Append("taskSummaries").Append("\":").Append(JsonHelper.ListToJSON<FbsTaskSummary>(this.fbsTaskSummaries, "items")).Append(",");
            if (pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<FbsFrameRecord2>(this.fbsFrameRecords2, "items"));
            }
            else if (pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<FbsFrameRecord3>(this.fbsFrameRecords3, "items"));
            }
            else
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<FbsFrameRecord1>(this.fbsFrameRecords1, "items"));
            }
            result.Append("}");
            JsonIO.save(saveFolderPath + Const.COLORGAMEFILENAME + Const.TXTFILE, result.ToString());
        }

        /// <summary>
        /// caulculate the succeed tasks number
        /// </summary>
        /// <returns></returns>
        public int GetSucceedTasksNumber()
        {
            int number = 0;
            if (fbsTaskSummaries!= null)
            {
                foreach(FbsTaskSummary fbsTask in fbsTaskSummaries)
                {
                    if (fbsTask.taskIsCompleted)
                    {
                        number++;
                    }
                }
            }
            return number;
        }
    }

    /**
     * Spiel data: mainly contains the personal information of users, basic setting of game and even some thresholds for scoring
     */
    [Serializable]
    public class FbsGameData
    {
        private string testId { set; get; } // the test id of the proband
        public string version { set; get; }         // Test time of player
        public int totalTasks { set; get; }             // Total number of tasks
        public float zeroPressure { set; get; }                // Zero Pressure Threshold: the input pressure value when the player keeps relaxing of his feet.
        public float lowPressure { set; get; }            // Low Pressure Threshold
        public float highPressure { set; get; }             // High Pressure Threshold
        public float requiredExecutionTime { set; get; }

        // the max. and min. pressure thresholds from the calibration phase
        public float leftMtkMaxPre { set; get; } // max pressure during pressing on the -left forefoot- with full strength while sitting
        public float leftMtkMinPre { set; get; } // average pressure of the -left forefoot- during balanced sitting
        public float leftCalMaxPre { set; get; }  // max pressure during pressing on the -left heel- with full strength while sitting
        public float leftCalMinPre { set; get; }  // average pressure of the -left heel- during balanced sitting
        public float rightMtkMaxPre { set; get; }  // max pressure during pressing on the -right forefoot- with full strength while sitting
        public float rightMtkMinPre { set; get; }  // average pressure of the -right forefoot- during balanced sitting
        public float rightCalMaxPre { set; get; }  // max pressure during pressing on the -right heel- with full strength while sitting
        public float rightCalMinPre { set; get; }  // average pressure of the -right heel- during balanced sitting

        //   private float Zeilzeit_Halten { set; get; }          //
        //   private float Zeilzeit_Reaktion { set; get; }
        //   private float Zeilzeit_Freisetzung { set; get; }
        //   private float Erlauben_maxZeit_Reaktion { set; get; }
        //   private float Erlauben_maxZeit_Freisetzung { set; get; }

        public FbsGameData()
        {

        }

        public string GetTestId()
        {
            return testId;
        }

        public void Init(string spiel, string version, Game.PlayerData userData, int totalTasks, float requiredTaskDuration)
        {
            this.testId = userData.TestId;
            this.version = version;
            this.zeroPressure = PressureNormalizationThresholds.LOW_PRE_TASK_MIN;
            this.lowPressure = PressureNormalizationThresholds.LOW_PRE_TASK_MAX;
            this.highPressure = PressureNormalizationThresholds.HIGH_PRE_TASK_MAX;
            this.totalTasks = totalTasks;
            this.requiredExecutionTime = requiredTaskDuration;
        }

        public void initAfsCalibationThresholds(float mtkLeftMax, float mtkLeftMin, float calLeftMax, float calLeftMin, float mtkRechtsMax, float mtkRechtsMin, float calRechtsMax, float calRechtsMin)
        {
            this.leftMtkMaxPre = mtkLeftMax;
            this.leftMtkMinPre = mtkLeftMin;
            this.leftCalMaxPre = calLeftMax;
            this.leftCalMinPre = calLeftMin;
            this.rightMtkMaxPre = mtkRechtsMax;
            this.rightMtkMinPre = mtkRechtsMin;
            this.rightCalMaxPre = calRechtsMax;
            this.rightCalMinPre = calRechtsMin;
        }

    }


    [Serializable]
    public class FbsTaskSummary //Zusammenfassung
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }              //"V1B1A1" ... "V1B1A12"
        public string idealPreLeftFoot { set; get; }                //"leichter","maessiger" or "hoher" Druck
        public string idealPreRightFoot { set; get; }                //"leichter","maessiger" or "hoher" Druck
        public string leftFootArea { set; get; }          //"LV" or "RV"
        public string rightFootArea { set; get; }          //"LV" or "RV"
        public float reactionTimeLeftFoot { set; get; }             //Erfolg or Misserfolg
        public float reactionTimeRightFoot { set; get; }             //Erfolg or Misserfolg
        public float reactionTime { set; get; }             //Erfolg or Misserfolg
        public float executionTime { set; get; }             //
        public double pressureStandardDeviation { set; get; }
        public float errorTime { set; get; }             //
        public float errorTimeLeftFoot { set; get; }             //
        public float errorTimeRightFoot { set; get; }             //
        public float releaseTime { set; get; }
        public bool taskIsCompleted { set; get; }
        //public bool Reaktion_Auswertung { set; get; }
        //public bool Druck_Auswertung { set; get; }              //
        //public bool Koor_Auswertung { set; get; }
        //
        public int difficultyLevel { set; get; } // the difficulty level that changed with the player´s performance 

        public FbsTaskSummary()
        {

        }

        public FbsTaskSummary(string testID, FbsFeetOrder fbsFeetOrder)
        {
            this.testId = testID;
            this.taskId = fbsFeetOrder.TaskNum.ToString();
            this.idealPreLeftFoot = fbsFeetOrder.LeftFootOrder.FootPressure.ToString();
            this.idealPreRightFoot = fbsFeetOrder.RightFootOrder.FootPressure.ToString();
            this.leftFootArea = fbsFeetOrder.LeftFootOrder.FootRegion.ToString();
            this.rightFootArea = fbsFeetOrder.RightFootOrder.FootRegion.ToString();

            //if (fbsFeetOrder.TaskNum >= 1 && fbsFeetOrder.TaskNum <= 8)
            //{
            //    this.taskId = "V1D1A" + fbsFeetOrder.TaskNum.ToString();
            //}
            //else if (fbsFeetOrder.TaskNum >= 9 && fbsFeetOrder.TaskNum <= 16)
            //{
            //    this.taskId = "V1D2A" + (fbsFeetOrder.TaskNum - 8).ToString();
            //}
            //else if (fbsFeetOrder.TaskNum >= 17 && fbsFeetOrder.TaskNum <= 24)
            //{
            //    this.taskId = "V1D3A" + (fbsFeetOrder.TaskNum - 16).ToString();
            //}

            this.reactionTime = fbsFeetOrder.ReactionTime;
            this.executionTime = fbsFeetOrder.ExecutionTime;
            this.releaseTime = fbsFeetOrder.ReleaseTime;
            this.errorTimeLeftFoot = fbsFeetOrder.LeftFootOrder.ErrorTime;
            this.errorTimeRightFoot = fbsFeetOrder.RightFootOrder.ErrorTime;
            this.taskIsCompleted = fbsFeetOrder.Succeed;
            this.reactionTimeLeftFoot = fbsFeetOrder.LeftFootOrder.ReactionTime;
            this.reactionTimeRightFoot = fbsFeetOrder.RightFootOrder.ReactionTime;
            this.errorTime = fbsFeetOrder.ErrorTime;
            this.pressureStandardDeviation = 0.0f;//ignore
        }
    }


    [Serializable]
    public class FbsFrameRecord1 : ThorsisInsolesData
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }
        public float timeStamp { set; get; }
        public string status { set; get; }
        public float zeroPressureLeft { set; get; }
        public float idealPressureUpperLimitLeft { set; get; }
        public float idealPressureLowerLimitLeft { set; get; }
        public float zeroPressureRight { set; get; }
        public float idealPressureUpperLimitRight { set; get; }
        public float idealPressureLowerLimitRight { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public FbsFrameRecord1()
        {

        }


        public void Init(Game.PlayerData userData , string missions_name, float frame, string status, float leftMtk, float leftCal, float rightMtk, float rightCal, Sole.SoleData Soledata, float preScale)
        {
            if (missions_name == "" || missions_name == null)
            {
                //Debug.Log("Wrong Input of missions_name");
            }
            else
            {
                this.testId = userData.TestId;
                this.taskId = missions_name;
                this.timeStamp = frame;
                this.status = status;

                this.leftMtk1Pre = Soledata.GetLeftMtk1Pres();
                this.leftMtk2Pre = Soledata.GetLeftMtk2Pres();
                this.leftMtk3Pre = Soledata.GetLeftMtk3Pres();
                this.leftMtk4Pre = Soledata.GetLeftMtk4Pres();
                this.leftMtk5Pre = Soledata.GetLeftMtk5Pres();
                this.leftCal1Pre = Soledata.GetLeftC1Pres();
                this.leftCal2Pre = Soledata.GetLeftC2Pres();
                this.leftCal3Pre = Soledata.GetLeftC3Pres();
                this.leftCal4Pre = Soledata.GetLeftC4Pres();

                this.rightMtk1Pre = Soledata.GetRightMtk1Pres();
                this.rightMtk2Pre = Soledata.GetRightMtk2Pres();
                this.rightMtk3Pre = Soledata.GetRightMtk3Pres();
                this.rightMtk4Pre = Soledata.GetRightMtk4Pres();
                this.rightMtk5Pre = Soledata.GetRightMtk5Pres();
                this.rightCal1Pre = Soledata.GetRightC1Pres();
                this.rightCal2Pre = Soledata.GetRightC2Pres();
                this.rightCal3Pre = Soledata.GetRightC3Pres();
                this.rightCal4Pre = Soledata.GetRightC4Pres();

                this.leftMtkPre = leftMtk;
                this.leftCalPre = leftCal;
                this.rightMtkPre = rightMtk;
                this.rightCalPre = rightCal;
                this.pressureScale = preScale;

                this.leftSoleTemp = Soledata.GetfCurrentLeftSoleTemperature;
                this.leftSoleAmbientTemp = Soledata.GetfLeftInsoleEnvironmentTemperature;
                this.leftSoleAccelerationX = Soledata.GetLeftInsoleAcceX;
                this.leftSoleAccelerationY = Soledata.GetLeftInsoleAcceY;
                this.leftSoleAccelerationZ = Soledata.GetLeftInsoleAcceZ;

                this.rightSoleTemp = Soledata.GetfCurrentRightSoleTemperature;
                this.rightSoleAmbientTemp = Soledata.GetfRightInsoleEnvironmentTemperature;
                this.rightSoleAccelerationX = Soledata.GetRightInsoleAcceX;
                this.rightSoleAccelerationY = Soledata.GetRightInsoleAcceY;
                this.rightSoleAccelerationZ = Soledata.GetRightInsoleAcceZ;
            }


        }

        public void updateTaskOrders(FbsFeetOrder CurrentTaskOrder)
        {
            this.zeroPressureLeft = CurrentTaskOrder.LeftFootOrder.ZeroPreThreshold;
            this.idealPressureUpperLimitLeft = CurrentTaskOrder.LeftFootOrder.MaxPreThreshold;
            this.idealPressureLowerLimitLeft = CurrentTaskOrder.LeftFootOrder.MinPreThreshold;
            this.zeroPressureLeft = CurrentTaskOrder.RightFootOrder.ZeroPreThreshold;
            this.idealPressureUpperLimitRight = CurrentTaskOrder.RightFootOrder.MaxPreThreshold;
            this.idealPressureLowerLimitRight = CurrentTaskOrder.RightFootOrder.MinPreThreshold;
        }



        //public void FBS_Analysedaten_Init(string missions_name, Score.FBS_MissionData Fbs_Missiondata)
        //{
        //    this.Aufgabe = missions_name;
        //    FBS_Frame_Analysedaten_List.Clear();

        //    if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count == 0)
        //    {
        //        foreach (Vector2 value_vet2 in Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List)
        //        {
        //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
        //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, value_vet2.y, Fbs_Missiondata.LeftFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.LeftFoot_Command.Ideal_Max_Druck, 0.0f, 0.0f, 0.0f);
        //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
        //        }
        //    }
        //    else if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count == 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count != 0)
        //    {
        //        foreach (Vector2 value_vet2 in Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List)
        //        {
        //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
        //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, 0.0f, 0.0f, 0.0f, value_vet2.y, Fbs_Missiondata.RightFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.RightFoot_Command.Ideal_Max_Druck);
        //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
        //        }
        //    }
        //    else if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count == Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count)
        //    {
        //        foreach (Vector2 value_vet2 in Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List)
        //        {
        //            int index = Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.IndexOf(value_vet2);
        //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
        //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, value_vet2.y, Fbs_Missiondata.LeftFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.LeftFoot_Command.Ideal_Max_Druck, Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List[index].y, Fbs_Missiondata.RightFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.RightFoot_Command.Ideal_Max_Druck);
        //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
        //        }
        //    }



        //}



    }

    [Serializable]
    public class FbsFrameRecord2 : IeeInsolesData
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }
        public float timeStamp { set; get; }
        public string status { set; get; }
        public float zeroPressureLeft { set; get; }
        public float idealPressureUpperLimitLeft { set; get; }
        public float idealPressureLowerLimitLeft { set; get; }
        public float zeroPressureRight { set; get; }
        public float idealPressureUpperLimitRight { set; get; }
        public float idealPressureLowerLimitRight { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public FbsFrameRecord2()
        {

        }


        public void Init(Game.PlayerData userData, string missions_name, float frame, string status, float leftMtk, float leftCal, float rightMtk, float rightCal, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight, float preScale)
        {
            if (missions_name == "" || missions_name == null)
            {
                //Debug.Log("Wrong Input of missions_name");
            }
            else
            {
                this.testId = userData.TestId;
                this.taskId = missions_name;
                this.timeStamp = frame;
                this.status = status;

                this.leftMtkPre = leftMtk;
                this.leftCalPre = leftCal;
                this.rightMtkPre = rightMtk;
                this.rightCalPre = rightCal;
                this.pressureScale = preScale;

                //this.leftMac = ieeSoleDataLeft.mac;
                this.leftHalluxPre = ieeSoleDataLeft.halluxPre;
                this.leftToesPre = ieeSoleDataLeft.toesPre;
                this.leftMet1Pre = ieeSoleDataLeft.met1Pre;
                this.leftMet3Pre = ieeSoleDataLeft.met3Pre;
                this.leftMet5Pre = ieeSoleDataLeft.met5Pre;
                this.leftArchPre = ieeSoleDataLeft.archPre;
                this.leftHeelLPre = ieeSoleDataLeft.heelLPre;
                this.leftHeelRPre = ieeSoleDataLeft.heelRPre;
                this.leftAccX = ieeSoleDataLeft.accX;
                this.leftAccY = ieeSoleDataLeft.accY;
                this.leftAccZ = ieeSoleDataLeft.accZ;
                this.leftMagX = ieeSoleDataLeft.magX;
                this.leftMagY = ieeSoleDataLeft.magY;
                this.leftMagZ = ieeSoleDataLeft.magZ;
                this.leftGyroX = ieeSoleDataLeft.gyroX;
                this.leftGyroY = ieeSoleDataLeft.gyroY;
                this.leftGyroZ = ieeSoleDataLeft.gyroZ;
                this.leftTemp = ieeSoleDataLeft.temp;

                //this.rightMac = ieeSoleDataRight.mac;
                this.rightHalluxPre = ieeSoleDataRight.halluxPre;
                this.rightToesPre = ieeSoleDataRight.toesPre;
                this.rightMet1Pre = ieeSoleDataRight.met1Pre;
                this.rightMet3Pre = ieeSoleDataRight.met3Pre;
                this.rightMet5Pre = ieeSoleDataRight.met5Pre;
                this.rightArchPre = ieeSoleDataRight.archPre;
                this.rightHeelLPre = ieeSoleDataRight.heelLPre;
                this.rightHeelRPre = ieeSoleDataRight.heelRPre;
                this.rightAccX = ieeSoleDataRight.accX;
                this.rightAccY = ieeSoleDataRight.accY;
                this.rightAccZ = ieeSoleDataRight.accZ;
                this.rightMagX = ieeSoleDataRight.magX;
                this.rightMagY = ieeSoleDataRight.magY;
                this.rightMagZ = ieeSoleDataRight.magZ;
                this.rightGyroX = ieeSoleDataRight.gyroX;
                this.rightGyroY = ieeSoleDataRight.gyroY;
                this.rightGyroZ = ieeSoleDataRight.gyroZ;
                this.rightTemp = ieeSoleDataRight.temp;
            }


        }

        public void updateTaskOrders(FbsFeetOrder CurrentTaskOrder)
        {
            this.zeroPressureLeft = CurrentTaskOrder.LeftFootOrder.ZeroPreThreshold;
            this.idealPressureUpperLimitLeft = CurrentTaskOrder.LeftFootOrder.MaxPreThreshold;
            this.idealPressureLowerLimitLeft = CurrentTaskOrder.LeftFootOrder.MinPreThreshold;
            this.zeroPressureLeft = CurrentTaskOrder.RightFootOrder.ZeroPreThreshold;
            this.idealPressureUpperLimitRight = CurrentTaskOrder.RightFootOrder.MaxPreThreshold;
            this.idealPressureLowerLimitRight = CurrentTaskOrder.RightFootOrder.MinPreThreshold;
        }



        //public void FBS_Analysedaten_Init(string missions_name, Score.FBS_MissionData Fbs_Missiondata)
        //{
        //    this.Aufgabe = missions_name;
        //    FBS_Frame_Analysedaten_List.Clear();

        //    if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count == 0)
        //    {
        //        foreach (Vector2 value_vet2 in Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List)
        //        {
        //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
        //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, value_vet2.y, Fbs_Missiondata.LeftFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.LeftFoot_Command.Ideal_Max_Druck, 0.0f, 0.0f, 0.0f);
        //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
        //        }
        //    }
        //    else if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count == 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count != 0)
        //    {
        //        foreach (Vector2 value_vet2 in Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List)
        //        {
        //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
        //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, 0.0f, 0.0f, 0.0f, value_vet2.y, Fbs_Missiondata.RightFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.RightFoot_Command.Ideal_Max_Druck);
        //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
        //        }
        //    }
        //    else if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count == Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count)
        //    {
        //        foreach (Vector2 value_vet2 in Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List)
        //        {
        //            int index = Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.IndexOf(value_vet2);
        //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
        //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, value_vet2.y, Fbs_Missiondata.LeftFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.LeftFoot_Command.Ideal_Max_Druck, Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List[index].y, Fbs_Missiondata.RightFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.RightFoot_Command.Ideal_Max_Druck);
        //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
        //        }
        //    }



        //}



    }


    [Serializable]
    public class FbsFrameRecord3 : ThorsisInsolesDataV2
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }
        public float timeStamp { set; get; }
        public string status { set; get; }
        public float zeroPressureLeft { set; get; }
        public float idealPressureUpperLimitLeft { set; get; }
        public float idealPressureLowerLimitLeft { set; get; }
        public float zeroPressureRight { set; get; }
        public float idealPressureUpperLimitRight { set; get; }
        public float idealPressureLowerLimitRight { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public FbsFrameRecord3()
        {

        }


        public void Init(Game.PlayerData userData, string missions_name, float frame, string status, float leftMtk, float leftCal, float rightMtk, float rightCal, Sole.SoleData2 Soledata, float preScale)
        {
            if (missions_name == "" || missions_name == null)
            {
                //Debug.Log("Wrong Input of missions_name");
            }
            else
            {
                this.testId = userData.TestId;
                this.taskId = missions_name;
                this.timeStamp = frame;
                this.status = status;

                this.leftMtk1Pre = Soledata.GetLeftMtk1Pres();
                this.leftMtk2Pre = Soledata.GetLeftMtk2Pres();
                this.leftMtk3Pre = Soledata.GetLeftMtk3Pres();
                this.leftMtk4Pre = Soledata.GetLeftMtk4Pres();
                this.leftMtk5Pre = Soledata.GetLeftMtk5Pres();
                this.leftMtk6Pre = Soledata.GetLeftMtk6Pres();
                this.leftCal1Pre = Soledata.GetLeftC1Pres();
                this.leftCal2Pre = Soledata.GetLeftC2Pres();
                this.leftCal3Pre = Soledata.GetLeftC3Pres();
                this.leftCal4Pre = Soledata.GetLeftC4Pres();

                this.rightMtk1Pre = Soledata.GetRightMtk1Pres();
                this.rightMtk2Pre = Soledata.GetRightMtk2Pres();
                this.rightMtk3Pre = Soledata.GetRightMtk3Pres();
                this.rightMtk4Pre = Soledata.GetRightMtk4Pres();
                this.rightMtk5Pre = Soledata.GetRightMtk5Pres();
                this.rightMtk6Pre = Soledata.GetRightMtk6Pres();
                this.rightCal1Pre = Soledata.GetRightC1Pres();
                this.rightCal2Pre = Soledata.GetRightC2Pres();
                this.rightCal3Pre = Soledata.GetRightC3Pres();
                this.rightCal4Pre = Soledata.GetRightC4Pres();

                this.leftMtkPre = leftMtk;
                this.leftCalPre = leftCal;
                this.rightMtkPre = rightMtk;
                this.rightCalPre = rightCal;
                this.pressureScale = preScale;

                this.leftSoleAmbientTemp = Soledata.GetfLeftInsoleEnvironmentTemperature;
                this.leftSoleAccelerationX = Soledata.GetLeftInsoleAcceX;
                this.leftSoleAccelerationY = Soledata.GetLeftInsoleAcceY;
                this.leftSoleAccelerationZ = Soledata.GetLeftInsoleAcceZ;

                this.rightSoleAmbientTemp = Soledata.GetfRightInsoleEnvironmentTemperature;
                this.rightSoleAccelerationX = Soledata.GetRightInsoleAcceX;
                this.rightSoleAccelerationY = Soledata.GetRightInsoleAcceY;
                this.rightSoleAccelerationZ = Soledata.GetRightInsoleAcceZ;
            }


        }

        public void updateTaskOrders(FbsFeetOrder CurrentTaskOrder)
        {
            this.zeroPressureLeft = CurrentTaskOrder.LeftFootOrder.ZeroPreThreshold;
            this.idealPressureUpperLimitLeft = CurrentTaskOrder.LeftFootOrder.MaxPreThreshold;
            this.idealPressureLowerLimitLeft = CurrentTaskOrder.LeftFootOrder.MinPreThreshold;
            this.zeroPressureLeft = CurrentTaskOrder.RightFootOrder.ZeroPreThreshold;
            this.idealPressureUpperLimitRight = CurrentTaskOrder.RightFootOrder.MaxPreThreshold;
            this.idealPressureLowerLimitRight = CurrentTaskOrder.RightFootOrder.MinPreThreshold;
        }
    }

    /**The FBS_Analysedaten class for old insole because the new insole has different sensors number **/
    //public class FBS_Analysedaten //
    //{
    //    public string Spieler_ID { set; get; }                   //"P01"
    //    public string Spieler_Testzeit { set; get; }      //"9:26 09-01-2017"
    //    public string Aufgabe { set; get; }
    //    public float Frame { set; get; }
    //    public float Druck_L_D1 { set; get; }
    //    public float Druck_L_MTK1 { set; get; }
    //    public float Druck_L_MTK2 { set; get; }
    //    public float Druck_L_MTK3 { set; get; }
    //    public float Druck_L_MTK4 { set; get; }
    //    public float Druck_L_MTK5 { set; get; }
    //    public float Druck_L_L { set; get; }
    //    public float Druck_L_C { set; get; }
    //    public float Druck_R_D1 { set; get; }
    //    public float Druck_R_MTK1 { set; get; }
    //    public float Druck_R_MTK2 { set; get; }
    //    public float Druck_R_MTK3 { set; get; }
    //    public float Druck_R_MTK4 { set; get; }
    //    public float Druck_R_MTK5 { set; get; }
    //    public float Druck_R_L { set; get; }
    //    public float Druck_R_C { set; get; }
    //    public float Druck_R_VF { set; get; }
    //    public float Druck_R_HF { set; get; }
    //    public float Druck_L_VF { set; get; }
    //    public float Druck_L_HF { set; get; }



    //    public FBS_Analysedaten()
    //    {

    //    }


    //    public void FBS_Analysedaten_Init(string Player_ID, string Player_testtime, string missions_name, float frame, Sole.SoleData Soledata)
    //    {
    //        if (missions_name == "" || missions_name == null)
    //        {
    //            //Debug.Log("Wrong Input of missions_name");
    //        }
    //        else
    //        {
    //            this.Spieler_ID = Player_ID;
    //            this.Spieler_Testzeit = Player_testtime;
    //            this.Aufgabe = missions_name;
    //            this.Frame = frame;
    //            foreach (Sole.SoleSensorData Solesensordata in Soledata.GetlSensorDataList)
    //            {
    //                if (Solesensordata.Get_sSensorID == "D1-Right")
    //                {
    //                    this.Druck_R_D1 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK1-Right")
    //                {
    //                    this.Druck_R_MTK1 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK2-Right")
    //                {
    //                    this.Druck_R_MTK2 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK3-Right")
    //                {
    //                    this.Druck_R_MTK3 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK4-Right")
    //                {
    //                    this.Druck_R_MTK4 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK5-Right")
    //                {
    //                    this.Druck_R_MTK5 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "Lateral-Right")
    //                {
    //                    this.Druck_R_L = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C-Right")
    //                {
    //                    this.Druck_R_C = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "D1-Left")
    //                {
    //                    this.Druck_L_D1 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK1-Left")
    //                {
    //                    this.Druck_L_MTK1 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK2-Left")
    //                {
    //                    this.Druck_L_MTK2 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK3-Left")
    //                {
    //                    this.Druck_L_MTK3 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK4-Left")
    //                {
    //                    this.Druck_L_MTK4 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "MTK5-Left")
    //                {
    //                    this.Druck_L_MTK5 = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "Lateral-Left")
    //                {
    //                    this.Druck_L_L = Solesensordata.Get_fSensorForce;
    //                }
    //                else if (Solesensordata.Get_sSensorID == "C-Left")
    //                {
    //                    this.Druck_L_C = Solesensordata.Get_fSensorForce;
    //                }
    //            }
    //            this.Druck_L_VF = Soledata.GetLeftFrontAverageValue;
    //            this.Druck_L_HF = Soledata.GetLeftBackAverageValue;
    //            this.Druck_R_VF = Soledata.GetRightFrontAverageValue;
    //            this.Druck_R_HF = Soledata.GetRightBackAverageValue;


    //        }


    //    }



    //    //public void FBS_Analysedaten_Init(string missions_name, Score.FBS_MissionData Fbs_Missiondata)
    //    //{
    //    //    this.Aufgabe = missions_name;
    //    //    FBS_Frame_Analysedaten_List.Clear();

    //    //    if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count == 0)
    //    //    {
    //    //        foreach (Vector2 value_vet2 in Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List)
    //    //        {
    //    //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
    //    //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, value_vet2.y, Fbs_Missiondata.LeftFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.LeftFoot_Command.Ideal_Max_Druck, 0.0f, 0.0f, 0.0f);
    //    //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
    //    //        }
    //    //    }
    //    //    else if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count == 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count != 0)
    //    //    {
    //    //        foreach (Vector2 value_vet2 in Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List)
    //    //        {
    //    //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
    //    //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, 0.0f, 0.0f, 0.0f, value_vet2.y, Fbs_Missiondata.RightFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.RightFoot_Command.Ideal_Max_Druck);
    //    //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
    //    //        }
    //    //    }
    //    //    else if (Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count != 0 && Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.Count == Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List.Count)
    //    //    {
    //    //        foreach (Vector2 value_vet2 in Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List)
    //    //        {
    //    //            int index = Fbs_Missiondata.LeftFoot_Command.GetSList_PressureValue_List.IndexOf(value_vet2);
    //    //            FBS_Frame_Analysedaten Fbs_frame_analysedaten = new FBS_Frame_Analysedaten();
    //    //            Fbs_frame_analysedaten.FBS_Frame_Analysedaten_Init(value_vet2.x, value_vet2.y, Fbs_Missiondata.LeftFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.LeftFoot_Command.Ideal_Max_Druck, Fbs_Missiondata.RightFoot_Command.GetSList_PressureValue_List[index].y, Fbs_Missiondata.RightFoot_Command.Ideal_Min_Druck, Fbs_Missiondata.RightFoot_Command.Ideal_Max_Druck);
    //    //            FBS_Frame_Analysedaten_List.Add(Fbs_frame_analysedaten);
    //    //        }
    //    //    }



    //    //}



    //}

    //public class FBS_Frame_Analysedaten
    //{
    //    public float Frame { set; get; }
    //    public float Druck_links { set; get; }
    //    public float Zieldruck_links_min { set; get; }
    //    public float Zieldruck_links_max { set; get; }
    //    public float Druck_rechts { set; get; }
    //    public float Zieldruck_rechts_min { set; get; }
    //    public float Zieldruck_rechts_max { set; get; }

    //    public FBS_Frame_Analysedaten()
    //    {
    //        Frame = 0.0f;
    //        Druck_links = 0.0f;
    //        Zieldruck_links_min = 0.0f;
    //        Zieldruck_links_max = 0.0f;
    //        Druck_rechts = 0.0f;
    //        Zieldruck_rechts_min = 0.0f;
    //        Zieldruck_rechts_max = 0.0f;
    //    }

    //    public void FBS_Frame_Analysedaten_Init(float frame_time, float d_lf, float zd_lf_min, float zd_lf_max, float d_rf, float zd_rf_min, float zd_rf_max)
    //    {
    //        Frame = frame_time;
    //        Druck_links = d_lf;
    //        Zieldruck_links_min = zd_lf_min;
    //        Zieldruck_links_max = zd_lf_max;
    //        Druck_rechts = d_rf;
    //        Zieldruck_rechts_min = zd_rf_min;
    //        Zieldruck_rechts_max = zd_rf_max;
    //    }
    //}
}

