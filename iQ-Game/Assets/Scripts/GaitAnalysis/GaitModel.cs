using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class GaitModel : GaitAppElement, IJsonInterface
{
    public GaitStatus CurrentStatus;
    public MainGameDataContainer Gamedatacontainer;

    private List<GaitAnalysisFrameData1> walkingCalibrationData1; //Thorsis insole v1
    private List<GaitAnalysisFrameData2> walkingCalibrationData2; //IEE insole
    private List<GaitAnalysisFrameData3> walkingCalibrationData3; //Thorsis insole v2
    public float CurrentFrameTime = 0.0f; //this time stamp will be outputed to the data files
    private float lastFrameTime = 0.0f;
    private string testDataFolder;
    public int SceneId = 1;
    public int ScenePhaseNumber = 0;
    public int SceneRoundNumber = 0;

    // Start is called before the first frame update
    void Start()
    {
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.GaitMainApp = GameObject.FindObjectOfType<GaitApp>();

        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
            if (Gamedatacontainer.Userdata != null)
            {
                this.GaitMainApp.View.ShowProbandInfo();
            }
        }
        catch (Exception ex)
        {
            Debug.Log("Gamedatacontainer is not available.." + ex);
        }

        this.ResetModelBeforeStartOrRetry();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private int waitedFrame = 0;
    public bool FrameDataShouldSave()
    {
        this.CurrentFrameTime += Time.deltaTime;
        //Debug.Log("record..." + this.CurrentFrameTime);

        if (waitedFrame < Const.FRAME_SAVING_COUNT_GAIT_ANALYSIS)
        {
            waitedFrame++;
            return false;
        }
        // save data by every five frames, time interval is 0.2s since every fixed detaltime is 0.02 s
        waitedFrame = 0;
        return true;
    }


    public void InitSensorDataContainer()
    {
        walkingCalibrationData1 = new List<GaitAnalysisFrameData1>();
        walkingCalibrationData2 = new List<GaitAnalysisFrameData2>();
        walkingCalibrationData3 = new List<GaitAnalysisFrameData3>();
    }

    public void RecordInsole1SensorData(Sole.SoleData soleData)
    {
        if (Gamedatacontainer == null)
        {
            walkingCalibrationData1.Add(new GaitAnalysisFrameData1( CurrentFrameTime,  ScenePhaseNumber,   soleData));
        } else
        {
            walkingCalibrationData1.Add(new GaitAnalysisFrameData1(CurrentFrameTime,  ScenePhaseNumber,   soleData));
        }
    }

    public void RecordInsole2SensorData(Sole.SoleData2 soleData2)
    {
        walkingCalibrationData3.Add(new GaitAnalysisFrameData3(CurrentFrameTime, ScenePhaseNumber, soleData2));

    }

    public void RecordIeeInsoleSensorData(Sole.IeeSoleData left, Sole.IeeSoleData right)
    {
        walkingCalibrationData2.Add(new GaitAnalysisFrameData2(CurrentFrameTime, ScenePhaseNumber, left, right));
    }

    public void UpdateGaitAnalysisStatus(bool started)
    {
        if (started)
        {
            this.CurrentStatus = GaitStatus.WALKING;
        }
        else
        {
            this.CurrentStatus = GaitStatus.IDLE;
        }
    }

    public bool RobotShouldWalk()
    {
        return CurrentStatus == GaitStatus.WALKING;
    }

    
    public SaveStatus saveStatus = SaveStatus.NULL;
    private PressuresInput pressuresInput;
    public bool SaveSensorDataToFile()
    {
        try
        {
            saveStatus = SaveStatus.STARTED;
            pressuresInput = MainApp.MyPressuresManager.CurrentPressuresInput;
            if ( Gamedatacontainer != null)
            {
                testDataFolder = Gamedatacontainer.Userdata.SavedFolder;

            }
            else
            {
                string applicationFolder = Application.persistentDataPath;
                Game.PlayerData  user = new Game.PlayerData();
                string folder_name = user.ProbandId + Const.FOLDERNAME;
                testDataFolder = System.IO.Path.Combine(applicationFolder, folder_name);
            }
            Thread saveCalibrationDataThread = new Thread(run);
            saveCalibrationDataThread.Start();
            return true;
        }
        catch (Exception e)
        {
            saveStatus = SaveStatus.FAILED;
            Debug.LogError(e);
            return false;
        }
    }

    void run()
    {
        if (pressuresInput == PressuresInput.THORSIS_INSOLE1)
        {
            saveCalibrationFrameDataList(walkingCalibrationData1, false);
            saveCalibrationDataInJson();
            saveStatus = SaveStatus.SUCCESS;
        }
        else if(pressuresInput == PressuresInput.THORSIS_INSOLE2)
        {
            saveCalibrationFrameDataList(walkingCalibrationData3, false);
            saveCalibrationDataInJson();
            saveStatus = SaveStatus.SUCCESS;
        }
        else if (pressuresInput == PressuresInput.IEE_INSOLE)
        {
            saveCalibrationFrameDataList(walkingCalibrationData2, false);
            saveCalibrationDataInJson();
            saveStatus = SaveStatus.SUCCESS;
        }

    }

    /// <summary>
    /// save frame data collected by thorsis insole v1
    /// </summary>
    /// <param name="frameDataList"></param>
    /// <param name="append"></param>
    void saveCalibrationFrameDataList(List<GaitAnalysisFrameData1> frameDataList, bool append)
    {
        if (frameDataList == null)
        {
            Debug.LogError("frameDataList is null!");
        }
        else if (frameDataList.Count <= 0)
        {
            Debug.LogError("frameDataList contains zero data!");
        }
        else
        {
            System.Text.StringBuilder sb = new StringBuilder();
            int index = 0;
            if (!append)
            {
                index = 0;
                foreach (System.Reflection.PropertyInfo info in frameDataList[0].GetType().GetProperties())
                {
                    sb.Append(info.Name);
                    index++;
                    if (index < frameDataList[0].GetType().GetProperties().Length)
                    {
                        sb.Append(",");
                    }
                    else if (index == frameDataList[0].GetType().GetProperties().Length)
                    {
                        sb.AppendLine();
                    }
                }
                index = 0;
                foreach (GaitAnalysisFrameData1 frameData in frameDataList)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                    {
                        object value = info.GetValue(frameData, null);
                        sb.Append(value);
                        index++;
                        if (index < frameData.GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == frameData.GetType().GetProperties().Length && frameDataList.IndexOf(frameData) < frameDataList.Count - 1)
                        {
                            sb.AppendLine();
                        }
                    }
                }
            }
            else
            {
                index = 0;
                foreach (GaitAnalysisFrameData1 frameData in frameDataList)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                    {
                        object value = info.GetValue(frameData, null);
                        sb.Append(value);
                        index++;
                        if (index < frameData.GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == frameData.GetType().GetProperties().Length && frameDataList.IndexOf(frameData) < frameDataList.Count - 1)
                        {
                            sb.AppendLine();
                        }
                    }
                }
            }
            //then save data to file
            Csv_IO.Save<String>(testDataFolder + Const.GAITANALYSISFILENAME + this.SceneRoundNumber + Const.CSVFILE, sb.ToString());
            //Debug.Log("calibration data has been saved to .csv file...");
        }
    }

    /// <summary>
    /// save frame data collected by IEE insole
    /// </summary>
    /// <param name="frameDataList"></param>
    /// <param name="append"></param>
    void saveCalibrationFrameDataList(List<GaitAnalysisFrameData2> frameDataList, bool append)
    {
        if (frameDataList == null)
        {
            Debug.LogError("frameDataList is null!");
        }
        else if (frameDataList.Count <= 0)
        {
            Debug.LogError("frameDataList contains zero data!");
        }
        else
        {
            System.Text.StringBuilder sb = new StringBuilder();
            int index = 0;
            if (!append)
            {
                index = 0;
                foreach (System.Reflection.PropertyInfo info in frameDataList[0].GetType().GetProperties())
                {
                    sb.Append(info.Name);
                    index++;
                    if (index < frameDataList[0].GetType().GetProperties().Length)
                    {
                        sb.Append(",");
                    }
                    else if (index == frameDataList[0].GetType().GetProperties().Length)
                    {
                        sb.AppendLine();
                    }
                }
                index = 0;
                foreach (GaitAnalysisFrameData2 frameData in frameDataList)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                    {
                        object value = info.GetValue(frameData, null);
                        sb.Append(value);
                        index++;
                        if (index < frameData.GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == frameData.GetType().GetProperties().Length && frameDataList.IndexOf(frameData) < frameDataList.Count - 1)
                        {
                            sb.AppendLine();
                        }
                    }
                }
            }
            else
            {
                index = 0;
                foreach (GaitAnalysisFrameData2 frameData in frameDataList)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                    {
                        object value = info.GetValue(frameData, null);
                        sb.Append(value);
                        index++;
                        if (index < frameData.GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == frameData.GetType().GetProperties().Length && frameDataList.IndexOf(frameData) < frameDataList.Count - 1)
                        {
                            sb.AppendLine();
                        }
                    }
                }
            }
            //then save data to file
            Csv_IO.Save<String>(testDataFolder + Const.GAITANALYSISFILENAME + this.SceneRoundNumber + Const.CSVFILE, sb.ToString());
            //Debug.Log("calibration data has been saved to .csv file...");
        }
    }

    /// <summary>
    /// save frame data collected by thorsis insole v2
    /// </summary>
    /// <param name="frameDataList"></param>
    /// <param name="append"></param>
    void saveCalibrationFrameDataList(List<GaitAnalysisFrameData3> frameDataList, bool append)
    {
        if (frameDataList == null)
        {
            Debug.LogError("frameDataList is null!");
        }
        else if (frameDataList.Count <= 0)
        {
            Debug.LogError("frameDataList contains zero data!");
        }
        else
        {
            System.Text.StringBuilder sb = new StringBuilder();
            int index = 0;
            if (!append)
            {
                index = 0;
                foreach (System.Reflection.PropertyInfo info in frameDataList[0].GetType().GetProperties())
                {
                    sb.Append(info.Name);
                    index++;
                    if (index < frameDataList[0].GetType().GetProperties().Length)
                    {
                        sb.Append(",");
                    }
                    else if (index == frameDataList[0].GetType().GetProperties().Length)
                    {
                        sb.AppendLine();
                    }
                }
                index = 0;
                foreach (GaitAnalysisFrameData3 frameData in frameDataList)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                    {
                        object value = info.GetValue(frameData, null);
                        sb.Append(value);
                        index++;
                        if (index < frameData.GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == frameData.GetType().GetProperties().Length && frameDataList.IndexOf(frameData) < frameDataList.Count - 1)
                        {
                            sb.AppendLine();
                        }
                    }
                }
            }
            else
            {
                index = 0;
                foreach (GaitAnalysisFrameData3 frameData in frameDataList)
                {
                    index = 0;
                    foreach (System.Reflection.PropertyInfo info in frameData.GetType().GetProperties())
                    {
                        object value = info.GetValue(frameData, null);
                        sb.Append(value);
                        index++;
                        if (index < frameData.GetType().GetProperties().Length)
                        {
                            sb.Append(",");
                        }
                        else if (index == frameData.GetType().GetProperties().Length && frameDataList.IndexOf(frameData) < frameDataList.Count - 1)
                        {
                            sb.AppendLine();
                        }
                    }
                }
            }
            //then save data to file
            Csv_IO.Save<String>(testDataFolder + Const.GAITANALYSISFILENAME + this.SceneRoundNumber + Const.CSVFILE, sb.ToString());
            //Debug.Log("calibration data has been saved to .csv file...");
        }
    }

    void saveCalibrationDataInJson()
    {
        JsonIO.save(testDataFolder + Const.GAITANALYSISFILENAME + this.SceneRoundNumber + Const.TXTFILE, this.ToJsonString());
        //Debug.Log("calibration data has been saved to .txt file...");
    }

    public string ToJsonString()
    {
        try
        {
            if (pressuresInput == PressuresInput.THORSIS_INSOLE1)
            {
                if (this.walkingCalibrationData1 == null)
                {
                    Debug.LogError("walkingCalibrationData is null!");
                    return "";
                }
                else if (this.walkingCalibrationData1.Count <= 0)
                {
                    Debug.LogError("walkingCalibrationData contains zero data!");
                    return "";
                }
                else
                {
                    string testId = "no id set";
                    if (this.Gamedatacontainer != null)
                    {
                        testId = this.Gamedatacontainer.Userdata.TestId;
                    }

                    StringBuilder result = new StringBuilder();
                    result.Append("{");
                    result.Append("\"").Append("testId").Append("\":\"").Append(testId).Append("\"").Append(",");
                    result.Append("\"").Append("sceneId").Append("\":\"").Append(this.SceneId).Append("\"").Append(",");
                    result.Append("\"").Append("sceneRoundNumber").Append("\":\"").Append(this.SceneRoundNumber).Append("\"").Append(",");
                    result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<GaitAnalysisFrameData1>(this.walkingCalibrationData1, "items"));
                    result.Append("}");

                    return result.ToString();
                }
            }
            else if (pressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                if (this.walkingCalibrationData3 == null)
                {
                    Debug.LogError("walkingCalibrationData3 is null!");
                    return "";
                }
                else if (this.walkingCalibrationData3.Count <= 0)
                {
                    Debug.LogError("walkingCalibrationData3 contains zero data!");
                    return "";
                }
                else
                {
                    string testId = "no id set";
                    if (this.Gamedatacontainer != null)
                    {
                        testId = this.Gamedatacontainer.Userdata.TestId;
                    }

                    StringBuilder result = new StringBuilder();
                    result.Append("{");
                    result.Append("\"").Append("testId").Append("\":\"").Append(testId).Append("\"").Append(",");
                    result.Append("\"").Append("sceneId").Append("\":\"").Append(this.SceneId).Append("\"").Append(",");
                    result.Append("\"").Append("sceneRoundNumber").Append("\":\"").Append(this.SceneRoundNumber).Append("\"").Append(",");
                    result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<GaitAnalysisFrameData3>(this.walkingCalibrationData3, "items"));
                    result.Append("}");

                    return result.ToString();
                }
            }
            else if (pressuresInput == PressuresInput.IEE_INSOLE)
            {
                if (this.walkingCalibrationData2 == null)
                {
                    Debug.LogError("walkingCalibrationData2 is null!");
                    return "";
                }
                else if (this.walkingCalibrationData2.Count <= 0)
                {
                    Debug.LogError("walkingCalibrationData2 contains zero data!");
                    return "";
                }
                else
                {
                    string testId = "no id set";
                    if (this.Gamedatacontainer != null)
                    {
                        testId = this.Gamedatacontainer.Userdata.TestId;
                    }

                    StringBuilder result = new StringBuilder();
                    result.Append("{");
                    result.Append("\"").Append("testId").Append("\":\"").Append(testId).Append("\"").Append(",");
                    result.Append("\"").Append("sceneId").Append("\":\"").Append(this.SceneId).Append("\"").Append(",");
                    result.Append("\"").Append("sceneRoundNumber").Append("\":\"").Append(this.SceneRoundNumber).Append("\"").Append(",");
                    result.Append("\"").Append("frameRecords").Append("\":").Append(JsonHelper.ListToJSON<GaitAnalysisFrameData2>(this.walkingCalibrationData2, "items"));
                    result.Append("}");

                    return result.ToString();
                }
            } else
            {
                return "wrong insole type ...";
            }


        }
        catch(Exception ex)
        {
            Debug.Log("Unable to cast gait model to JSON. " + ex);
            return "";
        }        
    }

    public void ResetModelBeforeStartOrRetry()
    {
        this.CurrentFrameTime = 0.0f;
        this.lastFrameTime = 0.0f;
        this.CurrentStatus = GaitStatus.IDLE;

        //this.saveCalibrationDataInJson();

        this.SceneRoundNumber ++;
        this.InitSensorDataContainer();
    }
}

public enum GaitStatus
{
    IDLE,
    WALKING
}

public enum SaveStatus
{
    NULL,
    STARTED,
    SUCCESS,
    FAILED
}