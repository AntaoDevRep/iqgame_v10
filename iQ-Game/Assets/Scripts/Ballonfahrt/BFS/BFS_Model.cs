using System;
using System.Collections.Generic;
using UnityEngine;

public partial class BFS_Model : BFS_Element
{
    //score variables
    public Score.BFS_ScoreData BFS_Scoredata;
    public Score.BFS_Data bfs_data;
    public Setting.BFS_Settingdata BFS_settingdata;

    public void InitModelbeforePlayingGame()
    {
        this.BFS_settingdata = new Setting.BFS_Settingdata();
        this.bfs_data = new Score.BFS_Data();
        this.bfs_data.BFS_Data_Init(BfsApp.Controller.Playerdata, BfsApp.Controller.ControlFootArea, BalloonVerticalFlyingSpeed, BalloonHorizontalFlyingSpeed,  BfsApp.Controller.gameLevel);
        this.bfs_data.bfsGameData.initBfsCalibationThresholds(
            MainApp.MyPressuresManager.LeftMtkMaxPre,
            MainApp.MyPressuresManager.LeftMtkMinPre,
            MainApp.MyPressuresManager.LeftHeelMaxPre,
            MainApp.MyPressuresManager.LeftHeelMinPre,
            MainApp.MyPressuresManager.RightMtkMaxPre,
            MainApp.MyPressuresManager.RightMtkMinPre,
            MainApp.MyPressuresManager.RightHeelMaxPre,
            MainApp.MyPressuresManager.RightHeelMinPre
            );
        BFS_Scoredata = new Score.BFS_ScoreData(BfsApp.Controller.ControlFootArea, BfsApp.Controller.gameLevel);
    }

    public void SaveBfsData(PressuresInput pressuresInput)
    {
        try
        {
            Debug.Log("MainApp.MyPressuresManager: saveBfsData" + MainApp.MyPressuresManager.LeftMtkMaxPre + MainApp.MyPressuresManager.LeftMtkMinPre);
            bfs_data.SaveDifficultyLevelPerTask(this.AllTasksDifficultyLevels);
            bfs_data.SetInputType(pressuresInput);
            if (this.bfs_data.bfsGameData != null)
            {
                Debug.Log("MainApp.MyPressuresManager: saveBfsData" + "bfs_data.bfsGameData is not null!");
                this.bfs_data.bfsGameData.initBfsCalibationThresholds(MainApp.MyPressuresManager.LeftMtkMaxPre,
                    MainApp.MyPressuresManager.LeftMtkMinPre,
                    MainApp.MyPressuresManager.LeftHeelMaxPre,
                    MainApp.MyPressuresManager.LeftHeelMinPre,
                    MainApp.MyPressuresManager.RightMtkMaxPre,
                    MainApp.MyPressuresManager.RightMtkMinPre,
                    MainApp.MyPressuresManager.RightHeelMaxPre,
                    MainApp.MyPressuresManager.RightHeelMinPre);
            }
            else
            {
                Debug.LogError("MainApp.MyPressuresManager: saveBfsData" + "bfs_data.bfsGameData is  null!");
            }
            bfs_data.SaveBfsSkylineAndData(BfsApp.Controller.Gamedatacontainer.Userdata.SavedFolder, false, ref BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().PerfectPositions, ref BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().UpEdge_Positions, ref BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().DownEdge_Positions);
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }
    }

    private float timeToLastSavedFrame = 0;
    private float timeIntervalOfSaving = 0.1f;

    public void SetSavingInterval(float freq)
    {
        this.timeIntervalOfSaving = freq;
    }
    public void SaveFrameData(float pre_scale)
    {
        if (timeToLastSavedFrame < timeIntervalOfSaving)
        {
            timeToLastSavedFrame += Time.deltaTime;
        } else
        {
           if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                // save frame data once
                Score.BfsFrameRecord2 Bfs_analysedaten = new Score.BfsFrameRecord2();
                Bfs_analysedaten.BFS_Analysedaten_Init(
                   BfsApp.Controller.SmileyMissionNum,
                   BfsApp.Controller.Playerdata,
                   bfs_data.bfsGameData.footArea.ToString(),
                   BfsApp.Controller.TaskStatus.ToString(),
                   Time.time,
                   MainApp.MyPressuresManager.leftIeeSoleData,
                   MainApp.MyPressuresManager.rightIeeSoleData,
                   BfsApp.PlayerController.gameObject.transform.position,
                   MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                   MainApp.MyPressuresManager.NormalizedLeftCalPre,
                   MainApp.MyPressuresManager.NormalizedRightMtkPre,
                   MainApp.MyPressuresManager.NormalizedRightCalPre,
                   pre_scale
                );
                bfs_data.bfsFrameRecords2.Add(Bfs_analysedaten);
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                // save frame data once
                Score.BfsFrameRecord3 Bfs_analysedaten = new Score.BfsFrameRecord3();
                Bfs_analysedaten.BFS_Analysedaten_Init(
                   BfsApp.Controller.SmileyMissionNum,
                   BfsApp.Controller.Playerdata,
                   bfs_data.bfsGameData.footArea.ToString(),
                   BfsApp.Controller.TaskStatus.ToString(),
                   Time.time,
                   MainApp.MyPressuresManager.InsoleDataV2,
                   BfsApp.PlayerController.gameObject.transform.position,
                   MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                   MainApp.MyPressuresManager.NormalizedLeftCalPre,
                   MainApp.MyPressuresManager.NormalizedRightMtkPre,
                   MainApp.MyPressuresManager.NormalizedRightCalPre,
                   pre_scale
                );
                bfs_data.bfsFrameRecords3.Add(Bfs_analysedaten);
            }
            else 
            {
                // save frame data once
                Score.BfsFrameRecord1 Bfs_analysedaten = new Score.BfsFrameRecord1();
                Bfs_analysedaten.BFS_Analysedaten_Init(
                   BfsApp.Controller.SmileyMissionNum,
                   BfsApp.Controller.Playerdata,
                   bfs_data.bfsGameData.footArea.ToString(),
                   BfsApp.Controller.TaskStatus.ToString(),
                   Time.time,
                   MainApp.MyPressuresManager.InsoleDataV1,
                   BfsApp.PlayerController.gameObject.transform.position,
                   MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                   MainApp.MyPressuresManager.NormalizedLeftCalPre,
                   MainApp.MyPressuresManager.NormalizedRightMtkPre,
                   MainApp.MyPressuresManager.NormalizedRightCalPre,
                   pre_scale
                );
                bfs_data.bfsFrameRecords1.Add(Bfs_analysedaten);
            }
                // reset timer
                timeToLastSavedFrame = 0.0f;
        }
    }

    [Header("Difficulty related parameter 1: horizontal flying speed of the balloon")]
    public float BalloonHorizontalFlyingSpeed = 0.05f; // range: 0.03 ~ 0.07 (slow ~ fast) 0.05f
    [Header("Difficulty related parameter 1: vertical flying speed of the balloon")]
    public float BalloonVerticalFlyingSpeed = 10.0f; // range: 5 ~ 15 (slow ~ fast) 10f
    [Header("A value indicating the current difficulty level")]
    public int DifficultyLevel = 0; // -2: easiest, -1: easy, 0: normal, 1: hard, and 2:hardest
    [Header("Values impact when the difficulty level will be changed")]
    public int SwitchDifficultyLevelSucceedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously succeed, then increase the difficuly level
    public int SwitchDifficultyLevelFailedTimes = 2; // if [SwitchDifficultyLevelSucceedTimes] tasks were continously failed, then decrease the difficuly level
    public int NumberConsecutiveSuccesses = 0; // number of consecutive successes
    public int NumberConsecutiveFailures = 0; // number of consecutive failures
    public List<int> AllTasksDifficultyLevels = new List<int>();

    /// <summary>
    /// change the difficulty level according to player's performance in the last task
    /// </summary>
    /// <param name="currentTaskSucceed">whether last apple was caught or not?</param>
    public void UpdateDifficultyLevel(bool currentTaskSucceed)
    {
        // save the difficuly level of current mission
        this.AllTasksDifficultyLevels.Add(DifficultyLevel);

        // update the difficuly level for the next coming mission
        if (currentTaskSucceed)
        {
            NumberConsecutiveSuccesses++;
            NumberConsecutiveFailures = 0;
            if (NumberConsecutiveSuccesses >= SwitchDifficultyLevelSucceedTimes && DifficultyLevel < 2)
            {
                DifficultyLevel++;
                NumberConsecutiveSuccesses = 0;
                UpdateDifficultyRelatedParameters();
                BfsApp.View.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
        else
        {
            NumberConsecutiveFailures++;
            NumberConsecutiveSuccesses = 0;
            if (NumberConsecutiveFailures >= SwitchDifficultyLevelFailedTimes && DifficultyLevel > -2)
            {
                DifficultyLevel--;
                NumberConsecutiveFailures = 0;
                UpdateDifficultyRelatedParameters();
                BfsApp.View.MyDifficultyLevelIndicator.UpdateDifficultylevel(DifficultyLevel);
            }
        }
    }

    /// <summary>
    /// change the parameters relating to the difficulty level
    /// </summary>
    private void UpdateDifficultyRelatedParameters()
    {
        switch (DifficultyLevel)
        {
            case -2:
                BalloonHorizontalFlyingSpeed = 0.03f; // range: 0.03 ~ 0.07 (slow ~ fast) 0.05f
                BalloonVerticalFlyingSpeed = 5.0f; // range: 5 ~ 15 (slow ~ fast) 10f
                break;
            case -1:
                BalloonHorizontalFlyingSpeed = 0.04f; // range: 0.03 ~ 0.07 (slow ~ fast) 0.05f
                BalloonVerticalFlyingSpeed = 7.5f; // range: 5 ~ 15 (slow ~ fast) 10f
                break;
            case 0:
                BalloonHorizontalFlyingSpeed = 0.05f; // range: 0.03 ~ 0.07 (slow ~ fast) 0.05f
                BalloonVerticalFlyingSpeed = 10.0f; // range: 5 ~ 15 (slow ~ fast) 10f
                break;
            case 1:
                BalloonHorizontalFlyingSpeed = 0.06f; // range: 0.03 ~ 0.07 (slow ~ fast) 0.05f
                BalloonVerticalFlyingSpeed = 12.5f; // range: 5 ~ 15 (slow ~ fast) 10f
                break;
            case 2:
                BalloonHorizontalFlyingSpeed = 0.07f; // range: 0.03 ~ 0.07 (slow ~ fast) 0.05f
                BalloonVerticalFlyingSpeed = 15.0f; // range: 5 ~ 15 (slow ~ fast) 10f
                break;
            default:
                Debug.LogError("Invalid Difficulty Level: " + DifficultyLevel);
                break;
        }
    }

}
