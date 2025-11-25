using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RABModel : RABMainAppElement
{
    public FootAreasInputData FootAreas_InputData = new FootAreasInputData();
    public MainGameDataContainer Gamedatacontainer = null;
    public float leftMtkMaxPre;
    public float leftMtkMinPre;
    public float leftHeelMaxPre;
    public float leftHeelMinPre;
    public float rightMtkMaxPre;
    public float rightMtkMinPre;
    public float rightHeelMaxPre;
    public float rightHeelMinPre;
    public Sole.SoleData InsoleData = new Sole.SoleData();
    private int pressureSmoothingIndex = 1;
    private List<float> LeftFrontHistoryInputValue = new List<float>();
    private List<float> LeftBackHistoryInputValue = new List<float>();
    private List<float> RightFrontHistoryInputValue = new List<float>();
    private List<float> RightBackHistoryInputValue = new List<float>();
    public Game.PlayerData Playerdata = new Game.PlayerData();
    public string Game_Start_Time = string.Empty;
    public string Result_Output_FilePath = string.Empty;
    public string Result_Output_ScreenshotName = string.Empty;
    public Game.Level gameLevel = Game.Level.shortV;

    // Use this for initialization
    void Start () {
        Init_Playerdata_BeforeGame();
    }
	
	// Update is called once per frame
	void Update () {
        ModelUpdate();
    }

    public void Init_Playerdata_BeforeGame()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
        }
        catch (System.Exception MyreceiverException)
        {
            //Debug.Log(this.gameObject.name + " user data is missing! ");
            //Debug.Log(MyreceiverException);
        }

        //MainGameDataContainer Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
        if (Gamedatacontainer.Userdata == null)
        {
            //there is no user data which was transfered from start scene!
            //Debug.Log("there is no user data which was transfered from start scene!");
        }
        else
        {
            Playerdata = Gamedatacontainer.Userdata;
            Game_Start_Time = System.DateTime.Now.ToString(Const.DEFAULT_DATE_FORMAT);
            Result_Output_FilePath = this.Playerdata.ProbandId + "-" + this.Game_Start_Time;
            Result_Output_ScreenshotName = "RAB-Ergebnis.png";
        }

        if (Gamedatacontainer.GameData == null)
        {
            //Debug.LogError("No game data in Gamedatacontainer.");
        }
        else
        {
            this.gameLevel = Gamedatacontainer.GameData.getGameLevel();
            //Debug.Log("Afs game level is " + this.gameLevel);
        }

        if (Gamedatacontainer != null)
        {
            Gamedatacontainer.setTestLoaded();
            this.pressureSmoothingIndex = Gamedatacontainer.GameData.getPressureSmoothingIndex(Scenes.APPLE_TEST);
            //Debug.Log("get PressureSmoothingIndex of Afs: " + this.pressureSmoothingIndex);
        }

        if (Gamedatacontainer.CalibrationDataSet != null)
        {
            leftMtkMaxPre = Gamedatacontainer.CalibrationDataSet.leftMtkMaxPre;
            leftMtkMinPre = Gamedatacontainer.CalibrationDataSet.leftMtkMinPre;

            rightMtkMaxPre = Gamedatacontainer.CalibrationDataSet.rightMtkMaxPre;
            rightMtkMinPre = Gamedatacontainer.CalibrationDataSet.rightMtkMinPre;

            leftHeelMaxPre = Gamedatacontainer.CalibrationDataSet.leftHeelMaxPre;
            leftHeelMinPre = Gamedatacontainer.CalibrationDataSet.leftHeelMinPre;

            rightHeelMaxPre = Gamedatacontainer.CalibrationDataSet.rightHeelMaxPre;
            rightHeelMinPre = Gamedatacontainer.CalibrationDataSet.rightHeelMinPre;
        }
    }

    public void ModelUpdate()
    {
        //receive the data from  mydatareceiver
        InsoleData = RabMainApp.MainApp.My_Data_Receiver.GetThorsisSole1Data();

        //this.FootAreas_InputData.Update(AFS_App.MainApp.My_Data_Receiver.FootAreas_InputData_Receiver_fun());
        //this.FootAreas_InputData.TestUpdate(2, InsoleData);
        this.FootAreas_InputData.CalibratedUpdate(4, RabMainApp.MainApp.My_Data_Receiver.GetThorsisSole1Data(), leftMtkMaxPre, leftMtkMinPre, leftHeelMaxPre, leftHeelMinPre, rightMtkMaxPre, rightMtkMinPre, rightHeelMaxPre, rightHeelMinPre);

        ////Debug.Log("new received LeftFront_InputValue " + FootAreas_InputData.LeftFront_InputValue);
        ////Debug.Log("new received LeftBack_InputValue " + FootAreas_InputData.LeftBack_InputValue);
        ////Debug.Log("new received RightFront_InputValue " + FootAreas_InputData.RightFront_InputValue);
        ////Debug.Log("new received RightBack_InputValue " + FootAreas_InputData.RightBack_InputValue);

        //left mtk
        if (LeftFrontHistoryInputValue.Count < pressureSmoothingIndex)
        {
            LeftFrontHistoryInputValue.Add(FootAreas_InputData.LeftFront_InputValue);
            //Debug.Log("LeftFront_InputValue start saving history data....");
        }
        else if (LeftFrontHistoryInputValue.Count == pressureSmoothingIndex)
        {
            for (int index = 0; index < LeftFrontHistoryInputValue.Count - 1; index++)
            {
                LeftFrontHistoryInputValue[index] = LeftFrontHistoryInputValue[index + 1];
            }

            LeftFrontHistoryInputValue[LeftFrontHistoryInputValue.Count - 1] = FootAreas_InputData.LeftFront_InputValue;

            float sum = 0.0f;
            foreach (float value in LeftFrontHistoryInputValue)
            {
                sum += value;
            }
            FootAreas_InputData.LeftFront_InputValue = sum / pressureSmoothingIndex;
            ////Debug.Log("LeftFront_InputValue: " + FootAreas_InputData.LeftFront_InputValue);
        }
        else
        {
            //Debug.Log("LeftFrontHistoryInputValue list over : " + pressureSmoothingIndex + "elements");
        }
        //foreach (float value in LeftFrontHistoryInputValue)
        //{
        //    //Debug.Log("LeftFrontHistoryInputValue  " + LeftFrontHistoryInputValue.IndexOf(value) + " value: " + value);
        //}



        //left heel
        if (LeftBackHistoryInputValue.Count < pressureSmoothingIndex)
        {
            LeftBackHistoryInputValue.Add(FootAreas_InputData.LeftBack_InputValue);
        }
        else if (LeftBackHistoryInputValue.Count == pressureSmoothingIndex)
        {
            for (int index = 0; index < LeftBackHistoryInputValue.Count - 1; index++)
            {
                LeftBackHistoryInputValue[index] = LeftBackHistoryInputValue[index + 1];
            }

            LeftBackHistoryInputValue[LeftBackHistoryInputValue.Count - 1] = FootAreas_InputData.LeftBack_InputValue;

            float sum = 0.0f;
            foreach (float value in LeftBackHistoryInputValue)
            {
                sum += value;
            }
            FootAreas_InputData.LeftBack_InputValue = sum / pressureSmoothingIndex;
            ////Debug.Log("LeftBack_InputValue: " + FootAreas_InputData.LeftBack_InputValue);
        }
        else
        {
            //Debug.Log("LeftBackHistoryInputValue list over : " + pressureSmoothingIndex + "elements");
        }

        //right mtk
        if (RightFrontHistoryInputValue.Count < pressureSmoothingIndex)
        {
            RightFrontHistoryInputValue.Add(FootAreas_InputData.RightFront_InputValue);
        }
        else if (RightFrontHistoryInputValue.Count == pressureSmoothingIndex)
        {
            for (int index = 0; index < RightFrontHistoryInputValue.Count - 1; index++)
            {
                RightFrontHistoryInputValue[index] = RightFrontHistoryInputValue[index + 1];
            }

            RightFrontHistoryInputValue[RightFrontHistoryInputValue.Count - 1] = FootAreas_InputData.RightFront_InputValue;

            float sum = 0.0f;
            foreach (float value in RightFrontHistoryInputValue)
            {
                sum += value;
            }
            FootAreas_InputData.RightFront_InputValue = sum / pressureSmoothingIndex;
            ////Debug.Log("RightFront_InputValue: " + FootAreas_InputData.RightFront_InputValue);
        }
        else
        {
            //Debug.Log("RightFrontHistoryInputValue list over : " + pressureSmoothingIndex + "elements");
        }

        //right heel
        if (RightBackHistoryInputValue.Count < pressureSmoothingIndex)
        {
            RightBackHistoryInputValue.Add(FootAreas_InputData.RightBack_InputValue);
        }
        else if (RightBackHistoryInputValue.Count == pressureSmoothingIndex)
        {
            for (int index = 0; index < RightBackHistoryInputValue.Count - 1; index++)
            {
                RightBackHistoryInputValue[index] = RightBackHistoryInputValue[index + 1];
            }

            RightBackHistoryInputValue[RightBackHistoryInputValue.Count - 1] = FootAreas_InputData.RightBack_InputValue;

            float sum = 0.0f;
            foreach (float value in RightBackHistoryInputValue)
            {
                sum += value;
            }
            FootAreas_InputData.RightBack_InputValue = sum / pressureSmoothingIndex;
            ////Debug.Log("RightBack_InputValue: " + FootAreas_InputData.RightBack_InputValue);
        }
        else
        {
            //Debug.Log("RightBackHistoryInputValue list over : " + pressureSmoothingIndex + "elements");
        }
    }

}
