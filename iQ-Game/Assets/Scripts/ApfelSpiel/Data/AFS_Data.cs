using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Score
{
    public class AFS_Data
    {
        public AfsGameData afsGameData = new AfsGameData();
        public List<AfsTaskSummary> afsTaskSummaries = new List<AfsTaskSummary>();
        // frame data records of the Thorsis insoles
        public List<AfsFrameRecord1> afsFrameRecords1 = new List<AfsFrameRecord1>();
        // frame data records of the IEE insoles
        public List<AfsFrameRecord2> afsFrameRecords2 = new List<AfsFrameRecord2>();
        // frame data records of the Thorsis insoles V2
        public List<AfsFrameRecord3> afsFrameRecords3 = new List<AfsFrameRecord3>();
        private string saveFolderPath;
        private PressuresInput pressuresInputType;

        public AFS_Data()
        {
            saveFolderPath = "";
        }

        public void SetInputType(PressuresInput input)
        {
            pressuresInputType = input;
        }

        public void AFS_Data_Init(Game.PlayerData userdata, Game.Level version, Setting.AFS_Settingdata AFS_settingdata, Score.AFS_ScoreData AFS_Scoredata, int AppleTasksNum, float eachTasksLength)
        {
            //1. initialize the "AFS_spieldaten"
            afsGameData = new AfsGameData();
            afsGameData.AFS_SpielDaten_Init(Setting.AFS_Setting_Parameters.Game_Name, version, userdata, AFS_settingdata, eachTasksLength);
            //2. initialize the "AFS_Zusammenfassung_List"
            afsTaskSummaries = new List<AfsTaskSummary>();

            ////3. initialize the "AFS_Analysedaten_List"
            //AFS_Analysedaten_List = new List<AFS_Mission_Analysedaten>();


            if (AFS_Scoredata.MissionData_List.Count != AppleTasksNum || AFS_Scoredata.MissionData_List == null || AFS_Scoredata == null)
            {
                //Debug.Log("AFS_Commanddata.AFS_MissionData_List is abnormal.");
            }
            else
            {
                foreach (Score.AFS_MissionData AFS_Missiondata in AFS_Scoredata.MissionData_List)
                {
                    //add new AFS_Zusammenfassung to list
                    //string mission_name = string.Empty;
                    //mission_name = "V1D1A" + (AFS_Missiondata.Score_Apple_Num + 1).ToString();

                    //if (AFS_Missiondata._iDruck == 1)
                    //{
                    //    mission_name = "V1D1L" + (AFS_Missiondata.Score_Apple_Num + 1).ToString();
                    //}
                    //else if (AFS_Missiondata._iDruck == 2)
                    //{
                    //    mission_name = "V1D1M" + (AFS_Missiondata.Score_Apple_Num + 1).ToString();
                    //}
                    //else if (AFS_Missiondata._iDruck == 3)
                    //{
                    //    mission_name = "V1D1H" + (AFS_Missiondata.Score_Apple_Num + 1).ToString();
                    //}
                    AfsTaskSummary AFS_zsf = new AfsTaskSummary();
                    AFS_zsf.AFS_Zusammenfassung_Init(afsGameData, (AFS_Missiondata.Score_Apple_Num + 1).ToString(), AFS_Missiondata);
                    afsTaskSummaries.Add(AFS_zsf);
                    ////add new AFS_Mission_Analysedaten to list
                    //AFS_Mission_Analysedaten AFS_ayd = new AFS_Mission_Analysedaten();
                    //AFS_ayd.AFS_Mission_Analysedaten_Init(mission_name, AFS_Missiondata);
                    //AFS_Analysedaten_List.Add(AFS_ayd);
                }
            }


            //4. combine the folder name
            //string folder_name = this.AFS_spieldaten.playerId + "-" + this.AFS_spieldaten.testTime;
        }

        /// <summary>
        /// save the difficulty level of the current task
        /// </summary>
        /// <param name="df_levels">difficulty levels of all tasks</param>
        public void SaveDifficultyLevelPerTask(List<int> df_levels)
        {
            if (afsTaskSummaries == null)
            {
                Debug.LogError("Error:  AFS_Data -> SaveDifficultyLevelPerTask -> afsTaskSummaries is null");
            }
            else if (afsTaskSummaries.Count != df_levels.Count)
            {
                Debug.LogError("Error:  AFS_Data -> SaveDifficultyLevelPerTask -> length of difficulty levels is invalid");
            }
            else
            {
                for(int i=0; i< df_levels.Count; i++)
                {
                    afsTaskSummaries[i].difficultyLevel = df_levels[i];
                }
            }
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

        //runnable thread method
        void  dataSave()
        {
            //Spiel daten
            System.Text.StringBuilder sb_spieldaten = new StringBuilder();
            int index = 0;
            for (index = 0; index < afsGameData.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = afsGameData.GetType().GetProperties()[index];
                sb_spieldaten.Append(info.Name);
                index++;
                if (index < afsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                else if (index == afsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.AppendLine();
                }
            }
            //save the value
            for (index = 0; index < afsGameData.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = afsGameData.GetType().GetProperties()[index];
                object value = info.GetValue(afsGameData, null);
                sb_spieldaten.Append(value);
                index++;
                if (index < afsGameData.GetType().GetProperties().Length)
                {
                    sb_spieldaten.Append(",");
                }
                // avoid to add a blank row in the end of the afsGameData.csv
                //else if (index == afsGameData.GetType().GetProperties().Length)
                //{
                //    sb_spieldaten.AppendLine();
                //}
            }

            //zusammenfassung
            System.Text.StringBuilder sb_zaf = new StringBuilder();
            Score.AfsTaskSummary AFS_zsf = new AfsTaskSummary();
            for (index = 0; index < AFS_zsf.GetType().GetProperties().Length;)
            {
                System.Reflection.PropertyInfo info = AFS_zsf.GetType().GetProperties()[index];
                sb_zaf.Append(info.Name);
                index++;
                if (index < AFS_zsf.GetType().GetProperties().Length)
                {
                    sb_zaf.Append(",");
                } else if(index == AFS_zsf.GetType().GetProperties().Length)
                {
                    sb_zaf.AppendLine();
                }
            }
            //save the value
            for (int taskindex = 0; taskindex < afsTaskSummaries.Count; taskindex++)
            {
                Score.AfsTaskSummary AFS_zaf = afsTaskSummaries[taskindex];
                for (index = 0; index < AFS_zaf.GetType().GetProperties().Length; )
                {
                    System.Reflection.PropertyInfo info = AFS_zaf.GetType().GetProperties()[index];
                    object value = info.GetValue(AFS_zaf, null);
                    sb_zaf.Append(value);
                    index++;
                    if (index < AFS_zsf.GetType().GetProperties().Length)
                    {
                        sb_zaf.Append(",");
                    }
                    // avoid to add a blank row in the end of the afsTaskSummaries.csv
                    else if (index == AFS_zsf.GetType().GetProperties().Length && taskindex  < afsTaskSummaries.Count - 1)
                    {
                        sb_zaf.AppendLine();
                    }
                }
            }

            //analysedaten
            System.Text.StringBuilder sb_als = new StringBuilder();
            if (pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                if (afsFrameRecords2 == null || afsFrameRecords2.Count == 0)
                {
                    Debug.LogError("AFS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < afsFrameRecords2[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = afsFrameRecords2[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < afsFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == afsFrameRecords2[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    for (int frameindex = 0; frameindex < afsFrameRecords2.Count; frameindex++)
                    {
                        Score.AfsFrameRecord2 Afs_frame_als_data = afsFrameRecords2[frameindex];
                        for (index = 0; index < Afs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Afs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Afs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Afs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            // avoid to add a blank row in the end of the afsFrameRecords.csv
                            else if (index == Afs_frame_als_data.GetType().GetProperties().Length && frameindex < afsFrameRecords2.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }

                }

            }
            else if (pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                if (afsFrameRecords3 == null || afsFrameRecords3.Count == 0)
                {
                    Debug.LogError("AFS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < afsFrameRecords3[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = afsFrameRecords3[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < afsFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == afsFrameRecords3[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    for (int frameindex = 0; frameindex < afsFrameRecords3.Count; frameindex++)
                    {
                        Score.AfsFrameRecord3 Afs_frame_als_data = afsFrameRecords3[frameindex];
                        for (index = 0; index < Afs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Afs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Afs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Afs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            // avoid to add a blank row in the end of the afsFrameRecords.csv
                            else if (index == Afs_frame_als_data.GetType().GetProperties().Length && frameindex < afsFrameRecords3.Count - 1)
                            {
                                sb_als.AppendLine();
                            }
                        }
                    }

                }
            }
            else
            {                
                if (afsFrameRecords1 == null || afsFrameRecords1.Count == 0)
                {
                    Debug.LogError("AFS_Analysedaten_List is empty!");
                }
                else
                {
                    //Save the headline/Title of every variables
                    for (index = 0; index < afsFrameRecords1[0].GetType().GetProperties().Length;)
                    {
                        System.Reflection.PropertyInfo info = afsFrameRecords1[0].GetType().GetProperties()[index];
                        sb_als.Append(info.Name);
                        index++;
                        if (index < afsFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.Append(",");
                        }
                        else if (index == afsFrameRecords1[0].GetType().GetProperties().Length)
                        {
                            sb_als.AppendLine();
                        }
                    }
                    //Then save all the frames´ data
                    for (int frameindex = 0; frameindex < afsFrameRecords1.Count; frameindex++)
                    {
                        Score.AfsFrameRecord1 Afs_frame_als_data = afsFrameRecords1[frameindex];
                        for (index = 0; index < Afs_frame_als_data.GetType().GetProperties().Length;)
                        {
                            System.Reflection.PropertyInfo info = Afs_frame_als_data.GetType().GetProperties()[index];
                            object value = info.GetValue(Afs_frame_als_data, null);
                            sb_als.Append(value);
                            index++;
                            if (index < Afs_frame_als_data.GetType().GetProperties().Length)
                            {
                                sb_als.Append(",");
                            }
                            // avoid to add a blank row in the end of the afsFrameRecords.csv
                            else if (index == Afs_frame_als_data.GetType().GetProperties().Length && frameindex < afsFrameRecords1.Count - 1)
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
            string CSV_filename_1 = "/" + "AFS-Sd.csv";
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_spieldaten.ToString());
            CSV_filename_1 = "/" + "AFS-Zf.csv";
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_zaf.ToString());
            CSV_filename_1 = "/" + "AFS-Ad.csv";
            Csv_IO.Save<String>(saveFolderPath + CSV_filename_1, sb_als.ToString());
        }

        void dataSaveInJsonForm()
        {
            StringBuilder result = new StringBuilder();
            result.Append("{");
            result.Append("\"").Append("testId").Append("\":\"").Append(this.afsGameData.GetTestId()).Append("\"").Append(",");
            result.Append("\"").Append("gameData").Append("\":").Append(JsonHelper.OneObjectToJSON<AfsGameData>(this.afsGameData)).Append(",");
            result.Append("\"").Append("taskSummaries").Append("\":").Append(JsonHelper.ListToJSON<AfsTaskSummary>(this.afsTaskSummaries, "items")).Append(",");
            if (this.pressuresInputType == PressuresInput.IEE_INSOLE)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<AfsFrameRecord2>(this.afsFrameRecords2, "items"));
            }
            else if (this.pressuresInputType == PressuresInput.THORSIS_INSOLE2)
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<AfsFrameRecord3>(this.afsFrameRecords3, "items"));
            }
            else
            {
                result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<AfsFrameRecord1>(this.afsFrameRecords1, "items"));
            }

            result.Append("}");
            JsonIO.save(saveFolderPath + Const.APPLEGAMEFILENAME + Const.TXTFILE, result.ToString());
        }

    }

    [Serializable]
    public class AfsGameData
    {
        //private string gameName { set; get; } //the name of the test
        private string testId { set; get; } // the teste id of the proband
        public Game.Level version { set; get; }
        public int totalTasks { set; get; } // the total number of the tasks/apples
        public int totalLeftSideTasks { set; get; } // the total number of the tasks/apples using left foot
        public int totalRightSideTasks { set; get; } // the total number of the tasks/apples using right foot
        public float carSpeed { set; get; } // the speed of the carriage
        public float tasksTimeInterval { set; get; } // the time interval threshold between tasks/apples
        public float taskDuration { set; get; } // the time length threshold that every taks needs/durated
        public float appleSpeed { set; get; } // the falling speed of the apple
        public string controlMode { set; get; } // the control mode of the test: insole, keyboard, touch or test?
        public string playMode { set; get; } // the test mode : 1 linear speed and always middle reseting, 2 constant speed and always middle reseting, 3 constant speed without of restarting?
        public string leftController { set; get; } // which foot area controls the car moving to left 
        public string rightController { set; get; } // which foot area controls the car moving to right
        // the parameters from car moving part
        public float MaxPreToMoveCar { set; get; } // the max presusre that controls the carriage. If pressure over this threshold, the carriage could not move further anymore, it positions in the fartest location to the middle line.
        public float MinPreToMoveCar { set; get; } // the min pressure that the carriage starts moving.
        public float leftBoundary { set; get; } // the fartest position of the left side that the carrige could reach
        public float rightBoundary { set; get; }// the fartest position of the right side that the carrige could reach
                                                //public float DruckBelastungMax { set; get; }
        //the max.and min.pressure thresholds from the calibration phase
        public float leftMtkMaxPre { set; get; } // max pressure during pressing on the -left forefoot- with full strength while sitting
        public float leftMtkMinPre { set; get; } // average pressure of the -left forefoot- during balanced sitting
        public float leftCalMaxPre { set; get; }  // max pressure during pressing on the -left heel- with full strength while sitting
        public float leftCalMinPre { set; get; }  // average pressure of the -left heel- during balanced sitting
        public float rightMtkMaxPre { set; get; }  // max pressure during pressing on the -right forefoot- with full strength while sitting
        public float rightMtkMinPre { set; get; }  // average pressure of the -right forefoot- during balanced sitting
        public float rightCalMaxPre { set; get; }  // max pressure during pressing on the -right heel- with full strength while sitting
        public float rightCalMinPre { set; get; }  // average pressure of the -right heel- during balanced sitting


        public string GetTestId()
        {
            return testId;
        }

        public AfsGameData()
        {
            //this.gameName = "Apfeltest";

        }
        public void AFS_SpielDaten_Init(string spiel, Game.Level version, Game.PlayerData userdata, Setting.AFS_Settingdata AFS_settingdata, float eachTaskDuration)
        {
            //string spiel, string id, string testtime, string name, string vorname, string geburtstag, string modus, string stadt
            //this.Spiel = spiel;
            this.testId = userdata.TestId;
            this.version = version;
            //this.Spieler_Name = userdata.FamilyName;
            //this.Spieler_Vorname = userdata.GivenName;
            //this.Spieler_Geburtstag = userdata.Birthday;
            this.totalTasks = AFS_settingdata.Get_Apple_total_number();
            this.totalLeftSideTasks = AFS_settingdata.Get_left_Apple_total_number();
            this.totalRightSideTasks = AFS_settingdata.Get_right_Apple_total_number();
            this.carSpeed = AFS_settingdata.Get_Car_speed();
            this.tasksTimeInterval = AFS_settingdata.Get_Apple_falling_interval();
            this.taskDuration = eachTaskDuration;
            this.appleSpeed = AFS_settingdata.Get_Apple_falling_speed();
            this.controlMode = AFS_settingdata.Get_Contorl_Mode();
            this.playMode = AFS_settingdata.Get_Play_Mode();
            this.leftController = AFS_settingdata.Get_LeftMovingController();
            this.rightController = AFS_settingdata.Get_RightMovingController();
            //this.DruckBelastungMax = AFS_settingdata.Get_Max_value_Input();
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

        public void initAfsCarMovingThreshold(float carMoveMaxPressure, float carMoveMinPressure, float fartestLeftPos, float fartestRightPos)
        {
            this.MaxPreToMoveCar = carMoveMaxPressure;
            this.MinPreToMoveCar = carMoveMinPressure;
            this.leftBoundary = fartestLeftPos;
            this.rightBoundary = fartestRightPos;
        }

    }

    [Serializable]
    public class AfsTaskSummary //Zusammenfassung
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }              //"V1B1A1" ... "V1B1A12"
        public PressureLevel pressureLevel { set; get; }
        public FootSide footSide { set; get; }
        public float timeStampTaskStart { set; get; } // the time point that the current task starts
        public float timeForReaction { set; get; } // the time length before the car moves 10 percent of the target distance (middle--> target position) 
        public float timeToIdealArea { set; get; } // the time length before the car moves into the catching area of the falling apple (middle --> nearest edge)
        public float timeInIdealArea { set; get; } // time length that the car stays in the catching area of the falling apple
        public float carMovementDeviationPTI { set; get; } // pressure time integration of the divition when car waited for the apple 
        public double carMovementStandardDeviation { set; get; }
        public float timeOverIdealArea { set; get; } // time length that the car moves over the catching area of the falling apple
        public float timeUnderIdealArea { set; get; } // time length that the car under over the catching area of the falling apple
        public float timeAppleGrowingUp { set; get; } // the time length that the apple grows up
        public float calculatedTimeAppleFalls { set; get; }// the time length that the apple falls down, this is a calculated/expected value to know how long time the apple takes from starting falling down until reaching the horizontal plane of the carriage
        public float maxAllowedTimeAppleFalls { set; get; } // the time until the apple reaches the horizontal plane of the carriage. Later than this time, it not possible any more to catch the apple
        public float timeStampAppleFalls { set; get; } //the time until the apple falls in the carriage or on the ground
        public float carMoveError { set; get; } // the times number that the carriage moves out of the ideal area to catch the falling apple
        public bool appleIsCaught { set; get; } // whether the apple was catched or not
        public float applePositionX { set; get; }
        public float applePositionY { set; get; }
        public float leftBoundOfIdealArea { set; get; } // the left edge of the ideal area to catch the falling apple
        public float rightBoundOfIdealArea { set; get; }// the right edge of the ideal area to catch the falling apple
        public float startPositionCar { set; get; } // the start position (x) of the carriage
        public float endPositionCar { set; get; }// the end position (x) of the carriage
        //public bool Koor_Auswertung { set; get; }

        public int difficultyLevel { set; get; } // the difficulty level that changed with the player´s performance 

        public AfsTaskSummary()
        {

        }

        public void AFS_Zusammenfassung_Init(Score.AfsGameData Afs_spieldata, string mission_name, Score.AFS_MissionData Afs_missiondata)
        {
            //this.Spiel = Setting.AFS_Setting_Parameters.Game_Name;
            this.testId = Afs_spieldata.GetTestId();
            this.taskId = mission_name;
            switch (Afs_missiondata._iDruck)
            {
                case 1:
                    this.pressureLevel = PressureLevel.leicht;
                    break;
                case 2:
                    this.pressureLevel = PressureLevel.maessig;
                    break;
                case 3:
                    this.pressureLevel = PressureLevel.hoch;
                    break;
                default: break;
            }
            if (Afs_missiondata.Score_S_Tasktype == "right")
            {
                this.footSide = FootSide.RIGHT;
            }
            else if (Afs_missiondata.Score_S_Tasktype == "left")
            {
                this.footSide = FootSide.LEFT;
            }
            this.timeForReaction = Afs_missiondata.Score_fReaktionszeit;
            //this.ReaktionsAuswertung = Afs_missiondata.Score_bReaktionszeit;
            this.timeToIdealArea = Afs_missiondata.Score_fRichtung;
            this.timeInIdealArea = Afs_missiondata.Score_fDruckHaltenszeit;
            this.carMovementDeviationPTI = Afs_missiondata.Score_fDruckHaltenPTI;
            this.carMovementStandardDeviation = Afs_missiondata.ScoreStandardDeviationInIdealArea;
            this.timeOverIdealArea = Afs_missiondata.ScoreOverIdealPressureTime;
            this.timeUnderIdealArea = Afs_missiondata.ScoreUnderIdealPressureTime;
            //this.RichtungsAuswertung = Afs_missiondata.Score_bRichtung;
            this.carMoveError = Afs_missiondata.Score_Match_ErrorNum;
            this.maxAllowedTimeAppleFalls = Afs_missiondata.Score_Match_Target_Max_Time;
            this.timeStampAppleFalls = Afs_missiondata.Score_Apple_Falling_End_Time;
            this.appleIsCaught = Afs_missiondata.Score_bApfelgefangen;
            //this.Koor_Auswertung = Afs_missiondata.Score_bKoordination;
            this.startPositionCar = Afs_missiondata.Score_Car_StartPosition_X;
            this.endPositionCar = Afs_missiondata.GetSList_Carroute[Afs_missiondata.GetSList_Carroute.Count - 1].x;
            this.leftBoundOfIdealArea = Afs_missiondata.Car_TargetPosition_LeftEdge_X;
            this.rightBoundOfIdealArea = Afs_missiondata.Car_TargetPosition_RightEdge_X;
            this.timeStampTaskStart = Afs_missiondata.TotalStartTime;
            this.timeAppleGrowingUp = Afs_missiondata.Score_Apple_Growing_End_Time - Afs_missiondata.Apple_Growing_Start_Time;
            this.calculatedTimeAppleFalls = Afs_missiondata.Score_Match_Target_Max_Time - Afs_missiondata.Score_Apple_Growing_End_Time;
            this.applePositionX = Afs_missiondata.TargetAppleLocation.x;
            this.applePositionY = Afs_missiondata.TargetAppleLocation.y;
        }
    }

    [Serializable]
    public class AfsFrameRecord1 : ThorsisInsolesData //
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }
        public float timeStamp { set; get; }
        public string appleStatus { set; get; }
        public string carStatus { set; get; }
        public float carPositionX { set; get; }
        public float carPositionY { set; get; }
        public float applePositionX { set; get; }
        public float applePositionY { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }

        public AfsFrameRecord1()
        {

        }

        public void AFS_Analysedaten_Init(Game.PlayerData userData, string missions_name, float frame, string appleStatus, string carStatus, Sole.SoleData Soledata, Vector3 Wagenposition, Vector3 Appleposition, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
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
                this.appleStatus = appleStatus;
                this.carStatus = carStatus;

                this.carPositionX = Wagenposition.x;
                this.carPositionY = Wagenposition.y;
                this.applePositionX = Appleposition.x;
                this.applePositionY = Appleposition.y;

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
    }

    [Serializable]
    public class AfsFrameRecord2 : IeeInsolesData //
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }
        public float timeStamp { set; get; }
        public string appleStatus { set; get; }
        public string carStatus { set; get; }
        public float carPositionX { set; get; }
        public float carPositionY { set; get; }
        public float applePositionX { set; get; }
        public float applePositionY { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }
        public AfsFrameRecord2()
        {

        }

        public void AFS_Analysedaten_Init(Game.PlayerData userData, string missions_name, float frame, string appleStatus, string carStatus, Sole.IeeSoleData ieeSoleDataLeft, Sole.IeeSoleData ieeSoleDataRight, Vector3 Wagenposition, Vector3 Appleposition, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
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
                this.appleStatus = appleStatus;
                this.carStatus = carStatus;

                this.carPositionX = Wagenposition.x;
                this.carPositionY = Wagenposition.y;
                this.applePositionX = Appleposition.x;
                this.applePositionY = Appleposition.y;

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
    }

    [Serializable]
    public class AfsFrameRecord3 : ThorsisInsolesDataV2 //
    {
        private string testId { set; get; } // the test id of the proband
        public string taskId { set; get; }
        public float timeStamp { set; get; }
        public string appleStatus { set; get; }
        public string carStatus { set; get; }
        public float carPositionX { set; get; }
        public float carPositionY { set; get; }
        public float applePositionX { set; get; }
        public float applePositionY { set; get; }

        public float leftMtkPre { set; get; }
        public float rightMtkPre { set; get; }
        public float leftCalPre { set; get; }
        public float rightCalPre { set; get; }
        public float pressureScale { set; get; }
        public AfsFrameRecord3()
        {

        }

        public void AFS_Analysedaten_Init(Game.PlayerData userData, string missions_name, float frame, string appleStatus, string carStatus, Sole.SoleData2 Soledata, Vector3 Wagenposition, Vector3 Appleposition, float leftMtk, float leftCal, float rightMtk, float rightCal, float preScale)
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
                this.appleStatus = appleStatus;
                this.carStatus = carStatus;

                this.carPositionX = Wagenposition.x;
                this.carPositionY = Wagenposition.y;
                this.applePositionX = Appleposition.x;
                this.applePositionY = Appleposition.y;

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


}


public enum PressureLevel
{
    leicht = 1, //Force the sequence of elements to 1, 2, 3
    maessig,
    hoch
}


public enum FootSide
{
    LEFT = 0,
    RIGHT = 1,
    NULL = 2
}