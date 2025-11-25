using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Score
{
    public class JumpScoreData     {

        public JumpGameData jumpGameData = new JumpGameData();
        public List<JumpTaskSummary> jumpTaskSummaries = new List<JumpTaskSummary>();
        public List<JumpFrameRecord1> jumpFrameRecords1 = new List<JumpFrameRecord1>();
        public List<JumpFrameRecord2> jumpFrameRecords2 = new List<JumpFrameRecord2>();
        public List<JumpFrameRecord3> jumpFrameRecords3 = new List<JumpFrameRecord3>();
        private string saveFolderPath;
        private PressuresInput pressuresInputType;

        public JumpScoreData()
        {
            saveFolderPath = "";
        }

        public void SetInputType(PressuresInput input)
        {
            pressuresInputType = input;
        }

        public void UpdateTaskDateList(JumpTaskSummary jumpTaskData)
        {
            this.jumpTaskSummaries.Add(jumpTaskData);
        }

        public JumpTaskSummary GetCurrentTaskData(int jump)
        {
            if (jumpTaskSummaries == null || jumpTaskSummaries.Count == 0)
            {
                return null;
            }
            else
            {
                foreach(JumpTaskSummary taskSummary in jumpTaskSummaries)
                {
                    if (taskSummary.jumpNo == jump)
                    {
                        return taskSummary;
                    }
                }
                return null;
            }
        }

        public void JumpTaskUpdateByJumping(int task, int jump, float realPressure)
        {
            Debug.Log("JumpTaskUpdateByJumping:  task " + task + "  jump " + jump);

            if (jumpTaskSummaries == null || jumpTaskSummaries.Count == 0)
            {
                Debug.LogError("jumpTaskSummaries == null || jumpTaskSummaries.Count == 0");
            }
            else
            {
                bool jumpDataFound = false;
                foreach (JumpTaskSummary taskSummary in jumpTaskSummaries)
                {
                    if (taskSummary.jumpNo == jump)
                    {
                        jumpDataFound = true;

                        if (taskSummary.jumpedTo == "WaterPlane")
                        {
                            Debug.Log("skip to save the jump data since the game is newly initialized...");
                        }
                        else
                        {
                            taskSummary.JumpTaskUpdateByJumping(task, jump, realPressure);
                            break;
                        }
                    }
                }
                if (!jumpDataFound)
                {
                    Debug.LogError("could not find the last jump data with id -> " + jump);
                }
            }
        }

        public void JumpTaskUpdateByCollision(int task, int jump, float jumpedDistance, int retries, string jumpedTo)
        {
            Debug.Log("JumpTaskUpdateByCollision:  task " + task + "  jump " + jump);
            if (jumpTaskSummaries == null || jumpTaskSummaries.Count == 0)
            {
                Debug.LogError("jumpTaskSummaries == null || jumpTaskSummaries.Count == 0");
            }
            else
            {
                bool jumpDataFound = false;

                foreach (JumpTaskSummary taskSummary in jumpTaskSummaries)
                {
                    if (taskSummary.jumpNo == jump)
                    {
                        jumpDataFound = true;

                        if (taskSummary.jumpedTo == "WaterPlane")
                        {
                            Debug.Log("skip to save the jump data since the game is newly initialized...");
                        }
                        else
                        {
                            taskSummary.JumpTaskUpdateByCollision(task, jump, jumpedDistance, retries, jumpedTo);
                            break;
                        }
                    }
                }
                if (!jumpDataFound)
                {
                    Debug.LogError("could not find the last jump data with id -> " + jump);
                }
            }
        }

        public void JumpTaskUpdateByReachingHome()
        {

        }

        /// <summary>
        /// save the difficulty level of the current task
        /// </summary>
        /// <param name="df_levels">difficulty levels of all tasks</param>
        public void SaveDifficultyLevelPerTask(List<int> df_levels)
        {
            if (jumpTaskSummaries == null)
            {
                Debug.LogError("Error:  JPS_Data -> SaveDifficultyLevelPerTask -> jumpTaskSummaries is null");
            }
            else if (jumpTaskSummaries.Count != df_levels.Count)
            {
                Debug.LogError("Error:  JPS_Data -> SaveDifficultyLevelPerTask -> length of difficulty levels is invalid");
            }
            else
            {
                for (int i = 0; i < df_levels.Count; i++)
                {
                    jumpTaskSummaries[i].difficultyLevel = df_levels[i];
                }
            }
        }

        public void deleteInvalidJumpData()
        {
            if (jumpTaskSummaries == null || jumpTaskSummaries.Count == 0)
            {
                Debug.LogError("jumpTaskSummaries == null || jumpTaskSummaries.Count == 0");
            }
            else
            {
                List<int> indexs = new List<int>();
                foreach (JumpTaskSummary taskSummary in jumpTaskSummaries)
                {
                    if (taskSummary.jumpedDistance == 0 && taskSummary.repeatNo == 0
                            && taskSummary.realPressure == 0 /*&& taskSummary.jumpedTo == null*/)
                    {
                        indexs.Add(jumpTaskSummaries.IndexOf(taskSummary));
                    }
                    //else if (taskSummary.realPressure == 0 && taskSummary.jumpedTo == "SameStage")
                    //{
                    //    indexs.Add(jumpTaskSummaries.IndexOf(taskSummary));
                    //}
                }

                if (indexs.Count > 0)
                {
                    for (int i = indexs.Count - 1; i >=0; i--)
                    {
                        Debug.Log("delete task summary with taskId: " + jumpTaskSummaries[indexs[i]].taskId + "  jumpId" + jumpTaskSummaries[indexs[i]].jumpNo);
                        jumpTaskSummaries.RemoveAt(indexs[i]);
                    }
                }                
            }
        }

        public void optimizeId()
        {
            if (jumpTaskSummaries == null || jumpTaskSummaries.Count == 0)
            {
                Debug.LogError("jumpTaskSummaries == null || jumpTaskSummaries.Count == 0");
            }
            else
            {
                for (int i=0; i < jumpTaskSummaries.Count; i ++)
                {
                    jumpTaskSummaries[i].jumpNo++;
                    jumpTaskSummaries[i].taskId++;
                }

            }
        }

        //save fbs data in a thread
        public bool save(string savedFolder)
        {
            try
            {
                saveFolderPath = savedFolder;
                Thread saveThread = new Thread(save);
                saveThread.Start();

                //Thread saveJsonThread = new Thread(dataSaveInJsonForm);
                //saveJsonThread.Start();

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                return false;
            }
        }

        void save()
        {
            deleteInvalidJumpData();
            optimizeId();
            dataSave();
            dataSaveInJsonForm();
        }

        //runnable thread method
        void dataSave()
        {
            //Spiel daten
            System.Text.StringBuilder sb_spieldaten = new StringBuilder();
            int index = 0;
            for (index = 0; index < jumpGameData.GetType().GetProperties().Length; )
            {
                System.Reflection.PropertyInfo info = jumpGameData.GetType().GetProperties()[index];
                sb_spieldaten.Append(info.Name);
                index++;
                if (index < jumpGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                else if (index == jumpGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.AppendLine();
                }
            }
            //save the value
           
            for (index = 0; index < jumpGameData.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = jumpGameData.GetType().GetProperties()[index];
                object value = info.GetValue(jumpGameData, null);
                sb_spieldaten.Append(value);
                index++;
                if (index < jumpGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                //avoid to add a blank row in the end of the jumpGameData.csv
                //else if (index == jumpGameData.GetType().GetProperties().Length)
                //{
                //    sb_spieldaten.AppendLine();
                //}
            }

            //zusammenfassung
            System.Text.StringBuilder sb_zaf = new StringBuilder();
            Score.JumpTaskSummary taskScore = new JumpTaskSummary();
            for (index = 0; index < taskScore.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = taskScore.GetType().GetProperties()[index];
                sb_zaf.Append(info.Name);
                index++;
                if (index < taskScore.GetType().GetProperties().Length)
                {
                    sb_zaf.Append(",");
                }
                else if (index == taskScore.GetType().GetProperties().Length)
                {
                    sb_zaf.AppendLine();
                }
            }
            //save the value
            
            for (int taskindex = 0; taskindex < this.jumpTaskSummaries.Count; taskindex ++  )
            {
                Score.JumpTaskSummary singleTaskScore = this.jumpTaskSummaries[taskindex];
                for (index = 0; index < singleTaskScore.GetType().GetProperties().Length;)
                {
                    System.Reflection.PropertyInfo info = singleTaskScore.GetType().GetProperties()[index];
                    object value = info.GetValue(singleTaskScore, null);
                    sb_zaf.Append(value);
                    index++;
                    if (index < taskScore.GetType().GetProperties().Length)
                    {
                        sb_zaf.Append(",");
                    }
                    // avoid to add a blank row in the end of the jumpTaskSummaries.csv
                    else if (index == taskScore.GetType().GetProperties().Length && taskindex < this.jumpTaskSummaries.Count - 1)
                    {
                        sb_zaf.AppendLine();
                    }
                }
            }

            //analysedaten
            System.Text.StringBuilder sb_als = new StringBuilder();
            if (pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                if (this.jumpFrameRecords2 == null || this.jumpFrameRecords2.Count == 0)
                {
                    Debug.LogError("AnalyzeDataList is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < jumpFrameRecords2[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = jumpFrameRecords2[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < jumpFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == jumpFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    for (int frameindex = 0; frameindex < jumpFrameRecords2.Count; frameindex++)
                    {
                        Score.JumpFrameRecord2 frameData = jumpFrameRecords2[frameindex];
                        for (index = 0; index < frameData.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = frameData.GetType().GetProperties()[index];
                            object value = info.GetValue(frameData, null);
                            sb_als.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && frameindex < jumpFrameRecords2.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }

                }
            } else if (pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                if (this.jumpFrameRecords3 == null || this.jumpFrameRecords3.Count == 0)
                {
                    Debug.LogError("AnalyzeDataList is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < jumpFrameRecords3[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = jumpFrameRecords3[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < jumpFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == jumpFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    for (int frameindex = 0; frameindex < jumpFrameRecords3.Count; frameindex++)
                    {
                        Score.JumpFrameRecord3 frameData = jumpFrameRecords3[frameindex];
                        for (index = 0; index < frameData.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = frameData.GetType().GetProperties()[index];
                            object value = info.GetValue(frameData, null);
                            sb_als.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && frameindex < jumpFrameRecords3.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }

                }
            }
            else
            {
                if (this.jumpFrameRecords1 == null || this.jumpFrameRecords1.Count == 0)
                {
                    Debug.LogError("AnalyzeDataList is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < jumpFrameRecords1[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = jumpFrameRecords1[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < jumpFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == jumpFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    for (int frameindex = 0; frameindex < jumpFrameRecords1.Count; frameindex++)
                    {
                        Score.JumpFrameRecord1 frameData = jumpFrameRecords1[frameindex];
                        for (index = 0; index < frameData.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = frameData.GetType().GetProperties()[index];
                            object value = info.GetValue(frameData, null);
                            sb_als.Append(value);
                            index++;
                            if (index < frameData.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            else if (index == frameData.GetType().GetProperties().Length && frameindex < jumpFrameRecords1.Count - 1)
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
            string CSV_filename_1 = "/" + "JUMP-Sd.csv";
            int repeatNo = 0;
            while (Csv_IO.Exists(saveFolderPath + CSV_filename_1))
            {
                Debug.Log(CSV_filename_1 + " exists already, create a new repeat");
                repeatNo++;
                CSV_filename_1 = "/" + "JUMP-Sd" + repeatNo + ".csv";
            }
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_spieldaten.ToString());

            CSV_filename_1 = "/" + "JUMP-Zf.csv";
            repeatNo = 0;
            while (Csv_IO.Exists(saveFolderPath + CSV_filename_1))
            {
                Debug.Log(CSV_filename_1 + " exists already, create a new repeat");
                repeatNo++;
                CSV_filename_1 = "/" + "JUMP-Zf" + repeatNo + ".csv";
            }
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_zaf.ToString());


            CSV_filename_1 = "/" + "JUMP-Ad.csv";
            repeatNo = 0;
            while (Csv_IO.Exists(saveFolderPath + CSV_filename_1))
            {
                Debug.Log(CSV_filename_1 + " exists already, create a new repeat");
                repeatNo++;
                CSV_filename_1 = "/" + "JUMP-Ad" + repeatNo + ".csv";
            }
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_als.ToString());
        }

        void dataSaveInJsonForm()
        {
            int repeatNo = 0;
            string fileName = saveFolderPath + Const.JUMPGAMEFILENAME + Const.TXTFILE;
            while (Csv_IO.Exists(fileName))
            {
                Debug.Log(fileName + " exists already, create a new repeat");
                repeatNo++;
                fileName = saveFolderPath + Const.JUMPGAMEFILENAME + repeatNo + Const.TXTFILE;
            }
            StringBuilder result = new StringBuilder();
            result.Append("{");
            result.Append("\"").Append("testId").Append("\":\"").Append(this.jumpGameData.GetTestId()).Append("\"").Append(",");
            result.Append("\"").Append("repeatNo").Append("\":\"").Append(repeatNo).Append("\"").Append(",");
            result.Append("\"").Append("gameData").Append("\":").Append(JsonHelper.OneObjectToJSON<JumpGameData>(this.jumpGameData)).Append(",");
            result.Append("\"").Append("taskSummaries").Append("\":").Append(JsonHelper.ListToJSON<JumpTaskSummary>(this.jumpTaskSummaries, "items")).Append(",");
            if (pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<JumpFrameRecord2>(this.jumpFrameRecords2, "items"));
            }
            else if (pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<JumpFrameRecord3>(this.jumpFrameRecords3, "items"));
            }
            else
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<JumpFrameRecord1>(this.jumpFrameRecords1, "items"));
            }

            result.Append("}");
            JsonIO.save(fileName, result.ToString());
        }
    }

    [Serializable]
    public class JumpGameData
    {
        private string testId { set; get; } // the id of the test
        public Game.Level version { set; get; }
        public float totalTasks { set; get; } // the total number of tasks
        public string controlMode { set; get; } // the control mode of the test: insole, keyboard, touch or test?
        public float controlfactor { set; get; } // the factor that influences the speed of energy collection
        // the max. and min. pressure thresholds from the calibration phase
        public float leftMtkMaxPre { set; get; } // max pressure during pressing on the -left forefoot- with full strength while sitting
        public float leftMtkMinPre { set; get; } // average pressure of the -left forefoot- during balanced sitting
        public float leftCalMaxPre { set; get; }  // max pressure during pressing on the -left heel- with full strength while sitting
        public float leftCalMinPre { set; get; }  // average pressure of the -left heel- during balanced sitting
        public float rightMtkMaxPre { set; get; }  // max pressure during pressing on the -right forefoot- with full strength while sitting
        public float rightMtkMinPre { set; get; }  // average pressure of the -right forefoot- during balanced sitting
        public float rightCalMaxPre { set; get; }  // max pressure during pressing on the -right heel- with full strength while sitting
        public float rightCalMinPre { set; get; }  // average pressure of the -right heel- during balanced sitting

        public JumpGameData()
        {

        }

        public string GetTestId()
        {
            return testId;
        }

        public void InitJumpGameData(Game.PlayerData userData, Game.Level level)
        {
            if (userData == null)
            {
                Debug.LogError("Invalid user data...");
            }
            else
            {
                this.testId = userData.TestId;
                this.version = level;
            }
        }

        public void InitJumpGameData(int tasks, JumpGameSettingData settingData)
        {
            this.totalTasks = tasks + 1;
            this.controlMode = settingData.GetControlModus().ToString();
            this.controlfactor = settingData.GetEnergyCollectionSpeed(settingData.GetControlModus());
        }

        public void InitCalibationThresholds(float mtkLeftMax, float mtkLeftMin, float calLeftMax, float calLeftMin, float mtkRechtsMax, float mtkRechtsMin, float calRechtsMax, float calRechtsMin)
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
    public class JumpTaskSummary
    {
        private string testId { set; get; } // the id of the test
        public int jumpNo { set; get; }              //
        public int taskId { set; get; }              //
        public string direction { set; get; }              //links, rechts or grade

        public float targetDistance { set; get; }              //
        public float jumpedDistance { set; get; }              //
        public float idealPressure { set; get; }              //
        public float realPressure { set; get; }              //

        public int repeatNo { set; get; }              //

        public float startStagePositionX { set; get; }              //
        public float startStagePositionY { set; get; }              //
        public float startStagePositionZ { set; get; }              //

        public float gockelPositionX { set; get; }              //
        public float gockelPositionY { set; get; }              //
        public float gockelPositionZ { set; get; }              //

        public float targetStagePositionX { set; get; }              //
        public float targetStagePositionY { set; get; }              //
        public float targetStagePositionZ { set; get; }              //
        public string jumpedTo { set; get; }
        public int difficultyLevel { set; get; } // the difficulty level that changed with the player´s performance 

        public JumpTaskSummary()
        {
        }

        public JumpTaskSummary(Game.PlayerData userData)
        {
            if (userData == null)
            {
                Debug.LogError("Invalid user data...");
            }
            else
            {
                this.testId = userData.TestId;
            }
        }

        /// <summary>
        /// create a new task summary by creating a new stage
        /// </summary>
        /// <param name="task"></param>
        /// <param name="jumpNo"></param>
        /// <param name="direction"></param>
        /// <param name="targetDistance"></param>
        /// <param name="idealPre"></param>
        /// <param name="startStagePos"></param>
        /// <param name="targetStagePos"></param>
        /// <param name="playerPos"></param>
        public void JumpTaskUpdateBySpawnStage(int task, int jumpNo, string direction, float targetDistance, float idealPre, Vector3 startStagePos, Vector3 targetStagePos, Vector3 playerPos)
        {
            Debug.Log("JumpTaskUpdateBySpawnStage: taskId " + task + "  jumpNo " + jumpNo);
            this.taskId = task;
            this.jumpNo = jumpNo;
            this.direction = direction;
            this.targetDistance = (float)(Math.Round(targetDistance * 100)) / 100;
            this.idealPressure =  (float)(Math.Round(idealPre * 100)) / 100;
            this.startStagePositionX = (float)(Math.Round(startStagePos.x * 100)) / 100;
            this.startStagePositionY = (float)(Math.Round(startStagePos.y * 100)) / 100;
            this.startStagePositionZ = (float)(Math.Round(startStagePos.z * 100)) / 100;
            this.targetStagePositionX = (float)(Math.Round(targetStagePos.x * 100)) / 100;
            this.targetStagePositionY = (float)(Math.Round(targetStagePos.y * 100)) / 100;
            this.targetStagePositionZ = (float)(Math.Round(targetStagePos.z * 100)) / 100;
            this.gockelPositionX = (float)(Math.Round(playerPos.x * 100)) / 100;
            this.gockelPositionY = (float)(Math.Round(playerPos.y * 100)) / 100;
            this.gockelPositionZ = (float)(Math.Round(playerPos.z * 100)) / 100;
        }

        /// <summary>
        /// add the "real pressure" to an already created task summary
        /// </summary>
        /// <param name="task"></param>
        /// <param name="jump"></param>
        /// <param name="realPressure"></param>
        public void JumpTaskUpdateByJumping(int task, int jump, float realPressure)
        {
            Debug.Log("JumpTaskUpdateByJumping " + realPressure + " task " + task + " jump " + jump);
            //if (task != this.taskId)
            //{
            //    Debug.LogError("Invalid task no");
            //}
            //else
            //{
                this.realPressure = (float)(Math.Round(realPressure * 100)) / 100; 
            //}
        }

        /// <summary>
        /// add the jumped distance, repeat NO, jumpedTo to an already created task summary
        /// when the Gockel jumped to a stage (could be the same one), water, or home stage...
        /// </summary>
        /// <param name="task"></param>
        /// <param name="jumpNo"></param>
        /// <param name="jumpedDistance"></param>
        /// <param name="retries"></param>
        /// <param name="jumpedTo"></param>
        public void JumpTaskUpdateByCollision(int task, int jumpNo, float jumpedDistance, int retries, string jumpedTo)
        {
            Debug.Log("JumpTaskUpdateByCollision: " + " task " + task + "jump " + jumpNo + " jumpedDistance " + jumpedDistance + " jumped to " + jumpedTo);
            //if (task != this.taskId)
            //{
            //    Debug.LogError("Invalid task no");
            //}
            //else
            //{
            this.jumpedDistance = (float)(Math.Round(jumpedDistance * 100)) / 100;
            this.repeatNo = retries;
            this.jumpedTo = jumpedTo;
            //}
        }
    }

    [Serializable]
    public class JumpFrameRecord1: ThorsisInsolesData
    {
        private string testId { set; get; } // the id of the test
        public int taskId { set; get; }
        public int jumpNo { set; get; }
        public float timeStamp { set; get; }
        public string gockelStatus { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public JumpFrameRecord1()
        {
        }

        public void InitJumpGameData(Game.PlayerData userData)
        {
            if (userData == null)
            {
                Debug.LogError("Invalid user data...");
            }
            else
            {
                this.testId = userData.TestId;
            }
        }

        public void JumpAnalyzeDataInit(int jump, int task, float frame, string appleStatus, Sole.SoleData Soledata, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
        {
            this.taskId = task + 1;
            this.jumpNo = jump + 1;
            this.timeStamp = frame;
            this.gockelStatus = appleStatus;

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

    [Serializable]
    public class JumpFrameRecord2 : IeeInsolesData
    {
        private string testId { set; get; } // the id of the test
        public int taskId { set; get; }
        public int jumpNo { set; get; }
        public float timeStamp { set; get; }
        public string gockelStatus { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }


        public JumpFrameRecord2()
        {
        }

        public void InitJumpGameData(Game.PlayerData userData)
        {
            if (userData == null)
            {
                Debug.LogError("Invalid user data...");
            }
            else
            {
                this.testId = userData.TestId;
            }
        }

        public void JumpAnalyzeDataInit(int jump, int task, float frame, string appleStatus, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
        {
            this.taskId = task + 1;
            this.jumpNo = jump + 1;
            this.timeStamp = frame;
            this.gockelStatus = appleStatus;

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


    [Serializable]
    public class JumpFrameRecord3 : ThorsisInsolesDataV2
    {
        private string testId { set; get; } // the id of the test
        public int taskId { set; get; }
        public int jumpNo { set; get; }
        public float timeStamp { set; get; }
        public string gockelStatus { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public JumpFrameRecord3()
        {
        }

        public void InitJumpGameData(Game.PlayerData userData)
        {
            if (userData == null)
            {
                Debug.LogError("Invalid user data...");
            }
            else
            {
                this.testId = userData.TestId;
            }
        }

        public void JumpAnalyzeDataInit(int jump, int task, float frame, string appleStatus, Sole.SoleData2 Soledata, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
        {
            this.taskId = task + 1;
            this.jumpNo = jump + 1;
            this.timeStamp = frame;
            this.gockelStatus = appleStatus;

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

}

