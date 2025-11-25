using System.Collections.Generic;
using UnityEngine;

public class CommandScoreManager : MainapplicationElement
{
    private const int Int_null = 0;
    private const float Float_null = 0.0f;
    private const string String_null = "";

    /// <summary>
    /// Variables for I_ScoreSystem_Farbspiel.CommandData_Manager
    /// </summary>
    public int Farbspiel_TotalScore { set; get; }
    public int Farbspiel_TotalReactionScore { set; get; }
    public int Farbspiel_TotalExcutionScore { set; get; }


    public Score.CommandMissionData FarbspielCommandMissionData = new Score.CommandMissionData(0, 0, 0, 0, 0, 0);
    public Score.FBS_ScoreData FarbspielCommandData = new Score.FBS_ScoreData();
    //public List<Score.CommandData> FarbspielCommanddataList= new List<Score.CommandData>();
    public List<int> Commandlist = new List<int>(); //Create the sequence of command
    public int CommandLevel = 0;
    private int type = Int_null;

    private int Pressure_Level = Int_null;
    private int Pressure_Level_inBalance_1 = Int_null;
    private int Pressure_Level_inBalance_2 = Int_null;
    private float REequired_Time = PublicConstance.Float_Null;
    private double Related_Value_1 = PublicConstance.Float_Null;
    private double Related_Value_2 = PublicConstance.Float_Null;
    private float FrameTime = PublicConstance.Float_Null;

    private double NullinputBalancePressure1 = PublicConstance.Float_Null;
    private double NullinputBalancePressure2 = PublicConstance.Float_Null;

    /// <summary>
    /// Variables for I_ScoreSystem_Ballonfarht.ScoreData_Manager
    /// </summary>
    public Score.BallonfahrtData Ballonfahrt_Data = new Score.BallonfahrtData();
    //public int MissionColliderNum = PublicConstance.Int_Null;
    //public int MissionTriggerNum = PublicConstance.Int_Null;
    public List<string> ActiveMissionList = new List<string>();


    /// <summary>
    /// soledata list for saving
    /// </summary>
    public List<Sole.SoleData> Savesoledatalist = new List<Sole.SoleData>();
    /// <summary>
    /// Apfelspiel score data
    /// </summary>
    public Score.ApfelspielScoredata Apfelspielscoredata = new Score.ApfelspielScoredata();
    // Use this for initialization
    void Start()
    {
        this.MainApp = GameObject.FindObjectOfType<MainApplication>();


        ActiveMissionList = new List<string>();
        Savesoledatalist.Clear();
        this.Farbspiel_TotalScore = 0;
        this.Farbspiel_TotalReactionScore = 0;
        this.Farbspiel_TotalExcutionScore = 0;
    }

    //void CommandData_Manager(string Phase, int Missionnum, string GameName, Sole.SoleData Soledataforscore, Balance OneBalance)
    //{
    //    if (Soledataforscore == null)
    //    {
    //        //Debug.Log("Soledataforscore==null");
    //    }
    //    else
    //    {
    //        Savesoledatalist.Add(Soledataforscore);
    //    }

    //    //Debug.Log(Phase);
    //    if (Phase == "Creation")
    //    {
    //        int index = UnityEngine.Random.Range(0, Commandlist.Count);
    //        type = Commandlist[index];
    //        Commandlist.Remove(type);
    //        switch (GameName)
    //        {
    //            case MyGUI.F_Game_Easy:
    //                //type = UnityEngine.Random.Range(1, 7);
    //                //Pressure_Level = UnityEngine.Random.Range(1, 4);
    //                Pressure_Level = 1;
    //                //REequired_Time = UnityEngine.Random.Range(3, 7);
    //                REequired_Time = 5.0f;
    //                break;
    //            case MyGUI.F_Game_Normal:
    //                //type = UnityEngine.Random.Range(1, 9);
    //                //Pressure_Level = UnityEngine.Random.Range(1, 4);
    //                Pressure_Level = 2;
    //                REequired_Time = 5.0f;
    //                //REequired_Time = UnityEngine.Random.Range(3, 7);
    //                break;
    //            case MyGUI.F_Game_Expert:
    //                //type = UnityEngine.Random.Range(1, 11);
    //                //Pressure_Level = UnityEngine.Random.Range(1, 4);
    //                Pressure_Level = 3;
    //                REequired_Time = 5.0f;
    //                //REequired_Time = UnityEngine.Random.Range(3, 7);
    //                break;
    //            default:
    //                //Debug.Log("Wrong game level input!");
    //                break;
    //        }

    //        //calculate the null input pressure of every mission
    //        NullinputBalancePressure1 = PublicConstance.Float_Null;
    //        NullinputBalancePressure2 = PublicConstance.Float_Null;
    //        switch (type)
    //        {
    //            case 1:
    //                NullinputBalancePressure1 = OneBalance.LeftFrontFoot_BalanceValue;
    //                NullinputBalancePressure2 = 0;
    //                break;
    //            case 2:
    //                NullinputBalancePressure1 = OneBalance.LeftBackFoot_BalanceValue;
    //                NullinputBalancePressure2 = 0;
    //                break;
    //            case 3:
    //                NullinputBalancePressure1 = OneBalance.RightFrontFoot_BalanceValue;
    //                NullinputBalancePressure2 = 0;
    //                break;
    //            case 4:
    //                NullinputBalancePressure1 = OneBalance.RightBackFoot_BalanceValue;
    //                NullinputBalancePressure2 = 0;
    //                break;
    //            case 5:
    //                NullinputBalancePressure1 = OneBalance.LeftFrontFoot_BalanceValue;
    //                NullinputBalancePressure2 = OneBalance.RightFrontFoot_BalanceValue;
    //                break;
    //            case 6:
    //                NullinputBalancePressure1 = OneBalance.LeftBackFoot_BalanceValue;
    //                NullinputBalancePressure2 = OneBalance.RightBackFoot_BalanceValue;
    //                break;
    //            case 7:
    //                NullinputBalancePressure1 = OneBalance.LeftFrontFoot_BalanceValue;
    //                NullinputBalancePressure2 = OneBalance.RightBackFoot_BalanceValue;
    //                break;
    //            case 8:
    //                NullinputBalancePressure1 = OneBalance.LeftBackFoot_BalanceValue;
    //                NullinputBalancePressure2 = OneBalance.RightFrontFoot_BalanceValue;
    //                break;
    //            case 9:
    //                NullinputBalancePressure1 = OneBalance.LeftFrontFoot_BalanceValue;
    //                NullinputBalancePressure2 = OneBalance.LeftBackFoot_BalanceValue;
    //                break;
    //            case 10:
    //                NullinputBalancePressure1 = OneBalance.RightFrontFoot_BalanceValue;
    //                NullinputBalancePressure2 = OneBalance.RightBackFoot_BalanceValue;
    //                break;
    //            default:
    //                break;
    //        }

    //        FarbspielCommandMissionData = new Score.CommandMissionData(Missionnum, type, Pressure_Level, REequired_Time, NullinputBalancePressure1, NullinputBalancePressure2);
    //    }
    //    else //except the command creation, other phases need the pressure data from sensors and time frame
    //    {
    //        //----firstly, check the reference possibility of soledata------------------------------------------------//
    //        if (Soledataforscore == null)
    //        {
    //            //Debug.Log("Soledata for score calculating(Creation starts) is null!");
    //        }
    //        else
    //        {
    //            FrameTime = MainApp.My_Data_Receiver.iTimeInGame;
    //            switch (type)
    //            {
    //                case 1:
    //                    Related_Value_1 = Soledataforscore.GetdLF_LinearAve_P;
    //                    Related_Value_2 = Int_null;
    //                    break;
    //                case 2:
    //                    Related_Value_1 = Soledataforscore.GetdLB_LinearAve_P;
    //                    Related_Value_2 = Int_null;
    //                    break;
    //                case 3:
    //                    Related_Value_1 = Soledataforscore.GetdRF_LinearAve_P;
    //                    Related_Value_2 = Int_null;
    //                    break;
    //                case 4:
    //                    Related_Value_1 = Soledataforscore.GetdRB_LinearAve_P;
    //                    Related_Value_2 = Int_null;
    //                    break;
    //                case 5:
    //                    Related_Value_1 = Soledataforscore.GetdLF_LinearAve_P;
    //                    Related_Value_2 = Soledataforscore.GetdRF_LinearAve_P;
    //                    break;
    //                case 6:
    //                    Related_Value_1 = Soledataforscore.GetdLB_LinearAve_P;
    //                    Related_Value_2 = Soledataforscore.GetdRB_LinearAve_P;
    //                    break;
    //                case 7:
    //                    Related_Value_1 = Soledataforscore.GetdLF_LinearAve_P;
    //                    Related_Value_2 = Soledataforscore.GetdRB_LinearAve_P;
    //                    break;
    //                case 8:
    //                    Related_Value_1 = Soledataforscore.GetdLB_LinearAve_P;
    //                    Related_Value_2 = Soledataforscore.GetdRF_LinearAve_P;
    //                    break;
    //                case 9:
    //                    Related_Value_1 = Soledataforscore.GetdLF_LinearAve_P;
    //                    Related_Value_2 = Soledataforscore.GetdLB_LinearAve_P;
    //                    break;
    //                case 10:
    //                    Related_Value_1 = Soledataforscore.GetdRF_LinearAve_P;
    //                    Related_Value_2 = Soledataforscore.GetdRB_LinearAve_P;
    //                    break;
    //                default:
    //                    break;
    //            }
    //        }
    //        //----secondly, update the command data on the base of different phases -----------------------------//
    //        if (Phase == "Reaction starts")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_ReactionInit(FrameTime, Related_Value_1, Related_Value_2, OneBalance);
    //        }
    //        else if (Phase == "Reaction")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_ReactionUpdate(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Reaction ends")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_ReactionEnd(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Execution")
    //        {

    //            FarbspielCommandMissionData.CommandMissionData_ExecutionPhase_Update(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Execution ends")
    //        {

    //            FarbspielCommandMissionData.CommandMissionData_ExecutionPhase_Finish(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Releasing")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_ReleasePhase_Update(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Released")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_ReleasePhase_Finish(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Tracking")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_TracktingPhase_Update(FrameTime);
    //        }
    //        else if (Phase == "Interruption")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_InterruptionPhase_Update(FrameTime, Related_Value_1, Related_Value_2);
    //        }
    //        else if (Phase == "Endcalculation")
    //        {
    //            FarbspielCommandMissionData.CommandMissionData_Score_EndCalculating();
    //            FarbspielCommandData.FarbspielCommandMissiondataList.Add(FarbspielCommandMissionData);
    //        }
    //    }
    //}

    //void I_ScoreSystem_Farbspiel.CommandData_Manager_ScoreSummary()
    //{
    //    if (FarbspielCommandData.FarbspielCommandMissiondataList == null || FarbspielCommandData.FarbspielCommandMissiondataList.Count == 0)
    //    {
    //        //Debug.Log("FarbspielCommandData.FarbspielCommandMissiondataList==null|| FarbspielCommandData.FarbspielCommandMissiondataList.Count == 0");
    //    }
    //    else
    //    {

    //        foreach (Score.CommandMissionData CommandMissionData in FarbspielCommandData.FarbspielCommandMissiondataList)
    //        {
    //            this.Farbspiel_TotalScore += CommandMissionData.Score;
    //            this.Farbspiel_TotalReactionScore += CommandMissionData.CommandReaction_Starscore;
    //            this.Farbspiel_TotalExcutionScore += CommandMissionData.CommandExecution_Starscore;
    //        }
    //        FarbspielCommandData.Commanddata_Summary();

    //    }
    //}

    //void I_ScoreSystem_Ballonfarht.ScoreData_Manager(string Phase, int MaxNumOfSmiley, Vector3[] SmileyPositions, Vector3 Vect3_BallonPos, Vector3 Vect3_BallonIdealPos, Vector3 Vect3_BallonIdealInput, Vector3 SoleRealInputValue, bool UptoDown_CrossIdealline_flag, bool DowntoUp_CrossIdealline_flag, bool Upedge_Collision_flag, bool Downedge_Collision_flag, /*bool FlyingUp_Control_flag, bool FlyingDown_Control_flag,*/ bool Resetflag, Vector2 ResetPos)
    //{

    //    //Vector2 Vect3_BallonPos, Vector2 Vect3_BallonIdealPos,int MissionNum,bool UptoDown_CrossIdealline_flag, bool DowntoUp_CrossIdealline_flag, bool Upedge_Collision_flag, bool Downedge_Collision_flag, bool FlyingUp_Control_flag, bool FlyingDown_Control_flag, bool Resetflag, Vector2 ResetPos

    //    int MissionNum = 0;
    //    int i = 0;
    //    List<float> SquaredErrorList = new List<float>();
    //    float Sum_SquaredError = 0.0f;
    //    float Average_squarederror = 0.0f;

    //    if (Phase == "Ballonfahren")
    //    {


    //        if (MainApp.Command_Score_Manager.ActiveMissionList == null || MainApp.Command_Score_Manager.ActiveMissionList.Count == 0)
    //        {
    //            //Debug.Log("There are no active missions!");
    //        }
    //        else
    //        {
    //            foreach (string ActiveMission in MainApp.Command_Score_Manager.ActiveMissionList)
    //            {
    //                Ballonfahrt_Data.BallonfahrtData_Update(MaxNumOfSmiley, Vect3_BallonPos, Vect3_BallonIdealPos, Vect3_BallonIdealInput, SoleRealInputValue, ActiveMission, UptoDown_CrossIdealline_flag, DowntoUp_CrossIdealline_flag, Upedge_Collision_flag, Downedge_Collision_flag, /*FlyingUp_Control_flag, FlyingDown_Control_flag,*/ Resetflag, ResetPos);
    //            }
    //        }



    //        if (MainApp.My_Data_Receiver.SoledataSaver == null)
    //        {
    //            //Debug.Log("Soledataforscore==null");
    //        }
    //        else
    //        {
    //            Savesoledatalist.Add(MainApp.My_Data_Receiver.SoledataSaver);
    //        }

    //    }
    //    else if (Phase == "Ballonlanded")
    //    {
    //        Ballonfahrt_Data.Ballonfahrtdate_ScoreUpdate(SmileyPositions);

    //        //Average_squarederror = 0.0f;
    //        ////compare the ballons´ route and perfectline
    //        //foreach (Vector2 BallonRoute_Position in Ballonfahrt_Data.BallonPositions)
    //        //{
    //        //    if (BallonRoute_Position.x < Ballonfahrt_Data.BallonIdealPositions[0].x || BallonRoute_Position.x > Ballonfahrt_Data.BallonIdealPositions[Ballonfahrt_Data.BallonIdealPositions.Count - 1].x)
    //        //    {
    //        //        //this BallonRoute_Position is out of calculating
    //        //    }
    //        //    else
    //        //    {
    //        //        if(Ballonfahrt_Data.BallonIdealPositions.Count!= Ballonfahrt_Data.BallonPositions.Count)
    //        //        {
    //        //            //BallonIdealPositions and BallonPositions of Ballonfahrt_Data are wrong
    //        //            //Debug.Log("BallonIdealPositions and BallonPositions of Ballonfahrt_Data are wrong!");
    //        //        }
    //        //        else
    //        //        {
    //        //            SquaredErrorList.Clear();
    //        //            for (i = 0; i < Ballonfahrt_Data.BallonIdealPositions.Count; i++)
    //        //            {
    //        //                float SquaredError = Ballonfahrt_Data.BallonIdealPositions[i].y - Ballonfahrt_Data.BallonPositions[i].y;
    //        //                SquaredErrorList.Add(SquaredError);
    //        //            }

    //        //            foreach (float Squarederror in SquaredErrorList)
    //        //            {
    //        //                Sum_SquaredError += Squarederror;
    //        //            }
    //        //            Average_squarederror = Sum_SquaredError / SquaredErrorList.Count;
    //        //            SquaredErrorList.Clear();
    //        //        }
    //        //    }

    //        //}


    //        //if (Average_squarederror <= 600 * 0.125f)
    //        //{
    //        //    Ballonfahrt_Data.Ballonfahrtdate_ScoreUpdate(100, Average_squarederror);
    //        //}
    //        //else
    //        //{
    //        //    Ballonfahrt_Data.Ballonfahrtdate_ScoreUpdate(Convert.ToInt32(100 * (1 - Average_squarederror / 600.0f)), Average_squarederror);
    //        //}





    //    }
    //}






    /// <summary>
    /// the score data manager fun for apfel spiel
    /// </summary>
    //void I_ScoreSystem_Apfelspiel.ScoreData_Manager()
    //{
    //    //int exp= Apfelspielscoredata.GetApfelnum;
    //}
    //void I_ScoreSystem_Farbspiel.SaveScoredata_Csv()
    //{
    //    Containter.FarbspielDataContainter FarbspielDataContainter = new Containter.FarbspielDataContainter();
    //    FarbspielDataContainter.FarbspielDataContainer_Manager(ref FarbspielCommandData, ref Savesoledatalist);
    //    Savesoledatalist.Clear();
    //    Containter.FarbspielDataHtmlContainer FarbspielDatahtmlcontainter = new Containter.FarbspielDataHtmlContainer();
    //    try
    //    {
    //        FarbspielDatahtmlcontainter.InsertParameters_HtmlScripts(ref FarbspielCommandData);
    //    }
    //    catch (Exception ep)
    //    {
    //        //Debug.Log(ep);
    //    }

    //}
    //void I_ScoreSystem_Ballonfarht.SaveScoredata_Csv()
    //{
    //    Containter.BallonfahrtDataContainer BallonfahrtdataContainter = new Containter.BallonfahrtDataContainer();
    //    BallonfahrtdataContainter.BallonfahrtDataContainer_Manager(Ballonfahrt_Data, Savesoledatalist);
    //    Savesoledatalist.Clear();
    //    Containter.BallonfahrtDataHtmlContainer Ballonfahrthtmlcontainer = new Containter.BallonfahrtDataHtmlContainer();
    //    Ballonfahrthtmlcontainer.InsertParameters_HtmlScripts(ref Ballonfahrt_Data);
    //}
    //void I_ScoreSystem_Apfelspiel.SaveScoredata_Csv()
    //{
    //}








}
