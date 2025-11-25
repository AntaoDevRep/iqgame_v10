//using UnityEngine;

//public partial class FBS_Controller : FBS_MainAppElement
//{

//    // Use this for initialization
//    void Start()
//    {
//        FBS_Init();
//    }

//    // Update is called once per frame
//    void Update()
//    {

//        FBS_Fun();
//    }
//}

//public partial class FBS_Controller : FBS_MainAppElement
//{
//    private void FBS_Init()
//    {
//        //init the elements in the view
//        FBS_MainApp.FBS_view.ViewPresenter_Init();
//        //init the data receiver
//        FBS_MainApp.MainApp.My_Data_Receiver.DataReceiver_Initialization();

//    }
//}

//public partial class FBS_Controller : FBS_MainAppElement
//{
//    private void FBS_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPanels_Navigation_Fun(FBS_MainApp.FBS_model.Game_Step);
//        FBS_MainApp.FBS_model.FootAreas_InputData.Update(FBS_MainApp.MainApp.My_Data_Receiver.FootAreas_InputData_Receiver_fun());




//        switch (FBS_MainApp.FBS_model.Game_Step)
//        {
//            case 0:
//                FBS_Tasks_Init_Fun();
//                FBS_MainApp.FBS_model.Game_Pause_Resume_Flag = false;
//                FBS_MainApp.FBS_model.Score_Calculated_Flag = false;

//                break;
//            case 1:
//                Tutorial_Step1_Fun();
//                break;
//            case 2:
//                Tutorial_Step2_Fun();
//                break;
//            case 3:
//                Tutorial_Step3_Fun();
//                break;
//            case 4:
//                Tutorial_Step4_Fun();
//                break;
//            case 5:
//                Tutorial_Step5_Fun();
//                break;
//            case 6:
//                Tutorial_Step6_Fun();
//                break;
//            case 7:
//                Tutorial_Step7_Fun();
//                break;
//            case 8:
//                Tutorial_Step8_Fun();
//                break;
//            case 9:
//                Tutorial_Step9_Fun();
//                break;
//            case 10:
//                if (FBS_MainApp.FBS_model.Game_Pause_Resume_Flag == false)
//                {
//                    Tutorial_Step10_Fun();
//                }
//                else
//                {
//                    //wait pause
//                }
//                break;
//            case 11:
//                if (FBS_MainApp.FBS_model.Game_Pause_Resume_Flag == false)
//                {
//                    Tutorial_Step11_Fun();
//                }
//                else
//                {
//                    //wait pause
//                }
//                break;

//            case 20:
//                if (FBS_MainApp.FBS_model.Game_Pause_Resume_Flag == false)
//                {
//                    FBS_Task_Fun();
//                }
//                else
//                {
//                    //wait pause
//                }
//                break;
//            case 30:
//                ResultPanel_Fun();
//                break;
//            default:
//                break;


//        }
//    }
//}


///// <summary>
///// Partical class especially for the control of task/Mission periods
///// </summary>
//public partial class FBS_Controller : FBS_MainAppElement
//{

//    private void FBS_Tasks_Init_Fun()
//    {
//        FBS_MainApp.FBS_model.Game_Status = "Init";
//        FBS_MainApp.FBS_model.FBS_Missions_ReStart_Init();

//    }
//    private void FBS_Task_Fun()
//    {
//        if (FBS_MainApp.FBS_model.Game_Status == "Init")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Init();
//            FBS_MainApp.FBS_model.InputSlopeChecklist_Init();
//            if (FBS_MainApp.FBS_model.Task_Num < FBS_MainApp.FBS_model.Task_TotalNum)
//            {
//                FBS_MainApp.FBS_model.Task_Num++;
//                FBS_MainApp.FBS_model.NullInput_Balance.BalanceData_Init();
//                //only the first task has the balance period.
//                if (FBS_MainApp.FBS_model.Task_Num == 1)
//                {
//                    FBS_MainApp.FBS_model.Game_Status = "Balance";
//                }
//                else//other tasks will skip the balance periods.
//                {
//                    FBS_MainApp.FBS_model.FBS_Mission_Creation_Fun();
//                    FBS_MainApp.FBS_model.Game_Status = "Reaction";
//                    FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_Init(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                }
//            }
//            else
//            {
//                //Debug.Log("All the tasks are finished!");
//                FBS_MainApp.FBS_model.Game_Status = "All tasks are finished!";
//                FBS_MainApp.FBS_view.ViewPresenter_AllMissionsFinish();
//                //FBS_MainApp.FBS_model.FBS_ScoreData.GameTotalScore_Calculation();
//                //FBS_MainApp.FBS_model.Task_Num = 0;
//            }


//        }

//        if (FBS_MainApp.FBS_model.Game_Status == "Balance")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Balance();
//            if (FBS_MainApp.FBS_model.NullInput_Balance.Balance_Time >= 5.0f)
//            {
//                //user finish the Balance
//                FBS_MainApp.FBS_model.NullInput_Balance.BalanceData_Update(FBS_MainApp.FBS_model.Task_Num, false, FBS_MainApp.FBS_model.FootAreas_InputData);
//                //create a new mission data
//                FBS_MainApp.FBS_model.FBS_Mission_Creation_Fun();
//                FBS_MainApp.FBS_model.Game_Status = "Reaction";
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_Init(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.NullInput_Balance.BalanceData_Update(FBS_MainApp.FBS_model.Task_Num, true, FBS_MainApp.FBS_model.FootAreas_InputData);
//                //wait until that user finish the Balance
//            }
//        }

//        if (FBS_MainApp.FBS_model.Game_Status == "Reaction")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Reaction(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_Update(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            if (FBS_MainApp.FBS_model.Check_Right_InputSlope(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//            {
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_ReactionStarts(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);

//            }
//            if (FBS_MainApp.FBS_model.test_flag == true || FBS_MainApp.FBS_model.Check_Right_Input(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//            {
//                //user makes the right input
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.Game_Status = "Execution";
//            }
//            else if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_Mission_ReactedTime > 15.0f)
//            {
//                //skip this task bacause user has no reaction for 10 s
//                FBS_MainApp.FBS_model.Game_Status = "Skip";
//            }
//            else
//            {
//                //wait until that user makes the right input
//            }
//        }

//        if (FBS_MainApp.FBS_model.Game_Status == "Execution")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Execution(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Execution_Update(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);

//            if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_TrackedTime > FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_TargetTime)
//            {
//                //user finishes the task
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Execution_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.Game_Status = "Release";
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_TrackedTime += Time.deltaTime;
//                //wait until that user finishes the task
//                if (FBS_MainApp.FBS_model.test_flag == true || FBS_MainApp.FBS_model.Check_Right_Input(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//                {
//                    //record the right input
//                }
//                else
//                {
//                    //record the wrong input
//                }
//            }
//        }


//        if (FBS_MainApp.FBS_model.Game_Status == "Release")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Release(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Release_Update(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);

//            if (FBS_MainApp.FBS_model.release_test_flag == true || FBS_MainApp.FBS_model.Check_Right_Release(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//            {
//                //user finishes the releasing
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Release_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_End_Calculation(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Add(FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.Game_Status = "Init";
//            }
//            else
//            {
//                ////wait until that user finishes the releasing
//                //if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.ReleasedTime >= FBS_MainApp.FBS_model.FBS_ScoreMissionData.MaxReleasingTime)
//                //{
//                //    //stop waiting 
//                //    FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Release_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                //    FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_End_Calculation(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                //FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Add(FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                //    FBS_MainApp.FBS_model.Game_Status = "Init";
//                //}
//                //else
//                //{
//                //record the releasing input
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_ReleasedTime += Time.deltaTime;
//                //}
//            }
//        }


//        if (FBS_MainApp.FBS_model.Game_Status == "Skip")
//        {
//            if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_SkippedTime > 5.0f)
//            {
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Skip_Fun();
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_End_Calculation(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.FBS_ScoreData.FBS_MissionData_List.Add(FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.Game_Status = "Init";
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_SkippedTime += Time.deltaTime;
//                FBS_MainApp.FBS_view.ViewPresenter_InMission_Skip(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            }
//        }
//    }
//}

///// <summary>
///// Partial class for tutorial functions
///// </summary>
//public partial class FBS_Controller : FBS_MainAppElement
//{
//    private void Tutorial_Step1_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step1_Fun();
//    }

//    private void Tutorial_Step2_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step2_Fun();
//    }

//    private void Tutorial_Step3_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step3_Fun();
//    }
//    private void Tutorial_Step4_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step4_Fun();
//    }
//    private void Tutorial_Step5_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step5_Fun();
//    }

//    private void Tutorial_Step6_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step6_Fun();

//    }

//    private void Tutorial_Step7_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step7_Fun();

//    }
//    private void Tutorial_Step8_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step8_Fun();

//    }
//    private void Tutorial_Step9_Fun()
//    {
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step9_Fun();

//    }
//    private void Tutorial_Step10_Fun()
//    {
//        FBS_MainApp.FBS_model.Tutorial_Step11_TaskNum = 0;
//        FBS_MainApp.FBS_model.Game_Status = "Init";
//        FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step10_Fun(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//    }



//    private void Tutorial_Step11_Fun()
//    {
//        FBS_Tutorial_Task_Fun(FBS_MainApp.FBS_model.Tutorial_Step11_TaskNum);
//    }




//    private void FBS_Tutorial_Task_Fun(int tutorialtasknum)
//    {
//        if (FBS_MainApp.FBS_model.Game_Status == "Init")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Init();
//            FBS_MainApp.FBS_model.NullInput_Balance.BalanceData_Init();
//            FBS_MainApp.FBS_model.Game_Status = "Balance";
//        }

//        if (FBS_MainApp.FBS_model.Game_Status == "Balance")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_Tutorial_Step11_Balance_Fun(tutorialtasknum); /////!!!!!!here is different
//            if (FBS_MainApp.FBS_model.NullInput_Balance.Balance_Time >= 5.0f)
//            {
//                //user finish the Balance
//                FBS_MainApp.FBS_model.NullInput_Balance.BalanceData_Update(FBS_MainApp.FBS_model.Task_Num, false, FBS_MainApp.FBS_model.FootAreas_InputData);
//                //create a new mission data
//                switch (tutorialtasknum)
//                {
//                    case 0:
//                        FBS_MainApp.FBS_model.FBS_Mission_Tutorial_Specificly_Creation_Fun("RV", 2, 2);
//                        FBS_MainApp.FBS_model.Game_Status = "Reaction";
//                        break;
//                    case 1:
//                        FBS_MainApp.FBS_model.FBS_Mission_Tutorial_Specificly_Creation_Fun("LV_RV", 3, 3);
//                        FBS_MainApp.FBS_model.Game_Status = "Reaction";
//                        break;
//                    case 2:
//                        FBS_MainApp.FBS_model.FBS_Mission_Tutorial_Specificly_Creation_Fun("LV_RH", 1, 3);
//                        FBS_MainApp.FBS_model.Game_Status = "Reaction";
//                        break;
//                    default:
//                        FBS_MainApp.FBS_model.Game_Status = "Stop";
//                        break;
//                }
//                //FBS_MainApp.FBS_model.FBS_Mission_Creation_Fun();
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_Init(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            }
//            else
//            {
//                //wait until that user finish the Balance

//                if (tutorialtasknum == 0)
//                {
//                    FBS_MainApp.FBS_model.NullInput_Balance.BalanceData_Update(FBS_MainApp.FBS_model.Task_Num, true, FBS_MainApp.FBS_model.FootAreas_InputData);
//                }
//                else
//                {
//                    FBS_MainApp.FBS_model.NullInput_Balance.Balance_Time = 5.0f;
//                }
//            }
//        }

//        if (FBS_MainApp.FBS_model.Game_Status == "Reaction")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Reaction(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_Update(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            if (FBS_MainApp.FBS_model.test_flag == true || FBS_MainApp.FBS_model.Check_Right_Input(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//            {
//                //user makes the right input
//                FBS_MainApp.FBS_model.Game_Status = "Execution";
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Reaction_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            }
//            else if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_Mission_ReactedTime > 10.0f)
//            {
//                //skip this task bacause user has no reaction for 10 s
//                FBS_MainApp.FBS_model.Game_Status = "Skip";
//            }
//            else
//            {
//                //wait until that user makes the right input
//            }
//        }

//        if (FBS_MainApp.FBS_model.Game_Status == "Execution")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Execution(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Execution_Update(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);

//            if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_TrackedTime > FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_TargetTime)
//            {
//                //user finishes the task
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Execution_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.Game_Status = "Release";
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_TrackedTime += Time.deltaTime;
//                //wait until that user finishes the task
//                if (FBS_MainApp.FBS_model.test_flag == true || FBS_MainApp.FBS_model.Check_Right_Input(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//                {
//                    //record the right input
//                }
//                else
//                {
//                    //record the wrong input
//                }
//            }
//        }


//        if (FBS_MainApp.FBS_model.Game_Status == "Release")
//        {
//            FBS_MainApp.FBS_view.ViewPresenter_InMission_Release(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Release_Update(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);

//            if (FBS_MainApp.FBS_model.release_test_flag == true || FBS_MainApp.FBS_model.Check_Right_Release(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData) == true)
//            {
//                //user finishes the releasing
//                FBS_MainApp.FBS_model.Game_Status = "Init";
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Release_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_End_Calculation(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                FBS_MainApp.FBS_model.Tutorial_Step11_TaskNum++;
//            }
//            else
//            {
//                ////wait until that user finishes the releasing
//                //if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.ReleasedTime >= FBS_MainApp.FBS_model.FBS_ScoreMissionData.MaxReleasingTime)
//                //{
//                //    //stop waiting 
//                //    FBS_MainApp.FBS_model.Game_Status = "Init";
//                //    FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_Release_End(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                //    FBS_MainApp.FBS_model.FBS_ScoreMissionData.FBS_MissionData_End_Calculation(MainApp.My_Data_Receiver.iTimeInGame, FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//                //    FBS_MainApp.FBS_model.Tutorial_Step11_TaskNum++;
//                //}
//                //else
//                //{
//                //    //record the releasing input
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_ReleasedTime += Time.deltaTime;
//                //}
//            }
//        }
//        if (FBS_MainApp.FBS_model.Game_Status == "Skip")
//        {
//            if (FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_SkippedTime > 5.0f)
//            {
//                FBS_MainApp.FBS_model.Tutorial_Step11_TaskNum++;
//                FBS_MainApp.FBS_model.Game_Status = "Init";
//            }
//            else
//            {
//                FBS_MainApp.FBS_model.FBS_ScoreMissionData.Score_SkippedTime += Time.deltaTime;
//                FBS_MainApp.FBS_view.ViewPresenter_InMission_Skip(FBS_MainApp.FBS_model.FootAreas_InputData, FBS_MainApp.FBS_model.FBS_ScoreMissionData);
//            }
//        }
//    }

//}

///// <summary>
///// Partial class for results functions
///// </summary>
//public partial class FBS_Controller : FBS_MainAppElement
//{
//    private void ResultPanel_Fun()
//    {
//        FBS_MainApp.FBS_view.ResultsPanel_ViewPresenter();

//        if (FBS_MainApp.FBS_model.Score_Calculated_Flag == false)
//        {
//            FBS_MainApp.FBS_viewpresnter.Taskdetailspanel.SetActive(false);
//            FBS_MainApp.FBS_viewpresnter.TotaoResultpanel.SetActive(true);

//            FBS_MainApp.FBS_model.Score_Calculated_Flag = true;
//            FBS_MainApp.FBS_model.FBS_ScoreData.GameTotalScore_Calculation();
//        }

//    }
//}
