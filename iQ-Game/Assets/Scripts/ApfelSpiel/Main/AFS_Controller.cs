using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// Main class of controler, to manage all the elements.
/// </summary>
public partial class AFS_Controller : AFS_Element, IPressuresInputCallback, IMenuManagerMusicControlCallback
{
    [Header("Game background music controller")]
    public GameBackgroundMusicManager BackgroundMusicManager;

    [Header("Normalized pressure values of different foot areas")]
    public float NormalizedLeftPre;
    public float NormalizedRightPre;
    [Header("Thresholds to scale the pressures")]
    public float PressureScaleRate = 1.0f;

    // Use this for initialization
    void Start()
    {
        MainApp.MyMenuManager.SetMusicControlCallback(this);
        this.AFS_App.Afs_model.AFS_model_Init();
        this.AFS_App.Afs_view.AFS_View_Init();
        this.AFS_Controller_Init();

        this.AFS_App.Afs_model.Apples_Positions_Init();
        this.AFS_App.Afs_model.Apples_Positions_TutorialPhase_Init();

        if (this.AFS_App.Afs_model.Gamedatacontainer != null)
        {
            if (this.AFS_App.Afs_model.Gamedatacontainer.GameData.getWithTutorial())
            {
                this.AFS_App.Afs_viewpresenter.EnablePractice();
            }
            else
            {
                this.AFS_App.Afs_model.AFS_Step = 20;
                this.AFS_App.Afs_viewpresenter.EnableGame();
                this.AFS_App.Afs_controller.GamePanel_Init();
            }
        }
        else
        {
            this.AFS_App.Afs_viewpresenter.EnablePractice();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!MainApp.MyMenuManager.WasPaused)
        {
            if (AFS_App.Afs_model.AFS_Step == 0)
            {
                HomePanel_Update_Fun();
            }
            else if (AFS_App.Afs_model.AFS_Step >= 1 && AFS_App.Afs_model.AFS_Step < 20)
            {
                TutorialPanel_Update_Fun();

            }
            else if (AFS_App.Afs_model.AFS_Step == 20)
            {
                //GamePanel_Update_Fun();
                GamePanel_Update();
            }
            else if (AFS_App.Afs_model.AFS_Step == 30)
            {
                //ResultPanel_Update_Fun();
            }
            else if (AFS_App.Afs_model.AFS_Step == 40)
            {
                SettingPanel_Update_Fun();
            }
            else if (AFS_App.Afs_model.AFS_Step == -1)//tutorial phase
            {
                Tutorialphase_Update();
            }
        }

       
    }

    //void FixedUpdate()
    //{
    //    if (!AFS_App.Process_controller.gamePaused && AFS_App.Afs_model.AFS_Step == 20
    //        && AFS_App.Afs_model.Realtime_Task_Name != "Preparation" && AFS_App.Afs_model.Realtime_Task_Name != "End")
    //    {

    //        AFS_App.Afs_model.SaveFrameData();
    //    }
    //}

    public void AFS_Controller_Init()
    {

    }

    /// <summary>
    /// callback function of the IMenuManagerMusicControlCallback from MenuManger
    /// </summary>
    public void OnVolumeChanged(float volume)
    {
        BackgroundMusicManager.ChangeMusicVolume(volume);
    }
}

/// <summary>
/// Partical class especially for the control of home Panel
/// </summary>
public partial class AFS_Controller : AFS_Element
{
    private void HomePanel_Update_Fun()
    {
        AFS_App.Afs_view.AFS_Homepanel_View_Funs();
        if (AFS_App.Afs_model.Apples_reset_flag == true)
        {
            AFS_App.Afs_model.Apples_Destroy();
            AFS_App.Afs_model.TutorialsApples_Destroy();
            AFS_App.Afs_model.Apples_reset_flag = false;
        }
    }
}


/// <summary>
/// Partical class especially for the control of game Panel
/// </summary>
public partial class AFS_Controller : AFS_Element
{
    /// <summary>
    /// Callback function of IPressureSimulatorCallback
    /// </summary>
    /// <param name="leftMtkPre">pressure value of the left forefoot</param>
    /// <param name="rightMtkPre">pressure value of the right forefoot</param>
    /// <param name="leftCalPre">pressure value of the left heel</param>
    /// <param name="rightCalPre">pressure value of the right heel</param>
    public void OnNormalizedPressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        NormalizedLeftPre = GetScaledPressure(leftMtkPre);
        NormalizedRightPre = GetScaledPressure(rightMtkPre);
    }

    /// <summary>
    /// This function scales the normalized pressure according to the difficulty level
    /// Therefore, the player won´t have to apply extreme strong pressure at difficult tasks because the pressure values will be zoomed up with this function
    /// </summary>
    /// <param name="original_pre">the original pressure without scaling</param>
    /// <returns>the scaling rate in float</returns>
    private float GetScaledPressure(float original_pre)
    {
        if (AFS_App.Afs_model.ReactionTimeOverLimit && IsTaskRequiredPressureScaling())
        {
            PressureScaleRate = 1.4f;
        } else
        {
            PressureScaleRate = 1.0f;
        }

        //if (AFS_App.Afs_model.DifficultyLevel==-2 && IsTaskRequiredPressureScaling())
        //{
        //    PressureScaleRate = 1.4f;
        //}
        //else if (AFS_App.Afs_model.DifficultyLevel == -1 && IsTaskRequiredPressureScaling())
        //{
        //    PressureScaleRate = 1.2f;
        //}

        if (PressureScaleRate * original_pre <= 4096.0f)
        {
            //Debug.Log("Sensor pressures were scaled up for"+ PressureScaleRate*100.0f + "%, from " + original_pre + " to " + PressureScaleRate * original_pre);
            return PressureScaleRate * original_pre;
        } else
        {
            //Debug.Log("Sensor pressures were scaled up for" + PressureScaleRate * 100.0f + "%, from " + original_pre + " to " + 4096.0f);
            return 4096.0f;
        }

    }

    /// <summary>
    /// A function that checks whether the pressure scaling is necessary in the current task
    /// </summary>
    /// <returns>if yes, returns true</returns>
    private bool IsTaskRequiredPressureScaling()
    {
        if (AFS_App.Afs_model.gameLevel== Game.Level.shortV)
        {
            return (AFS_App.Afs_model.Falled_Apple_Num == 5 || AFS_App.Afs_model.Falled_Apple_Num == 6);
        } else if (AFS_App.Afs_model.gameLevel == Game.Level.middleV)
        {
            // pressure scaling is necessary during tasks 5,6,11,12 which have apples located very far away from the middle point
            return (AFS_App.Afs_model.Falled_Apple_Num == 5 || AFS_App.Afs_model.Falled_Apple_Num == 6 || AFS_App.Afs_model.Falled_Apple_Num == 11 || AFS_App.Afs_model.Falled_Apple_Num == 12);
        }
        if (AFS_App.Afs_model.gameLevel == Game.Level.longV)
        {
            return (AFS_App.Afs_model.Falled_Apple_Num == 5 || AFS_App.Afs_model.Falled_Apple_Num == 6 || AFS_App.Afs_model.Falled_Apple_Num == 11 || AFS_App.Afs_model.Falled_Apple_Num == 12
                || AFS_App.Afs_model.Falled_Apple_Num == 17 || AFS_App.Afs_model.Falled_Apple_Num == 18);
        }
        if (AFS_App.Afs_model.gameLevel == Game.Level.middleV)
        {
            return (AFS_App.Afs_model.Falled_Apple_Num == 5 || AFS_App.Afs_model.Falled_Apple_Num == 6 || AFS_App.Afs_model.Falled_Apple_Num == 11 || AFS_App.Afs_model.Falled_Apple_Num == 12
                || AFS_App.Afs_model.Falled_Apple_Num == 17 || AFS_App.Afs_model.Falled_Apple_Num == 18 || AFS_App.Afs_model.Falled_Apple_Num == 21 || AFS_App.Afs_model.Falled_Apple_Num == 22);
        }
        return false;
    }

    /// <summary>
    /// callback method of the interface IPressuresInputCallback
    /// that sends the absolute pressures of the insole
    /// </summary>
    /// <param name="leftMtkPre"></param>
    /// <param name="rightMtkPre"></param>
    /// <param name="leftCalPre"></param>
    /// <param name="rightCalPre"></param>
    public void OnAbsolutePressuresUpdated(float leftMtkPre, float rightMtkPre, float leftCalPre, float rightCalPre)
    {
        // use OnNormalizedPressuresUpdated instead
    }


    //init func of game panel, only run one time
    public void GamePanel_Init()
    {
        /***1. Set the apples*************************/
        //if the apples are not existed or need to be created, first create the apples and add into the apples list
        if (AFS_App.Afs_model.Apples_List.Count == 0 || AFS_App.Afs_model.Apples_List == null || AFS_App.Afs_model.Apples_reset_flag == false)
        {
            AFS_App.Afs_model.Apples_List_Init();
            AFS_App.Afs_model.Apples_reset_flag = true;
        }
        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
        //AFS_App.Afs_viewpresenter.Bottom_PressureBar(AFS_App.Afs_CarController.Car_Moving_Mode);
        AFS_App.Afs_viewpresenter.Finish_Congratulation_Panel(false);
        //Start to record the frame data
        AFS_App.Afs_model.LastFrameTime = 0.0f;
        //AFS_App.Afs_model.Framesoledata_Saving_Flag = true;

        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }
        //// recheck the instance of the PressuresManager
        //if (MainApp.MyPressuresManager == null)
        //{
        //    MainApp.MyPressuresManager = GameObject.Find("Donotdestroy").GetComponentInChildren<PressuresManager>();
        //    if (MainApp.MyPressuresManager == null)
        //    {
        //        Debug.LogError(" SoleDataController could not be found in Donotdestroy");
        //    }
        //}
        // 3. initialize the data collector
        if (Application.platform == RuntimePlatform.Android)
        {
            if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV1(false, this, AFS_App.Afs_model.Gamedatacontainer.CalibrationDataSet, false, AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST), AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                MainApp.MyPressuresManager.InitPressuresInputByThorsisInsoleV2(false, this, AFS_App.Afs_model.Gamedatacontainer.CalibrationDataSet, false, AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST), AFS_App.Afs_model.Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST));
                Debug.Log(this.gameObject.name + " init pressure input by insole with saved calibration thresholds ...");
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                MainApp.MyPressuresManager.InitPressuresInputByIeeInsole(false, this, null, AFS_App.Afs_model.Gamedatacontainer.CalibrationDataSet, SoleDataEventMode.BOTH);
                Debug.Log(this.gameObject.name + " init pressure input by IEE insole with saved calibration thresholds ...");
            }
        }
        else if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            MainApp.MyPressuresManager.InitPressuresInputByKeyboard(false, this);
            Debug.Log(this.gameObject.name + " init pressure input by keyboard ...");
        }
        MainApp.MyPressuresManager.StartPressureCollection();
    }

    public void GamePanel_Update()
    {

        if ( AFS_App.Afs_model.AFS_Step == 20 && AFS_App.Afs_model.Realtime_Task_Name != "Preparation" && AFS_App.Afs_model.Realtime_Task_Name != "End")
        {
            AFS_App.Afs_model.SaveFrameData();
        }

        if (AFS_App.Afs_model.GameStatus == "Counting")
        {
            if (AFS_App.Afs_model.Start_Wait_Time < AFS_App.Afs_model.Start_Wait_Time_Threshold)
            {
                AFS_App.Afs_model.Start_Wait_Time += Time.deltaTime;
                AFS_App.Afs_viewpresenter.showStartCountDown(AFS_App.Afs_model.Start_Wait_Time_Threshold - AFS_App.Afs_model.Start_Wait_Time);
            }
            else
            {
                AFS_App.Afs_model.GameStatus = "Reset";
                AFS_App.Afs_model.Start_Wait_Time = 0.0f;
                AFS_App.Afs_viewpresenter.showStartCountDown(0);
            }
        }

        //game status changes from Reset(car reset) -> Start(wait interval and select an apple) -> Apple(apple grows bigger and falls down) ----> Reset(apple destroyed)

        if (AFS_App.Afs_model.GameStatus == "Reset")
        {
            if (AFS_App.Afs_model.Falled_Apple_Num <= 4)
            {

            }
            else
            {

            }
            AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
            if (AFS_App.Afs_CarController.Car_Moving_Mode < 3) //Mode 1 und 2
            {
                if (AFS_App.Afs_CarController.Car_Middleposition_Reset2() == false)
                {
                    //the car needs reset
                    ////Debug.Log("wait until the car is reseted!");
                }
                else
                {
                    AFS_App.Afs_model.GameStatus = "start";
                    //Debug.Log("The car is reseted!");
                    //only the car is in the middle , starts the apple
                }
            }
            else
            {
                AFS_App.Afs_model.GameStatus = "start";
                //Debug.Log("Mode 3, no reset!");
            }


        }


        if (AFS_App.Afs_model.GameStatus == "start")
        {
            //Controller
            if (AFS_App.Afs_model.Falled_Apple_Num == 0)
            {
                //The first mission, directly starts falling apple
                if (AFS_App.Afs_model.Apple_Wait_Time < AFS_App.Afs_model.Apple_Task_TimeInterval)
                {
                    AFS_App.Afs_model.Apple_Wait_Time += Time.deltaTime;
                    AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                    //Debug.Log("wait for next task...");
                }
                else
                {
                    //Debug.Log("Apple_Task_TimeInterval is " + AFS_App.Afs_model.Apple_Task_TimeInterval);

                    //then pick up an apple for growing
                    if (AFS_App.Afs_model.GameStatus == "start")
                    {
                        Apple_StartGrowing_Enable();
                        AFS_App.Afs_model.GameStatus = "Apple";
                        if (AFS_App.Afs_model.Falled_Apple_Num <= 4)
                        {
                            AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(true, 0);
                        }
                        else
                        {
                            AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                        }
                        BackgroundMusicManager.PlayBackgroundMusic(true, 0.01f);
                    }
                }
            }
            else
            {
                //then we also have to check the status of last apple, if it is falled and destroyed, then starts falling an apple
                if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List[AFS_App.Afs_model.Falling_Apple_Number].Apple_Status == "Destroyed")
                {
                    if (AFS_App.Afs_model.Apple_Wait_Time < AFS_App.Afs_model.Apple_Task_TimeInterval)
                    {
                        AFS_App.Afs_model.Apple_Wait_Time += Time.deltaTime;
                        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                        ////Debug.Log("wait a time interval to start next task... current time " + AFS_App.Afs_model.Apple_Wait_Time + " wait for " + AFS_App.Afs_model.Apple_Task_TimeInterval);
                    }
                    else
                    {
                        //then pick up an apple for growing
                        if (AFS_App.Afs_model.GameStatus == "start")
                        {
                            Apple_StartGrowing_Enable();
                            AFS_App.Afs_model.GameStatus = "Apple";
                            if (AFS_App.Afs_model.Falled_Apple_Num <= 4)
                            {
                                AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(true, 0);
                            }
                            else
                            {
                                AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                            }

                        }
                    }
                }
                else
                {
                    //Debug.Log("Wait the last apple falling");
                }

            }

        }


        if (AFS_App.Afs_model.GameStatus == "Apple")
        {
            //AFS_App.Afs_CarController.UpdateCarPositionsWithJointMotor(AFS_App.Afs_model.GetControlFootSide(), NormalizedLeftPre, NormalizedRightPre);
            AFS_App.Afs_CarController.UpdateCarPositionWithTransform(AFS_App.Afs_model.GetControlFootSide(), NormalizedLeftPre, NormalizedRightPre);
       }

        //View
        AFS_App.Afs_view.AFS_Gamepanel_View_Update();

        if (AFS_App.Afs_model.Falled_Apple_Num >= 0 && AFS_App.Afs_model.Falled_Apple_Num < 1)
        {
            AFS_App.Afs_model.Realtime_Task_Name = "Preparation";
        }
        else if (AFS_App.Afs_model.Falled_Apple_Num >= 1 && AFS_App.Afs_model.Falled_Apple_Num <= AFS_App.Afs_model.Apples_Total_SetNumber)
        {
            AFS_App.Afs_model.Realtime_Task_Name = "V1D1A" + AFS_App.Afs_model.Falled_Apple_Num;
        }
        else
        {
            AFS_App.Afs_model.Realtime_Task_Name = "End";
        }


        //if (AFS_App.Afs_model.Framesoledata_Saving_Flag == false)
        //{
        //    AFS_App.Afs_model.CurrentFrameTime = 0.0f;
        //    AFS_App.Afs_model.LastFrameTime = 0.0f;
        //    // AFS_App.Afs_model.Framesoledata_Saving_SampleTime = 0.0f;
        //}
        //else
        //{
        //    if ( AFS_App.Afs_model.FrameDataShouldSave(Time.deltaTime))
        //    {
        //        if (AFS_App.Afs_model.Falled_Apple_Num >= 0 && AFS_App.Afs_model.Falled_Apple_Num < 1)
        //        {
        //            AFS_App.Afs_model.Realtime_Task_Name = "Preparation";
        //        }
        //        else if (AFS_App.Afs_model.Falled_Apple_Num >= 1 && AFS_App.Afs_model.Falled_Apple_Num <= AFS_App.Afs_model.Apples_Total_SetNumber)
        //        {
        //            AFS_App.Afs_model.Realtime_Task_Name = "V1D1A" + AFS_App.Afs_model.Falled_Apple_Num;
        //        }
        //        else
        //        {
        //            AFS_App.Afs_model.Realtime_Task_Name = "End";

        //        }

        //        Vector3 Carposition = new Vector3();
        //        Vector3 Applepositon = new Vector3();
        //        string status = "Reset";
        //        if (AFS_App.Afs_model.Falled_Apple_Num >= 1 && AFS_App.Afs_model.Falled_Apple_Num <= AFS_App.Afs_model.Apples_Total_SetNumber)
        //        {
        //            if (AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number] != null)
        //            {
        //                Apple Applescript = AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number].GetComponent<Apple>();
        //                Carposition = AFS_App.Afs_CarController.Car.gameObject.transform.position;
        //                Applepositon = Applescript.gameObject.transform.position;
        //                status = Applescript.Apple_Status + "/" + Applescript.Car_Status;
        //            }
        //        }

        //        Score.AfsFrameRecord Afs_analysisdata = new Score.AfsFrameRecord();
        //        Afs_analysisdata.AFS_Analysedaten_Init(AFS_App.Afs_model.Playerdata,
        //            AFS_App.Afs_model.Realtime_Task_Name,
        //            AFS_App.Afs_model.CurrentFrameTime,
        //            status,
        //            MainApp.My_Data_Receiver.SoledataSaver,
        //            Carposition, Applepositon);
        //        AFS_App.Afs_model.Afs_data.afsFrameRecords.Add(Afs_analysisdata);
        //    }
        //}

        if (AFS_App.Afs_model.appleTestFinished)
        {
            if (AFS_App.Afs_model.navigationWaitTime < AFS_App.Afs_model.navigationWaitTimeThreshold)
            {
                AFS_App.Afs_model.navigationWaitTime += Time.deltaTime;
            }
            else
            {
                AFS_App.Afs_model.navigationWaitTime = 0.0f;
                AFS_App.Afs_model.appleTestFinished = false;

                //save the score data to GameDataContainer
                if (AFS_App.Afs_model.Gamedatacontainer != null)
                {
                    Game.AfsScoreData NewAfsScoreData = new Game.AfsScoreData(AFS_App.Afs_model.gameLevel, AFS_App.Afs_model.Collect_Apples_Num, AFS_App.Afs_model.Apples_Total_SetNumber);
                    //Debug.Log("save afs test score to Gamedatacontainer. Game level: " + AFS_App.Afs_model.gameLevel + " Get Apples: " + NewAfsScoreData.GetScore());
                    AFS_App.Afs_model.Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Add(NewAfsScoreData);
                }

                AFS_App.Afs_viewpresenter.Game_Panel.SetActive(false);

                StartCoroutine(waitAndLoad());
                //if (AFS_App.Afs_model.Gamedatacontainer != null)
                //{
                //    AFS_App.Afs_model.Gamedatacontainer.loadNextTest();
                //}
                //AFS_App.Afs_eventer.Navigation_Panel_Next_Btn_Eventer();
                //AFS_App.Afs_eventer.Navigation_Panel_Next_Btn_Eventer(); //run twice to skip the result panel
            }
        }



    }

    IEnumerator waitAndLoad()
    {
        yield return new WaitForSeconds(1);


        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();

        //if (AFS_App.Afs_model.Gamedatacontainer != null)
        //{
        //    AFS_App.Afs_model.Gamedatacontainer.loadNextTest();
        //}
    }


    private void Apple_StartGrowing_Enable()
    {
        if (AFS_App.Afs_model.Apples_List.Count > 0)
        {
            for (int i = AFS_App.Afs_model.Falled_Apple_Num; i < AFS_App.Afs_model.Apples_List.Count; i++)
            {
                Apple Applescript = AFS_App.Afs_model.Apples_List[i].GetComponent<Apple>();
                if (Applescript.Apple_Status == "Disable")
                {
                    Applescript.Apple_Status = "Growing";
                    Applescript.Apple_Num = AFS_App.Afs_model.Falled_Apple_Num;

                    Score.AFS_MissionData Apple_Missiondata = new Score.AFS_MissionData();
                    Apple_Missiondata.AFS_MissionData_Init(Applescript.Apple_Num, Applescript.Apple_LifeTime);
                    AFS_App.Afs_model.AFS_Scoredata.MissionData_List.Add(Apple_Missiondata);

                    AFS_App.Afs_model.Falled_Apple_Num++;
                    AFS_App.Afs_model.Falling_Apple_Number = i; //the enabled apple number 
                    //different line among modes
                    AFS_App.Afs_model.AFS_Scoredata.MissionData_List[AFS_App.Afs_model.Falling_Apple_Number].AfsMissionStart(Time.time, AFS_App.Afs_model.Falling_Apple_Number, Applescript.Apple_LifeTime, AFS_App.Afs_CarController.Car.transform.position.x, AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number].transform.position, AFS_App.Afs_CarController.Car_Width_in_Worldspace, AFS_App.Afs_CarController.MostorSpeed_Unit * AFS_App.Afs_model.Car_Speed_Parameter);
                    AFS_App.Afs_CarController.Car_Target_Position_x = AFS_App.Afs_model.Apples_List[AFS_App.Afs_model.Falling_Apple_Number].transform.position.x;
                    //jump out the for loop
                    AFS_App.Afs_model.GameStatus = "Apple";
                    //AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(true, AFS_App.Afs_model.AFS_Scoredata.MissionData_List[AFS_App.Afs_model.Falling_Apple_Number]._iDruck);
                    if (AFS_App.Afs_model.Falled_Apple_Num <= 4)
                    {
                        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(true, 0);
                    }
                    else
                    {
                        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                    }
                    break;
                }
                else
                {
                    //go to check the status of next apple
                }
            }

        }
        else
        {
            //all the apples falled down
        }
    }

    public void OnAllTasksFinished()
    {
        AFS_App.Afs_viewpresenter.Finish_Congratulation_Panel(true);
        //AFS_App.Afs_viewpresenter.Bottom_PressureBar(3); //disable the bottom pressurebar
        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);

        //AFS_App.Afs_model.Framesoledata_Saving_Flag = false;
        AFS_App.Afs_model.Model_Afs_data_Save();


        AFS_App.Afs_model.appleTestFinished = true;

        MainApp.MyPressuresManager.StopPressureCollection();

        BackgroundMusicManager.StopBackgroundMusic(true, 0.005f);

    }



    /// <summary>
    /// an event function to restart the apple game
    /// </summary>
    public void RetryAppleGame()
    {
        if (AFS_App.Afs_model.AFS_Step == 20)
        {
            //save the score data to GameDataContainer
            if (AFS_App.Afs_model.Gamedatacontainer != null)
            {
                Game.AfsScoreData NewAfsScoreData = new Game.AfsScoreData(AFS_App.Afs_model.gameLevel, AFS_App.Afs_model.Collect_Apples_Num, AFS_App.Afs_model.Apples_Total_SetNumber);
                //Debug.Log("save afs test score to Gamedatacontainer. Game level: " + AFS_App.Afs_model.gameLevel + " Get Apples: " + NewAfsScoreData.GetScore());
                AFS_App.Afs_model.Gamedatacontainer.tTestsScoreData.GetAfsTestsScoreDataList().Add(NewAfsScoreData);
            }

            AFS_App.Afs_model.Model_Afs_data_Save();

        }
        // user played balloon game only once ...
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}


/// <summary>
/// Partical class especially for the control of Tutorial Panel
/// </summary>
public partial class AFS_Controller : AFS_Element
{
    public void TutorialPanel_Update_Fun()
    {
        AFS_App.Afs_view.AFS_Tutorialpanel_View_Funs();

    }
}



/// <summary>
/// Partical class especially for the control of Setting Panel 
/// </summary>
public partial class AFS_Controller : AFS_Element
{
    private void SettingPanel_Update_Fun()
    {
        AFS_App.Afs_view.AFS_Settingpanel_View_Funs();


        AFS_App.Afs_viewpresenter.SettingPanel_Viewpresenter_Update();
    }

}


/// <summary>
/// Partical class especially for the control of Result Panel 
/// </summary>
public partial class AFS_Controller : AFS_Element
{
    private void ResultPanel_Update_Fun()
    {
        //Put to the first step ....
        //AFS_App.Afs_eventer.Navigation_Panel_Next_Btn_Eventer(); //jump to next test directly...


        if (AFS_App.Afs_model.AFS_Scoredata.Apples_Falling_Finish_Flag == true)
        {
            if (AFS_App.Afs_model.AFS_Scoredata.Score_Calculated_Flag == false)
            {
                AFS_App.Afs_model.AFS_Scoredata.AFS_ScoreData_Calculation(AFS_App.Afs_model.gameLevel);
                AFS_App.Afs_model.AFS_Scoredata.Score_Calculated_Flag = true;
            }
        }
        if (AFS_App.Afs_model.AFS_Scoredata.Score_Calculated_Flag == false)
        {
            AFS_App.Afs_model.AFS_Scoredata.AFS_ScoreData_Calculation(AFS_App.Afs_model.gameLevel);
            AFS_App.Afs_model.AFS_Scoredata.Score_Calculated_Flag = true;
        }
        AFS_App.Afs_viewpresenter.Task_result_panel_Update();
        AFS_App.Afs_viewpresenter.ResultsPanel_Ergebnis_Function(AFS_App.Afs_model.AFS_Scoredata);
        // AFS_App.Afs_viewpresenter.Zusammenfassung_Panel_func(AFS_App.Afs_model.AFS_Scoredata);


        //if (AFS_App.Afs_model.navigationWaitTime < AFS_App.Afs_model.navigationWaitTimeThreshold)
        //{
        //    AFS_App.Afs_model.navigationWaitTime += Time.deltaTime;
        //}
        //else
        //{
        //    AFS_App.Afs_model.navigationWaitTime = 0.0f;
        //    AFS_App.Afs_eventer.Navigation_Panel_Next_Btn_Eventer();
        //}

        //go to next test directly
        AFS_App.Afs_eventer.Navigation_Panel_Next_Btn_Eventer();

    }
}

/// <summary>
/// Partical class for Tutorialphase
/// </summary>
public partial class AFS_Controller : AFS_Element
{
    public void Tutorialphase_Init()
    {
        /***1. Set the apples*************************/
        //if the apples are not existed or need to be created, first create the apples and add into the apples list
        if (AFS_App.Afs_model.Apples_List.Count == 0 || AFS_App.Afs_model.Apples_List == null || AFS_App.Afs_model.Apples_reset_flag == false)
        {
            AFS_App.Afs_model.Apples_List_TutorialPhase_Init(); //tutorial phase apple setting
            AFS_App.Afs_model.Apples_reset_flag = true;
        }

        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
        //AFS_App.Afs_viewpresenter.Bottom_PressureBar(AFS_App.Afs_CarController.Car_Moving_Mode);
        AFS_App.Afs_viewpresenter.Finish_Congratulation_Panel(false);
    }

    public void Tutorialphase_Update()
    {
        //game status changes from Reset(car reset) -> Start(wait interval and select an apple) -> Apple(apple grows bigger and falls down) ----> Reset(apple destroyed)

        if (AFS_App.Afs_model.GameStatus == "Reset")
        {
            AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
            if (AFS_App.Afs_CarController.Car_Moving_Mode < 3) //Mode 1 und 2
            {
                if (AFS_App.Afs_CarController.Car_Middleposition_Reset2() == false)
                {
                    //the car needs reset
                    //Debug.Log("wait until the car is reseted!");
                }
                else
                {
                    AFS_App.Afs_model.GameStatus = "start";
                    //Debug.Log("The car is reseted!");
                    //only the car is in the middle , starts the apple
                }
            }
            else
            {
                AFS_App.Afs_model.GameStatus = "start";
                //Debug.Log("Mode 3, no reset!");
            }


        }


        if (AFS_App.Afs_model.GameStatus == "start")
        {
            //Controller
            if (AFS_App.Afs_model.Falled_Apple_Num == 0)
            {
                //The first mission, directly starts falling apple
                if (AFS_App.Afs_model.Apple_Wait_Time < AFS_App.Afs_model.Apple_Task_TimeInterval)
                {
                    AFS_App.Afs_model.Apple_Wait_Time += Time.deltaTime;
                    AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                }
                else
                {
                    //then pick up an apple for growing
                    if (AFS_App.Afs_model.GameStatus == "start")
                    {
                        Apple_StartGrowing_Enable();
                        AFS_App.Afs_model.GameStatus = "Apple";
                        if (AFS_App.Afs_model.Falled_Apple_Num <= 4)
                        {
                            AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(true, 0);
                        }
                        else
                        {
                            AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                        }
                    }
                }
            }
            else
            {
                //then we also have to check the status of last apple, if it is falled and destroyed, then starts falling an apple
                if (AFS_App.Afs_model.AFS_Scoredata.MissionData_List[AFS_App.Afs_model.Falling_Apple_Number].Apple_Status == "Destroyed")
                {
                    if (AFS_App.Afs_model.Apple_Wait_Time < AFS_App.Afs_model.Apple_Task_TimeInterval)
                    {
                        AFS_App.Afs_model.Apple_Wait_Time += Time.deltaTime;
                        AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                    }
                    else
                    {
                        //then pick up an apple for growing
                        if (AFS_App.Afs_model.GameStatus == "start")
                        {
                            Apple_StartGrowing_Enable();
                            AFS_App.Afs_model.GameStatus = "Apple";
                            if (AFS_App.Afs_model.Falled_Apple_Num <= 4)
                            {
                                AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(true, 0);
                            }
                            else
                            {
                                AFS_App.Afs_CarController.Pressure_Rect_Position_Controll_Fun(false, 0);
                            }
                        }
                    }
                }
                else
                {
                    //Debug.Log("Wait the last apple falling");
                }

            }

        }

        if (AFS_App.Afs_model.GameStatus == "Apple")
        {
            //AFS_App.Afs_CarController.UpdateCarPositionsWithJointMotor(AFS_App.Afs_model.GetControlFootSide(), NormalizedLeftPre, NormalizedRightPre);
            AFS_App.Afs_CarController.UpdateCarPositionWithTransform(AFS_App.Afs_model.GetControlFootSide(), NormalizedLeftPre, NormalizedRightPre);
        }

        //View
        AFS_App.Afs_view.AFS_Gamepanel_View_Tutorialphase_Update();


    }

}

